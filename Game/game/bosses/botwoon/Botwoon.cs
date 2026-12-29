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

/// <summary>
/// Botwoon: a serpent that lives in a wall full of holes. It weaves out of one hole and into another along set
/// paths, its long body following exactly where its head went, and now and then stops with its head out to spit a
/// fan of acid at Samus. Only its head can be hurt. As it weakens it moves and spits faster. Killed, it falls to
/// the floor piece by piece, and the wall it lived in crumbles.
/// </summary>
/// <remarks>
/// Its head plays "hidden", and "moving_" and "spitting_" followed by one of the eight ways it can point; the cue
/// "spit_frame" of a spitting timeline lets the volley go, and "radius:" with a half-width and a half-height sizes
/// its head for the way it points. The visuals "Body1" through "Body13", tail first, play "body_" or "tail_" and a
/// way; the segments they show are its shot "segment" (<see cref="BotwoonSegment"/>), which it places itself. Its
/// data gives its four holes under "holes", in the room's own pixels, and its paths under "paths": where each runs
/// from and to, whether through the open or inside the wall, and its steps as one digit each, 0 for up and on round
/// clockwise; "health_shades", in the order it shows them, the set of its pictures it shows once its health is
/// "below" each, a picture's path holding "{shade}" where the set's name goes; and "wall_crumble", the change to the
/// terrain that brings its wall down (<see cref="Engine.World.PatchSequence"/>). Its shot is "spit". Its falls follow
/// the speed curve its data names.
/// </remarks>
[ModOverridable]
public partial class Botwoon : Boss
{
    /// <inheritdoc/>
    public override BotwoonValues Values => (BotwoonValues)base.Values;

    /// <inheritdoc/>
    protected override BotwoonValues NewValues() => new();

    /// <summary>The things told as the first row of its wall crumbles, so that the view may go on past it.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldWhenWallFalls { get; set; } = [];

    /// <summary>What they are told.</summary>
    [Export]
    public virtual string WallFallsMessage { get; set; } = "open";

    private const int Segments = 13;

    /// <summary>How many of its head's places its trail keeps, the oldest written over once it is full.</summary>
    private const int Trail = 256;

    /// <summary>How far along the speed curve a falling piece goes each update, in 256ths of a mark.</summary>
    private const int FallStep = 192;


    /// <summary>How far each step of a path goes, in pixels right and down, in the order of <see cref="Ways"/>.</summary>
    private static readonly (int X, int Y)[] Steps = [(0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1)];

    // How fast it moves and spits, and how closely its body follows, by how hurt it is: whole, below half, below a quarter.
    /// <summary>
    /// The three stages of the fight, by <see cref="_stage"/>: how many steps of a path, or pixels toward a hole, it goes
    /// each update; how many updates of its trail lie between one segment and the next; and how fast its spit flies, in
    /// pixels an update.
    /// </summary>
    private static readonly (int Speed, int Spacing, int SpitSpeed)[] Stages = [(2, 6, 2), (3, 4, 3), (4, 3, 4)];

    /// <summary>One of its set paths from hole to hole.</summary>
    /// <param name="From">The number of the hole it starts at, in the order of its holes: left, bottom, top, right.</param>
    /// <param name="To">The number of the hole it ends at.</param>
    /// <param name="InsideWall">Whether it runs inside the wall, where it may also be taken backward, or through the open.</param>
    /// <param name="Steps">Its steps, each the number of one of the eight ways.</param>
    protected internal sealed record Path(int From, int To, bool InsideWall, int[] Steps);

    /// <summary>How far its death has gone.</summary>
    protected internal enum Death
    {
        /// <summary>It has health left.</summary>
        Alive,

        /// <summary>It has no health left, and goes on moving until its tail has come out of the wall.</summary>
        AwaitingTailExit,

        /// <summary>It falls to pieces.</summary>
        Dying,
    }

    /// <summary>The places of its four holes, in the room's pixels: left, bottom, top, right.</summary>
    private readonly List<(int X, int Y)> _holes = [];

    /// <summary>Every path it may take, as its data gives them.</summary>
    private readonly List<Path> _paths = [];

    /// <summary>
    /// Its body: a chain of segments that follow its head along the way it came (<see cref="ChainTrail"/>), the tail
    /// link 0 and the one behind the head the last. It places them itself, since a segment the room had no place for
    /// is not there and those behind it stay where they were, and since each goes into or comes out of the wall as it
    /// reaches the mouth of the hole the head passed.
    /// </summary>
    private readonly Chain _body = new(Segments, new ChainTrail(Trail, default));

    /// <summary>Where its head was on each of the last four steps it followed its movement, the newest first: its head points from the oldest to where it is.</summary>
    private readonly (int X, int Y)[] _headTrail = new (int X, int Y)[4];

    /// <summary>How many more updates each segment waits before it falls, once it is dying.</summary>
    private readonly int[] _segmentFallWait = new int[Segments];

    /// <summary>How far along the speed curve each segment's fall has come, in 256ths of a mark.</summary>
    private readonly int[] _segmentFallPlace = new int[Segments];

    /// <summary>The part of a pixel each falling segment has fallen beyond the whole pixel it is shown at.</summary>
    private readonly int[] _segmentFallPart = new int[Segments];

    /// <summary>Whether each segment has fallen to the floor and blown up.</summary>
    private readonly bool[] _segmentLanded = new bool[Segments];

    /// <summary>
    /// Each segment of its body, a shot of its own as on the cartridge, holding a place among the room's places for
    /// what enemies launch. Null for a segment the room had no place for, which is not there at all, and for one that
    /// has landed and handed its place to its explosion. They are taken from behind the head back, so those that got
    /// one are always the nearest the head.
    /// </summary>
    private readonly BotwoonSegment?[] _segments = new BotwoonSegment?[Segments];

    /// <summary>The sets of its pictures it is shown in as it weakens, each once its health is below the amount given with it.</summary>
    private readonly List<(int Below, string Shade)> _healthShades = [];

    /// <summary>The change to the terrain that brings its wall down; null until its values are read.</summary>
    private Engine.World.PatchSequence? _wallCrumble;

    /// <summary>The number in <see cref="_healthShades"/> of the set of pictures it is shown in; -1 before the first.</summary>
    private int _shown = -1;

    /// <summary>The name of the set of pictures it is shown in, put into its pictures' paths.</summary>
    private string _shade = "";

    /// <summary>The speeds its falls follow; null until it is in its room.</summary>
    private SpeedCurve? _curve;

    /// <summary>The timeline whose step every segment of its body shows, so that they ripple together; null until it is in its room.</summary>
    private TimelinePlayer? _ripple;

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Botwoon> _phase;

    /// <summary>What its head is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Botwoon> _head;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Botwoon()
    {
        _phase = new StateMachine<Botwoon>(this, new InitialDelay());
        _head = new StateMachine<Botwoon>(this, new FollowingMovement());
    }

    /// <summary>How far its death has gone.</summary>
    private Death _death;

    /// <summary>The updates left before it first moves, and later before its head falls.</summary>
    private Countdown _wait;

    /// <summary>The updates left before its head follows its movement again after a volley.</summary>
    private Countdown _spitCooldown;

    /// <summary>The places its head has been, which its body follows.</summary>
    protected virtual ChainTrail BodyTrail => (ChainTrail)_body.Rule;

    /// <summary>How hurt it is, as the number of one of its <see cref="Stages"/>: settled as it chooses a path in the open.</summary>
    private int _stage;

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

    /// <summary>The health it began with, by whose half and quarter its stage is settled.</summary>
    private int _startingHealth;

    // The way it aims its spit, as the cartridge counts an angle: none right, a quarter turn up.
    /// <summary>The angle to Samus its volley is spread about, taken as its head turns to her.</summary>
    private int _spitAngle;

    /// <summary>How far along the speed curve its head's fall has come, in 256ths of a mark.</summary>
    private int _headFallPlace;

    /// <summary>How many updates its wall has been coming down for, by which the explosions work down it.</summary>
    private int _wallAge;

    // How long its wall's crumble holds before the first row goes, and what is left of that as the wall falls.
    /// <summary>How many updates the crumble waits before its first row goes, as its data gives it.</summary>
    private int _wallCrumbleHold;

    /// <summary>How many updates of that wait are left once the wall has begun to fall.</summary>
    private int _wallHeldFor;

    /// <summary>Whether the wall's first row has gone, and what is told of it has been.</summary>
    private bool _wallOpen;

    /// <summary>How many updates until the next explosion on the falling wall.</summary>
    private int _largeIn = 1;

    /// <summary>How many updates until the next two puffs of smoke on the falling wall.</summary>
    private int _smallIn = 1;

    /// <summary>What <see cref="HeadIsTangible"/> tells of.</summary>
    private bool _headTangible;

    /// <summary>
    /// Whether its head meets shots and Samus. It starts hidden and out of reach; its head is put in reach or out of it
    /// as it moves outside the wall or inside it, put in reach as it stops to spit, and put out of reach by any hit that
    /// finds it at no health and as it lands dead. Dying, its head can so be hit again whenever it moves outside the wall,
    /// until the next hit, as on the cartridge. The segments of its body out of the wall meet shots all the same, the old
    /// game's segments being things of their own.
    /// </summary>
    protected virtual bool HeadIsTangible => _headTangible;

    /// <summary>
    /// The time he cannot be hit for is his head's, as the cartridge's is: it stands while his head is out of reach,
    /// hidden, inside the wall or dead, though the segments of his body out of the wall go on taking shots.
    /// </summary>
    protected override bool UnhittableTimeRuns => _headTangible;

    /// <summary>Switches its head's hurtbox on or off as its head meets shots or not.</summary>
    protected virtual void ShowHeadTangible() => GetNode<Collider>("Hurtbox").Enabled = HeadIsTangible;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _holes.Clear();
        _holes.AddRange(Values.Holes.Select(hole => (hole.X, hole.Y)));
        if (_holes.Count != 4)
            throw new InvalidDataException("Botwoon must be given four holes: left, bottom, top, right.");
        _paths.Clear();
        foreach (BotwoonPathData path in Values.Paths)
        {
            int[] steps = [.. path.Steps.Select(step => step - '0')];
            if (steps.Any(step => step is < 0 or > 7))
                throw new InvalidDataException($"Botwoon's path from {path.From} to {path.To} has a step that is not one of the eight ways, 0 through 7.");
            _paths.Add(new Path(path.From, path.To, path.InsideWall, steps));
        }

        _healthShades.Clear();
        _healthShades.AddRange(Values.HealthShades.Select(band => (band.Below, band.Shade)));
        _wallCrumble = Engine.World.PatchSequence.From(Values.WallCrumble);
        _wallCrumbleHold = Values.WallCrumble.Delay ?? 0;
    }

    /// <inheritdoc/>
    protected override string PictureOf(TimelineStep step) => Shaded(step.Picture);

    /// <summary>A picture's path with the set of its pictures it shows put where the path leaves room for one.</summary>
    /// <param name="picture">The path as a timeline gives it, "{shade}" standing where the set's name goes.</param>
    /// <returns>The picture's path, with no room left in it.</returns>
    protected virtual string Shaded(string picture) => picture.Replace("{shade}", _shade, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        HitResult result = base.TakeHit(hit, part);
        PutHeadOutOfReachIfDead();
        return result;
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        _ripple = new TimelinePlayer(Timelines.Get("body_right"));
        _wait = Countdown.Of(Values.OpeningDelay);
        _startingHealth = Values.MaxHealth;
        AlwaysActive = true;
        Play("hidden");
        (int X, int Y) here = (Position.X.Whole, Position.Y.Whole);
        BodyTrail.Fill(PixelPosition.FromWhole(here.X, here.Y));
        Array.Fill(_headTrail, here);
        foreach (ChainLink link in _body.Links)
        {
            (link.Position, link.Hidden) = (PixelPosition.FromWhole(here.X, here.Y), true);
            link.Visual = GetNodeOrNull<ActorVisual>($"Body{link.Index + 1}");
        }

        // Its segments take their places as it is set up, the one behind its head first and the tail last; one the
        // room has no place for is not there.
        for (int segment = Segments - 1; segment >= 0; segment--)
            _segments[segment] = Room.HasFreePlace ? (BotwoonSegment)Fire("segment", Position, PixelVelocity.Zero) : null;

        ShowBody();
    }

    /// <summary>Whether a segment of its body is there: whether the room had a place for it, landed or not.</summary>
    /// <param name="segment">The segment's number, counted from the tail.</param>
    /// <returns>True for a segment that is there.</returns>
    protected virtual bool IsThere(int segment) => _segments[segment] is not null || _segmentLanded[segment];

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "spit_frame")
        {
            _head.ChangeTo(new SpitAimed());
            return;
        }

        Cue parts = Cue.Of(cue);
        if (parts[0] != "radius")
            throw new InvalidOperationException($"Botwoon's timeline \"{Playing}\" gives the cue \"{cue}\", which it does not know.");
        int across = parts.Whole(1), down = parts.Whole(2);
        GetNode<Collider>("Hurtbox").Rect = new PixelRect(-across, -down, across * 2, down * 2);
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        // Dead, it carries on until the last of it is out of the wall, and only then falls.
        if (_death == Death.Alive)
            _death = Death.AwaitingTailExit;
        return false;
    }

    /// <summary>Puts its head out of reach after a hit or a touch that finds it at no health.</summary>
    protected virtual void PutHeadOutOfReachIfDead()
    {
        if (Health.Current != 0)
            return;
        _headTangible = false;
        ShowHeadTangible();
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (!HeadIsTangible)
            return;
        base.Touch(part);
        PutHeadOutOfReachIfDead();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // Its colours move on one set an update for as long as its health is below what the next one waits for.
        if (_shown + 1 < _healthShades.Count && Health.Current < _healthShades[_shown + 1].Below)
            _shade = _healthShades[++_shown].Shade;

        if (_death == Death.AwaitingTailExit && _tailExited)
        {
            _death = Death.Dying;
            _phase.ChangeTo(new DeathDelay());
            _wait = Countdown.Of(Values.PreFallWait);
            _tailExited = false;
            // How long each segment waits before it falls goes by the place it holds, not by where it is in the body.
            for (int segment = 0; segment < Segments; segment++)
            {
                if (_segments[segment] is { } held)
                    _segmentFallWait[segment] = 160 - 8 * (Compatibility.CartridgeEnemySlots.Of(Room).PlaceOf(held) ?? throw new InvalidOperationException("A segment of Botwoon holds no place."));
                _segmentFallPart[segment] = 0;
            }
        }

        _phase.Step();

        if (_death == Death.Dying)
            FallBody();
        ShowBody();
    }

    /// <summary>It waits, hidden, before it first moves.</summary>
    private sealed class InitialDelay : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            if (Countdown.EndsOnStep(ref botwoon._wait))
                botwoon._phase.ChangeTo(new Choosing());
            return botwoon._phase.Current;
        }
    }

    /// <summary>It finishes homing on its hole, and as it passes the mouth takes another path or stops to spit.</summary>
    private sealed class Choosing : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            botwoon.Choose();
            return botwoon._phase.Current;
        }
    }

    /// <summary>It follows a set path until the path has no steps left.</summary>
    private sealed class OnPath : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            if (botwoon._finished)
            {
                botwoon._phase.ChangeTo(new Choosing());
                botwoon._finished = false;
                botwoon._towardHole = true;
                if (botwoon._insideHole)
                    botwoon._holeLatch = false;
                return botwoon._phase.Current;
            }

            botwoon.MoveOneUpdate();
            return botwoon._phase.Current;
        }
    }

    /// <summary>It has stopped with its head out, and its head aims and spits.</summary>
    private sealed class Spitting : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            if (botwoon._head.Current is not FollowingMovement)
            {
                botwoon.StepHead();
                return botwoon._phase.Current;
            }

            botwoon._phase.ChangeTo(new OnPath());
            botwoon._insideHole = botwoon._death != Death.AwaitingTailExit && botwoon.Random.Draw().Part(0, 1) == 1;
            botwoon._wasInsideHole = botwoon._insideHole;
            if (botwoon._insideHole)
            {
                botwoon._holeLatch = false;
                botwoon._savedRing = null;
            }

            botwoon.ChoosePath();
            return botwoon._phase.Current;
        }
    }

    /// <summary>Dead and all of it out of the wall, it hangs before its head falls.</summary>
    private sealed class DeathDelay : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            if (Countdown.EndsOnStep(ref botwoon._wait))
                botwoon._phase.ChangeTo(new HeadFalling());
            return botwoon._phase.Current;
        }
    }

    /// <summary>Its head falls to the floor.</summary>
    private sealed class HeadFalling : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            botwoon.Position += new PixelOffset(Pixels.Zero, botwoon.Curve.SpeedAt(botwoon._headFallPlace));
            if (botwoon.Position.Y.Whole < botwoon.Values.FloorY)
            {
                botwoon._headFallPlace += FallStep;
                return botwoon._phase.Current;
            }

            botwoon.Position = new PixelPosition(botwoon.Position.X, botwoon.Position.Y.WithWhole(botwoon.Values.FloorY));
            botwoon._phase.ChangeTo(new WaitingForBody());
            botwoon.Explode(botwoon.Position);
            botwoon._headTangible = false;
            botwoon.Visual?.SetShown(false);
            return botwoon._phase.Current;
        }
    }

    /// <summary>Its head has blown up on the floor, and it waits for its tail to land.</summary>
    private sealed class WaitingForBody : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            if (botwoon._segmentLanded[0])
                botwoon.BeginWallFall();
            return botwoon._phase.Current;
        }
    }

    /// <summary>Its wall comes down, at the end of which the fight is over.</summary>
    private sealed class WallFalling : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            botwoon.WallFall();
            return botwoon._phase.Current;
        }
    }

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

    /// <summary>The speed curve its falls follow.</summary>
    protected virtual SpeedCurve Curve => _curve ?? throw new InvalidOperationException("Botwoon is not in a room.");

    /// <summary>Decides what comes next once a movement is done: another path, or a stop to spit.</summary>
    protected virtual void Choose()
    {
        if (!_finished)
        {
            MoveOneUpdate();
            DetectHole();
            return;
        }

        bool takesPath = _insideHole || _firstAction || _stage != 0 || Random.Draw().Part(1, 3) < 3;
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
            _stage = health == 0 || health >= _startingHealth / 2 ? 0 : health >= _startingHealth / 4 ? 1 : 2;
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
        (int speed, int spacing, _) = Stages[_stage];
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
        for (int segment = Segments - 1; segment >= 0 && IsThere(segment); segment--)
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
            int across = Position.X.Whole - (_holes[hole].X - 4), down = Position.Y.Whole - (_holes[hole].Y - 4);
            if (across is < 0 or >= 8 || down is < 0 or >= 8)
                continue;
            _holeLatch = true;
            _insideHole = !_insideHole;
            _savedRing = BodyTrail.Lead;
            return;
        }
    }

    /// <summary>Moves what its head is doing on by one update.</summary>
    protected virtual void StepHead()
    {
        _head.Step();
    }

    /// <summary>It points the way it moves, hidden while inside the wall.</summary>
    private sealed class FollowingMovement : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            (int X, int Y) oldest = botwoon._headTrail[^1];
            int across = botwoon.Position.X.Whole - oldest.X, down = botwoon.Position.Y.Whole - oldest.Y;
            if (across != 0 || down != 0)
            {
                // Only its head goes behind everything inside the wall and in front of Samus out of it; its body
                // stays behind her.
                botwoon.SetHeadDepth(botwoon._insideHole ? RoomDepth.BehindRoom : RoomDepth.InFrontOfThings);
                botwoon._headTangible = !botwoon._insideHole;
                botwoon.Play(botwoon._insideHole ? "hidden" : $"moving_{botwoon.WayOf(across, down)}");
            }

            for (int index = botwoon._headTrail.Length - 1; index > 0; index--)
                botwoon._headTrail[index] = botwoon._headTrail[index - 1];
            botwoon._headTrail[0] = (botwoon.Position.X.Whole, botwoon.Position.Y.Whole);
            return botwoon._head.Current;
        }
    }

    /// <summary>It takes its aim at Samus and turns to her.</summary>
    private sealed class Aiming : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            botwoon.SetHeadDepth(RoomDepth.InFrontOfThings);
            int toSamusAcross = botwoon.Target.X.Whole - botwoon.Position.X.Whole, toSamusDown = botwoon.Target.Y.Whole - botwoon.Position.Y.Whole;
            botwoon._spitAngle = CartridgeAngles.AimAngle(toSamusAcross, toSamusDown);
            botwoon.Play($"spitting_{botwoon.WayOf(toSamusAcross, toSamusDown, nearest: true)}");
            botwoon._head.ChangeTo(new WaitingForSpitFrame());
            return botwoon._head.Current;
        }
    }

    /// <summary>It opens its mouth, until its timeline's cue lets the volley go.</summary>
    private sealed class WaitingForSpitFrame : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            return this;
        }
    }

    /// <summary>The cue has come, and it spits the volley on its next step.</summary>
    private sealed class SpitAimed : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            // A fan of five, an eighth of a turn to either side of her, fired from her clockwise side round.
            int speed = Stages[botwoon._stage].SpitSpeed;
            for (int shot = 0; shot < 5; shot++)
            {
                int angle = botwoon._spitAngle + (shot - 2) * (Turns.PerTurn / 16);
                botwoon.Fire("spit", PixelPosition.FromWhole(botwoon.Position.X.Whole, botwoon.Position.Y.Whole), CartridgeAngles.VelocityAlong(angle, speed));
            }

            botwoon._spitCooldown = Countdown.Of(48);
            botwoon._head.ChangeTo(new Cooldown());
            return botwoon._head.Current;
        }
    }

    /// <summary>It has spat, and stays as it is for a while before it moves again.</summary>
    private sealed class Cooldown : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            if (Countdown.EndsOnStep(ref botwoon._spitCooldown))
                botwoon._head.ChangeTo(new FollowingMovement());
            return botwoon._head.Current;
        }
    }

    /// <summary>Puts its head in front of or behind the rest of what is drawn; its body keeps its own place.</summary>
    /// <param name="depth">The depth its head is drawn at, one of <see cref="RoomDepth"/>'s.</param>
    protected virtual void SetHeadDepth(int depth)
    {
        if (Visual is { } head)
        {
            head.ZAsRelative = false;
            head.ZIndex = depth;
        }
    }

    /// <summary>Lets its body fall, each segment after its own wait, the one nearest the head first.</summary>
    protected virtual void FallBody()
    {
        for (int segment = Segments - 1; segment >= 0; segment--)
        {
            if (_segments[segment] is not { } held)
                continue;
            if (_segmentFallWait[segment] > 0)
            {
                _segmentFallWait[segment]--;
                continue;
            }

            // It falls by the whole of the curve's speed, parts of a pixel and all, as its head does: slowly at
            // first, so that a segment hangs for a while before it is seen to drop.
            (int x, int y) = (_body.Links[segment].Position.X.Whole, _body.Links[segment].Position.Y.Whole);
            Pixels down = Pixels.FromParts(y, _segmentFallPart[segment]) + Curve.SpeedAt(_segmentFallPlace[segment]);
            (y, _segmentFallPart[segment]) = (down.Whole, down.Fraction);
            _segmentFallPlace[segment] += FallStep;
            if (y >= Values.FloorY)
            {
                y = Values.FloorY;
                _segmentLanded[segment] = true;
                _body.Links[segment].Hidden = true;
                _segments[segment] = null;

                // The segment becomes its explosion, which holds its place until it has played.
                if (Values.ExplosionEffect.Length > 0)
                    Room.SpawnInPlaceOf(held, Effect.Of(FrameTimeline.Read(Room.Content, Values.ExplosionEffect), PixelPosition.FromWhole(x, y), holdsPlace: true));
                else
                    Room.Remove(held);
                Sound(Values.ExplosionSound);
            }

            _body.Links[segment].Position = PixelPosition.FromWhole(x, y);
        }
    }

    /// <summary>Leaves an explosion, with its sound.</summary>
    /// <param name="at">Where in the room, whose whole pixels alone are taken.</param>
    protected virtual void Explode(PixelPosition at)
    {
        // The explosion is one of the enemies' shots on the cartridge: it holds one of the room's places while it plays,
        // and is not made with none free.
        if (Values.ExplosionEffect.Length > 0)
            Compatibility.EnemyEffects.Leave(Room, Values.ExplosionEffect, PixelPosition.FromWhole(at.X.Whole, at.Y.Whole));
        Sound(Values.ExplosionSound);
    }

    /// <summary>Starts the wall coming down: its crumble is set off, and what it held scatters out.</summary>
    protected virtual void BeginWallFall()
    {
        _phase.ChangeTo(new WallFalling());
        if (_wallCrumble is { } crumble)
            Room.Play(crumble.FromStart());
        (_wallHeldFor, _wallOpen) = (_wallCrumbleHold, false);
        HoldWall();
        DropScattered(Drops, Values.WallDrops, new Engine.Shared.Scatter(PixelOffset.FromWhole(64, 128), 0, 7, 8, 6), PixelPosition.Origin);
    }

    /// <summary>
    /// Counts one update of the hold before the wall's first row crumbles, the update its fall begins on among them
    /// as the crumble itself counts it, and as the hold runs out tells what is told then: the wall stands in the
    /// view's way for as long as it stands whole.
    /// </summary>
    protected virtual void HoldWall()
    {
        if (_wallOpen || (_wallHeldFor > 0 && --_wallHeldFor > 0))
            return;
        _wallOpen = true;
        this.Tell(ToldWhenWallFalls, WallFallsMessage);
    }

    /// <summary>Moves the wall's fall on by one update: explosions work down it, and at the end the fight is over.</summary>
    protected virtual void WallFall()
    {
        HoldWall();
        if (_wallAge >= Values.WallUpdates)
        {
            AskVictoryMusic();

            // The fight is won, and it is taken out as it is, with no death of its own and nothing dropped: its body
            // has blown up piece by piece, and what it had to drop scattered out of its wall.
            RecordWon();
            Vanish();
            return;
        }

        if (_wallAge >= 64)
        {
            int top = _wallAge - 8;
            if (--_largeIn <= 0)
            {
                _largeIn = 13;
                PixelPosition burst = PixelPosition.FromWhole(Values.WallX + Random.Draw().Part(0, 5), top + Random.Draw().Part(0, 5));
                if (Values.WallExplosionEffect.Length > 0)
                    LeaveEffect(Values.WallExplosionEffect, burst);
                Sound(Values.ExplosionSound);
            }

            if (--_smallIn <= 0)
            {
                _smallIn = 5;
                for (int puff = 0; puff < 2 && Values.SmokeEffect.Length > 0; puff++)
                    LeaveEffect(Values.SmokeEffect, PixelPosition.FromWhole(Values.WallX - 8 + Random.Draw().Part(0, 6), top + Random.Draw().Part(0, 5)));
            }
        }

        _wallAge++;
    }

    /// <summary>Puts each segment of its body where it is, pointing at the one ahead of it.</summary>
    protected virtual void ShowBody()
    {
        ShowHeadTangible();
        // The ripple shows the step this update falls in, which is the one it is on before it is stepped.
        int ripple = _ripple?.StepIndex ?? 0;
        _ripple?.Step();
        // Each segment is drawn from the whole pixel its head is on.
        _body.Settle(PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole));
        for (int segment = 0; segment < Segments; segment++)
        {
            ChainLink link = _body.Links[segment];
            (int x, int y) = (link.Position.X.Whole, link.Position.Y.Whole);
            PixelPosition before = segment == Segments - 1 ? Position : _body.Links[segment + 1].Position;
            (int X, int Y) ahead = (before.X.Whole, before.Y.Whole);
            bool hidden = link.Hidden;
            if (link.Visual is { } visual && !hidden)
            {
                FrameTimeline look = Timelines.Get($"{(segment == 0 ? "tail" : "body")}_{WayOf(ahead.X - x, ahead.Y - y)}");
                TimelineStep step = look.Steps[ripple % look.Steps.Count];
                // Its body flashes with its head, in its flash's colours, as every visual of an enemy does.
                visual.Show(step with { Picture = Shaded(step.Picture) });
            }

            // A segment out of the wall goes on meeting Samus and her shots as it falls, until it lands.
            _segments[segment]?.Place(PixelPosition.FromWhole(x, y), outOfWall: !hidden);
        }
    }
}
