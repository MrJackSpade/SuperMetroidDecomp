using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus;

namespace SuperMetroid.Core.Frontend.Pause;

/// <summary>
/// The upgrade one pause-menu equipment control stands for (#1323): a beam of the beam column
/// (<see cref="BeamPauseUpgrade"/>) or an item of the suit and boot columns (<see cref="ItemPauseUpgrade"/>).
/// </summary>
public abstract partial record PauseUpgrade
{
    /// <summary>Only the beam and item upgrades derive from it.</summary>
    private protected PauseUpgrade()
    {
    }

    /// <summary>Whether the upgrade is among <paramref name="beams"/> or <paramref name="items"/>.</summary>
    /// <param name="beams">The beams held, or those switched on; an item does not read them.</param>
    /// <param name="items">The items held, or those switched on; a beam does not read them.</param>
    public abstract bool IsIn(SamusBeamFlags beams, SamusEquipmentFlags items);

    /// <summary><paramref name="beams"/> with the upgrade added when it is a beam.</summary>
    /// <param name="beams">The beams to add to, returned unchanged when the upgrade is an item.</param>
    public abstract SamusBeamFlags AddedTo(SamusBeamFlags beams);

    /// <summary><paramref name="items"/> with the upgrade added when it is an item.</summary>
    /// <param name="items">The items to add to, returned unchanged when the upgrade is a beam.</param>
    public abstract SamusEquipmentFlags AddedTo(SamusEquipmentFlags items);
}
