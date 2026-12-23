using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Game.Enemies;
using Game.Settings;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// The project's mod Visor HUD (<c>Mods/visor</c>, #5311): its look is a style of the HUD in the list the player steps through; while
/// it is the one chosen the HUD is drawn in the look's picture, laid in from the display's edges, and lit a part at a time; it goes
/// on from room to room; its bar tells of a station's work, in the countdown's place and in place of the station's message where the
/// mod's option says so; and with its mod gone the choice is kept, FLOATING shown meanwhile.
/// </summary>
public sealed class VisorModChecks
{
    /// <summary>The visor's style, as it is kept.</summary>
    public const string Visor = "looks/visor/look.json";

    /// <summary>A room under a roof, where nothing wets the glass, and the door Samus comes in by.</summary>
    private const string Room = "rooms/brinstar/skree_boost.room", Entry = "ToRedTower";

    /// <summary>A room whose heat burns, and the door Samus comes in by.</summary>
    private const string HotRoom = "rooms/norfair/cathedral.room", HotEntry = "ToCathedralEntrance";

    /// <summary>A room with a station that refills missiles.</summary>
    private const string Missiles = "rooms/brinstar/green_brinstar_missile_refill.room";

    /// <summary>A new game with the mod Visor HUD alone, its style chosen and a frame drawn with it.</summary>
    /// <param name="on">The names of the mod's options to switch on; none leaves each as it comes.</param>
    private static ModPlaying Playing(params string[] on) => Playing(new ModPlaying(ModPlaying.NewGame, new ProjectMod("visor", on)));

    /// <summary>
    /// Switches TAS SYNC off, enters <see cref="Room"/>, chooses the visor's style and draws a frame two updates after, and answers
    /// the same game.
    /// </summary>
    /// <param name="play">A game just begun with the mod Visor HUD among its mods.</param>
    private static ModPlaying Playing(ModPlaying play)
    {
        play.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = false });
        // The style is chosen away from the Landing Site, whose rain would wet the glass.
        play.Enter(Room, Entry);
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = Visor });
        play.Run(2);
        play.Session.DrawLooks();
        return play;
    }

    /// <summary>The HUD over the room being played; the check fails where play shows none.</summary>
    /// <param name="play">A game in play, not in a menu or a cinematic.</param>
    private static Hud HudOf(ModPlaying play) => (Hud)(((PlayingMode)play.Session.Mode).Hud ?? throw new CheckFailedException("Play shows no HUD."));

    /// <summary>The stage the visor's look is shown on; the one before it, let go of at the end of the frame, is passed over.</summary>
    /// <param name="play">A game in play with the visor's style chosen.</param>
    private static HudStage StageOf(ModPlaying play) => HudOf(play).GetChildren().OfType<HudStage>().Single(made => !made.IsQueuedForDeletion());

    /// <summary>The value a pen's shader was last given, or nil for one never given.</summary>
    /// <param name="stage">The stage the visor's look is shown on.</param>
    /// <param name="pen">The pen's name in the look, such as <c>glass</c>; it must draw with a shader.</param>
    /// <param name="name">The name the shader knows the value by.</param>
    private static Variant Given(HudStage stage, string pen, string name) =>
        ((ShaderMaterial)((LookPen)stage.FindChild(pen, recursive: true, owned: false)).Material).GetShaderParameter(name);

    /// <summary>One of the pens of the visor's look, at whatever depth it lies.</summary>
    /// <param name="stage">The stage the visor's look is shown on.</param>
    /// <param name="pen">The pen's name in the look, such as <c>glass</c> or <c>seen</c>.</param>
    private static LookPen PenOf(HudStage stage, string pen) => (LookPen)stage.FindChild(pen, recursive: true, owned: false);

    /// <summary>The visor is the last of the HUD's styles, named VISOR; a step on from it is the first, CLASSIC, and a step back is the visor again.</summary>
    [Check]
    public void TheVisorIsAStyleTheGamesOwnAreSteppedOnTo()
    {
        using ModPlaying play = Playing();
        HudStyles styles = HudStyles.Of(play.Session);
        Expect.Equal(Visor, styles.All(play.Session)[^1].Name);
        Expect.Equal("VISOR", styles.All(play.Session)[^1].Words);
        Expect.Equal(Visor, styles.Chosen(play.Session));
        styles.Step(play.Session, 1);
        Expect.Equal(HudStyles.Classic, styles.Chosen(play.Session));
        styles.Step(play.Session, -1);
        Expect.Equal(Visor, play.Session.Configuration.Get<DisplaySettings>().HudStyle);
    }

    /// <summary>With the visor chosen and its mod not installed, FLOATING is the style shown while the setting still holds the visor.</summary>
    [Check]
    public void AStyleWhoseModIsNotThereIsKeptAndFloatingShownMeanwhile()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("hud_floor", 32, 16, (_, row) => row >= 14), Engine.Shared.PixelPosition.FromWhole(256, 176), Rebirth.Shared.Facing.Right);
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = Visor });
        play.Steps(2);
        Expect.Equal(HudStyles.Floating, HudStyles.Of(play.Session).Chosen(play.Session));
        Expect.Equal(Visor, play.Session.Configuration.Get<DisplaySettings>().HudStyle);
    }

    /// <summary>
    /// Chosen anew, the visor has the HUD's pictures in its own and lights its four parts one after another, her energy first. The
    /// same stage goes on into the next room, all lit; choosing FLOATING lets it go and puts the HUD back.
    /// </summary>
    [Check]
    public void TheHudIsDrawnInTheLooksPictureAndLitAPartAtATimeAndGoesOnFromRoomToRoom()
    {
        using ModPlaying play = Playing();
        Hud hud = HudOf(play);
        // Chosen anew, it powers on from now.
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyles.Classic });
        play.Run(1);
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = Visor });
        play.Run(2);
        play.Session.DrawLooks();
        // The one before is let go of at the end of the frame, and there are none in a check.
        HudStage stage = hud.GetChildren().OfType<HudStage>().Single(made => !made.IsQueuedForDeletion());
        Expect.True(stage.FindChild("Canvas", recursive: true, owned: false)?.GetParent() == stage.Drawn, "the HUD's pictures are laid in the look's picture");
        // Her energy, what is carried and the map, and the name of the area she is in.
        Expect.Equal(4f, (float)Given(stage, "glass", "part_count"));
        // Two updates in, her energy has begun to power on, and what is carried, 0.14 of a second after it, has not.
        Expect.True(((Vector4)Given(stage, "glass", "shown_0")).X > 0, "her energy powers on first");
        Expect.Equal(0f, ((Vector4)Given(stage, "glass", "shown_1")).X);
        HudFacts facts = hud.Facts;
        Expect.Equal(facts.View.X + 2, facts.Parts[0].X);
        Expect.Equal(2.0, facts.Parts[0].Y);

        play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        play.Run(60);
        play.Session.DrawLooks();
        Expect.True(hud == HudOf(play) && stage.IsInsideTree() && !stage.IsQueuedForDeletion(), "the look goes on in the next room");
        Expect.Equal(1f, ((Vector4)Given(stage, "glass", "shown_2")).X);

        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyles.Floating });
        play.Run(2);
        play.Session.DrawLooks();
        Expect.True(stage.IsQueuedForDeletion() && hud.FindChild("Canvas", recursive: true, owned: false).GetParent() == hud, "with FLOATING chosen the look goes and the HUD is laid where it was");
    }

    /// <summary>In an escape, a station's bar stands in the countdown's place while it shows, and tells that the work is done in place of the message only with the option on, never under TAS SYNC.</summary>
    [Check]
    public void AStationsBarStandsInTheCountdownsPlaceAndTellsInPlaceOfTheMessageWithTheOptionOn()
    {
        foreach ((bool on, bool held) in new[] { (true, false), (false, false), (true, true) })
        {
            using ModPlaying play = Playing(on ? ["station_bar_tells"] : []);
            play.Enter(Missiles, "ToGreenBrinstarFirefleas");
            GameSession session = play.Session;
            session.Configuration.Update<PlaySettings>(group => group with { TasSync = held });
            session.Player.Inventory.SetCapacity(Data.Amounts.Missiles, 10);
            session.Player.Inventory.Restore(Data.Amounts.Missiles, 2);
            session.Service<Escape>().Begin(18000);
            Frames(play, 30);
            Hud hud = HudOf(play);
            var timer = (Node2D)hud.FindChild("Timer", recursive: true, owned: false);
            Expect.True(timer.IsVisibleInTree(), "the countdown shows before the work");
            session.Player.Position = Engine.Shared.PixelPosition.FromWhole(130, 150);
            bool worked = false, rested = false, message = false;
            for (int update = 0; update < 900 && !message; update++)
            {
                session.Step(worked ? GameInput.None : new GameInput([GameAction.Left], []));
                session.DrawLooks();
                message = session.Mode is MessageBoxMode;
                worked |= session.Player.State is UsingStationState;
                rested |= !timer.Visible;
            }

            Expect.True(worked, "the station worked");
            Expect.True(rested, "the countdown rested while the bar showed");
            Expect.Equal(!on || held, message);
            if (!message)
                Expect.True(timer.Visible, "the countdown shows again once the bar is gone");
        }
    }

    /// <summary>
    /// As pull request #5312 has it, a map station's map lies under its bar while it works: what she has is told as hers and every other
    /// cell the station charts by how far it lies from the station, all lit once the bar is full; it is a part of the glass that powers
    /// off with the bar and gives way to the map the HUD always shows. The bar keeps to the display's middle, under the strip's icons
    /// where they have it. A station that reveals no map shows none.
    /// </summary>
    [Check]
    public void AMapStationsMapComesInUnderItsBar()
    {
        foreach (WeaponSelectStyle weapon in new[] { WeaponSelectStyle.Modern, WeaponSelectStyle.Classic })
        {
            using ModPlaying play = Playing("station_bar_tells");
            GameSession session = play.Session;
            session.Configuration.Update<DisplaySettings>(group => group with { WeaponSelect = weapon });
            Engine.World.Room room = play.Enter("rooms/crateria/crateria_map.room", "ToPreMapFlyway");
            Engine.World.Area area = Engine.World.AreaMaps.Of(session, "areas", "crateria");
            session.Progress.MarkExplored("crateria", area.Cells[0].Place.X, area.Cells[0].Place.Y);
            HudStage stage = StageOf(play);
            LookPen map = PenOf(stage, "map");
            Frames(play, 2);
            HudFacts facts = HudOf(play).Facts;
            var reaches = new List<float>();
            int shown = 0, most = 0, hers = 0;
            bool gone = false;
            for (int update = 0; update < 900 && !gone; update++)
            {
                session.Step(shown > 0 || session.Player.State is UsingStationState ? GameInput.None : new GameInput([GameAction.Right], []));
                session.DrawLooks();
                float under = (float)Given(stage, "glass", "under_part");
                List<Color> cells = TintsOf(map);
                if (under < 0)
                {
                    Expect.Equal(0, cells.Count);
                    gone = shown > 0;
                    continue;
                }

                // What she has is as it was when the station began.
                if (shown++ == 0)
                    hers = area.Cells.Count(cell => !cell.Secret && session.Progress.IsExplored("crateria", cell.Place.X, cell.Place.Y));
                Expect.Equal(4f, under);
                Expect.Equal(5f, (float)Given(stage, "glass", "part_count"));
                Vector4 bar = (Vector4)Given(stage, "glass", "part_3"), lies = (Vector4)Given(stage, "glass", "part_4");
                double middle = (bar.X + bar.Z) / 2, top = bar.Y * facts.View.Height + 6;
                Expect.True(Math.Abs(middle - 0.5) < 0.01 && Math.Abs((lies.X + lies.Z) / 2 - 0.5) < 0.01, "both keep to the display's middle");
                Expect.True(Math.Abs(top - (weapon == WeaponSelectStyle.Modern ? facts.Top.Y + 16 : facts.Parts[1].Y + facts.Parts[1].Height + 2)) < 0.01, $"{weapon}: the bar lies {top} down");
                Expect.Equal(((Vector4)Given(stage, "glass", "shown_3")).Y, ((Vector4)Given(stage, "glass", "shown_4")).Y);
                if (cells.Count == 0)
                    continue;
                most = Math.Max(most, cells.Count);
                reaches.Add((float)Given(stage, "map", "reach"));
                if (cells.Count == most && most == area.Cells.Count(cell => !cell.Secret))
                {
                    Expect.Equal(hers, cells.Count(cell => cell.R > 0));
                    if (reaches[^1] == reaches.Max() && session.Progress.Has("map revealed: crateria"))
                        Expect.True(cells.All(cell => cell.R > 0 || cell.G * 256 < reaches[^1]), "every cell is lit once the station is done");
                }
            }

            Expect.True(gone, "the map came and went");
            Expect.Equal(area.Cells.Count(cell => !cell.Secret), most);
            Expect.True(reaches.Zip(reaches.Skip(1)).All(two => two.First <= two.Second) && reaches[0] < 5 && reaches[^1] > 30, $"its cells light outward, from {reaches[0]} to {reaches[^1]}");
            Expect.True(session.Progress.Has("map revealed: crateria"), "the station did its work");
        }

        using ModPlaying other = Playing("station_bar_tells");
        other.Enter(Missiles, "ToGreenBrinstarFirefleas");
        other.Session.Player.Inventory.SetCapacity(Data.Amounts.Missiles, 10);
        other.Session.Player.Position = Engine.Shared.PixelPosition.FromWhole(130, 150);
        bool worked = false;
        for (int update = 0; update < 300; update++)
        {
            other.Session.Step(worked ? GameInput.None : new GameInput([GameAction.Left], []));
            other.Session.DrawLooks();
            worked |= other.Session.Player.State is UsingStationState;
            Expect.Equal(-1f, (float)Given(StageOf(other), "glass", "under_part"));
        }

        Expect.True(worked, "the missile station worked");
    }

    /// <summary>The tint of each picture and each letter a pen drew last.</summary>
    private static List<Color> TintsOf(LookPen pen)
    {
        var drawn = (System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!;
        return [.. drawn.Cast<object>().Where(each => each.GetType().GetProperty("Tint") is not null).Select(each => (Color)each.GetType().GetProperty("Tint")!.GetValue(each)!)];
    }

    /// <summary>The glass's edges warn as pull request #5095 has them: of heat that burns her while it does, dying away after; and its corners are dark with DARK CORNERS on alone.</summary>
    [Check]
    public void TheGlassWarnsOfHeatAndItsCornersAreDarkWithTheOptionOn()
    {
        foreach (bool dark in new[] { true, false })
        {
            using ModPlaying play = Playing(dark ? ["dark_corners"] : []);
            HudStage stage = StageOf(play);
            Expect.Equal(dark ? 1f : 0f, (float)Given(stage, "corners", "strength"));
            Expect.Equal(0f, (float)Given(stage, "corners", "heat"));
            play.Enter(HotRoom, HotEntry);
            Frames(play, 30);
            Expect.True((float)Given(stage, "corners", "heat") > 0.7f, "the heat that burns her shows in full");
            play.Enter(Room, Entry);
            Frames(play, 40);
            Expect.Equal(0f, (float)Given(stage, "corners", "heat"));
        }
    }

    /// <summary>As pull request #5397 has it, a message's band darkens the display's corners with DARK CORNERS on alone; with the game's own styles it does whatever the option.</summary>
    [Check]
    public void AMessagesBandDarkensTheCornersWithTheOptionOn()
    {
        foreach ((bool dark, string style, bool darkens) in new[] { (true, Visor, true), (false, Visor, false), (false, HudStyles.Floating, true) })
        {
            using ModPlaying play = Playing(dark ? ["dark_corners"] : []);
            GameSession session = play.Session;
            session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style });
            MessageBoxStyle box = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile);
            var band = (VisorBand)session.Definition.ShowsMessage(session, "missile_recharge_completed", asks: false, box)!;
            Expect.Equal(style == Visor, band.Curve > 0);
            TestRunner.Stage.AddChild(band);
            band.Open(112, 20, 20);
            for (int update = 0; update < 60; update++)
                band.Step();
            band._Draw();
            Expect.True(band.GetNode<ColorRect>("Band").Visible, "the band shows");
            Expect.Equal(darkens, band.GetNode<VisorCorners>("Corners").Visible, $"{style}, dark corners {dark}");
            band.Free();
        }
    }

    /// <summary>A hit at low energy, as pull request #5097 has it, tears the HUD for three updates, and then has the map drop out for two and power on again.</summary>
    [Check]
    public void AHitAtLowEnergyTearsTheHudAndDropsTheMapOut()
    {
        using ModPlaying play = Playing();
        HudStage stage = StageOf(play);
        Frames(play, 60);
        play.Session.Player.Inventory.Spend(Inventory.Energy, 80);
        Player samus = play.Session.Player;
        samus.TakeHit(new Engine.Shared.Hit(1, Engine.Shared.HitSide.Enemies, new Engine.Shared.HitKind("contact")), samus.GetChildren().OfType<Engine.Collision.Collider>().First());
        var tears = new List<float>();
        var map = new List<float>();
        for (int update = 0; update < 8; update++)
        {
            Frames(play, 1);
            tears.Add((float)Given(stage, "glass", "tear"));
            map.Add(((Vector4)Given(stage, "glass", "shown_2")).X);
        }

        Expect.Equal(3, tears.Count(tear => tear > 0));
        Expect.True(tears[0] > tears[1] && tears[1] > tears[2], "the tear fades");
        Expect.Equal("1 1 1 0 0 0", string.Join(" ", map.Take(6)));
        Expect.True(map[6] is > 0 and < 1, "the map powers on again");
    }

    /// <summary>As pull request #5111 has it, each new second of the countdown clicks its light bright for two updates.</summary>
    [Check]
    public void EachNewSecondOfTheCountdownClicksItsLightBright()
    {
        using ModPlaying play = Playing();
        HudStage stage = StageOf(play);
        play.Session.Service<Escape>().Begin(18000);
        Frames(play, 90);
        var bright = new List<bool>();
        for (int update = 0; update < 180; update++)
        {
            Frames(play, 1);
            bright.Add(((Vector4)Given(stage, "glass", "shown_3")).Z > 1.5f);
        }

        Expect.Equal(6, bright.Count(lit => lit));
    }

    /// <summary>As pull request #5094 has it, at her death the power browns out twice, the map powers off, then her energy, its last dot lingering, as the glass darkens to a lens over the game's covers, which comes away as her suit breaks up.</summary>
    [Check]
    public void AtHerDeathTheHudPowersDownAndTheGlassComesAway()
    {
        using ModPlaying play = Playing("dark_corners");
        HudStage stage = StageOf(play);
        Hud hud = HudOf(play);
        Frames(play, 90);
        LookPen lens = PenOf(stage, "lens"), corners = PenOf(stage, "corners");
        var canvas = (HudCanvas)hud.FindChild("Canvas", recursive: true, owned: false);
        int figures = canvas.Shown.Count, rolled = 0;
        Expect.Equal(1f, (float)Given(stage, "lens", "strength"));
        Inventory inventory = play.Session.Player.Inventory;
        inventory.Spend(Inventory.Energy, inventory.Amount(Inventory.Energy));
        play.Until(static session => session.Mode is DeathMode);
        var bright = new List<float>();
        var energy = new List<float>();
        var map = new List<float>();
        var off = new List<float>();
        int ending = 0;
        for (int update = 1; play.Session.Mode is DeathMode; update++)
        {
            play.Session.DrawLooks();
            Expect.False(corners.Visible);
            energy.Add(((Vector4)Given(stage, "glass", "shown_0")).X);
            bright.Add(((Vector4)Given(stage, "glass", "shown_0")).Z);
            map.Add(((Vector4)Given(stage, "glass", "shown_2")).X);
            off.Add((float)Given(stage, "lens", "off"));
            if (canvas.Shown.Count < figures)
                rolled = update;
            if (hud.Facts.Death!.EndingFor is { } gone)
            {
                ending++;
                Expect.Equal(gone < 40, lens.Visible, $"{gone} updates into her suit's breaking up");
            }

            play.Run(1);
        }

        Expect.Equal("4 5 6 10 11 12", string.Join(" ", Enumerable.Range(1, 12).Where(update => bright[update - 1] > 0.5f)));
        Expect.Equal((1f, 0f), (map[12 - 1], map[18 - 1]));
        Expect.True(energy[22 - 1] == 1 && energy[41 - 1] is > 0 and < 1 && energy[42 - 1] == 0, "her energy powers off last, to a dot that lingers");
        Expect.Equal((0f, 1f), (off[12 - 1], off[34 - 1]));
        Expect.True(ending > 40, "the visor came away");
        Expect.True(rolled is > 20 and <= 26, $"her energy's figures roll on to nought as she dies, over {rolled} updates of it");
    }

    /// <summary>As pull request #5094 has it, the room goes out of focus as it dims for a pause, and a line sweeps down the glass as the pause's screen comes on; in play neither is drawn, and nothing is read.</summary>
    [Check]
    public void TheRoomGoesOutOfFocusAsAPauseComesOnAndALineSweepsTheGlass()
    {
        using ModPlaying play = Playing();
        HudStage stage = StageOf(play);
        LookPen seen = PenOf(stage, "seen");
        Hud hud = HudOf(play);
        Expect.False(seen.Visible, "nothing is read of the room in play");
        play.Session.Step(new GameInput([GameAction.Pause], [GameAction.Pause]));
        var blur = new List<float>();
        var sweep = new List<float>();
        for (int update = 0; update < 60; update++)
        {
            play.Session.DrawLooks();
            HudPause? pause = hud.Facts.Pause;
            Expect.Equal(pause is { Dimmed: > 0 }, seen.Visible);
            if (seen.Visible)
                blur.Add((float)Given(stage, "seen", "blur"));
            if (pause is { Shown: > 0 and < 1 })
                sweep.Add((float)Given(stage, "sweep", "sweep"));
            play.Run(1);
        }

        Expect.True(blur[0] is > 0 and < 0.5f && blur[^1] == 1 && blur.Zip(blur.Skip(1)).All(two => two.First <= two.Second), "the room goes out of focus");
        Expect.True(sweep.Count > 2 && sweep.Zip(sweep.Skip(1)).All(two => two.First <= two.Second) && sweep[0] < 0.3f && sweep[^1] > 0.7f, "the line sweeps down");
    }

    /// <summary>As pull request #5397 has it, heat that burns her fogs the glass, the room beneath it blurred, under the glass's corners and warnings; and once her suit keeps it out nothing shows of it and nothing is read of the room.</summary>
    [Check]
    public void HeatFogsTheGlassUnderItsCornersAndHeatKeptOutShowsNothing()
    {
        using ModPlaying play = Playing();
        HudStage stage = StageOf(play);
        LookPen seen = PenOf(stage, "seen");
        play.Enter(HotRoom, HotEntry);
        Frames(play, 30);
        Expect.True(seen.Visible && (float)Given(stage, "seen", "fog") is > 0.34f and < 0.71f, "the glass fogs");
        LookPen corners = PenOf(stage, "corners");
        Expect.True(corners.GetParent() == seen.GetParent() && seen.GetIndex() < corners.GetIndex(), "the fog lies under the corners and the warnings");
        play.Session.Player.Inventory.Grant(Data.Equipment.VariaSuit);
        Frames(play, 60);
        Expect.False(seen.Visible, "nothing is read of the room once the fog is gone");
        Expect.Equal(0f, (float)Given(stage, "corners", "heat"));
        Expect.True(Given(stage, "corners", "shield").VariantType == Variant.Type.Nil, "no line is held for heat kept out");
    }

    /// <summary>As pull request #5101 has it, the visor names the area she comes into, once, and a station as she enters its room, whenever she does, each for three seconds; the glass shows them with VISOR NAMES on alone.</summary>
    [Check]
    public void TheVisorNamesAnAreaOnceAndAStationEachTimeSheEntersItsRoom()
    {
        foreach (bool on in new[] { true, false })
        {
            using ModPlaying play = Playing(on ? ["visor_names"] : []);
            HudStage stage = StageOf(play);
            Expect.Equal(on ? 1f : 0f, (float)Given(stage, "glass", "names"));
            Expect.Equal(3f, (float)Given(stage, "glass", "names_part"));
            // Coming into the area, the name shows for its time and goes.
            Frames(play, 170);
            Expect.Equal((3f, 1f), ((float)Given(stage, "glass", "names_part"), ((Vector4)Given(stage, "glass", "shown_3")).Y));
            Frames(play, 20);
            Expect.Equal(-1f, (float)Given(stage, "glass", "names_part"));
            // Another room of the area is not named; one with a station is, with the area's name under it, on a third line.
            play.Enter("rooms/brinstar/big_pink.room", "ToBigPinkSaveRoom");
            Frames(play, 10);
            Expect.Equal(-1f, (float)Given(stage, "glass", "names_part"));
            foreach (int _ in new[] { 1, 2 })
            {
                play.Enter(Missiles, "ToGreenBrinstarFirefleas");
                Frames(play, 10);
                Expect.Equal(3f, (float)Given(stage, "glass", "names_part"));
                var part = (Vector4)Given(stage, "glass", "part_3");
                double tall = (part.W - part.Y) * HudOf(play).Facts.View.Height;
                // There is room for it between where her energy ends and the map on one line.
                Expect.True(Math.Abs(tall - (5 + 8 + 12 + 12)) < 0.01, $"the name and the area's under it are {tall} high with their light");
                play.Enter(Room, Entry);
                Frames(play, 1);
            }
        }
    }

    /// <summary>As pull request #5333 has it, with the weapon readout her energy's light ends where her energy is drawn, further along with tanks, reserves and AUTO, and a name stands clear of it.</summary>
    [Check]
    public void HerEnergysLightEndsWhereItIsDrawnAndANameStandsClearOfIt()
    {
        var ends = new List<double>();
        foreach ((int tanks, int reserves, bool auto) in new[] { (0, 0, false), (0, 4, false), (7, 4, false), (7, 4, true) })
        {
            using ModPlaying play = Playing("visor_names");
            Inventory inventory = play.Session.Player.Inventory;
            inventory.SetCapacity(Inventory.Energy, 99 + 100 * tanks);
            inventory.SetCapacity(Data.Amounts.ReserveEnergy, 100 * reserves);
            if (auto)
                inventory.Grant(Data.Equipment.ReserveTank);
            Frames(play, 2);
            HudStage stage = StageOf(play);
            HudFacts facts = HudOf(play).Facts;
            double reach = facts.Energy.Tanks.Concat(facts.Energy.Figures).Concat(facts.Energy.Reserves).Append(facts.Energy.Auto ?? facts.Energy.Figures[1]).Max(each => each.X + each.Width);
            // Each part's light reaches six pixels past it.
            var energy = (Vector4)Given(stage, "glass", "part_0");
            ends.Add(energy.Z * facts.View.Width + facts.View.X - 6);
            Expect.True(Math.Abs(ends[^1] - Math.Min(reach, facts.Parts[0].X + facts.Parts[0].Width)) < 0.01, $"her energy's light ends at {ends[^1]}, and her energy at {reach}");
            Expect.Equal(3f, (float)Given(stage, "glass", "names_part"));
            Expect.True(((Vector4)Given(stage, "glass", "part_3")).X * facts.View.Width + facts.View.X >= reach + 5.99, "the name's light stands clear of her energy's end and its light");
        }

        Expect.True(ends.Zip(ends.Skip(1)).All(two => two.First < two.Second), string.Join(" ", ends));
    }

    /// <summary>As pull request #5333 has it, with the weapon readout off a name stands at the top while she carries nothing, a little lower than in the readout's, and under the icons once she carries something.</summary>
    [Check]
    public void ANameStandsAtTheTopUntilTheStripShowsAnItem()
    {
        foreach ((WeaponSelectStyle weapon, bool carries, int down) in new[]
        {
            (WeaponSelectStyle.Modern, false, 18), (WeaponSelectStyle.Modern, true, 18), (WeaponSelectStyle.Classic, false, 20), (WeaponSelectStyle.Classic, true, 44),
        })
        {
            using ModPlaying play = Playing("visor_names");
            play.Session.Configuration.Update<DisplaySettings>(group => group with { WeaponSelect = weapon });
            if (carries)
                play.Session.Player.Inventory.SetCapacity(Data.Amounts.Missiles, 5);
            Frames(play, 2);
            // The part begins two pixels over the name, and its light six over that.
            double top = ((Vector4)Given(StageOf(play), "glass", "part_3")).Y * HudOf(play).Facts.View.Height + 8;
            Expect.True(Math.Abs(top - down) < 0.01, $"{weapon}, carrying {carries}: {top} down");
        }
    }

    /// <summary>As pull request #5333 has it, a name goes at once as she leaves the room it was shown in, and each of its letters lies over a dark edge and shadow, fourteen copies of it drawn before any letter.</summary>
    [Check]
    public void ANameLiesOverItsShadowAndGoesAsSheLeavesTheRoom()
    {
        using ModPlaying play = Playing("visor_names");
        HudStage stage = StageOf(play);
        Frames(play, 40);
        Expect.Equal(3f, (float)Given(stage, "glass", "names_part"));
        List<Color> drawn = TintsOf(PenOf(stage, "marks"));
        Color[] dark = [.. drawn.Where(tint => tint.IsEqualApprox(new Color(0, 0, 0, 0.6f)))];
        // BRINSTAR, whole by now.
        Expect.Equal(14 * 8, dark.Length);
        Expect.True(drawn.TakeLast(8).All(tint => tint == Colors.White) && drawn.Take(drawn.Count - 8).TakeLast(dark.Length).SequenceEqual(dark), "its letters lie over all of its dark");
        play.Enter("rooms/brinstar/big_pink.room", "ToBigPinkSaveRoom");
        Frames(play, 1);
        Expect.Equal(-1f, (float)Given(stage, "glass", "names_part"));
    }

    /// <summary>As pull request #5333 has it, the map's chime is heard as the last letter of a place's name settles, once, or at once with REDUCED MOTION; and with VISOR NAMES off nothing is.</summary>
    [Check]
    public void ASoundLandsWithTheNameAsItReadsWhole()
    {
        foreach ((bool on, bool still, int at) in new[] { (true, false, 31), (true, true, 2), (false, false, -1) })
        {
            using ModPlaying play = Playing(on ? ["visor_names"] : []);
            play.Session.Configuration.Update<DisplaySettings>(group => group with { ReducedMotion = still });
            play.Session.Sounds.TakeMade();
            var heard = new List<(int Update, float Gain)>();
            // The name came up in the first of the two updates the style has been shown for.
            for (int update = 2; update < 120; update++)
            {
                Frames(play, 1);
                heard.AddRange(play.Session.Sounds.TakeMade().Where(made => made.Sound is not null).Select(made => (update, made.Gain)));
            }

            Expect.Equal(at < 0 ? "" : $"({at}, {2.4f})", string.Join(" ", heard), $"names {on}, still {still}");
        }
    }

    /// <summary>
    /// As pull request #5101 has it, the visor names a boss alone, once, as it has shown itself for a moment once it has risen to
    /// fight: Kraid not under the floor, Phantoon as he fades in, a Torizo not in its seat, and Mother Brain not in her tank.
    /// </summary>
    [Check(SplitsCases = true)]
    public void TheVisorNamesABossOnceAsItShowsItself()
    {
        int played = 0;
        foreach ((string room, string entry, (int X, int Y)? stands, bool bombs, bool named) in new (string, string, (int, int)?, bool, bool)[]
        {
            ("brinstar/kraid", "ToKraidEyeDoor", null, false, true), ("brinstar/spore_spawn", "ToSporeSpawnKihunters", null, false, true),
            ("crateria/bomb_torizo", "ToFlyway", null, false, false), ("crateria/bomb_torizo", "ToFlyway", null, true, true),
            ("maridia/botwoon", "ToBotwoonHallway", null, false, true), ("maridia/draygon", "ToThePrecious", (256, 400), false, true),
            ("norfair/crocomire", "ToCrocomireSpeedway", (1000, 150), false, true), ("norfair/golden_torizo", "ToScrewAttack", null, false, true),
            ("norfair/ridley", "ToLowerNorfairFarming", null, false, true), ("tourian/mother_brain", "ToRinkaShaft", null, false, false),
            ("wrecked_ship/phantoon", "ToBasement", null, false, true),
        })
        {
            if (!CheckShard.Takes(played++))
                continue;
            using ModPlaying play = Playing("visor_names");
            play.Session.Service<Game.Assists.TesterAssists>().Settings.Invincible = true;
            HudStage stage = StageOf(play);
            Engine.World.Room entered = play.Enter($"rooms/{room}.room", entry);
            if (stands is { } at)
                play.Session.Player.Position = Engine.Shared.PixelPosition.FromWhole(at.X, at.Y);
            if (bombs)
                play.Session.Player.Inventory.Grant(Data.Equipment.Bombs);
            Engine.World.Objects.BossEncounter fight = entered.Objects.OfType<Engine.World.Objects.BossEncounter>().Single();
            Enemy boss = fight.GetNode<Enemy>(fight.Boss);
            // Crocomire waits beyond the view until she drives it on.
            if (boss is Crocomire)
                boss.Position = Engine.Shared.PixelPosition.FromWhole(960, boss.Position.Y.Whole);
            // The name of an area other than the one she was in shows as she comes in, and the boss's after it or in its place.
            bool anew = entered.Area != "brinstar";
            var shows = new List<int>();
            var gains = new List<float>();
            play.Session.Sounds.TakeMade();
            Vector4? was = null;
            for (int update = 1; update < 2500; update++)
            {
                Frames(play, 1);
                gains.AddRange(play.Session.Sounds.TakeMade().Where(made => made.Sound is not null).Select(made => made.Gain));
                Vector4? now = (float)Given(stage, "glass", "names_part") >= 0 ? (Vector4)Given(stage, "glass", "part_3") : null;
                if (now is { } part && now != was)
                {
                    shows.Add(update);
                    double tall = (part.W - part.Y) * HudOf(play).Facts.View.Height;
                    if (update > 1 || !anew)
                        Expect.True(boss.HasRisenToFight && Math.Abs(tall - (5 + 8 + 12)) < 0.01, $"{room}: named risen, alone, on one line, {tall} high with its light");
                }

                was = now;
            }

            Expect.True(shows.Count == (anew ? 1 : 0) + (named ? 1 : 0) && (!anew || shows[0] == 1), $"{room}: names came up on updates {string.Join(" ", shows)}; the boss is at {boss.Position}, her at {play.Session.Player.Position}");
            // The area's chime, and the boss's rumble, louder.
            float[] sounds = [.. anew ? [2.4f] : Array.Empty<float>(), .. named ? [5.5f] : Array.Empty<float>()];
            Expect.Equal(string.Join(" ", sounds), string.Join(" ", gains), room);
        }
    }

    /// <summary>The glass shows each part as far from its place as the game says it has moved: her energy and what is carried, the map and the name, as she jumps and is hit, and each in its place at rest.</summary>
    [Check]
    public void ThePartsLieAsFarFromTheirPlacesAsTheGameSays()
    {
        using ModPlaying play = Playing("visor_names");
        HudStage stage = StageOf(play);
        Frames(play, 40);
        Player samus = play.Session.Player;
        samus.TakeHit(new Engine.Shared.Hit(1, Engine.Shared.HitSide.Enemies, new Engine.Shared.HitKind("contact")), samus.GetChildren().OfType<Engine.Collision.Collider>().First());
        var moves = new List<HudMoved>();
        for (int update = 0; update < 90; update++)
        {
            play.Session.Step(update < 20 ? new GameInput([GameAction.Jump], update == 0 ? [GameAction.Jump] : []) : GameInput.None);
            play.Session.DrawLooks();
            HudMoved moved = HudOf(play).Facts.Moved;
            moves.Add(moved);
            Expect.Equal(new Vector4((float)moved.Energy.X, (float)moved.Energy.Y, (float)moved.Middle.X, (float)moved.Middle.Y), (Vector4)Given(stage, "glass", "moved_0"), $"update {update}");
            Expect.Equal(3f, (float)Given(stage, "glass", "names_part"));
            Expect.Equal(new Vector4((float)moved.Map.X, (float)moved.Map.Y, (float)moved.Middle.X, (float)moved.Middle.Y), (Vector4)Given(stage, "glass", "moved_2"), $"update {update}");
        }

        Expect.True(moves.Distinct().Count() > 5 && moves[^1] == new HudMoved(new HudShift(0, 0), new HudShift(0, 0), new HudShift(0, 0)), string.Join(" ", moves.Distinct()));
    }

    /// <summary>What the game works out of the HUD the mod holds none of: no script of its own of her energy's roll or of the HUD's motion, no area or boss it names by itself, no letters a name is scrambled in, and no words of a name.</summary>
    [Check]
    public void TheVisorHoldsNoWorkingOutOfTheGames()
    {
        string look = RepositoryFolder.Of("Mods/visor/Release/looks/visor");
        string[] scripts = [.. Directory.GetFiles(look, "*.luau").Select(Path.GetFileName).Order(StringComparer.Ordinal)!];
        Expect.Equal("bar.luau cues.luau death.luau download.luau drops.luau energy.luau names.luau optics.luau visor.luau", string.Join(" ", scripts));
        var wrong = new List<string>();
        foreach ((string script, string[] none) in new[]
        {
            ("names.luau", new[] { "ABCDEFXZ", "pause_area", "enemies()", "stations", "width_of", "lettering/", "typed" }), ("energy.luau", ["updates", "smooth"]),
            ("visor.luau", ["CLICK", "// 100", "on_ground() and", "* near", "died_at"]),
        })
        {
            string code = File.ReadAllText(Path.Combine(look, script));
            wrong.AddRange(none.Where(each => code.Contains(each, StringComparison.Ordinal)).Select(each => $"{script} has {each}"));
        }

        foreach (string language in Directory.GetFiles(RepositoryFolder.Of("Mods/visor/Release/languages"), "*.json"))
            wrong.AddRange(System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(language))!.Keys
                .Where(name => !name.StartsWith("station_", StringComparison.Ordinal) && name != "hud_style_visor").Select(name => $"{Path.GetFileName(language)} has {name}"));
        Expect.Equal("", string.Join("\n", wrong));
    }

    /// <summary>As pull request #5104 has it, rain gathers on the glass as beads and runs, each drawn by itself with the pen that reads the room; out of the rain they dry away, and nothing is read any more; and the game's rain falls as it did.</summary>
    [Check]
    public void RainGathersOnTheGlassAndDriesAwayOutOfIt()
    {
        using ModPlaying play = Playing();
        Hud hud = HudOf(play);
        HudStage stage = StageOf(play);
        LookPen seen = PenOf(stage, "seen");
        Expect.False(seen.Visible, "the glass is dry where no rain falls");
        Engine.World.Room landing = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        Frames(play, 900);
        Expect.True(landing.GetNodeOrNull("Rain") is Engine.World.Effects.ParticleRain, "the game's rain is made and falls");
        Vector4[] beads = BeadsOf(seen);
        Expect.True(seen.Visible && beads.Length is > 10 and <= 60, $"{beads.Length} beads on the glass");
        Expect.True(beads.All(bead => bead.X == MathF.Round(bead.X) && bead.Y == MathF.Round(bead.Y) && bead.Y < hud.Facts.View.Height + 10), "each on a pixel of the game's");
        Expect.True(beads.Max(bead => bead.Z) > 2.5f && beads.Min(bead => bead.Z) < 1.5f, "large and small");

        play.Enter(Room, Entry);
        Frames(play, 600);
        Expect.True(BeadsOf(seen).Length < beads.Length, "they dry away");
        Frames(play, 1500);
        Expect.False(seen.Visible, "nothing is read of the room once the glass is dry");
    }

    /// <summary>Rain gathers on the glass while it falls on the room, whichever look draws it there: with a mod's look beside it that takes the rain's place and asks for no other.</summary>
    [Check]
    public void RainGathersOnTheGlassWithAModsRain()
    {
        using ModPlaying play = Playing(new ModPlaying(ModPlaying.NewGame, new ProjectMod("visor"), static mods => ModPlaying.InstallLook(mods, "return { load_particle_rain = function(self, rain) end }")));
        Engine.World.Room landing = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        Frames(play, 400);
        Expect.True(landing.GetNodeOrNull("Rain") is null, "the game's rain is not made");
        LookPen seen = PenOf(StageOf(play), "seen");
        Expect.True(seen.Visible && BeadsOf(seen).Length > 10, $"{BeadsOf(seen).Length} beads on the glass");
    }

    /// <summary>With REDUCED MOTION no rain gathers on the glass.</summary>
    [Check]
    public void WithReducedMotionTheGlassStaysDry()
    {
        using ModPlaying play = Playing();
        play.Session.Configuration.Update<DisplaySettings>(group => group with { ReducedMotion = true });
        play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        Frames(play, 400);
        Expect.False(PenOf(StageOf(play), "seen").Visible);
    }

    /// <summary>As pull request #5398 has it, the air that drives the beads across is as fast as she goes, whatever carries her: moved with no speed of her own, as by a dash or a shinespark, she drives them as she would running; and moved far at once, as by a door, not at all.</summary>
    [Check]
    public void TheAirAcrossTheGlassIsAsFastAsSheGoes()
    {
        foreach ((int step, bool drives) in new[] { (0, false), (8, true), (60, false) })
        {
            using ModPlaying play = Playing();
            play.Enter("rooms/crateria/landing_site.room", "AtGunship");
            Frames(play, 900);
            Player samus = play.Session.Player;
            float fastest = 0;
            for (int update = 0; update < 8; update++)
            {
                samus.Position = Engine.Shared.PixelPosition.FromWhole(samus.Position.X.Whole + (update % 2 == 0 || step < 48 ? step : -step), samus.Position.Y.Whole);
                Frames(play, 1);
                Expect.Equal(0.0, samus.Velocity.X.ToNumber());
                // The way a moving bead goes, across and down: one drawn out by less than a half, as one of two settling into each other is not.
                fastest = Math.Min(fastest, PenOf(StageOf(play), "seen").GetChildren().OfType<Node2D>().Where(DrawsNow).Select(part => part.GetInstanceShaderParameter("lies"))
                    .Where(lies => lies.VariantType == Variant.Type.Vector4).Select(lies => (Vector4)lies).Where(lies => lies.Z <= 0.5f).Select(lies => lies.X).DefaultIfEmpty(0).Min());
            }

            Expect.Equal(drives, fastest < -0.9f, $"moved {step} pixels an update to the right, the beads go left by {-fastest} of their way");
        }
    }

    /// <summary>Whether a part of a pen drew anything of the last frame: a part is kept for the frames after.</summary>
    /// <param name="part">One of the pen's children that hold what it draws; any other child answers false.</param>
    private static bool DrawsNow(Node2D part) =>
        part.GetType().GetField("_run", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(part) is System.Collections.ICollection { Count: > 0 };

    /// <summary>Each bead the pen drew last, as its shader is given it: its place, its radius and its seed.</summary>
    /// <param name="pen">The pen that draws the wet glass, <c>seen</c>.</param>
    private static Vector4[] BeadsOf(LookPen pen) =>
        [.. pen.GetChildren().OfType<Node2D>().Where(DrawsNow).Select(part => part.GetInstanceShaderParameter("bead"))
            .Where(bead => bead.VariantType == Variant.Type.Vector4).Select(bead => (Vector4)bead)];

    /// <summary>As pull request #5111 has it, her energy's figures roll to a new value over at most twenty-six updates, drawn by the look in the game's place, and are the game's own at rest; a change of a point or two shows at once, and with REDUCED MOTION every one does.</summary>
    [Check]
    public void HerEnergysFiguresRollToANewValue()
    {
        foreach ((int lost, bool still, int rolls) in new[] { (28, false, 26), (5, false, 6), (2, false, 0), (28, true, 0) })
        {
            using ModPlaying play = Playing();
            play.Session.Configuration.Update<DisplaySettings>(group => group with { ReducedMotion = still });
            Frames(play, 5);
            var canvas = (HudCanvas)HudOf(play).FindChild("Canvas", recursive: true, owned: false);
            Inventory inventory = play.Session.Player.Inventory;
            int whole = canvas.Shown.Count;
            inventory.Spend(Inventory.Energy, lost);
            var turning = new List<int>();
            for (int update = 0; update < 40; update++)
            {
                Frames(play, 1);
                if (canvas.Shown.Count == whole - 2)
                    turning.Add(update);
                else
                    Expect.Equal(whole, canvas.Shown.Count);
            }

            Expect.Equal(string.Join(" ", Enumerable.Range(0, rolls)), string.Join(" ", turning), $"{lost} lost");
        }
    }

    /// <summary>As pull request #5111 has it, her energy's tanks show the value its figures roll through, in the weapon readout and in the strip's pictures: a tank empties as the figures pass its hundred, and not before.</summary>
    [Check]
    public void HerEnergysTanksFollowItsFiguresAsTheyRoll()
    {
        foreach (WeaponSelectStyle weapon in new[] { WeaponSelectStyle.Modern, WeaponSelectStyle.Classic })
        {
            using ModPlaying play = Playing();
            play.Session.Configuration.Update<DisplaySettings>(group => group with { WeaponSelect = weapon });
            Inventory inventory = play.Session.Player.Inventory;
            inventory.SetCapacity(Inventory.Energy, 399);
            inventory.Restore(Inventory.Energy, 310);
            Frames(play, 60);
            HudStage stage = StageOf(play);
            Expect.Equal((0, 0), TanksOn(play, stage));
            inventory.Spend(Inventory.Energy, 120);
            var told = new List<(int Full, int All)>();
            for (int update = 0; update < 26; update++)
            {
                Frames(play, 1);
                told.Add(TanksOn(play, stage));
            }

            Expect.True(told.All(tanks => tanks.All == 3), $"{weapon}: the look draws all three tanks: {string.Join(" ", told)}");
            // From 310 the figures turn to 190, past 300 early on and past 200 near the end.
            Expect.Equal("3 2 1", string.Join(" ", told.Select(tanks => tanks.Full).Distinct()), $"{weapon}: {string.Join(" ", told)}");
            Expect.True(told.Count(tanks => tanks.Full == 2) > 10, $"{weapon}: a tank empties as the figures pass its hundred: {string.Join(" ", told)}");
            Frames(play, 1);
            Expect.Equal((0, 0), TanksOn(play, stage));
        }
    }

    /// <summary>The tanks the look drew last on the pen of the HUD's marks: how many full, and how many in all.</summary>
    /// <param name="play">The game being played, whose tanks' pictures and colours are known by its assets.</param>
    /// <param name="stage">The stage the visor's look is shown on; none are counted while the figures are at rest, the game drawing them.</param>
    private static (int Full, int All) TanksOn(ModPlaying play, HudStage stage)
    {
        var drawn = (System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(PenOf(stage, "marks"))!;
        Engine.Content.ContentLibrary content = play.Session.Content;
        ReadoutLook look = ReadoutLook.Read(content);
        Hud hud = HudOf(play);
        Texture2D full = content.LoadTexture(Hud.StylesOf(content).Pictures[hud.Values.TankFull]), empty = content.LoadTexture(Hud.StylesOf(content).Pictures[hud.Values.TankEmpty]);
        int square = look.Data.Energy.Square, fulls = 0, empties = 0, sides = 0;
        foreach (object each in drawn)
        {
            object? Of(string name) => each.GetType().GetProperty(name)?.GetValue(each);
            if (Of("Picture") is Texture2D picture)
                (fulls, empties) = (fulls + (picture == full ? 1 : 0), empties + (picture == empty ? 1 : 0));
            else if (Of("Rect") is Rect2 rect && Of("Colour") is Color colour)
            {
                // A full square is filled, and an empty one has its sides alone: the two along its top and bottom are counted.
                if (rect.Size == new Vector2(square, square) && colour.IsEqualApprox(WeaponReadoutRules.Snap(new Color(look.Data.Tank))))
                    fulls++;
                else if (rect.Size == new Vector2(square, 1) && colour.IsEqualApprox(WeaponReadoutRules.Snap(new Color(look.Data.EmptyTank))))
                    sides++;
            }
        }

        return (fulls, fulls + empties + sides / 2);
    }

    /// <summary>In every language the bar's words, at work and done, are in its letters and fit across it.</summary>
    [Check]
    public void EveryLanguagesWordsFitTheBar()
    {
        Engine.Content.ContentLibrary content = Engine.Content.ContentLibrary.ForProject();
        LetterFont large = LetterFont.Read(content, "lettering/cut_4.json"), small = LetterFont.Read(content, "lettering/cut_7.json");
        string folder = RepositoryFolder.Of("Mods/visor/Release/languages");
        string[] languages = Directory.GetFiles(folder, "*.json");
        Expect.Equal(6, languages.Length);
        foreach (string language in languages)
        {
            foreach ((string name, string said) in System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(language))!)
            {
                if (name.StartsWith("station_", StringComparison.Ordinal))
                    Expect.True((said.All(large.Has) && large.WidthOf(said) <= 104) || (said.All(small.Has) && small.WidthOf(said) <= 104), $"{Path.GetFileName(language)} \"{said}\"");
            }
        }
    }

    /// <summary>Plays updates with nothing held, a frame of the looks drawn after each.</summary>
    /// <param name="play">The game being played.</param>
    /// <param name="updates">How many updates to play, and so how many frames to draw.</param>
    private static void Frames(ModPlaying play, int updates)
    {
        for (int update = 0; update < updates; update++)
        {
            play.Run(1);
            play.Session.DrawLooks();
        }
    }
}
