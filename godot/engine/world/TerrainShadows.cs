using Godot;

namespace Engine.World;

/// <summary>
/// The shadows a room's solid terrain casts (the experiment of #3999): an occluder over every solid tile on the
/// terrain's surface, one beside a tile that is not solid. Each casts only from its far edges as a light sees it, so
/// the surface a light falls on is lit a tile deep and every block on it throws its own shadow behind it; the shell of
/// surface tiles keeps all light from the solid ground within. Its terrain makes it and builds it again as its tiles
/// change. Presentation alone: nothing of play reads it.
/// </summary>
public partial class TerrainShadows : Node2D
{
    /// <summary>The terrain whose solid tiles cast the shadows.</summary>
    internal Terrain? Of { get; set; }

    /// <summary>Builds the occluders again from the tiles as they are now.</summary>
    public void Rebuild()
    {
        Terrain tiles = Of ?? throw new InvalidOperationException("The terrain's shadows have no terrain.");
        foreach (Node old in GetChildren())
        {
            RemoveChild(old);
            old.QueueFree();
        }

        int size = tiles.TileSize;
        for (int row = 0; row < tiles.Rows; row++)
        {
            for (int column = 0; column < tiles.Columns; column++)
            {
                if (tiles.CastsShadow(row, column) && OnSurface(tiles, row, column))
                    Cast(column * size, row * size, size);
            }
        }
    }

    /// <summary>Whether a solid tile has a tile beside it that is not solid; past the room's edges counts as solid.</summary>
    private static bool OnSurface(Terrain tiles, int row, int column)
    {
        bool Open(int r, int c) => r >= 0 && c >= 0 && r < tiles.Rows && c < tiles.Columns && !tiles.CastsShadow(r, c);
        return Open(row - 1, column) || Open(row + 1, column) || Open(row, column - 1) || Open(row, column + 1);
    }

    private void Cast(int left, int top, int size) => AddChild(new LightOccluder2D
    {
        Occluder = new OccluderPolygon2D
        {
            Polygon = [new(left, top), new(left + size, top), new(left + size, top + size), new(left, top + size)],
            CullMode = OccluderPolygon2D.CullModeEnum.CounterClockwise,
        },
    });
}
