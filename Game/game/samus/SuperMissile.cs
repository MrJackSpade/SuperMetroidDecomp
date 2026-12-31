using Engine.Actors;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;

namespace Game;

/// <summary>
/// One of Samus's super missiles. Its settings fly it and try its middle against the terrain where each move ends, and
/// turned another way it sets off as a turned missile does. What is its own is a second point. A super missile gains speed on every update, until one move carries its middle
/// over a whole block; so once it moves <see cref="FastFrom"/> whole pixels or more along an axis, it also tries,
/// after its middle, the point <see cref="Lead"/> pixels on from where that move began (the cartridge's unseen link,
/// SuperMissileDefinitions.FastLinkSpeed and FastLinkShortfall). A block there is struck as its middle strikes one,
/// on the move that ended the missile too, and felt as terrain then a second time. Where the block stops a missile and
/// the missile itself flies on, it bursts there, and from then on has no second point.
/// </summary>
/// <remarks>
/// The point is a place of its own, as the link is: each move sets it along the way moved and leaves it where it was
/// the other way, so that of a missile flying aslant it trails by a move the other way. Slower than
/// <see cref="FastFrom"/> along an axis, it only keeps to the missile's middle along that axis and tries nothing.
/// </remarks>
[ModOverridable]
public partial class SuperMissile : Missile
{
    /// <inheritdoc/>
    protected override string Weapon => Arsenal.SuperMissile;

    /// <summary>The whole pixels of speed along an axis from which the second point is tried.</summary>
    private const int FastFrom = 11;

    /// <summary>How many pixels on from where a move began the second point is tried.</summary>
    private const int Lead = 10;

    /// <summary>Where the second point stands, on whole pixels; null until the missile's first move places it.</summary>
    private (int X, int Y)? _point;

    /// <summary>Whether the second point is gone: it burst, or the missile ended.</summary>
    private bool _pointGone;

    /// <inheritdoc/>
    protected override void OnMovedToMeetTerrain(Room room, bool across, Pixels distance)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (TriesAhead(room))
        {
            MeetTerrainAhead(room, across, distance);
            return;
        }

        if (_pointGone)
            return;

        // The point starts where the missile was launched; the way moved is then set below.
        (int X, int Y) point = _point ?? (Position.X.Whole, Position.Y.Whole);
        int speed = distance.Abs().Whole;
        int own = across ? Position.X.Whole : Position.Y.Whole;
        if (speed < FastFrom)
        {
            // Slow, the point keeps to the missile's middle along the way moved, and goes with a missile that ended.
            if (HasEnded)
                _pointGone = true;
            else
                _point = across ? (own, point.Y) : (point.X, own);
            return;
        }

        // Fast, it stands as far behind the missile as the missile's speed is over the lead: the lead on from where
        // the move began, a missile that moves by its speed. It is tried there even on the move that ended the missile.
        int behind = own - (distance.IsNegative ? -1 : 1) * (speed - Lead);
        point = across ? (behind, point.Y) : (point.X, behind);
        _point = point;
        PixelPosition at = PixelPosition.FromWhole(point.X, point.Y);
        bool stopped = StrikeTerrainAt(room, at);
        if (HasEnded)
        {
            // On the move that ended the missile a block that stops the point is felt as the missile's own was, shaken
            // and sounded a second time, as the cartridge's link strikes as a missile does before it goes with it.
            if (stopped)
                FeelTerrain(room);
            _pointGone = true;
            return;
        }

        if (!stopped)
            return;

        // Stopped where the missile was not, the point bursts as a missile does and the missile flies on without it.
        BurstAgainstTerrainAt(room, at);
        (Launcher as Samus)?.OnShotEnded(this);
        _pointGone = true;
    }

    /// <summary>Whether the room's game has a fast super missile try the point ahead of it and not a second point of its own (<see cref="Decisions.SuperMissileTriesAhead"/>).</summary>
    /// <param name="room">The room it flies in, whose game decides.</param>
    /// <returns>Whether it does.</returns>
    protected virtual bool TriesAhead(Room room) => room.Decisions.To(Decisions.SuperMissileTriesAhead, room);

    /// <summary>
    /// Where a fast super missile tries the point ahead of it (<see cref="Decisions.SuperMissileTriesAhead"/>): moving
    /// <see cref="FastFrom"/> whole pixels or more along an axis, with its middle clear, it tries the point
    /// <see cref="Lead"/> pixels on from where its move ended, and where that strikes it ends there, as its middle would.
    /// </summary>
    /// <param name="room">The room whose terrain the point is tried against.</param>
    /// <param name="across">Whether the move was across.</param>
    /// <param name="distance">The move, leftward or upward when less than nothing.</param>
    protected virtual void MeetTerrainAhead(Room room, bool across, Pixels distance)
    {
        if (HasEnded || distance.Abs().Whole < FastFrom)
            return;
        int lead = distance.IsNegative ? -Lead : Lead;
        PixelPosition ahead = across ? Position + PixelOffset.FromWhole(lead, 0) : Position + PixelOffset.FromWhole(0, lead);
        if (!StrikeTerrainAt(room, PixelPosition.FromWhole(ahead.X.Whole, ahead.Y.Whole)))
            return;
        Position = ahead;
        FeelTerrain(room);
        OnMetTerrain(room);
        End(room);
    }

    /// <summary>
    /// The second point is a shot of its own on the cartridge, the link, which an enemy's answer to the missile
    /// leaves whole: on the update an enemy spends the missile, the link still meets the enemies' shots that stand
    /// in its square, and so the missile does while it has its second point. One that tries ahead has none.
    /// </summary>
    protected override bool MeetsShotsWhenSpent => !_pointGone && !TriesAhead(Room);

    /// <inheritdoc/>
    /// <remarks>A super missile turned another way has its second point anew, from where it was turned.</remarks>
    protected internal override void OnTurned(Player player, int across, int down)
    {
        base.OnTurned(player, across, down);
        (_point, _pointGone) = (null, false);
    }
}
