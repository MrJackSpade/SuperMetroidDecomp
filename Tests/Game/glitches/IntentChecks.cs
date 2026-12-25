using Engine.Actors;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Schemes;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// What the player asks for and what the schemes settle of it: the intents and the rules of the controls mods add (#5690, #5700),
/// and the intents that were codes or combinations (#5683, #5691, #5692).
/// </summary>
public sealed class IntentChecks
{
    /// <summary>The intent the made-up mod declares.</summary>
    private static readonly GameAction Wave = new("wave");

    /// <summary>A mod that declares an intent, and has the run and the shot held together ask for it under every scheme.</summary>
    private static readonly (string Path, string Text)[] Waving =
    [
        ("controls/intents.json", """{ "wave": { "name": "WAVE" } }"""),
        ("controls/rules.json", """{ "waving": { "code": "controls/rules/waving.luau" } }"""),
        ("controls/rules/waving.luau", """
            local Rule = {}
            function Rule.settle(self, intents, situation, scheme)
                return { wave = situation.state == "standing" and intents.run.held and intents.item_cancel.held }
            end
            return Rule
            """),
    ];

    /// <summary>Play on a floor by <paramref name="scheme"/>, with the ball, bombs and a beam to charge.</summary>
    /// <param name="scheme">The control style chosen.</param>
    private static GlitchPlay Play(string scheme)
    {
        GlitchRoom room = GlitchRoom.Open("intents_floor", 32, 16, (_, row) => row >= 14);
        var play = new GlitchPlay(room, PixelPosition.FromWhole(256, 176), Facing.Right, projectMods: [], tasSync: false);
        new PlayerChoices(play.Session.Configuration).ControlStyle = scheme;
        foreach (string item in new[] { Equipment.MorphBall, Equipment.Bombs, Equipment.ChargeBeam })
            play.Samus.Inventory.Grant(item);
        play.Steps(60);
        return play;
    }

    /// <summary>Lays a mod of <paramref name="files"/> with the id <paramref name="id"/> over the game.</summary>
    private static void Install(GameSession session, string id, (string Path, string Text)[] files)
    {
        session.Mods.Install(folder =>
        {
            File.WriteAllText(Path.Combine(folder, "mod.json"), $$"""{ "id": "{{id}}", "name": "{{id}}", "api": 1 }""");
            foreach ((string path, string text) in files)
                File.WriteAllText(InstalledMods.PlaceIn(folder, path), text);
        });
        session.LayMods();
    }

    /// <summary>Holds <paramref name="held"/> for <paramref name="updates"/> updates.</summary>
    private static void Hold(GlitchPlay play, int updates, params string[] held)
    {
        for (int update = 0; update < updates; update++)
            play.StepInputs(held);
    }

    /// <summary>Has her roll up by a press of down, crouch and ball.</summary>
    private static void Curl(GlitchPlay play)
    {
        Hold(play, 20, "down");
        play.StepInputs();
        Hold(play, 20, "down");
        Hold(play, 10);
        Expect.True(play.Samus.State is CrawlingState, $"she is in the ball, not in {play.Samus.State.GetType().Name}");
    }

    /// <summary>An intent a mod declares has a row on CUSTOM's page, on no button; the one the player gives it is kept while the mod is off, and asks for it.</summary>
    [Check]
    public void CustomHasARowForAModsIntentAndKeepsItsButton()
    {
        using GlitchPlay play = Play("CUSTOM");
        GameSession session = play.Session;
        Install(session, "waver", Waving);
        SchemeInput row = session.Schemes.Play.Inputs.Single(input => input.Name == Wave.Name);
        Expect.Equal("WAVE", row.Words);
        Expect.Equal(0, session.Schemes.Mapping.ButtonsOf(session.Schemes.Play, Wave.Name).Count, "it begins on no button");
        Expect.True(new Menus.CartridgeMapping(session, () => session.Schemes.Play, keepsMenuDirections: false).Bind(Wave.Name, "key:V"), "it takes one");
        play.StepInputs(Wave.Name);
        Expect.True(play.Samus.Input.IsHeld(Wave), "its button asks for it");

        session.Mods.Switch("waver", on: false);
        session.LayMods();
        Expect.False(session.Schemes.Play.Has(Wave.Name), "with the mod off there is no row");
        session.Mods.Switch("waver", on: true);
        session.LayMods();
        Expect.Equal("key:V", string.Join(' ', session.Schemes.Mapping.ButtonsOf(session.Schemes.Play, Wave.Name)), "and on again, it is on its button");
    }

    /// <summary>A mod that declares an intent of the game's, or one another mod has declared, is set aside and told of.</summary>
    [Check]
    public void AnIntentThatIsThereAlreadyIsRefused()
    {
        using GlitchPlay play = Play("CLASSIC");
        play.FailureOf(() =>
        {
            Install(play.Session, "taker", [("controls/intents.json", """{ "run": { "name": "RUN" } }""")]);
            play.StepInputs();
        });
        Expect.True(play.Session.Mods.AllSetAside.Single() is { Mod: "taker" } failure && failure.Problem!.Contains("run", StringComparison.Ordinal), $"told: {play.Session.Mods.AllSetAside.Single()}");

        using GlitchPlay two = Play("CLASSIC");
        Install(two.Session, "waver", Waving);
        two.StepInputs();
        Expect.Equal(0, two.Session.Mods.AllSetAside.Count, "one alone is played");
        two.FailureOf(() =>
        {
            Install(two.Session, "second", [("controls/intents.json", """{ "wave": { "name": "AGAIN" } }""")]);
            two.StepInputs();
        });
        Expect.True(two.Session.Mods.AllSetAside.Single().Problem!.Contains("wave", StringComparison.Ordinal), "two of one name are told of");
    }

    /// <summary>No mod's intent may take the name of a command of the settling: it would be given to her as that (#5687).</summary>
    [Check]
    public void AnIntentNamedAsACommandIsRefused()
    {
        foreach (GameAction command in Commands.All)
        {
            using GlitchPlay play = Play("CLASSIC");
            play.FailureOf(() =>
            {
                Install(play.Session, "taker", [("controls/intents.json", $$"""{ "{{command.Name}}": { "name": "TAKEN" } }""")]);
                play.StepInputs();
            });
            Expect.True(play.Session.Mods.AllSetAside.SingleOrDefault() is { Mod: "taker" } failure && failure.Problem!.Contains(command.Name, StringComparison.Ordinal), $"{command.Name} is refused");
        }
    }

    /// <summary>An item a mod has the controls armed with is fired by the mod's own intent (<c>used_by</c>): by CLASSIC's shot with it armed, and by its own button.</summary>
    [Check]
    public void AModsItemIsUsedByTheModsIntent()
    {
        const string Items = """{ "hand_items": { "hi_jump_boots": { "used_by": "wave", "fires": "missile" } } }""";
        const string Shown = """{ "items": { "hi_jump_boots": { "picture": "hud/readout/missiles.png", "lit_picture": "hud/readout/missiles_lit.png", "colour": "ff5a6b" } } }""";
        foreach ((string scheme, string input) in new[] { ("CLASSIC", "attack"), ("CUSTOM", "use_in_hand"), ("CUSTOM", Wave.Name) })
        {
            // The mod is there as play begins: the HUD reads how it shows the items once, as it is first drawn.
            using var play = new ModPlaying(ModPlaying.NewGame, static mods => MadeMod.Install(mods, Waving[0], ("samus/samus.json", Items), ("hud/readout.json", Shown)));
            play.UntilInPlay();
            play.Set(group => group.ControlStyle = scheme);
            play.Steps(60);
            Expect.Equal(0, play.Session.Mods.AllSetAside.Count, $"the mod is played: {string.Join(' ', play.Session.Mods.AllSetAside)}");
            play.Samus.Inventory.Grant(Equipment.HiJumpBoots);
            play.Samus.Inventory.SetCapacity(Amounts.Missiles, 5);
            play.Samus.Inventory.Fill(Amounts.Missiles);
            if (input != Wave.Name)
                play.Samus.Arm(Equipment.HiJumpBoots);
            play.RunInputs(3, input);
            Expect.True(play.Samus.Input.IsHeld(Wave) && !play.Samus.Input.IsHeld(GameAction.Attack), $"{input} under {scheme} asks for the mod's intent");
            Expect.Equal(4, play.Samus.Inventory.Amount(Amounts.Missiles), $"{input} under {scheme} fires it");
        }
    }

    /// <summary>Under every scheme of the game's the shot's button is a shot to what reads the player while she is not played, but with the scope armed: a door, a cinematic's skip and the Spacetime Beam's reset.</summary>
    [Check]
    public void TheShotIsAShotBeforeItIsSettled()
    {
        foreach ((string scheme, string input) in new[] { ("CLASSIC", "attack"), ("MODERN", "attack"), ("CUSTOM", "use_in_hand") })
        {
            using GlitchPlay play = Play(scheme);
            Armament armed = play.Session.Service<SamusSchemes>().Armed(play.Session);
            GameInput asked = play.Session.Schemes.IntentsOf(InputSample.None with { Down = new HashSet<string> { input }, Pressed = new HashSet<string> { input } });
            Expect.True(armed.HoldsShot(asked) && armed.PressesShot(asked), $"under {scheme} it is a shot");

            foreach (string beam in new[] { Equipment.IceBeam, Equipment.Spazer, Equipment.PlasmaBeam })
                play.Samus.Inventory.Grant(beam);
            Hold(play, SpacetimeFold.GatherUpdates + 30, input);
            Expect.True(play.Session.Mode is SpacetimeFold { Charged: > 0 }, $"under {scheme} the Spacetime Beam's shot held is not let go, at {play.Session.Mode.GetType().Name}");
        }

        using GlitchPlay scoped = Play("MODERN");
        scoped.Samus.Inventory.Grant(Equipment.XrayScope);
        scoped.Samus.Arm(Equipment.XrayScope);
        Expect.False(scoped.Session.Service<SamusSchemes>().Armed(scoped.Session).HoldsShot(new GameInput([Actions.UseInHand], [])), "with the scope armed it is none");
    }

    /// <summary>The golden Torizo's four are his code whatever is armed, and with anything more held they are not (#5683).</summary>
    [Check]
    public void TheGoldenTorizosFourAreHisCode()
    {
        foreach (string armed in new[] { "", Amounts.SuperMissiles })
        {
            using GlitchPlay play = Play("CLASSIC");
            play.Samus.Inventory.SetCapacity(Amounts.SuperMissiles, 5);
            play.Samus.Inventory.Fill(Amounts.SuperMissiles);
            Hold(play, 2, "item_cancel");
            play.Samus.Arm(armed);
            Hold(play, 1, "item_cancel", "jump", "run", "attack");
            Expect.True(play.Samus.Input.IsHeld(Commands.GoldenTorizoCode), $"the four are his code with \"{armed}\" armed");
            Hold(play, 1, "item_cancel", "jump", "run", "attack", "left");
            Expect.False(play.Samus.Input.IsHeld(Commands.GoldenTorizoCode), "and not with a way held");
        }
    }

    /// <summary>What clings to her counts each change of what is held, the first of them from what was held as it began (#5683).</summary>
    [Check]
    public void AStruggleIsEachChangeOfWhatIsHeld()
    {
        using GlitchPlay play = Play("MODERN");
        HeldTogether.Struggle struggle = play.Session.Service<SamusSchemes>().Held(play.Session).Begin();
        Expect.False(struggle.Shakes(), "nothing has changed");
        Hold(play, 3, "left");
        Expect.True(struggle.Shakes(), "a way taken up is a shake, though updates ago");
        Expect.False(struggle.Shakes(), "counted once");
        Hold(play, 1, "left", "attack");
        Expect.True(struggle.Shakes(), "and so is the shot beside it");
        Hold(play, 1);
        Expect.True(struggle.Shakes(), "and letting go");
    }

    /// <summary>A mod's rule of the controls adds its intent under CLASSIC and CUSTOM alike, only as it says, and not under TAS SYNC.</summary>
    [Check]
    public void AModsRuleOfTheControlsHoldsUnderEveryScheme()
    {
        foreach (string scheme in new[] { "CLASSIC", "CUSTOM" })
        {
            using GlitchPlay play = Play(scheme);
            Install(play.Session, "waver", Waving);
            play.StepInputs("run");
            Expect.False(play.Samus.Input.IsHeld(Wave), $"under {scheme} the run alone does not ask for it");
            play.StepInputs("run", "item_cancel");
            Expect.True(play.Samus.Input.IsHeld(Wave) && play.Samus.Input.WasPressed(Wave), $"under {scheme} the two together do");
            play.StepInputs("run", "item_cancel");
            new PlayerChoices(play.Session.Configuration).TasSync = true;
            play.StepInputs("run", "item_cancel");
            Expect.False(play.Samus.Input.IsHeld(Wave), "and not under TAS SYNC");
        }
    }

    /// <summary>Aiming up is one intent: both diagonals held give it and nothing of themselves, and CUSTOM's button for it gives the same.</summary>
    [Check]
    public void AimingUpIsOneIntent()
    {
        foreach (string[] held in new string[][] { ["angle_up", "angle_down"], ["aim_up"] })
        {
            string asked = string.Join('+', held);
            using GlitchPlay play = Play("CUSTOM");
            Hold(play, 20, held);
            Expect.True(play.Samus.Input.IsHeld(Actions.AimUp) && !play.Samus.Input.IsHeld(Actions.AngleUp) && !play.Samus.Input.IsHeld(Actions.AngleDown), $"{asked} is aiming up");
            Expect.Equal(Aim.Up, play.Samus.Aim, $"{asked} aims her up");
            Hold(play, 10, [.. held, "right"]);
            Expect.True(play.Samus.State is StandingState && play.Samus.Aim == Aim.Up, $"{asked} with the way she faces does not set her off, {play.Samus.State.GetType().Name} {play.Samus.Aim}");

            Hold(play, 10);
            Hold(play, 20, "down");
            Hold(play, 10, held);
            Expect.True(play.Samus.State is CrouchingState && play.Samus.Aim == Aim.Up, $"{asked} does not stand her up, {play.Samus.State.GetType().Name} {play.Samus.Aim}");
            Hold(play, 10, [.. held, "right"]);
            Expect.True(play.Samus.State is CrouchingState && play.Samus.Aim == Aim.Up, $"nor with the way she faces, {play.Samus.State.GetType().Name} {play.Samus.Aim}");

            using GlitchPlay running = Play("CUSTOM");
            Hold(running, 10, "right");
            Hold(running, 5, [.. held, "right"]);
            Expect.True(running.Samus.State is RunningState && running.Samus.Aim == Aim.DiagonalUp, $"{asked} in a run aims diagonally up, {running.Samus.State.GetType().Name} {running.Samus.Aim}");
            Hold(running, 1, [.. held, "right", "jump"]);
            Hold(running, 5, [.. held, "jump"]);
            Expect.Equal(Aim.DiagonalUp, running.Samus.Aim, $"{asked} out of a spin aims diagonally up");
        }
    }

    /// <summary>A charged beam's shot held on into the ball is a spread of bombs, and one press of BOMB SPREAD there with the beam charged is one too.</summary>
    [Check]
    public void AChargedShotInTheBallIsABombSpread()
    {
        using GlitchPlay play = Play("CUSTOM");
        Hold(play, 80, "use_in_hand");
        Expect.True(play.Samus.Input.IsHeld(GameAction.Attack) && !play.Samus.Input.IsHeld(Actions.BombSpread), "out of the ball it is the beam's");
        Hold(play, 1, "use_in_hand", "morph");
        bool spread = false;
        for (int update = 0; update < 30 && !spread; update++)
        {
            play.StepInputs("use_in_hand");
            spread = play.Samus.Input.WasPressed(Actions.BombSpread);
        }

        Expect.True(spread, $"in the ball it is a spread, in {play.Samus.State.GetType().Name}");

        // Where none can be thrown the intent is nothing, and no shot in its place.
        using GlitchPlay standing = Play("CUSTOM");
        Hold(standing, 5, "bomb_spread");
        Expect.True(!standing.Samus.IsShotHeld(standing.Samus.Input) && standing.Samus.Weapons.ChargedFor == 0, "standing it neither fires nor charges");
    }

    /// <summary>The Mapping page's items, the shot and the run: the run asks for the run alone, with the scope armed too.</summary>
    [Check]
    public void TheRunIsTheRunWithTheScopeArmed()
    {
        using GlitchPlay play = Play("CUSTOM");
        play.Samus.Inventory.Grant(Equipment.XrayScope);
        play.Samus.Arm(Equipment.XrayScope);
        play.StepInputs("run");
        Expect.True(play.Samus.Input.IsHeld(Actions.Run) && !play.Samus.Input.IsHeld(Actions.UseXray), "the run asks for the run");
        play.StepInputs();
        play.StepInputs("use_in_hand");
        Expect.True(play.Samus.Input.IsHeld(Actions.UseXray) && !play.Samus.Input.IsHeld(Actions.Run), "the use of what is armed looks through the scope");
    }
}
