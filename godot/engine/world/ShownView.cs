using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// The part of the room on the display: the camera's view and, where the display is wider or taller than the standard
/// screen, as much more of the room about it as the display has room for. It is presentation alone. Play goes by the
/// camera, whose view is the standard screen's size whatever the display's, and nothing in play reads this.
/// One per session.
/// </summary>
/// <remarks>
/// It shows the camera's view in the middle of the display, but for where that would show what lies past the room's
/// edges or past screens closed to the view: there it moves over, as far as the camera's view stays on the display,
/// so as to show the room rather than nothing. Where the open stretch is narrower than the display it does not move
/// toward the closed screens beside it: it holds where it stands, moving only as the camera's view must stay on it.
/// It follows the camera exactly; only when what it may show changes (a screen opens or closes, the view comes into a
/// row where the screens are closed differently, a door's passage lets it go) does it glide to where it should now
/// stand, from where it stood. A room just entered is shown at once where it should be.
/// </remarks>
public sealed class ShownView
{
    private IScrollCells? _cells;
    private int _columns = 1;
    private int _rows = 1;
    private Vector2I? _held;

    /// <summary>Whether the room is a framed shot, its view always in the display's middle.</summary>
    private bool _viewOnly;

    /// <summary>Whether the room shows nothing lower than the camera's own view can reach.</summary>
    private bool _hidesBelowViewRest;

    /// <summary>The room's shaft, where the display stands centred on it (<see cref="EnterRoom"/>); none of no size.</summary>
    private Rect2I _shaft;

    /// <summary>The area of the room whose screens the display is kept off while they are closed (<see cref="EnterRoom"/>); none of no size.</summary>
    private Rect2I _keptOff;

    /// <summary>The area of the room whose screens the display may show while they are closed (<see cref="EnterRoom"/>); none of no size.</summary>
    private Rect2I _shownClosed;

    /// <summary>How the display stood across on the last update, about the room's shaft.</summary>
    private ShaftPlace _lastShaftPlace;

    /// <summary>Where the camera's view is about the room's shaft.</summary>
    private enum ShaftPlace
    {
        /// <summary>Elsewhere, or a room with none.</summary>
        Away,

        /// <summary>The display over its columns and no lower than its rows: it stands centred on the shaft.</summary>
        In,
    }

    /// <summary>Whether it has been placed since it was last told of a room or of a new size, and may glide.</summary>
    private bool _placed;

    /// <summary>The room's point at the standard screen's corner as it was last shown.</summary>
    private Vector2I _lastCorner;

    /// <summary>The stretch it might show each way when it last followed: across, then down.</summary>
    private (Stretch Across, Stretch Down) _lastStretches;

    /// <summary>Whether it was let go after being held, and is to glide from where it was held.</summary>
    private bool _letGo;

    /// <summary>How far it still stands from where it should, each way, as it glides there.</summary>
    private Vector2I _glide;

    /// <summary>
    /// The part of the room it may show one way, from one pixel to just short of another, and whether it reaches the
    /// room's own edge at its start and at its end: past an edge there is nothing of the room to show or to hide.
    /// </summary>
    private readonly record struct Stretch(int Start, int End, bool AtRoomStart, bool AtRoomEnd)
    {
        public int Length => End - Start;
    }

    /// <summary>A view for a display <paramref name="standard"/> in size, as the camera's view is, until it is told another.</summary>
    public ShownView(Vector2I standard)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(standard.X);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(standard.Y);
        Standard = standard;
        Size = standard;
    }

    /// <summary>The size of the standard screen, which the camera's view and every screen of the game is laid out on.</summary>
    public Vector2I Standard { get; }

    /// <summary>The size of the display, in the game's pixels: at least the standard screen's each way.</summary>
    public Vector2I Size { get; private set; }

    /// <summary>
    /// How far in from the display's corner the standard screen lies, which stands in the display's middle: the
    /// display's corner lies this far above and left of the standard screen's.
    /// </summary>
    public Vector2I Margin => (Size - Standard) / 2;

    /// <summary>
    /// How many pixels a shift moves the display toward where it should stand in an update, each way: what a glide
    /// covers.
    /// </summary>
    public int GlideStep { get; init; } = 4;

    /// <summary>
    /// How far, each way, the room is shown moved from where the camera alone puts it: the room's point at the standard
    /// screen's corner is the camera's corner and this. None when the camera's view is in the display's middle.
    /// </summary>
    public Vector2I Shift { get; private set; }

    /// <summary>The room's point that lies at the standard screen's top-left corner.</summary>
    public Vector2I CornerOf(Camera camera)
    {
        ArgumentNullException.ThrowIfNull(camera);
        return new Vector2I(camera.Left, camera.Top) + Shift;
    }

    /// <summary>The part of the room on the display.</summary>
    public PixelRect RectOf(Camera camera)
    {
        Vector2I corner = CornerOf(camera) - Margin;
        return new PixelRect(corner.X, corner.Y, Size.X, Size.Y);
    }

    /// <summary>Takes up a display of another size, which is shown at once where it should be.</summary>
    public void Resize(Vector2I size)
    {
        if (size.X < Standard.X || size.Y < Standard.Y)
            throw new ArgumentOutOfRangeException(nameof(size), size, $"A display is at least the standard screen, {Standard}, each way.");
        Size = size;
        Shift = Clamp(Shift);
        _placed = false;
    }

    /// <summary>
    /// Takes up a room as the camera does: its screens, and what says how each lets the view in. A room that is
    /// <paramref name="viewOnly"/> is a framed shot: the camera's view is always shown in the display's middle, wherever
    /// the room's edges are; whoever frames it covers what lies beside it. A room that
    /// <paramref name="hidesBelowViewRest"/> shows nothing lower than the camera's own view can reach. A room with a
    /// <paramref name="shaft"/> (Parlor's way down to Climb) has the display stand centred across on it while the
    /// display is over its columns and no lower than its rows, however the view came there; every other room, and
    /// elsewhere in that one, the display holds where it stood in a stretch narrower than it. A room with an area
    /// <paramref name="keptOff"/> (Parlor's screens beside its shaft's top) never has the display placed over one of its
    /// screens while the room's scroll cells have it closed, as the display is first placed and every update after,
    /// whatever it is gliding to and wherever the view is: where it would be, the display is moved across clear of it.
    /// Once a screen is opened (Samus going up to it), the display shows it as any open screen. Once clear of it, the
    /// display glides back to where it should stand. A room with an area <paramref name="shownClosed"/> (Parlor's rock
    /// beside its way down to the Flyway) has the display show its screens closed or not, though the camera's view is
    /// kept out of them as ever: they hide nothing the player does not see from both sides.
    /// </summary>
    public void EnterRoom(
        IScrollCells cells, int columns, int rows, bool viewOnly, bool hidesBelowViewRest, Rect2I shaft = default, Rect2I keptOff = default,
        Rect2I shownClosed = default)
    {
        ArgumentNullException.ThrowIfNull(cells);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        (_cells, _columns, _rows, _viewOnly, _hidesBelowViewRest, _shaft, _keptOff, _shownClosed) =
            (cells, columns, rows, viewOnly, hidesBelowViewRest, shaft, keptOff, shownClosed);
        _placed = false;
    }

    /// <summary>
    /// Holds the room shown so far from where the camera alone puts it, whatever the room and the camera say, until let
    /// go: for whoever moves the display itself, as a door's passage scrolls it from one room into the next.
    /// </summary>
    public void Hold(Vector2I shift)
    {
        _held = Clamp(shift);
        Shift = Clamp(shift);
    }

    /// <summary>Whether whoever moves the display itself holds it now, as a door's passage does.</summary>
    public bool IsHeld => _held is not null;

    /// <summary>Lets the display go back to standing where the room and the camera say, gliding there from where it was held.</summary>
    public void Release()
    {
        _held = null;
        _letGo = true;
    }

    /// <summary>
    /// Places the display for this update, from where the camera stands, showing no more across or down than
    /// <paramref name="reach"/> allows, where there is one: what the camera could show from where the player can get;
    /// and nothing left of <paramref name="leftmost"/> or above <paramref name="topmost"/>, where the room holds the view
    /// from past a line (<see cref="ViewStop"/>).
    /// </summary>
    public void Follow(Camera camera, ViewReach? reach, int? leftmost = null, int? topmost = null)
    {
        ArgumentNullException.ThrowIfNull(camera);
        PixelRect view = camera.View;
        var at = new Vector2I(view.Left, view.Top);
        (Stretch across, Stretch down) = Stretches(view, camera.LowerRest);
        ShaftPlace shaftPlace = PlaceAboutShaft(view, Shift.Y);
        if (reach?.Across(view) is { } reachedAcross)
            across = Within(across, reachedAcross, view.Left, view.Left + view.Width);
        if (reach?.Down(view) is { } reachedDown)
            down = Within(down, reachedDown, view.Top, view.Top + view.Height);
        if (leftmost is { } left)
            across = Within(across, (left, int.MaxValue), view.Left, view.Left + view.Width);
        if (topmost is { } top)
            down = Within(down, (top, int.MaxValue), view.Top, view.Top + view.Height);
        if (_held is { } held)
        {
            Shift = held;
        }
        else if (!_placed)
        {
            (Shift, _glide) = (Clamp(Settled(view, across, down, fromX: null, fromY: null)), Vector2I.Zero);
        }
        else
        {
            // About the room's shaft the display stands centred on it, not where it stood.
            int? fromX = shaftPlace == ShaftPlace.In ? null : _lastCorner.X;
            Vector2I target = Settled(view, across, down, fromX, fromY: _lastCorner.Y);

            // Let go, it glides from where it was held. Where what it may show has changed it goes on from where it stood,
            // and glides to where it should now stand.
            if (_letGo)
                _glide = Shift - target;
            if (!_letGo && (across != _lastStretches.Across || shaftPlace != _lastShaftPlace))
                _glide = _glide with { X = _lastCorner.X - at.X - target.X };
            if (!_letGo && down != _lastStretches.Down)
                _glide = _glide with { Y = _lastCorner.Y - at.Y - target.Y };
            _glide = new Vector2I(Glide(_glide.X), Glide(_glide.Y));
            Shift = Clamp(target + _glide);
        }

        if (_held is null)
            KeepOff(view);

        (_lastCorner, _lastStretches, _letGo, _placed, _lastShaftPlace) = (at + Shift, (across, down), false, true, shaftPlace);
    }

    /// <summary>
    /// Where the camera's view at <paramref name="view"/>, with the display standing <paramref name="shiftDown"/> about
    /// it down, is about the room's shaft: over its columns with the display no lower than its rows, or elsewhere.
    /// </summary>
    private ShaftPlace PlaceAboutShaft(PixelRect view, int shiftDown) =>
        _shaft.Size.X > 0 && OverShaftColumns(view) && view.Top + shiftDown - Margin.Y + Size.Y <= _shaft.End.Y
            ? ShaftPlace.In
            : ShaftPlace.Away;

    /// <summary>
    /// Moves the display across, clear of each screen of the area the room keeps off it that the room's scroll cells
    /// have closed now, wherever it would lie over one; what is left of a glide toward where it should stand is kept,
    /// so it glides on from there once it is clear. The camera's view stays on the display: the closed screens keep the view
    /// off themselves.
    /// </summary>
    private void KeepOff(PixelRect view)
    {
        for (int row = _keptOff.Position.Y / Camera.Screen; row * Camera.Screen < _keptOff.End.Y; row++)
        {
            for (int column = _keptOff.Position.X / Camera.Screen; column * Camera.Screen < _keptOff.End.X; column++)
            {
                if (Cells.Read(column, row) != ScreenScroll.Closed)
                    continue;
                var screen = new Rect2I(column * Camera.Screen, row * Camera.Screen, Camera.Screen, Camera.Screen);
                int left = view.Left + Shift.X - Margin.X, top = view.Top + Shift.Y - Margin.Y;
                if (left >= screen.End.X || left + Size.X <= screen.Position.X || top >= screen.End.Y || top + Size.Y <= screen.Position.Y)
                    continue;
                Vector2I moved = Clamp(Shift with { X = Shift.X + screen.End.X - left });
                _glide = _glide with { X = _glide.X + moved.X - Shift.X };
                Shift = moved;
            }
        }
    }

    /// <summary>Whether the camera's view at <paramref name="view"/> is over the room's shaft's columns.</summary>
    private bool OverShaftColumns(PixelRect view) => view.Left < _shaft.End.X && view.Right > _shaft.Position.X;


    /// <summary>
    /// The shift that shows the most of the room about a camera's view at <paramref name="view"/>, as a room's first
    /// look would, for a camera whose view may rest <paramref name="lowerRest"/> below a screen's top.
    /// </summary>
    public Vector2I ShiftFor(PixelRect view, int lowerRest)
    {
        (Stretch across, Stretch down) = Stretches(view, lowerRest);
        return Clamp(Settled(view, across, down, fromX: null, fromY: null));
    }

    /// <summary>A stretch kept within what the reach allows, the view always within it; cut by the reach, it no longer reaches the room's edge there.</summary>
    private static Stretch Within(Stretch stretch, (int Start, int End) reached, int viewStart, int viewEnd)
    {
        int start = Math.Min(Math.Max(stretch.Start, reached.Start), viewStart), end = Math.Max(Math.Min(stretch.End, reached.End), viewEnd);
        return new Stretch(start, end, stretch.AtRoomStart && start == stretch.Start, stretch.AtRoomEnd && end == stretch.End);
    }

    /// <summary>
    /// Where it should stand about a camera's view at <paramref name="view"/>: as <see cref="Along"/> says each way, or,
    /// in a stretch narrower than the display, where it stood (<paramref name="fromX"/> and <paramref name="fromY"/>, its
    /// corner then), so that it does not move toward the closed screens beside the stretch. With nowhere it stood, it
    /// stands about the stretch's middle.
    /// </summary>
    private Vector2I Settled(PixelRect view, Stretch across, Stretch down, int? fromX, int? fromY)
    {
        if (_viewOnly)
            return Vector2I.Zero;
        return new Vector2I(
            Along(view.Left, view.Width, Size.X, Margin.X, across, fromX, pastRoomEdge: false),
            Along(view.Top, view.Height, Size.Y, Margin.Y, down, fromY, pastRoomEdge: _hidesBelowViewRest));
    }

    /// <summary>
    /// The stretch it might show across and down about a camera's view at <paramref name="view"/>. Down, it ends with
    /// the last open screen; in a room that hides what lies below the camera's rest, where the camera's own view can
    /// reach in that screen: no lower than <paramref name="lowerRest"/> below its top, or not below its top at all for
    /// one that aligns the view to its top.
    /// </summary>
    private (Stretch Across, Stretch Down) Stretches(PixelRect view, int lowerRest)
    {
        int top = Camera.ScreenOf(view.Top), bottom = Camera.ScreenOf(view.Top + view.Height - 1);
        int left = Camera.ScreenOf(view.Left), right = Camera.ScreenOf(view.Left + view.Width - 1);
        int checkedColumn = Math.Clamp(Camera.ScreenOf(view.Left + Camera.Screen / 2), 0, _columns - 1);
        Stretch across = Run(view.Left, view.Left + view.Width, left, right, _columns, column => AnyOpen(column, top, bottom, across: true),
            last => (last + 1) * Camera.Screen);
        Stretch down = Run(view.Top, view.Top + view.Height, top, bottom, _rows, row => AnyOpen(row, left, right, across: false),
            last => !_hidesBelowViewRest ? (last + 1) * Camera.Screen
                : last * Camera.Screen + (Cells.Read(checkedColumn, last) == ScreenScroll.OpenAlignedToTop ? 0 : lowerRest) + view.Height);
        return (across, down);
    }

    /// <summary>
    /// Whether the room's screen at <paramref name="column"/> and <paramref name="row"/> lies in the room and the display
    /// may show it: open to the view, or in the area the room has the display show closed or not.
    /// </summary>
    private bool IsOpen(int column, int row) =>
        column >= 0 && row >= 0 && column < _columns && row < _rows
        && (Cells.Read(column, row) != ScreenScroll.Closed || _shownClosed.HasPoint(new Vector2I(column, row) * Camera.Screen));

    private IScrollCells Cells => _cells ?? throw new InvalidOperationException("The shown view has been given no room's screens.");

    /// <summary>Whether any of the screens from <paramref name="from"/> to <paramref name="to"/> across the other way at <paramref name="line"/> is open.</summary>
    private bool AnyOpen(int line, int from, int to, bool across)
    {
        int last = across ? _rows - 1 : _columns - 1;
        for (int other = Math.Max(from, 0); other <= Math.Min(to, last); other++)
        {
            if (IsOpen(across ? line : other, across ? other : line))
                return true;
        }

        return false;
    }

    /// <summary>
    /// The stretch, one way, that the display may show: the screens the view is in that are open, and each open one
    /// beside them, with the view itself always within it, ending where <paramref name="endOf"/> says of the last of
    /// them. A screen the view is in that is closed (the camera drifting clear of one) adds nothing beyond the view.
    /// </summary>
    private static Stretch Run(int viewStart, int viewEnd, int first, int last, int count, Func<int, bool> open, Func<int, int> endOf)
    {
        int from = -1, to = -1;
        for (int screen = Math.Max(first, 0); screen <= Math.Min(last, count - 1); screen++)
        {
            if (!open(screen))
                continue;
            from = from < 0 ? screen : from;
            to = screen;
        }

        if (from < 0)
            return new Stretch(viewStart, viewEnd, false, false);
        while (from > 0 && open(from - 1))
            from--;
        while (to < count - 1 && open(to + 1))
            to++;
        return new Stretch(Math.Min(from * Camera.Screen, viewStart), Math.Max(endOf(to), viewEnd), from == 0, to == count - 1);
    }

    /// <summary>
    /// The shift one way. The display stands with the view in its middle, moved to keep within the stretch it may show.
    /// In a stretch narrower than the display it stands where it stood (<paramref name="from"/>, the standard screen's
    /// corner then), or with none, about the stretch's middle; but where <paramref name="pastRoomEdge"/>, as down in a
    /// room that hides what lies below the camera's rest, what such a stretch leaves over goes past the room's own edge
    /// where there is nothing of the room: past its start where the stretch reaches it, its end kept to where the view
    /// can reach, even where the stretch reaches both (a room one screen tall, as Ridley's on Ceres); past its end
    /// where the stretch reaches only that. Never so far that the view
    /// is off it.
    /// </summary>
    private static int Along(int viewStart, int viewLength, int shownLength, int margin, Stretch stretch, int? from, bool pastRoomEdge)
    {
        int start = viewStart - margin;
        if (stretch.Length >= shownLength)
            start = Math.Clamp(start, stretch.Start, stretch.End - shownLength);
        else if (pastRoomEdge && stretch.AtRoomStart)
            start = stretch.End - shownLength;
        else if (pastRoomEdge && stretch.AtRoomEnd && !stretch.AtRoomStart)
            start = stretch.Start;
        else
            start = from is { } stood ? stood - margin : stretch.Start - (shownLength - stretch.Length) / 2;
        start = Math.Clamp(start, viewStart + viewLength - shownLength, viewStart);
        return start - viewStart + margin;
    }

    /// <summary>A shift kept to the ones that leave the camera's view on the display.</summary>
    private Vector2I Clamp(Vector2I shift) => new(
        Math.Clamp(shift.X, Margin.X - (Size.X - Standard.X), Margin.X),
        Math.Clamp(shift.Y, Margin.Y - (Size.Y - Standard.Y), Margin.Y));

    /// <summary>What is left of a glide after an update's step of it.</summary>
    private int Glide(int left) => left - Math.Clamp(left, -GlideStep, GlideStep);
}
