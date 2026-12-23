namespace SuperMetroid.Core.Enemies.Stoke;

/// <summary>The random roll that starts a Stoke's attack.</summary>
internal static partial class StokeAttackDefinitions
{
    /// <summary>
    /// The random field a walking Stoke's attack roll starts from. The roll adds the enemy's update count, so the updates
    /// it attacks on move on as the count advances.
    /// </summary>
    internal static readonly RandomSampleField AttackRoll = RandomSampleField.OneOf(256);

    /// <summary>
    /// The chance a walking Stoke stops to spit on an update: the lowest two of the 256 values its
    /// <see cref="AttackRoll"/> reaches once advanced by the enemy's frame counter, two updates in 256 ($A2:8AA7).
    /// </summary>
    internal static readonly RandomChance Attacks = RandomChance.Lowest(2, AttackRoll);
}
