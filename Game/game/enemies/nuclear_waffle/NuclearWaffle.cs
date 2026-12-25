using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Nuclear Waffle: a chain of fire that leaps out of the lava, sweeps over in a great arc and plunges back in on
/// the far side, then waits and does it again. Nothing harms it. Shots pass its head by and stop dead on the four
/// links that burn, which are its shots "link" (<see cref="NuclearWaffleLink"/>), as the cartridge's are; the links
/// between those are only seen.
/// </summary>
/// <remarks>
/// Its timeline is "head"; "link" is for the links that burn and "trail" for the ones between them. Its scene has
/// a visual named "Link1" through "Link7" for the links, nearest the head first, and the hitbox "Head", which hurts as
/// the enemy does.
/// </remarks>
[ModOverridable]
public partial class NuclearWaffle : Enemy
{
    /// <inheritdoc/>
    public override NuclearWaffleValues Values => (NuclearWaffleValues)base.Values;

    /// <inheritdoc/>
    protected override NuclearWaffleValues NewValues() => new();

    /// <summary>How far its sweep turns each update, in 256ths of an angle step.</summary>
    [Export]
    public virtual int TurnSpeed { get; set; } = 256;

    /// <summary>The radius of its arc, in pixels.</summary>
    [Export]
    public virtual int OrbitRadius { get; set; } = 64;

    /// <summary>Whether its sweep turns the other way round.</summary>
    [Export]
    public virtual bool Backward { get; set; }

    /// <summary>How many updates it waits in the lava between sweeps.</summary>
    [Export]
    public virtual int WaitUpdates { get; set; } = 64;

    /// <summary>How many links of its chain burn and stop shots.</summary>
    private const int BurningLinks = 4;

    /// <summary>How many links lie between the burning ones, only seen.</summary>
    private const int TrailLinks = 3;

    // How far through the surface a part of the chain is: under on the way out, in the air, or under again.
    /// <summary>How far through the lava's surface a part of the chain has come on this sweep.</summary>
    protected internal enum Passage
    {
        /// <summary>It is still under the lava on its way out.</summary>
        NotYetOut,

        /// <summary>It is over the lava.</summary>
        Out,

        /// <summary>It has gone back under on the far side.</summary>
        BackUnder,
    }

    /// <summary>How far through the surface each burning link has come, the one nearest the head first.</summary>
    private readonly Passage[] _burning = new Passage[BurningLinks];

    /// <summary>How far through the surface each link between them has come, the one nearest the head first.</summary>
    private readonly Passage[] _trail = new Passage[TrailLinks];

    /// <summary>Where each burning link is, from the head.</summary>
    private readonly PixelOffset[] _burningAt = new PixelOffset[BurningLinks];

    /// <summary>Where each link between them is, from the head.</summary>
    private readonly PixelOffset[] _trailAt = new PixelOffset[TrailLinks];

    /// <summary>
    /// Its burning links, each a shot of its own holding one of the room's places for what enemies launch. Null for a
    /// link the room had no place for, which is not there at all. They are fired in order, so those that got one are
    /// always the nearest the head.
    /// </summary>
    private readonly NuclearWaffleLink?[] _links = new NuclearWaffleLink?[BurningLinks];

    /// <summary>How far through the surface its head has come.</summary>
    private Passage _head;

    /// <summary>What steps the timeline its burning links all show; null until it has entered its room.</summary>
    private TimelinePlayer? _linkPlayer;

    /// <summary>What steps the timeline the links between them all show; null until it has entered its room.</summary>
    private TimelinePlayer? _trailPlayer;

    /// <summary>Where it was placed, on whole pixels: the middle of its arc.</summary>
    private PixelPosition _origin;

    /// <summary>The updates left of its wait before its next sweep.</summary>
    private Countdown _wait;

    /// <summary>Whether it is sweeping over, and not waiting in the lava.</summary>
    private bool _sweeping;

    /// <summary>How far round its arc the sweep has turned, in 256ths of an angle step.</summary>
    private int _angle;

    /// <summary>The angle its sweep starts from, in 256ths of a step.</summary>
    protected virtual int StartAngle => (Values.SweepMiddle + (Backward ? Values.SweepReach : -Values.SweepReach)) * 256;

    /// <summary>The angle its sweep ends at.</summary>
    protected virtual int EndAngle => (Values.SweepMiddle + (Backward ? -Values.SweepReach : Values.SweepReach)) * 256;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _origin = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        _angle = StartAngle;
        Position = PointAt(_angle);
        _wait = Countdown.Of(WaitUpdates + 1);
        Play("head");
        _linkPlayer = new TimelinePlayer(Timelines.Get("link"));
        _trailPlayer = new TimelinePlayer(Timelines.Get("trail"));
        for (int link = 0; link < BurningLinks; link++)
        {
            _burningAt[link] = PixelOffset.Zero;

            // Its burning links are fired as it is set up, the one nearest the head first, and kept.
            _links[link] = Room.HasFreePlace ? (NuclearWaffleLink)Fire("link", Position, PixelVelocity.Zero) : null;
        }

        ShowLinks();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (!_sweeping)
        {
            _wait = _wait.Stepped();
            if (_wait.IsRunning)
            {
                ShowLinks();
                return;
            }

            _wait = Countdown.Of(WaitUpdates + 1);
            _angle = StartAngle;
            _sweeping = true;
            _head = Passage.NotYetOut;
            Array.Fill(_burning, Passage.NotYetOut);
            Array.Fill(_trail, Passage.NotYetOut);
            AlwaysActive = true;
            ShowLinks();
            return;
        }

        int direction = Backward ? -1 : 1;
        int current = _angle - (_angle % 256);
        PixelPosition head = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        _head = Cross(_head, current, head);
        Position = PointAt(Clamp(current).Angle);

        // The burning links follow the head, the first half a spacing behind; the others lie between them. The sweep
        // ends as the last burning link there reaches its end: never, when the room had a place for none.
        bool finished = false;
        int angle = current + direction * (Values.LinkSpacing / 2) * 256;
        for (int link = 0; link < BurningLinks && _links[link] is not null; link++)
        {
            angle -= direction * Values.LinkSpacing * 256;
            _burning[link] = Cross(_burning[link], angle, head + _burningAt[link]);
            (int clamped, finished) = Clamp(angle);
            _burningAt[link] = PointAt(clamped) - Position;
        }

        angle = current;
        for (int link = 0; link < TrailLinks; link++)
        {
            angle -= direction * Values.LinkSpacing * 256;
            _trail[link] = Cross(_trail[link], angle, head + _trailAt[link]);
            _trailAt[link] = PointAt(Clamp(angle).Angle) - Position;
        }

        _angle += direction * TurnSpeed;
        if (finished)
        {
            _sweeping = false;
            AlwaysActive = false;
        }

        ShowLinks();
    }

    /// <summary>Whether an angle of the sweep has come as far as <paramref name="mark"/>, the way the sweep turns.</summary>
    /// <param name="angle">The angle of a part of the chain, in 256ths of an angle step.</param>
    /// <param name="mark">The angle asked about, in the same.</param>
    /// <returns>True once it has.</returns>
    protected virtual bool HasReached(int angle, int mark) => Backward ? angle < mark : angle >= mark;

    /// <summary>An angle held within the sweep, and whether it has reached the sweep's end.</summary>
    /// <param name="angle">The angle of a part of the chain, in 256ths of an angle step; one trailing before the sweep's start is held at the start.</param>
    /// <returns>The angle, no further than the sweep's end; and whether it is there.</returns>
    protected virtual (int Angle, bool Finished) Clamp(int angle)
    {
        if (HasReached(angle, EndAngle))
            return (EndAngle, true);
        return HasReached(angle, StartAngle) ? (angle, false) : (StartAngle, false);
    }

    /// <summary>The place on its arc at an angle of the sweep, on whole pixels by the cartridge's short product.</summary>
    /// <param name="angle">The angle, in 256ths of an angle step, of which only whole steps count.</param>
    /// <returns>The place in the room.</returns>
    protected virtual PixelPosition PointAt(int angle) => _origin + CartridgeAngles.CircleOffset(Turns.Wrap(angle / 256), OrbitRadius);

    /// <summary>
    /// Notes how far through the lava's surface a part of the chain at <paramref name="angle"/> has come, and throws
    /// up a splash at <paramref name="at"/> when it has just broken the surface either way.
    /// </summary>
    /// <param name="passage">How far that part had come, which is brought up to date.</param>
    /// <param name="angle">Where on the sweep it is, in 256ths of an angle step.</param>
    /// <param name="at">Where in the room its splash is left: where it was before this update moves it.</param>
    /// <returns>How far through the surface it is now.</returns>
    protected virtual Passage Cross(Passage passage, int angle, PixelPosition at)
    {
        int outAt = (Values.SweepMiddle + (Backward ? Values.SurfaceReach : -Values.SurfaceReach)) * 256;
        int underAt = (Values.SweepMiddle + (Backward ? -Values.SurfaceReach : Values.SurfaceReach)) * 256;
        Passage now = HasReached(angle, underAt) ? Passage.BackUnder : HasReached(angle, outAt) ? Passage.Out : Passage.NotYetOut;
        if (now == passage)
            return now;
        // The burst is thrown the way that part of the chain is travelling across.
        bool leftward = now == Passage.Out ? Backward : now == Passage.BackUnder && !Backward;
        if (Values.SplashEffect.Length > 0)
            LeaveEffect(Values.SplashEffect, at);
        string burst = leftward ? Values.LeftBurstEffect : Values.RightBurstEffect;
        if (burst.Length > 0)
            LeaveEffect(burst, at);
        if (now != Passage.BackUnder)
            Sound(Values.SurfaceSound);
        return now;
    }

    /// <summary>Puts every link, and its picture, where the link is.</summary>
    protected virtual void ShowLinks()
    {
        _linkPlayer?.Step();
        _trailPlayer?.Step();
        for (int link = 0; link < BurningLinks; link++)
        {
            // A link the room had no place for neither burns, stops shots nor shows.
            NuclearWaffleLink? shot = _links[link];
            bool there = shot is not null;
            PixelOffset at = _burningAt[link];
            shot?.Place(Position + at);
            if (_linkPlayer is not null && GetNodeOrNull<ActorVisual>($"Link{link * 2 + 1}") is { } visual)
            {
                visual.Position = new Vector2(at.X.Whole, at.Y.Whole);
                visual.Show(_linkPlayer.Shown);
                visual.SetShown(there);
            }
        }

        for (int link = 0; link < TrailLinks; link++)
        {
            PixelOffset at = _trailAt[link];
            if (_trailPlayer is not null && GetNodeOrNull<ActorVisual>($"Link{link * 2 + 2}") is { } visual)
            {
                visual.Position = new Vector2(at.X.Whole, at.Y.Whole);
                visual.Show(_trailPlayer.Shown);
            }
        }
    }
}
