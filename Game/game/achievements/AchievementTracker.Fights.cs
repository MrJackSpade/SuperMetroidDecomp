using Engine.World;
using Game.Data;
using Game.Enemies;
using static Game.Achievements.AchievementEvents;

namespace Game.Achievements;

/// <summary>
/// The bosses' fights: each from Samus's coming into the boss's room, the boss not yet defeated, to its defeat, with how long
/// it took, whether she was harmed, and what she fired.
/// </summary>
public sealed partial class AchievementTracker
{
    /// <summary>Each boss's room, by its scene.</summary>
    private static readonly IReadOnlyDictionary<string, string> BossRooms = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["rooms/crateria/bomb_torizo.room"] = Bosses.BombTorizo,
        ["rooms/brinstar/spore_spawn.room"] = Bosses.SporeSpawn,
        ["rooms/brinstar/kraid.room"] = Bosses.Kraid,
        ["rooms/norfair/crocomire.room"] = Bosses.Crocomire,
        ["rooms/wrecked_ship/phantoon.room"] = Bosses.Phantoon,
        ["rooms/maridia/botwoon.room"] = Bosses.Botwoon,
        ["rooms/maridia/draygon.room"] = Bosses.Draygon,
        ["rooms/norfair/golden_torizo.room"] = Bosses.GoldenTorizo,
        ["rooms/norfair/ridley.room"] = Bosses.Ridley,
        ["rooms/tourian/mother_brain.room"] = Bosses.MotherBrain,
    };

    /// <summary>The updates of play in a second.</summary>
    private const int UpdatesPerSecond = 60;

    /// <summary>The fight under way; none while there is none.</summary>
    private Fight? _fight;

    /// <summary>Follows the fight of the room she is in, and fires what its end holds.</summary>
    /// <param name="view">The game as it is.</param>
    /// <param name="room">The room she is in.</param>
    private void StepFights(AchievementView view, Room room)
    {
        if (_fight is { } left && left.Room != room.Scene)
            _fight = null;
        if (_fight is null && BossRooms.TryGetValue(room.Scene, out string? boss) && !view.Defeated(boss))
            _fight = new Fight(boss, room.Scene);
        if (_fight is not { } fight)
            return;

        fight.Updates++;
        fight.Harmed |= _hurtThisUpdate;
        if (fight.GrownAt is null && room.Enemies.OfType<IGrowsToFight>().Any(grows => grows.HasGrown))
            fight.GrownAt = fight.Updates;
        fight.Raged |= room.Enemies.OfType<IFliesIntoRage>().Any(raging => raging.HasFlownIntoRage);
        fight.Shocked |= room.Enemies.OfType<IDiesOfCurrent>().Any(shocked => shocked.DiedOfCurrent);
        if (fight.Boss == Bosses.MotherBrain && view.Samus.State is DrainedState { Posed: DrainedState.Pose.GettingUp })
            Fire(StandUpGlitch);
        if (!view.Defeated(fight.Boss))
            return;
        Won(fight);
        _fight = null;
    }

    /// <summary>Fires what a fight won holds.</summary>
    /// <param name="fight">The fight.</param>
    private void Won(Fight fight)
    {
        int seconds = fight.Updates / UpdatesPerSecond;
        switch (fight.Boss)
        {
            case Bosses.BombTorizo:
                if (fight.FiredOnly(Arsenal.Missile))
                    Fire(BombTorizoMissilesOnly);
                break;
            case Bosses.SporeSpawn:
                if (!fight.Harmed)
                    Fire(SporeSpawnUntouched);
                break;
            case Bosses.Kraid:
                if (fight.GrownAt is { } grown && (fight.Updates - grown) / UpdatesPerSecond < 60)
                    Fire(KraidQuick);
                if (fight.FiredOnly(Arsenal.SuperMissile))
                    Fire(KraidSupersOnly);
                break;
            case Bosses.Crocomire:
                if (!fight.Harmed)
                    Fire(CrocomireUntouched);
                if (!fight.HasFired(Arsenal.Missile) && !fight.HasFired(Arsenal.SuperMissile))
                    Fire(CrocomireWithoutMissiles);
                if (fight.FiredPlasma)
                    Fire(CrocomirePlasma);
                break;
            case Bosses.Phantoon:
                if (!fight.Raged)
                    Fire(PhantoonCalm);
                if (seconds < 5 * 60)
                    Fire(PhantoonUnder5Minutes);
                if (seconds < 2 * 60)
                    Fire(PhantoonUnder2Minutes);
                break;
            case Bosses.Botwoon:
                if (!fight.Harmed)
                    Fire(BotwoonUntouched);
                break;
            case Bosses.Draygon:
                if (fight.Shocked)
                    Fire(DraygonElectrocuted);
                if (seconds < 90)
                    Fire(DraygonQuick);
                break;
            case Bosses.GoldenTorizo:
                if (!fight.HasFired(Arsenal.SuperMissile))
                    Fire(GoldenTorizoWithoutSupers);
                break;
            case Bosses.Ridley:
                if (seconds < 2 * 60)
                    Fire(RidleyQuick);
                break;
        }
    }

    /// <summary>Forgets the fight under way.</summary>
    private void ForgetFight() => _fight = null;

    /// <summary>A boss's fight under way.</summary>
    /// <param name="boss">The boss's name.</param>
    /// <param name="room">Its room's scene.</param>
    private sealed class Fight(string boss, string room)
    {
        /// <summary>The weapons fired in it.</summary>
        private readonly HashSet<string> _fired = new(StringComparer.Ordinal);

        /// <summary>The boss's name.</summary>
        public string Boss { get; } = boss;

        /// <summary>Its room's scene.</summary>
        public string Room { get; } = room;

        /// <summary>The updates of play it has lasted.</summary>
        public int Updates { get; set; }

        /// <summary>Whether she was harmed in it.</summary>
        public bool Harmed { get; set; }

        /// <summary>The update of it on which the boss had grown to fight, as Kraid rises; none before.</summary>
        public int? GrownAt { get; set; }

        /// <summary>Whether the boss flew into a rage in it.</summary>
        public bool Raged { get; set; }

        /// <summary>Whether a live wire's current killed the boss.</summary>
        public bool Shocked { get; set; }

        /// <summary>Whether she fired her beam in it with the plasma beam on.</summary>
        public bool FiredPlasma { get; private set; }

        /// <summary>Keeps that she fired <paramref name="weapon"/>.</summary>
        /// <param name="weapon">The weapon's name in her arsenal.</param>
        /// <param name="plasmaOn">Whether her plasma beam was on.</param>
        public void Fired(string weapon, bool plasmaOn)
        {
            _fired.Add(weapon);
            FiredPlasma |= weapon == Arsenal.Beam && plasmaOn;
        }

        /// <summary>Whether she fired <paramref name="weapon"/> in it.</summary>
        /// <param name="weapon">The weapon's name.</param>
        public bool HasFired(string weapon) => _fired.Contains(weapon);

        /// <summary>Whether she fired <paramref name="weapon"/> in it, and nothing else.</summary>
        /// <param name="weapon">The weapon's name.</param>
        public bool FiredOnly(string weapon) => _fired.Count == 1 && _fired.Contains(weapon);
    }
}
