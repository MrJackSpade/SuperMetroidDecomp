namespace SuperMetroid.Core.Enemies.Bang;

/// <summary>
/// The reactions of the Bang's own (#5472) that its definition names where it shares none of the engine's: the reaction
/// that runs when Samus's weapons meet it.
/// </summary>
internal static partial class BangReactions
{
    /// <summary>
    /// The reaction of the Bang's own to her shots and bombs ($A3:BEFD): each is spent on it whatever its table says, takes
    /// nothing of its health, and sets it growing.
    /// </summary>
    internal static EnemyReaction Shot { get; } = EnemyReaction.OfSpecies("Bang.Shot");
}
