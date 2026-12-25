using Engine.Actors;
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

    /// <summary>What it is doing.</summary>
    protected internal enum Doing
    {
        /// <summary>It rests until Samus comes near across.</summary>
        Resting,

        /// <summary>It waits a moment before it springs.</summary>
        Poised,

        /// <summary>It springs straight up.</summary>
        Springing,

        /// <summary>It floats down, swinging, to where it rests.</summary>
        Floating,
    }

    /// <summary>The ways of floating down its data lists, by name.</summary>
    private readonly Dictionary<string, Path> _paths = new(StringComparer.Ordinal);

    /// <summary>The speed curve its spring follows; null until it is in a room.</summary>
    private SpeedCurve? _curve;

    /// <summary>What it is doing.</summary>
    private Doing _doing;

    /// <summary>The updates until it springs.</summary>
    private Countdown _wait;

    /// <summary>Where it rests, in whole pixels.</summary>
    private PixelPosition _home;

    /// <summary>Where the swing it is in began.</summary>
    private PixelPosition _swingFrom;

    /// <summary>Where on the speed curve its spring starts, in the curve's parts of a mark.</summary>
    private int _launchPlace;

    /// <summary>Where on the speed curve its spring is.</summary>
    private int _place;

    /// <summary>The number of the swing's place it is at; past the last once the swing is done.</summary>
    private int _sample;

    /// <summary>How many updates it has been held there.</summary>
    private int _heldFor;

    /// <summary>How many swings it has still to finish, the one it is in among them.</summary>
    private int _swingsLeft;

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

        _place = _launchPlace;
        Play("idle");
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.Resting:
                if (!PlayerWithinAcross(Values.Reach))
                    return;
                _wait = Countdown.Of(JumpDelay + 1);
                _doing = Doing.Poised;
                return;

            case Doing.Poised:
                _wait = _wait.Stepped();
                if (_wait.IsRunning)
                    return;
                Play("jumping", restart: true);
                _doing = Doing.Springing;
                return;

            case Doing.Springing:
                Position -= new PixelOffset(Pixels.Zero, (_curve ?? throw NotInRoom()).SpeedAt(_place));
                _place -= Values.AscentStep;
                if (_place >= 0)
                    return;
                _swingFrom = _home - PixelOffset.FromWhole(0, PatternLoops * ThePath.LoopFall);
                Position = _swingFrom;
                _sample = 0;
                _heldFor = 0;
                _swingsLeft = Math.Max(1, PatternLoops);
                Play("falling", restart: true);
                _doing = Doing.Floating;
                return;

            case Doing.Floating:
                Path path = ThePath;
                if (_sample < path.Samples.Count)
                {
                    Position = _swingFrom + path.Samples[_sample].Offset;
                    if (++_heldFor >= path.Samples[_sample].Updates)
                    {
                        _sample++;
                        _heldFor = 0;
                    }

                    return;
                }

                // A swing is done: the next begins that much lower, and after the last it is home again.
                _swingFrom += PixelOffset.FromWhole(0, path.LoopFall);
                _sample = 0;
                _heldFor = 0;
                if (--_swingsLeft > 0)
                    return;
                _place = _launchPlace;
                Position = _home;
                Play("idle", restart: true);
                _doing = Doing.Resting;
                return;

            default:
                throw new InvalidOperationException($"Undefined Choot stage {_doing}.");
        }
    }

    /// <summary>The path it floats down by.</summary>
    protected virtual Path ThePath =>
        _paths.TryGetValue(FallingPath, out Path? path) ? path : throw new InvalidOperationException($"The Choot \"{Name}\" has no falling path named \"{FallingPath}\".");

    /// <summary>The error for using the Choot before it is in a room.</summary>
    /// <returns>The error, to be thrown.</returns>
    protected virtual InvalidOperationException NotInRoom() => new($"The Choot \"{Name}\" is not in a room.");
}
