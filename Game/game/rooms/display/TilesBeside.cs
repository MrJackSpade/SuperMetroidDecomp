using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Rooms.Display;

/// <summary>
/// What lies beside a room past its edges, shown on a display wider than the camera's view: another room's look, its
/// backdrop and then its tiles, drawn where that room lies beside this one, within the areas it shows. For a room the
/// cartridge draws as running through others, narrower than the display, whose sides would otherwise be black: The
/// Toilet, a tube through the rooms of Maridia, shows the rock of the rooms it passes on either side (#5345). It reads
/// the other room's layout and set of graphics, and draws its tiles as they lie in it, still, whatever that room's state
/// in play. Presentation alone: nothing of play reads it.
/// </summary>
/// <remarks>
/// Where the other room lies (<see cref="LiesAt"/>) and the areas shown (<see cref="Shows"/>) are given in this room's own
/// pixels; it stands at the room's corner. It lies under the room's liquid, its overlays and its fog, as what lies past the
/// room's edges does (<see cref="RoomDepth.NotThere"/>), so the room's water lies over it as over the room.
/// </remarks>
[ModOverridable]
public partial class TilesBeside : RoomObject
{
    /// <summary>The other room's layout, whose tiles it draws.</summary>
    [Export]
    public virtual string LayoutFile { get; set; } = "";

    /// <summary>Where the other room's top-left corner lies, in this room's pixels.</summary>
    [Export]
    public virtual Vector2I LiesAt { get; set; }

    /// <summary>
    /// The other room's backdrop, in its set of graphics (<c>{graphics}</c> in its path), laid again and again from the
    /// other room's corner behind its tiles; empty for none.
    /// </summary>
    [Export]
    public virtual string Backdrop { get; set; } = "";

    /// <summary>The areas it shows the other room within, each a rectangle in this room's pixels.</summary>
    [Export]
    public virtual Godot.Collections.Array<Rect2I> Shows { get; set; } = [];

    /// <summary>The other room's layout, read as this one is entered; null before.</summary>
    private TerrainLayout? _layout;

    /// <summary>The other room's tiles' pictures, in its own set of graphics, packed as they are first drawn; null before the room is entered.</summary>
    private TileAtlas? _atlas;

    /// <summary>The picture behind the other room's tiles; null for none.</summary>
    private Texture2D? _backdrop;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        if (LayoutFile.Length == 0)
            throw new InvalidOperationException($"{Name} names no layout of the room it shows beside.");
        ZAsRelative = false;
        ZIndex = RoomDepth.NotThere;
        LightMask = 0;
        _layout = TerrainLayout.Read(Room.Content, LayoutFile);
        ContentLibrary drawn = Room.Content.DrawnWith(_layout.Graphics);
        _atlas = new TileAtlas(drawn, _layout.TileSize);
        _backdrop = Backdrop.Length > 0 ? drawn.LoadTexture(Backdrop) : null;
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_layout is not { } layout || _atlas is not { } atlas)
            return;
        foreach (Rect2I shown in Shows)
        {
            if (_backdrop is { } backdrop)
                DrawBackdrop(backdrop, shown);
            DrawTiles(layout, atlas, shown);
        }
    }

    /// <summary>Lays the other room's backdrop again and again from its corner, within <paramref name="shown"/>.</summary>
    /// <param name="backdrop">The picture, laid whole each time but where it is cut at the area's edge.</param>
    /// <param name="shown">One of the areas shown, in this room's pixels; what of it lies past the other room is left as it is.</param>
    protected virtual void DrawBackdrop(Texture2D backdrop, Rect2I shown)
    {
        var size = (Vector2I)backdrop.GetSize();
        var room = new Rect2I(LiesAt, new Vector2I(_layout!.Columns, _layout.Rows) * _layout.TileSize);
        Rect2I area = shown.Intersection(room);
        if (!area.HasArea())
            return;
        for (int top = LiesAt.Y + Mathf.FloorToInt((float)(area.Position.Y - LiesAt.Y) / size.Y) * size.Y; top < area.End.Y; top += size.Y)
        {
            for (int left = LiesAt.X + Mathf.FloorToInt((float)(area.Position.X - LiesAt.X) / size.X) * size.X; left < area.End.X; left += size.X)
            {
                Rect2I part = new Rect2I(left, top, size.X, size.Y).Intersection(area);
                if (part.HasArea())
                    DrawTextureRectRegion(backdrop, part, new Rect2(part.Position - new Vector2I(left, top), part.Size));
            }
        }
    }

    /// <summary>Draws the other room's tiles that lie within <paramref name="shown"/>, each where it lies, cut to it.</summary>
    /// <param name="layout">The other room's tiles, each drawn by its own picture and never as its room's play has it.</param>
    /// <param name="atlas">Where those pictures are drawn from.</param>
    /// <param name="shown">One of the areas shown, in this room's pixels.</param>
    protected virtual void DrawTiles(TerrainLayout layout, TileAtlas atlas, Rect2I shown)
    {
        int size = layout.TileSize;
        int firstRow = Math.Max(0, Mathf.FloorToInt((float)(shown.Position.Y - LiesAt.Y) / size));
        int lastRow = Math.Min(layout.Rows - 1, Mathf.FloorToInt((float)(shown.End.Y - 1 - LiesAt.Y) / size));
        int firstColumn = Math.Max(0, Mathf.FloorToInt((float)(shown.Position.X - LiesAt.X) / size));
        int lastColumn = Math.Min(layout.Columns - 1, Mathf.FloorToInt((float)(shown.End.X - 1 - LiesAt.X) / size));
        for (int row = firstRow; row <= lastRow; row++)
        {
            for (int column = firstColumn; column <= lastColumn; column++)
            {
                string picture = layout.Tiles[row][column].Picture;
                if (picture.Length == 0)
                    continue;
                var cell = new Rect2I(LiesAt.X + column * size, LiesAt.Y + row * size, size, size);
                Rect2I part = cell.Intersection(shown);
                if (!part.HasArea())
                    continue;
                (Texture2D page, Rect2 region) = atlas.Get(picture);
                DrawTextureRectRegion(page, part, new Rect2(region.Position + (part.Position - cell.Position), part.Size));
            }
        }
    }
}
