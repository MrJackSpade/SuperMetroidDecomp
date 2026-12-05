using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// Samus's X-ray scope: a cone of sight from her visor that opens as she holds it, swings up and down, and shows the
/// hidden blocks it passes over for what they are, to the pixel: what it sees of the room's tiles within its reach
/// (<see cref="Terrain.DrawSeen"/>) is drawn clipped to the cone, as the cartridge shows its X-ray layer through a
/// window shaped as the beam, so a block half in the beam shows half and one the beam has left shows nothing (#4404);
/// the window lies over all the room's tiles (<see cref="RoomDepth.Sight"/>, #4514).
/// It is a child of Samus. While it is open it suspends some of the
/// room (<see cref="Suspends"/>), and its beam runs its own course (<see cref="StepBeam"/>) whoever has hold of her:
/// it warms up, is looked along while the run action is held, closes once that is let go, and then finishes, which
/// puts the scope away, unless time runs as it would, when it is stranded open and the room stays suspended: the
/// cartridge's G-Mode.
/// </summary>
public partial class SamusXray : Node2D
{
    /// <summary>How far above her middle the scope looks from while she stands, in pixels.</summary>
    [Export]
    public int StandingEyeHeight { get; set; } = 16;

    /// <summary>How far above her middle the scope looks from while she crouches, in pixels.</summary>
    [Export]
    public int CrouchingEyeHeight { get; set; } = 12;

    /// <summary>How far ahead of her middle, the way she faces, the scope looks from, in pixels.</summary>
    [Export]
    public int EyeAhead { get; set; } = 3;

    private Pixels _widening;
    private Pixels _opened;
    private bool _lookedThrough;
    private bool _fullyOpen;
    private int _swing;

    /// <summary>How far the cone's middle has swung from level, in 256ths of a turn: up when negative.</summary>
    public int Swing => _swing;
    private int _halfWidth;
    private Vector2 _eye;
    private bool _facingLeft;

    /// <summary>The terrain it looks over and the tiles (rows and columns) within its reach; none where it sees nothing of the room's tiles.</summary>
    private (Terrain Terrain, Rect2I Tiles)? _sight;

    /// <summary>What it sees of the tiles, laid where they are; and its tint over all it sees: both clipped to its cone.</summary>
    private readonly Node2D _seen = new() { Name = "Seen", LightMask = 0 }, _tint = new() { Name = "Tint", LightMask = 0 };

    /// <inheritdoc/>
    public override void _Ready()
    {
        // The cone drawn on itself is the window the two are shown through, not drawn itself, at sight's own depth over
        // the room's tiles, the rock drawn in front of her too (#4514).
        ClipChildren = ClipChildrenMode.Only;
        (ZAsRelative, ZIndex) = (false, RoomDepth.Sight);
        _seen.Draw += DrawSeen;
        _tint.Draw += () => DrawCone(_tint, new Color(1, 1, 1, 0.35f));
        AddChild(_seen);
        AddChild(_tint);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        // What it sees lies where the room's tiles are shown, thrown with them as the room shakes.
        if (_sight is { } sight)
        {
            _seen.GlobalPosition = sight.Terrain.GlobalPosition;
            _seen.QueueRedraw();
        }
    }

    /// <summary>Whether the scope is being looked through.</summary>
    public bool IsOpen { get; private set; }

    /// <summary>
    /// What the scope suspends of the room: the room's objects, its moving tiles, its colours and what the enemies
    /// launch and leave (<see cref="Stopped"/>), as the cartridge's X-ray disables them apart from holding time
    /// still. They stay suspended until the scope is put away (<see cref="Finish"/>), through a stranded beam and
    /// through doors once its beam is gone.
    /// </summary>
    public const Stopped SuspendedGroups = Stopped.Objects | Stopped.Animations | Stopped.Colours | Stopped.Launched;

    /// <summary>
    /// What the scope suspends of the room now: <see cref="SuspendedGroups"/> from its opening until it is put away,
    /// and <see cref="TimeGroups"/> with them while it holds time still about her own control; nothing otherwise.
    /// </summary>
    public Stopped Suspends { get; private set; }

    /// <summary>What time held still stops besides <see cref="SuspendedGroups"/>: the enemies, her shots and the rest of the room.</summary>
    public const Stopped TimeGroups = Stopped.Enemies | Stopped.PlayerShots | Stopped.Room;

    /// <summary>
    /// Whether the scope holds time still itself, about her own control and not its state's: the cartridge's X-Mode,
    /// in which the scope was taken up on the update a knockback ended, and the knockback's end outranked the scope's
    /// pose. While it does, she answers her input in what she does, but does not move (<see cref="Samus.HoldsOwnMovement"/>).
    /// </summary>
    public bool HoldsTime { get; private set; }

    /// <summary>The updates the beam has still to warm up through, in which the run action is not looked at.</summary>
    private Countdown _warming = Countdown.Over;

    /// <summary>Once the run action has been found let go, how many more updates the beam closes through; none while it is not closing.</summary>
    private int? _closing;

    /// <summary>Whether the beam was looked along on this update: warm, and the run action still held.</summary>
    public bool IsLooking { get; private set; }

    /// <summary>Whether the beam has closed: it finishes on its next step, or as the update begins for the scope that holds her.</summary>
    public bool HasClosed => _closing == 0;

    /// <summary>
    /// Whether the beam finished with time running as it would and so stays open, the room suspended: the
    /// cartridge's direct G-Mode, whose beam cannot end itself until time is held again.
    /// </summary>
    public bool IsStranded { get; private set; }

    /// <summary>
    /// Opens the scope, level, with its cone closed, its beam to warm up, and the room suspended; holding time still
    /// itself where <paramref name="holdsTime"/> (<see cref="HoldsTime"/>).
    /// </summary>
    public void Open(Samus samus, bool holdsTime = false)
    {
        IsOpen = true;
        HoldsTime = holdsTime;
        Suspends = holdsTime ? SuspendedGroups | TimeGroups : SuspendedGroups;
        _warming = Countdown.Of(samus.XrayWarmUpUpdates);
        (_closing, IsStranded, IsLooking) = (null, false, false);
        _widening = Pixels.Zero;
        _opened = Pixels.Zero;
        _lookedThrough = false;
        _fullyOpen = false;
        _swing = 0;
        _halfWidth = 0;
        QueueRedraw();
    }

    /// <summary>
    /// Plays the beam's own step of an update, as her update begins, whoever has hold of her: it warms up, or closes
    /// a little more, or finds the run action let go and begins to close; a beam that has closed finishes, which puts
    /// the scope away if time is held still (<see cref="Finish"/>), and otherwise leaves it stranded open.
    /// </summary>
    public void StepBeam(Samus samus)
    {
        IsLooking = false;
        if (!IsOpen)
            return;
        if (HasClosed)
        {
            // Its last step ends the scope only while time is held still; with time running it stays as it is. Ended
            // so with time held by a refill from her reserves, the scope stands her up beneath it, as the cartridge's
            // end of the scope stands her up in whatever she is doing (the stand-up glitch); and so with time held by
            // the scope itself, about her own control, it stands her up as she is.
            if (!samus.Stops.HasFlag(Stopped.Enemies))
            {
                IsStranded = true;
                return;
            }

            bool heldTime = HoldsTime;
            Finish(samus);
            if (samus.State is RefillingFromReservesState refill)
                refill.StandHerUpBeneath();
            else if (heldTime)
                samus.StandUpAsTheScopeEnds();
            return;
        }

        if (_warming.IsRunning)
        {
            _warming = _warming.Stepped();
            return;
        }

        if (_closing is { } left)
        {
            _closing = left - 1;
            return;
        }

        if (!samus.Input.IsHeld(Actions.Run))
        {
            _closing = samus.XrayClosingUpdates;
            return;
        }

        IsLooking = true;
    }

    /// <summary>Puts the scope away: its beam ends, the room is no longer suspended, and its end is heard.</summary>
    public void Finish(Samus samus)
    {
        if (!IsOpen)
            return;
        (IsOpen, Suspends, IsStranded, _closing, IsLooking, HoldsTime) = (false, Stopped.Nothing, false, null, false, false);
        _warming = Countdown.Over;
        _sight = null;
        samus.Room.Session.Sounds.Request(Sounds.XrayEnd, channel: "samus");
        Redraw();
    }

    /// <summary>
    /// Leaves the room: a stranded beam is gone, its cone with it, and what it suspended stays suspended, as the
    /// cartridge's door turns direct G-Mode into indirect.
    /// </summary>
    public void LeaveRoom()
    {
        if (!IsOpen)
            return;
        (IsOpen, IsStranded, _closing, IsLooking) = (false, false, null, false);
        _warming = Countdown.Over;
        _sight = null;
        Redraw();
    }

    /// <summary>
    /// Plays one update of looking: the cone opens a little more or, once fully open, swings by
    /// <paramref name="swing"/> (up when negative), and what of the room's tiles within its reach sight sees otherwise
    /// is shown inside it. The first update it is looked through it is a ray no wider than a pixel, and it opens from
    /// the next.
    /// </summary>
    public void Look(Samus samus, int swing)
    {
        if (!_lookedThrough)
            _lookedThrough = true;
        else if (_fullyOpen)
        {
            // It swings no further than puts its edge straight up or straight down.
            int furthest = Turns.PerTurn / 4 - _halfWidth;
            _swing = Math.Clamp(_swing + swing, -furthest, furthest);
        }
        else
        {
            // The cone opens faster each update; the update it passes its widest it is held there, and it swings
            // from the next.
            _widening += Pixels.FromNumber(samus.XrayWideningStep);
            _opened += _widening;
            _fullyOpen = _opened.Whole > samus.XrayWidestHalfWidth;
            _halfWidth = Math.Min(samus.XrayWidestHalfWidth, _opened.Whole);
        }
        _facingLeft = samus.Facing == Facing.Left;
        int ahead = _facingLeft ? -EyeAhead : EyeAhead;
        int height = samus.Form == Player.Crouching ? CrouchingEyeHeight : StandingEyeHeight;
        var eye = new PixelPosition(samus.Position.X + Pixels.FromWhole(ahead), samus.Position.Y - Pixels.FromWhole(height));
        _eye = new Vector2(ahead, -height);

        int reach = samus.XrayReach;
        var sweep = new PixelRect(_facingLeft ? eye.X.Whole - reach : eye.X.Whole, eye.Y.Whole - reach, reach, reach * 2);
        // In some rooms the scope shows nothing of the room's blocks: the cone still opens, and that is all.
        if (!samus.Room.ShowsBlocksToSight)
        {
            _sight = null;
            Redraw();
            return;
        }

        Terrain terrain = samus.Room.Terrain;
        int size = terrain.TileSize;
        int left = Math.Max(0, sweep.Left) / size, top = Math.Max(0, sweep.Top) / size;
        _sight = (terrain, new Rect2I(left, top, (sweep.Right + size - 1) / size - left, (sweep.Bottom + size - 1) / size - top));
        Redraw();
    }

    /// <summary>Draws it again: its cone, what it sees and its tint.</summary>
    private void Redraw()
    {
        QueueRedraw();
        _seen.QueueRedraw();
        _tint.QueueRedraw();
    }

    /// <summary>Draws what it sees of the room's tiles, laid where they are, on its part that shows them.</summary>
    private void DrawSeen()
    {
        if (IsOpen && _lookedThrough && _sight is { } sight)
            sight.Terrain.DrawSeen(_seen, sight.Tiles);
    }

    /// <summary>The length of a direction in its own numbers: the peak of the cartridge's fine sine.</summary>
    private const int DirectionLength = 32767;

    /// <summary>A direction at <paramref name="angle"/> below level, as distances ahead and below by the cartridge's fine sine.</summary>
    private static (long Ahead, long Below) Direction(int angle) =>
        (CartridgeAngles.FineSignedSine(angle + Turns.PerTurn / 4), CartridgeAngles.FineSignedSine(angle));

    /// <inheritdoc/>
    public override void _Draw() => DrawCone(this, Colors.White);

    /// <summary>Draws the cone on <paramref name="on"/>, which lies where the scope does, in <paramref name="colour"/>.</summary>
    private void DrawCone(CanvasItem on, Color colour)
    {
        // Nothing is seen until the scope is first looked through.
        if (!IsOpen || !_lookedThrough)
            return;
        float forward = _facingLeft ? -1 : 1;
        (long upperAhead, long upperBelow) = Direction(_swing - _halfWidth);
        (long lowerAhead, long lowerBelow) = Direction(_swing + _halfWidth);
        const float length = 400f / DirectionLength;
        Vector2 upperEnd = _eye + new Vector2(upperAhead * forward, upperBelow) * length;
        // A cone with no width is a ray one pixel wide.
        if (_halfWidth == 0)
        {
            on.DrawLine(_eye, upperEnd, colour, 1);
            return;
        }
        Vector2[] cone =
        [
            _eye,
            upperEnd,
            _eye + new Vector2(lowerAhead * forward, lowerBelow) * length,
        ];
        on.DrawColoredPolygon(cone, colour);
    }
}
