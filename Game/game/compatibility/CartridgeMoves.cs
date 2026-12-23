using Engine.Collision;

namespace Game.Compatibility;

/// <summary>
/// How the cartridge's enemies are tried against the room's blocks, which the game's definition gives the engine for
/// every enemy (<see cref="Engine.Core.GameDefinition.EnemyMoves"/>). An enemy that differs builds its own way on these.
/// </summary>
public static class CartridgeMoves
{
    /// <summary>
    /// A move: among the room's blocks, tried only where it ends, sloped ground a part of it where the enemy's middle
    /// is over it, and the enemy brought to rest against what stopped it.
    /// </summary>
    public static MoveOptions Enemy { get; } =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.ClimbUnderMiddle, RestsAgainstSlopes = true };

    /// <summary>A move across: as its other moves, and such sloped ground is no part of it.</summary>
    public static MoveOptions EnemyAcross { get; } = Enemy with { Slopes = SlopeTreatment.IgnoreMiddleHeld };
}
