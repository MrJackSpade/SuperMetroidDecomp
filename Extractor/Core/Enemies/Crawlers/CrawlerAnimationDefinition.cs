namespace SuperMetroid.Core.Enemies.Crawlers;

/// <summary>Four surface-oriented animations for one crawler family or species.</summary>
/// <param name="OnLeftWall">Played while it clings to a wall on its left.</param>
/// <param name="OnRightWall">Played while it clings to a wall on its right.</param>
/// <param name="OnCeiling">Played while it hangs from a ceiling.</param>
/// <param name="OnFloor">Played while it walks a floor; a Viola plays the same one on all four surfaces.</param>
internal readonly partial record struct CrawlerAnimationDefinition(
    CrawlerSegment OnLeftWall,
    CrawlerSegment OnRightWall,
    CrawlerSegment OnCeiling,
    CrawlerSegment OnFloor);
