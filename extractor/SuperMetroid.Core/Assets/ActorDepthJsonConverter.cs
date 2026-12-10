namespace SuperMetroid.Core.Assets;

/// <summary>Reads and writes a <see cref="ActorDepth"/> in an extracted document by its written key (#2520).</summary>
internal sealed partial class ActorDepthJsonConverter() : WrittenKeyJsonConverter<ActorDepth>(ActorDepthKeys.Written);
