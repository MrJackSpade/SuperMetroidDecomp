using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;
using Game.Loading;

namespace Game.Menus;

/// <summary>
/// The map of where a saved game was saved, shown between the options and the game. After a moment of black the
/// map of the whole planet opens from the middle of the screen: its areas, each named once the game has been saved
/// in it, the one the game was saved in lit. Confirm opens a window from that area's name onto the area's own map,
/// with the place the game was saved at marked and pulsing, the stations found and the ship; the directions move
/// it. Confirm there starts the game; cancel closes the window back to the planet, and cancel on the planet goes
/// back to the options.
/// </summary>
/// <remarks>
/// Its data gives how many levels of darkness a fade has ("fade_levels"); its "entry" (the "black_updates" before
/// the planet shows, the window it then shows through, "left", "right" and "top" with the bottom as far from the
/// screen's foot, and the "speed" each edge opens at); the "world": its "title", the "order" its areas' names are
/// drawn in, and for each of its "areas" its part of the planet, "lit" where the game was saved in it and else "dim",
/// the "backdrop" colour behind the planet and the "glow" laid brightly over it where it is the one lit,
/// its name "label" ("lit" and "dim", with where its corner goes), the place the window onto its map opens
/// from ("label_at") and how that window opens ("reveal": the "updates" its edges move for and how far each moves
/// an update, "left", "right", "top" and "bottom", in 65536ths of a pixel); the "room" map: its "backdrop" colour,
/// the "frames" of the areas' maps, how the map is laid out and moved ("map", as <see cref="ScrollingMap"/> reads
/// it), the "area_folder" of the areas' maps, the "highlight" its arrows are coloured by and the "arrows" (as the
/// pause screen's), and the "marker" of where the game was saved (its "backing", and the timeline of its "pulse",
/// each time round which the backing shows or hides); the "return" to the planet (its "setup_updates", how far in
/// from the screen's edges the closing window starts, "inset", and how many "fewer_updates" than the opening it
/// moves for); the "load" (its "prelude_updates" before the fade and "black_updates" after); the "stations" a game
/// can be saved at, by the entry point a game saved there resumes at, each with its "area", where its marker lies
/// on that area's map ("x", "y") and the place the map is first laid about ("anchor"); and its "sounds"
/// ("confirm", "expand", "return", "scroll", "highlight").
/// </remarks>
public partial class SaveMapMode : GameMode
{
    /// <summary>What the screen is doing.</summary>
    internal enum Phase
    {
        /// <summary>It is black, as it is come to.</summary>
        BlackHold,

        /// <summary>The planet shows through a window opening from the middle of the screen.</summary>
        Revealing,

        /// <summary>The planet shows, and waits to be confirmed or left.</summary>
        Area,

        /// <summary>The area has been confirmed: the window onto its map is made on the next update.</summary>
        PreparingWindow,

        /// <summary>That window opens over the planet, the map's frame alone in it.</summary>
        ExpandingWindow,

        /// <summary>The window is fully open, for the one update before the area's map can be moved about.</summary>
        InitializingRoom,

        /// <summary>The area's map shows and moves, and waits to be confirmed or left.</summary>
        Room,

        /// <summary>The area's map is being left: a wait, and then the window closing back to the planet.</summary>
        AreaReturnRequested,

        /// <summary>The planet is being left for what came before it, the screen darkening.</summary>
        OptionsRequested,

        /// <summary>The game is to be loaded: a wait, the screen darkening, and black.</summary>
        LoadRequested,
    }

    /// <summary>
    /// The window between the planet and an area's map: a rectangle of the screen whose four edges start together and
    /// move apart, each at its own speed and no further than the screen's edge, or start just inside the screen and
    /// move back. Its edges are kept in 65536ths of a pixel.
    /// </summary>
    private sealed class Window
    {
        /// <summary>How far each edge moves an update as the window opens, and for how many updates.</summary>
        private readonly SaveMapRevealData _reveal;

        /// <summary>The standard screen's size in pixels, which the edges stay on as it opens.</summary>
        private readonly Vector2I _screen;

        /// <summary>Where its edges are on the screen, in 65536ths of a pixel.</summary>
        private long _left, _right, _top, _bottom;

        /// <summary>How many moves its edges have still to make.</summary>
        private int _moves;

        /// <summary>A window opening from <paramref name="from"/>.</summary>
        /// <param name="reveal">How its edges move, which is the area's own.</param>
        /// <param name="from">The one place on the screen all four edges start at, in pixels.</param>
        /// <param name="screen">The screen's size in pixels.</param>
        public Window(SaveMapRevealData reveal, Vector2I from, Vector2I screen)
        {
            (_reveal, _screen) = (reveal, screen);
            (_left, _right, _top, _bottom) = (Whole(from.X), Whole(from.X), Whole(from.Y), Whole(from.Y));
            _moves = reveal.Updates;
        }

        /// <summary>A window closing from <paramref name="inset"/> pixels inside the screen, moving for <paramref name="fewer"/> updates fewer than the opening.</summary>
        /// <param name="reveal">How its edges moved as it opened, which they now move back by.</param>
        /// <param name="screen">The screen's size in pixels.</param>
        /// <param name="inset">How far in from each of the screen's edges its own start.</param>
        /// <param name="fewer">Less than the opening's updates, or there would be none to close in, which is an error of the data's.</param>
        public Window(SaveMapRevealData reveal, Vector2I screen, int inset, int fewer)
        {
            (_reveal, _screen, IsReturning) = (reveal, screen, true);
            (_left, _top, _right, _bottom) = (Whole(inset), Whole(inset), Whole(screen.X - inset), Whole(screen.Y - inset));
            _moves = reveal.Updates - fewer;
            if (_moves <= 0)
                throw new ContentException(SaveMapFile.Name, $"has a window that opens for {reveal.Updates} updates, too few to close again in {fewer} fewer.");
        }

        /// <summary>Whether this is the closing window.</summary>
        public bool IsReturning { get; }

        /// <summary>Whether the edges have made their last move.</summary>
        public bool IsComplete { get; private set; }

        /// <summary>The part of the screen inside it; of no size when its edges meet or have crossed.</summary>
        public Rect2I Inside
        {
            get
            {
                int left = Pixels(_left), right = Pixels(_right) + 1, top = Pixels(_top), bottom = Pixels(_bottom);
                return right <= left || bottom <= top ? new Rect2I(left, top, 0, 0) : new Rect2I(left, top, right - left, bottom - top);
            }
        }

        /// <summary>Moves every edge by its speed, and says whether that was the last move.</summary>
        public bool Step()
        {
            if (IsComplete)
                return true;
            int left = _reveal.Left, right = _reveal.Right, top = _reveal.Top, bottom = _reveal.Bottom;
            if (IsReturning)
            {
                (_left, _right, _top, _bottom) = (_left - left, _right - right, _top - top, _bottom - bottom);
            }
            else
            {
                _left = OnScreen(_left + left, _screen.X);
                _right = OnScreen(_right + right, _screen.X - 1);
                _top = OnScreen(_top + top, _screen.Y);
                _bottom = OnScreen(_bottom + bottom, _screen.Y);
            }

            IsComplete = --_moves == 0;
            return IsComplete;
        }

        /// <summary>A place on the screen as the edges are kept.</summary>
        /// <param name="pixels">Whole pixels from the screen's left or top.</param>
        private static long Whole(int pixels) => (long)pixels << 16;

        /// <summary>The whole pixel an edge is on.</summary>
        /// <param name="edge">In 65536ths of a pixel, the part of one dropped toward the left or top.</param>
        private static int Pixels(long edge) => (int)(edge >> 16);

        /// <summary>An edge kept between the screen's near side and <paramref name="side"/>.</summary>
        /// <param name="edge">Where it would be, in 65536ths of a pixel.</param>
        /// <param name="side">The furthest it may be, in whole pixels.</param>
        private static long OnScreen(long edge, int side) => edge < 0 ? 0 : Math.Min(edge, Whole(side));
    }

    /// <summary>
    /// The planet, its areas' pictures drawn together by one node: a node clips what is in it to what it draws itself, and
    /// the glow in this one is clipped to the planet (#5563).
    /// </summary>
    private sealed partial class Planet : Node2D
    {
        /// <summary>Each area's part of the planet, lit or dim; no place of the planet is drawn by two.</summary>
        private readonly Texture2D[] _areas;

        /// <summary>The planet, at the screen's corner.</summary>
        /// <param name="areas">Each area's part of it as it is to look, each as large as the planet's picture.</param>
        public Planet(Texture2D[] areas)
        {
            (Name, TextureFilter) = ("Planet", TextureFilterEnum.Nearest);
            _areas = areas;
        }

        /// <inheritdoc/>
        public override void _Draw()
        {
            foreach (Texture2D area in _areas)
                DrawTexture(area, Vector2.Zero);
        }
    }

    /// <summary>The saved game, as it lies in the session's slot.</summary>
    private readonly SaveData _save;

    /// <summary>What the save map's file says of the screen (<see cref="SaveMapFile"/>).</summary>
    private readonly SaveMapData _data;

    /// <summary>The authored world, which gives the room each station's entry point is in.</summary>
    private readonly WorldIndex _index;

    /// <summary>Where the saved game's own world has its rooms, which need not be where they are authored.</summary>
    private readonly WorldLayout _layout;

    /// <summary>The area the game was saved in, which is the one lit and the one whose map opens.</summary>
    private readonly string _area;

    /// <summary>What the saved game remembers, by which areas are named and the map is revealed; null until the screen is shown.</summary>
    private Progress? _progress;

    /// <summary>How many of the area's map's pixels a cell of it is across and down.</summary>
    private int _mapTileSize;

    /// <summary>The dark over the whole screen as it is left; null until it is shown.</summary>
    private ScreenFade? _fade;

    /// <summary>The part of the screen the planet shows through; null until it is shown.</summary>
    private Control? _areaClip;

    /// <summary>The part of the screen the area's map shows through; null until it is shown.</summary>
    private Control? _roomClip;

    /// <summary>Everything of the planet, held still on the screen as its part of it moves; null until it is shown.</summary>
    private Node2D? _areaScene;

    /// <summary>Everything of the area's map, held still the same way; null until it is shown.</summary>
    private Node2D? _roomScene;

    /// <summary>The planet, which its glow is laid over; null until it is shown.</summary>
    private Planet? _planet;

    /// <summary>The area's map as it moves behind its frame, made anew each time it is come to; null until it is shown.</summary>
    private ScrollingMap? _map;

    /// <summary>What holds the marks that lie over the map; null until it is shown.</summary>
    private Node2D? _marks;

    /// <summary>What holds the arrows, among those marks; null until it is shown.</summary>
    private Node2D? _arrowMarks;

    /// <summary>What lies behind the marker of where the game was saved; null until it is shown.</summary>
    private Sprite2D? _backing;

    /// <summary>The marker itself, pulsing; null until it is shown.</summary>
    private CinematicSprite? _pulse;

    /// <summary>The arrow of each way the map moves, by the way's name, seen while it can move that way.</summary>
    private readonly Dictionary<string, Sprite2D> _arrows = new(StringComparer.Ordinal);

    /// <summary>What the screen is doing now.</summary>
    internal Phase Showing { get; private set; } = Phase.BlackHold;

    /// <summary>What it was doing as the update began, by which the marks and arrows show an update after the map does.</summary>
    private Phase _beganIn = Phase.Area;

    /// <summary>How many updates of the black it is come to in are left.</summary>
    private int _blackLeft;

    /// <summary>How many times the first window onto the planet has opened further.</summary>
    private int _revealSteps;

    /// <summary>The window that opens onto the area's map; null until the area is first confirmed.</summary>
    private Window? _window;

    /// <summary>The window that closes back to the planet; null while none does.</summary>
    private Window? _returnWindow;

    /// <summary>How many updates the wait of what it is doing takes in all.</summary>
    private int _waitLength;

    /// <summary>How many of them are left.</summary>
    private int _waitLeft;

    /// <summary>How many levels dark the screen is, black at the data's whole number of them.</summary>
    private int _dark;

    /// <summary>The highlight the arrows go through while the map is in use; null until the room is shown.</summary>
    private MapHighlight? _highlight;

    /// <summary>Whether the marker's backing shows, which turns over each time the pulse comes round.</summary>
    private bool _showsBacking = true;

    /// <summary>Whether the game is loaded on the next update, the last of the black before it.</summary>
    private bool _loadsNext;

    /// <summary>What the sounds are given as the update now taken closes: nothing on the one that waits out the frame of the display before loading.</summary>
    private ClosingSoundWork _closing = ClosingSoundWork.Usual;


    /// <summary>The map of a saved game already read.</summary>
    /// <param name="save">The saved game, saved at a place the map marks.</param>
    /// <param name="data">What the map's file says of the screen.</param>
    /// <param name="index">The authored world, from which the saved game's own is laid out.</param>
    private SaveMapMode(SaveData save, SaveMapData data, WorldIndex index)
    {
        (_save, _data, _index) = (save, data, index);
        _layout = save.LayoutIn(index);
        _area = AreaOfStation(save.EntryPoint);
    }

    /// <summary>The area the station resumed at <paramref name="entryPoint"/> lies in, as the saved game's world lies.</summary>
    /// <param name="entryPoint">The entry point a game saved at the station resumes at, which only one room has.</param>
    private string AreaOfStation(string entryPoint) => AreaOfStation(_index, _layout, entryPoint);

    /// <summary>The area the station resumed at <paramref name="entryPoint"/> lies in, in a world laid out as <paramref name="layout"/> says.</summary>
    /// <param name="index">The authored world, which gives the room the entry point is in.</param>
    /// <param name="layout">Where the saved game's own world has its rooms.</param>
    /// <param name="entryPoint">The entry point a game saved at the station resumes at, which only one room has.</param>
    internal static string AreaOfStation(WorldIndex index, WorldLayout layout, string entryPoint) => layout.PlaceOf(index.RoomOfEntry(entryPoint)).Area;

    /// <summary>
    /// How far, in the map's pixels of <paramref name="tileSize"/> a cell, the saved game's world has moved the room of
    /// the station resumed at <paramref name="entryPoint"/> from where its area's map draws it.
    /// </summary>
    /// <param name="entryPoint">The entry point a game saved at the station resumes at.</param>
    /// <param name="tileSize">How many of the map's pixels a cell is across and down.</param>
    private Vector2I StationMoved(string entryPoint, int tileSize) => StationMoved(_index, _layout, entryPoint, tileSize);

    /// <summary>How far a world laid out as <paramref name="layout"/> says has moved the room of the station resumed at <paramref name="entryPoint"/> from where its area's map draws it, in the map's pixels.</summary>
    /// <param name="index">The authored world, which the areas' maps are drawn of.</param>
    /// <param name="layout">Where the saved game's own world has its rooms.</param>
    /// <param name="entryPoint">The entry point a game saved at the station resumes at.</param>
    /// <param name="tileSize">How many of the map's pixels a cell is across and down.</param>
    internal static Vector2I StationMoved(WorldIndex index, WorldLayout layout, string entryPoint, int tileSize)
    {
        string room = index.RoomOfEntry(entryPoint);
        return (layout.PlaceOf(room).MapCell - index.PlaceOf(room).MapCell) * tileSize;
    }

    /// <summary>
    /// The map of the saved game in <paramref name="session"/>'s slot, which loads it (<see cref="GameLoad.OfSlot(bool)"/>);
    /// or null when the slot holds no game, or holds one saved at no place the map marks, which starts with no map. With a
    /// mod's style of the HUD whose look draws pages the map is one of those pages (<see cref="VisorSaveMapMode"/>), but while
    /// play is held to the cartridge's, or where the page has no place for the area.
    /// </summary>
    /// <param name="session">The game, whose save slot is read; nothing of it is changed.</param>
    /// <param name="styles">The styles of the HUD, one of which may draw the map.</param>
    public static GameMode? Of(GameSession session, HudStyles styles)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (!session.Saves.Has(session.Slot))
            return null;
        SaveData save = session.Saves.Read(session.Slot);
        SaveMapData data = SaveMapFile.Read(session.Content);
        if (!data.Stations.ContainsKey(save.EntryPoint))
            return null;
        return !CartridgePlay.Holds(session) && VisorSaveMap.Places(session, save) && styles.StageOf(session, HudPages.SaveMap) is { } stage
            ? new VisorSaveMapMode(save, data, stage) : new SaveMapMode(save, data, session.WorldIndex);
    }

    /// <summary>
    /// Whether the saved game in <paramref name="session"/>'s slot is one the map shows before it starts: one saved
    /// at a place the map marks. The two games the cartridge saves by itself about Ceres, on arriving there and on
    /// leaving it, are not, and neither is an empty slot.
    /// </summary>
    /// <param name="session">The game, whose save slot is looked in.</param>
    public static bool Shows(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Saves.Has(session.Slot) && SaveMapFile.Marks(session.Content, session.Saves.Read(session.Slot).EntryPoint);
    }

    /// <summary>The standard screen's size in pixels, as the data has it.</summary>
    private Vector2I Screen => new(_data.Room.Map.ScreenWidth, _data.Room.Map.ScreenHeight);

    /// <inheritdoc/>
    protected override void Enter()
    {
        _progress = _save.Remembered();

        var layer = new ScreenLayer { Name = "Screen", Layer = 30 };
        AddChild(layer);
        var black = new ScreenCover { Name = "Black", Color = Colors.Black };
        layer.AddChild(black);
        _areaClip = new Control { Name = "AreaWindow", ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore };
        layer.AddChild(_areaClip);
        _areaScene = BuildWorld();
        _areaClip.AddChild(_areaScene);
        _roomClip = new Control { Name = "RoomWindow", ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore };
        layer.AddChild(_roomClip);
        _roomScene = BuildRoom();
        _roomClip.AddChild(_roomScene);
        _fade = new ScreenFade { Name = "Fade", Layer = 40 };
        AddChild(_fade);
        _blackLeft = _data.Entry.BlackUpdates;
        ShowScene();
    }

    /// <summary>
    /// Builds the planet: the area's colour behind, the planet's areas, that one lit, its glow over them, and over
    /// those the title and the name of every area the game has been saved in, the one it was saved in lit.
    /// </summary>
    private Node2D BuildWorld()
    {
        SaveMapWorldData world = _data.World;
        SaveMapAreaData area = world.Areas[_area];
        var scene = new Node2D { Name = "World" };
        scene.AddChild(new ColorRect { Name = "Backdrop", Color = new Color(area.Backdrop), Size = Screen, MouseFilter = Control.MouseFilterEnum.Ignore });
        _planet = new Planet([.. world.Areas.Select(each => Session.Content.LoadTexture(each.Key == _area ? each.Value.Lit : each.Value.Dim))]);
        scene.AddChild(_planet);
        Sprite2D glow = Picture("Glow", area.Glow, 0, 0);
        glow.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        _planet.AddChild(glow);
        PlacedPictureData title = world.Title;
        scene.AddChild(Worded("Title", title.Picture, title.X, title.Y, title.Words));
        Progress progress = _progress ?? throw NotShown();
        foreach (string name in world.Order)
        {
            // An area is named once the game has been saved somewhere in it, as it has been where it was saved now.
            bool savedIn = name == _area || _data.Stations
                .Any(station => progress.Has(SaveData.SavedAtFact(station.Key)) && AreaOfStation(station.Key) == name);
            if (!savedIn)
                continue;
            SaveMapLabelData label = world.Areas[name].Label;
            scene.AddChild(Worded($"Label{name}", name == _area ? label.Lit : label.Dim, label.X, label.Y, name == _area ? label.LitWords : label.DimWords));
        }

        return scene;
    }

    /// <summary>
    /// Builds the area's own map: its frame, the map showing through the frame's opening about where the game was
    /// saved, and over them the marker of that place and the arrows.
    /// </summary>
    private Node2D BuildRoom()
    {
        SaveMapRoomData room = _data.Room;
        ScrollingMapData map = room.Map;
        var scene = new Node2D { Name = "AreaMap" };
        scene.AddChild(new ColorRect { Name = "Backdrop", Color = new Color(room.Backdrop), Size = Screen, MouseFilter = Control.MouseFilterEnum.Ignore });
        PlacedPictureData frame = room.Frames[_area];
        var frameAt = new Vector2I(frame.X, frame.Y);
        if (frame.Picture.Length > 0)
            scene.AddChild(Worded("Frame", frame.Picture, frameAt.X, frameAt.Y, frame.Words));
        _marks = new Node2D { Name = "Marks" };
        _arrowMarks = new Node2D { Name = "Arrows" };
        LayMap(scene, frameAt);
        scene.AddChild(_marks);
        SaveMapMarkerData marker = room.Marker;
        PlacedPictureData backing = marker.Backing;
        _backing = Picture("Backing", backing.Picture, backing.X, backing.Y);
        ShowSaveMarker();
        _marks.AddChild(_arrowMarks);
        foreach ((string way, _, _) in ScrollingMap.Ways)
        {
            PlacedPicturesData arrow = room.Arrows[way];
            Sprite2D sprite = Picture($"Arrow{way}", arrow.Pictures[0], 0, 0);
            sprite.Transform = MapArrow.Pointing(way, sprite.Texture.GetSize(), new Vector2(arrow.X, arrow.Y));
            sprite.Visible = false;
            _arrowMarks.AddChild(sprite);
            _arrows[way] = sprite;
        }

        BeginRoomMap();
        return scene;
    }

    /// <summary>Lays the area's map anew, about the place the game was saved at, under the marks.</summary>
    /// <param name="scene">Everything of the area's map, which the map laid before is taken out of.</param>
    /// <param name="frameAt">Where the frame's top left corner is on the screen, which the map's opening is counted from.</param>
    private void LayMap(Node2D scene, Vector2I frameAt)
    {
        SaveMapRoomData room = _data.Room;
        if (_map is { } old)
        {
            scene.RemoveChild(old);
            old.QueueFree();
        }

        Area area = AreaMaps.Of(Session, _layout, room.AreaFolder, _area);
        PlaceData anchor = _data.Stations[_save.EntryPoint].Anchor;
        _map = ScrollingMap.Of(
            room.Map, area, _progress ?? throw NotShown(), Session.Content, Session.Text, frameAt, Vector2I.Zero,
            new Vector2I(anchor.X, anchor.Y) + StationMoved(_save.EntryPoint, area.TileSize));
        _mapTileSize = area.TileSize;
        scene.AddChild(_map);
        if (_marks?.GetParent() == scene)
            scene.MoveChild(_map, _marks.GetIndex());
        if (_backing is not null)
            ShowSaveMarker();
    }

    /// <summary>
    /// Shows the save's marker over its backing on the map, under its markers: the cartridge draws the ship and the
    /// stations over where the game was saved, and the map's labels under it.
    /// </summary>
    private void ShowSaveMarker()
    {
        Map().ShowSign(_backing ?? throw NotShown(), overMarkers: false);
        if (_pulse is { } pulse)
            Map().ShowSign(pulse, overMarkers: false);
    }

    /// <summary>Sets the area's map as it is each time it is come to: laid about the place saved at, its marker's pulse and its highlight begun again.</summary>
    private void BeginRoomMap()
    {
        SaveMapRoomData room = _data.Room;
        if (_roomScene is { } scene)
        {
            PlacedPictureData frame = room.Frames[_area];
            LayMap(scene, new Vector2I(frame.X, frame.Y));
        }

        _pulse?.QueueFree();

        // The marker shows its first look from the start, and its backing with it.
        _pulse = CinematicSprite.Of(Session.Content, ContentLibrary.Made(SaveMapFile.Name, () => FrameTimeline.From(room.Marker.Pulse)), PixelPosition.Origin);
        _pulse.Name = "Pulse";
        ShowSaveMarker();
        _pulse.Step();
        _showsBacking = true;
        _highlight = new MapHighlight(room.Highlight);
        ShowHighlight();
    }

    /// <inheritdoc/>
    public override bool GivesMusicItsTurn => !_loadsNext;

    /// <inheritdoc/>
    public override ClosingSoundWork SoundWorkAtClose => _closing;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        // Every update of the old map draws a random number first and gives the sounds their turns, but for the one
        // that waits out the frame of the display before loading.
        if (!_loadsNext)
            Session.OpenUpdate();
        _closing = _loadsNext ? ClosingSoundWork.None : ClosingSoundWork.Usual;
        GameMode next = StepScreen(input);
        if (ReferenceEquals(next, this))
            ShowScene();
        return next;
    }

    /// <summary>Plays one update of the screen.</summary>
    /// <param name="input">The update's input, read only once the planet shows.</param>
    /// <returns>This screen while it goes on, or what follows it.</returns>
    private GameMode StepScreen(GameInput input)
    {
        // Once the load's wait is over, the old game waits out one more update in black, the map no longer moving,
        // before it begins loading.
        if (_loadsNext)
        {
            Session.Options.Save();
            return GameLoad.OfSlot(appears: true);
        }

        SaveMapEntryData entry = _data.Entry;
        if (Showing == Phase.BlackHold)
        {
            if (--_blackLeft == 0)
                Showing = Phase.Revealing;
            return this;
        }

        if (Showing == Phase.Revealing)
        {
            // When the window's top would pass the screen's top, the whole planet shows instead.
            if (entry.Top - (_revealSteps + 1) * entry.Speed < 0)
                Showing = Phase.Area;
            else
                _revealSteps++;
            return this;
        }

        // What the area's map shows moving is moved on before anything is asked of the player.
        Phase before = Showing;
        _beganIn = before;
        ScrollingMap map = Map();
        if (before == Phase.Room)
        {
            foreach ((string way, _, _) in ScrollingMap.Ways)
                _arrows[way].Visible = map.CanScroll(way);
        }

        if (before is Phase.Room or Phase.LoadRequested)
        {
            StepHighlight();
            if ((_pulse ?? throw NotShown()).Step().Contains("completed"))
                _showsBacking = !_showsBacking;
        }

        if (before == Phase.Room && map.StepScroll(input))
            Sound(sounds => sounds.Scroll);
        Navigate(input);
        if (Showing != before)
        {
            (_waitLength, _waitLeft) = Showing switch
            {
                Phase.AreaReturnRequested => Wait(_data.Return.SetupUpdates),
                Phase.LoadRequested => Wait(_data.Load.PreludeUpdates + _data.FadeLevels + _data.Load.BlackUpdates),
                _ => Wait(0),
            };
            switch (Showing)
            {
                case Phase.PreparingWindow or Phase.LoadRequested:
                    Sound(sounds => sounds.Confirm);
                    break;
                case Phase.ExpandingWindow:
                    Sound(sounds => sounds.Expand);
                    break;
                case Phase.AreaReturnRequested:
                    Sound(sounds => sounds.Return);
                    break;
                case Phase.Room:
                    BeginRoomMap();
                    break;
            }

            return this;
        }

        switch (Showing)
        {
            case Phase.AreaReturnRequested:
                if (_waitLeft > 0 && --_waitLeft > 0)
                    return this;
                if (_returnWindow is null)
                {
                    SaveMapReturnData back = _data.Return;
                    _returnWindow = new Window(Reveal(), Screen, back.Inset, back.FewerUpdates);
                    Sound(sounds => sounds.Return);
                }
                else if (_returnWindow.Step())
                {
                    Showing = Phase.Area;
                    _returnWindow = null;
                }

                return this;

            case Phase.OptionsRequested:
                // The screen darkens a level an update, and at black the cartridge's options come back, made anew as
                // the old game makes them, where play is held to the cartridge's; otherwise the choice of saved game,
                // as the cartridge's options are not stopped at (#4460).
                _dark++;
                if (_dark != _data.FadeLevels)
                    return this;
                return Settings.CartridgePlay.Holds(Session) ? new OptionsMode() : new SavedGamesMode();

            case Phase.LoadRequested:
                if (_waitLeft > 0)
                    _waitLeft--;
                if (_waitLength - _waitLeft <= _data.Load.PreludeUpdates)
                    return this;
                if (_dark < _data.FadeLevels)
                {
                    _dark++;
                    return this;
                }

                if (_waitLeft > 0)
                    return this;
                _loadsNext = true;
                return this;

            default:
                return this;
        }

        static (int Length, int Left) Wait(int updates) => (updates, updates);
    }

    /// <summary>
    /// Takes what the player newly presses. On the planet a direction or the choosing of an item wastes the update;
    /// otherwise cancel goes back to the options and confirm or pause opens the area's map. The window then opens
    /// by itself. On the area's map cancel closes it and confirm or pause starts the game. The pointer pressed anywhere
    /// confirms, and asking to go back cancels (#4627).
    /// </summary>
    /// <param name="input">The update's input, of which only what was newly pressed is read here.</param>
    private void Navigate(GameInput input)
    {
        bool cancel = input.AsksBack;
        bool confirm = input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause) || input.Pointer.Pressed;
        switch (Showing)
        {
            case Phase.Area:
                if (ScrollingMap.Ways.Any(way => input.WasPressed(way.Action)) || Data.Actions.AsksInMenu(input, Actions.MenuOther))
                    return;
                if (cancel)
                    Showing = Phase.OptionsRequested;
                else if (confirm)
                    Showing = Phase.PreparingWindow;
                break;

            case Phase.PreparingWindow:
                PlaceData at = _data.World.Areas[_area].LabelAt;
                _window = new Window(Reveal(), new Vector2I(at.X, at.Y), Screen);
                Showing = Phase.ExpandingWindow;
                break;

            case Phase.ExpandingWindow:
                if ((_window ?? throw NotShown()).Step())
                    Showing = Phase.InitializingRoom;
                break;

            case Phase.InitializingRoom:
                Showing = Phase.Room;
                break;

            case Phase.Room:
                if (cancel)
                    Showing = Phase.AreaReturnRequested;
                else if (confirm)
                    Showing = Phase.LoadRequested;
                break;
        }
    }

    /// <summary>How the window between the planet and the area's map moves.</summary>
    private SaveMapRevealData Reveal() => _data.World.Areas[_area].Reveal;

    /// <summary>Moves the highlight on by an update: each look lasts its own while, and it sounds as it comes round to the first.</summary>
    private void StepHighlight()
    {
        if (!(_highlight ?? throw NotShown()).Step(out bool cameRound))
            return;
        if (cameRound)
            Sound(sounds => sounds.Highlight);
        ShowHighlight();
    }

    /// <summary>Shows every arrow in the highlight's look.</summary>
    private void ShowHighlight()
    {
        Dictionary<string, PlacedPicturesData> arrows = _data.Room.Arrows;
        foreach ((string way, Sprite2D arrow) in _arrows)
            arrow.Texture = Session.Content.LoadTexture(arrows[way].Pictures[(_highlight ?? throw NotShown()).Look]);
    }

    /// <summary>
    /// Shows what the screen now shows: black, the planet through its opening window, the planet, the frame of the
    /// area's map through the window opening over the planet, the area's map, or the window closing back.
    /// </summary>
    private void ShowScene()
    {
        Vector2I screen = Screen;
        var whole = new Rect2I(Vector2I.Zero, screen);
        var none = new Rect2I(0, 0, 0, 0);
        SaveMapEntryData entry = _data.Entry;
        ScrollingMap map = Map();
        bool roomStepped = _beganIn == Phase.Room;

        // What the area's map shows: its frame alone, its cells, and what lies over them once it has been moved on.
        void RoomShows(bool cells, bool signs, bool arrows)
        {
            map.ShowsCells = cells;
            map.ShowsSigns = signs;
            (_marks ?? throw NotShown()).Visible = signs;
            (_arrowMarks ?? throw NotShown()).Visible = arrows;
        }

        // The glow lies over the whole of the planet's screen, or only over the planet itself.
        void Glow(bool planetOnly) =>
            (_planet ?? throw NotShown()).ClipChildren = planetOnly ? CanvasItem.ClipChildrenMode.AndDraw : CanvasItem.ClipChildrenMode.Disabled;

        switch (Showing)
        {
            case Phase.BlackHold:
                Lay(none, none, roomOnTop: true);
                break;

            case Phase.Revealing:
                int left = entry.Left - _revealSteps * entry.Speed, right = entry.Right + _revealSteps * entry.Speed;
                int top = entry.Top - _revealSteps * entry.Speed;
                Glow(planetOnly: false);
                Lay(new Rect2I(left, top, right + 1 - left, screen.Y - top - top), none, roomOnTop: true);
                break;

            case Phase.Area or Phase.PreparingWindow or Phase.OptionsRequested:
                Glow(planetOnly: false);
                Lay(whole, none, roomOnTop: true);
                break;

            case Phase.ExpandingWindow or Phase.InitializingRoom:
                Window window = _window ?? throw NotShown();
                Glow(planetOnly: true);
                RoomShows(cells: false, signs: false, arrows: false);
                Lay(whole, window.IsComplete ? whole : window.Inside, roomOnTop: true);
                break;

            case Phase.Room or Phase.LoadRequested:
                // The map's first update shows its cells alone; the load shows no arrows once it is under way.
                RoomShows(cells: true, signs: roomStepped || Showing == Phase.LoadRequested, arrows: roomStepped);
                Lay(none, whole, roomOnTop: true);
                break;

            case Phase.AreaReturnRequested when roomStepped:
                RoomShows(cells: true, signs: true, arrows: true);
                Lay(none, whole, roomOnTop: true);
                break;

            case Phase.AreaReturnRequested when _waitLeft == 1:
                // On the last update of the setup the planet shows through the window the screen first opened by.
                Glow(planetOnly: false);
                RoomShows(cells: false, signs: false, arrows: false);
                Lay(new Rect2I(entry.Left, entry.Top, entry.Right + 1 - entry.Left, screen.Y - 2 * entry.Top), whole, roomOnTop: false);
                break;

            case Phase.AreaReturnRequested when _returnWindow is { } closing:
                Glow(planetOnly: false);
                RoomShows(cells: false, signs: false, arrows: false);
                Lay(whole, closing.IsComplete ? none : closing.Inside, roomOnTop: true);
                break;

            case Phase.AreaReturnRequested:
                RoomShows(cells: false, signs: false, arrows: false);
                Lay(none, whole, roomOnTop: true);
                break;

            default:
                throw new InvalidOperationException($"The map of a saved game is doing {Showing}, which is nothing it can do.");
        }

        // The marker lies where the game was saved, on the map as it now lies.
        SaveStationData station = _data.Stations[_save.EntryPoint];
        Vector2I at = map.OnScreen(new Vector2I(station.X, station.Y) + StationMoved(_save.EntryPoint, _mapTileSize));
        CinematicSprite pulse = _pulse ?? throw NotShown();
        pulse.Place = PixelPosition.FromWhole(at.X, at.Y);
        pulse.ShowPlace();
        Sprite2D backing = _backing ?? throw NotShown();
        PlacedPictureData placed = _data.Room.Marker.Backing;
        backing.Position = new Vector2(at.X + placed.X, at.Y + placed.Y);
        backing.Visible = _showsBacking;
        (_fade ?? throw NotShown()).Cover(_dark, _data.FadeLevels);
    }

    /// <summary>Shows the planet through one part of the screen and the area's map through another, one of them over the other; a part of no size shows nothing.</summary>
    /// <param name="world">The part the planet shows through, in the standard screen's pixels.</param>
    /// <param name="room">The part the area's map shows through.</param>
    /// <param name="roomOnTop">Whether the area's map lies over the planet where both show, and not under it.</param>
    private void Lay(Rect2I world, Rect2I room, bool roomOnTop)
    {
        Control areaClip = _areaClip ?? throw NotShown(), roomClip = _roomClip ?? throw NotShown();
        Through(areaClip, _areaScene ?? throw NotShown(), world);
        Through(roomClip, _roomScene ?? throw NotShown(), room);
        Node layer = areaClip.GetParent();
        layer.MoveChild(roomOnTop ? roomClip : areaClip, layer.GetChildCount() - 1);

        static void Through(Control clip, Node2D scene, Rect2I part)
        {
            clip.Visible = part.Size.X > 0 && part.Size.Y > 0;
            clip.Position = part.Position;
            clip.Size = part.Size;
            scene.Position = -part.Position;
        }
    }

    /// <summary>A picture with its words written over it (#4829), placed from its corner.</summary>
    /// <param name="name">What its node is called.</param>
    /// <param name="picture">Where the picture lies in the assets tree.</param>
    /// <param name="x">How far across its top left corner is, in the standard screen's pixels.</param>
    /// <param name="y">How far down it is.</param>
    /// <param name="words">The words, by their names in the game's text, each with its place on the picture.</param>
    private Sprite2D Worded(string name, string picture, int x, int y, List<PlacedWordsData> words)
    {
        Sprite2D shown = Picture(name, picture, x, y);
        var written = new Node2D { Name = PlacedWords.WordsNode };
        PlacedWords.Lay(written, words, Session.Content, Session.Text);
        shown.AddChild(written);
        return shown;
    }

    /// <summary>A picture placed from its corner.</summary>
    /// <param name="name">What its node is called.</param>
    /// <param name="picture">Where the picture lies in the assets tree.</param>
    /// <param name="x">How far across its top left corner is, in the pixels of what it is added to.</param>
    /// <param name="y">How far down it is.</param>
    private Sprite2D Picture(string name, string picture, int x, int y) => new()
    {
        Name = name, Texture = Session.Content.LoadTexture(picture), Centered = false, Position = new Vector2(x, y),
        TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
    };

    /// <summary>Asks for one of the screen's sounds.</summary>
    /// <param name="sound">Which, picked from the data's.</param>
    private void Sound(Func<SaveMapSoundsData, string> sound) => Session.Sounds.Request(sound(_data.Sounds), channel: "menu");

    /// <summary>The area's map as it moves; an error before the screen is shown.</summary>
    private ScrollingMap Map() => _map ?? throw NotShown();

    /// <summary>The error of using the screen before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The map of a saved game has not been shown.");
}
