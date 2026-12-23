using SuperMetroid.Core.Enemies.Crawlers;

namespace SuperMetroid.Core.Enemies.Yard;

/// <summary>
/// One of the eight authored surface directions used by a Yard (Maridia snail).
/// </summary>
/// <param name="CrawlingAnimation">The crawl along this surface, this way.</param>
/// <param name="BlockSide">The side of its block that a crawl begun on landing takes its signs from.</param>
/// <param name="HidingAnimation">The hide into its shell on this surface, facing this way.</param>
/// <param name="AirborneFacingDirection">The way its shell faces once it comes off the surface.</param>
/// <param name="OppositeDirection">The other way along the same surface.</param>
/// <param name="Crawl">The crawl that begins when it turns round into this direction; for two of the eight it is another direction's.</param>
internal readonly partial record struct YardDirectionDefinition(
    YardSegment CrawlingAnimation,
    CrawlerSurfaceOrientation BlockSide,
    YardSegment HidingAnimation,
    HorizontalDirection AirborneFacingDirection,
    YardDirection OppositeDirection,
    YardDirection Crawl);
