namespace Game;

/// <summary>A player whose reserves are poured into their energy by hand, as the pause screen has them do.</summary>
public interface IPoursReserves
{
    /// <summary>Pours up to <paramref name="most"/> of the reserves into the energy, one update's worth.</summary>
    /// <param name="most">The most poured on one update.</param>
    /// <returns>Whether something was poured with more to follow, or the pouring is over.</returns>
    ReservePour PourReserves(int most);
}
