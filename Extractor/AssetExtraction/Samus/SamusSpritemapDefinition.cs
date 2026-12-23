using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>One Samus spritemap composition: its editable parts, frontmost first, which the body sheets are composed from.</summary>
/// <param name="Parts">The sprites that make it up, each placed from the body's origin.</param>
public sealed partial record SamusSpritemapDefinition(SpritePart[] Parts);
