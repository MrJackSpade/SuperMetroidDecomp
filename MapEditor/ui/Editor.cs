using Engine.Core;
using Game.Rooms;
using Godot;

namespace MapEditor;

/// <summary>What the left mouse button does in a room.</summary>
internal enum Tool
{
    /// <summary>Picks a thing up, or marks out tiles.</summary>
    Select,

    /// <summary>Paints with the brush.</summary>
    Pencil,

    /// <summary>Fills an area marked out with the brush.</summary>
    Rectangle,

    /// <summary>Fills every tile alike that touches the one pressed.</summary>
    Fill,

    /// <summary>Clears tiles.</summary>
    Eraser,

    /// <summary>Takes the tile pressed for the brush.</summary>
    PickTile,
}

/// <summary>What of a room is shown.</summary>
internal enum Layer
{
    /// <summary>The picture behind the room.</summary>
    Backdrop,

    /// <summary>The tiles.</summary>
    Tiles,

    /// <summary>The lines about what is solid, and what each block is.</summary>
    Collision,

    /// <summary>Enemies, items and objects.</summary>
    Things,

    /// <summary>The doors.</summary>
    Doors,

    /// <summary>The surface of a liquid.</summary>
    Liquid,

    /// <summary>The areas the camera and triggers go by.</summary>
    CameraZones,
}

/// <summary>What is about to be put in a room by the next press in it.</summary>
/// <param name="What">The file that defines it, or its kind; empty for a door.</param>
/// <param name="IsDoor">Whether it is a door.</param>
/// <param name="Cap">A door's cap; null for none.</param>
internal sealed record Placing(string What, bool IsDoor = false, DoorCap.Colours? Cap = null);

/// <summary>
/// What every part of the editor's window shares: the mod being made, what is open and chosen of it, and the tool in hand. A part that
/// changes any of it says so (<see cref="Show"/>), and each is drawn again of what it is now.
/// </summary>
internal sealed class Editor
{
    /// <summary>An editor with a new mod.</summary>
    public Editor(GameDefinition definition)
    {
        Project = new ModProject(definition, ProjectSettings.GlobalizePath("user://map_editor/mod"));
        Pictures = new TilePictures(Project);
        Things = new ThingSettings(Project);
        Project.FormsOf = what => Things.Of(what).ToDictionary(setting => setting.Name, setting => setting.Form, StringComparer.Ordinal);
        Room = Project.Rooms[0];
        Project.Changed += () =>
        {
            KeepChosen();
            Show();
        };
        Brush = Stamp.Of(Sets.PicturesOf(Layout.Graphics)[0]);
        Set = Layout.Graphics;
    }

    /// <summary>The mod.</summary>
    public ModProject Project { get; }

    /// <summary>The patterns saved.</summary>
    public Patterns Patterns { get; } = new(ProjectSettings.GlobalizePath("user://map_editor/patterns"));

    /// <summary>What each tile looks like.</summary>
    public TilePictures Pictures { get; }

    /// <summary>What each thing may be told.</summary>
    public ThingSettings Things { get; private set; }

    /// <summary>The tiles there are to paint with.</summary>
    public TileSets Sets => TileSets.Of(Project);

    /// <summary>Told that anything shared has changed.</summary>
    public event Action? Changed;

    /// <summary>Has every part of the window drawn again.</summary>
    public void Show() => Changed?.Invoke();

    /// <summary>The room open.</summary>
    public string Room { get; private set; }

    /// <summary>Which of the room's versions is shown, by its name.</summary>
    public string Version { get; private set; } = "";

    /// <summary>The tool in hand.</summary>
    public Tool Tool { get; set; } = Tool.Pencil;

    /// <summary>The brush.</summary>
    public Stamp Brush { get; set; }

    /// <summary>The set of tiles the palette shows.</summary>
    public string Set { get; set; }

    /// <summary>What the next press puts in the room; null for nothing.</summary>
    public Placing? Placing { get; set; }

    /// <summary>The thing chosen, by its name in the room; empty for none.</summary>
    public string Thing { get; set; } = "";

    /// <summary>The tiles marked out; null for none.</summary>
    public Rect2I? Region { get; set; }

    /// <summary>What is shown of the room.</summary>
    public HashSet<Layer> Layers { get; } = [Layer.Backdrop, Layer.Tiles, Layer.Things, Layer.Doors, Layer.Liquid];

    /// <summary>The open room's file.</summary>
    public Engine.Json.JsonObject RoomFile => Project.Room(Room);

    /// <summary>The area the world's screen shows: the open room's, or one with no room yet.</summary>
    public string Area { get; private set; } = "";

    /// <summary>The path of the layout shown.</summary>
    public string LayoutPath => LayoutOf(RoomFile, Version);

    /// <summary>The path of the layout one of a room's versions is drawn with: its own, or else the terrain's.</summary>
    public static string LayoutOf(Engine.Json.JsonObject room, string version) =>
        ((room["versions"] as Engine.Json.JsonObject)?[version] as Engine.Json.JsonObject)?.Text("layout_file") is { Length: > 0 } own ? own : ModProject.LayoutsOf(room)[0];

    /// <summary>The layout shown.</summary>
    public RoomLayout Layout => Project.Layout(LayoutPath);

    /// <summary>The door chosen; null for none.</summary>
    public Door? Door => Thing.Length > 0 && RoomFile.ThingOf(Thing)?.Text("kind") == Doors.Kind ? Doors.Of(Room, Thing, RoomFile.ThingOf(Thing)!) : null;

    /// <summary>Opens a room.</summary>
    /// <param name="room">Its file.</param>
    /// <param name="thing">The thing of it to choose; empty for none.</param>
    public void Open(string room, string thing = "")
    {
        (Room, Thing, Region, Placing) = (room, thing, null, null);
        Version = VersionsOf(RoomFile).LastOrDefault() ?? "";
        Set = Layout.Graphics;
        Area = RoomFile.Text("area");
        Show();
    }

    /// <summary>Shows an area: its first room is opened, where it has one and the open room is of another.</summary>
    public void OpenArea(string area)
    {
        if (RoomFile.Text("area") != area && Project.Rooms.FirstOrDefault(room => Project.Room(room).Text("area") == area) is { } first)
            Open(first);
        else
        {
            Area = area;
            Show();
        }
    }

    /// <summary>Lets go of what is chosen, so that the room itself is.</summary>
    public void ChooseRoom()
    {
        (Placing, Region, Thing) = (null, null, "");
        Show();
    }

    /// <summary>Shows another of the room's versions.</summary>
    public void ShowVersion(string version)
    {
        Version = version;
        Show();
    }

    /// <summary>The names of a room's versions, in order.</summary>
    public static IReadOnlyList<string> VersionsOf(Engine.Json.JsonObject room) => [.. (room["versions"] as Engine.Json.JsonObject)?.Members.Select(version => version.Key) ?? []];

    /// <summary>Begins a new mod, or opens one.</summary>
    /// <param name="zip">The mod's zip; null for a new one.</param>
    public void Begin(string? zip)
    {
        Pictures.Forget();
        Things = new ThingSettings(Project);
        Project.Begin(zip);
        Open(Project.Rooms.FirstOrDefault(room => Project.IsNew(room) || Project.IsChanged(room)) ?? Project.Rooms[0]);
    }

    /// <summary>Changes the layout shown.</summary>
    public void EditLayout(Func<RoomLayout, RoomLayout> change, bool joins = false)
    {
        string path = LayoutPath;
        Project.Edit(state => state.EditLayout(Project, path, change), joins);
    }

    /// <summary>Changes the open room's file.</summary>
    public void EditRoom(Func<Engine.Json.JsonObject, Engine.Json.JsonObject> change, bool joins = false)
    {
        string room = Room;
        Project.Edit(state => state.EditRoom(Project, room, change), joins);
    }

    /// <summary>
    /// Turns the tiles marked out, or the brush where none are. Answers whether it could: a slope that cannot lie on its side leaves
    /// everything as it was.
    /// </summary>
    public bool Spin(Spin spin)
    {
        if (Region is not { } region)
        {
            if (Turned(Brush, spin) is not { } brush)
                return false;
            Brush = brush;
            Show();
            return true;
        }

        if (Turned(Stamp.Cut(Layout, region), spin) is not { } turned)
            return false;
        var to = new Rect2I(region.Position, turned.Columns, turned.Rows);
        if (!new Rect2I(0, 0, Layout.Columns, Layout.Rows).Encloses(to))
            return false;
        Region = to;
        EditLayout(layout => layout.With(Stamp.Places(region).Select(at => (at, Tile.Empty))).With(turned.At(region.Position)));
        return true;
    }

    /// <summary>A stamp spun, its slopes as the game has slopes of their new shape.</summary>
    private Stamp? Turned(Stamp stamp, Spin spin) => stamp.Spun(spin)?.Each(tile => spin == MapEditor.Spin.Quarter && tile.Data.Kind == Engine.Shared.TileKind.Slope ? Sets.AsTheGameHas(tile) : tile);

    /// <summary>The tile of the mod's own a tile shows, by its path; empty for one of the game's.</summary>
    public string OwnTileOf(Tile tile) => Project.State.Tiles.Values.FirstOrDefault(own => own.Pictures.Contains(tile.Picture))?.Path ?? "";

    /// <summary>Makes a tile of the mod's own that is a copy of one of the game's, and takes it for the brush. Answers its path.</summary>
    public string CopyTile(Tile tile)
    {
        string name = Words.Of("tile_copy_name"), path = TilesScreen.PathFor(Project, name, []);
        CustomTile copy = CustomTile.CopyOf(path, name, tile, Pictures, Layout.Graphics, inFront: Project.Content.DrawnWith(Layout.Graphics).FrontOf(tile.Picture) is not null);
        Brush = Stamp.Of(copy.Painted);
        Project.Edit(state => state with { Tiles = state.Tiles.Add(path, copy) });
        return path;
    }

    /// <summary>Puts away what is chosen: the tiles marked out, or the thing.</summary>
    public void Delete()
    {
        if (Region is { } region)
        {
            EditLayout(layout => layout.With(Stamp.Places(region).Select(at => (at, Tile.Empty))));
            return;
        }

        if (Thing.Length == 0)
            return;
        (string room, string thing) = (Room, Thing);
        if (Door is { } door)
            Project.Edit(state => Doors.Remove(Project, state, door));
        else if (RoomFile.ThingOf(thing)?.Text("kind") != "terrain")
            Project.Edit(state => state.EditRoom(Project, room, file => file.Within("things", things => things.Without(thing))));
    }

    /// <summary>Lets go of what was chosen that is no longer there.</summary>
    private void KeepChosen()
    {
        if (!Project.Rooms.Contains(Room))
            (Room, Thing, Region) = (Project.Rooms[0], "", null);
        if (!Project.Areas.Contains(Area))
            Area = RoomFile.Text("area");
        if (Thing.Length > 0 && RoomFile.ThingOf(Thing) is null)
            Thing = "";
        if (!VersionsOf(RoomFile).Contains(Version))
            Version = VersionsOf(RoomFile).LastOrDefault() ?? "";
        if (Region is { } region && !new Rect2I(0, 0, Layout.Columns, Layout.Rows).Encloses(region))
            Region = null;
    }

    /// <summary>What is wrong in the mod's rooms that whoever makes them may not have seen: each in words, with the room and thing it is of.</summary>
    public IReadOnlyList<(string Words, string Room, string Thing)> Problems()
    {
        var problems = new List<(string, string, string)>();
        foreach (string room in Project.Rooms.Where(room => Project.IsNew(room) || Project.IsChanged(room)))
        {
            foreach (Door door in Doors.In(Project, room))
            {
                if (!door.Leads)
                    problems.Add((Words.Of("door_leads_nowhere", Words.Named(room)), room, door.Name));
            }

            if (Project.IsNew(room) && Overlaps(room) is { } under)
                problems.Add((Words.Of("rooms_overlap", Words.Named(room), Words.Named(under)), room, ""));

            Engine.Json.JsonObject file = Project.Room(room);
            foreach ((string thing, string picture) in Backdrops.WithoutPictures(Project, Project.Content, file, ModProject.LayoutsOf(file).Select(layout => Project.Layout(layout).Graphics)))
                problems.Add((Words.Of("backdrop_picture_missing", Words.Named(room), picture), room, thing));
        }

        return problems;
    }

    /// <summary>A room that lies on the same cell of the map as one; null for none.</summary>
    public string? Overlaps(string room)
    {
        Engine.Json.JsonObject file = Project.Room(room);
        HashSet<Vector2I> cells = [.. RoomEdits.CellsOf(file).Select(cell => RoomEdits.CellOf(file) + cell)];
        return Project.Rooms.FirstOrDefault(other => other != room && Project.Room(other) is var beside && beside.Text("area") == file.Text("area")
            && RoomEdits.CellsOf(beside).Any(cell => cells.Contains(RoomEdits.CellOf(beside) + cell)));
    }
}
