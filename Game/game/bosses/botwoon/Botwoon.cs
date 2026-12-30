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
/// terrain that brings its wall down (<see cref="Engine.World.PatchSequence"/>), which it keeps and does not play: what
/// it tells of its room (<see cref="ToldOfRoom"/>) plays the room's own file of it, and it counts the change's delay
/// itself, to tell what is told as the first row goes. Its shot is "spit". Its falls follow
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
    public virtual string WallFallsMessage { get; set; } = "";

    /// <summary>What changes its room for it. It is told "wall_falls" as its wall begins to fall: the wall starts to crumble.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfRoom { get; set; } = [];

    /// <summary>How far each step of a path goes, in pixels right and down, in the order of <see cref="Ways"/>.</summary>
    private static readonly (int X, int Y)[] Steps = [(0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1)];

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
    /// reaches the mouth of the hole the head passed. It is made as its values are read, of as many segments as they
    /// give and with a trail as long (<see cref="ReadValues"/>): nothing reads it before.
    /// </summary>
    private Chain _body = null!;

    /// <summary>
    /// Where its head was on each of the last steps it followed its movement, as many as its values give, the newest
    /// first: its head points from the oldest to where it is. Made as its values are read.
    /// </summary>
    private (int X, int Y)[] _headTrail = [];

    /// <summary>
    /// Each segment of its body, a shot of its own as on the cartridge, holding a place among the room's places for
    /// what enemies launch. Null for a segment the room had no place for, which is not there at all, and for one that
    /// has landed and handed its place to its explosion. They are taken from behind the head back, so those that got
    /// one are always the nearest the head. Made as its values are read.
    /// </summary>
    private BotwoonSegment?[] _segments = [];

    /// <summary>The sets of its pictures it is shown in as it weakens, each once its health is below the amount given with it.</summary>
    private readonly List<(int Below, string Shade)> _healthShades = [];

    /// <summary>The number in <see cref="_healthShades"/> of the set of pictures it is shown in; -1 before the first.</summary>
    private int _shown = -1;

    /// <summary>The name of the set of pictures it is shown in, put into its pictures' paths.</summary>
    private string _shade = "";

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

    /// <summary>The places its head has been, which its body follows.</summary>
    protected virtual ChainTrail BodyTrail => (ChainTrail)_body.Rule;

    /// <summary>How hurt it is, as the number of one of its <see cref="BotwoonValues.Stages"/>: settled as it chooses a path in the open.</summary>
    private int _stage;

    /// <summary>The health it began with, by whose half and quarter its stage is settled.</summary>
    private int _startingHealth;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);

        // What is sized by its values is made here: its body, its head's last places, and what is kept for each segment.
        // Nothing reads any of them before it is in its room.
        int segments = Values.Segments;
        _body = new Chain(segments, new ChainTrail(Values.TrailLength, default));
        _headTrail = new (int X, int Y)[Values.HeadTrailLength];
        _segments = new BotwoonSegment?[segments];
        (_segmentFallWait, _segmentFallPlace, _segmentFallPart, _segmentLanded) = (new int[segments], new int[segments], new int[segments], new bool[segments]);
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
        for (int segment = Values.Segments - 1; segment >= 0; segment--)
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
            for (int segment = 0; segment < Values.Segments; segment++)
            {
                if (_segments[segment] is { } held)
                    _segmentFallWait[segment] = Values.SegmentFallWait - Values.SegmentFallWaitLessPerPlace * (Compatibility.CartridgeEnemySlots.Of(Room).PlaceOf(held) ?? throw new InvalidOperationException("A segment of Botwoon holds no place."));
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

    /// <summary>Puts each segment of its body where it is, pointing at the one ahead of it.</summary>
    protected virtual void ShowBody()
    {
        ShowHeadTangible();
        // The ripple shows the step this update falls in, which is the one it is on before it is stepped.
        int ripple = _ripple?.StepIndex ?? 0;
        _ripple?.Step();
        // Each segment is drawn from the whole pixel its head is on.
        _body.Settle(PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole));
        for (int segment = 0; segment < Values.Segments; segment++)
        {
            ChainLink link = _body.Links[segment];
            (int x, int y) = (link.Position.X.Whole, link.Position.Y.Whole);
            PixelPosition before = segment == Values.Segments - 1 ? Position : _body.Links[segment + 1].Position;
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
