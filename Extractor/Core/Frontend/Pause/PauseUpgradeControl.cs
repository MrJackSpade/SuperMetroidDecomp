using SuperMetroid.Core.Frontend.Pause.Artwork;

namespace SuperMetroid.Core.Frontend.Pause;

/// <summary>
/// An upgrade's control on the equipment page (#1772): the upgrade A toggles while the cursor rests on it, and the label
/// the page shows in that upgrade's state.
/// </summary>
public sealed partial class PauseUpgradeControl : PauseEquipmentControl
{
    /// <summary>Names the control of <paramref name="upgrade"/> in <paramref name="category"/>, shown by <paramref name="label"/>.</summary>
    /// <param name="category">The beam, suit or boot column.</param>
    /// <param name="anchor">The name the extracted selector document gives the control's place.</param>
    /// <param name="upgrade">What pressing A on it switches on or off.</param>
    /// <param name="label">The label the page shows for the upgrade.</param>
    internal PauseUpgradeControl(PauseEquipmentCategory category, string anchor, PauseUpgrade upgrade, PauseEquipmentLabelId label)
        : base(category, anchor)
    {
        Upgrade = upgrade;
        Label = label;
    }

    /// <summary>The upgrade the control tests and toggles.</summary>
    public PauseUpgrade Upgrade { get; }

    /// <summary>The label the page shows for the upgrade.</summary>
    public PauseEquipmentLabelId Label { get; }
}
