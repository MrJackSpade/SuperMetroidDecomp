namespace SuperMetroid.Core.Enemies.Crawlers;

/// <summary>Chooses a crawler's animation for the surface it clings to.</summary>
internal static partial class CrawlerSurfaceAnimations
{
    /// <summary>The animation <paramref name="family"/> shows on the surface <paramref name="orientation"/> names.</summary>
    /// <param name="family">The set of animations the species shares.</param>
    /// <param name="orientation">The side of it the surface is on.</param>
    internal static CrawlerSegment AnimationFor(
        CrawlerAnimationFamily family,
        CrawlerSurfaceOrientation orientation) => ForOrientation(Family(family), orientation);

    /// <summary>One family's four surface animations.</summary>
    /// <param name="family">Looked up in <see cref="CrawlerAnimationDefinitions.Families"/>.</param>
    private static CrawlerAnimationDefinition Family(CrawlerAnimationFamily family) => CrawlerAnimationDefinitions.Families[family];

    /// <summary>Selects an animation by one of the four physical surface orientations.</summary>
    /// <param name="definition">The four animations to choose from.</param>
    /// <param name="orientation">The surface clung to; a value outside the four throws.</param>
    private static CrawlerSegment ForOrientation(CrawlerAnimationDefinition definition, CrawlerSurfaceOrientation orientation) =>
        orientation switch
        {
            CrawlerSurfaceOrientation.OnLeftWall => definition.OnLeftWall,
            CrawlerSurfaceOrientation.OnRightWall => definition.OnRightWall,
            CrawlerSurfaceOrientation.OnCeiling => definition.OnCeiling,
            CrawlerSurfaceOrientation.OnFloor => definition.OnFloor,
            _ => throw new InvalidDataException(
                $"Crawler surface orientation {orientation} is not one of the four surfaces."),
        };
}
