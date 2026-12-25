using Engine.Actors;
using Engine.Collision;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;

namespace Game;

/// <summary>How a bomb and a power bomb alike throw Samus.</summary>
internal static class BallThrow
{
    /// <summary>
    /// Throws the morph ball of the Samus who laid <paramref name="bomb"/> if this is the update for it: the bomb has
    /// <paramref name="fuseLeft"/> updates of its fuse left, and that is the count at which her bombs throw her, and
    /// she lies against it.
    /// </summary>
    /// <param name="bomb">The bomb, or another projectile laid as one; one that is not Samus's throws nobody.</param>
    /// <param name="fuseLeft">How many updates its fuse has left once this one is over.</param>
    internal static void By(Projectile bomb, int fuseLeft)
    {
        // An instant bomb does not throw her ($A0:F800).
        if (bomb.Launcher is Samus samus && fuseLeft == samus.Values.BombJumpFuseLeft && bomb.Area.Overlaps(samus.BodyRect)
            && !samus.Decides(Decisions.InstantBomb))
            samus.BombJump(bomb.Position);
    }
}
