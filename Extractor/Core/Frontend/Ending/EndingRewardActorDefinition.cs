namespace SuperMetroid.Core.Frontend.Ending;

/// <summary>One ending reward actor's definition: where it starts, and its animation.</summary>
/// <param name="Start">Where this part of Samus appears, shared by the idle actor that shows the same part.</param>
/// <param name="Animation">What the part plays from its spawn.</param>
internal readonly partial record struct EndingRewardActorDefinition(
    EndingRewardStart Start,
    EndingRewardAnimation Animation);
