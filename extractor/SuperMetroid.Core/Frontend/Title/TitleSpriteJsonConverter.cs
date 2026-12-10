namespace SuperMetroid.Core.Frontend.Title;

/// <summary>Reads and writes a <see cref="TitleSprite"/> in an extracted document by its written key (#2520).</summary>
internal sealed partial class TitleSpriteJsonConverter() : WrittenKeyJsonConverter<TitleSprite>(TitleSpriteKeys.Written);
