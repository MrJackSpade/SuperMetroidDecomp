using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Frontend.Pause;

/// <summary>
/// Names the equipment page's pictures (#1467) and says which a shown page places. Every picture is laid out from the
/// page's corner, and no picture shows a part another part shows: the base leaves out every part that changes, and each
/// part's picture covers its bounding rectangle with the template around the part itself.
/// </summary>
internal static partial class PauseEquipmentPictures
{
    /// <summary>The template without any label, the wireframe or the reserve display.</summary>
    internal const string BaseFrame = "Pause.Equipment.Base";

    /// <summary>The beam column under Hyper: every beam label blanked and Hyper's label shown over them.</summary>
    internal const string HyperBeamsFrame = "Pause.Equipment.Beams.Hyper";

    /// <summary>The template under the reserve labels and digits, shown while Samus has no reserve capacity.</summary>
    internal const string ReserveAbsentFrame = "Pause.Equipment.Reserve.Absent";

    /// <summary>The RESERVE TANK label.</summary>
    internal const string ReserveTankFrame = "Pause.Equipment.Reserve.Tank";

    /// <summary>The frame name of the whole of <paramref name="label"/> in <paramref name="state"/> (#1515).</summary>
    /// <param name="label">The label of an upgrade.</param>
    /// <param name="state">How the page shows it for whether the upgrade is held and switched on.</param>
    internal static string LabelFrame(PauseEquipmentLabelId label, PauseEquipmentLabelState state) =>
        $"Pause.Equipment.Label.{PauseEquipmentLabelIdKeys.Written.Of(label)}.{PauseEquipmentLabelStateKeys.Written.Of(state)}";

    /// <summary>The frame name of wireframe <paramref name="wireframe"/>.</summary>
    /// <param name="wireframe">The suit and the boots Samus's outline is drawn in.</param>
    internal static string WireframeFrame(PauseWireframe wireframe) => $"Pause.Equipment.Wireframe.{PauseWireframeKeys.Of(wireframe)}";

    /// <summary>The frame name of the MODE label as written for <paramref name="mode"/>.</summary>
    /// <param name="mode">AUTO or MANUAL, which the label's picture spells out.</param>
    internal static string ReserveModeFrame(ReserveTankMode mode) => $"Pause.Equipment.Reserve.Mode.{ReserveTankModeKeys.Written.Of(mode)}";

    /// <summary>The frame name of decimal <paramref name="digit"/> in supply digit place <paramref name="place"/>, hundreds first.</summary>
    /// <param name="place">From 0, the hundreds; each place has pictures of its own.</param>
    /// <param name="digit">0 through 9; not checked.</param>
    internal static string ReserveDigitFrame(int place, int digit) => $"Pause.Equipment.Reserve.Digit{place}.{digit}";

    /// <summary>The frame name of the reserve arrow's pictures coloured <paramref name="arrow"/>.</summary>
    /// <param name="arrow">How the arrow is to look, by whose written name the frame's ends.</param>
    internal static string ReserveArrowFrame(ShownReserveArrow arrow) => $"Pause.Equipment.Reserve.Arrow.{ShownReserveArrowKeys.Written.Of(arrow)}";
}
