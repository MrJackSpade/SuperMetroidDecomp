namespace SuperMetroid.Core.Enemies.BossBodies;

/// <summary>Reads and writes a <see cref="BossBodyDepth"/> in an extracted document by its written key (#2520).</summary>
internal sealed partial class BossBodyDepthJsonConverter() : WrittenKeyJsonConverter<BossBodyDepth>(BossBodyDepthKeys.Written);
