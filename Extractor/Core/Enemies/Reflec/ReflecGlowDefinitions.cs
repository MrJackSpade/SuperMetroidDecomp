using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Enemies.Reflec;

/// <summary>The glow every Reflec of a room shows alike (#5472): its steps, how long each lasts, and the shade each shows.</summary>
internal static partial class ReflecGlowDefinitions
{
    /// <summary>The updates each step of the glow holds for ($A3:DB1A).</summary>
    internal const int StepUpdates = 16;

    /// <summary>
    /// The level each step shows, in order, over and over. The cartridge's fault, kept: it holds ten steps, which end in red
    /// and crimson, and counts eight ($A3:DB45), so the glow jumps from orange back to crimson.
    /// </summary>
    internal static IReadOnlyList<ReflecGlowLevel> Cycle { get; } =
    [
        ReflecGlowLevel.Crimson, ReflecGlowLevel.Red, ReflecGlowLevel.Orange, ReflecGlowLevel.Amber,
        ReflecGlowLevel.Yellow, ReflecGlowLevel.Yellow, ReflecGlowLevel.Amber, ReflecGlowLevel.Orange,
    ];

    /// <summary>The written name of each level's shade, written out so renaming a level never changes a name on disk.</summary>
    private static readonly IdentityTable<ReflecGlowLevel, string> Keys = new(new Dictionary<ReflecGlowLevel, string>
    {
        [ReflecGlowLevel.Crimson] = "reflec-glow-Crimson",
        [ReflecGlowLevel.Red] = "reflec-glow-Red",
        [ReflecGlowLevel.Orange] = "reflec-glow-Orange",
        [ReflecGlowLevel.Amber] = "reflec-glow-Amber",
        [ReflecGlowLevel.Yellow] = "reflec-glow-Yellow",
    });

    /// <summary>The shade <paramref name="level"/> is shown in.</summary>
    /// <param name="level">Any of them.</param>
    internal static PictureShade Shade(ReflecGlowLevel level) => new(Keys[level], 0);
}
