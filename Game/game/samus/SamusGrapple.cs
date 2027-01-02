using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// Samus's grapple beam: a line fired the way she aims that reaches out until it finds something to latch onto, runs
/// out of reach, or meets a wall. Latched, it holds her while she swings: the swing is the line's
/// (<see cref="Swinging"/>), and her swinging pose is her <see cref="GrapplingState"/>. It is a child of Samus, and
/// what it latches onto it asks only through <see cref="ILatchable"/> and the terrain's block rules, and of each thing it meets a
/// mod may answer otherwise (<see cref="Decisions.GrappleAttaches"/>).
/// </summary>
/// <remarks>
/// Reaching out, it goes as the cartridge's does. The update it is fired on only begins it. On each update after, with
/// the attack still held, its length is counted on by a set amount, and at its reach it is given up; what can be
/// latched or is hurt by it is looked for at its end as it stands, and an enemy it neither holds nor destroys stops
/// it there; then its end moves in equal substeps, a quarter of
/// its speed each, and the block at the end is asked after each: one that holds the line takes it at once, but one
/// that only stops it gives the line up only if it is the last substep's, so a thin wall crossed within an update
/// does not stop it. A line given up while reaching out ends on the update after, when its end is heard. While it is
/// out her beams' colours are those of the beams its data names, and her own again as it ends.
/// <para>
/// Before each of those steps the line looks at her, as the cartridge's looks at her pose (<c>$9B:B861</c>). In a
/// state it cannot reach out of it ends at once. Aiming or facing another way than it was fired, it is fired
/// afresh that way if it was fired within the last few updates (<see cref="RefireUpdates"/>), its end heard and
/// then its firing, and ends at once if it was fired longer ago.
/// </para>
/// <para>
/// It is shown by the cartridge's own pictures, in her colours, in front of every tile of the room: a chain of the line's pictures from where it leaves
/// her toward its end, one for every so many pixels of its counted length and at least one, each showing the
/// picture before its neighbour's in a pattern that steps on as one; and its end's picture at its end, stepping
/// through its own. The line's pictures are of a straight line and of a diagonal one, and which of the two shows, and how
/// it is turned, is by the line's angle (#5506). Nothing of it shows on the update it is given up or let go. Its
/// drawing is a class of its own (<see cref="GrappleLineDrawing"/>), which the line tells what to show.
/// </para>
/// </remarks>
public partial class SamusGrapple : Node2D
{
    /// <summary>Whose line it is, from the first firing or the first asking to drop her; null before.</summary>
    private Samus? _samus;

    /// <summary>What the line is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<SamusGrapple> _phase;

    /// <summary>Samus, as the step of the line's stage is given her this update.</summary>
    private Samus _firer = null!;

    /// <summary>Makes it, in the first of its stages.</summary>
    public SamusGrapple()
    {
        _phase = new StateMachine<SamusGrapple>(this, new Inactive());
        _drawing = new GrappleLineDrawing(this);
    }

    /// <summary>Where the line's end is in the room: as it reached out, or in the middle of the block it holds.</summary>
    private PixelPosition _tip;

    /// <summary>The way the line was fired across: -1 for left, 1 for right, 0 for neither.</summary>
    private int _across;

    /// <summary>The way the line was fired down: -1 for up, 1 for down, 0 for neither.</summary>
    private int _down;

    /// <summary>The way she faced as the line was fired: a line fired straight up or down is another line facing the other way.</summary>
    private Facing _firedFacing;

    /// <summary>How many more of the line's steps find it still fired lately enough to be fired afresh.</summary>
    private int _refireLeft;

    /// <summary>Where the line leaves her, from her place, as it was fired.</summary>
    private PixelOffset _fromHer;

    /// <summary>How far the line's end has moved from where it left her, its part of a pixel kept.</summary>
    private PixelOffset _reached;

    /// <summary>The line's length as it is counted while it reaches out.</summary>
    private int _length;

    /// <summary>
    /// The update on which the line's step was spent by something else: its firing, which only begins it, or its being
    /// let go. The line's own step is not played on that update.
    /// </summary>
    private long _spentOn = -1;

    /// <summary>The update the line's own step was last played on: it is played once an update.</summary>
    private long _steppedOn = -1;

    /// <summary>What the line holds that is no block, an enemy say, which is told as it is let go; null for a block or nothing.</summary>
    private ILatchable? _held;

    /// <summary>The block of the terrain the line holds; null where it holds none.</summary>
    private Block? _heldBlock;

    /// <summary>Where the line met terrain it holds only by a mod's answer, which it holds for as long as that is solid; null where it holds none.</summary>
    private PixelRect? _heldTerrain;

    /// <summary>What draws the line: its pictures, from where it leaves her to its end.</summary>
    private readonly GrappleLineDrawing _drawing;

    /// <summary>Whether the line is out: reaching, given up and not yet ended, or latched.</summary>
    public bool IsOut => _phase.Current is not Inactive;

    /// <summary>Whether the line has hold of something.</summary>
    public bool IsLatched => _phase.Current is Latched;

    /// <summary>Whether the flare where the line leaves her shows: while it reaches out and while it holds, and not on the update a line given up ends.</summary>
    public bool ShowsFlare => _phase.Current is Firing or Latched;

    /// <summary>Where the line holds, when latched.</summary>
    public PixelPosition Anchor => _held?.LatchPoint ?? _tip;

    /// <summary>Whether what the line holds is a block, or other terrain, and not an enemy.</summary>
    public bool HoldsBlock => _heldBlock is not null || _heldTerrain is not null;

    /// <summary>Where the line's end is drawn: where it holds, when latched, and where it has reached otherwise.</summary>
    internal PixelPosition LineEnd => IsLatched ? Anchor : _tip;

    /// <summary>
    /// The line as it shows now, from where it leaves her to its end, in the room's pixels; null while none shows. What
    /// draws it otherwise than by its pictures (a bolt of lightning, #3999) lays itself along it.
    /// </summary>
    internal (PixelPosition From, PixelPosition To)? ShownLine => _drawing.Shown;

    /// <summary>The line's length as it was counted when it took hold.</summary>
    public int Length => _length;

    /// <summary>Takes its values from Samus's data.</summary>
    /// <param name="data">The grapple's values, its swing's and its line's pictures among them.</param>
    /// <exception cref="InvalidDataException">The values cannot be used.</exception>
    public void ReadValues(SamusGrappleData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        _values = data;
        _swing = GrappleSwingRules.From(data.Swing);
        _drawing.ReadPictures(data.Line);
    }

    /// <summary>
    /// The line's angle step, clockwise from straight up as her place lies from what holds it, and its length, as
    /// the state that holds her by it has them: its pictures go by these.
    /// </summary>
    /// <param name="angleStep">The angle in 256ths of a turn; one past a whole turn is brought within it.</param>
    /// <param name="length">The length in pixels; with none only the line's end is shown.</param>
    public void ShowLineAs(int angleStep, int length) => _drawing.ShowAs(angleStep, length);

    /// <summary>
    /// Fires the line the way <paramref name="samus"/> aims, if it is not already out and has no drop of her still
    /// to make (<see cref="Drop"/>). It begins to reach out on the next update.
    /// </summary>
    /// <param name="samus">Samus, from whose arm it goes.</param>
    public void Fire(Samus samus)
    {
        if (!IsOut && !_standsHerAsItEnds)
            Begin(samus);
    }

    /// <summary>
    /// Has the line drop <paramref name="samus"/>, as the cartridge's enemies ask of it whether a line is out or
    /// none (they set its step to <c>$9B:C8C5</c>): a line that is out stays as it is for this update, and on her
    /// next the line ends, heard as any line's end is, and she is stood where she is
    /// (<see cref="StandWhereSheIs"/>).
    /// </summary>
    /// <param name="samus">Samus, dropped on her next update whatever she is then doing.</param>
    public void Drop(Samus samus)
    {
        _samus = samus;
        _standsHerAsItEnds = true;
        EndOnNextUpdate();
    }

    /// <summary>Begins a line the way <paramref name="samus"/> aims, from nothing: it reaches out from the next update.</summary>
    /// <param name="samus">Samus, whose beams take the firing line's colours and whose flight off a swing it ends.</param>
    private void Begin(Samus samus)
    {
        _samus = samus;
        (_across, _down) = samus.AimDirection;
        _firedFacing = samus.Facing;
        _refireLeft = RefireUpdates;
        _fromHer = samus.GrapplePoint - samus.Position;
        _tip = samus.GrapplePoint;
        _reached = PixelOffset.Zero;
        _length = 0;
        _standsHerAsItEnds = false;
        _phase.ChangeTo(new Firing());
        _spentOn = samus.Room.UpdateNumber;

        // A line fired out of the flight off a swing let go of in her own pose ends that flight at once: her pose's
        // own movement moves her on this update, as the cartridge's firing gives her movement back to her pose.
        if (samus.MovedInsteadBy is GrappleReleaseBeneathAPose)
            samus.MovedInsteadBy = null;

        // Its pictures start over: the pattern's first holds an update longer than the rest, as the first drawing
        // of a line only takes the pattern up. Its angle is that of her place from where it is headed.
        _drawing.StartOver();
        ShowLineAs(CartridgeAngles.AngleClockwiseFromUp(-_across, -_down), 0);
        samus.Room.Sounds.Request(Sounds.GrappleFire, channel: "weapons", priority: SoundPriority.WhenIdle);

        // Its firing, like a beam shot's, takes back the asking again of a charge's sound.
        samus.ForgetChargingSoundResume();
        samus.Colours.ShowBeams(samus.Colours.BeamsOf(FiringBeams));
    }

    /// <summary>
    /// Fires the line from a pose that aims nowhere, as a turn holding a shot handed out of a moonwalk is: as the
    /// cartridge's does, it is given up as it is begun, reaches out nowhere, and ends on the next update, heard as any
    /// line's end.
    /// </summary>
    /// <param name="samus">Samus in the turn; with a line of hers out nothing happens.</param>
    public void FireAimingNowhere(Samus samus)
    {
        if (IsOut)
            return;
        _samus = samus;
        _spentOn = samus.Room.UpdateNumber;
        _phase.ChangeTo(new CancelPending());
    }

    /// <summary>Lets go of whatever the line holds and draws it in. Its end is heard whenever it was out, latched or not.</summary>
    public void Release()
    {
        if (IsOut && _samus is not null)
        {
            _samus.Room.Sounds.Request(Sounds.GrappleRelease, channel: "weapons", priority: SoundPriority.Essential);
            _samus.ShowBeamColours();
        }

        _held?.Unlatched();
        _held = null;
        if (_heldBlock is not null && _samus is not null)
            _samus.Room.Terrain.LetGoOf(_heldBlock);
        (_heldBlock, _heldTerrain) = (null, null);
        Swinging = null;
        _phase.ChangeTo(new Inactive());
    }

    /// <summary>
    /// Plays what of the line comes once she has moved: its end takes up the pickups in its reach, and the line is
    /// drawn from where she now is. Its own step, the reaching out and the taking hold, is played before the enemies
    /// act (<see cref="StepBeforeEnemies"/>).
    /// </summary>
    /// <param name="samus">Samus where this update's move left her.</param>
    public void Step(Samus samus)
    {
        ForgetSwingNotTaken(samus);
        TakePickups(samus);
        _drawing.Show(samus);
    }

    /// <summary>
    /// While the line is out its end takes up every pickup that lies within its reach of it, across and down, once
    /// the pickup has lain its delay. A pickup is judged as its own turn of this update will find it: a turn older,
    /// and not at all on the update its time ends.
    /// </summary>
    /// <param name="samus">Samus, whose room's pickups are gone through.</param>
    private void TakePickups(Samus samus)
    {
        if (!IsOut)
            return;
        PixelPosition end = Anchor;
        foreach (Pickup pickup in samus.Room.Pickups.ToList())
        {
            int left = pickup.UpdatesLeft - 1;
            if (left <= 0 || left >= pickup.Type.LastsUpdates - PickupDelay)
                continue;
            if (Math.Abs(pickup.Position.X.Whole - end.X.Whole) < PickupReach && Math.Abs(pickup.Position.Y.Whole - end.Y.Whole) < PickupReach)
                pickup.Collect();
        }
    }

    /// <summary>
    /// Plays the line's own update, once an update, in the first part of hers, before her weapons fire and before the
    /// enemies act, from where her last move left her: as the cartridge plays the grapple's step in her input's part
    /// of the update. Reaching out, it is counted on, looks at its end for what it can latch or hurt, and moves its
    /// end in substeps, asking the block there after each. Letting go of the attack, its reach, or a block that stops
    /// it at the last substep gives it up, and it ends on the update after.
    /// </summary>
    /// <param name="samus">Samus, before this update moves her.</param>
    public void StepBeforeEnemies(Samus samus)
    {
        _firer = samus;
        // The update a line is fired on only begins it, and one let go on this update ends on the next.
        long update = samus.Room.UpdateNumber;
        if (_spentOn == update || _steppedOn == update)
            return;
        _steppedOn = update;

        _phase.Step();
    }

    /// <summary>Not out.</summary>
    private sealed class Inactive : State<SamusGrapple>
    {
        /// <inheritdoc/>
        public override State<SamusGrapple> Step(SamusGrapple grapple)
        {
            Samus samus = grapple._firer;
            // Asked to drop her with no line out, it drops her all the same, and is heard as a line's end is. In a kind
            // of movement that gives the line up the drop is only the line's end: the cartridge puts its plain end in
            // place of the drop before the drop is played, and stands her nowhere ($9B:B870, $90:DDB6, $9B:C856).
            if (grapple._standsHerAsItEnds)
            {
                samus.Room.Sounds.Request(Sounds.GrappleRelease, channel: "weapons", priority: SoundPriority.Essential);
                if (CannotReachOutOf(samus.State))
                    grapple._standsHerAsItEnds = false;
                else
                    grapple.StandWhereSheIs(samus);
            }

            return grapple._phase.Current;
        }
    }

    /// <summary>Reaching out.</summary>
    private sealed class Firing : State<SamusGrapple>
    {
        /// <inheritdoc/>
        public override State<SamusGrapple> Step(SamusGrapple grapple)
        {
            Samus samus = grapple._firer;
            grapple.ReachOut(samus);
            return grapple._phase.Current;
        }
    }

    /// <summary>Given up while reaching out: it ends on the next update.</summary>
    private sealed class CancelPending : State<SamusGrapple>
    {
        /// <inheritdoc/>
        public override State<SamusGrapple> Step(SamusGrapple grapple)
        {
            Samus samus = grapple._firer;
            grapple.Release();
            if (grapple._standsHerAsItEnds)
                grapple.StandWhereSheIs(samus);
            if (grapple._dropsHerAsItEnds)
                grapple.DropHer(samus);
            return grapple._phase.Current;
        }
    }

    /// <summary>Holding something.</summary>
    private sealed class Latched : State<SamusGrapple>
    {
        /// <inheritdoc/>
        public override State<SamusGrapple> Step(SamusGrapple grapple)
        {
            Samus samus = grapple._firer;
            // A block that has broken away holds nothing, nor does anything else that is gone.
            if (grapple._heldBlock is { Broken: true } || grapple._held is HeldThing { IsGone: true }
                || (grapple._heldTerrain is { } ground && !samus.Room.Terrain.IsSolidIn(ground, SlopeTreatment.Wall)))
                grapple.Release();
            else if (grapple.Swinging is { } swing && samus.State is not GrapplingState)
                grapple.SwingHerAsSheIs(samus, swing);
            return grapple._phase.Current;
        }
    }

    /// <summary>Takes hold of something and hands Samus to her swing.</summary>
    /// <param name="samus">Samus, who swings from the line, is held in place by it, or hangs in the claws that hold her.</param>
    /// <param name="held">What it takes hold of; null where that is a block.</param>
    /// <param name="block">The block it takes hold of; null where that is none.</param>
    /// <param name="terrain">Where it met terrain that is no block to latch onto, by a mod's answer; null where it did not.</param>
    private void Latch(Samus samus, ILatchable? held, Block? block, PixelRect? terrain = null)
    {
        _held = held;
        (_heldBlock, _heldTerrain) = (block, terrain);
        _phase.ChangeTo(new Latched());
        held?.Latched(_tip);
        if (block is not null)
            samus.Room.Terrain.LatchedOnto(block);
        samus.Room.Sounds.Request(Sounds.GrappleLatch, channel: "weapons");
        // Seized, she holds the line but hangs where she is held. Otherwise the way the line was fired and what she
        // was doing say whether she swings from it or is held in place: moving up or down she always swings; else
        // she swings only from a line fired upward, and one fired level or downward holds her as she stands or
        // crouches.
        if (samus.State is GrabbedState)
        {
            return;
        }

        // The line's end is reckoned now, from where she is; she is its own only once she has moved as she was on
        // this update, as the cartridge takes up the swing's pose where its poses change, after her movement: the
        // enemies of this update meet her where she was, and her own move leaves her its part of a pixel.
        bool swings = !samus.Velocity.Y.IsZero || _down < 0;
        if (swings)
        {
            Swinging = new GrappleSwing(Swing, samus, Anchor, HoldsBlock, samus.Position, _length);
            samus.Interrupt(_swingAsked = GrapplingState.Of(samus));
        }
        else
        {
            samus.Interrupt(GrappleLockedState.Of(samus, samus.State is CrouchingState, samus.Position));
        }
    }
}
