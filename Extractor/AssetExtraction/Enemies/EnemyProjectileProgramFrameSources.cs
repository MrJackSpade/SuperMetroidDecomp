using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Where each extracted enemy-projectile program frame is stored (<see cref="EnemyProjectileProgramFrameDefinitions"/>).</summary>
internal static partial class EnemyProjectileProgramFrameSources
{
    /// <summary>The bank-$86 operand extracted program frame <paramref name="frame"/> is stored at.</summary>
    /// <param name="frame">The frame; one that no program frame shows throws.</param>
    /// <returns>The address within bank $86 of the word that points at the frame's bank-$8D spritemap.</returns>
    internal static ushort Operand(EnemyProjectileFrameId frame) =>
        EnemyProjectileProgramFrameDefinitions.Operands.ContainsKey(frame)
            ? EnemyProjectileProgramFrameDefinitions.Operands[frame]
            : throw new ArgumentOutOfRangeException(nameof(frame), frame, "No installed program frame shows this projectile frame.");
}
