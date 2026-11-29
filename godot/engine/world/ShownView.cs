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
/// so as to show the room rather than nothing. What it still shows of those is hidden (<see cref="IsHiddenScreen"/>), but
/// for what lies in the camera's own view, which is always shown as the camera has it. When where it would stand
/// changes while the camera stands still (a screen is opened, the view goes down into a row where the screens are
/// closed differently) it glides there; a room just entered is shown at once where it should be.
/// </remarks>
public sealed class ShownView
{
    private IScrollCells? _cells;
    private int _columns = 1;
    private int _rows = 1;
    private Vector2I? _held;

    /// <summary>Whether the room shows the camera's view alone, centred, as a shot framed by its maker.</summary>
    private bool _viewOnly;

    /// <summary>Whether it has been placed since it was last told of a room or of a new size, and may glide.</summary>
    private bool _placed;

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

    /// <summary>How many screens across and down the room it was last told of is.</summary>
    public Vector2I RoomScreens => new(_columns, _rows);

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
    /// <paramref name="viewOnly"/> is a framed shot: the camera's view is shown in the display's middle, and nothing of
    /// the room beside it.
    /// </summary>
    public void EnterRoom(IScrollCells cells, int columns, int rows, bool viewOnly)
    {
        ArgumentNullException.ThrowIfNull(cells);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        (_cells, _columns, _rows, _viewOnly) = (cells, columns, rows, viewOnly);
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

    /// <summary>Lets the display go back to standing where the room and the camera say, gliding there from where it was held.</summary>
    public void Release() => _held = null;

    /// <summary>Places the display for this update, from where the camera stands.</summary>
    public void Follow(Camera camera)
    {
        ArgumentNullException.ThrowIfNull(camera);
        Vector2I target = _held ?? ShiftFor(camera.View);
        Shift = _held is not null || !_placed ? target : new Vector2I(Glide(Shift.X, target.X), Glide(Shift.Y, target.Y));
        _placed = true;
    }

    /// <summary>The shift that shows the most of the room about a camera's view at <paramref name="view"/>.</summary>
    public Vector2I ShiftFor(PixelRect view)
    {
        if (_viewOnly)
            return Vector2I.Zero;
        (int columnFrom, int columnTo) = Run(Camera.ScreenOf(view.Left), Camera.ScreenOf(view.Left + view.Width - 1), _columns,
            column => AnyOpen(column, Camera.ScreenOf(view.Top), Camera.ScreenOf(view.Top + view.Height - 1), across: true));
        (int rowFrom, int rowTo) = Run(Camera.ScreenOf(view.Top), Camera.ScreenOf(view.Top + view.Height - 1), _rows,
            row => AnyOpen(row, Camera.ScreenOf(view.Left), Camera.ScreenOf(view.Left + view.Width - 1), across: false));
        return new Vector2I(
            Along(view.Left, view.Width, Size.X, Margin.X, columnFrom * Camera.Screen, (columnTo + 1) * Camera.Screen),
            Along(view.Top, view.Height, Size.Y, Margin.Y, rowFrom * Camera.Screen, (rowTo + 1) * Camera.Screen));
    }

    /// <summary>
    /// Whether the room's screen at <paramref name="column"/> and <paramref name="row"/> is hidden where it lies
    /// outside the camera's view: it lies outside the room, or is closed to the view, or the room shows the view alone.
    /// </summary>
    public bool IsHiddenScreen(int column, int row) =>
        _viewOnly || column < 0 || row < 0 || column >= _columns || row >= _rows || Cells.Read(column, row) == ScreenScroll.Closed;

    private IScrollCells Cells => _cells ?? throw new InvalidOperationException("The shown view has been given no room's screens.");

    /// <summary>Whether any of the screens from <paramref name="from"/> to <paramref name="to"/> across the other way at <paramref name="line"/> is open.</summary>
    private bool AnyOpen(int line, int from, int to, bool across)
    {
        int last = across ? _rows - 1 : _columns - 1;
        for (int other = Math.Max(from, 0); other <= Math.Min(to, last); other++)
        {
            if (!IsHiddenScreen(across ? line : other, across ? other : line))
                return true;
        }

        return false;
    }

    /// <summary>
    /// The run of screens, one way, that the display may show: those the view is in, kept to the room, and each open
    /// one beside them on either side.
    /// </summary>
    private static (int From, int To) Run(int first, int last, int count, Func<int, bool> open)
    {
        int from = Math.Clamp(first, 0, count - 1), to = Math.Clamp(last, 0, count - 1);
        while (from > 0 && open(from - 1))
            from--;
        while (to < count - 1 && open(to + 1))
            to++;
        return (from, to);
    }

    /// <summary>
    /// The shift one way: the display stands with the view in its middle, moved to keep within the part it may show
    /// (in that part's middle if it is shorter than the display), and never so far that the view is off it.
    /// </summary>
    private static int Along(int viewStart, int viewLength, int shownLength, int margin, int openStart, int openEnd)
    {
        openStart = Math.Min(openStart, viewStart);
        openEnd = Math.Max(openEnd, viewStart + viewLength);
        int start = viewStart - margin;
        start = openEnd - openStart >= shownLength
            ? Math.Clamp(start, openStart, openEnd - shownLength)
            : openStart - (shownLength - (openEnd - openStart)) / 2;
        start = Math.Clamp(start, viewStart + viewLength - shownLength, viewStart);
        return start - viewStart + margin;
    }

    /// <summary>A shift kept to the ones that leave the camera's view on the display.</summary>
    private Vector2I Clamp(Vector2I shift) => new(
        Math.Clamp(shift.X, Margin.X - (Size.X - Standard.X), Margin.X),
        Math.Clamp(shift.Y, Margin.Y - (Size.Y - Standard.Y), Margin.Y));

    private int Glide(int from, int to) => from + Math.Clamp(to - from, -GlideStep, GlideStep);
}
