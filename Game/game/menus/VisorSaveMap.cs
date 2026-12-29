using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The map of where a saved game was saved as a page in the style of the HUD (<see cref="HudPages.SaveMap"/>), for a mod's style
/// whose look draws pages: the planet, which is every area's own map laid where it lies on it, over the ground they are in; and
/// the map of the area saved in, which is that same one seen from near, with the place saved at marked. What it shows is laid in
/// the picture the look lights (<see cref="HudStage.Drawn"/>), and it tells the look which parts of the display are lit and since
/// when (<see cref="HudPage"/>). It is one layer over everything, handed from the mode the game is chosen on
/// (<see cref="VisorSaveMapMode"/>) to its load and on to its arrival (<see cref="SaveMapArrival"/>), on a stage made anew in each
/// (<see cref="GoTo"/>), and there closes onto the HUD's own map (<see cref="CloseOnto"/>) while the room comes up behind it. How
/// it moves is <see cref="VisorSaveMapMotion"/>'s; with REDUCED MOTION on nothing of it does, and each picture of it fades.
/// </summary>
public partial class VisorSaveMap : ScreenLayer, Engine.Core.ITakes<HudStyles>
{
    /// <summary>The session's styles of the HUD, handed as this is made.</summary>
    private HudStyles _hudStyles = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<HudStyles>.Take(HudStyles service) => _hudStyles = service;

    /// <summary>
    /// An area's map on the planet: each cell comes up as the light gets to it from the place saved at, bright at first. That
    /// of an area not saved in is its picture in the lines' colour alone, its walls bright and its rooms dark.
    /// </summary>
    private const string Lines = """
shader_type canvas_item;
render_mode unshaded;
uniform vec4 line = vec4(1.0);
uniform bool in_lines = true;
uniform vec2 from;
uniform float cell = 8.0;
uniform float reach = -1.0;
varying vec2 at;
varying vec4 tint;
void vertex() { at = VERTEX; tint = COLOR; }
void fragment() {
	vec4 here = texture(TEXTURE, UV);
	float bright = dot(here.rgb, vec3(0.3, 0.59, 0.11)), since = reach - length((floor(at / cell) + 0.5) * cell - from);
	vec3 shown = in_lines ? line.rgb * mix(0.12, 0.6, bright * bright) : here.rgb;
	COLOR = vec4(shown + line.rgb * 0.7 * clamp(1.0 - since / 64.0, 0.0, 1.0), here.a * step(0.0, since)) * tint;
}
""";

    /// <summary>How bright the ground and the other areas' maps are on the planet, and once the view has closed in on the area.</summary>
    private const float GroundFar = 1, GroundNear = 0.35f, OthersFar = 1, OthersNear = 0.3f;

    /// <summary>How far past each line of a page a look's light may reach, in pixels, which the words about the map are laid clear of it by.</summary>
    private const int LightMargin = 6;

    /// <summary>How many updates before the page began a line of it is said to have come on that is there from its first, with nothing of its coming on seen.</summary>
    private const int LongLit = 600;

    /// <summary>The session the game is chosen in, which is not that game's until it is loaded.</summary>
    private readonly GameSession _session;

    /// <summary>What the save map's file says of the cartridge's screen, whose title, map, marker, arrows and sounds these are.</summary>
    private readonly SaveMapData _data;

    /// <summary>What the page has of its own.</summary>
    private readonly HudSaveMapData _look;

    /// <summary>The lettering of its words.</summary>
    private readonly LetterFont _letters;

    /// <summary>The area the game was saved in.</summary>
    private readonly string _area;

    /// <summary>Whether it moves and powers on, as it does but with REDUCED MOTION on.</summary>
    private readonly bool _moves;

    /// <summary>All it shows, which is laid in the picture of whichever stage it is on.</summary>
    private readonly Node2D _page = new() { Name = "Page" };

    /// <summary>The stage the look draws it on in the mode it is in now; null until it is first in one.</summary>
    private HudStage? _stage;

    /// <summary>What of the screen the planet shows through, which comes to be what the area's map does as the view closes in.</summary>
    private readonly Control _sight = new() { Name = "Sight", ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore };

    /// <summary>The planet, in the pixels of the map of the area saved in, and on it the maps of the others.</summary>
    private readonly Node2D _planet = new() { Name = "Planet" }, _others = new() { Name = "Others" };

    /// <summary>The ground the maps lie in.</summary>
    private readonly VisorGround _ground;

    /// <summary>What each area's map on the planet is drawn with, which is told how far the light has got.</summary>
    private readonly List<ShaderMaterial> _lit = [];

    /// <summary>The name of the area saved in, which goes from its place on the planet to its place over the area's map.</summary>
    private readonly PixelText _name;

    /// <summary>The area's map with its marks, the words over it and under it, and those under it alone, her energy and the answers.</summary>
    private readonly Node2D _areaMap = new() { Name = "AreaMap" }, _words = new() { Name = "Words" }, _under = new() { Name = "Under" };

    /// <summary>The area's map itself, which the directions move.</summary>
    private readonly ScrollingMap _map;

    /// <summary>What that map is of.</summary>
    private readonly Area _areaShown;

    /// <summary>What the saved game remembers, by which its maps are revealed.</summary>
    private readonly Progress _progress;

    /// <summary>The marker of where the game was saved, pulsing.</summary>
    private readonly CinematicSprite _pulse;

    /// <summary>What lies behind that marker, and the planet's title.</summary>
    private readonly Sprite2D _backing, _titleWords;

    /// <summary>The place of the area's map the game was saved at, in its pixels.</summary>
    private readonly Vector2I _savedAt;

    /// <summary>The arrow of each way the map moves, by the way's name, seen while it can move that way.</summary>
    private readonly Dictionary<string, Sprite2D> _arrows = new(StringComparer.Ordinal);

    /// <summary>What of the screen each thing lit lies in: the planet's title, the area's map, its name and the words beside that, and the words under it.</summary>
    private readonly Rect2I _title, _window, _named, _above, _below;

    /// <summary>How large the planet is, whole, of the area's map's own size, where the corner of that map then lies, and where the area's name does.</summary>
    private readonly float _far;

    /// <inheritdoc cref="_far"/>
    private readonly Vector2 _farAt, _nameAt;

    /// <summary>The updates it has been shown for, and the one the view began to close in on the area on.</summary>
    private int _updates, _closesInFrom = VisorSaveMapMotion.ClosesInFrom;

    /// <summary>The updates since its words, or all of it, began to go, less than nought before; and since it began to close onto the HUD's map.</summary>
    private int _wordsOff = -1, _allOff = -1, _closing;

    /// <summary>What the area's map is as it closes onto the HUD's; null until it does.</summary>
    private ClosingMap? _closingMap;

    /// <summary>Where the corner of the cell she is in lay on the screen as the map began to close.</summary>
    private Vector2I _cellFrom;

    /// <summary>Whether it is gone, the HUD in its place.</summary>
    private bool _over;

    /// <summary>The display it was laid out for, and the controller its answers' keys are those of.</summary>
    private readonly Vector2I _display;

    /// <inheritdoc cref="_display"/>
    private int? _played;

    /// <summary>The look the arrows' highlight has, and how many updates more.</summary>
    private int _arrowLook, _arrowLookLeft;

    /// <summary>The map of <paramref name="save"/>, laid out as <paramref name="data"/> says, in no mode yet (<see cref="GoTo"/>).</summary>
    /// <param name="session">The session the game is chosen in.</param>
    /// <param name="save">The saved game, saved at a place the map marks in an area the page has a place for (<see cref="Places"/>).</param>
    /// <param name="data">What the save map's file says of the cartridge's screen.</param>
    public VisorSaveMap(GameSession session, SaveData save, SaveMapData data)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(save);
        ArgumentNullException.ThrowIfNull(data);
        // Over the screen's darkness, which the room comes up from behind it.
        (Name, Layer) = ("SaveMap", ScreenDarkness.CoverLayer + 1);
        (_session, _data, _display) = (session, data, session.Shown.Size);
        session.Hand(this);
        HudStylesData styles = Hud.StylesOf(session.Content);
        _look = styles.SaveMap;
        _letters = LetterFont.Read(session.Content, _look.Letters);
        _moves = VisorOptics.Moves(session.Configuration);
        _progress = save.Remembered();
        WorldLayout layout = save.LayoutIn(session.WorldIndex);
        _area = SaveMapMode.AreaOfStation(session.WorldIndex, layout, save.EntryPoint);

        Color lines = new(_look.Lines);
        _titleWords = Picture("Title", data.World.Title.Picture, data.World.Title.X, data.World.Title.Y);
        PlacedWords.Lay(_titleWords, data.World.Title.Words, session.Content, session.Text);
        _title = new Rect2I((Vector2I)_titleWords.Position, (Vector2I)_titleWords.Texture.GetSize());
        _page.AddChild(_titleWords);

        // The area's map, with more of it either side on a wide display.
        SaveMapRoomData room = data.Room;
        _areaShown = AreaMaps.Of(session, layout, room.AreaFolder, _area);
        SaveStationData station = data.Stations[save.EntryPoint];
        Vector2I moved = SaveMapMode.StationMoved(session.WorldIndex, layout, save.EntryPoint, _areaShown.TileSize);
        _savedAt = new Vector2I(station.X, station.Y) + moved;
        PlacedPictureData frame = room.Frames[_area];
        _map = ScrollingMap.Of(room.Map, _areaShown, _progress, session.Content, session.Text, new Vector2I(frame.X, frame.Y), Vector2I.Zero,
            new Vector2I(station.Anchor.X, station.Anchor.Y) + moved);
        int cell = room.Map.Cell, beside = Math.Clamp((session.Shown.Margin.X - 2 * cell) / cell, 0, _look.BesideCells);
        (HudCanvas energy, Rect2I energyLies) = Energy(save, styles);
        // As far under it as leaves what stands there as far from the display's foot as the words over it are from its top.
        int under = _look.Gap + LightMargin, letters = _letters.Cell.Y;
        int foot = frame.Y + room.Map.Opening.Y + room.Map.Opening.Height, top = frame.Y + room.Map.Opening.Y - under - letters;
        int below = Math.Clamp((room.Map.ScreenHeight - top - (foot + under + Math.Max(letters, energyLies.End.Y))) / cell, 0, _look.BelowCells);
        _map.Widen(beside, below);
        _map.Fill(_savedAt);
        OpeningData opening = room.Map.Opening;
        _window = new Rect2I(frame.X + opening.X - beside * cell, frame.Y + opening.Y, opening.Width + 2 * beside * cell, opening.Height + below * cell);
        _areaMap.AddChild(_map);
        _backing = Picture("Backing", room.Marker.Backing.Picture, 0, 0);
        _pulse = CinematicSprite.Of(session.Content, ContentLibrary.Made(SaveMapFile.Name, () => FrameTimeline.From(room.Marker.Pulse)), PixelPosition.Origin);
        _pulse.Name = "Pulse";
        _pulse.Step();
        _map.ShowSign(_backing, overMarkers: false);
        _map.ShowSign(_pulse, overMarkers: false);
        foreach ((string way, _, _) in ScrollingMap.Ways)
        {
            PlacedPicturesData arrow = room.Arrows[way];
            // They go out with the map's sides and its foot, those at the sides half way down it.
            Vector2I aside = way switch { "left" => new(-2 * beside, below), "right" => new(2 * beside, below), "down" => new(0, 2 * below), _ => Vector2I.Zero } * cell / 2;
            Sprite2D sprite = Picture($"Arrow{way}", arrow.Pictures[0], 0, 0);
            sprite.Transform = MapArrow.Pointing(way, sprite.Texture.GetSize(), new Vector2(arrow.X + aside.X, arrow.Y + aside.Y));
            _areaMap.AddChild(_arrows[way] = sprite);
        }

        _arrowLookLeft = room.Highlight.FirstUpdates;
        ShownView display = session.Shown;
        (_ground, Dictionary<string, Vector2I> places) = BuildPlanet(layout, lines);

        // All of the planet fits under its title.
        Rect2 planet = _ground.Reaches;
        var free = new Rect2(new Vector2(-display.Margin.X, _title.End.Y) + new Vector2(cell, cell / 2), new Vector2(display.Size.X, display.Size.Y - display.Margin.Y - _title.End.Y) - new Vector2(2 * cell, cell));
        _far = Math.Min(free.Size.X / planet.Size.X, free.Size.Y / planet.Size.Y);
        _farAt = free.Position + free.Size / 2 - planet.GetCenter() * _far;
        _sight.AddChild(_planet);
        _page.AddChild(_sight);
        _page.AddChild(_areaMap);
        _page.AddChild(_words);
        _words.AddChild(_under);

        // Where it was saved and for how long over the map, and her energy and what the buttons do under it.
        GameText text = session.Text;
        TimeSpan played = TimeSpan.FromSeconds(save.PlayUpdates / 60);
        string time = $"{text.Get("file_select_time")} {text.Fill("ending_time_to_the_minute", Figures.Of(session, played))}";
        _name = new PixelText { Name = "Name", Font = _letters, Text = AreaName(), Modulate = lines };
        int length = _letters.WidthOf(_name.Text);
        _nameAt = (_farAt + (Vector2)NamePlace(layout, places, cell) * _far - new Vector2(length / 2f, 0)).Round();
        _above = Above(time, lines);
        _named = new Rect2I(_above.Position, length, _above.Size.Y);
        _above = new Rect2I(_named.End.X + 4 * LightMargin, _above.Position.Y, _above.Size.X - length - 4 * LightMargin, _above.Size.Y);
        _page.AddChild(_name);
        _below = LayAnswers(lines);
        energy.Position = _below.Position;
        _under.AddChild(energy);
        _below = _below.Merge(new Rect2I(energyLies.Position + _below.Position, energyLies.Size));
    }

    /// <summary>Has it be in <paramref name="mode"/> from now, in no other, as it was in the one before: on a stage made there for the look of the style of the HUD, that of the mode before gone.</summary>
    /// <param name="mode">The mode, which has been given control; the one before has let go of this.</param>
    /// <param name="stage">The stage, where one was made already; null to have it made.</param>
    /// <exception cref="InvalidOperationException">The style of the HUD draws no pages.</exception>
    public void GoTo(GameMode mode, HudStage? stage = null)
    {
        ArgumentNullException.ThrowIfNull(mode);
        if (_stage is { } before)
        {
            before.Drawn!.RemoveChild(_page);
            RemoveChild(before);
            before.Free();
        }

        _stage = stage ?? _hudStyles.StageOf(_session, HudPages.SaveMap) ?? throw new InvalidOperationException("The style of the HUD draws no map of a saved game.");
        AddChild(_stage);
        _stage.Drawn!.AddChild(_page);
        mode.AddChild(this);
        Show();
    }

    /// <summary>Whether the area's map is up and an answer given to it is taken.</summary>
    public bool TakesAnswer => _updates >= _closesInFrom + (_moves ? VisorSaveMapMotion.AnswersAfter : 2 * VisorSaveMapMotion.FadesFor);

    /// <summary>The updates since the areas' maps began to light up across the planet, less than nought before.</summary>
    private int Lighting => _updates - Math.Min(VisorSaveMapMotion.MapsFrom, _closesInFrom);

    /// <summary>Whether <paramref name="pointer"/> stands on the words that go back, once they are up.</summary>
    /// <param name="pointer">The pointer of the update.</param>
    public bool GoesBackAt(Pointer pointer)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        return TakesAnswer && _stage is { } stage && pointer.IsOver(stage, Cancels);
    }

    /// <summary>Where the words that go back lie, and a finger's reach about them, which takes in how far a look's glass moves them.</summary>
    internal Rect2I Cancels { get; private set; }

    /// <summary>Whether the page has a place on the planet for the area <paramref name="save"/> was saved in: its own, or that of a world laid on one map.</summary>
    /// <param name="session">The session the game is chosen in.</param>
    /// <param name="save">The saved game, saved at a place the map marks.</param>
    public static bool Places(GameSession session, SaveData save)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(save);
        WorldLayout layout = save.LayoutIn(session.WorldIndex);
        string area = SaveMapMode.AreaOfStation(session.WorldIndex, layout, save.EntryPoint);
        return layout.JoinedAt.ContainsKey(area) || Hud.StylesOf(session.Content).SaveMap.Areas.ContainsKey(area);
    }

    /// <summary>Whether the display is still of the shape it was laid out for.</summary>
    public bool Fits => _display == _session.Shown.Size;

    /// <summary>Goes on from where <paramref name="other"/>, the same map laid out for another display, has come to.</summary>
    /// <param name="other">The map it takes the place of.</param>
    public void GoOnFrom(VisorSaveMap other)
    {
        ArgumentNullException.ThrowIfNull(other);
        (_updates, _closesInFrom) = (other._updates, other._closesInFrom);
    }

    /// <summary>Has the view close in on the area from the next update, where it has not begun to.</summary>
    public void CloseIn() => _closesInFrom = Math.Min(_closesInFrom, _updates + 1);

    /// <summary>Has its words go, as the game is taken up, or <paramref name="all"/> of it, as it is left.</summary>
    /// <param name="all">Whether all of it goes, the planet and the map too.</param>
    public void PowerOff(bool all) => (_wordsOff, _allOff) = (0, all ? 0 : -1);

    /// <summary>Plays one update of it before the game is loaded: the map moved as <paramref name="input"/> asks, while it is up and nothing is answered.</summary>
    /// <param name="input">What the player asks for on the update.</param>
    public void Step(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (_played != Controllers.Played)
            LayAnswers(new Color(_look.Lines));
        // As it is left it stays as it is while it goes.
        if (_allOff < 0)
        {
            _updates++;
            Cues();
        }

        if (_wordsOff >= 0)
            _wordsOff++;
        if (_allOff >= 0)
            _allOff++;
        if (TakesAnswer)
        {
            if (_pulse.Step().Contains("completed"))
                _backing.Visible = !_backing.Visible;
            StepArrows();
            if (_wordsOff < 0 && _map.StepScroll(input))
                Sound(_data.Sounds.Scroll);
        }

        Show();
    }

    /// <summary>Sounds what comes on this update. With REDUCED MOTION on that is only the planet coming up and giving way to the area's map.</summary>
    private void Cues()
    {
        int into = _updates - _closesInFrom;
        if (_updates == 1)
            Cue("save_map_opens", _look.Sounds.Opens);
        if (into == 0)
            Sound(_data.Sounds.Expand);
        if (!_moves)
            return;
        if (VisorSaveMapMotion.WordsHeard(_updates, into))
            Cue("save_map_words", _look.Sounds.Words);
        if (VisorSaveMapMotion.LightsHeard(Lighting))
            Cue("save_map_lights", _look.Sounds.Lights);
    }

    /// <summary>Plays <paramref name="sound"/> on a channel of its own, so that it cuts none of the cartridge's sounds off and nothing of play waits on it.</summary>
    /// <param name="channel">The channel's name.</param>
    /// <param name="sound">The sound's file, by its path within the assets tree.</param>
    private void Cue(string channel, string sound) => _session.Sounds.PlayMade(channel, _session.Content.LoadSound(sound));

    /// <summary>Moves the arrows' highlight on by an update, as the cartridge's map does: each look lasts its own while, and it sounds as it comes round to the first.</summary>
    private void StepArrows()
    {
        if (--_arrowLookLeft > 0)
            return;
        List<int> updates = _data.Room.Highlight.Updates;
        _arrowLook = (_arrowLook + 1) % updates.Count;
        if (_arrowLook == 0 && _wordsOff < 0)
            Sound(_data.Sounds.Highlight);
        _arrowLookLeft = updates[_arrowLook];
        foreach ((string way, Sprite2D arrow) in _arrows)
            arrow.Texture = _session.Content.LoadTexture(_data.Room.Arrows[way].Pictures[_arrowLook]);
    }

    /// <summary>
    /// Plays one update of its closing onto the map of the HUD of <paramref name="playing"/>, which it was laid over as its
    /// room comes up: the HUD shows nothing until it has. In a room whose map does not show, and with REDUCED MOTION on, it goes
    /// out where it is.
    /// </summary>
    /// <param name="playing">The play the game was taken up in, which has played the update.</param>
    public void CloseOnto(PlayingMode playing)
    {
        ArgumentNullException.ThrowIfNull(playing);
        if (_over)
            return;
        if (_closing++ == 0)
            Cue("save_map_closes", _look.Sounds.Closes);
        var hud = playing.Hud as Hud;
        if (!_moves || hud?.MapWindow is not { } onto)
        {
            _allOff = Math.Max(_allOff, 0) + 1;
            (_over, Visible) = (_allOff >= VisorSaveMapMotion.AllOffFor, _allOff < VisorSaveMapMotion.AllOffFor);
            if (hud is not null)
                hud.Visible = _over;
            if (!_over)
                Show();
            return;
        }

        if (_closing > VisorSaveMapMotion.ClosesOntoFor)
        {
            (_over, Visible, hud.Visible) = (true, false, true);
            Cue("save_map_lands", _look.Sounds.Lands);
            return;
        }

        hud.Visible = false;
        Room room = playing.Room;
        PixelPosition at = room.Player.Position;
        int size = _areaShown.TileSize;
        Vector2I cell = room.Place.MapCell + new Vector2I(at.X.Whole / room.MapCellSize.X, at.Y.Whole / room.MapCellSize.Y);
        _closingMap ??= BeginClosing(hud, room, cell, onto);
        (Rect2I window, Vector2I lies) = VisorSaveMapMotion.Closing(_closing, _window, onto, _cellFrom, onto.Position + onto.Size / size / 2 * size, size);
        Rect2I about = _closingMap.Lay(_closing, window, lies, Hud.MarksHere(_session));
        ShowPage([Line(about, -LongLit)]);
    }

    /// <summary>Puts the area's cells, as many about <paramref name="cell"/> as show on the way to <paramref name="onto"/>, in place of all it shows, where its map had them, with the HUD's map to turn into.</summary>
    /// <param name="hud">The HUD, which shows a map.</param>
    /// <param name="room">The room she is in.</param>
    /// <param name="cell">The cell of the area's map she is in.</param>
    /// <param name="onto">Where the HUD's map lies on the screen.</param>
    private ClosingMap BeginClosing(Hud hud, Room room, Vector2I cell, Rect2I onto)
    {
        _cellFrom = _map.OnScreen(cell * _areaShown.TileSize);
        Vector2I cells = VisorSaveMapMotion.CellsAbout(_window, onto, _cellFrom, _areaShown.TileSize);
        // The window passes over where the words lay.
        foreach (CanvasItem laid in _page.GetChildren().OfType<CanvasItem>())
            laid.Visible = false;
        var own = new MapView { Name = "Cells", Window = cells, Centre = cell, DrawsLabels = false };
        own.Present(_areaShown, _progress, _session.Content, _session.Text);
        var marker = new Node2D { Name = "Marker", Position = cells / 2 * _areaShown.TileSize - _cellFrom };
        foreach (Node2D sign in new Node2D[] { _backing, _pulse })
            sign.Reparent(marker, keepGlobalTransform: false);
        var closing = new ClosingMap(own, marker, hud.MapOf(_session, room, cells) ?? throw new InvalidOperationException("The HUD shows no map to close onto."), _areaShown.TileSize);
        _page.AddChild(closing);
        return closing;
    }

    /// <summary>Shows it as it now is: what of it is up, and how far the view has closed in.</summary>
    public new void Show()
    {
        if (!IsInsideTree())
            return;
        int into = _updates - _closesInFrom;
        bool mapUp = into >= (_moves ? 0 : VisorSaveMapMotion.FadesFor);
        // Left, its words power off with the rest of it; the game taken up, they fade by themselves.
        bool leaves = _allOff >= 0 && _closing == 0;
        float closed = _moves ? VisorSaveMapMotion.ClosedIn(into) : mapUp ? 1 : 0, words = _moves && _wordsOff >= 0 && !leaves ? 1 - Math.Min(1, _wordsOff / (float)VisorSaveMapMotion.WordsOffFor) : 1;

        // The planet and the area's map are one picture, so they are seen from as near: the view only closes in on it.
        ShownView display = _session.Shown;
        Vector2 home = _map.OnScreen(Vector2I.Zero), corner = _farAt.Lerp(home, closed);
        float near = Mathf.Lerp(_far, 1, closed);
        (_areaMap.Scale, _areaMap.Position) = (new Vector2(near, near), corner - home * near);
        _sight.Position = ((Vector2)(-display.Margin)).Lerp(_window.Position, closed);
        _sight.Size = ((Vector2)display.Size).Lerp(_window.Size, closed);
        (_planet.Scale, _planet.Position) = (new Vector2(near, near), corner - _sight.Position);
        // What is not the area's own map is gone by when that closes onto the HUD's.
        _ground.Modulate = new Color(1, 1, 1, Mathf.Lerp(GroundFar, GroundNear, closed) * words);
        _others.Modulate = new Color(1, 1, 1, Mathf.Lerp(OthersFar, OthersNear, closed) * words);

        // The planet is its land in colour, until the maps light up across it.
        int lighting = Lighting;
        float reach = _moves ? VisorSaveMapMotion.MapsLit(lighting) * _ground.Furthest : mapUp ? _ground.Furthest : -1;
        if (lighting < 0 || reach <= 0)
            reach = -1;
        _ground.Light(reach);
        foreach (ShaderMaterial lit in _lit)
            lit.SetShaderParameter("reach", reach);
        // The area's map lies over the same one on the planet, and comes up once all of that is there.
        _areaMap.Modulate = new Color(1, 1, 1, _moves ? VisorSaveMapMotion.AreaMapLit(lighting) : closed);
        _name.Visible = !_moves || _updates >= VisorSaveMapMotion.NamesOn || into >= 0;
        _name.Position = _nameAt.Lerp(_named.Position, closed);

        _map.LabelsLit = _moves ? VisorSaveMapMotion.LabelsLit(into) * words : closed;
        foreach ((string way, Sprite2D arrow) in _arrows)
            arrow.Visible = _wordsOff < 0 && TakesAnswer && _map.CanScroll(way);
        Vector2I at = _map.OnScreen(_savedAt);
        _pulse.Place = PixelPosition.FromWhole(at.X, at.Y);
        _pulse.ShowPlace();
        _backing.Position = at + new Vector2(_data.Room.Marker.Backing.X, _data.Room.Marker.Backing.Y);

        // The page is the whole display. A line of words lies over it as a line of its own, which shows nothing else there while
        // it comes on, so it is one only once its words do, and they are not drawn before. The title, and the words as the game
        // is taken up, go while the rest stays: a page's lines go together, so those fade.
        bool titled = _moves ? _updates >= VisorSaveMapMotion.TitleOn && _closesInFrom > VisorSaveMapMotion.TitleOn && into < VisorSaveMapMotion.TitleOffFor : !mapUp;
        bool worded = (_moves ? into >= VisorSaveMapMotion.WordsAfter : mapUp) && words > 0;
        bool answered = worded && (!_moves || into >= VisorSaveMapMotion.AnswersOn);
        (_titleWords.Visible, _words.Visible, _under.Visible) = (titled, worded, answered);
        _titleWords.Modulate = Faded(_moves ? 1 - Math.Clamp(into / (float)VisorSaveMapMotion.TitleOffFor, 0, 1) : 1);
        (_words.Modulate, _name.Modulate) = (Faded(words), new Color(new Color(_look.Lines), words));
        _page.Modulate = Faded(_moves ? 1 : VisorSaveMapMotion.Faded(_updates, into) * (_allOff < 0 ? 1 : 1 - Math.Min(1, _allOff / (float)VisorSaveMapMotion.WordsOffFor)));
        List<HudLine> lines = [Line(new Rect2I(-display.Margin, display.Size), 0)];
        if (titled)
            lines.Add(Line(_title, VisorSaveMapMotion.TitleOn));
        if (worded)
        {
            // Its name was lit already, on the planet. The words under the map come on a little after those over it.
            lines.Add(Line(_named, -LongLit));
            lines.Add(Line(_above, _closesInFrom + VisorSaveMapMotion.WordsAfter));
            if (answered)
                lines.Add(Line(_below, _closesInFrom + VisorSaveMapMotion.AnswersOn));
        }

        ShowPage(lines);

        static Color Faded(float shows) => new(1, 1, 1, shows);
    }

    /// <summary>A line of the page: a part of the display that comes on <paramref name="from"/> updates after the page began.</summary>
    /// <param name="area">What of the screen it takes up.</param>
    /// <param name="from">The update it begins to come on, less than nought for one that was on already.</param>
    private static HudLine Line(Rect2I area, int from) => new(area.Position.X, area.Position.Y, area.Size.X, area.Size.Y, from);

    /// <summary>Tells the look how the page stands: what of the display is lit, a later line over an earlier, and, as it is all left, for how long it has been going.</summary>
    /// <param name="lines">Its lines, the display's whole first where it is lit.</param>
    private void ShowPage(IReadOnlyList<HudLine> lines) =>
        _stage?.Show(new HudPage(HudPages.SaveMap, lines, _updates, Within: null, _moves && _allOff >= 0 ? _allOff : null));

    /// <summary>
    /// Lays every area's map where it lies on the planet, the others' in lines, over the ground they are in; and returns that
    /// and where on it each area's map lies, in the pixels of the map of the area saved in.
    /// </summary>
    /// <param name="layout">Where the saved game's own world has its rooms.</param>
    /// <param name="lines">The colour of the maps and the ground once they are lit.</param>
    private (VisorGround Ground, Dictionary<string, Vector2I> Places) BuildPlanet(WorldLayout layout, Color lines)
    {
        // A world laid on one map has its areas where that has them.
        bool joined = layout.JoinedAt.ContainsKey(_area);
        Dictionary<string, Vector2I> cells = joined ? new(layout.JoinedAt, StringComparer.Ordinal)
            : _look.Areas.ToDictionary(area => area.Key, area => new Vector2I(area.Value.X, area.Value.Y), StringComparer.Ordinal);
        int size = _areaShown.TileSize;
        var taken = new List<(Vector2I Cell, string Area)>();
        _planet.AddChild(_others);
        foreach ((string name, Vector2I place) in cells)
        {
            Area area = name == _area ? _areaShown : AreaMaps.Of(_session, layout, _data.Room.AreaFolder, name);
            Vector2I from = place - cells[_area];
            taken.AddRange(area.Cells.Select(cell => (cell.Place + from, name)));
            var view = new MapView { Name = name, Position = from * size, DrawsLabels = false, DrawsMarkers = name == _area, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
            view.Present(area, _progress, _session.Content, _session.Text);
            var lit = new ShaderMaterial { Shader = KeptShaders.Of(Lines) };
            lit.SetShaderParameter("line", lines);
            lit.SetShaderParameter("in_lines", name != _area);
            lit.SetShaderParameter("from", (Vector2)_savedAt - view.Position);
            lit.SetShaderParameter("cell", (float)size);
            view.Material = lit;
            _lit.Add(lit);
            (name == _area ? _planet : _others).AddChild(view);
        }

        var ground = new VisorGround(taken, _area, cells.Keys.ToDictionary(name => name, name => ColourOf(name) ?? lines, StringComparer.Ordinal), _savedAt, size, lines) { Name = "Ground" };
        _planet.AddChild(ground);
        _planet.MoveChild(ground, 0);
        return (ground, cells);
    }

    /// <summary>The colour <paramref name="area"/>'s land has in the cartridge's picture of the planet, at its brightest; null where that has none. A dark hue, as Maridia's blue, is paler, to be as bright as the others.</summary>
    /// <param name="area">The area's name.</param>
    private Color? ColourOf(string area)
    {
        if (!_data.World.Areas.TryGetValue(area, out SaveMapAreaData? land))
            return null;
        Image picture = ContentLibrary.PixelsOf(_session.Content.LoadTexture(land.Lit));
        Vector3 all = Vector3.Zero;
        // The land is large, so a pixel in every few each way is enough of it.
        for (int y = 0; y < picture.GetHeight(); y += 3)
        {
            for (int x = 0; x < picture.GetWidth(); x += 3)
            {
                Color at = picture.GetPixel(x, y);
                if (at.A >= 0.5f && Math.Max(at.R, Math.Max(at.G, at.B)) - Math.Min(at.R, Math.Min(at.G, at.B)) >= 0.06f)
                    all += new Vector3(at.R, at.G, at.B);
            }
        }

        if (all == Vector3.Zero)
            return null;
        all /= Math.Max(all.X, Math.Max(all.Y, all.Z));
        return new Color(all.X, all.Y, all.Z).Lerp(Colors.White, Mathf.Lerp(0.4f, 0.05f, Mathf.SmoothStep(0.1f, 0.5f, all.Dot(new Vector3(0.3f, 0.59f, 0.11f)))));
    }

    /// <summary>Where the middle of the area's name lies on the planet, in the area's map's pixels: where the page has it clear of the maps, or in a world laid on one map under the area's.</summary>
    /// <param name="layout">Where the saved game's own world has its rooms.</param>
    /// <param name="places">Where each area's map lies on the planet, in cells.</param>
    /// <param name="size">How many pixels a cell is across and down.</param>
    private Vector2I NamePlace(WorldLayout layout, Dictionary<string, Vector2I> places, int size)
    {
        if (!layout.JoinedAt.ContainsKey(_area) && _look.Areas.TryGetValue(_area, out HudSaveMapAreaData? area))
            return (new Vector2I(area.NameX, area.NameY) - places[_area]) * size;
        IEnumerable<Vector2I> cells = _areaShown.Cells.Select(cell => cell.Place);
        return new Vector2I((cells.Min(cell => cell.X) + cells.Max(cell => cell.X) + 1) / 2, cells.Max(cell => cell.Y) + 2) * size;
    }

    /// <summary>The area's name as its frame writes it, the first of the frame's words.</summary>
    private string AreaName() => _session.Text.Get(_data.Room.Frames[_area].Words[0].Words);

    /// <summary>
    /// Lays the answers under the area's map, at its right side: each the key it is given with and what it does, or that alone
    /// played by touch, in place of those laid before. Returns where the line they are on lies.
    /// </summary>
    /// <param name="colour">The words' colour.</param>
    private Rect2I LayAnswers(Color colour)
    {
        const int between = 16, beside = 4;
        bool keys = TitleRest.MarkOf(Controllers.Played is not null, OS.HasFeature("mobile")) == TitleMark.Glyph;
        _played = Controllers.Played;
        if (_under.GetNodeOrNull("Answers") is { } before)
        {
            _under.RemoveChild(before);
            before.QueueFree();
        }

        var laid = new Node2D { Name = "Answers" };
        int x = _window.End.X, y = _window.End.Y + _look.Gap + LightMargin;
        foreach ((GameAction action, string named) in new[] { (GameAction.Cancel, "save_map_cancel"), (GameAction.Confirm, "menu_continue") })
        {
            string words = _session.Text.Get(named);
            x -= _letters.WidthOf(words);
            laid.AddChild(new PixelText { Name = named, Font = _letters, Text = words, Modulate = colour, Position = new Vector2(x, y) });
            if (keys && ItemMessages.KeyOf(_session, action.Name, _letters) is { } key)
            {
                x -= beside + key.Texture.GetWidth();
                key.Name = $"{named}Key";
                key.Position = new Vector2(x, y + (_letters.Cell.Y - key.Texture.GetHeight()) / 2);
                key.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
                laid.AddChild(key);
            }

            if (action == GameAction.Cancel)
                Cancels = new Rect2I(x, y, _window.End.X - x, _letters.Cell.Y).Grow(between / 2);
            x -= between;
        }

        _under.AddChild(laid);
        return new Rect2I(_window.Position.X, y, _window.Size.X, _letters.Cell.Y);
    }

    /// <summary>Lays <paramref name="words"/> over the area's map, at its right side, and returns where the line they are on lies.</summary>
    /// <param name="words">The words.</param>
    /// <param name="colour">Their colour.</param>
    private Rect2I Above(string words, Color colour)
    {
        int y = _window.Position.Y - _look.Gap - LightMargin - _letters.Cell.Y;
        _words.AddChild(new PixelText { Name = "Above", Font = _letters, Text = words, Modulate = colour, Position = new Vector2(_window.End.X - _letters.WidthOf(words), y) });
        return new Rect2I(_window.Position.X, y, _window.Size.X, _letters.Cell.Y);
    }

    /// <summary>Her energy and her reserves as <paramref name="save"/> has them, drawn as the HUD draws them, and what they cover from their corner.</summary>
    /// <param name="save">The saved game, by which they are counted.</param>
    /// <param name="styles">What the HUD's styles draw by, whose edge they have.</param>
    private (HudCanvas Drawn, Rect2I Covers) Energy(SaveData save, HudStylesData styles)
    {
        ReadoutLook look = ReadoutLook.Read(_session.Content);
        ReadoutEnergyData at = look.Data.Energy;
        int tanks = Math.Min(save.Capacities.GetValueOrDefault(Amounts.Energy) / Hud.EnergyPerTank, Hud.MostTanks);
        int top = tanks > at.TanksInARow ? at.MoreTanksY : tanks > 0 ? at.TanksY : at.FiguresY;
        var drawing = new HudDrawing { Edge = new Color(styles.Edge) };
        new EnergyReadout().Draw(drawing, look, -new Vector2I(at.Left, top), save.Amounts.GetValueOrDefault(Amounts.Energy), tanks,
            save.Amounts.GetValueOrDefault(Amounts.ReserveEnergy), save.Capacities.GetValueOrDefault(Amounts.ReserveEnergy) / Hud.EnergyPerTank,
            save.SwitchedOn.Any(equipment => _session.Player.Inventory.Grants(equipment, Abilities.AutoReserves)) ? _session.Text.Get("hud_auto") : null);
        var canvas = new HudCanvas { Name = "Energy" };
        canvas.Show(drawing);
        // What is written covers its dark edge too.
        return (canvas, drawing.All.Select(drawn => drawn.Text is null ? drawn.Area : EnergyReadout.InsideOf(drawn).Grow(drawn.Scale)).Aggregate((all, area) => all.Merge(area)));
    }

    /// <summary>A picture laid by its corner.</summary>
    /// <param name="name">What its node is named.</param>
    /// <param name="picture">Its path within the assets tree.</param>
    /// <param name="x">How far across its left edge is.</param>
    /// <param name="y">How far down its top edge is.</param>
    private Sprite2D Picture(string name, string picture, int x, int y) => new()
    {
        Name = name, Texture = _session.Content.LoadTexture(picture), Centered = false, Position = new Vector2(x, y),
        TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
    };

    /// <summary>Asks for one of the cartridge's sounds of this screen, on the menus' channel.</summary>
    /// <param name="sound">Its name.</param>
    private void Sound(string sound) => _session.Sounds.Request(sound, channel: "menu");

    /// <summary>The area's map as it closes onto the HUD's: its own cells and the HUD's, one over the other, seen through a window that comes to be the HUD's map's, with what lies under and about that.</summary>
    private sealed partial class ClosingMap : Node2D
    {
        /// <summary>The area's map's own cells.</summary>
        private readonly MapView _own;

        /// <summary>The marker of the place saved at, and what holds it and all the cells, which moves under the window.</summary>
        private readonly Node2D _marker, _plane = new() { Name = "Plane" };

        /// <summary>What the HUD's map is drawn of.</summary>
        private readonly HudMapPictures _hud;

        /// <summary>What lies under each of the HUD's cells.</summary>
        private readonly TextureRect _under;

        /// <summary>What the cells are seen through.</summary>
        private readonly Control _window = new() { Name = "Window", ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore };

        /// <summary>How many pixels a cell is across and down.</summary>
        private readonly int _size;

        /// <summary>What the border lies about, itself in it.</summary>
        private Rect2I _about;

        /// <summary>How much of the border shows, from none to one.</summary>
        private float _bordered;

        /// <summary>The map as it begins to close.</summary>
        /// <param name="own">The area's map's own cells, about hers.</param>
        /// <param name="marker">The marker of the place saved at, placed from the corner of those cells.</param>
        /// <param name="hud">What the HUD's map is drawn of, with as many cells.</param>
        /// <param name="size">How many pixels a cell is across and down.</param>
        public ClosingMap(MapView own, Node2D marker, HudMapPictures hud, int size)
        {
            (Name, _own, _marker, _hud, _size) = ("Closing", own, marker, hud, size);
            _under = new TextureRect
            {
                Name = "Under", Texture = hud.Backing, StretchMode = TextureRect.StretchModeEnum.Tile, Size = own.Window * size, MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            foreach (Node laid in new Node[] { _under, hud.Cells, own, marker })
                _plane.AddChild(laid);
            _window.AddChild(_plane);
            AddChild(_window);
        }

        /// <summary>Lays it <paramref name="updates"/> after it began to close, seen through <paramref name="window"/>, her cell's corner at <paramref name="lies"/>, which the HUD's map marks or not; and returns all it covers.</summary>
        /// <param name="updates">The updates since it began to close.</param>
        /// <param name="window">What of the screen the cells show through.</param>
        /// <param name="lies">Where the corner of the cell she is in lies on the screen.</param>
        /// <param name="marks">Whether the HUD's map marks her cell on this update.</param>
        public Rect2I Lay(int updates, Rect2I window, Vector2I lies, bool marks)
        {
            (float marker, float hudCells, float ownCells, float under, _bordered) = VisorSaveMapMotion.Becoming(updates);
            (_window.Position, _window.Size) = (window.Position, window.Size);
            _plane.Position = lies - window.Position - _own.Window / 2 * _size;
            _hud.Cells.Here = marks ? _hud.Cells.Centre : null;
            _hud.Cells.QueueRedraw();
            foreach ((CanvasItem laid, float shows) in new (CanvasItem, float)[] { (_marker, marker), (_hud.Cells, hudCells), (_own, ownCells), (_under, under) })
                laid.Modulate = new Color(1, 1, 1, shows);
            // The border is as far from the window's each side as it is from the HUD's map's, whose size the window comes to.
            Vector2I at = window.Position + _hud.Border.Position;
            _about = new Rect2I(at, window.End + _hud.Border.End - _hud.Size - at);
            QueueRedraw();
            return _about;
        }

        /// <inheritdoc/>
        public override void _Draw()
        {
            DrawRect(_about.Grow(1), _hud.Edge * new Color(1, 1, 1, _bordered));
            DrawRect(_about, new Color(0, 0, 0, _bordered));
            // It is drawn at its own size from the corner the map's top and right sides meet in.
            DrawTexture(_hud.BorderPicture, new Vector2(_about.End.X - _hud.Border.Size.X, _about.Position.Y), new Color(1, 1, 1, _bordered));
        }
    }
}
