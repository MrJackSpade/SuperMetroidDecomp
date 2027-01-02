using Engine.Actors;
using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Tests.Mods.Randomizer;

/// <summary>
/// Checks of a randomizer game as the game plays it from its layout (#5242): the Randomizer mod makes the layout, and its
/// own checks judge that (<c>Mods/randomizer/Tests</c>, <see cref="RandomizerModChecks"/>); these play what it lays, read
/// from its own code (<see cref="RandomizerMod"/>).
/// </summary>
public sealed class RandomizedPlayChecks
{
    /// <summary>The mod gives a way to play, the randomizer (#5242).</summary>
    [Check]
    public void TheModGivesTheRandomizerAsAWayToPlay()
    {
        ContentLibrary content = RandomizerMod.Content();
        Expect.True(Menus.WaysToPlayMode.AreIn(content));
        Expect.Equal("Randomizer", WaysToPlay.ScriptedScreen.Read(content, "modes/randomizer.json").Name);
    }

    /// <summary>
    /// A way to play's chance given no seed is drawn from a seed of the game's own, another each time: the Randomizer's
    /// page draws each world's seed so. An argument left out of an int? of the game's was 0, not null, so every world was
    /// drawn from the seed 0, and every randomizer game was the same (#5269).
    /// </summary>
    [Check]
    public void AWayToPlaysChanceGivenNoSeedIsDrawnAnewEachTime()
    {
        (double first, double second) = RandomizerMod.UnseededDraws();
        Expect.True(first != second, $"two draws of chance given no seed differ: {first} and {second}");
        Expect.True(first != new System.Random(0).Next(2147483647), $"the first is not drawn from the seed 0: {first}");
    }

    /// <summary>
    /// A job is stopped where it is as the way to play that ran it is left: the world of MAP the Randomizer is making,
    /// stopped as the player goes back from its page, fails there, stopped, and does not go on to the end. A job is not
    /// watched as code that hangs the game, whose notice stood over the page saying it was making the game, and was
    /// stopped by a touch of the screen on a phone (the report of 2026-12-19 that the randomizer was "tweaking").
    /// </summary>
    [Check]
    public void AJobIsStoppedWhereItIsWhenItsWayToPlayIsLeft()
    {
        Engine.Scripting.ModValue chosen = Engine.Scripting.ModValue.Of([
            new(Engine.Scripting.ModValue.Of("items"), Engine.Scripting.ModValue.Of(true)),
            new(Engine.Scripting.ModValue.Of("rooms"), Engine.Scripting.ModValue.Of("map")),
            new(Engine.Scripting.ModValue.Of("objectives"), Engine.Scripting.ModValue.Of("none")),
            new(Engine.Scripting.ModValue.Of("difficulty"), Engine.Scripting.ModValue.Of("easy")),
            new(Engine.Scripting.ModValue.Of("seed"), Engine.Scripting.ModValue.Of(5.0)),
        ]);
        Engine.Mods.ModeJob job = RandomizerMod.Generating(chosen);
        job.Stop();
        while (!job.IsOver)
            System.Threading.Thread.Sleep(1);
        Expect.True(job.FailedWith?.Message.Contains("stopped by the player", StringComparison.Ordinal) == true,
            $"it was stopped, not {(job.FailedWith is { } failed ? failed.Message : "made to the end")}");
    }

    /// <summary>
    /// A world of MAP clamps Samus's place within her screen arriving through a sand entry, as Map Rando does (#4948):
    /// Botwoon's right quicksand, joined to East Sand Hole's sand fall as a randomizer map joins them, lets her through 80
    /// pixels into its screen, where East Sand Hole has rock between its shafts; she arrives at 101, the least of Map
    /// Rando's range for the entry, in the sand fall, and falls to its floor, not stuck in the rock beside it, out of sight.
    /// </summary>
    [Check]
    public void AWorldOfMapClampsSamusArrivingThroughASandEntry()
    {
        const string tank = "rooms/maridia/botwoon_energy_tank.room", hole = "rooms/maridia/east_sand_hole.room";
        using var play = new GlitchPlay(tank, PixelPosition.FromWhole(848, 200), Facing.Right);
        WorldIndex index = play.Session.WorldIndex;
        var leads = new Dictionary<ExitRef, ExitRef?>(index.Authored.Leads)
        {
            [new ExitRef(tank, "ToBotwoonQuicksandRight")] = new ExitRef(hole, "FromEastAqueductQuicksandToEastSandHole"),
        };
        var oneMap = new Dictionary<string, Vector2I> { [index.Authored.Places[hole].Area] = Vector2I.Zero };
        play.Session.UseLayout(index.Laid(leads, index.Authored.Items, index.Authored.Places, oneMap, clamps: RandomizerMod.SandClamps()));

        int? arrivedAcross = null;
        for (int update = 0; update < 1500 && arrivedAcross is null; update++)
        {
            play.Step();
            if (play.Session.Mode is Engine.Core.PlayingMode playing && playing.Room.SceneFilePath == hole)
                arrivedAcross = play.Samus.Position.X.Whole;
        }

        Expect.True(arrivedAcross is not null, "she comes into East Sand Hole through Botwoon's right quicksand");
        Expect.Equal(0x65, arrivedAcross!.Value);
        play.Steps(200);
        Expect.True(play.Samus.Position.Y.Whole > 400, $"she falls to the floor of East Sand Hole, not held at {play.Samus.Position}");
    }

    /// <summary>
    /// Every door a world of MAP may deal a colour shows its cap in each colour, in every set of graphics its room is drawn
    /// with: where the cartridge has no door of the colour in a set, the cap was there and not to be seen (#5049).
    /// </summary>
    [Check]
    public void ADoorsCapIsSeenInEveryColourItMayBeDealt()
    {
        ContentLibrary content = RandomizerMod.Content();
        var unseen = new SortedSet<string>(StringComparer.Ordinal);
        var sets = new HashSet<string>(StringComparer.Ordinal);
        foreach (string path in WorldIndex.Of(ProjectDefinition.Loaded, content).Exits.OfType<AuthoredDoor>()
            .Where(door => door.Caps.Any(file => file.StartsWith("objects/door_cap_", StringComparison.Ordinal))).Select(door => door.Ref.Room).Distinct())
        {
            Room room = ProjectDefinition.Loaded.CreateRoom(path, content);
            string[] layouts = [.. room.Versions.Select(version => version.LayoutFile).Append(room.GetChildren().OfType<Terrain>().Single().LayoutFile).Where(file => file.Length > 0).Distinct()];
            KeptScripts.Keep(room);
            room.Free();
            foreach (string layout in layouts)
            {
                string graphics = content.Data<Engine.Values.TerrainLayoutData>(layout).Graphics ?? "";
                if (!sets.Add(graphics))
                    continue;
                foreach ((string cap, string look) in new[] { ("blue_cap", "closed"), ("red_cap", "red_closed"), ("green_cap", "green_closed"), ("yellow_cap", "yellow_closed") })
                {
                    using Image picture = content.DrawnWith(graphics).LoadTexture($"objects/door_cap/{ContentLibrary.ColouringOpening}{cap}}}/{look}.png").GetImage();
                    if (!picture.GetUsedRect().HasArea())
                        unseen.Add($"{graphics} {look}");
                }
            }
        }

        Expect.Equal("", string.Join("; ", unseen));
    }

    /// <summary>
    /// Every map of the pool joins into one map of the world (#4928): its doors joined across areas agree where each area
    /// of Zebes lies on it, every area of Zebes is joined, and on the pause screen's and the HUD's maps no two areas' cells
    /// or markers fall at one place (<see cref="Area.Joined"/> refuses that).
    /// </summary>
    [Check]
    public void EveryMapOfThePoolJoinsIntoOneMapOfTheWorld()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 1160), Facing.Right, null);
        WorldIndex index = play.Session.WorldIndex;
        // The first maps of the pool; that every map joins is the mod's own check (Mods/randomizer/Tests/worlds.luau).
        for (int at = 1; at <= 3; at++)
        {
            WorldLayout layout = RandomizerMod.Map(index, at, joined: true);
            IReadOnlyDictionary<string, Vector2I> joined = layout.JoinedAt;
            Expect.Equal(string.Join(",", Data.Areas.All.Where(area => area != Data.Areas.Ceres).Order(StringComparer.Ordinal)), string.Join(",", joined.Keys.Order(StringComparer.Ordinal)), $"on map {at} every area of Zebes is joined");
            foreach (string look in new[] { "areas", "hud/areas" })
            {
                Area whole = Area.Joined(Data.Areas.Crateria, joined.Select(each => (AreaMaps.Of(play.Session, layout, look, each.Key), each.Value)));
                Expect.True(whole.Cells.All(cell => cell.Place.X >= 0 && cell.Place.Y >= 0), $"on map {at} the {look} whole map begins at its corner");
            }
        }
    }

    /// <summary>
    /// Every item the cartridge's room states hold only under a state of the world (the Wrecked Ship's seven once
    /// Phantoon is defeated, the Final Missile and the Morph Ball Room's power bombs once Zebes is awake, the Pit Room's
    /// missiles once Samus has the Morph Ball and missiles) lies in every state in a randomizer game, as Map Rando's All
    /// Items Spawn patch has it and the logic counts on (#4931, #4932): its room's condition for it holds once the
    /// randomizer's fact is recorded, and the logic takes it with no lock; and the Morph Ball lies in every state.
    /// </summary>
    [Check]
    public void AnItemTheCartridgeHoldsOnlyUnderAStateLiesInEveryStateInARandomizerGame()
    {
        ContentLibrary content = RandomizerMod.Content();
        HashSet<string> locked = [.. RandomizerMod.LockedItems()];
        var spawned = new List<string>();
        // The rooms whose items any state holds once the randomizer's fact is recorded, and the Morph Ball's.
        IEnumerable<string> rooms = RandomizerMod.GameRooms()
            .Where(file => file.Value.Contains($"\"{Data.StoryEvents.AllItemsSpawn}\"", StringComparison.Ordinal))
            .Select(file => file.Key).Append("rooms/brinstar/morph_ball.room").Distinct().Order(StringComparer.Ordinal);
        foreach (string scene in rooms)
        {
            Room made = ProjectDefinition.Loaded.CreateRoom(scene, content);
            try
            {
                foreach (Item item in ItemsIn(made))
                {
                    if (item.RememberedAs == "morph_ball_exposed_morph_ball")
                        Expect.True(item.PresentWhen is null, "the Morph Ball lies in every state of its room");
                    if (item.PresentWhen is not { Kind: ConditionKind.Any } any
                        || !any.Parts.Any(part => part is { Kind: ConditionKind.FactRecorded } && part.About == Data.StoryEvents.AllItemsSpawn))
                        continue;
                    Expect.False(locked.Contains(item.RememberedAs), $"{item.RememberedAs} is taken in the logic with no lock");
                    spawned.Add(item.RememberedAs);
                }
            }
            finally
            {
                made.Free();
            }
        }

        Expect.Equal(10, spawned.Count, $"the items there in every state in a randomizer game: {string.Join(", ", spawned)}");
    }

    /// <summary>Every item in <paramref name="node"/>, however deep.</summary>
    /// <param name="node">A room, or anything within one; an item is not looked inside.</param>
    private static IEnumerable<Item> ItemsIn(Node node) =>
        node.GetChildren().SelectMany(child => child is Item item ? [item] : ItemsIn(child));

    /// <summary>
    /// A world of MAP's maps are made of its rooms' pieces: each looks' map of each area has a moved room's own cells
    /// where the room now lies, drawn from the sheets of the room's own area, and no two rooms' pieces share a cell.
    /// </summary>
    [Check]
    public void AWorldOfMapDrawsEachRoomsOwnCellsWhereItNowLiesFromItsOwnAreasSheets()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 1160), Facing.Right, null);
        WorldIndex index = play.Session.WorldIndex;
        WorldLayout layout = RandomizerMod.Map(index, 1);
        foreach (string look in new[] { "areas", "hud/areas", "menus/save_map/areas" })
        {
            foreach (string area in index.Rooms.Select(room => layout.PlaceOf(room).Area).Where(area => area.Length > 0).Distinct())
                _ = AreaMaps.Of(play.Session, layout, look, area);
        }

        string moved = index.Rooms.Order(StringComparer.Ordinal)
            .First(room => index.ShapeOf(room).Count > 0 && layout.PlaceOf(room).Area != index.PlaceOf(room).Area);
        RoomPlace authored = index.PlaceOf(moved), placed = layout.PlaceOf(moved);
        Area own = Area.Read(play.Session.Content, $"areas/{authored.Area}.json");
        Area drawn = AreaMaps.Of(play.Session, layout, "areas", placed.Area);
        foreach (Vector2I cell in index.ShapeOf(moved, layout.Shapes).Where(cell => own.CellAt(authored.MapCell.X + cell.X, authored.MapCell.Y + cell.Y) is not null))
        {
            AreaCell from = own.CellAt(authored.MapCell.X + cell.X, authored.MapCell.Y + cell.Y)!;
            AreaCell now = drawn.CellAt(placed.MapCell.X + cell.X, placed.MapCell.Y + cell.Y) ?? throw new CheckFailedException($"{moved}'s cell {cell} is not drawn where it now lies.");
            Expect.Equal(from.Shows, now.Shows);
            Expect.Equal(from.Sheet, now.Sheet);
        }
    }
}
