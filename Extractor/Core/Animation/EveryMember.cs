namespace SuperMetroid.Core.Animation;

/// <summary>The segments an animation of an enum identity must hold: every member of the enum.</summary>
internal static class EveryMember
{
    /// <summary>Every member of <typeparamref name="TSegment"/>, named so where the segments are made, as the compiler knows it is an enum.</summary>
    /// <typeparam name="TSegment">The segment identity.</typeparam>
    internal static IReadOnlySet<TSegment> Of<TSegment>()
        where TSegment : struct, Enum => Enum.GetValues<TSegment>().ToHashSet();
}
