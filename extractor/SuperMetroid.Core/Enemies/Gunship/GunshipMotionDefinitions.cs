using static SuperMetroid.Core.DefinitionRun;
namespace SuperMetroid.Core.Enemies.Gunship;

/// <summary>Exact bounded motion policies for the Landing Site gunship.</summary>
internal static partial class GunshipMotionDefinitions
{
    /// <summary>How far above Samus the top hull sits while she rides in the gunship, in pixels.</summary>
    internal const int TopHullAboveSamus = 17;

    /// <summary>How far above the top hull the entrance pad sits, in pixels.</summary>
    internal const int PadAboveTopHull = 1;

    /// <summary>How far below Samus the bottom hull sits while she rides in the gunship, in pixels.</summary>
    internal const int BottomHullBelowSamus = 23;
}
