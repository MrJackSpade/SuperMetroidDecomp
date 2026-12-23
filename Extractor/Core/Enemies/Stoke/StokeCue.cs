namespace SuperMetroid.Core.Enemies.Stoke;

/// <summary>One cue of Stoke's animations.</summary>
/// <param name="Kind">What the cue does.</param>
/// <param name="Direction">The way it then walks, or the way it spits.</param>
internal readonly partial record struct StokeCue(StokeCueKind Kind, HorizontalDirection Direction);
