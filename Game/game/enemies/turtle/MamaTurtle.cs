using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The Mama Turtle: asleep in her shell, a rounded hill that Samus and the babies can walk over. Bother one of her
/// babies and she wakes, comes out, and spins about the room, bouncing off the walls. Samus can ride the spinning
/// shell, which then climbs high into the room before falling back.
/// </summary>
/// <remarks>
/// Her timelines are "asleep"; "leave_shell_left" and "leave_shell_right", whose cue "enter_shell" sends her back in;
/// "enter_shell_left" and "enter_shell_right", whose cue "rise:left" or "rise:right" lifts her off spinning that way;
/// and "spinning". Her data gives the height of her shell at each pixel out from her middle under "shell_left" and
/// "shell_right". Her solid collider is her shell and her hitbox the part of her that hurts once she is awake.
/// </remarks>
[ModOverridable]
public partial class MamaTurtle : Enemy
{
    /// <inheritdoc/>
    public override MamaTurtleValues Values => (MamaTurtleValues)base.Values;

    /// <inheritdoc/>
    protected override MamaTurtleValues NewValues() => new();

    /// <summary>What she is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<MamaTurtle> _doing;

    /// <summary>A Mama Turtle, just placed.</summary>
    public MamaTurtle() => _doing = new StateMachine<MamaTurtle>(this, new Placed());

    /// <summary>
    /// How her moves up and down are tried, as the cartridge moves an enemy: only where each would end, and sloped
    /// ground that holds things up by their middle met under her middle alone.
    /// </summary>
    private static readonly MoveOptions MovesDown =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.ClimbUnderMiddle, RestsAgainstSlopes = true };

    /// <summary>
    /// How her push out of her shell and her drift are tried, as the cartridge moves an enemy across: only where each
    /// would end, and sloped ground that holds things up by their middle no part of it.
    /// </summary>
    private static readonly MoveOptions ShellMovesAcross =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.IgnoreMiddleHeld };

    /// <summary>How high her shell stands at each pixel from her middle to the left, her middle first, in pixels and negative.</summary>
    private readonly List<int> _shellLeft = [];

    /// <summary>How high her shell stands at each pixel to the right of her middle, the first of them first, in pixels and negative.</summary>
    private readonly List<int> _shellRight = [];

    /// <summary>The updates left of her rise to where she hovers, or of her pause at the top of her climb.</summary>
    private Countdown _wait;

    /// <summary>The speed across she gains each update as she hovers; less than nothing for leftward.</summary>
    private Pixels _quickening;

    /// <summary>The part of her that hurts, her hitbox, off until she is awake; null where her scene gives her none.</summary>
    private Collider? _hurts;

    /// <summary>Whether she lies in her shell, asleep or only just woken, so that her babies walk over it.</summary>
    public virtual bool LiesInShell => _doing.Current is Asleep or Woken;

    /// <summary>Wakes her, if she is asleep.</summary>
    public virtual void Rouse()
    {
        if (_doing.Current is Placed)
            _doing.ChangeTo(new PlacedAndWoken());
        else if (_doing.Current is Asleep)
            _doing.ChangeTo(new Woken());
    }

    /// <summary>
    /// How high her shell stands above her middle, in pixels and negative, under something <paramref name="across"/>
    /// pixels to the right of her middle; null beyond the shell's edge.
    /// </summary>
    /// <param name="across">How far right of her middle, in pixels; less than nothing for left.</param>
    /// <returns>How far from her middle the shell's top is there; none past the shell's edge.</returns>
    public virtual int? ShellSurface(int across)
    {
        int distance = Math.Abs(across);
        if (distance >= _shellLeft.Count)
            return null;
        return across > 0 ? _shellRight[distance - 1] : _shellLeft[distance];
    }

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _shellLeft.Clear();
        _shellLeft.AddRange(Values.ShellLeft);
        _shellRight.Clear();
        _shellRight.AddRange(Values.ShellRight);
        // Under her middle and to its left a height is read at the distance itself; to the right at one less, as the
        // cartridge's two tables are read. So the right has one height fewer than the left.
        if (_shellLeft.Count == 0 || _shellRight.Count != _shellLeft.Count - 1)
            throw new InvalidDataException("The mama turtle must be given at least one shell height to the left, and one fewer to the right than to the left.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play("asleep");
        _hurts = EntityNode.CollidersOf(this).FirstOrDefault(collider => collider.Role == ColliderRole.Hitbox);
        if (_hurts is not null)
            _hurts.Enabled = false;
        SetShellHeight(0);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "enter_shell")
        {
            _doing.ChangeTo(new EnteringShell());
        }
        else if (cue is "rise:left" or "rise:right")
        {
            _doing.ChangeTo(new RisingToHover());
            Velocity = Velocity.WithX(Velocity.X.WithWhole(cue == "rise:left" ? -Values.RiseDriftSpeed : Values.RiseDriftSpeed));
            _wait = Countdown.Of(Values.RiseUpdates);
            Play("spinning", restart: true);
        }
        else
            base.OnCue(cue);
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // Asleep she hurts nobody; awake, only her hitbox does, and only while she leaves her shell or is out of it
        // and moving: not while she poses or turns to go back in.
        bool hurts = _doing.Current is LeavingShell or RisingToHover or Hovering or RisingToPeak or HoveringAtPeak or Falling;
        if (hurts && _hurts is { Enabled: true } && !Room.Player.IsInvincible)
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void Behave() => _doing.Step();

    /// <summary>She has just been placed, and is asleep from her next turn.</summary>
    private sealed class Placed : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            return new Asleep();
        }
    }

    /// <summary>A baby was bothered before her first turn, and she is woken from her next.</summary>
    private sealed class PlacedAndWoken : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            return new Woken();
        }
    }

    /// <summary>She stands while a timeline plays, out of her shell or back into it, whose cue says what comes next.</summary>
    private sealed class Posed : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            return this;
        }
    }

    /// <summary>She sleeps in her shell, which Samus can walk over.</summary>
    private sealed class Asleep : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            // Her shell is as tall as it stands under Samus, so that she walks over its curve.
            int? surface = mama.ShellSurface(mama.Target.X.Whole - mama.Position.X.Whole);
            mama.SetShellHeight(surface is { } height ? -height : 0);
            if (surface is null || mama.Solid is not { Enabled: true } shell)
                return this;
            PixelRect rider = mama.Room.Player.BodyRect;
            int sunk = rider.Bottom - shell.RoomRect.Top;
            if (sunk > 0 && mama.Room.Player.Position.Y.Whole < mama.Position.Y.Whole)
                mama.ShiftPlayer(PixelOffset.FromWhole(0, -sunk));
            return this;
        }
    }

    /// <summary>A baby has been bothered, and she starts to come out on her next turn.</summary>
    private sealed class Woken : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            if (mama._hurts is not null)
                mama._hurts.Enabled = true;
            return new LeavingShell();
        }
    }

    /// <summary>She shudders up out of the ground.</summary>
    private sealed class LeavingShell : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            // Every other update of the short count, which a door's scroll starts over.
            if (mama.Room.Clock.ShortUpdates % mama.Values.ShudderEvery != 0)
                return this;

            // She shudders up out of the ground a pixel at a time, taking no rider with her: the cartridge moves one
            // standing on her only a pixel to the left, and leaves them a pixel inside her shell, which their own
            // moves then pass through.
            bool ridden = mama.IsRiddenByPlayer(Riding.FeetAbove);
            int shudder = mama.Position.Y.Whole % 2 == 0 ? -mama.Values.ShudderAcross : mama.Values.ShudderAcross;
            mama.Position += PixelOffset.FromWhole(shudder, -mama.Values.ShudderRise);
            if (ridden)
                mama.ShiftPlayer(PixelOffset.FromWhole(-mama.Values.ShudderRiderShift, 0));
            mama.SetShellHeight(mama.Values.AwakeHalfHeight);
            if (mama.Room.Mover.MoveAcross(mama.Shell(), Pixels.FromWhole(1), ShellMovesAcross).Blocked)
                return this;
            mama.Play("leave_shell_left", restart: true);
            mama._doing.ChangeTo(new Posed());
            return mama._doing.Current;
        }
    }

    /// <summary>She turns to Samus and goes back into her shell.</summary>
    private sealed class EnteringShell : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            // Her left with Samus in her own pixel, as the cartridge's.
            mama.Play(mama.Position.X.Whole >= mama.Target.X.Whole ? "enter_shell_left" : "enter_shell_right", restart: true);
            mama._doing.ChangeTo(new Posed());
            return mama._doing.Current;
        }
    }

    /// <summary>She spins, and lifts off the ground to where she hovers.</summary>
    private sealed class RisingToHover : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            // She rises alone, as the cartridge moves her past whoever is there, and Samus on her is given the rise
            // to move by; stopped, she is put against what stopped her, and Samus is given nothing.
            bool risen = !mama.Room.Mover.TryDown(mama.Shell(), Pixels.FromWhole(-mama.Values.HoverRiseSpeed), MovesDown, out PixelPosition rise).Blocked;
            mama.Position = rise;
            if (!risen)
                return this;
            if (mama.IsRiddenByPlayer(Riding.FeetAbove))
                mama.ShiftPlayer(PixelOffset.FromWhole(0, -mama.Values.HoverRiseSpeed));
            if (mama._wait.IsOver)
                return this;
            mama._wait = mama._wait.Stepped();
            if (mama._wait.IsRunning)
                return this;

            // Leftward with Samus in her own pixel, as the cartridge's.
            Pixels quickening = Pixels.FromNumber(mama.Values.HoverQuickening);
            mama._quickening = mama.Position.X.Whole < mama.Target.X.Whole ? quickening : -quickening;
            mama.Velocity = mama.Velocity.WithX(Pixels.Zero);
            return new Hovering();
        }
    }

    /// <summary>She spins about the room, from wall to wall.</summary>
    private sealed class Hovering : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            // Her drift moves her alone, whether a wall stops it or not: it takes no rider with it, and pushes
            // nobody it meets, as the cartridge moves her through whoever stands there.
            bool walled = mama.Room.Mover.TryAcross(mama.Shell(), mama.Velocity.X, ShellMovesAcross, out PixelPosition drift).Blocked;
            mama.Position = drift;
            if (walled)
            {
                // Off a wall she comes back the other way, by the cartridge's own lopsided arithmetic.
                Pixels before = mama.Velocity.X;
                mama.Velocity = mama.Velocity.WithX(mama.Reversed(before));
                mama._quickening = mama.Reversed(mama._quickening);
                if (before.Whole == -1)
                    mama._quickening -= Pixels.FromWhole(1);
                mama.Room.Shake(mama.Values.WallShakeStrength, mama.Values.WallShakeUpdates, ShakeWay.Across, ShakeReach.Tiles);
                mama.Sound(mama.Values.WallSound);
                return this;
            }

            // Samus landed on her is moved back by the speed she drifted at, as the cartridge moves her, and then
            // rides her up.
            bool ridden = mama.IsRiddenByPlayer(Riding.FeetAbove);
            if (ridden)
                mama.ShiftPlayer(new PixelOffset(-mama.Velocity.X, Pixels.Zero));
            Pixels faster = mama.Velocity.X + mama._quickening;
            if (faster.Whole >= mama.Values.FastestHover || faster.Whole <= -mama.Values.FastestHover)
                faster = faster.WithWhole(mama.Velocity.X.IsNegative ? -mama.Values.FastestHover : mama.Values.FastestHover);
            mama.Velocity = mama.Velocity.WithX(faster);
            return ridden ? new RisingToPeak() : this;
        }
    }

    /// <summary>Samus rides her, and she climbs high into the room.</summary>
    private sealed class RisingToPeak : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            if (mama.Position.Y.Whole < mama.Values.RiddenPeak)
            {
                mama._wait = Countdown.Of(mama.Values.PeakPause);
                mama.Velocity = mama.Velocity.WithY(Pixels.Zero);
                return new HoveringAtPeak();
            }

            if (mama.IsRiddenByPlayer(Riding.FeetAbove))
            {
                // She climbs through everything and alone, and Samus on her is given the climb to move by.
                mama.Position += PixelOffset.FromWhole(0, -mama.Values.RiddenClimbSpeed);
                mama.ShiftPlayer(PixelOffset.FromWhole(0, -mama.Values.RiddenClimbSpeed));
                return this;
            }

            mama.Velocity = mama.Velocity.WithY(Pixels.Zero);
            return new Falling();
        }
    }

    /// <summary>She hangs at the top of that climb a while.</summary>
    private sealed class HoveringAtPeak : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            if (mama._wait.IsOver)
                return this;
            mama._wait = mama._wait.Stepped();
            return mama._wait.IsOver ? new Falling() : this;
        }
    }

    /// <summary>She falls until she lands.</summary>
    private sealed class Falling : State<MamaTurtle>
    {
        /// <inheritdoc/>
        public override State<MamaTurtle> Step(MamaTurtle mama)
        {
            if (mama.Velocity.Y < Pixels.FromWhole(mama.Values.FastestFall))
                mama.Velocity = mama.Velocity.WithY(mama.Velocity.Y + Pixels.FromNumber(mama.Values.FallQuickening));

            // She falls by the whole pixels of her speed alone, and moves nobody with her: one standing on her is
            // left to fall by their own weight, and one she falls onto is not pushed.
            bool landed = mama.Room.Mover.TryDown(mama.Shell(), Pixels.FromWhole(mama.Velocity.Y.Whole), MovesDown, out PixelPosition fall).Blocked;
            mama.Position = fall;
            if (!landed)
                return this;
            mama.Play(mama.Velocity.X.IsNegative ? "leave_shell_left" : "leave_shell_right", restart: true);
            mama._doing.ChangeTo(new Posed());
            return mama._doing.Current;
        }
    }

    /// <summary>
    /// Makes her shell, and the part of her that hurts, stand <paramref name="halfHeight"/> pixels each way from her
    /// middle. A shell of no height is the one row at her middle, and stops whoever comes down onto it all the same, as the
    /// cartridge's solid enemy of no radius does: her shell is solid throughout, its radius only changing ($A2:8E1F).
    /// </summary>
    /// <param name="halfHeight">How many pixels; fewer than none, and her shell stops no one.</param>
    protected virtual void SetShellHeight(int halfHeight)
    {
        if (Solid is not { } shell)
            return;
        shell.Rect = new PixelRect(-shell.Size.X / 2, -halfHeight, shell.Size.X, Math.Max(halfHeight * 2, 1));
        shell.Enabled = halfHeight >= 0;
    }

    /// <summary>Her shell, which she meets the room's blocks with: she has no other body.</summary>
    /// <returns>The collider; a turtle with none is an error.</returns>
    protected virtual Collider Shell() => Solid ?? throw new InvalidOperationException($"The Mama Turtle \"{Name}\" has no shell collider.");

    /// <summary>A speed turned round as the cartridge turns it: its whole pixels complemented and its fine part negated.</summary>
    /// <param name="speed">Her speed across, or what it gains, in pixels an update.</param>
    /// <returns>The speed the other way.</returns>
    protected virtual Pixels Reversed(Pixels speed) =>
        Pixels.FromParts(~speed.Whole, (Pixels.FractionsPerPixel - speed.Fraction) % Pixels.FractionsPerPixel);
}
