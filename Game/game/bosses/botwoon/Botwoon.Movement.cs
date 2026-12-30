using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its movement: the hole it makes for, the path it takes, its choice of what comes next, and its head's passing of a hole's mouth.
/// </content>
public partial class Botwoon
{
    /// <summary>The number of the hole it is making for, or last came to.</summary>
    private int _targetHole;

    /// <summary>The path it is on or was last on; null before its first.</summary>
    private Path? _path;

    /// <summary>Whether it takes its path from its end to its start, as it may inside the wall.</summary>
    private bool _pathBackward;

    /// <summary>The number of the path's step it takes next.</summary>
    private int _pathStep;

    /// <summary>Whether it moves straight for its hole's mouth in place of following a path.</summary>
    private bool _towardHole = true;

    /// <summary>Whether the movement it was making is done: the path's steps all taken, or the hole's mouth passed.</summary>
    private bool _finished;

    /// <summary>Whether its head is inside the wall.</summary>
    private bool _insideHole = true;

    /// <summary>Whether its head was inside the wall when last it had passed a mouth: another answer than <see cref="_insideHole"/> says that it has just passed one.</summary>
    private bool _wasInsideHole = true;

    /// <summary>Whether its head has passed a hole's mouth that its tail has yet to: no other passing is looked for until it is cleared.</summary>
    private bool _holeLatch;

    /// <summary>Whether it has yet to make its first choice, which is always to take a path.</summary>
    private bool _firstAction = true;

    /// <summary>Whether its tail has come out of the wall with its head outside: dead, it falls once this is so.</summary>
    private bool _tailExited;

    /// <summary>The place in its trail at which its head last passed a hole's mouth, where each segment goes in or comes out in turn; null when all have passed.</summary>
    private int? _savedRing;

    /// <summary>
    /// The name of the way an offset points, of eight: the nearest of them where that is asked for, as its aim takes
    /// it, and otherwise the one it has last turned past going clockwise, as its head and body take theirs as they move.
    /// </summary>
    /// <param name="across">How far right the offset goes, in pixels; left where it is negative.</param>
    /// <param name="down">How far down the offset goes, in pixels; up where it is negative.</param>
    /// <param name="nearest">Whether the nearest way is taken, in place of the last one turned past.</param>
    /// <returns>The way's name, as its timelines are named.</returns>
    protected virtual string WayOf(int across, int down, bool nearest = false) =>
        CartridgeAngles.EightWays[Turns.Wrap(Turns.PerTurn / 4 - CartridgeAngles.AimAngle(across, down) + (nearest ? Turns.PerTurn / 16 : 0)) * CartridgeAngles.EightWays.Count / Turns.PerTurn];

    /// <summary>Decides what comes next once a movement is done: another path, or a stop to spit.</summary>
    protected virtual void Choose()
    {
        if (!_finished)
        {
            MoveOneUpdate();
            DetectHole();
            return;
        }

        bool takesPath = _insideHole || _firstAction || _stage != 0 || Random.Draw().Part(1, 3) < Values.PathRollsOfEight;
        _firstAction = false;
        _finished = false;
        if (takesPath)
        {
            _phase.ChangeTo(new OnPath());
            _head.ChangeTo(new FollowingMovement());
            ChoosePath();
        }
        else
        {
            _phase.ChangeTo(new Spitting());
            _head.ChangeTo(new Aiming());
            _headTangible = true;
        }
    }

    /// <summary>Picks its next path by chance, from where it is to another hole, and sets how fast it now goes.</summary>
    protected virtual void ChoosePath()
    {
        if (!_insideHole)
        {
            int health = Health.Current;
            _stage = health == 0 || health >= _startingHealth / Values.SecondStageBelowPart ? 0 : health >= _startingHealth / Values.ThirdStageBelowPart ? 1 : 2;
        }

        int[] others = [.. Enumerable.Range(0, 4).Where(hole => hole != _targetHole)];
        int draw = Random.Draw().Part(3, 2);
        int from = _targetHole;
        // In the open any hole may be next, even the one it is at; inside the wall the last of the others is likeliest.
        int to = _insideHole ? others[Math.Min(draw, 2)] : draw < 3 ? others[draw] : from;
        Path path = _insideHole
            ? _paths.Single(candidate => candidate.InsideWall && ((candidate.From == from && candidate.To == to) || (candidate.From == to && candidate.To == from)))
            : _paths.Single(candidate => !candidate.InsideWall && candidate.From == from && candidate.To == to);
        _path = path;
        _pathBackward = _insideHole && path.From != from;
        _pathStep = _pathBackward ? path.Steps.Length - 2 : 0;
        _targetHole = to;
        _towardHole = false;
    }

    /// <summary>Moves its head one update, records where it went, and brings its body along behind.</summary>
    protected virtual void MoveOneUpdate()
    {
        (int speed, int spacing) = (Values.Stages[_stage].Speed, Values.Stages[_stage].Spacing);
        if (_towardHole)
        {
            // Homing on its hole, it stops the moment it has passed through the hole's mouth.
            (int x, int y) = _holes[_targetHole];
            int bearing = CartridgeAngles.AimAngle(HoleReach(x - Position.X.Whole), HoleReach(y - Position.Y.Whole));
            if (_insideHole == _wasInsideHole)
            {
                Position += CartridgeAngles.VelocityAlong(bearing, speed).OverOneUpdate;
            }
            else
            {
                _wasInsideHole = _insideHole;
                _finished = true;
            }
        }
        else if (_path is { } path)
        {
            (int X, int Y) moved = (0, 0);
            for (int taken = 0; taken < speed; taken++)
            {
                if (_pathStep < 0 || _pathStep >= path.Steps.Length)
                {
                    _finished = true;
                    return;
                }

                (int x, int y) = Steps[path.Steps[_pathStep]];
                moved = (moved.X + x, moved.Y + y);
                _pathStep += _pathBackward ? -1 : 1;
            }

            Position += _pathBackward ? PixelOffset.FromWhole(-moved.X, -moved.Y) : PixelOffset.FromWhole(moved.X, moved.Y);
        }

        ChainTrail trail = BodyTrail;
        trail.Record(PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole));
        // The segments the room had no place for are not there, and the cartridge never learns that a missing tail has
        // left the wall: then, once dead, it goes on and on without falling.
        int place = trail.Behind(spacing);
        for (int segment = Values.Segments - 1; segment >= 0 && IsThere(segment); segment--)
        {
            if (_savedRing == place)
            {
                // This segment is at the mouth of the hole the head passed: it goes in, or comes out.
                _body.Links[segment].Hidden = !_body.Links[segment].Hidden;
                if (segment == 0)
                {
                    _holeLatch = false;
                    _tailExited = !_insideHole;
                    _savedRing = null;
                }
            }

            _body.Links[segment].Position = trail[place];
            place = trail.Wrap(place - spacing);
        }

        StepHead();
        trail.Advance();
    }

    /// <summary>A distance to its hole as its aim reads it: held within 255 either way, except that 256 left or up is kept.</summary>
    /// <param name="distance">How far the hole is from its head along one axis, in pixels, right or down positive.</param>
    /// <returns>The distance as its aim reads it.</returns>
    protected virtual int HoleReach(int distance) => distance < -256 ? -255 : distance > 255 ? 255 : distance;

    /// <summary>Notes when its head passes through the mouth of a hole, going in or coming out.</summary>
    protected virtual void DetectHole()
    {
        if (_holeLatch)
            return;
        for (int hole = _holes.Count - 1; hole >= 0; hole--)
        {
            int across = Position.X.Whole - (_holes[hole].X - Values.HoleMouthReach), down = Position.Y.Whole - (_holes[hole].Y - Values.HoleMouthReach);
            if (across < 0 || across >= Values.HoleMouthSize || down < 0 || down >= Values.HoleMouthSize)
                continue;
            _holeLatch = true;
            _insideHole = !_insideHole;
            _savedRing = BodyTrail.Lead;
            return;
        }
    }
}
