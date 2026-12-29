using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Choot: it rests until Samus comes near across, waits a moment, springs straight up, and then floats back down
/// like a leaf, swinging from side to side, to where it started. Nothing in the room stops it.
/// </summary>
/// <remarks>
/// Its data lists its ways of floating down under "falling_paths": each has "loop_fall", how far one swing of the
/// path brings it down, and "samples", the places of one swing from where the swing began, each with the updates it
/// is held for. Its timelines are "idle", "jumping" and "falling".
/// </remarks>
[ModOverridable]
public partial class Choot : Enemy
{
    /// <inheritdoc/>
    public override ChootValues Values => (ChootValues)base.Values;

    /// <inheritdoc/>
    protected override ChootValues NewValues() => new();

    /// <summary>The way it floats down, by the name of one of its falling paths.</summary>
    [Export]
    public virtual string FallingPath { get; set; } = "";

    /// <summary>How many swings of its path it floats down through; its spring carries it that high.</summary>
    [Export]
    public virtual int PatternLoops { get; set; } = 1;

    /// <summary>How many updates it waits, once Samus is near, before it springs.</summary>
    [Export]
    public virtual int JumpDelay { get; set; } = 16;

    /// <summary>A way of floating down, one swing of it.</summary>
    /// <param name="LoopFall">How far one swing brings it down, in pixels.</param>
    /// <param name="Samples">The places of the swing, each from where the swing began and held for so many updates.</param>
    protected internal sealed record Path(int LoopFall, IReadOnlyList<(PixelOffset Offset, int Updates)> Samples);

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Choot> _doing;

    /// <summary>A Choot, at rest.</summary>
    public Choot() => _doing = new StateMachine<Choot>(this, new Resting());

    /// <summary>The ways of floating down its data lists, by name.</summary>
    private readonly Dictionary<string, Path> _paths = new(StringComparer.Ordinal);

    /// <summary>The speed curve its spring follows; null until it is in a room.</summary>
    private SpeedCurve? _curve;

    /// <summary>The updates until it springs.</summary>
    private Countdown _wait;

    /// <summary>Where it rests, in whole pixels.</summary>
    private PixelPosition _home;

    /// <summary>Where the swing it is in began.</summary>
    private PixelPosition _swingFrom;

    /// <summary>Where on the speed curve its spring starts, in the curve's parts of a mark.</summary>
    private int _launchPlace;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _paths.Clear();
        foreach ((string name, ChootPathData path) in Values.FallingPaths)
        {
            var samples = path.Samples.Select(sample => (PixelOffset.FromWhole(sample.X, sample.Y), sample.Updates)).ToList();
            _paths[name] = new Path(path.LoopFall, samples);
        }
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        SpeedCurve curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        _curve = curve;
        _home = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        // Where on the curve its spring starts: the first place from which the speeds passed through carry it as
        // high as it will float down from.
        int height = PatternLoops * ThePath.LoopFall;
        Pixels risen = Pixels.Zero;
        for (_launchPlace = Values.AscentStep; ; _launchPlace += Values.AscentStep)
        {
            risen += curve.SpeedAt(_launchPlace);
            if (risen.Whole >= height)
                break;
        }

        Play("idle");
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>It rests until Samus comes near across.</summary>
    private sealed class Resting : State<Choot>
    {
        /// <inheritdoc/>
        public override State<Choot> Step(Choot choot)
        {
            if (!choot.PlayerWithinAcross(choot.Values.Reach))
                return this;
            choot._wait = Countdown.Of(choot.JumpDelay + 1);
            return new Poised();
        }
    }

    /// <summary>It waits a moment before it springs.</summary>
    private sealed class Poised : State<Choot>
    {
        /// <inheritdoc/>
        public override State<Choot> Step(Choot choot)
        {
            choot._wait = choot._wait.Stepped();
            if (choot._wait.IsRunning)
                return this;
            choot.Play("jumping", restart: true);
            return new Springing(choot._launchPlace);
        }
    }

    /// <summary>It springs straight up.</summary>
    /// <param name="place">Where on the speed curve its spring starts, in the curve's parts of a mark.</param>
    private sealed class Springing(int place) : State<Choot>
    {
        /// <summary>Where on the speed curve its spring is.</summary>
        private int _place = place;

        /// <inheritdoc/>
        public override State<Choot> Step(Choot choot)
        {
            choot.Position -= new PixelOffset(Pixels.Zero, (choot._curve ?? throw choot.NotInRoom()).SpeedAt(_place));
            _place -= choot.Values.AscentStep;
            if (_place >= 0)
                return this;
            choot._swingFrom = choot._home - PixelOffset.FromWhole(0, choot.PatternLoops * choot.ThePath.LoopFall);
            choot.Position = choot._swingFrom;
            choot.Play("falling", restart: true);
            return new Floating(Math.Max(1, choot.PatternLoops));
        }
    }

    /// <summary>It floats down, swinging, to where it rests.</summary>
    /// <param name="swings">How many swings it has to finish.</param>
    private sealed class Floating(int swings) : State<Choot>
    {
        /// <summary>How many swings it has still to finish, the one it is in among them.</summary>
        private int _swingsLeft = swings;

        /// <summary>The number of the swing's place it is at; past the last once the swing is done.</summary>
        private int _sample;

        /// <summary>How many updates it has been held there.</summary>
        private int _heldFor;

        /// <inheritdoc/>
        public override State<Choot> Step(Choot choot)
        {
            Path path = choot.ThePath;
            if (_sample < path.Samples.Count)
            {
                choot.Position = choot._swingFrom + path.Samples[_sample].Offset;
                if (++_heldFor >= path.Samples[_sample].Updates)
                {
                    _sample++;
                    _heldFor = 0;
                }

                return this;
            }

            // A swing is done: the next begins that much lower, and after the last it is home again.
            choot._swingFrom += PixelOffset.FromWhole(0, path.LoopFall);
            _sample = 0;
            _heldFor = 0;
            if (--_swingsLeft > 0)
                return this;
            choot.Position = choot._home;
            choot.Play("idle", restart: true);
            return new Resting();
        }
    }

    /// <summary>The path it floats down by.</summary>
    protected virtual Path ThePath =>
        _paths.TryGetValue(FallingPath, out Path? path) ? path : throw new InvalidOperationException($"The Choot \"{Name}\" has no falling path named \"{FallingPath}\".");

    /// <summary>The error for using the Choot before it is in a room.</summary>
    /// <returns>The error, to be thrown.</returns>
    protected virtual InvalidOperationException NotInRoom() => new($"The Choot \"{Name}\" is not in a room.");
}
