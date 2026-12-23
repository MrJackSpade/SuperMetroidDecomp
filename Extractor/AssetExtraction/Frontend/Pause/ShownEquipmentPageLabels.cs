using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Frontend.Pause.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Finding how one label shows on an equipment page the extractor lays out (#1467, #1515).</summary>
internal static partial class ShownEquipmentPageLabels
{
    /// <summary>Reading one ordinary item label.</summary>
    /// <param name="page">What an equipment page shows.</param>
    extension(ShownEquipmentPage page)
    {
        /// <summary>How <paramref name="label"/> shows.</summary>
        /// <param name="label">An upgrade's label, not Hyper's.</param>
        /// <exception cref="ArgumentOutOfRangeException">The label is not an ordinary item label.</exception>
        internal ShownEquipmentLabel Label(PauseEquipmentLabelId label)
        {
            foreach (ShownEquipmentLabel shown in page.Labels)
            {
                if (shown.Label == label)
                    return shown;
            }
            throw new ArgumentOutOfRangeException(nameof(label), label, "The equipment page shows no such ordinary label.");
        }
    }
}
