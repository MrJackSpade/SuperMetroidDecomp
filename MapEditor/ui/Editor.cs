using Engine.Content;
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

    /// <summary>The triggers that open and close the screens the camera goes by, and the screens each does.</summary>
    ScrollTriggers,
}

/// <summary>Which of a room's layers the tools work on, as the cartridge's editors number them.</summary>
internal enum Editing
{
    /// <summary>The first: the room's tiles.</summary>
    Tiles,

    /// <summary>The second: the picture behind the room, painted tile by tile.</summary>
    Backdrop,

    /// <summary>The third: the effects laid over the room, its liquid, fog and the like.</summary>
    Effects,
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
        Project = new ModProject(definition, ProjectSettings.GlobalizePath("user://map_editor/mod"), ContentLibrary.ForProject());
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

    /// <summary>Which of the room's states is shown, by its name.</summary>
    public string State { get; private set; } = "";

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

    /// <summary>The rule of the room chosen, by its name; empty for none (<see cref="RoomRules"/>).</summary>
    public string Rule { get; set; } = "";

    /// <summary>The tiles marked out; null for none.</summary>
    public Rect2I? Region { get; set; }

    /// <summary>What is shown of the room.</summary>
    public HashSet<Layer> Layers { get; } = [Layer.Backdrop, Layer.Tiles, Layer.Things, Layer.Doors, Layer.Liquid, Layer.ScrollTriggers];

    /// <summary>Which of the room's layers the tools work on.</summary>
    public Editing Editing { get; set; } = Editing.Tiles;

    /// <summary>What was copied of the picture behind the room, which the pencil paints there in place of the brush while it is held; null for nothing.</summary>
    public Image? Clip { get; set; }

    /// <summary>Whether the room is shown moving as the game shows it, its tiles and things going round their pictures.</summary>
    public bool Animates { get; set; }

    /// <summary>The open room's file.</summary>
    public Engine.Json.JsonObject RoomFile => Project.Room(Room);

    /// <summary>The area the world's screen shows: the open room's, or one with no room yet.</summary>
    public string Area { get; private set; } = "";

    /// <summary>The path of the layout shown.</summary>
    public string LayoutPath => LayoutOf(RoomFile, State);

    /// <inheritdoc cref="RoomSight.LayoutOf"/>
    public static string LayoutOf(Engine.Json.JsonObject room, string state) => RoomSight.LayoutOf(room, state);

    /// <summary>The layout shown.</summary>
    public RoomLayout Layout => Project.Layout(LayoutPath);

    /// <summary>The door chosen; null for none.</summary>
    public Door? Door => Thing.Length > 0 && RoomFile.ThingOf(Thing)?.Text("kind") == Doors.Kind ? Doors.Of(Room, Thing, RoomFile.ThingOf(Thing)!) : null;

    /// <summary>Opens a room.</summary>
    /// <param name="room">Its file.</param>
    /// <param name="thing">The thing of it to choose; empty for none.</param>
    public void Open(string room, string thing = "")
    {
        (Room, Thing, Region, Placing, Rule) = (room, thing, null, null, "");
        State = RoomSight.StatesOf(RoomFile).LastOrDefault() ?? "";
        Set = Layout.Graphics;
        Area = RoomFile.Text("area");
        Show();
    }

    /// <summary>Told as a way out is followed into the room it leads to (<see cref="Follow"/>), the view to be kept as near as it was.</summary>
    public event Action? Followed;

    /// <summary>Opens the room a way out leads to, with the way in there chosen, as a way is followed through.</summary>
    /// <param name="room">The room's file.</param>
    /// <param name="thing">The way in there, by its name; empty for none.</param>
    public void Follow(string room, string thing)
    {
        Open(room, thing);
        Followed?.Invoke();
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
        (Placing, Region, Thing, Rule) = (null, null, "", "");
        Show();
    }

    /// <summary>Shows another of the room's states.</summary>
    public void ShowState(string state)
    {
        State = state;
        Show();
    }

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
        // The picture behind the room is painted as it is drawn: nothing of it turns.
        if (Editing == Editing.Backdrop)
            return false;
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

    /// <summary>
    /// The picture behind the room in the state shown that its second layer is, painted tile by tile (<see cref="RoomSight.SecondLayer"/>);
    /// null for a room with none.
    /// </summary>
    public SeenBackdrop? SecondLayer => RoomSight.Of(Project, Things, Room, State).SecondLayer;

    /// <summary>
    /// Lays tiles' pictures into the picture behind the room, or clears as much as a tile of it, at places in the room in pixels. Told
    /// whether the change joins the one before, as a stroke does.
    /// </summary>
    public void PaintBackdrop(IEnumerable<(Vector2I At, Image? Picture)> painted, bool joins)
    {
        if (SecondLayer is not { } layer)
            return;
        (string room, string graphics) = (Room, Layout.Graphics);
        (Vector2I, Image?)[] all = [.. painted];
        Project.Edit(state => Backdrops.Painted(Project, state, room, layer.Name, layer.Lies, graphics, all), joins);
    }

    /// <summary>
    /// Takes what is marked out for the brush: the tiles, or on the second layer the part of the picture behind the room, which the pencil
    /// paints there while it is held.
    /// </summary>
    public void Copy()
    {
        if (Region is not { } region)
            return;
        if (Editing == Editing.Backdrop)
        {
            if (SecondLayer is not { } layer)
                return;
            Clip = Backdrops.Cut(Project, Room, layer.Name, layer.Lies, Layout.Graphics, region);
        }
        else
            Brush = Stamp.Cut(Layout, region);
        (Region, Tool) = (null, Tool.Pencil);
        Show();
    }

    /// <summary>Puts away what is chosen: the tiles marked out, or the part of the picture behind the room, or the thing.</summary>
    public void Delete()
    {
        if (Region is { } region)
        {
            if (Editing == Editing.Backdrop)
                PaintBackdrop(Stamp.Places(region).Select(at => (at * Tile.Size, (Image?)null)), joins: false);
            else
                EditLayout(layout => layout.With(Stamp.Places(region).Select(at => (at, Tile.Empty))));
            return;
        }

        if (Rule.Length > 0)
        {
            (string ruled, string rule) = (Room, Rule);
            Project.Edit(state => RoomRules.Deleted(Project, state, ruled, rule));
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
        if (Rule.Length > 0 && RoomRules.RuleOf(RoomFile, Rule) is null)
            Rule = "";
        if (!RoomSight.StatesOf(RoomFile).Contains(State))
            State = RoomSight.StatesOf(RoomFile).LastOrDefault() ?? "";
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
