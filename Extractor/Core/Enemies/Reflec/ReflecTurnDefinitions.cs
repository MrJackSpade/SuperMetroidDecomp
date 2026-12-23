namespace SuperMetroid.Core.Enemies.Reflec;

/// <summary>What a Reflec does as a shot meets it, besides turning it (#5472).</summary>
internal static partial class ReflecTurnDefinitions
{
    /// <summary>How many updates it cannot be hit for after a shot or a bomb has met it, turned or not ($A3:DC24).</summary>
    internal const int UnhittableUpdates = 10;
}
