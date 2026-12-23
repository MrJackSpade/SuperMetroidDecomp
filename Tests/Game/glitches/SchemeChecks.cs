using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Data;
using Game.Menus;
using Game.Schemes;
using Game.Settings;
using Rebirth.Shared;

namespace Game.Tests.Glitches;

/// <summary>
/// The control schemes mods give (#5088): GBA, the project's own; one that has Samus stand still to aim; one that moves about
/// the menus; and what keeps one that is wrong from being played with.
/// </summary>
public sealed class SchemeChecks
{
    /// <summary>The data of a made-up scheme for a controller or keyboard, <c>controls/aim.json</c>, with a button that has her stand still to aim.</summary>
    private const string Aiming = """
        {
          "name": "AIM LOCK", "for": "physical", "code": "controls/aim.luau",
          "inputs": {
            "left": { "name": "mapping_left" }, "right": { "name": "mapping_right" }, "up": { "name": "mapping_up" },
            "jump": { "name": "mapping_jump" }, "aim": { "name": "AIM LOCK", "buttons": ["key:F", "pad:9"] }
          }
        }
        """;

    /// <summary>That scheme's code, <c>controls/aim.luau</c>, which counts the presses of its aim button and angles down while two have been counted.</summary>
    private const string AimingCode = """
        local Scheme = {}
        function Scheme.step(self, inputs)
            if inputs.aim.pressed then
                self.locks = (self.locks or 0) + 1
            end
            return {
                left = inputs.left, right = inputs.right, up = inputs.up, jump = inputs.jump,
                stand_still = inputs.aim, angle_down = self.locks == 2,
            }
        end
        return Scheme
        """;

    /// <summary>A flat room to stand in.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("schemes_floor", 32, 16, (_, row) => row >= 14);

    /// <summary>Play on the floor by the scheme <paramref name="scheme"/>, with the mod "made" holding <paramref name="files"/> beside the project's <paramref name="mods"/>.</summary>
    /// <param name="scheme">The control style chosen: one of the game's by its name, or a mod's by its file's.</param>
    /// <param name="files">The made-up mod's files, each by its path in the mod; null for no such mod.</param>
    /// <param name="mods">The project's mods played with besides.</param>
    private static GlitchPlay Play(string scheme, (string Path, string Text)[]? files = null, params ProjectMod[] mods)
    {
        var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(256, 176), Facing.Right, projectMods: [.. mods, .. files is null ? [] : new[] { new ProjectMod("example") }], tasSync: false);
        if (files is not null)
            Install(play.Session, files);
        play.Session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = scheme });
        foreach (string amount in new[] { Amounts.Missiles, Amounts.SuperMissiles })
        {
            play.Samus.Inventory.SetCapacity(amount, 10);
            play.Samus.Inventory.Fill(amount);
        }

        // Until she stands: she is put a little above the floor.
        play.Steps(60);
        return play;
    }

    /// <summary>Installs a mod with the id "made" and lays it over the game while it is played.</summary>
    /// <param name="session">The session whose mods it joins.</param>
    /// <param name="files">Its files but the manifest, each by its path in the mod.</param>
    private static void Install(GameSession session, (string Path, string Text)[] files)
    {
        session.Mods.Install(folder =>
        {
            File.WriteAllText(Path.Combine(folder, "mod.json"), """{ "id": "made", "name": "Made", "api": 1 }""");
            foreach ((string path, string text) in files)
                File.WriteAllText(InstalledMods.PlaceIn(folder, path), text);
        });
        session.LayMods();
    }

    /// <summary>
    /// GBA is offered after CLASSIC and MODERN for a controller and not for touch, and its inputs and the items' messages have
    /// words; under TAS SYNC, or with its mod switched off, play goes by CLASSIC, and by GBA again after.
    /// </summary>
    [Check]
    public void GbaIsOfferedAndItsWordsAreThere()
    {
        using GlitchPlay play = Play("gba", null, new ProjectMod("gba"));
        GameSession session = play.Session;
        Expect.Equal("CLASSIC MODERN gba", string.Join(' ', session.Service<SamusSchemes>().For(session, SchemeFor.Physical).Select(scheme => scheme.Name)), "the STYLE row steps through them");
        Expect.Equal("CLASSIC MODERN", string.Join(' ', session.Service<SamusSchemes>().For(session, SchemeFor.Touch).Select(scheme => scheme.Name)), "a touch screen's does not offer it");
        foreach (SchemeInput input in session.Schemes.Play.Inputs)
            Expect.True(session.Text.Has(input.Words), $"{input.Name} has no words");
        foreach (string item in new[] { "missile_tank", "super_missile_tank", "power_bomb_tank", "xray_scope", "grapple_beam" })
            Expect.True(session.Text.Has($"{item}_controls_gba"), $"the message of the {item} says nothing of GBA");

        session.Configuration.Update<PlaySettings>(group => group with { TasSync = true });
        Expect.Equal("CLASSIC", session.Schemes.Play.Name, "under TAS SYNC the controls are CLASSIC's");
        session.Configuration.Update<PlaySettings>(group => group with { TasSync = false });
        session.Mods.Switch("gba", on: false);
        session.LayMods();
        Expect.Equal("CLASSIC", session.Schemes.Play.Name, "with the mod off they are CLASSIC's");
        session.Mods.Switch("gba", on: true);
        session.LayMods();
        Expect.Equal("gba", session.Schemes.Play.Name, "and on again, its own again");
    }

    /// <summary>With the made-up scheme's aim held on the ground, the ways turn her and angle her aim and do not walk her, while in the air they steer her; and what its code counted on one update is there on later ones.</summary>
    [Check]
    public void StandingStillTurnsHerAndAimsAndDoesNotWalkHer()
    {
        using GlitchPlay play = Play("aim", [("controls/aim.json", Aiming), ("controls/aim.luau", AimingCode)]);
        int at = play.Samus.Position.X.Whole;
        for (int update = 0; update < 30; update++)
            play.StepInputs("aim", "right", "up");
        Expect.Equal(at, play.Samus.Position.X.Whole, "she does not walk");
        Expect.True(play.Samus.State is StandingState, $"she stands, in {play.Samus.State.GetType().Name}");
        Expect.True(play.Samus.Input.IsHeld(Actions.AngleUp) && !play.Samus.Input.IsHeld(GameAction.Right), "she aims up the way she faces");
        for (int update = 0; update < 30; update++)
            play.StepInputs("aim", "left");
        Expect.Equal(Facing.Left, play.Samus.Facing, "the way behind her turns her");
        Expect.True(Math.Abs(play.Samus.Position.X.Whole - at) <= 4, $"and walks her nowhere: from {at} to {play.Samus.Position.X.Whole}");
        at = play.Samus.Position.X.Whole;
        for (int update = 0; update < 30; update++)
            play.StepInputs("left");
        Expect.True(play.Samus.Position.X.Whole < at - 20, "let go, she walks");

        // In the air she steers as ever; and what its code keeps is there on the next update.
        play.StepInputs();
        play.Steps(20);
        play.StepInputs("aim", "jump");
        Expect.True(play.Samus.Input.IsHeld(Actions.AngleDown), "the second lock was counted");
        for (int update = 0; update < 20; update++)
            play.StepInputs("aim", "jump", "right");
        Expect.True(play.Samus.Input.IsHeld(GameAction.Right), "in the air she steers");
    }

    /// <summary>
    /// MODERN begins on the buttons the player has given CLASSIC and changes its own alone, no row taking Start's; a mod's
    /// scheme lists its own inputs, on its standard buttons or the player's, and buttons give those and the menus' alone.
    /// </summary>
    [Check]
    public void EachSchemeKeepsButtonsOfItsOwn()
    {
        using GlitchPlay play = Play("CLASSIC", [("controls/aim.json", Aiming), ("controls/aim.luau", AimingCode)]);
        GameSession session = play.Session;
        var mapping = new CartridgeMapping(session, () => session.Schemes.Play, keepsMenuDirections: false);
        Expect.True(mapping.Bind("missile", "key:Q"), "an item's button in CLASSIC");
        Expect.True(mapping.Bind("jump", "key:W"), "and the jump's");

        session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = "MODERN" });
        Expect.Equal("Q", mapping.ButtonOf("missile"), "MODERN begins on the buttons the player has");
        Expect.True(mapping.Bind("jump", "key:E"), "its jump is bound again");
        Expect.False(mapping.Bind("jump", "key:Enter"), "no row takes Start's button");
        session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = "CLASSIC" });
        Expect.Equal("W", mapping.ButtonOf("jump"), "and CLASSIC's is as it was");

        session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = "aim" });
        Expect.Equal("left right up jump aim", string.Join(' ', mapping.Rows.Select(row => row.Input)), "a mod's rows are its inputs");
        Expect.Equal("AIM LOCK", mapping.Rows[^1].Words, "named as it says");
        Expect.Equal("F", mapping.ButtonOf("aim"), "on its standard button");
        Expect.Equal("W", mapping.ButtonOf("jump"), "and on the player's where the game has the input too");
        IReadOnlySet<string> given = session.Schemes.InputsGivenBy(new HashSet<string> { "key:F", "key:Left" });
        Expect.True(given.Contains("aim") && given.Contains("left") && given.Contains("menu_left"), $"the buttons give its inputs and the menus': {string.Join(' ', given)}");
        Expect.False(given.Contains("angle_down"), "and none it does not declare");
    }

    /// <summary>Play by <paramref name="scheme"/> with the ball, MORPH given V, and TAS SYNC as <paramref name="tasSync"/> says.</summary>
    /// <param name="scheme">A control style that has MORPH.</param>
    /// <param name="tasSync">Whether TAS SYNC is on, set once MORPH has its button.</param>
    private static GlitchPlay MorphPlay(string scheme, bool tasSync = false)
    {
        GlitchPlay play = Play(scheme);
        GameSession session = play.Session;
        var mapping = new CartridgeMapping(session, () => session.Schemes.Play, keepsMenuDirections: false);
        Expect.Equal("MORPH", mapping.Rows.Single(row => row.Input == "morph").Words, $"{scheme} has a MORPH row");
        Expect.Equal("", string.Join(' ', session.Schemes.Mapping.ButtonsOf(session.Schemes.Play, "morph")), "on no button");
        Expect.True(mapping.Bind("morph", "key:V"), "which the player may give it");
        Expect.Equal("key:V", string.Join(' ', session.Schemes.Mapping.ButtonsOf(session.Schemes.Play, "morph")), "and it keeps");
        session.Configuration.Update<PlaySettings>(group => group with { TasSync = tasSync });
        play.Samus.Inventory.Grant(Equipment.MorphBall);
        return play;
    }

    /// <summary>Plays <paramref name="updates"/> updates with <paramref name="held"/> held, each pressed on the first.</summary>
    /// <param name="play">The play stepped.</param>
    /// <param name="updates">How many updates are played.</param>
    /// <param name="held">The scheme's inputs, by name; none for nothing held.</param>
    private static void Hold(GlitchPlay play, int updates, params string[] held)
    {
        for (int update = 0; update < updates; update++)
            play.StepInputs(held);
    }

    /// <summary>Presses MORPH once and lets go for 20 updates.</summary>
    /// <param name="play">The play stepped, long enough for her to have rolled up or out.</param>
    private static void PressMorph(GlitchPlay play)
    {
        Hold(play, 1, "morph");
        Hold(play, 20);
    }

    /// <summary>With MODERN, MORPH pressed rolls her up from standing, and pressed again leaves her crouched.</summary>
    [Check]
    public void MorphRollsHerUpAndOutAtAPress()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        Samus samus = play.Samus;
        PressMorph(play);
        Expect.True(samus.State is CrawlingState, $"a press rolls her up, and not into {samus.State.GetType().Name}");
        PressMorph(play);
        Expect.True(samus.State is CrouchingState, $"another out into a crouch, and not into {samus.State.GetType().Name}");
    }

    /// <summary>MORPH is neither among CLASSIC's rows on the mapping's page nor among its inputs.</summary>
    [Check]
    public void ClassicHasNoMorph()
    {
        using GlitchPlay play = Play("CLASSIC");
        GameSession session = play.Session;
        var mapping = new CartridgeMapping(session, () => session.Schemes.Play, keepsMenuDirections: false);
        Expect.False(mapping.Rows.Any(row => row.Input == "morph"), "CLASSIC is the cartridge's controls: it has no MORPH row");
        Expect.False(session.Schemes.Play.Inputs.Any(input => input.Name == "morph"), "and no MORPH input");
    }

    /// <summary>MORPH pressed in a jump rolls her up before she lands, and she lands still in the ball.</summary>
    [Check]
    public void MorphRollsHerUpInTheAir()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        Samus samus = play.Samus;
        Hold(play, 6, "jump");
        Expect.False(samus.IsOnGround, "she is in the air");
        Hold(play, 1, "morph");
        Hold(play, 6);
        Expect.False(samus.IsOnGround, "still in the air");
        Expect.True(samus.State is CrawlingState, $"a press rolls her up there too, and not into {samus.State.GetType().Name}");
        Hold(play, 60);
        Expect.True(samus.State is CrawlingState && samus.IsOnGround, "and she lands rolled up");
    }

    /// <summary>With the Morph Ball switched off, MORPH pressed leaves her standing.</summary>
    [Check]
    public void MorphDoesNothingWithoutTheBall()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        play.Samus.Inventory.Switch(Equipment.MorphBall, on: false);
        PressMorph(play);
        Expect.True(play.Samus.State is StandingState, $"she stands, and is not in {play.Samus.State.GetType().Name}");
    }

    /// <summary>Under TAS SYNC, MORPH's button pressed leaves her standing, though MODERN is the style chosen.</summary>
    [Check]
    public void MorphDoesNothingWithTasSync()
    {
        using GlitchPlay play = MorphPlay("MODERN", tasSync: true);
        PressMorph(play);
        Expect.True(play.Samus.State is StandingState, $"TAS SYNC plays CLASSIC, which has no MORPH: she stands, and is not in {play.Samus.State.GetType().Name}");
    }

    /// <summary>Resetting the mapping leaves MORPH, which the player had given a button, with none.</summary>
    [Check]
    public void ResetToDefaultTakesMorphOffItsButton()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        GameSession session = play.Session;
        new CartridgeMapping(session, () => session.Schemes.Play, keepsMenuDirections: false).Reset();
        Expect.Equal("", string.Join(' ', session.Schemes.Mapping.ButtonsOf(session.Schemes.Play, "morph")), "MORPH is on no button again");
    }

    /// <summary>Presses down once and lets go for 20 updates.</summary>
    /// <param name="play">The play stepped, long enough for her posture to have changed.</param>
    private static void PressDown(GlitchPlay play)
    {
        Hold(play, 1, "down");
        Hold(play, 20);
    }

    /// <summary>Expects two presses of down, as on the cartridge, to crouch her and then roll her up.</summary>
    /// <param name="play">The play, she standing with the Morph Ball.</param>
    /// <param name="why">What a failure's words begin with.</param>
    private static void ExpectDownTwiceRollsHerUp(GlitchPlay play, string why)
    {
        PressDown(play);
        Expect.True(play.Samus.State is CrouchingState, $"{why}: down crouches her, and not into {play.Samus.State.GetType().Name}");
        PressDown(play);
        Expect.True(play.Samus.State is CrawlingState, $"{why}: down again rolls her up, and not into {play.Samus.State.GetType().Name}");
    }

    /// <summary>While MORPH has no button, down rolls her up as on the cartridge: under CLASSIC, which has no MORPH, and under MODERN (#5255).</summary>
    [Check]
    public void DownRollsHerUpWhileMorphHasNoButton()
    {
        foreach (string scheme in new[] { "CLASSIC", "MODERN" })
        {
            using GlitchPlay play = Play(scheme);
            play.Samus.Inventory.Grant(Equipment.MorphBall);
            ExpectDownTwiceRollsHerUp(play, $"{scheme} with MORPH on no button");
        }
    }

    /// <summary>With MORPH on a button, down crouches her and rolls her up no more; MORPH does (#5255).</summary>
    [Check]
    public void WithMorphOnAButtonDownKeepsHerCrouchedAndMorphRollsHerUp()
    {
        using GlitchPlay play = MorphPlay("MODERN");
        Samus samus = play.Samus;
        PressDown(play);
        Expect.True(samus.State is CrouchingState, $"down still crouches her from standing, and not into {samus.State.GetType().Name}");
        PressDown(play);
        Expect.True(samus.State is CrouchingState, $"down again keeps her crouched, and not in {samus.State.GetType().Name}");
        PressMorph(play);
        Expect.True(samus.State is CrawlingState, $"MORPH rolls her up, and not into {samus.State.GetType().Name}");
    }

    /// <summary>The Morph Ball's message names down pressed twice while MORPH has no button, and MORPH's button once it has one (#5255).</summary>
    [Check]
    public void TheMorphBallsMessageNamesMorphOnceItHasAButton()
    {
        using (GlitchPlay unbound = Play("MODERN"))
            Expect.Equal("PRESS DOWN TWICE TO ROLL UP.", MorphBallsUse(unbound.Session), "with MORPH on no button, as the cartridge writes it");
        using GlitchPlay bound = MorphPlay("MODERN");
        Expect.True(MorphBallsUse(bound.Session).EndsWith(" TO ROLL INTO A BALL.", StringComparison.Ordinal), $"with MORPH on a button, its button, and not \"{MorphBallsUse(bound.Session)}\"");

        static string MorphBallsUse(GameSession session)
        {
            MessageLettering lettering = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile).Lettering;
            WrittenMessage written = ItemMessages.Write(session, "morph_ball", lettering) ?? throw new InvalidOperationException("The Morph Ball has no written message.");
            string words = string.Concat(written.Lines[^1].Select(piece => piece.Words));
            lettering.Lay(written, session.Content).Free();
            return words;
        }
    }

    /// <summary>
    /// In a jump, down pressed twice, aiming her down and then again, rolls her up in the air while MORPH has no button, as on
    /// the cartridge; with MORPH on a button it only aims her down, and MORPH rolls her up there (#5255).
    /// </summary>
    [Check]
    public void WithMorphOnAButtonDownKeepsHerOutOfTheBallInTheAir()
    {
        using (GlitchPlay unbound = Play("MODERN"))
        {
            unbound.Samus.Inventory.Grant(Equipment.MorphBall);
            Expect.True(DownTwiceInAJumpRollsHerUp(unbound), "with MORPH on no button, down twice in a jump rolls her up");
        }

        using GlitchPlay bound = MorphPlay("MODERN");
        Expect.False(DownTwiceInAJumpRollsHerUp(bound), $"with MORPH on a button, down twice in a jump leaves her in {bound.Samus.State.GetType().Name}");
        Hold(bound, 1, "jump", "morph");
        Expect.True(RollsUp(bound.Samus), $"and MORPH rolls her up there, not into {bound.Samus.State.GetType().Name}");

        static bool DownTwiceInAJumpRollsHerUp(GlitchPlay play)
        {
            Hold(play, 8, "jump");
            Hold(play, 1, "jump", "down");
            Hold(play, 4, "jump");
            Hold(play, 1, "jump", "down");
            Expect.False(play.Samus.IsOnGround, "she is still in the air");
            return RollsUp(play.Samus);
        }

        static bool RollsUp(Samus samus) => samus.State is CrawlingState || samus.State is ChangingPostureState { Then: CrawlingState };
    }

    /// <summary>TAS SYNC plays CLASSIC, which has no MORPH: down rolls her up as on the cartridge, though MORPH has a button.</summary>
    [Check]
    public void TasSyncRollsHerUpAtDownThoughMorphHasAButton()
    {
        using GlitchPlay play = MorphPlay("MODERN", tasSync: true);
        ExpectDownTwiceRollsHerUp(play, "TAS SYNC, with MORPH on a button");
    }

    /// <summary>A scheme with inputs for the menus says what they do, here up and down the wrong way about, and the game still says what it has no input for; one with none for them leaves them all to the game.</summary>
    [Check]
    public void ASchemeMayMoveAboutTheMenusAndOneThatDoesNotLeavesThemTheGames()
    {
        const string Data = """
            {
              "name": "MENUS", "for": "physical", "code": "controls/menus.luau",
              "inputs": {
                "menu_up": { "name": "UP", "buttons": ["key:Up"] }, "menu_down": { "name": "DOWN", "buttons": ["key:Down"] },
                "menu_left": { "name": "LEFT", "buttons": ["key:Left"] }, "menu_right": { "name": "RIGHT", "buttons": ["key:Right"] },
                "confirm": { "name": "OK", "buttons": ["key:X"] }, "cancel": { "name": "NO", "buttons": ["key:Z"] }
              }
            }
            """;
        const string Code = """
            local Scheme = {}
            function Scheme.step(self, inputs)
                return { menu_up = inputs.menu_down, menu_down = inputs.menu_up, confirm = inputs.confirm, cancel = inputs.cancel }
            end
            return Scheme
            """;
        using GlitchPlay play = Play("menus", [("controls/menus.json", Data), ("controls/menus.luau", Code), ("controls/aim.json", Aiming), ("controls/aim.luau", AimingCode)]);
        GameSession session = play.Session;
        GameInput wanted = Wants(session, "menu_up", "pause");
        Expect.True(wanted.IsHeld(GameAction.MenuDown) && !wanted.IsHeld(GameAction.MenuUp), "the mod's own say goes");
        Expect.True(wanted.IsHeld(GameAction.Pause), "what it has no input for is the game's yet");
        session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = "aim" });
        wanted = Wants(session, "menu_up");
        Expect.True(wanted.IsHeld(GameAction.MenuUp), "a scheme that says nothing of the menus leaves them the game's");
    }

    /// <summary>What the session's scheme makes of some inputs held and newly pressed on one update.</summary>
    /// <param name="session">The session, by the scheme its settings choose.</param>
    /// <param name="held">The inputs' names, the menus' among them.</param>
    private static GameInput Wants(GameSession session, params string[] held) =>
        session.Schemes.IntentsOf(InputSample.None with { Down = held.ToHashSet(), Pressed = held.ToHashSet() });

    /// <summary>A scheme whose code reads an input there is none of stops play at the failure screen, which names the mod, the file and the line; play then goes by CLASSIC, and once the screen is left it stops no more.</summary>
    [Check]
    public void ASchemeWhoseCodeFailsStopsPlayOnceAndIsSetAside()
    {
        const string Failing = "local Scheme = {}\nfunction Scheme.step(self, inputs)\n\treturn { left = inputs.lef }\nend\nreturn Scheme\n";
        using GlitchPlay play = Play("CLASSIC", [("controls/aim.json", Aiming), ("controls/aim.luau", Failing)]);
        GameSession session = play.Session;
        session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = "aim" });
        play.StepInputs("left");
        Expect.True(session.Mode is ModFailureMode, $"play stops to say so, and is at {session.Mode.GetType().Name}");
        Expect.True(session.Mods.AllSetAside.Single() is { Mod: "made", File: "controls/aim.luau", Line: 3 } failure && failure.Problem!.Contains("lef", StringComparison.Ordinal),
            $"it is told where: {session.Mods.AllSetAside.Single()}");
        Expect.Equal("CLASSIC", session.Schemes.Play.Name, "the controls are the game's own");
        play.StepInputs();
        play.StepInputs("confirm");
        play.StepInputs();
        play.StepInputs();
        Expect.True(session.Mode is TitleMode, $"the screen is left by them, and play does not stop again: at {session.Mode.GetType().Name}");
    }

    /// <summary>A touch scheme with an input on buttons, code outside <c>controls/</c>, a button of no kind known, or inputs for only some of the menus is set aside, each with words that say so.</summary>
    [Check]
    public void ASchemeThatCannotBePlayedIsRefusedWithWhatIsWrong()
    {
        Refused("\"for\": \"physical\"", "\"for\": \"touch\"", "gives \"aim\" buttons");
        Refused("\"code\": \"controls/aim.luau\"", "\"code\": \"code/aim.luau\"", "which is not in controls/");
        Refused("\"pad:9\"", "\"mouse:9\"", "mouse:9");
        Refused("\"jump\": {", "\"menu_up\": {", "has inputs for the menus, and none for \"menu_down\"");

        static void Refused(string from, string to, string says)
        {
            string data = Aiming.Replace(from, to, StringComparison.Ordinal);
            Expect.True(data != Aiming, $"{from} is not in the scheme");
            using GlitchPlay play = Play("CLASSIC", [("controls/aim.json", data), ("controls/aim.luau", AimingCode), ("code/aim.luau", AimingCode)]);
            play.Session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = "aim" });
            play.StepInputs("left");
            ModFailure failure = play.Session.Mods.AllSetAside.SingleOrDefault() ?? throw new CheckFailedException($"a scheme with {to} is played");
            Expect.True(failure.Problem?.Contains(says, StringComparison.Ordinal) == true, $"with {to} it is told \"{failure.Problem}\"");
        }
    }

    /// <summary>A mod's touch scheme has its stick over play as large and where its data says, its code is given how far the stick is pulled, and a place the player gave one of its controls wins over the mod's.</summary>
    [Check]
    public void ATouchModLaysItsOwnControlsAndIsPlayedByThem()
    {
        const string Data = """
            {
              "name": "ONE STICK", "for": "touch", "code": "controls/one.luau",
              "inputs": { "move": { "name": "", "kind": "stick" }, "leap": { "name": "LEAP" } },
              "screen": {
                "move": { "corner": "bottom_left", "at": { "x": 60, "y": 60 }, "size": 80 },
                "leap": { "corner": "bottom_right", "at": { "x": 40, "y": 50 }, "size": 60 }
              }
            }
            """;
        const string Code = """
            local Scheme = {}
            function Scheme.step(self, inputs)
                return { right = inputs.move.x > 0.5, left = inputs.move.x < -0.5, jump = inputs.leap }
            end
            return Scheme
            """;
        using GlitchPlay play = Play("CLASSIC", [("controls/one.json", Data.Replace("\"name\": \"\"", "\"name\": \"MOVE\"", StringComparison.Ordinal)), ("controls/one.luau", Code)]);
        GameSession session = play.Session;
        session.Configuration.Update<ControlSettings>(controls => controls with { TouchControls = true });
        session.Configuration.Update<ControlSettings>(group => group with { TouchScheme = "one" });
        play.Steps(2);
        Engine.Ui.GameHud hud = ((PlayingMode)session.Mode).Hud ?? throw new CheckFailedException("Play shows no HUD.");
        var stick = hud.GetNode<Godot.Control>("TouchOverlay/move");
        Expect.Equal(new Godot.Vector2(80, 80), stick.Size, "it is as large as the mod says");
        Expect.Equal(new Godot.Vector2(60, session.Shown.Size.Y - 60), stick.Position + stick.Size / 2, "and stands where it says");
        int at = play.Samus.Position.X.Whole;
        play.TouchAt(stick, stick.Size / 2 + new Godot.Vector2(10, 0), 20);
        Expect.Equal(at, play.Samus.Position.X.Whole, "pulled a quarter of its reach, its code does nothing");
        play.TouchAt(stick, stick.Size / 2 + new Godot.Vector2(30, 0), 30);
        Expect.True(play.Samus.Position.X.Whole > at + 20, "pulled three quarters, she walks");

        // The player's layout is laid over the mod's as over the game's own (#5084).
        session.Configuration.Update<Engine.Settings.ControlSettings>(controls => controls.WithTouchPlace("one", "leap", new Godot.Vector2I(100, 90), 80));
        play.Step();
        var leap = hud.GetNode<Godot.Control>("TouchOverlay/leap");
        Expect.Equal(new Godot.Vector2(80, 80), leap.Size, "as large as the player made it");
        Expect.Equal(session.Shown.Size - new Godot.Vector2(100, 90), leap.Position + leap.Size / 2, "and where they moved it");
    }

    /// <summary>A player whose style is the GBA the game used to have is put on CLASSIC and shown that GBA has moved to a mod, and after confirming is at the title and not told again.</summary>
    [Check]
    public void APlayerOfGbaIsPutOnClassicAndToldOnce()
    {
        using var play = new GlitchPlay(GlitchRoom.ScenePath, PixelPosition.FromWhole(256, 176), Facing.Right, tasSync: false, first: static () => new TitleMode());
        GameSession session = play.Session;
        session.Configuration.Update<ControlSettings>(controls => controls with { ControlStyle = "GBA" });
        play.Step();
        Expect.True(session.Mode is GbaMovedMode, $"they are told, and are at {session.Mode.GetType().Name}");
        Expect.Equal("CLASSIC", session.Configuration.Get<ControlSettings>().ControlStyle, "and play by CLASSIC");
        play.Step(GameAction.Confirm);
        play.Step();
        play.Step();
        Expect.True(session.Mode is TitleMode, $"once: then the title, and not {session.Mode.GetType().Name}");
    }

    /// <summary>
    /// The menus' L, R and SELECT are the controller's own (#5227): under GBA, whose own buttons play reads, with CLASSIC's L, R
    /// and SELECT on other buttons, the controller's L, R and Select still turn the pause screen's pages and give its other
    /// button, and the buttons CLASSIC's rows have do not.
    /// </summary>
    [Check]
    public void TheMenusLRAndSelectAreTheControllersOwnUnderAnyScheme()
    {
        using GlitchPlay play = Play("gba", null, new ProjectMod("gba"));
        GameSession session = play.Session;
        Expect.Equal("gba", session.Schemes.Play.Name, "play goes by GBA");
        session.Options.Bindings[Controls.L] = ["pad:7"];
        session.Options.Bindings[Controls.R] = ["pad:8"];
        session.Options.Bindings[Controls.Select] = ["pad:5"];
        string[] menus = [Actions.MenuPageLeft.Name, Actions.MenuPageRight.Name, Actions.MenuOther.Name];
        IReadOnlySet<string> own = session.Schemes.InputsGivenBy(new HashSet<string> { "pad:9", "pad:10", "pad:4" });
        Expect.True(menus.All(own.Contains), $"the controller's L, R and Select give the menus' L, R and SELECT: {string.Join(' ', own)}");
        IReadOnlySet<string> classic = session.Schemes.InputsGivenBy(new HashSet<string> { "pad:7", "pad:8", "pad:5" });
        Expect.False(menus.Any(classic.Contains), $"CLASSIC's buttons for them do not: {string.Join(' ', classic)}");
    }
}
