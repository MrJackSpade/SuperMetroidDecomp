using Engine.Content;
using Engine.Actors.Components;
using Godot;

namespace Engine.World;

/// <summary>
/// A backdrop that can be turned and brought nearer or farther about a point: a floor seen from above, or a whole
/// room's picture that tilts. Whatever is placed under it as a child turns with it, so a part of the floor that
/// changes its picture is a visual under it. It is level and at its own size until it is told otherwise. Once a room
/// places it, it is drawn only within the room's area, in the room's pixels, however it is turned, as every backdrop
/// is; a screen that shows one by itself draws all of it. In the lighting experiment (#3999) a room's floor is the
/// picture of its rock (the Ceres shaft's walls and ledges, Ridley's floor): its rock takes the room's light as the
/// tiles' does (<see cref="TerrainLight"/>, read where the pixel lies with the floor level), its open part, behind,
/// none.
/// </summary>
[Tool]
public partial class TurningFloor : Backdrop
{
    /// <summary>
    /// The point of the floor its picture's top-left corner lies at: the floor's own corner, or for a picture that
    /// reaches past it above or to the left, a point before it, so that the floor's points stay where they are.
    /// </summary>
    [Export]
    public Vector2I PictureCorner { get; set; }

    /// <inheritdoc/>
    protected override Vector2I PictureAt => PictureCorner;

    /// <summary>The room's area, in the room's pixels, once a room places it: none for a floor a screen shows by itself.</summary>
    private Rect2? _roomArea;

    /// <summary>The light on its rock, once a room lights it (<see cref="Lit"/>).</summary>
    private TerrainLight? _light;

    /// <summary>
    /// The light on its picture's rock, made the first time the room asks: drawn over the picture, and lit by the room's
    /// lights, it reads how deep in rock each pixel lies where the pixel lies with the floor level.
    /// </summary>
    internal TerrainLight Lit()
    {
        if (_light is not null)
            return _light;
        // The floor takes none of the room's lights itself, as no backdrop does; its light takes them.
        _light = new TerrainLight
        {
            Name = "Light", Draws = DrawLaid, RockOnly = true, LightMask = BehindFront.Lit, RoomPlace = GetParent<CanvasItem>(),
            Unturn = () => new Transform2D(0, LiesAt) * Transform.AffineInverse(),
        };
        AddChild(_light, forceReadableName: false, InternalMode.Front);
        return _light;
    }

    /// <summary>The size of the floor's picture, which is how far apart its repeats lie.</summary>
    private Vector2 _extent;

    /// <summary>What one that repeats draws, in its own pixels: a whole picture beyond itself each way, so a turn uncovers nothing.</summary>
    private Rect2 Repeated => new(-_extent, _extent * 3);

    /// <summary>Loads the floor's picture and lays it level.</summary>
    internal override void Setup(ContentLibrary content, Vector2I roomSize)
    {
        base.Setup(content, roomSize);
        _extent = Picture.Length > 0 ? content.LoadTexture(Picture).GetSize() : roomSize;
        // One that repeats is drawn as one picture over many repeats of it.
        TextureRepeat = Repeats ? TextureRepeatEnum.Enabled : TextureRepeatEnum.ParentNode;
        foreach (ActorVisual part in GetChildren().OfType<ActorVisual>())
            part.Bind(content);
        LayLevel();
    }

    /// <summary>The floor is laid by its turn: no wave of the room's is shown on it.</summary>
    internal override void ShowWave(Ui.RowWave? wave)
    {
    }

    /// <summary>
    /// The floor keeps the place its turn gave it, whatever the view does and whatever shakes the room; it is drawn only
    /// within <paramref name="area"/>, the room's area.
    /// </summary>
    internal override void Follow(Vector2I viewTopLeft, Vector2I thrown, Rect2 area)
    {
        if (_roomArea == area)
            return;
        _roomArea = area;
        Redraw();
    }

    private void Redraw()
    {
        QueueRedraw();
        _light?.QueueRedraw();
        _addedOver?.QueueRedraw();
    }

    /// <summary>The floor drawn again over what lies in front of it, its colour added, made the first time it is needed.</summary>
    private FloorAddedOver? _addedOver;

    /// <summary>The colours of the floor drawn again shown as others, as the floor's own are.</summary>
    private Ui.Recolouring? _addedOverColours;

    /// <summary>
    /// Whether its colour is added again over itself and over all drawn in front of it on its layer (#4296): as the old
    /// game's floor over the escape's clouds adds its own colour over itself and over the clouds' sprites, brightening
    /// both, so the floor shows through the clouds. It is not, until it is asked to.
    /// </summary>
    public bool AddsOverFront
    {
        get => _addedOver is { Visible: true };
        set
        {
            if (value || _addedOver is not null)
                AddedOver().Visible = value;
        }
    }

    /// <summary>The floor drawn again, added over all in front of it: in front of all its layer's things, drawn as the floor lies.</summary>
    private FloorAddedOver AddedOver()
    {
        if (_addedOver is not null)
            return _addedOver;
        _addedOver = new FloorAddedOver
        {
            Name = "AddedOver", Draws = DrawLaid, Visible = false, ZIndex = 1,
            Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
        };
        AddChild(_addedOver, forceReadableName: false, InternalMode.Front);
        _addedOverColours = new Ui.Recolouring(_addedOver);
        return _addedOver;
    }

    /// <inheritdoc/>
    /// <remarks>The floor drawn again over what lies in front of it shows the same colours.</remarks>
    public override void Recolour(string source, IReadOnlyList<Shared.ColourSwap> swaps)
    {
        base.Recolour(source, swaps);
        AddedOver();
        (_addedOverColours ?? throw new InvalidOperationException("The floor drawn again has no colours.")).Recolour(source, swaps);
    }

    /// <summary>Lays the floor level, at its own size, where it lies in the room (<see cref="Backdrop.LiesAt"/>).</summary>
    public void LayLevel()
    {
        Rotation = 0;
        Scale = Vector2.One;
        Position = LiesAt;
        Redraw();
    }

    /// <summary>
    /// Shows the floor turned by <paramref name="radians"/> clockwise about <paramref name="centre"/>, a point of the
    /// floor, with <paramref name="floorPixelsPerScreenPixel"/> of the floor to each pixel shown, and moved back by
    /// <paramref name="scroll"/>.
    /// </summary>
    public void Turn(double radians, double floorPixelsPerScreenPixel, Vector2 centre, Vector2 scroll)
    {
        if (!double.IsFinite(floorPixelsPerScreenPixel) || floorPixelsPerScreenPixel <= 0)
            throw new ArgumentOutOfRangeException(nameof(floorPixelsPerScreenPixel), floorPixelsPerScreenPixel, "A floor is shown at a size above nothing.");
        float size = (float)(1 / floorPixelsPerScreenPixel);
        Rotation = (float)radians;
        Scale = new Vector2(size, size);
        // The centre stays where it is but for the scroll: the floor's corner goes wherever that leaves it, from
        // where the floor lies in the room.
        Position = LiesAt + centre - scroll - centre.Rotated((float)radians) * size;
        Redraw();
    }

    /// <summary>Shows a part of the floor, by the name of its visual, with a picture; an empty picture shows nothing.</summary>
    public void ShowPart(string part, string picture)
    {
        ActorVisual visual = GetNodeOrNull<ActorVisual>(part)
            ?? throw new ArgumentException($"The floor \"{Name}\" has no part named \"{part}\".", nameof(part));
        visual.Show(picture);
    }

    /// <inheritdoc/>
    public override void _Draw() => DrawLaid(this);

    /// <summary>
    /// Draws the floor's picture on <paramref name="on"/> as the floor lies: once, or one that repeats a whole picture
    /// beyond itself each way, so a turn uncovers nothing; and once a room places it, only what lies within the room's
    /// area as the floor is now laid and turned.
    /// </summary>
    private void DrawLaid(CanvasItem on)
    {
        if (Texture is not { } texture)
            return;
        Vector2 size = texture.GetSize();
        Rect2 laid = Repeats ? Repeated : new Rect2(PictureAt, size);
        Vector2 tiledFrom = Repeats ? Vector2.Zero : PictureAt;
        Vector2[] picture = [laid.Position, new(laid.End.X, laid.Position.Y), laid.End, new(laid.Position.X, laid.End.Y)];
        if (_roomArea is not { } area)
        {
            on.DrawPolygon(picture, (Color[])[Colors.White], (Vector2[])[.. picture.Select(corner => (corner - tiledFrom) / size)], texture);
            return;
        }

        Transform2D own = Transform.AffineInverse();
        Vector2[] room = [own * area.Position, own * new Vector2(area.End.X, area.Position.Y), own * area.End, own * new Vector2(area.Position.X, area.End.Y)];
        foreach (Vector2[] shown in Geometry2D.IntersectPolygons(picture, room))
            on.DrawPolygon(shown, (Color[])[Colors.White], (Vector2[])[.. shown.Select(corner => (corner - tiledFrom) / size)], texture);
    }
}
