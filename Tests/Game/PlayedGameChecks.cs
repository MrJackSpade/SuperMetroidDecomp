using Engine.Actors;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Settings;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Menus;
using Game.Tests.Glitches;
using Godot;
using Game.WaysToPlay;

namespace Game.Tests;

/// <summary>
/// What a check plays and reads a game with (<see cref="PlayedGame"/>) does as it says, so that a check of a mod that uses
/// it can be believed. It is played with no mod, one written here, or the project's example.
/// </summary>
public sealed class PlayedGameChecks
{
    /// <summary>The look <see cref="ModPlaying.InstallLook(InstalledMods, string)"/> installs.</summary>
    private const string Probe = "looks/probe/look.json";

    /// <summary>The example mod's look of the Landing Site.</summary>
    private const string Mist = "looks/landing_mist/look.json";

    /// <summary>A pen to draw with, over the room, as the data of a look has it.</summary>
    private const string Inked = """{ "of": "rooms", "pens": { "ink": { "depth": "overlay" } }, "code": "looks/probe/look.luau" }""";

    /// <summary>Play on an open floor with no mod in its store yet, Samus standing.</summary>
    private static GlitchPlay OnAFloor()
    {
        var play = new GlitchPlay(GlitchRoom.Open("harness_floor", 64, 16, static (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Facing.Right, projectMods: [], tasSync: false);
        play.Steps(60);
        return play;
    }

    /// <summary>Play at the Landing Site with a look of every room whose code is <paramref name="code"/> and data <paramref name="data"/>.</summary>
    /// <param name="code">The look's Luau.</param>
    /// <param name="data">The look's data.</param>
    private static ModPlaying WithALook(string code, string data = Inked)
    {
        var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, code, data));
        play.UntilInPlay();
        return play;
    }

    /// <summary>What a check that fails says; the check here fails where it does not.</summary>
    /// <param name="check">What is to fail.</param>
    private static string Failure(Action check)
    {
        try
        {
            check();
        }
        catch (CheckFailedException failed)
        {
            return failed.Message;
        }

        throw new CheckFailedException("nothing failed");
    }

    /// <summary>An action held on is pressed once, and one held already is not pressed at all: Samus jumps for a press alone.</summary>
    [Check]
    public void WhatIsHeldIsPressedOnce()
    {
        using GlitchPlay play = OnAFloor();
        int floor = play.Samus.Position.Y.Whole;
        play.HoldAlready(GameAction.Jump);
        play.Run(20, GameAction.Jump);
        Expect.Equal(floor, play.Samus.Position.Y.Whole, "she stands, for jump was held already");

        play.Steps(1);
        play.Run(10, GameAction.Jump);
        Expect.True(play.Samus.Position.Y.Whole < floor, "she jumps as it is pressed");
        play.Run(200, GameAction.Jump);
        Expect.Equal(floor, play.Samus.Position.Y.Whole, "and not again while it is held on");

        play.HoldAlready(GameAction.Pause);
        play.Step(GameAction.Pause);
        Expect.True(play.Session.Mode is PlayingMode, "a pause held already is none");
        play.Press(GameAction.Pause);
        Expect.True(play.Session.Mode is not PlayingMode, "but one pressed is, whatever was held before");
    }

    /// <summary>The control scheme's inputs are held by name, as many updates as asked.</summary>
    [Check]
    public void AnInputIsHeldByItsName()
    {
        using GlitchPlay play = OnAFloor();
        long played = play.Session.PlayedUpdates;
        int began = play.Samus.Position.X.Whole;
        play.RunInputs(30, "right");
        Expect.Equal(played + 30, play.Session.PlayedUpdates);
        Expect.True(play.Samus.Position.X.Whole > began, "she runs to the right");
        int ran = play.Samus.Position.X.Whole;
        play.RunInputs(60, "left");
        Expect.True(play.Samus.Position.X.Whole < ran, "and to the left");
    }

    /// <summary>An input held, then let go for play of another kind, is pressed anew: Samus jumps again.</summary>
    [Check]
    public void AnInputIsPressedAnewAfterOtherPlay()
    {
        using GlitchPlay play = OnAFloor();
        int floor = play.Samus.Position.Y.Whole;
        play.RunInputs(10, "jump");
        play.Steps(200);
        Expect.Equal(floor, play.Samus.Position.Y.Whole, "she has landed");
        play.RunInputs(10, "jump");
        Expect.True(play.Samus.Position.Y.Whole < floor, "she jumps again");
    }

    /// <summary>A play that cannot begin leaves nothing behind it in the runner's stage.</summary>
    [Check]
    public void APlayThatCannotBeginIsTakenAway()
    {
        int before = TestRunner.Stage.GetChildCount();
        string said = Failure(static () => _ = new ModPlaying(ModPlaying.NewGame, static mods =>
            MadeMod.Install(mods, (InstalledMods.ManifestFile, """{ "id": "made", "name": "Made", "api": 1000 }"""))));
        Expect.True(said.Contains("no mod is left out", StringComparison.Ordinal), said);
        Expect.Equal(before, TestRunner.Stage.GetChildCount());
    }

    /// <summary>What is waited for ends the wait as it comes, holding what it was told to; what never comes fails the check.</summary>
    [Check]
    public void AWaitEndsAsItIsSoOrFailsTheCheck()
    {
        using GlitchPlay play = OnAFloor();
        play.Until(session => session.Player.Position.X.Whole >= 300, GameAction.Right);
        Expect.True(play.Samus.Position.X.Whole is >= 300 and < 310, "it ends there and then");
        Expect.True(Failure(() => play.Until(static _ => false)).Contains(nameof(PlayingMode), StringComparison.Ordinal), "the failure says what was in control");
    }

    /// <summary>A look that fails on the first frame drawn.</summary>
    private const string FailsAsItIsDrawn = """
        local Probe = {}
        function Probe.draw(self)
            error("the ink is out")
        end
        return Probe
        """;

    /// <summary>A look that fails on the update it is stepped on as she runs.</summary>
    private const string FailsAsSheRuns = """
        local Probe = {}
        function Probe.step(self)
            if self:room():player():does("running") then
                error("the ink is out")
            end
        end
        return Probe
        """;

    /// <summary>A mod whose code fails stops play, and whatever is played or drawn then fails the check, saying which mod, where and why.</summary>
    [Check]
    public void AModsFailureFailsTheCheck()
    {
        using (ModPlaying drawn = WithALook(FailsAsItIsDrawn))
        {
            string said = Failure(drawn.DrawFrame);
            Expect.True(said.Contains("\"look-look-probe\"", StringComparison.Ordinal) && said.Contains("looks/probe/look.luau:3", StringComparison.Ordinal) && said.Contains("the ink is out", StringComparison.Ordinal), said);
        }

        using ModPlaying played = WithALook(FailsAsSheRuns);
        played.Run(5);
        Expect.True(Failure(() => played.Run(20, GameAction.Right)).Contains("the ink is out", StringComparison.Ordinal), "the update fails");
        played.Run(2);
    }

    /// <summary>A failure that comes of what a check does to the game itself fails the check on the next update, and that once.</summary>
    [Check]
    public void AFailureBetweenUpdatesFailsTheCheckOnTheNext()
    {
        using ModPlaying play = WithALook(FailsAsItIsDrawn);
        play.Session.DrawLooks();
        Expect.True(Failure(() => play.Step()).Contains("the ink is out", StringComparison.Ordinal), "the next update fails");
        play.Step();
    }

    /// <summary>A failure that had stopped play before is none of what a check asks for, and a mod that cannot be laid fails the check on the update after.</summary>
    [Check]
    public void AFailureIsToldOfWhatMadeIt()
    {
        using (ModPlaying play = WithALook(FailsAsItIsDrawn))
        {
            play.Session.DrawLooks();
            Expect.True(Failure(() => play.FailureOf(() => play.Run(5))).Contains("play stops at", StringComparison.Ordinal), "it was there before");
            Expect.True(Failure(() => play.FailureOf(() => play.Run(5))).Contains("No mod's failure", StringComparison.Ordinal), "and is not asked for again");
        }

        using GlitchPlay changed = OnAFloor();
        changed.InstallMade(("controls/wrong.json", """{ "name": "WRONG", "for": "nothing" }"""));
        Expect.True(Failure(() => changed.Step()).Contains("controls/wrong.json", StringComparison.Ordinal), "the first update after it is laid fails");
    }

    /// <summary>A failure a check asks for is given to it and does not fail it, and one that never comes does.</summary>
    [Check]
    public void AModsFailureIsReadWhereItIsAskedFor()
    {
        using ModPlaying play = WithALook(FailsAsSheRuns);
        Expect.True(Failure(() => play.FailureOf(() => play.Run(5))).Contains(nameof(PlayingMode), StringComparison.Ordinal), "nothing fails while she stands");
        ModFailure failure = play.FailureOf(() => play.Run(20, GameAction.Right));
        Expect.Equal(("look-look-probe", "looks/probe/look.luau", 4), (failure.Mod, failure.File, failure.Line));
        Expect.True(failure.Problem?.Contains("the ink is out", StringComparison.Ordinal) == true, $"{failure.Problem}");
    }

    /// <summary>TAS SYNC is on for the game alone and off where a mod is played with, unless the check says.</summary>
    [Check]
    public void AModIsPlayedWithTasSyncOff()
    {
        Expect.Equal((true, false, true), (Synced(null, null), Synced([], null), Synced([], true)));

        static bool Synced(ProjectMod[]? mods, bool? tasSync)
        {
            using var play = new GlitchPlay(GlitchRoom.Open("harness_sync", 32, 16, static (_, row) => row >= 14), PixelPosition.FromWhole(128, 176), Facing.Right, projectMods: mods, tasSync: tasSync);
            return new PlayerChoices(play.Session.Configuration).TasSync;
        }
    }

    /// <summary>What a frame is drawn after is held as on any update.</summary>
    [Check]
    public void WhatIsHeldIsHeldBetweenFrames()
    {
        using GlitchPlay play = OnAFloor();
        int began = play.Samus.Position.X.Whole;
        play.Frames(20, GameAction.Right);
        Expect.True(play.Samus.Position.X.Whole > began, "she runs as the frames are drawn");
    }

    /// <summary>A play given no mod has none.</summary>
    [Check]
    public void APlayGivenNoModHasNone()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        Expect.False(play.Session.Mods.Has("example"));
        play.UntilInPlay();
        Expect.True(play.LookOrNone(Mist) is null, "no look of a mod's is made");
    }

    /// <summary>The pause screen is given once it takes presses, on its map or on its equipment.</summary>
    [Check]
    public void PlayIsPausedOnEitherPage()
    {
        using GlitchPlay play = OnAFloor();
        play.Give(Equipment.MorphBall);
        PauseScreen screen = play.PauseOnEquipment();
        Expect.True(ReferenceEquals(screen, play.Session.Mode), "it is in control");
        Expect.Equal(PauseScreen.Phase.InUse, screen.Doing);
        Expect.Equal("Equipment", $"{LookReading.Read<object>(screen, "_lit")}");
        Expect.True(play.Hud is not null, "the HUD is found under it");
    }

    /// <summary>Samus has what she is given, switched on, and is filled with what she is given room for.</summary>
    [Check]
    public void SamusHasWhatSheIsGiven()
    {
        using GlitchPlay play = OnAFloor();
        Inventory inventory = play.Session.Player.Inventory;
        Expect.False(inventory.IsOn(Equipment.MorphBall));
        play.Give(Equipment.MorphBall);
        Expect.True(inventory.IsOn(Equipment.MorphBall));
        Expect.False(inventory.IsOn(Equipment.GravitySuit));
        play.Fill(15, Amounts.Missiles, Amounts.PowerBombs);
        Expect.Equal((15, 15, 0), (inventory.Amount(Amounts.Missiles), inventory.Amount(Amounts.PowerBombs), inventory.Amount(Amounts.SuperMissiles)));
        play.GiveAllEquipment();
        Expect.True(inventory.IsOn(Equipment.GravitySuit));
    }

    /// <summary>What a check puts in a room is in it, where it was put, and plays there.</summary>
    [Check]
    public void WhatIsPutInTheRoomIsThere()
    {
        using GlitchPlay play = OnAFloor();
        PixelPosition above = play.AboveSamus(60);
        Expect.True(above.Y < play.Samus.Position.Y - PixelPosition.FromWhole(0, 60).Y, "over her head");

        PixelPosition right = PixelPosition.FromWhole(400, 100);
        Enemy enemy = play.PlaceEnemy("enemies/zoomer.json", right);
        Expect.Equal(right, enemy.Position);
        Expect.True(ReferenceEquals(enemy, play.Room.Enemies.Single()), "the enemy is the room's");

        Effect effect = play.PlaceEffect("effects/dust_smoke.json", right);
        Projectile shot = play.PlaceShot("effects/ceres_debris_light.json", right);
        Pickup pickup = play.PlacePickup("pickups/missile.json", above);
        PowerBomb bomb = play.LayPowerBomb(PixelPosition.FromWhole(300, 180));
        foreach (Node placed in new Node[] { effect, shot, pickup, bomb })
            Expect.True(play.Room.IsAncestorOf(placed), $"{placed.GetType().Name} is in the room");
        Expect.Equal(PixelPosition.FromWhole(300, 180), bomb.Position);
        play.Steps(5);
    }

    /// <summary>A mod written in a check is laid over a game already played.</summary>
    [Check]
    public void AModIsLaidOverAGameInPlay()
    {
        using GlitchPlay play = OnAFloor();
        const string Added = "effects/harness_smoke.json";
        Expect.False(play.Session.Content.Has(Added), "the game has no such effect");
        play.InstallMade((Added, play.Session.Content.ReadText("effects/dust_smoke.json")));
        Expect.True(play.Session.Content.Has(Added), "the mod's is there");
        Expect.True(play.Room.IsAncestorOf(play.PlaceEffect(Added, play.AboveSamus())), "and plays");
    }

    /// <summary>A setting is changed as a menu's row changes it, and nothing else of its group is.</summary>
    [Check]
    public void ASettingIsChangedInPlay()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("example"));
        play.UntilInPlay();
        Expect.True(play.LookOrNone(Mist) is not null, "the example's look is shown while the effects are in depth");
        Dictionary<string, string> before = new(play.Session.Options.Settings) { ["DisplaySettings:Effects3D"] = "false" };
        play.Set(player => player.Effects3D = false);
        play.Frames(2);
        Expect.True(before.OrderBy(kept => kept.Key).SequenceEqual(play.Session.Options.Settings.OrderBy(kept => kept.Key)), "nothing else is changed");
        Expect.False(play.LookOrNone(Mist) is { } look && look.Node is CanvasItem { Visible: true }, "and not while they are flat");
    }

    /// <summary>A message is given as it is shown, over play.</summary>
    [Check]
    public void AMessageIsShown()
    {
        using GlitchPlay play = OnAFloor();
        ShownMessage shown = play.ShowMessage("save_completed");
        Expect.True(play.Session.Mode is MessageBoxMode, "the message is in control");
        Expect.True(play.Session.Mode.IsAncestorOf(shown), "and shown");
        Expect.True(play.HudDrawn.Count > 0, "the HUD under it draws");
    }

    /// <summary>The words of a mod's page are read as the screen has them.</summary>
    [Check]
    public void WhatIsOnAPageIsFound()
    {
        using var play = new ModPlaying(static () => new ScriptedPage("pages/example_hints.json", "example"), new ProjectMod("example", "code"));
        play.Steps(2);
        Expect.True(play.OnScreen<Label>().Any(), "the page has words");
        Expect.True(play.OnScreen<Label>().All(play.Session.Mode.IsAncestorOf), "all of them its own");
        Expect.Equal(0, play.OnScreen<MessageBox>().Count());
    }

    /// <summary>A mod's look is found by its name, with its pens, its passes, the values its code gives them and the bits it throws.</summary>
    [Check]
    public void ALooksPartsAreRead()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("example"));
        play.UntilInPlay();
        ShownLook mist = play.Look(Mist);
        Expect.Equal("mist / trail", $"{string.Join(", ", mist.Pens)} / {string.Join(", ", mist.Passes)}");
        play.Frames(10);
        float thickness = (float)mist.Pen("mist").Given("thickness");
        Expect.True(thickness > 0.4f, $"its code gives the shader its thickness, {thickness}");
        play.Frames(10);
        Expect.True((float)mist.Pen("mist").Given("thickness") > thickness, "and gives it anew each frame");

        mist.ForgetPictures();
        Expect.Equal(0, mist.Pass("trail").PicturesDrawn());
        play.Frames(1);
        Expect.True(mist.Pass("trail").PicturesDrawn() > 0, "the pass draws with the frame");

        Expect.Equal(0, play.Bits("dust").Count);
        play.Run(10, GameAction.Jump);
        play.Until(_ => play.Bits("dust").Count > 0);
        IReadOnlyList<ThrownBit> dust = play.Bits("dust");
        Expect.Equal(12, dust.Count);
        Expect.True(dust.All(bit => Math.Abs(bit.At.X - play.Samus.Position.X.Whole) < 16 && bit.Life > 0 && bit.Colours.Count > 0), "each at her feet, alive and coloured");
    }

    /// <summary>What a look names wrongly fails the check by that name, and says what there is.</summary>
    [Check]
    public void WhatALookHasNotFailsTheCheckByName()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("example"));
        play.UntilInPlay();
        Expect.True(Failure(() => play.Look("looks/none/look.json")).Contains($"looks/none/look.json, but {Mist}", StringComparison.Ordinal), "a look");
        string pen = Failure(() => play.Look(Mist).Pen("fog"));
        Expect.True(pen.Contains("\"fog\"", StringComparison.Ordinal) && pen.Contains("mist", StringComparison.Ordinal), pen);
        string pass = Failure(() => play.Look(Mist).Pass("mist"));
        Expect.True(pass.Contains("\"mist\"", StringComparison.Ordinal) && pass.Contains("trail", StringComparison.Ordinal), pass);
        Expect.True(Failure(() => _ = play.HudStage).Contains("no look", StringComparison.Ordinal), "the HUD");
    }

    /// <summary>What a pen draws is read in order, each thing by where it is, what of the picture it is and its colour, and the lights it asks for are counted.</summary>
    [Check]
    public void WhatAPenDrawsIsRead()
    {
        using ModPlaying play = WithALook("""
            local Probe = {}
            function Probe.draw(self)
                local ink = self:pen("ink")
                ink:rect(10, 20, 30, 40, 1, 0, 0, 0.5)
                ink:picture_part("areas/cells_fill.png", 5, 6, 8, 0, 8, 16)
                ink:light(50, 60, 20, 0.5)
            end
            return Probe
            """);
        LookPen ink = play.Look(Probe).Pen("ink");
        play.DrawFrame();
        IReadOnlyList<DrawnByPen> drawn = ink.Drawn();
        Expect.Equal(2, drawn.Count);
        Expect.Equal(new Rect2(10, 20, 30, 40), drawn[0].To);
        Expect.Equal(new Color(1, 0, 0, 0.5f), drawn[0].Colour);
        Expect.True(drawn[0].Picture is null, "a rectangle has no picture");
        Expect.True(drawn[1].Picture is not null, "a picture has");
        Expect.Equal((new Rect2(5, 6, 8, 16), new Rect2(8, 0, 8, 16)), (drawn[1].To, drawn[1].From));
        Expect.Equal(1, ink.LightsAsked());

        play.DrawFrame();
        Expect.True(ink.Drawn().SequenceEqual(drawn), "the same again is told to be the same");
        Expect.False(drawn[0].Equals(drawn[0] with { Colour = Colors.Blue }), "and another colour another");
    }
}
