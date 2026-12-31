using Engine.Actors;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Game.Settings;
using Godot;

namespace Game.Tests.Looks;

/// <summary>What a look of the HUD is offered (#5311), by a look made for the check: where its pens are drawn, and what it sees.</summary>
public sealed class HudLookChecks
{
    /// <summary>The style of the look <see cref="ModPlaying.InstallLook(InstalledMods, string, string)"/> installs, as it is kept.</summary>
    private const string Probe = "looks/probe/look.json";

    /// <summary>The room of Brinstar the HUD is looked at in, which has no heat and no station, and the door Samus comes in by.</summary>
    private const string PlayedRoom = "rooms/brinstar/skree_boost.room", Entry = "ToRedTower";

    /// <summary>A game played with the HUD in the style of a look whose pens are <paramref name="pens"/> and code <paramref name="code"/>.</summary>
    /// <param name="pens">The look's pens, as the inside of the JSON object that names them.</param>
    /// <param name="code">The look's Luau code, which returns its functions; one with none unless told.</param>
    private static ModPlaying Playing(string pens, string code = "return {}")
    {
        var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, code, Data(pens)));
        new PlayerChoices(play.Session.Configuration).TasSync = false;
        new PlayerChoices(play.Session.Configuration).HudStyle = Probe;
        play.Enter(PlayedRoom, Entry);
        play.Run(2);
        play.Session.DrawLooks();
        return play;
    }

    /// <summary>The data file of a look of the HUD named PROBE, whose code is the file <see cref="ModPlaying"/> installs beside it.</summary>
    /// <param name="pens">The look's pens, as the inside of the JSON object that names them.</param>
    private static string Data(string pens) => $$"""{ "of": "hud", "hud": { "name": "PROBE", "inset": 0 }, "pens": { {{pens}} }, "code": "looks/probe/look.luau" }""";

    /// <summary>The HUD over the room being played; the check fails where play shows none.</summary>
    /// <param name="play">A game in play, not in a menu or a cinematic.</param>
    private static Hud HudOf(ModPlaying play) => (Hud)(((PlayingMode)play.Session.Mode).Hud ?? throw new CheckFailedException("Play shows no HUD."));

    /// <summary>What the look of the HUD is drawn on, leaving out one that is on its way out.</summary>
    /// <param name="play">A game in play with the HUD in a look's style.</param>
    private static HudStage StageOf(ModPlaying play) => HudOf(play).GetChildren().OfType<HudStage>().Single(made => !made.IsQueuedForDeletion());

    /// <summary>A pen under the HUD that reads what is beneath it has its look's pens there drawn in the game's picture, a copy of it made just before the pen; without one they are drawn in the HUD's own.</summary>
    [Check]
    public void APenUnderTheHudReadsTheRoomInTheGamesPictureAndWithoutOneNothingIsDrawnThere()
    {
        foreach (bool reads in new[] { true, false })
        {
            using ModPlaying play = Playing($$""" "shade": { "depth": "under_hud" }, "seen": { "depth": "under_hud", "reads_beneath": {{(reads ? "true" : "false")}} } """);
            HudOf(play)._Process(0);
            HudStage stage = StageOf(play);
            var under = stage.GetNode<CanvasLayer>("Under");
            var own = HudOf(play).GetNode<SubViewport>("OwnPicture");
            Expect.True(under.CustomViewport == (reads ? stage.GetViewport() : own), $"what is under the HUD is drawn in the {(reads ? "game's" : "HUD's own")} picture");
            BackBufferCopy[] copies = [.. under.GetNode("seen").GetChildren().OfType<BackBufferCopy>()];
            Expect.Equal(reads ? 1 : 0, copies.Length);
            Expect.True(copies.All(copy => copy.ShowBehindParent), "the copy is made before the pen is drawn");
        }
    }

    /// <summary>
    /// A look of the HUD is refused, with a message saying why, when two of its pens read the picture beneath, when one over the
    /// HUD does, and when one asks where the room is solid.
    /// </summary>
    [Check]
    public void ALookOfTheHudReadsBeneathWithOnePenAndUnderTheHudAlone()
    {
        foreach ((string pens, string says) in new[]
        {
            (""" "one": { "depth": "under_hud", "reads_beneath": true }, "two": { "depth": "under_hud", "reads_beneath": true } """, "\"one\" reads the picture beneath the HUD already"),
            (""" "one": { "depth": "on_hud", "reads_beneath": true } """, "\"under_hud\" alone"),
            (""" "one": { "depth": "under_hud", "reads_solid": true } """, "a look of a room alone may"),
        })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return {}", Data(pens)));
            Room room = play.Enter(PlayedRoom, Entry);
            string told = "";
            try
            {
                new HudStage(HudOf(play), room, Probe).Free();
            }
            catch (ContentException wrong)
            {
                told = wrong.Message;
            }

            Expect.True(told.Contains(says, StringComparison.Ordinal), told);
        }
    }

    /// <summary>Her death is told from the update she begins to die on, its count going on with the game's updates to the last, and how long her suit has broken up from the update it begins to.</summary>
    [Check]
    public void HerDeathIsToldFromItsFirstUpdateAndHerSuitsBreakingUpAsItBegins()
    {
        using ModPlaying play = Playing(""" "glass": { "depth": "over_covers" } """);
        Hud hud = HudOf(play);
        Expect.True(StageOf(play).GetNode("OverCovers").GetNodeOrNull("glass") is LookPen, "the pen is laid over the covers");
        Expect.True(hud.Facts.Death is null, "she lives");
        Inventory inventory = play.Session.Player.Inventory;
        inventory.Spend(Inventory.Energy, inventory.Amount(Inventory.Energy));
        play.Until(static session => session.Mode is DeathMode);
        int counted = 0, broke = 0;
        double last = -1;
        while (play.Session.Mode is DeathMode)
        {
            HudDeath death = hud.Facts.Death ?? throw new CheckFailedException("her death is told");
            Expect.Equal((double)++counted, death.PlayedFor);
            if (death.EndingFor is { } ending)
            {
                // It counts each update until she is gone, and holds from then.
                Expect.True(ending == broke || (ending == last && ending < broke), $"{ending} on update {broke}, after {last}");
                (last, broke) = (ending, broke + 1);
            }
            else
                Expect.Equal(0, broke);
            play.Run(1);
        }

        Expect.True(broke > 41, $"her suit was told to break up on {broke} updates");
    }

    /// <summary>A pause is told as play darkens for it, as its screen comes out of the dark, while it shows, and as each goes again.</summary>
    [Check]
    public void APauseIsToldAsItComesOnShowsAndGoes()
    {
        using ModPlaying play = Playing(""" "glass": { "depth": "over_hud" } """);
        Hud hud = HudOf(play);
        Expect.True(hud.Facts.Pause is null, "play is not paused");
        var told = new List<HudPause>();
        play.Session.Step(new Engine.Input.GameInput([Engine.Input.GameAction.Pause], [Engine.Input.GameAction.Pause]));
        for (int update = 0; update < 60; update++)
        {
            if (hud.Facts.Pause is { } pause)
                told.Add(pause);
            play.Run(1);
        }

        Expect.Equal(new HudPause(1, 1, false), told[^1]);
        for (int update = 0; update < 200 && play.Session.Mode is not PlayingMode; update++)
        {
            HudPause pause = hud.Facts.Pause!;
            told.Add(pause);
            // The screen is left once the button has been held a while.
            play.Session.Step(pause.Going ? Engine.Input.GameInput.None : new Engine.Input.GameInput([Engine.Input.GameAction.Pause], update == 0 ? [Engine.Input.GameAction.Pause] : []));
        }

        Expect.True(hud.Facts.Pause is null, "play goes on");
        // How far each has come only rises until the pause goes, and only falls from then.
        HudPause[] coming = [.. told.TakeWhile(pause => !pause.Going)], going = [.. told.SkipWhile(pause => !pause.Going)];
        Expect.True(going.All(pause => pause.Going), "once it goes it goes");
        Expect.True(coming.Zip(coming.Skip(1)).All(two => two.First.Dimmed <= two.Second.Dimmed && two.First.Shown <= two.Second.Shown), "it comes on");
        Expect.True(going.Zip(going.Skip(1)).All(two => two.First.Dimmed >= two.Second.Dimmed && two.First.Shown >= two.Second.Shown), "it goes");
        Expect.True(told.Where(pause => pause.Dimmed < 1).All(pause => pause.Shown == 0), "its screen shows once play is dark");
        Expect.True(coming.Any(pause => pause.Dimmed is > 0 and < 1) && coming.Any(pause => pause.Shown is > 0 and < 1) && going.Any(pause => pause.Shown is > 0 and < 1) && going.Any(pause => pause.Dimmed is > 0 and < 1), "part of the way each time");
    }

    /// <summary>The stations of a room are told by what they do and fill, where they stand; a room with none has none.</summary>
    [Check]
    public void TheStationsOfARoomAreToldByWhatTheyDo()
    {
        using ModPlaying play = Playing(""" "glass": { "depth": "over_hud" } """);
        Hud hud = HudOf(play);
        Expect.Equal(0, hud.Facts.Stations.Count);
        Room room = play.Enter("rooms/brinstar/green_brinstar_missile_refill.room", "ToGreenBrinstarFirefleas");
        play.Run(1);
        HudStation station = hud.Facts.Stations.Single();
        Engine.World.Objects.Station stands = room.Objects.OfType<Engine.World.Objects.Station>().Single();
        Expect.Equal(Engine.World.Objects.Station.Does.Refills, station.Does);
        Expect.Equal("missiles", string.Join(" ", station.Refills));
        Expect.Equal(((double)stands.Position.X.Whole, (double)stands.Position.Y.Whole, (double)stands.Size.X, (double)stands.Size.Y), (station.X, station.Y, station.Width, station.Height));
    }

    /// <summary>The map is told as the game's own map has it: each cell where it lies and by the picture it is drawn from, explored once she has been in it, revealed once a station's work is recorded but where it is secret, and drawn as the game's map shows it.</summary>
    [Check]
    public void TheMapIsToldAsTheGamesOwnMapHasIt()
    {
        using ModPlaying play = Playing(""" "glass": { "depth": "over_hud" } """);
        Hud hud = HudOf(play);
        Room room = play.Session.Player.Room;
        Area area = AreaMaps.Of(play.Session, "areas", room.Place.Area);
        SeenMap map = hud.Facts.Map ?? throw new CheckFailedException("the room is on a map");
        Expect.True(ReferenceEquals(map, hud.Facts.Map), "it is one map for as long as she is in the room");
        Expect.Equal((room.Place.MapCell.X, room.Place.MapCell.Y, room.MapCellSize.X, room.MapCellSize.Y, area.TileSize), (map.RoomColumn, map.RoomRow, map.CellWidth, map.CellHeight, map.TileSize));
        play.Session.Player.Position = Engine.Shared.PixelPosition.FromWhole(room.MapCellSize.X + 40, 100);
        Expect.Equal((room.Place.MapCell.X + 1, room.Place.MapCell.Y), (map.PlayerColumn, map.PlayerRow));

        var view = new MapView();
        view.Present(area, play.Session.Progress, play.Session.Content, play.Session.Text);
        AreaCell unknown = area.Cells.First(cell => !view.Shows(cell)), secret = area.Cells.First(cell => cell.Secret && !view.Shows(cell));
        play.Session.Progress.MarkExplored(area.Name, unknown.Place.X, unknown.Place.Y);
        foreach (bool revealed in new[] { false, true })
        {
            if (revealed)
                play.Session.Progress.Record(area.RevealedBy);
            IReadOnlyList<MapCell> cells = map.Cells;
            Expect.Equal(area.Cells.Count, cells.Count);
            for (int at = 0; at < cells.Count; at++)
            {
                AreaCell own = area.Cells[at];
                MapCell cell = cells[at];
                Expect.Equal((own.Place.X, own.Place.Y, own.Secret, view.IsExplored(own), revealed && !own.Secret), (cell.Column, cell.Row, cell.Secret, cell.Explored, cell.Revealed));
                Expect.Equal(view.Shows(own), cell.Explored || cell.Revealed);
                Rect2I picture = own.Sheet.PictureOf(own.Shows);
                string sheet = cell.Explored ? own.Sheet.Sheet : own.Sheet.UnexploredSheet;
                // One whose small picture is turned is told as the picture of that piece alone, turned (#5556).
                PictureTurn turn = own.Sheet.TurnOf(own.Shows);
                Expect.Equal(
                    turn == PictureTurn.None ? (sheet, picture.Position.X, picture.Position.Y, 0) : (PictureNames.Piece(sheet, picture, turn), 0, 0, 0),
                    (cell.Picture, cell.PictureX, cell.PictureY, cell.Walled.Count));
            }

            Expect.True(cells.Single(cell => (cell.Column, cell.Row) == (unknown.Place.X, unknown.Place.Y)).Explored, "the cell she has been in");
            Expect.False(cells.Single(cell => (cell.Column, cell.Row) == (secret.Place.X, secret.Place.Y)).Revealed, "a secret cell no station reveals");
        }

        view.Free();
        // A way walled up in a world laid out anew is told with where its gap lies.
        AreaCell walled = unknown with { Walled = new HashSet<Engine.Shared.AreaCellEdge> { Engine.Shared.AreaCellEdge.Right } };
        MapGap gap = new SeenMap(room, () => Area.Composed(area.Name, "", area.TileSize, [walled], [], [])).Cells.Single().Walled.Single();
        Expect.Equal(new MapGap(Engine.Shared.AreaCellEdge.Right, unknown.Sheet.Doorway!.Value.From, unknown.Sheet.Doorway.Value.Length), gap);
    }

    /// <summary>What the player carries of the things the HUD has an icon for is told by name, in the icons' order, whether the strip or the weapon readout shows them.</summary>
    [Check]
    public void WhatIsCarriedIsToldByName()
    {
        using ModPlaying play = Playing(""" "glass": { "depth": "on_hud" } """);
        Hud hud = HudOf(play);
        Inventory inventory = play.Session.Player.Inventory;
        Expect.Equal(0, hud.Facts.Carried.Count);
        inventory.Grant(Game.Data.Equipment.GrappleBeam);
        inventory.SetCapacity(Game.Data.Amounts.Missiles, 5);
        foreach (WeaponSelectStyle weapon in new[] { WeaponSelectStyle.Modern, WeaponSelectStyle.Classic })
        {
            new PlayerChoices(play.Session.Configuration).WeaponSelect = weapon;
            play.Run(1);
            Expect.Equal("missiles grapple_beam", string.Join(" ", hud.Facts.Carried));
        }
    }

    /// <summary>Each of an enemy's pictures is told with how solid it is shown: its own share, its enemy's and that of a group it is drawn in.</summary>
    [Check]
    public void EachPictureOfAnEnemyIsToldWithHowSolidItIsShown()
    {
        using ModPlaying play = Playing(""" "glass": { "depth": "on_hud" } """);
        Room room = play.Session.Player.Room;
        Enemy enemy = room.Enemies.First(enemy => new SeenEnemy(enemy).Pictures.Count > 0);
        Engine.Actors.Components.ActorVisual visual = enemy.Visuals.First(visual => SeenPicture.Of(visual, room) is not null);
        double Solid() => SeenPicture.Of(visual, room)!.Solidity;
        Expect.Equal(1.0, Solid());
        visual.SelfModulate = visual.SelfModulate with { A = 0.5f };
        Expect.Equal(0.5, Solid());
        enemy.Modulate = enemy.Modulate with { A = 0.5f };
        Expect.Equal(0.25, Solid());
        var group = new CanvasGroup { SelfModulate = new Color(1, 1, 1, 0.5f) };
        enemy.AddChild(group);
        visual.Reparent(group);
        Expect.Equal(0.125, Solid());
        Expect.True(enemy.Visuals.Where(other => other != visual).Select(other => SeenPicture.Of(other, room)).OfType<SeenPicture>().All(picture => picture.Solidity == 0.5), "the enemy's others are each as solid as they are");
    }

    /// <summary>A look is told that she spins in the air while she does, and not as she runs or lands.</summary>
    [Check]
    public void ASpinJumpIsToldWhileSheSpins()
    {
        using ModPlaying play = Playing(""" "glass": { "depth": "on_hud" } """, "return { step = function(self) self:pen('glass'):set_shown(self:room():player():does('spin_jumping')) end }");
        play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        var told = new List<bool>();
        for (int update = 0; update < 200; update++)
        {
            GameAction[] held = update is > 20 and < 60 ? [GameAction.Right, GameAction.Jump] : update < 60 ? [GameAction.Right] : [];
            play.Session.Step(new GameInput(held, update == 21 ? [GameAction.Jump] : []));
            bool seen = StageOf(play).FindChild("glass", recursive: true, owned: false) is LookPen { Visible: true };
            Expect.Equal(play.Session.Player.State is SpinJumpingState, seen);
            if (told.Count == 0 || told[^1] != seen)
                told.Add(seen);
        }

        Expect.Equal("False True False", string.Join(" ", told));
    }

    /// <summary>A look's sound is heard on a channel of its own, as loud as it says, apart from the sounds play asks for, the last alone where it asks for more; and it stops as the look goes.</summary>
    [Check]
    public void ALooksSoundIsHeardApartFromPlaysAndGoesWithIt()
    {
        using ModPlaying play = Playing(""" "glass": { "depth": "over_hud" } """, "return { draw = function(self) self:play_sound('enemy_heavy_rumble') self:play_sound('samus_map_expand', 2) end }");
        SoundRequests sounds = play.Session.Sounds;
        sounds.TakeMade();
        IReadOnlyList<AcceptedSound> before = sounds.TakeAccepted();
        play.Session.DrawLooks();
        (string channel, AudioStream? sound, bool music, float gain, double from, float pitch) = sounds.TakeMade().Single();
        Expect.True(sound is not null && !music, "it is a sound, and no music");
        Expect.Equal(("look:" + Probe, 2f, 0.0, 1f), (channel, gain, from, pitch));
        Expect.True(sounds.TakeAccepted().Count == 0 && !sounds.HasQueuedSounds, "play is asked for none");
        StageOf(play).Free();
        Expect.True(sounds.TakeMade().Single() is (_, null, _, _, _, _) gone && gone.Channel == channel, "it stops as the look goes");
    }

    /// <summary>A look's music is heard over play's, as loud as it says; it goes on as another of the same look that had none heard goes, and stops as its own does.</summary>
    [Check]
    public void ALooksMusicIsHeardOverPlaysAndGoesWithIt()
    {
        using ModPlaying play = Playing(""" "glass": { "depth": "over_hud" } """, "return { draw = function(self) self:play_music('samus_fanfare', 0.5) end }");
        SoundRequests sounds = play.Session.Sounds;
        sounds.TakeMade();
        play.Session.DrawLooks();
        (string channel, AudioStream? piece, bool music, float gain, _, _) = sounds.TakeMade().Single();
        Expect.True(piece is not null && music, "it is a piece of music");
        Expect.Equal(("look_music:" + Probe, 0.5f), (channel, gain));

        var other = new HudStage(HudOf(play), play.Session.RoomInPlay!, Probe);
        HudOf(play).AddChild(other);
        other.Free();
        Expect.Equal(0, sounds.TakeMade().Count);
        StageOf(play).Free();
        Expect.True(sounds.TakeMade().Single() is (_, null, _, _, _, _) gone && gone.Channel == channel, "it stops as the look goes");
    }
}
