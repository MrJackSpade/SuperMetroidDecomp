namespace SuperMetroid.Core.Enemies.Stoke;

/// <summary>
/// Stoke's walking and spitting animations: each facing's entry cue, which plays once, the walk it then loops, and the
/// attack, which goes back to walking by itself. Their steps are <see cref="StokeAnimations"/>.
/// </summary>
internal enum StokeSegment
{
    /// <summary>The walk left's entry: the cue that sets it walking left.</summary>
    WalkingLeft,
    /// <summary>The walk left's four poses, looped.</summary>
    SteppingLeft,
    /// <summary>Standing still facing left, then rearing up as it spits a fireball left.</summary>
    AttackingLeft,
    /// <summary>The walk right's entry: the cue that sets it walking right.</summary>
    WalkingRight,
    /// <summary>The walk right's four poses, looped.</summary>
    SteppingRight,
    /// <summary>Standing still facing right, then rearing up as it spits a fireball right.</summary>
    AttackingRight,
}
