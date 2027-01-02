using Engine.Actors;
using Engine.World;
using Game.Data;
using Game.Enemies;
using static Game.Achievements.AchievementEvents;

namespace Game.Achievements;

/// <summary>
/// The enemies' deaths, each read on the update it dies on, while it is still among its room's: the species killed, a Metroid
/// that died clinging, the gold ninja pirates killed by a shinespark's echoes; and what the room she has come into holds.
/// </summary>
public sealed partial class AchievementTracker
{
    /// <summary>The room whose enemies are watched, the room she was in as the last update was read.</summary>
    private Room? _watchedRoom;

    /// <summary>The area of the room she was in as the last update was read; none before the first.</summary>
    private string? _lastArea;

    /// <summary>The enemies of the watched room seen dead.</summary>
    private readonly HashSet<Enemy> _seenDead = [];

    /// <summary>The enemies a shinespark's echo has destroyed.</summary>
    private readonly HashSet<Enemy> _killedByEcho = [];

    /// <summary>The gold ninja pirates of the watched room as she came in, and those of them killed by an echo, and whether any was killed otherwise.</summary>
    private (int Total, int ByEcho, bool Otherwise) _goldPirates;

    /// <summary>Reads the deaths of the update just played, and what the room she has come into holds.</summary>
    /// <param name="view">The game as it is.</param>
    /// <param name="room">The room she is in.</param>
    private void StepDeaths(AchievementView view, Room room)
    {
        if (!ReferenceEquals(room, _watchedRoom))
            CameInto(room);
        foreach (Enemy enemy in room.Enemies)
        {
            if (enemy.IsDead && _seenDead.Add(enemy))
                Died(view, room, enemy);
        }
    }

    /// <summary>Begins watching the room she has come into.</summary>
    /// <param name="room">The room.</param>
    private void CameInto(Room room)
    {
        string area = room.Place.Area;
        if (_lastArea == Areas.Ceres && AchievementWorld.ZebesAreas.Contains(area) && _escape.Remaining >= 20 * 100)
            Fire(CeresSprint);
        if (ZebesPlaces.BeneathQuicksand.Contains(room.Scene))
            Fire(Quicksand);
        (_watchedRoom, _lastArea) = (room, area);
        _seenDead.Clear();
        _killedByEcho.Clear();
        _goldPirates = (room.Scene == ZebesPlaces.GoldPiratesRoom
            ? room.Enemies.Count(enemy => !enemy.IsDead && enemy.DataFile == ZebesPlaces.GoldPirate) : 0, 0, false);
    }

    /// <summary>Reads an enemy's death.</summary>
    /// <param name="view">The game as it is.</param>
    /// <param name="room">Its room.</param>
    /// <param name="enemy">The enemy.</param>
    private void Died(AchievementView view, Room room, Enemy enemy)
    {
        if (AchievementWorld.ZebesAreas.Contains(room.Place.Area) && ZebesPlaces.Species.Contains(enemy.DataFile))
        {
            view.Record.Killed(enemy.DataFile);
            if (ZebesPlaces.Species.IsSubsetOf(view.Record.SpeciesKilled))
                Fire(EverySpecies);
        }

        if (enemy is IClings { DiedClinging: true })
            Fire(MetroidPowerBombed);
        if (_goldPirates.Total == 0 || enemy.DataFile != ZebesPlaces.GoldPirate)
            return;
        if (_killedByEcho.Contains(enemy))
            _goldPirates.ByEcho++;
        else
            _goldPirates.Otherwise = true;
        if (!_goldPirates.Otherwise && _goldPirates.ByEcho == _goldPirates.Total && !view.Defeated(Bosses.Ridley))
            Fire(GoldenPiratesEchoes);
    }

    /// <summary>Forgets the room watched, as a game is loaded or begun.</summary>
    private void ForgetDeaths()
    {
        (_watchedRoom, _lastArea, _goldPirates) = (null, null, (0, 0, false));
        _seenDead.Clear();
        _killedByEcho.Clear();
    }

    /// <inheritdoc/>
    void ISamusFollower.EchoStruck(Enemy enemy, HitResult result)
    {
        if (_counts && (result == HitResult.Destroyed || enemy.IsDead || enemy.Health.IsEmpty))
            _killedByEcho.Add(enemy);
    }
}
