using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// Samus's X-ray scope: a cone of sight from her visor that opens as she holds it, swings up and down, and shows the
/// hidden blocks it passes over for what they are. It is a child of Samus. While it is open it suspends some of the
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
        samus.Room.Session.Sounds.Request(Sounds.XrayEnd, channel: "samus");
        QueueRedraw();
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
        QueueRedraw();
    }

    /// <summary>
    /// Plays one update of looking: the cone opens a little more or, once fully open, swings by
    /// <paramref name="swing"/> (up when negative), and every hidden block inside it that sight reveals is shown. The
    /// first update it is looked through it is a ray no wider than a pixel, and it opens from the next.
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
        int forward = _facingLeft ? -1 : 1;
        var sweep = new PixelRect(_facingLeft ? eye.X.Whole - reach : eye.X.Whole, eye.Y.Whole - reach, reach, reach * 2);
        // In some rooms the scope shows nothing of the room's blocks: the cone still opens, and that is all.
        if (!samus.Room.ShowsBlocksToSight)
        {
            QueueRedraw();
            return;
        }

        Terrain terrain = samus.Room.Terrain;
        foreach (Block block in terrain.BlocksIn(sweep))
        {
            if (!block.Hidden || !block.Type.RevealedBySight)
                continue;
            long across = (block.Rect.Left + block.Rect.Width / 2 - eye.X.Whole) * forward;
            long down = block.Rect.Top + block.Rect.Height / 2 - eye.Y.Whole;
            if (IsInCone(across, down))
                terrain.RevealBySight(block.Rect);
        }

        // The plain tiles the scope looks through too: those whose middles its cone covers.
        int size = terrain.TileSize;
        for (int y = Math.Max(0, sweep.Top / size * size); y < sweep.Bottom; y += size)
        {
            for (int x = Math.Max(0, sweep.Left / size * size); x < sweep.Right; x += size)
            {
                if (IsInCone((long)(x + size / 2 - eye.X.Whole) * forward, y + size / 2 - eye.Y.Whole))
                    terrain.SeeTileAt(x, y);
            }
        }

        QueueRedraw();
    }

    /// <summary>
    /// Whether a point lies inside the cone, given how far ahead of and below the eye it is: no more than half a pixel
    /// outside either edge and not behind the eye, so a cone with no width is a ray a pixel wide.
    /// </summary>
    private bool IsInCone(long ahead, long below)
    {
        (long upperAhead, long upperBelow) = Direction(_swing - _halfWidth);
        (long lowerAhead, long lowerBelow) = Direction(_swing + _halfWidth);
        return upperAhead * below - upperBelow * ahead >= -HalfPixel
            && ahead * lowerBelow - below * lowerAhead >= -HalfPixel
            && ahead * (upperAhead + lowerAhead) + below * (upperBelow + lowerBelow) >= 0;
    }

    /// <summary>The length of a direction in its own numbers: the peak of the cartridge's fine sine.</summary>
    private const int DirectionLength = 32767;

    /// <summary>Half a pixel in a direction's own numbers, against which a point is measured beside an edge.</summary>
    private const int HalfPixel = (DirectionLength + 1) / 2;

    /// <summary>A direction at <paramref name="angle"/> below level, as distances ahead and below by the cartridge's fine sine.</summary>
    private static (long Ahead, long Below) Direction(int angle) =>
        (CartridgeAngles.FineSignedSine(angle + Turns.PerTurn / 4), CartridgeAngles.FineSignedSine(angle));

    /// <inheritdoc/>
    public override void _Draw()
    {
        // Nothing is seen until the scope is first looked through.
        if (!IsOpen || !_lookedThrough)
            return;
        float forward = _facingLeft ? -1 : 1;
        (long upperAhead, long upperBelow) = Direction(_swing - _halfWidth);
        (long lowerAhead, long lowerBelow) = Direction(_swing + _halfWidth);
        const float length = 400f / DirectionLength;
        var colour = new Color(1, 1, 1, 0.35f);
        Vector2 upperEnd = _eye + new Vector2(upperAhead * forward, upperBelow) * length;
        // A cone with no width is a ray one pixel wide.
        if (_halfWidth == 0)
        {
            DrawLine(_eye, upperEnd, colour, 1);
            return;
        }
        Vector2[] cone =
        [
            _eye,
            upperEnd,
            _eye + new Vector2(lowerAhead * forward, lowerBelow) * length,
        ];
        DrawColoredPolygon(cone, colour);
    }
}
