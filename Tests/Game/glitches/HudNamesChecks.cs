using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.World.Objects;
using Game.Enemies;
using Game.Settings;
using Godot;
using Engine.Values;

namespace Game.Tests.Glitches;

/// <summary>
/// The names the FLOATING HUD shows of the area, the station or the boss Samus comes to (<see cref="HudNames"/>): how their letters
/// settle, where they stand, when they show and go, their sound, and that with no other style the game draws or sounds any.
/// </summary>
public sealed class HudNamesChecks
{
    private const string Room = "rooms/brinstar/skree_boost.room", Entry = "ToRedTower", OtherRoom = "rooms/brinstar/big_pink.room", OtherEntry = "ToBigPinkSaveRoom";

    private const string Missiles = "rooms/brinstar/green_brinstar_missile_refill.room", MissilesEntry = "ToGreenBrinstarFirefleas";

    /// <summary>Play in <paramref name="style"/>, she just come into Brinstar from Crateria and the first update of its name shown.</summary>
    private static ModPlaying InBrinstar(string style = HudStyles.Floating, WeaponSelectStyle weapon = WeaponSelectStyle.Modern, bool still = false, Action<Inventory>? has = null)
    {
        ModPlaying play = new(ModPlaying.NewGame, MadeHud.Install);
        new PlayerChoices(play.Session.Configuration).TasSync = false;
        new PlayerChoices(play.Session.Configuration).HudStyle = style;
        new PlayerChoices(play.Session.Configuration).WeaponSelect = weapon;
        new PlayerChoices(play.Session.Configuration).ReducedMotion = still;
        play.Enter(Room, Entry);
        has?.Invoke(play.Session.Player.Inventory);
        play.Session.Sounds.TakeMade();
        play.Run(1);
        return play;
    }

    /// <summary>The name shown now; none while none is.</summary>
    private static HudName? Shown(ModPlaying play) => play.Hud.GetChildren().OfType<HudName>().SingleOrDefault(name => name.Visible && !name.IsQueuedForDeletion());

    /// <summary>The words shown now, a line after another; empty while none are.</summary>
    private static string Words(ModPlaying play) => string.Join("|", Shown(play)?.Lines.Select(line => line.Text) ?? []);

    /// <summary>Each letter is a scrambled one for four updates and then itself, begun three updates after the one before; a space is there from the first.</summary>
    [Check]
    public void ANamesLettersSettleFromTheLeft()
    {
        HudNamesData names = Hud.StylesOf(ProjectContent.Library()).Names;
        foreach ((int update, string shown) in new[] { (-1, "     "), (0, "A    "), (3, "ZA   "), (4, "KZ   "), (7, "KR"), (15, "KRAI"), (16, "KRAID") })
        {
            string now = HudNames.Settling("KRAID", update, "ABCDEFXZ", names);
            Expect.True(now.Length == 5 && now.StartsWith(shown, StringComparison.Ordinal), $"update {update}: \"{now}\"");
        }

        Expect.True(HudNames.Settling("KRAID", 15, "ABCDEFXZ", names) != "KRAID", "the last letter is yet to settle");
        Expect.Equal("  \n ", HudNames.Settling("AB\nC", -5, "X", names));
    }

    [Check]
    public void ANameBreaksWhereItsLongerLineIsShortest()
    {
        Expect.Equal("GOLDEN|TORIZO", string.Join("|", HudNames.TwoLines("GOLDEN TORIZO")));
        Expect.Equal("RECARGA DE|ENERGIA", string.Join("|", HudNames.TwoLines("RECARGA DE ENERGIA")));
        Expect.Equal("KRAID", string.Join("|", HudNames.TwoLines("KRAID")));
    }

    /// <summary>Its rules shorten and then go as room runs out; then it moves off the middle; then it takes two lines; and then it fits nowhere.</summary>
    [Check]
    public void ANameFitsWhereThereIsRoomForIt()
    {
        HudNamesLayoutData at = Hud.StylesOf(ProjectContent.Library()).Names.Layout;
        foreach ((int words, int split, int to, HudNames.Place? place) in new (int, int, int, HudNames.Place?)[]
        {
            (64, 64, 200, new(100, 24, false)), (150, 80, 200, new(100, 15, false)), (170, 80, 200, new(100, 0, false)), (180, 90, 200, new(100, 0, false)),
            (140, 80, 160, new(80, 0, false)), (170, 90, 160, new(100, 0, true)), (170, 130, 160, new(80, 0, true)), (170, 160, 160, null), (170, 170, 160, null),
        })
            Expect.Equal(place, HudNames.Fit(at, words, split, 0, to, 100), $"{words} wide, or {split}, up to {to}");
    }

    /// <summary>
    /// The area's name shows for three seconds as she comes into it, its rules drawn outward in five updates, and not again in another of its
    /// rooms; a station's shows each time she comes into its room, the area's under it; and each goes at once as she leaves.
    /// </summary>
    [Check]
    public void AnAreaIsNamedOnceAndAStationEachTime()
    {
        using ModPlaying play = InBrinstar();
        Expect.True(Shown(play) is { Rules.Count: 0 }, "it has come up, its rules not begun");
        play.Run(2);
        Expect.True(Shown(play)!.Rules is [{ Size.X: > 0 and < 24 }, { Size.X: > 0 and < 24 }], "its rules draw outward");
        play.Run(3);
        Expect.Equal(24f, Shown(play)!.Rules[0].Size.X);
        play.Run(26);
        Expect.Equal("BRINSTAR", Words(play));
        play.Run(148);
        Expect.Equal("BRINSTAR", Words(play), "its last update, the hundred and eightieth");
        play.Run(1);
        Expect.Equal("", Words(play));

        play.Enter(OtherRoom, OtherEntry);
        play.Run(10);
        Expect.Equal("", Words(play), "another room of the area");
        foreach (int _ in new[] { 1, 2 })
        {
            play.Enter(Missiles, MissilesEntry);
            play.Run(100);
            Expect.Equal("MISSILE RELOAD|BRINSTAR", Words(play));
            HudName.Line[] lines = [.. Shown(play)!.Lines];
            Expect.True(!lines[0].Under && lines[1].Under && lines[1].At.Y == lines[0].At.Y + 12, "the area's is small under it");
            play.Enter(Room, Entry);
            Expect.Equal("", Words(play), "it goes at once as she leaves the room");
            play.Run(2);
            Expect.Equal("", Words(play));
        }
    }

    /// <summary>A name stands clear of her energy, its reserves and AUTO, and of the map; it stands lower in the strip's place, and under the icons there.</summary>
    [Check]
    public void ANameStandsClearOfWhatIsBesideIt()
    {
        foreach ((WeaponSelectStyle weapon, int tanks, int reserves, bool auto, bool carries, int down) in new[]
        {
            (WeaponSelectStyle.Modern, 0, 0, false, false, 16), (WeaponSelectStyle.Modern, 14, 4, true, true, 16), (WeaponSelectStyle.Classic, 0, 0, false, false, 20), (WeaponSelectStyle.Classic, 7, 4, true, true, 44),
        })
        {
            using ModPlaying play = InBrinstar(weapon: weapon, still: true, has: inventory =>
            {
                inventory.SetCapacity(Inventory.Energy, 99 + 100 * tanks);
                inventory.SetCapacity(Game.Data.Amounts.ReserveEnergy, 100 * reserves);
                if (auto)
                    inventory.Grant(Game.Data.Equipment.ReserveTank);
                if (carries)
                    inventory.SetCapacity(Game.Data.Amounts.Missiles, 5);
            });
            HudName name = Shown(play) ?? throw new CheckFailedException("No name shows.");
            string told = $"{weapon}, {tanks} tanks, {reserves} reserves, carrying {carries}";
            Expect.Equal(down, name.Lines[0].At.Y, told);
            int left = Math.Min(name.Lines[0].At.X, (int)(name.Rules.Count > 0 ? name.Rules[0].Position.X : int.MaxValue)), end = name.Lines[0].At.X + 64;
            Engine.World.ShownView display = play.Session.Shown;
            Expect.Equal(-display.Margin.X + display.Size.X / 2, name.Lines[0].At.X + 32, "it is in the display's middle");
            // What else is drawn beside it at the top, by its middle: her energy to the left and the map to the right.
            var canvas = (HudCanvas)play.Hud.FindChild("Canvas", recursive: true, owned: false);
            foreach (HudDrawing.Drawn drawn in canvas.Shown.Where(drawn => drawn.Area.Position.Y < down + 11 && drawn.Area.End.Y > down - 1))
                Expect.True(drawn.Area.End.X <= left - 6 || drawn.Area.Position.X >= end + 6, $"{told}: {drawn.Area} is clear of the name from {left} to {end}");
        }
    }

    /// <summary>What her energy is drawn as far as (<see cref="EnergyReadout.EndOf"/>) is where the last of it drawn ends.</summary>
    [Check]
    public void HerEnergyEndsWhereTheLastOfItIsDrawn()
    {
        ReadoutLook look = ReadoutLook.Read(ProjectContent.Library());
        foreach ((int tanks, int reserves, string? auto) in new[] { (0, 0, null), (3, 0, "AUTO"), (0, 4, null), (7, 4, "AUTO"), (14, 1, null) })
        {
            var drawing = new HudDrawing();
            new EnergyReadout().Draw(drawing, look, Vector2I.Zero, 99, tanks, 100, reserves, auto);
            Expect.Equal(drawing.All.Max(drawn => EnergyReadout.InsideOf(drawn).End.X), EnergyReadout.EndOf(look, tanks, reserves, auto), $"{tanks} tanks, {reserves} reserves, {auto}");
        }
    }

    /// <summary>A name waits while an escape's countdown shows, and goes on after it; with WEAPON SELECT CLASSIC, where the countdown has no place at the top, it goes on beside it.</summary>
    [Check]
    public void ANameIsHiddenWhileTheCountdownShows()
    {
        using ModPlaying play = InBrinstar();
        play.Run(39);
        Escape escape = play.Session.Service<Escape>();
        escape.Begin(18000);
        play.Run(1);
        play.Until(static session => session.Service<Escape>().IsShown);
        for (int update = 0; update < 300; update++)
        {
            play.Run(1);
            Expect.Equal("", Words(play), $"update {update} of the countdown");
        }

        escape.Stop();
        play.Run(1);
        Expect.Equal("BRINSTAR", Words(play), "it goes on once the countdown is gone");

        using ModPlaying strip = InBrinstar(weapon: WeaponSelectStyle.Classic);
        strip.Session.Service<Escape>().Begin(18000);
        strip.Run(60);
        Expect.True(strip.Session.Service<Escape>().IsShown && Words(strip) == "BRINSTAR", $"beside the countdown under the map: \"{Words(strip)}\"");
    }

    /// <summary>A pause neither shows a name nor moves it on: it shows for as many updates of play as with none.</summary>
    [Check]
    public void APauseNeitherShowsANameNorMovesItOn()
    {
        using ModPlaying play = InBrinstar();
        int shows = 1;
        void Step()
        {
            bool paused = play.Session.Mode is not PlayingMode;
            play.Run(1);
            if (Shown(play) is not null)
                shows++;
            if (paused)
                Expect.Equal("", Words(play), "none shows under a pause");
        }

        for (int update = 0; update < 60; update++)
            Step();
        play.Session.Step(new GameInput([GameAction.Pause], [GameAction.Pause]));
        if (Shown(play) is not null)
            shows++;
        play.Run(1);
        Expect.True(play.Session.Mode is PauseScreen, $"the pause is on: {play.Session.Mode.GetType().Name}");
        int before = shows;
        for (int update = 0; update < 120; update++)
            Step();
        Expect.True(play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse } && shows == before, "it is not shown while the pause is up");
        // Pause held long enough leaves the screen.
        play.Session.Step(new GameInput([GameAction.Pause], [GameAction.Pause]));
        for (int update = 0; update < 60 && play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }; update++)
            play.Session.Step(new GameInput([GameAction.Pause], []));
        for (int update = 0; update < 400; update++)
            Step();
        Expect.True(play.Session.Mode is PlayingMode, $"play is its own again: {play.Session.Mode.GetType().Name}");
        Expect.Equal(180, shows);
    }

    /// <summary>
    /// The map's chime is heard as the last letter of a place's name settles, once, or at once with REDUCED MOTION, the name then whole and its
    /// rules drawn from the first; and in a demonstration, as every sound of one, not at all.
    /// </summary>
    [Check]
    public void ASoundLandsWithTheNameAsItReadsWhole()
    {
        foreach ((bool still, bool demo, int at) in new[] { (false, false, 31), (true, false, 1), (false, true, -1) })
        {
            using ModPlaying play = InBrinstar(still: still);
            Compatibility.CartridgeSounds.Of(play.Session).DemoPlaying = demo;
            if (still)
                Expect.True(Words(play) == "BRINSTAR" && Shown(play)!.Rules is [{ Size.X: 24 }, { Size.X: 24 }], "it is whole from the first");
            var heard = new List<(int Update, string Channel, float Gain)>();
            for (int update = 1; update < 120; update++)
            {
                play.Run(1);
                heard.AddRange(play.Session.Sounds.TakeMade().Where(made => made.Sound is not null).Select(made => (update, made.Channel, made.Gain)));
                if (update == at)
                    Expect.Equal("BRINSTAR", Words(play));
            }

            Expect.Equal(at < 0 ? "" : $"({at}, hud_name, {2.4f})", string.Join(" ", heard), $"still {still}, a demonstration {demo}");
        }
    }

    /// <summary>
    /// A boss is named alone, once, as it has shown itself for a moment once it has risen to fight, a heavy rumble with it: Kraid not under the
    /// floor, Phantoon as he fades in, a Torizo not in its seat, and Mother Brain not in her tank.
    /// </summary>
    [Check]
    public void ABossOfBrinstarIsNamedOnceAsItShowsItself() => NamedOnce(
        ("brinstar/kraid", "ToKraidEyeDoor", null, false, "KRAID"), ("brinstar/spore_spawn", "ToSporeSpawnKihunters", null, false, "SPORE SPAWN"));

    /// <summary>The same of Crateria's.</summary>
    [Check]
    public void ABossOfCrateriaIsNamedOnceAsItShowsItself() => NamedOnce(
        ("crateria/bomb_torizo", "ToFlyway", null, false, ""), ("crateria/bomb_torizo", "ToFlyway", null, true, "BOMB TORIZO"));

    /// <summary>The same of Maridia's bosses, the Wrecked Ship's and Tourian's.</summary>
    [Check]
    public void ABossOfMaridiaTheShipOrTourianIsNamedOnceAsItShowsItself() => NamedOnce(
        ("maridia/botwoon", "ToBotwoonHallway", null, false, "BOTWOON"), ("maridia/draygon", "ToThePrecious", (256, 400), false, "DRAYGON"),
        ("tourian/mother_brain", "ToRinkaShaft", null, false, ""), ("wrecked_ship/phantoon", "ToBasement", null, false, "PHANTOON"));

    /// <summary>The same of Norfair's.</summary>
    [Check]
    public void ABossOfNorfairIsNamedOnceAsItShowsItself() => NamedOnce(
        ("norfair/crocomire", "ToCrocomireSpeedway", (1000, 150), false, "CROCOMIRE"), ("norfair/golden_torizo", "ToScrewAttack", null, false, "GOLDEN TORIZO"),
        ("norfair/ridley", "ToLowerNorfairFarming", null, false, "RIDLEY"));

    /// <summary>Checks that each boss is named as it shows itself, and not again.</summary>
    /// <param name="bosses">Each boss's room, the way in, where she stands in it (null for where she comes in), whether she has the bombs, and the name; empty for one that does not show itself.</param>
    private static void NamedOnce(params (string Room, string Entry, (int X, int Y)? Stands, bool Bombs, string Named)[] bosses)
    {
        foreach ((string room, string entry, (int X, int Y)? stands, bool bombs, string named) in bosses)
        {
            using ModPlaying play = InBrinstar();
            play.Session.Service<Game.Assists.TesterAssists>().Settings.Invincible = true;
            Engine.World.Room entered = play.Enter($"rooms/{room}.room", entry);
            if (stands is { } at)
                play.Session.Player.Position = PixelPosition.FromWhole(at.X, at.Y);
            if (bombs)
                play.Session.Player.Inventory.Grant(Game.Data.Equipment.Bombs);
            BossEncounter fight = entered.Objects.OfType<BossEncounter>().Single();
            Enemy boss = fight.GetNode<Enemy>(fight.Boss);
            // Crocomire waits beyond the view until she drives it on.
            if (boss is Crocomire)
                boss.Position = PixelPosition.FromWhole(960, boss.Position.Y.Whole);
            play.Session.Sounds.TakeMade();
            // Each name as it reads whole, and the sound heard as it does.
            var names = new List<string>();
            // Until it is named and a while after, in which it would be named again; one that stays hidden is given as long as most take.
            for (int update = 1, last = named.Length > 0 ? 2500 : 600; update < last; update++)
            {
                play.Run(1);
                foreach (var made in play.Session.Sounds.TakeMade().Where(made => made.Sound is not null && made.Channel == "hud_name"))
                {
                    names.Add($"{Words(play)} {made.Gain}");
                    if (made.Gain > 3)
                        last = Math.Min(last, update + 200);
                    if (made.Gain > 3)
                        Expect.True(boss.HasRisenToFight, $"{room}: named risen");
                }
            }

            // The name of an area other than the one she was in shows as she comes in, and the boss's after it or in its place.
            string[] areas = entered.Area == "brinstar" ? [] : [$"{play.Session.Text.Get($"pause_area_{entered.Area}")} {2.4f}"];
            Expect.Equal(string.Join(", ", [.. areas, .. named.Length > 0 ? [$"{named} {5.5f}"] : Array.Empty<string>()]), string.Join(", ", names), room);
        }
    }

    /// <summary>With CLASSIC, and with a mod's style, whose look is told of a name and draws it, the game draws and sounds none; and as FLOATING is chosen again the area is named again.</summary>
    [Check]
    public void WithNoOtherStyleTheGameDrawsOrSoundsAName()
    {
        foreach (string style in new[] { HudStyles.Classic, MadeHud.Style })
        {
            using ModPlaying play = InBrinstar(style);
            for (int update = 0; update < 60; update++)
            {
                play.Run(1);
                Expect.True(play.Hud.FindChild("AreaName", recursive: true, owned: false) is null, style);
                Expect.False(play.Session.Sounds.TakeMade().Any(made => made.Channel == "hud_name"), style);
            }

            new PlayerChoices(play.Session.Configuration).HudStyle = HudStyles.Floating;
            play.Run(40);
            Expect.Equal("BRINSTAR", Words(play));
            new PlayerChoices(play.Session.Configuration).HudStyle = style;
            play.Run(1);
            Expect.Equal("", Words(play), style);
        }
    }

    /// <summary>In every language the game has, each name is in the letters it is written in, an area's in those of the line under a station's too.</summary>
    [Check]
    public void EveryLanguagesNamesAreInTheirLetters()
    {
        Engine.Content.ContentLibrary content = ProjectContent.Library();
        HudNamesData data = Hud.StylesOf(content).Names;
        LetterFont letters = LetterFont.Read(content, data.Lettering), under = LetterFont.Read(content, data.UnderLettering);
        Expect.True(data.Scrambled.All(letters.Has) && data.UnderScrambled.All(under.Has), "the letters they are scrambled in are theirs");
        var wrong = new List<string>();
        foreach (string language in new[] { "english", "japanese", "french", "italian", "spanish", "brazilian_portuguese", "german" })
        {
            GameText text = GameText.Read(content, $"{ProjectDefinition.Loaded.LanguagesFolder}/{language}.json");
            string[] areas = [.. data.Areas.Values.Select(text.Get)];
            string[] stations = [.. new[] { "save", "map", "energy", "missile", "refill" }.Select(station => text.Get($"hud_name_{station}_station"))];
            string[] all = [.. areas, .. stations, .. data.Bosses.Values.Select(text.Get)];
            Expect.Equal(7 + 5 + 10, all.Length);
            wrong.AddRange(all.Where(said => !said.All(letters.Has)).Concat(areas.Where(said => !said.All(under.Has))).Select(said => $"{language} \"{said}\""));
        }

        Expect.Equal("", string.Join("\n", wrong));
    }
}
