using Engine.Actors;
using Game.Data;

namespace Game;

/// <content>Her reserves poured into her energy by hand, as the pause screen has her do.</content>
public partial class Samus : IPoursReserves
{
    /// <summary>
    /// Pours up to <paramref name="most"/> of her reserves into her energy, one update's worth of the pouring she is
    /// made to do by hand. As the cartridge has it, the pouring that fills her or runs them out leaves them empty, and
    /// what they lacked of a whole pouring comes back off her energy. Where her reserves keep the rest
    /// (<see cref="Decisions.ReservesKeepTheRest"/>), she is given no more than she needs and they keep what is left,
    /// and the pouring is over on the first update that gives her nothing.
    /// </summary>
    /// <param name="most">The most poured on one update.</param>
    /// <returns>Whether something was poured with more to follow, or the pouring is over.</returns>
    public virtual ReservePour PourReserves(int most)
    {
        Inventory inventory = Inventory;
        if (Decides(Decisions.ReservesKeepTheRest))
        {
            int given = Math.Min(most, Math.Min(
                inventory.Capacity(Inventory.Energy) - inventory.Amount(Inventory.Energy),
                inventory.Amount(Amounts.ReserveEnergy)));
            if (given <= 0)
                return ReservePour.Over;
            inventory.Restore(Inventory.Energy, inventory.Amount(Inventory.Energy) + given);
            inventory.Restore(Amounts.ReserveEnergy, inventory.Amount(Amounts.ReserveEnergy) - given);
            return ReservePour.Poured;
        }

        int energy = inventory.Amount(Inventory.Energy) + most, full = inventory.Capacity(Inventory.Energy);
        if (energy < full)
        {
            // Her reserves may fall short of a whole pouring; what they lack comes back off her energy.
            int reserves = inventory.Amount(Amounts.ReserveEnergy) - most;
            if (reserves > 0)
            {
                inventory.Restore(Inventory.Energy, energy);
                inventory.Restore(Amounts.ReserveEnergy, reserves);
                return ReservePour.Poured;
            }

            energy += reserves;
        }

        inventory.Restore(Inventory.Energy, Math.Min(energy, full));
        inventory.Restore(Amounts.ReserveEnergy, 0);
        return ReservePour.Over;
    }
}
