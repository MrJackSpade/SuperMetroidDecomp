namespace SuperMetroid.Core.Enemies.Reflec;

/// <summary>
/// The reactions of the Reflec's own (#5472) that its definition names where it shares none of the engine's: the reaction
/// that runs when Samus's weapons meet it.
/// </summary>
internal static partial class ReflecReactions
{
    /// <summary>
    /// The reaction of the Reflec's own to her shots and bombs ($A3:DC1C): a shot is turned another way by the way it faces, and
    /// one that flies along its face meets it as an ordinary shot does, which its table has none harm.
    /// </summary>
    internal static EnemyReaction Shot { get; } = EnemyReaction.OfSpecies("Reflec.Shot");
}
