using Engine.Content;
using Engine.Core;
using Engine.Json;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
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
        Expect.True(first.Written.Data is { Kind: TileKind.Block, Width: null, Height: 2 }, "the first is written as a block two tiles tall");
        Expect.Equal("0,-1", string.Join(',', second.Written.Data.Continues!), "the second is written as going on from it");
    }

    /// <summary>Each tile of a block of several in the game's rooms is told and changed by itself, and those left are blocks of one tile of its kind, which the game takes.</summary>
    [Check]
    public void ATileOfABlockOfSeveralIsChangedByItself()
    {
        const string one = "blocks/shot_block_permanent_break1x1.json", four = "blocks/shot_block_permanent_break2x2.json";
        string path = _project.Game.Rooms.SelectMany(room => ModProject.LayoutsOf(_project.Room(room))).First(layout => PlacesOf(_project.Layout(layout)).Any());
        RoomLayout was = _project.Layout(path);
        Vector2I corner = PlacesOf(was).First();
        Vector2I[] all = [.. Stamp.Places(new Rect2I(corner, 2, 2))];
        foreach (Vector2I at in all)
            Expect.Equal(one, TileSets.BehaviourOf(was[at.X, at.Y]), $"what the tile at {at} is said to behave as");

        Vector2I changed = corner + Vector2I.One;
        _project.Edit(state => state.EditLayout(_project, path, layout => layout.With([(changed, TileSets.Of(_project).Behaving(layout[changed.X, changed.Y], "solid", layout.Graphics))])));
        RoomLayout now = RoomLayout.Read(_project.Layout(path).Write());
        foreach (Vector2I at in all)
        {
            Expect.Equal(at == changed ? "solid" : one, TileSets.BehaviourOf(now[at.X, at.Y]), $"what the tile at {at} is written as");
            Expect.Equal(was[at.X, at.Y].Picture, now[at.X, at.Y].Picture, $"the picture at {at}");
            Expect.True(now[at.X, at.Y].Part is null, $"the tile at {at} is of no block of several");
        }

        Expect.Equal("nothing", Wrong, "with a tile of the block changed");

        static IEnumerable<Vector2I> PlacesOf(RoomLayout layout) => Stamp.Places(new Rect2I(0, 0, layout.Columns, layout.Rows)).Where(at => layout[at.X, at.Y].Written.Data.Block == four);
    }

    /// <summary>A door is made with its gap, its frame and its cap; moved, it walls its old gap up; and deleted, it leaves what led to it leading nowhere.</summary>
    [Check]
    public void ADoorIsMadeMovedAndDeletedWhole()
    {
        Make();
        string room = _project.Room(Shaft).ToString();
        _project.Edit(state => Doors.Make(_project, state, new DoorPlace(Shaft, Vector2I.Zero, Side.Left), DoorCap.Colours.Blue, out _));
        _project.Undo();
        Expect.Equal(room, _project.Room(Shaft).ToString(), "the room once a door made in it is undone");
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

    /// <summary>
    /// A backdrop's picture is an image of its own (#5839): the game's rooms name each one's PNG, whatever they are drawn with, and every one
    /// is there; one of the mod's own is saved with it and played; one that is not there is told of before the mod is played.
    /// </summary>
    [Check]
    public void ABackdropIsAPictureOfItsOwn()
    {
        foreach (string room in _project.Game.Rooms)
        {
            JsonObject file = _project.Room(room);
            // Whatever of the backdrops' folder a room names, a backdrop's or a sprite's kept there, is named by its own path and is there.
            foreach (string named in Texts(file).Where(text => text.StartsWith(Backdrops.Folder + "/", StringComparison.Ordinal)))
            {
                Expect.True(!named.Contains(ContentLibrary.GraphicsPlaceholder, StringComparison.Ordinal), $"{room} names {named} by its graphics");
                Expect.True(_project.Game.Has(named), $"{room} names {named}, which is not there");
            }

            Expect.Equal("", string.Join(", ", Backdrops.WithoutPictures(_project, _project.Game, file, ModProject.LayoutsOf(file).Select(layout => _project.Layout(layout).Graphics))), room);
        }

        // The Wrecked Ship's power on shows the backdrop coloured for it.
        JsonObject attic = _project.Room("rooms/wrecked_ship/assembly_line.room");
        Expect.True(attic.ThingsOf().Members.Select(each => each.Value).OfType<JsonObject>().Any(thing => thing.Text("picture").StartsWith("backdrops/wrecked_ship_power_on/", StringComparison.Ordinal)
            && thing["present_when"]!.Same(new JsonObject().Add("fact_recorded", new JsonText("phantoon_defeated")))), "the Assembly Line's backdrop with the power on");

        Make();
        const string backdrop = "Backdrop";
        _project.Edit(state => state.EditRoom(_project, Made, json => json.Within("things", things => things.With(backdrop, _project.Usual.New("backdrop", Made, "unheated_norfair")))));
        Expect.Equal("nothing", Wrong, "with a backdrop as the game's rooms most often have one");
        string png = Path.Combine(_folder, "Stars Above.png");
        Image stars = Image.CreateEmpty(64, 32, false, Image.Format.Rgba8);
        stars.Fill(new Color("203050"));
        stars.SavePng(png);
        _project.Edit(state => Backdrops.WithOwnPicture(_project, state, Made, backdrop, png));
        string picture = _project.Room(Made).ThingOf(backdrop)!.Text("picture");
        Expect.Equal($"backdrops/{_project.Manifest.Id}/stars_above.png", picture, "the picture of the mod's own");
        Expect.True(_project.Files().ContainsKey(picture), "the picture among the mod's files");
        Expect.True(((JsonObject)((JsonObject)JsonValue.Parse(System.Text.Encoding.UTF8.GetString(_project.Files()[PictureNames.File])))["pictures"]!)[picture] is not null, "its name among the mod's pictures");
        Expect.Equal("nothing", Wrong, "with a picture of its own");

        _project.Edit(state => state.EditRoom(_project, Made, json => json.EditThing(backdrop, each => each.With("picture", new JsonText("backdrops/nowhere/none.png")))));
        Expect.True(Wrong.Contains("backdrops/nowhere/none.png", StringComparison.Ordinal), $"a picture that is not there: {Wrong}");

        static IEnumerable<string> Texts(JsonValue value) => value switch
        {
            JsonText text => [text.Value],
            JsonObject json => json.Members.SelectMany(each => Texts(each.Value)),
            JsonArray list => list.Items.SelectMany(Texts),
            _ => [],
        };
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

    /// <summary>An item is shown about its place, as the game shows it: the tile it lies in is the tile it is drawn over.</summary>
    [Check]
    public void AnItemIsShownInTheTileItLiesIn()
    {
        JsonObject tank = _project.Room("rooms/wrecked_ship/assembly_line.room").ThingOf("MissileTank")!;
        (Texture2D picture, Vector2I corner) = new ThingSettings(_project).PictureOf(tank, "wrecked_ship_power_on")!.Value;
        Expect.Equal(new Rect2I(45 * Tile.Size, 8 * Tile.Size, Tile.Size, Tile.Size), new Rect2I(RoomEdits.PlaceOf(tank)!.Value + corner, (Vector2I)picture.GetSize()), "where the missile tank is drawn");
    }

    /// <summary>
    /// A room is drawn as the game shows it as it is entered (#5822-#5835): a step of several pieces whole, a thing the game puts
    /// together of several pictures with all of them, the patches its things lay then, Ceres's doors and its turning floor.
    /// </summary>
    [Check]
    public void ARoomIsDrawnAsItIsEntered()
    {
        var things = new ThingSettings(_project);
        JsonObject save = _project.Room("rooms/maridia/glass_tunnel_save.room"), refill = _project.Room("rooms/maridia/maridia_energy_refill.room");
        Expect.True(things.PictureOf(save.ThingOf("PipeMouthUpsideDown")!, "save_station") is not null, "the pipe mouth under the save station, a step of pieces");
        Expect.True(things.PictureOf(_project.Room("rooms/maridia/east_tunnel.room").ThingOf("Gate")!, "sandless_maridia") is not null, "East Tunnel's gate, a step of pieces");
        Expect.True(things.PictureOf(_project.Room("rooms/maridia/glass_tunnel.room").ThingOf("GlassTube")!, "sandless_maridia") is not null, "the glass tube, by the picture its data names");

        // The station with its arms shows more than its picture at rest does by itself.
        ContentLibrary blue = _project.Content.DrawnWith("blue_refill");
        int whole = Shown(things.PictureOf(refill.ThingOf("EnergyStation")!, "blue_refill")!.Value.Picture);
        int alone = Shown(blue.LoadPicture(FrameTimeline.Read(blue, "objects/energy_station_rest.json").Steps[0].Picture));
        Expect.True(whole > alone, $"the energy station shows {whole} pixels with its arms, {alone} at rest by itself");

        Expect.Equal("draygon_cannon_upper_left_broken", string.Join(',', _project.Room("rooms/maridia/draygon.room").ThingsOf().Members
            .Select(each => each.Value).OfType<JsonObject>().SelectMany(things.PatchesOf)), "the patches Draygon's room's things lay as it is entered");
        Expect.Equal(2, Doors.In(_project, "rooms/ceres/falling_tile.room").Count(door => door.Leads), "Ceres's doors");
        Expect.True(things.BehindOf(_project.Room("rooms/ceres/ceres_elevator.room").ThingOf("Floor")!) is { IsRock: true }, "Ceres's elevator shaft, a turning floor drawn as its rock");

        static int Shown(Texture2D picture) => ContentLibrary.PixelsOf(picture) is var pixels
            ? Stamp.Places(new Rect2I(Vector2I.Zero, pixels.GetSize())).Count(at => pixels.GetPixel(at.X, at.Y).A > 0) : 0;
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
            ContentLibrary content = _project.Game.WithNothingLaid();
            content.LayOver([folder]);
            new RoomBuilder(content, kinds).Build(Made).Free();
        }
    }

    /// <summary>An area of the mod's own, with a room linked to one of the game's, is taken by the game, and is on the map and on the HUD's; and it is gone whole when it is deleted.</summary>
    [Check]
    public void AnAreaIsMadeWithItsMaps()
    {
        string area = "", room = "";
        _project.Edit(state => NewArea.Make(_project, state, "Sunken Keep", "norfair", out area));
        ModState empty = _project.State;
        Expect.Equal("sunken_keep", area, "its name in the files");
        Expect.Equal("nothing", Wrong, "with no room");
        _project.Edit(state => NewRoom.Make(_project, state, "Hall", area, "unheated_norfair", new Vector2I(2, 1), RoomStart.Walled, "", out room));
        _project.Edit(state =>
        {
            state = Doors.Make(_project, state, new DoorPlace(room, new Vector2I(1, 0), Side.Right), DoorCap.Colours.Green, out Door ours);
            state = Doors.Make(_project, state, new DoorPlace(Shaft, Vector2I.Zero, Side.Left), DoorCap.Colours.Blue, out Door theirs);
            return Doors.Link(_project, state, ours, theirs, bothWays: true);
        });
        Expect.Equal("nothing", Wrong, "with a room");
        ContentLibrary played = Played();
        foreach (string map in new[] { "areas/sunken_keep.json", "hud/areas/sunken_keep.json" })
            Expect.Equal(2, Area.Read(played, map).Cells.Count, $"the cells of {map}");
        var kept = new Game.Compatibility.KeptExploredMaps();
        kept.MarkLive(3, 4);
        kept.PassDoor("norfair", area);
        kept.PassDoor(area, "norfair");
        Expect.True(kept.IsExploredInCopy("norfair", 3, 4), "the map kept of the area left is there again after a door into the mod's and back");
        Expect.Equal("SUNKEN KEEP", GameText.Read(played, "languages/english.json").Get("pause_area_sunken_keep"), "what the game calls it");

        _project.Undo();
        _project.Undo();
        Expect.True(ReferenceEquals(empty, _project.State), "the room is undone");
        _project.Edit(state => NewArea.Deleted(_project, state, area));
        Expect.Equal(InstalledMods.ManifestFile, string.Join(' ', _project.Files().Keys), "what is left of it");
    }

    /// <summary>A room the mod adds to an area of the game's is on the HUD's map as it is on the pause screen's, and the rest of that map is as it was.</summary>
    [Check]
    public void ANewRoomIsOnTheHudsMap()
    {
        Make();
        Expect.Equal("nothing", Wrong, "the mod");
        Area was = Area.Read(_project.Game, "hud/areas/norfair.json"), now = Area.Read(Played(), "hud/areas/norfair.json");
        Expect.Equal(was.Cells.Count + 6, now.Cells.Count, "the cells of the map");
        foreach (AreaCell cell in was.Cells)
            Expect.True(now.Cells.Contains(cell), $"the cell at {cell.Place} is as it was");
    }

    /// <summary>An item of the mod's own has its words, what it lets Samus do and its picture in the game, comes back from the zip, and leaves nothing when it is deleted.</summary>
    [Check]
    public void AnItemIsMadeOfOneOfTheGames()
    {
        string item = "";
        var tile = new CustomTile("tiles/sunken/boots.png", "Boots", [CustomTile.Clear, [.. Enumerable.Repeat(Colors.Red, CustomTile.Pixels)]], CustomTile.Solid, 6, InFront: false);
        _project.Edit(state => MadeThings.Make(_project, state, MadeThings.Items, "Rocket Boots", "items/hi_jump_boots.json", out item));
        _project.Edit(state => MadeThings.WithAbility(_project, state, item, "screw_attack", on: true));
        _project.Edit(state => MadeThings.WithPicture(_project, state with { Tiles = state.Tiles.Add(tile.Path, tile) }, item, tile));
        Expect.Equal("nothing", Wrong, "the mod");
        ItemType read = ItemType.Read(Played(), item);
        Expect.Equal("rocket_boots", read.GrantsEquipment, "what it grants");
        Expect.Equal("ROCKET BOOTS", GameText.Read(Played(), "languages/french.json").Get("rocket_boots_title"), "what the game calls it");

        string zip = Path.Combine(_folder, "boots.zip");
        _project.SaveTo(zip);
        _project.Begin(zip);
        Expect.Equal(item, string.Join(' ', MadeThings.In(_project, _project.State, MadeThings.Items)), "the items of the mod opened");
        Expect.Equal("high_jump,screw_attack", string.Join(',', MadeThings.AbilitiesOf(_project, item).Order(StringComparer.Ordinal)), "what it lets Samus do");
        Expect.Equal(tile.Path, MadeThings.PictureOf(_project, _project.State, item), "its picture");
        _project.Edit(state => MadeThings.Deleted(_project, state, item));
        Expect.True(!_project.Files().Keys.Any(path => path.StartsWith("items/", StringComparison.Ordinal) || path.StartsWith("languages/", StringComparison.Ordinal) || path == "equipment.json"), "what is left of it");
    }

    /// <summary>An enemy made of any of the game's is read by the game with its values changed, with code that goes on as it did, and with code that is all its own.</summary>
    [Check]
    public void AnEnemyIsMadeOfAnyOfTheGames()
    {
        IReadOnlyList<string> all = MadeThings.ToMakeFrom(_project, MadeThings.Enemies);
        Expect.True(all.Count > 90, $"{all.Count} may be made from");
        foreach (bool walks in new[] { false, true })
        {
            _project.Begin(null);
            foreach (string from in all.Where(from => !walks || MadeThings.MayBeAllCode(_project, _project.State, from)))
            {
                _project.Edit(state =>
                {
                    state = MadeThings.Make(_project, state, MadeThings.Enemies, "own " + MadeThings.IdOf(from), from, out string made);
                    state = MadeThings.WithValue(_project, state, made, ["health"], new JsonNumber(77));
                    return walks ? MadeThings.WithWalkersCode(_project, state, made, new Rect2I(0, 0, 16, 16)) : MadeThings.WithOwnCode(_project, state, made);
                });
            }

            _project.WriteTo(Path.Combine(_folder, "tried"));
            ContentLibrary played = Played();
            string[] made = [.. MadeThings.In(_project, _project.State, MadeThings.Enemies)];
            Expect.True(made.Length > 80, $"{made.Length} are made");
            Expect.Equal("", string.Join('\n', made.Select(WrongWith).Where(wrong => wrong.Length > 0)), walks ? "with code that is all their own" : "with code that goes on as they did");

            string WrongWith(string path)
            {
                try
                {
                    return MadeThings.WrongWith(_project, played, path) ?? "";
                }
                catch (ContentException wrong)
                {
                    return wrong.Message;
                }
            }
        }

        string one = "enemies/own_zeela.json";
        _project.Edit(state => MadeThings.WithoutCode(_project, state, one));
        Expect.Equal("health,made_from", string.Join(',', _project.State.Own(_project, one).Members.Select(member => member.Key).Order(StringComparer.Ordinal)), "what an enemy says with its code gone");
        _project.Edit(state => state.WithText("code/own_waver.luau", "local x = = 2"));
        Expect.True(Wrong.Contains("own_waver.luau:1", StringComparison.Ordinal), $"code that cannot be run is told by its line: {Wrong}");
    }

    /// <summary>Rooms saved for another mod are a mod by themselves, and are the same in the mod they are taken into, their doors leading where they led once both rooms are there.</summary>
    [Check]
    public void RoomsAreTakenFromOneModToAnother()
    {
        Make();
        string enemy = "", second = "";
        var tile = new CustomTile("tiles/sunken/rust.png", "Rust", [CustomTile.Clear], CustomTile.Solid, 6, InFront: false);
        string layout = ModProject.LayoutsOf(_project.Room(Made))[0];
        _project.Edit(state => MadeThings.WithOwnCode(_project, MadeThings.Make(_project, state, MadeThings.Enemies, "Angry Hopper", "enemies/sidehopper.json", out enemy), enemy));
        _project.Edit(state => (state with { Tiles = state.Tiles.Add(tile.Path, tile) }).EditLayout(_project, layout, tiles => tiles.With([(new Vector2I(8, 8), tile.Painted)])));
        _project.LayMade();
        _project.Edit(state => state.EditRoom(_project, Made, room => room.Within("things", things => things.With("Hopper", _project.Usual.New(enemy, Made, "unheated_norfair").With("at", JsonEdit.List(200, 200))))));
        _project.Edit(state => NewArea.Make(_project, state, "Keep", "norfair", out _));
        _project.Edit(state => NewRoom.Make(_project, state, "Hall", "keep", "unheated_norfair", Vector2I.One, RoomStart.Walled, "", out second));
        _project.Edit(state =>
        {
            state = Doors.Make(_project, state, new DoorPlace(Made, Vector2I.Zero, Side.Left), DoorCap.Colours.Red, out Door ours);
            state = Doors.Make(_project, state, new DoorPlace(second, Vector2I.Zero, Side.Right), DoorCap.Colours.Blue, out Door theirs);
            return Doors.Link(_project, state, ours, theirs, bothWays: true);
        });
        Expect.Equal("nothing", Wrong, "the mod");

        var other = new ModProject(_project.Definition, Path.Combine(_folder, "other"));
        var between = new ModProject(_project.Definition, Path.Combine(_folder, "between"));
        foreach (string room in new[] { Made, second })
        {
            RoomExchange.Export(_project, between, [room]);
            Expect.Equal("nothing", between.WrongIn(Path.Combine(_folder, "tried")) ?? "nothing", $"{room} by itself");
            string zip = Path.Combine(_folder, "room.zip");
            between.SaveTo(zip);
            between.Begin(zip);
            Expect.Equal(0, RoomExchange.Clashes(other, between).Count, "what is there already");
            Expect.Equal(room, string.Join(' ', RoomExchange.Import(other, between, new HashSet<string>())), "the rooms taken");
        }

        Expect.Equal("nothing", other.WrongIn(Path.Combine(_folder, "tried")) ?? "nothing", "the mod they are taken into");
        foreach (string room in new[] { Made, second })
            Expect.Equal(_project.Room(room).ToString(), other.Room(room).ToString(), room);
        Expect.True(other.State.Tiles.ContainsKey(tile.Path) && MadeThings.AreSame(_project, other, enemy), "the tile and the enemy");

        // A room both have, otherwise, is told of, and kept or replaced as is asked.
        _project.Edit(state => state.EditLayout(_project, layout, tiles => tiles.With([(new Vector2I(9, 8), tile.Painted)])));
        RoomExchange.Export(_project, between, [Made, second]);
        Expect.Equal(Made, string.Join(' ', RoomExchange.Clashes(other, between)), "what is there otherwise");
        RoomExchange.Import(other, between, new HashSet<string> { Made });
        Expect.True(other.Layout(layout)[9, 8] == Tile.Empty, "the room kept");
        RoomExchange.Import(other, between, new HashSet<string>());
        Expect.True(other.Layout(layout)[9, 8] == tile.Painted, "the room replaced");
    }

    /// <summary>A pattern is the same read again, with a block of several tiles and a tile the mod draws, which is put in a mod that has it not.</summary>
    [Check]
    public void APatternIsKept()
    {
        var tile = new CustomTile("tiles/sunken/rust.png", "Rust", [[.. Enumerable.Repeat(Colors.Red, CustomTile.Pixels)]], CustomTile.Solid, 6, InFront: false);
        _project.Edit(state => state with { Tiles = state.Tiles.Add(tile.Path, tile) });
        Stamp wide = TileSets.Of(_project).Blocks().Single(each => each.Block == "blocks/shot_block_permanent_break2x1.json").Stamp;
        var stamp = new Stamp(2, 2, wide.Tiles.Add(new Vector2I(0, 1), tile.Painted));
        string folder = Path.Combine(_folder, "patterns");
        new Patterns(folder).Save(_project, "Two by two", stamp);
        Pattern read = new Patterns(folder).All.Single();
        Expect.Equal("Two by two", read.Name, "its name");
        Expect.Equal(3, read.Stamp.Tiles.Count, "its tiles");
        foreach ((Vector2I at, Tile each) in stamp.Tiles)
            Expect.True(ReferenceEquals(each, read.Stamp.Tiles[at]), $"the tile at {at}");
        _project.Begin(null);
        Expect.True(Patterns.WithDrawn(_project.State, read).Tiles[tile.Path].LooksAs(tile), "the tile it brings");
    }

    /// <summary>The game's files with the mod laid over them, as it was last tried.</summary>
    private ContentLibrary Played()
    {
        ContentLibrary content = _project.Game.WithNothingLaid();
        content.LayOver([Path.Combine(_folder, "tried")]);
        return content;
    }
}
