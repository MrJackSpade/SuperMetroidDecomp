using Godot;

namespace Engine.Core;

/// <summary>
/// The picture the game is drawn into: everything of a session is drawn here, at the window's resolution, and the window
/// shows the picture (<see cref="Shown"/>) as it is or drawn through a filter (<see cref="Filter"/>). A game shown in a
/// window has its picture fitted to it (<see cref="Fit"/>); one that is not, as in the engine's checks, has a picture laid
/// out as the window's own canvas is, and nothing shows it.
/// </summary>
public partial class GamePicture : SubViewport
{
    private readonly PictureShown _shown;
    private bool _fitted;

    /// <summary>A picture not yet fitted to a window.</summary>
    public GamePicture()
    {
        Name = "Picture";
        CanvasItemDefaultTextureFilter = DefaultCanvasItemTextureFilter.Nearest;
        Size2DOverrideStretch = true;
        _shown = new PictureShown(this) { Name = "Shown" };
    }

    /// <summary>What the window shows of the picture, put in the window's own canvas by whatever shows the game.</summary>
    public Node2D Shown => _shown;

    /// <summary>
    /// The filter the window shows the picture through, or none to show it as it is. A filter is only shown here, and
    /// set aside when another takes its place: whatever made it keeps it, to show again, and frees it.
    /// </summary>
    public PictureFilter? Filter
    {
        get => _shown.Filter;
        set => _shown.Filter = value;
    }

    /// <summary>
    /// Fits the picture to a window that shows <paramref name="size"/> of the game's pixels, each
    /// <paramref name="scale"/> of the window's across, the standard screen <paramref name="margin"/> from its top left.
    /// </summary>
    public void Fit(Vector2I size, int scale, Vector2 margin)
    {
        _fitted = true;
        Size = size * scale;
        Size2DOverride = size;
        CanvasTransform = new Transform2D(0, margin);
        RenderTargetUpdateMode = UpdateMode.Always;
        _shown.Fit(size, scale);
    }

    /// <summary>Unfitted, the picture is laid out as the window's own canvas is.</summary>
    public override void _EnterTree()
    {
        if (_fitted)
            return;
        Window window = GetWindow();
        Size = window.Size;
        Size2DOverride = (Vector2I)window.GetVisibleRect().Size;
    }

    /// <summary>How many pixels across and down the picture <paramref name="item"/> is drawn in has: the game's picture, or a window.</summary>
    public static Vector2I PixelsAround(CanvasItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.GetViewport() switch
        {
            SubViewport picture => picture.Size,
            Window window => window.Size,
            { } other => throw new InvalidOperationException($"{item.Name} is drawn in a {other.GetType().Name}, which is no picture of a known size."),
        };
    }

    /// <summary>
    /// What the window shows of the picture: drawn over the window's canvas from its top left to the size of the game's
    /// picture in its pixels, as it is, or through the filter set, which then draws it.
    /// </summary>
    private sealed partial class PictureShown(GamePicture picture) : Node2D
    {
        private PictureFilter? _filter;
        private Vector2I _size;
        private int _scale;

        public PictureFilter? Filter
        {
            get => _filter;
            set
            {
                if (ReferenceEquals(_filter, value))
                    return;
                if (_filter is { } old)
                    RemoveChild(old);

                _filter = value;
                if (value is not null)
                {
                    AddChild(value);
                    if (_scale > 0)
                        value.Show(picture.GetTexture(), _size, _scale);
                }

                QueueRedraw();
            }
        }

        public void Fit(Vector2I size, int scale)
        {
            (_size, _scale) = (size, scale);
            _filter?.Show(picture.GetTexture(), size, scale);
            QueueRedraw();
        }

        public override void _Draw()
        {
            if (_filter is null && _scale > 0)
                DrawTextureRect(picture.GetTexture(), new Rect2(Vector2.Zero, _size), tile: false);
        }
    }
}
