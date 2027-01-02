using Game.Data;
using static Game.Achievements.AchievementEvents;

namespace Game.Achievements;

/// <summary>The rules read from the game's state, the bosses' defeats as they happen, and the ending.</summary>
public sealed partial class AchievementTracker
{
    /// <summary>The five beams.</summary>
    private static readonly string[] Beams = [Equipment.ChargeBeam, Equipment.IceBeam, Equipment.WaveBeam, Equipment.Spazer, Equipment.PlasmaBeam];

    /// <summary>The five upgrades of movement All-Terrain asks for.</summary>
    private static readonly string[] Movement = [Equipment.HiJumpBoots, Equipment.SpeedBooster, Equipment.SpaceJump, Equipment.SpringBall, Equipment.ScrewAttack];

    /// <summary>The four rooms of Tourian's Metroids, each recorded cleared.</summary>
    private static readonly string[] MetroidRooms =
    [
        StoryEvents.FirstMetroidHallCleared, StoryEvents.FirstMetroidShaftCleared,
        StoryEvents.SecondMetroidHallCleared, StoryEvents.SecondMetroidShaftCleared,
    ];

    /// <summary>The bosses of Reverse Order, in the order it asks for them.</summary>
    private static readonly string[] ReverseOrder = [Bosses.Ridley, Bosses.Draygon, Bosses.Phantoon, Bosses.Kraid];

    /// <summary>The rules that hold of the game as it is, each an event and when it holds.</summary>
    private static readonly (string Event, Func<AchievementView, bool> Holds)[] StateRules =
    [
        (CeresEscaped, view => view.Has(StoryEvents.CeresSelfDestructStarted)
            && AchievementWorld.ZebesAreas.Contains(view.Session.RoomInPlay?.Place.Area ?? "")),
        (MorphBallFound, view => view.Collected(Equipment.MorphBall)),
        (BombTorizoDefeated, view => view.Defeated(Bosses.BombTorizo)),
        (SporeSpawnDefeated, view => view.Defeated(Bosses.SporeSpawn)),
        (KraidDefeated, view => view.Defeated(Bosses.Kraid)),
        (PhantoonDefeated, view => view.Defeated(Bosses.Phantoon)),
        (DraygonDefeated, view => view.Defeated(Bosses.Draygon)),
        (RidleyDefeated, view => view.Defeated(Bosses.Ridley)),
        (TourianOpened, view => view.Has(StoryEvents.TourianUnlocked)),
        (TourianMetroidsCleared, view => MetroidRooms.All(view.Has)),
        (MotherBrainDefeated, view => view.Defeated(Bosses.MotherBrain)),
        (HiJumpBootsFound, view => view.Collected(Equipment.HiJumpBoots)),
        (SpeedBoosterFound, view => view.Collected(Equipment.SpeedBooster)),
        (GrappleBeamFound, view => view.Collected(Equipment.GrappleBeam)),
        (IceBeamFound, view => view.Collected(Equipment.IceBeam)),
        (WaveBeamFound, view => view.Collected(Equipment.WaveBeam)),
        (XrayScopeFound, view => view.Collected(Equipment.XrayScope)),
        (GravitySuitFound, view => view.Collected(Equipment.GravitySuit)),
        (AllBeams, view => Beams.All(view.Collected)),
        (AllMovement, view => Movement.All(view.Collected)),
        (AllUpgrades, view => ItemsFound.Upgrades.All(view.Collected)),
        (CrocomireDefeated, view => view.Defeated(Bosses.Crocomire)),
        (BotwoonDefeated, view => view.Defeated(Bosses.Botwoon)),
        (GoldenTorizoDefeated, view => view.Defeated(Bosses.GoldenTorizo)),
        (ShaktoolFollowed, view => view.Has(StoryEvents.ShaktoolClearedPath)),
        (AnimalsFreed, view => view.Has(StoryEvents.AnimalsEscaped)),
        (AcidDrained, view => view.Has(StoryEvents.LowerNorfairAcidLowered)),
        (CrateriaItems, view => view.TookAllIn(Areas.Crateria)),
        (BrinstarItems, view => view.TookAllIn(Areas.Brinstar)),
        (NorfairItems, view => view.TookAllIn(Areas.Norfair)),
        (WreckedShipItems, view => view.TookAllIn(Areas.WreckedShip)),
        (MaridiaItems, view => view.TookAllIn(Areas.Maridia)),
        (Items25, view => view.ItemsFound >= 25),
        (Items50, view => view.ItemsFound >= 50),
        (Items75, view => view.ItemsFound >= 75),
        (Items100, view => view.ItemsFound >= 100),
        (MissilesFull, view => view.Capacity(Amounts.Missiles) >= 230),
        (SuperMissilesFull, view => view.Capacity(Amounts.SuperMissiles) >= 50),
        (PowerBombsFull, view => view.Capacity(Amounts.PowerBombs) >= 50),
        (EnergyTanksAll, view => view.EnergyTanks >= 14),
        (ReserveTanksAll, view => view.ReserveTanks >= 4),
        (EveryRoom, view => view.VisitedEveryRoom),
        (PowerBombsBeforeKraidsLair, view => view.Capacity(Amounts.PowerBombs) > 0 && !view.ExploredAny(ZebesPlaces.KraidsLair)),
        (SuperMissilesBeforeSporeSpawn, view => view.Capacity(Amounts.SuperMissiles) > 0 && !view.Defeated(Bosses.SporeSpawn)),
        (MotherBrainWithoutSporeSpawn, view => view.Defeated(Bosses.MotherBrain) && !view.Defeated(Bosses.SporeSpawn)),
        (SpeedBoosterBeforeVaria, view => view.Collected(Equipment.SpeedBooster) && !view.Collected(Equipment.VariaSuit)),
        (PhantoonBeforeKraid, view => view.Defeated(Bosses.Phantoon) && !view.Defeated(Bosses.Kraid)),
        (RidleyBeforeDraygon, view => view.Defeated(Bosses.Ridley) && !view.Defeated(Bosses.Draygon)),
        (ScrewAttackBeforeSpaceJump, view => view.Collected(Equipment.ScrewAttack) && !view.Collected(Equipment.SpaceJump)),
        (BotwoonWithoutGravity, view => view.Defeated(Bosses.Botwoon) && !view.Collected(Equipment.GravitySuit)),
        (DraygonWithoutGravity, view => view.Defeated(Bosses.Draygon) && !view.Collected(Equipment.GravitySuit)),
        (RidleyWithoutGravity, view => view.Defeated(Bosses.Ridley) && !view.Collected(Equipment.GravitySuit)),
        (LowerNorfairWithoutGravity, view => view.ExploredAny(ZebesPlaces.LowerNorfair) && !view.Collected(Equipment.GravitySuit)),
        (MetroidsWithoutIce, view => MetroidRooms.All(view.Has) && !view.Collected(Equipment.IceBeam)),
        (GlassTubeBroken, view => view.Has(StoryEvents.MaridiaTubeBroken)),
        (MotherBrainWithoutCharge, view => view.Defeated(Bosses.MotherBrain) && !view.Collected(Equipment.ChargeBeam)),
        (EverySpecies, view => ZebesPlaces.Species.IsSubsetOf(view.Record.SpeciesKilled)),
    ];

    /// <summary>The bosses whose defeat is watched for as it happens, for the order of them and what holds at the moment.</summary>
    private static readonly string[] DefeatsWatched = [Bosses.Ridley, Bosses.Draygon, Bosses.Phantoon, Bosses.Kraid, Bosses.MotherBrain];

    /// <summary>The watched bosses seen defeated so far in this reading of the game.</summary>
    private readonly HashSet<string> _seenDefeated = new(StringComparer.Ordinal);

    /// <summary>Fires each rule that holds; as had before, where the game is read as it was loaded.</summary>
    /// <param name="view">The game as it is.</param>
    /// <param name="asLoaded">Whether it is read as it was loaded or begun.</param>
    private void StepRules(AchievementView view, bool asLoaded)
    {
        foreach ((string name, Func<AchievementView, bool> holds) in StateRules)
        {
            if (!_fired.Contains(name) && holds(view))
                Fire(name, earlier: asLoaded);
        }
    }

    /// <summary>
    /// Keeps the order the four bosses of Reverse Order are defeated in, as each is seen defeated in play, and fires what
    /// holds at the moment Kraid or Mother Brain is.
    /// </summary>
    /// <param name="view">The game as it is.</param>
    /// <param name="asLoaded">Whether it is read as it was loaded or begun: what it holds then was not seen happen.</param>
    private void StepDefeats(AchievementView view, bool asLoaded)
    {
        if (asLoaded)
            _seenDefeated.Clear();
        foreach (string boss in DefeatsWatched)
        {
            if (!view.Defeated(boss) || !_seenDefeated.Add(boss) || asLoaded)
                continue;
            if (boss != Bosses.MotherBrain)
                view.Record.Defeated(boss);
            if (boss == Bosses.Kraid && view.EnergyTanks >= 5)
                Fire(FiveTanksBeforeKraid);
            if (boss == Bosses.MotherBrain && view.EnergyTanks <= 5)
                Fire(MotherBrainFewTanks);
        }

        // Reverse Order reads the order just kept.
        if (!_fired.Contains(ReverseBossOrder) && view.Record.DefeatedInOrder.Where(ReverseOrder.Contains).SequenceEqual(ReverseOrder))
            Fire(ReverseBossOrder, earlier: asLoaded);
    }

    /// <summary>Fires what the ending of a game holds.</summary>
    /// <param name="view">The game as it ended.</param>
    /// <param name="fromZebes">Whether Samus escaped the planet.</param>
    private void FinishedWith(AchievementView view, bool fromZebes)
    {
        TimeSpan played = Engine.Core.Figures.Played(view.Session);
        int found = view.ItemsFound;
        if (fromZebes)
        {
            Fire(ZebesEscaped);
            if (_escape.Remaining >= 60 * 100)
                Fire(ZebesMinuteLeft);
        }

        if (found <= 25)
            Fire(FinishedLowItems);
        if (played < TimeSpan.FromHours(10))
            Fire(FinishedUnder10Hours);
        if (played < TimeSpan.FromHours(3))
            Fire(FinishedUnder3Hours);
        if (played < TimeSpan.FromMinutes(90))
            Fire(FinishedUnder90Minutes);
        if (found >= 100 && played < TimeSpan.FromHours(4))
            Fire(Finished100Under4Hours);
        if (view.ReserveTanks == 0)
            Fire(FinishedWithoutReserves);
    }
}
