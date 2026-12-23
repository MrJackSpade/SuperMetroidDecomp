namespace SuperMetroid.Core.Enemies.Artwork;

/// <summary>
/// The extracted pre-coloured enemy sheets (#1392, #1599): one sheet per variant of an enemy, with the frames its
/// behaviour shows, coloured in the variant's colours. Identical sheets are extracted once; the manifest names each
/// variant's sheet and the variant each population places each of its enemies in.
/// </summary>
public static partial class EnemySheetDefinitions
{
    /// <summary>The spawned-object sheet frame showing a frame an encounter draws itself (#1392).</summary>
    /// <param name="frame">The frame, whose key is written after <c>Encounter.</c></param>
    public static string EncounterFrameName(EnemyFrameId frame) => $"Encounter.{EnemyFrameSheetKeys.Of(frame)}";

    /// <summary>The sheet frame showing an enemy frame whole: its written key (<see cref="EnemyFrameSheetKeys"/>), never its identity's name.</summary>
    /// <param name="frame">A frame of the enemy the sheet belongs to; one that was not extracted throws.</param>
    public static string FrameName(EnemyFrameId frame) => EnemyFrameSheetKeys.Of(frame);

    /// <summary>The spawned-object sheet frame showing an enemy projectile frame: its written key (<see cref="Projectiles.EnemyProjectileFrameSheetKeys"/>), never its identity's name.</summary>
    /// <param name="frame">The projectile's frame, whose key is written after <c>Projectile.</c></param>
    internal static string ProjectileFrameName(Projectiles.EnemyProjectileFrameId frame) => $"Projectile.{Projectiles.EnemyProjectileFrameSheetKeys.Of(frame)}";

    /// <summary>The spawned-object sheet frame showing a room effect-actor frame by the enemy frame it shows (#2004).</summary>
    /// <param name="frame">The enemy frame the actor shows, whose key is written after <c>EffectActor.</c></param>
    internal static string EffectActorFrameName(EnemyFrameId frame) => $"EffectActor.{EnemyFrameSheetKeys.Of(frame)}";
}
