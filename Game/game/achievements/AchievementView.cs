using Engine.Actors;
using Engine.Core;
using Game.Data;

namespace Game.Achievements;

/// <summary>What the achievements' rules read of a game as it is now: its progress, Samus's inventory, and its world (#5971).</summary>
/// <param name="Session">The session whose game it is.</param>
/// <param name="Samus">The Samus in play.</param>
/// <param name="Record">What is kept of the game beyond its save.</param>
/// <param name="World">The world's places and rooms the rules count.</param>
internal sealed record AchievementView(GameSession Session, Samus Samus, AchievementRecord Record, AchievementWorld World)
{
    /// <summary>What Samus carries.</summary>
    public Inventory Inventory => Samus.Inventory;

    /// <summary>Whether <paramref name="fact"/> is recorded in the game's progress.</summary>
    /// <param name="fact">The fact's name.</param>
    public bool Has(string fact) => Session.Progress.Has(fact);

    /// <summary>Whether <paramref name="boss"/> has been defeated.</summary>
    /// <param name="boss">The boss's name (<see cref="Bosses"/>).</param>
    public bool Defeated(string boss) => Session.Progress.Has(Bosses.Defeated(boss));

    /// <summary>Whether Samus collected <paramref name="equipment"/> in this game.</summary>
    /// <param name="equipment">The equipment's name (<see cref="Equipment"/>).</param>
    public bool Collected(string equipment) => Inventory.Collected(equipment);

    /// <summary>The most of <paramref name="amount"/> Samus can hold, as the ending counts it.</summary>
    /// <param name="amount">The amount's name (<see cref="Amounts"/>).</param>
    public int Capacity(string amount) => Inventory.Capacity(amount);

    /// <summary>How many Energy Tanks she has found.</summary>
    public int EnergyTanks => Capacity(Amounts.Energy) / Tank.Energy;

    /// <summary>How many Reserve Tanks she has found.</summary>
    public int ReserveTanks => Capacity(Amounts.ReserveEnergy) / Tank.Energy;

    /// <summary>How many of the hundred things to find she has found, as the ending counts them.</summary>
    public int ItemsFound => Data.ItemsFound.In(Inventory);

    /// <summary>Whether every item of <paramref name="area"/> has been taken.</summary>
    /// <param name="area">The area's name (<see cref="Areas"/>).</param>
    public bool TookAllIn(string area) => World.ItemPlacesIn(area).All(Session.Progress.Has);

    /// <summary>Whether a cell of any of <paramref name="rooms"/> has been explored.</summary>
    /// <param name="rooms">The rooms' scenes.</param>
    public bool ExploredAny(IEnumerable<string> rooms) => rooms.Any(room => World.CellsOf(room).Any(IsExplored));

    /// <summary>Whether every room of Zebes that can be marked on its map has had a cell of it explored.</summary>
    public bool VisitedEveryRoom => World.RoomsToVisit.All(room => World.CellsOf(room).Any(IsExplored));

    /// <summary>Whether the map cell <paramref name="cell"/> has been explored.</summary>
    /// <param name="cell">The cell: its area, its column and its row.</param>
    private bool IsExplored((string Area, int Column, int Row) cell) => Session.Progress.IsExplored(cell.Area, cell.Column, cell.Row);
}
