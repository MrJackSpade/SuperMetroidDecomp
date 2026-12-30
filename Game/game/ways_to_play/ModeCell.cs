using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>A cell of a map, as a column and a row.</summary>
/// <param name="X">Its column.</param>
/// <param name="Y">Its row.</param>
[ModRecord("cell")]
public sealed record ModeCell(int X, int Y)
{
    /// <summary>The cell <paramref name="cell"/> is.</summary>
    /// <param name="cell">A column and a row, as the game holds a cell.</param>
    public static ModeCell Of(Vector2I cell) => new(cell.X, cell.Y);

    /// <summary>It as the game holds a cell.</summary>
    public Vector2I ToCell() => new(X, Y);
}
