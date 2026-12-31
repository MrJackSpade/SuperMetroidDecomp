using Engine.Configuration;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Values;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <summary>
/// The pause screen's map page: the map shown behind the page, the sign of where Samus is, its arrows and their
/// highlight, and the map of another area put in its place (#3032). When the page is turned to, when another area's map
/// is switched to and what the bar shows are the pause screen's own.
/// </summary>
/// <param name="session">The game played, whose progress says what of the map is found.</param>
/// <param name="data">The pause screen's data: its map, its areas, their backdrops.</param>
/// <param name="layer">What all of the pause screen is drawn in, which the map and its arrows are put in.</param>
/// <param name="room">The room the pause is laid over, which says where Samus is and in which area.</param>
/// <param name="assists">The tester's assists, which say how much of the map shows.</param>
/// <param name="sound">Asks for one of the pause screen's sounds.</param>
internal sealed class PauseMap(GameSession session, PauseData data, CanvasLayer layer, Room room, Assists.TesterAssists assists,
    Action<Func<PauseSoundsData, string>> sound)
{
    /// <summary>What holds the map page's arrows, over the page, seen on the map page alone.</summary>
    private Node2D? _marks;

    /// <summary>The map shown behind the page; null in a room of no area.</summary>
    private ScrollingMap? _map;

    /// <summary>The sign of where Samus is, which moves with the map and shows on her own area's alone.</summary>
    private CinematicSprite? _indicator;

    /// <summary>Where Samus is on her area's map, as the corner of her cell, in the map's pixels.</summary>
    private Vector2I _here;

    /// <summary>The area whose map the map page shows: Samus's own, or another she has explored (#3032); empty with no map.</summary>
    private string _shownArea = "";

    /// <summary>The map page's arrows, by the way each points: "left", "right", "up" or "down".</summary>
    private readonly Dictionary<string, Sprite2D> _arrows = new(StringComparer.Ordinal);

    /// <summary>The highlight the map's arrows go through while the screen is in use; null until the arrows are laid.</summary>
    private MapHighlight? _highlight;

    /// <summary>Whether there is a map to show: there is none in a room of no area.</summary>
    internal bool HasMap => _map is not null;

    /// <inheritdoc cref="_shownArea"/>
    internal string ShownArea => _shownArea;

    /// <summary>The backdrop of the area whose map shows.</summary>
    internal PlacedPictureData Backdrop => BackdropOf(_shownArea);

    /// <summary>Lays the map of the area Samus is in behind the page, about where she is.</summary>
    internal void ShowOwn()
    {
        // On the whole world's map where it lies on one (#4928), as far from her area's own as it lies.
        RoomPlace place = room.Place;
        _here = (AreaMaps.ShownCell(session, place)
            + new Vector2I(session.Player.Position.X.Whole / room.MapCellSize.X, session.Player.Position.Y.Whole / room.MapCellSize.Y)) * data.Map.Cell;
        Show(place.Area);
    }

    /// <summary>
    /// Lays the map of the area <paramref name="name"/> behind the page, where any map shown before lay, and puts its
    /// backdrop up: Samus's own area's about where she is, another's about its middle (#3032).
    /// </summary>
    /// <param name="name">The area's name, as rooms and the data's backdrops give it.</param>
    internal void Show(string name)
    {
        PauseMapData map = data.Map;
        Area area = ReadArea(name);
        PlacedPictureData picture = BackdropOf(name);
        var plane = new Vector2I(picture.X, picture.Y);
        Vector2I here = name == room.Place.Area ? _here : ScrollingMap.MiddleOf(map, area, session.Progress);
        ScrollingMap shown = ScrollingMap.Of(map, area, session.Progress, session.Content, session.Text, plane, plane, here);
        shown.Reveal(assists.Now(session).MapReveal);
        if (_map is { } old)
        {
            int place = old.GetIndex();
            layer.RemoveChild(old);
            old.QueueFree();
            layer.AddChild(shown);
            layer.MoveChild(shown, place);
            shown.ShowSign(_indicator ?? throw NotLaid(), overMarkers: true);
        }
        else
        {
            layer.AddChild(shown);
        }

        (_map, _shownArea) = (shown, name);
        ShowLooks();
    }

    /// <summary>The stages of the mods' looks of the map page (<see cref="LookOf.PauseMap"/>, #5932), made as the map is first shown; none before.</summary>
    private List<HudStage>? _looks;

    /// <summary>Whether the map page is the page showing.</summary>
    private bool _pageShown;

    /// <summary>Has the mods' looks of the map page draw over the map as it lies now, while the page shows, and draw nothing while it does not.</summary>
    private void ShowLooks()
    {
        _looks ??= [.. LookFile.In(session.Content).Where(file => session.Content.Data<LookData>(file).Of == LookOf.PauseMap).Select(file =>
        {
            HudStage stage = HudStage.ForPauseMap(session, file);
            layer.AddChild(stage);
            return stage;
        })];
        SeenPauseMap? seen = _pageShown && _map is { } map ? new SeenPauseMap(_shownArea, data.Map.Cell, () => map.Zoom, PlaceOf) : null;
        foreach (HudStage stage in _looks)
        {
            stage.ShowMap(seen);
            stage.Visible = seen is not null;
        }
    }

    /// <summary>
    /// Where on the page the corner of the cell <paramref name="column"/>, <paramref name="row"/> of <paramref name="area"/>'s own map
    /// lies now: on the whole map where the area is joined in one, as far from its own map's as the area lies.
    /// </summary>
    /// <param name="area">The area, by its name.</param>
    /// <param name="column">The cell's column on that area's own map.</param>
    /// <param name="row">The cell's row there.</param>
    private Vector2 PlaceOf(string area, int column, int row)
    {
        ScrollingMap map = Map();
        Vector2I cell = new Vector2I(column, row) + (session.Layout.JoinedAt.TryGetValue(area, out Vector2I joinedAt) ? joinedAt : Vector2I.Zero);
        return map.Transform * (Vector2)map.OnScreen(cell * data.Map.Cell);
    }

    /// <summary>Puts what holds the map page's arrows in the screen, over what is in it already.</summary>
    internal void AddMarks()
    {
        _marks = new Node2D { Name = "Marks" };
        layer.AddChild(_marks);
    }

    /// <summary>Lays the map's arrows, in the highlight's first look, and the sign of where Samus is, in its own.</summary>
    internal void LayMarks()
    {
        Node2D marks = _marks ?? throw NotLaid();
        _highlight = new MapHighlight(data.Map.Highlight);
        foreach ((string way, _, _) in ScrollingMap.Ways)
        {
            var sprite = new Sprite2D
            {
                Name = $"Arrow{way}", Centered = false, Visible = false, TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            };
            LayArrow(way, sprite, moved: 0);
            marks.AddChild(sprite);
            _arrows[way] = sprite;
        }

        ShowHighlight();

        // The sign of where Samus is shows its first look from the start.
        _indicator = CinematicSprite.Of(session.Content, ContentLibrary.Made(PauseFile.Name, () => FrameTimeline.From(data.Map.Indicator)), PixelPosition.Origin);
        _indicator.Name = "Here";
        _map?.ShowSign(_indicator, overMarkers: true);
        _indicator.Step();
    }

    /// <summary>The map shows what it is now set to show.</summary>
    internal void Reveal() => _map?.Reveal(assists.Now(session).MapReveal);

    /// <summary>Shows the map and its arrows' holder, on the map page, or hides them, on another.</summary>
    /// <param name="shown">Whether the map page is the page showing.</param>
    internal void ShowOrHide(bool shown)
    {
        (_marks ?? throw NotLaid()).Visible = shown;
        if (_map is not null)
            _map.Visible = shown;
        _pageShown = shown;
        ShowLooks();
    }

    /// <summary>
    /// Shows the map through an opening so much wider either side, and moves the arrows at its sides out with it.
    /// </summary>
    /// <param name="by">How far past the standard screen the opening reaches either side, in pixels; none for the standard one.</param>
    internal void Widen(int by)
    {
        _map?.Widen(by / data.Map.Cell);
        foreach ((string way, Sprite2D arrow) in _arrows)
            LayArrow(way, arrow, moved: way switch { "left" => -by, "right" => by, _ => 0 });
    }

    /// <summary>Hides every arrow, to be shown again by the map page in use.</summary>
    internal void HideArrows()
    {
        foreach (Sprite2D arrow in _arrows.Values)
            arrow.Visible = false;
    }

    /// <summary>Shows the arrow of each way the map can be moved.</summary>
    internal void ShowArrows()
    {
        foreach ((string way, _, _) in ScrollingMap.Ways)
            _arrows[way].Visible = Map().CanScroll(way);
    }

    /// <summary>Plays the sign of where Samus is on by an update.</summary>
    internal void StepIndicator() => _indicator?.Step();

    /// <summary>Moves the map as the directions held move it, with its sound as it moves, and the sign of where Samus is with it.</summary>
    /// <param name="input">What the player holds and presses on this update.</param>
    internal void StepScroll(GameInput input)
    {
        if (Map().StepScroll(input))
            sound(sounds => sounds.Scroll);
        PlaceIndicator();
    }

    /// <summary>The map shown for the area <paramref name="name"/>, as the world lies: the whole world's where it lies on one (#4928).</summary>
    /// <param name="name">The area's name, which its map's file is found by.</param>
    private Area ReadArea(string name) => AreaMaps.Shown(session, data.AreaFolder, name);

    /// <summary>
    /// The area whose map the map page switches to from the one it shows (#3032), as VARIA's map switches: the next of
    /// the areas switched between, Zebes's in the cartridge's order, not Ceres (#4521), round to the first after the
    /// last, of which some place has been explored and whose map has cells; empty when there is none but the one shown,
    /// and where the world lies on one map, which shows every area (#4928).
    /// </summary>
    internal string NextArea()
    {
        if (session.Layout.JoinedAt.ContainsKey(_shownArea))
            return "";
        List<string> areas = data.SwitchedAreas;
        int from = areas.IndexOf(_shownArea);
        for (int step = 1; step < areas.Count; step++)
        {
            string area = areas[(from + step) % areas.Count];
            if (session.Progress.Explored.Any(found => found.Area == area) && ReadArea(area).Cells.Count > 0)
                return area;
        }

        return "";
    }

    /// <summary>Moves the highlight on by an update: each look lasts its own while, and it sounds as it comes round to the first.</summary>
    internal void StepHighlight()
    {
        if (!Highlight().Step(out bool cameRound))
            return;
        if (cameRound)
            sound(sounds => sounds.Highlight);
        ShowHighlight();
    }

    /// <summary>The arrows' highlight, once the arrows are laid.</summary>
    private MapHighlight Highlight() => _highlight ?? throw new InvalidOperationException("The pause screen's highlight is asked for before the screen is laid.");

    /// <summary>Shows every arrow in the highlight's look.</summary>
    private void ShowHighlight()
    {
        foreach ((string way, Sprite2D arrow) in _arrows)
            arrow.Texture = session.Content.LoadTexture(Arrow(way).Pictures[Highlight().Look]);
    }

    /// <summary>The map's arrow of the way <paramref name="way"/>.</summary>
    /// <param name="way">"left", "right", "up" or "down"; one the data gives no arrow throws.</param>
    /// <returns>Where the arrow's corner lies as it points that way, and its pictures, pointing up, one for each look of the highlight.</returns>
    private PlacedPicturesData Arrow(string way) => data.Map.Arrows.TryGetValue(way, out PlacedPicturesData? arrow)
        ? arrow
        : throw new ContentException(PauseFile.Name, $"gives the map no arrow \"{way}\".");

    /// <summary>Lays the map's arrow of the way <paramref name="way"/> where the data has it, turned to point that way (<see cref="MapArrow"/>).</summary>
    /// <param name="way">"left", "right", "up" or "down".</param>
    /// <param name="arrow">What shows it.</param>
    /// <param name="moved">How far across from there it lies, in pixels, less than nothing to the left.</param>
    private void LayArrow(string way, Sprite2D arrow, int moved)
    {
        PlacedPicturesData placed = Arrow(way);
        arrow.Transform = MapArrow.Pointing(way, session.Content.LoadTexture(placed.Pictures[0]).GetSize(), new Vector2(placed.X + moved, placed.Y));
    }

    /// <summary>The map behind the page.</summary>
    private ScrollingMap Map() => _map ?? throw new InvalidOperationException("The pause screen has no map: the room is in no area.");

    /// <summary>Puts the sign of where Samus is over her cell of the map, where the map now lies; it shows only on the map of her own area.</summary>
    internal void PlaceIndicator()
    {
        if (_indicator is not { } indicator)
            return;
        indicator.Visible = _shownArea == room.Place.Area;
        Vector2I here = Map().OnScreen(_here);
        indicator.Place = PixelPosition.FromWhole(here.X, here.Y);
        indicator.ShowPlace();
    }

    /// <summary>The backdrop of the area <paramref name="name"/>.</summary>
    /// <param name="name">The area's name; one the data gives no backdrop throws.</param>
    private PlacedPictureData BackdropOf(string name) => data.Backdrops.TryGetValue(name, out PlacedPictureData? backdrop)
        ? backdrop
        : throw new ContentException(PauseFile.Name, $"gives no backdrop for the area \"{name}\".");

    /// <summary>The error thrown where something is asked of the map page that it has only once it is laid.</summary>
    private static InvalidOperationException NotLaid() => new("The pause screen's map page has not been laid.");
}
