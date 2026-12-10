namespace SuperMetroid.Core.Frontend.Title;

/// <summary>Reads and writes a <see cref="TitleCard"/> in an extracted document by its written key.</summary>
internal sealed partial class TitleCardJsonConverter() : WrittenKeyJsonConverter<TitleCard>(TitleCardKeys.Written);
