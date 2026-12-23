namespace SuperMetroid.Core.Rooms.LevelData;

/// <summary>Reads what the spike responses do with a spike's reaction (#1722).</summary>
public static partial class SpikeReactions
{
    /// <summary>What the grapple beam makes of a spike reaction.</summary>
    /// <param name="reaction">What the spike block's own data says it does when touched.</param>
    extension(SpikeReaction reaction)
    {
        /// <summary>Whether an enemy breaks a spike block with the reaction rather than meeting it as solid.</summary>
        public bool BreaksUnderEnemies => SpikeReactionDefinitions.EnemyBreakable.Contains(reaction);
    }
}
