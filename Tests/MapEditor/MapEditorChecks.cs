using Engine.Core;
using Engine.Json;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Rooms;
using Godot;
using TileData = Engine.Values.TileData;

namespace MapEditor.Tests;

/// <summary>Checks of the map editor: what it does to a room, and that the game takes the mod it saves.</summary>
public sealed class MapEditorChecks : IDisposable
{
    /// <summary>The room the checks make, and one of the game's beside where it is put on the map.</summary>
    private const string Made = "rooms/norfair/sunken_shaft.room", Shaft = "rooms/norfair/red_pirate_shaft.room";

    /// <summary>A folder of the check's own, for the mod and what is saved of it.</summary>
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "map-editor-checks-" + Guid.NewGuid().ToString("N"));

    /// <summary>The mod.</summary>
    private readonly ModProject _project;

    /// <summary>A mod with nothing in it.</summary>
    public MapEditorChecks()
    {
        _project = new ModProject(GameDefinition.OfProject(), Path.Combine(_folder, "mod"));
        var things = new ThingSettings(_project);
        _project.FormsOf = what => things.Of(what).ToDictionary(setting => setting.Name, setting => setting.Form, StringComparer.Ordinal);
    }

    /// <summary>Takes the check's folder away.</summary>
    public void Dispose() => Directory.Delete(_folder, recursive: true);

    /// <summary>Makes the room, walled about, three screens by two, in the free cells beside the shaft.</summary>
    private void Make()
    {
        _project.Edit(state => NewRoom.Make(_project, state, "Sunken Shaft", "norfair", "unheated_norfair", new Vector2I(3, 2), RoomStart.Walled, "", out _));
        _project.Edit(state => AreaMap.Moved(_project, state, Made, new Vector2I(16, 7)));
    }

    /// <summary>The one layout of the room made.</summary>
    private RoomLayout Layout => _project.Layout(ModProject.LayoutsOf(_project.Room(Made))[0]);

    /// <summary>What the game finds wrong with the mod; "nothing" where it plays.</summary>
    private string Wrong => _project.WrongIn(Path.Combine(_folder, "tried")) ?? "nothing";

    /// <summary>Every layout of the game's is written back saying what it said, so that a mod's file says only what is changed.</summary>
    [Check]
    public void EveryLayoutIsWrittenAsItIs()
    {
        foreach (string path in _project.Game.Rooms.SelectMany(room => ModProject.LayoutsOf(_project.Room(room))).Distinct())
            Expect.Equal("{}", JsonLayers.Difference(_project.Layout(path).Write(), _project.Game.Read(path, static text => text)).Trim(), path);
    }

    /// <summary>A tile turned a quarter four times, or flipped twice, is the tile it was, its ground with its picture; one that cannot be turned on its side says so and no more.</summary>
    [Check]
    public void ATileTurnedAllTheWayRoundIsAsItWas()
    {
        int turned = 0;
        foreach (Tile tile in TileSets.Of(_project).PicturesOf("unheated_norfair"))
        {
            Expect.Equal(tile.Key, tile.Spun(Spin.Across)!.Spun(Spin.Across)!.Key, "flipped across twice");
            Expect.Equal(tile.Key, tile.Spun(Spin.Down)!.Spun(Spin.Down)!.Key, "flipped down twice");
            Tile? round = tile;
            for (int quarter = 0; quarter < 4; quarter++)
                round = round?.Spun(Spin.Quarter);
            if (round is null)
                continue;
            turned++;
            Expect.Equal(tile.Turn, round.Turn, "how the picture lies after four quarters");
            if (tile.Data.Kind != TileKind.Slope)
                Expect.Equal(tile.Key, round.Key, "after four quarters");
        }

        Expect.True(turned > 50, $"{turned} tiles were turned");

        // A plain slope, rising to the right, has its ground turned with it: a quarter clockwise it hangs from the ceiling's left.
        Tile slope = Tile.Of(new TileData { Kind = TileKind.Slope, Picture = "tiles/clear.png", Solid = [.. Enumerable.Range(1, 16)] });
        Tile quarter1 = slope.Spun(Spin.Quarter)!;
        Expect.Equal("16,15,14,13,12,11,10,9,8,7,6,5,4,3,2,1", string.Join(',', quarter1.Data.Solid!), "the slope's columns");
        Expect.True(quarter1.Data.From is null, "it still stands on the floor");
    }

    /// <summary>A block of two tiles turned on its side is still one block, said by its new top left.</summary>
    [Check]
    public void ABlockOfSeveralTilesIsTurnedWhole()
    {
        Stamp wide = TileSets.Of(_project).Blocks().Single(each => each.Block == "blocks/shot_block_permanent_break2x1.json").Stamp;
        Stamp tall = wide.Spun(Spin.Quarter)!;
        Expect.Equal(new Vector2I(1, 2), new Vector2I(tall.Columns, tall.Rows), "its size");
        Tile first = tall.Tiles[Vector2I.Zero], second = tall.Tiles[new Vector2I(0, 1)];
        Expect.True(first.Data is { Kind: TileKind.Block, Width: null, Height: 2 }, "the first is a block two tiles tall");
        Expect.Equal("0,-1", string.Join(',', second.Data.Continues!), "the second goes on from it");

        // Painting over one of its tiles leaves no half of a block behind.
        Make();
        RoomLayout painted = Layout.With(tall.At(new Vector2I(10, 10))).With([(new Vector2I(10, 11), Tile.Empty)]);
        Expect.Equal(TileKind.Empty, painted[10, 10].Data.Kind, "what is left of a block that lost a tile");
    }

    /// <summary>A door is made with its gap, its frame and its cap; moved, it walls its old gap up; and deleted, it leaves what led to it leading nowhere.</summary>
    [Check]
    public void ADoorIsMadeMovedAndDeletedWhole()
    {
        Make();
        Door ours = null!, theirs = null!;
        _project.Edit(state =>
        {
            state = Doors.Make(_project, state, new DoorPlace(Made, new Vector2I(2, 0), Side.Right), DoorCap.Colours.Red, out ours);
            state = Doors.Make(_project, state, new DoorPlace(Shaft, Vector2I.Zero, Side.Left), DoorCap.Colours.Blue, out theirs);
            return Doors.Link(_project, state, ours, theirs, bothWays: true);
        });
        Expect.True(!Layout[47, 6].IsSolid && !Layout[46, 9].IsSolid && Layout[47, 5].IsSolid, "the gap is cut, and no more than the gap");
        Expect.Equal(theirs.Name, Doors.From(_project, Doors.In(_project, Made).Single())?.Name, "where it leads");
        Expect.Equal(ours.Name, Doors.From(_project, Doors.In(_project, Shaft).Single(door => door.Name == theirs.Name))?.Name, "where that one leads back");
        Expect.Equal("nothing", Wrong, "with the door linked");

        _project.Edit(state => Doors.Move(_project, state, Doors.In(_project, Made).Single(), new DoorPlace(Made, new Vector2I(2, 1), Side.Right)));
        Expect.True(Layout[47, 6].IsSolid && !Layout[47, 22].IsSolid, "the old gap is walled up and the new one cut");
        Expect.Equal("nothing", Wrong, "with the door moved");

        ModState before = _project.State;
        _project.Edit(state => Doors.Remove(_project, state, Doors.In(_project, Made).Single()));
        Expect.True(!Doors.In(_project, Shaft).Single(door => door.Name == theirs.Name).Leads, "the other door leads nowhere");
        Expect.Equal(1, _project.Room(Made).ThingsOf().Members.Count, "what is left in the room");
        Expect.Equal("nothing", Wrong, "with the door deleted");
        _project.Undo();
        Expect.True(ReferenceEquals(before, _project.State), "undoing takes it all back at once");
    }

    /// <summary>A mod with a room and a tile of its own is saved to a zip, opened from it the same, and played by the game.</summary>
    [Check]
    public void AModSavedAndOpenedIsTheSame()
    {
        Make();
        var tile = new CustomTile("tiles/sunken/rust.png", "Rust", [[.. Enumerable.Range(0, CustomTile.Pixels).Select(at => at % 3 == 0 ? Colors.Transparent : new Color("7a4a35"))], CustomTile.Clear], CustomTile.Solid, 6, InFront: true);
        _project.Edit(state => state with { Tiles = state.Tiles.Add(tile.Path, tile) });
        string layout = ModProject.LayoutsOf(_project.Room(Made))[0];
        _project.Edit(state => state.EditLayout(_project, layout, tiles => tiles.With([(new Vector2I(8, 8), tile.Painted), (new Vector2I(9, 8), tile.Painted.Spun(Spin.Quarter)!)])));
        _project.Edit(state => Doors.Make(_project, state, new DoorPlace(Made, Vector2I.Zero, Side.Left), DoorCap.Colours.Grey, out _));
        Expect.Equal("nothing", Wrong, "as it was made");

        string zip = Path.Combine(_folder, "sunken.zip");
        _project.SaveTo(zip);
        Expect.True(!_project.IsUnsaved, "it is saved");
        Dictionary<string, string> saved = Said();
        _project.Begin(zip);
        Dictionary<string, string> opened = Said();
        Expect.Equal(string.Join('\n', saved.Keys), string.Join('\n', opened.Keys), "the files of the mod opened");
        foreach ((string path, string bytes) in saved)
            Expect.Equal(bytes, opened[path], path);
        Expect.Equal(2, _project.State.Tiles[tile.Path].Frames.Length, "the tile's pictures");
        Expect.Equal("nothing", Wrong, "as it was opened");

        Dictionary<string, string> Said() => _project.Files().ToDictionary(file => file.Key, file => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(file.Value)), StringComparer.Ordinal);
    }

    /// <summary>A hot room of the game's whose tiles are changed has its glow drawn again: as it was where its tiles are as they were, and gone where one is taken away.</summary>
    [Check]
    public void AHotRoomChangedGlowsAsItsTilesDo()
    {
        const string layout = "rooms/norfair/acid_snakes_tunnel_in_heated_norfair.json", glow = "rooms/norfair/acid_snakes_tunnel_in_heated_norfair.norfair_foreground_and_heat_phase.glow_front.png";
        Image was = _project.Game.ReadPicture(glow);
        RoomLayout tiles = _project.Layout(layout);
        Vector2I lit = Stamp.Places(new Rect2I(0, 0, tiles.Columns, tiles.Rows)).First(at => Lights(was, at));
        _project.Edit(state => state.EditLayout(_project, layout, all => all.With([(lit, Tile.Empty)])));
        var now = new Image();
        now.LoadPngFromBuffer(_project.Files()[glow]);
        Expect.Equal(was.GetSize(), now.GetSize(), "the size of the glow");
        Expect.True(!Lights(now, lit), "the tile taken away glows no more");
        int otherwise = Stamp.Places(new Rect2I(0, 0, tiles.Columns, tiles.Rows)).Count(at => at != lit && Lights(was, at) != Lights(now, at));
        Expect.Equal(0, otherwise, "tiles left as they were that glow otherwise");

        static bool Lights(Image picture, Vector2I tile) => Stamp.Places(new Rect2I(tile * Tile.Size, Tile.Size, Tile.Size)).Any(at => picture.GetPixel(at.X, at.Y).A > 0);
    }

    /// <summary>Whatever of the palette is put in a room is told enough that the game makes the room.</summary>
    [Check]
    public void EveryThingOfThePaletteCanBePutInARoom()
    {
        Make();
        IReadOnlyList<PlacedKind> kinds = _project.Definition.AllPlacedKinds;
        string folder = Path.Combine(_folder, "one");
        Directory.CreateDirectory(Path.Combine(folder, Path.GetDirectoryName(Made)!));
        foreach (string in_ in new[] { "enemies", "items", "objects" })
        {
            JsonObject room = _project.Room(Made);
            foreach (string what in _project.Content.DataNamesIn(in_).Select(name => $"{in_}/{name}.json"))
            {
                if (_project.Content.Read(what, static text => (JsonObject)JsonValue.Parse(text)).Text("scene").Length == 0)
                    continue;
                room = room.Within("things", things => things.Add(room.FreeName("Tried"), _project.Usual.New(what, Made, "unheated_norfair").With("at", JsonEdit.List(256, 200))));
            }

            File.WriteAllText(Path.Combine(folder, Made), room + "\n");
            Engine.Content.ContentLibrary content = _project.Game.WithNothingLaid();
            content.LayOver([folder]);
            new RoomBuilder(content, kinds).Build(Made).Free();
        }
    }
}
