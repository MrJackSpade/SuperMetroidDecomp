using Engine.Actors;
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

    /// <summary>What she is doing.</summary>
    protected internal enum Doing
    {
        /// <summary>She has just been placed, and is asleep from her next turn.</summary>
        Placed,

        /// <summary>A baby was bothered before her first turn, and she is woken from her next.</summary>
        PlacedAndWoken,

        /// <summary>She stands while a timeline plays, out of her shell or back into it, whose cue says what comes next.</summary>
        Posed,

        /// <summary>She sleeps in her shell, which Samus can walk over.</summary>
        Asleep,

        /// <summary>A baby has been bothered, and she starts to come out on her next turn.</summary>
        Woken,

        /// <summary>She shudders up out of the ground.</summary>
        LeavingShell,

        /// <summary>She turns to Samus and goes back into her shell.</summary>
        EnteringShell,

        /// <summary>She spins, and lifts off the ground to where she hovers.</summary>
        RisingToHover,

        /// <summary>She spins about the room, from wall to wall.</summary>
        Hovering,

        /// <summary>Samus rides her, and she climbs high into the room.</summary>
        RisingToPeak,

        /// <summary>She hangs at the top of that climb a while.</summary>
        HoveringAtPeak,

        /// <summary>She falls until she lands.</summary>
        Falling,
    }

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

    /// <summary>What she is doing.</summary>
    private Doing _doing;

    /// <summary>The updates left of her rise to where she hovers, or of her pause at the top of her climb.</summary>
    private Countdown _wait;

    /// <summary>The speed across she gains each update as she hovers; less than nothing for leftward.</summary>
    private Pixels _quickening;

    /// <summary>The part of her that hurts, her hitbox, off until she is awake; null where her scene gives her none.</summary>
    private Collider? _hurts;

    /// <summary>Whether she lies in her shell, asleep or only just woken, so that her babies walk over it.</summary>
    public virtual bool LiesInShell => _doing is Doing.Asleep or Doing.Woken;

    /// <summary>Wakes her, if she is asleep.</summary>
    public virtual void Rouse()
    {
        if (_doing == Doing.Placed)
            _doing = Doing.PlacedAndWoken;
        else if (_doing == Doing.Asleep)
            _doing = Doing.Woken;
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
            _doing = Doing.EnteringShell;
        }
        else if (cue is "rise:left" or "rise:right")
        {
            _doing = Doing.RisingToHover;
            Velocity = Velocity.WithX(Velocity.X.WithWhole(cue == "rise:left" ? -1 : 1));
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
        bool hurts = _doing is Doing.LeavingShell or Doing.RisingToHover or Doing.Hovering or Doing.RisingToPeak
            or Doing.HoveringAtPeak or Doing.Falling;
        if (hurts && _hurts is { Enabled: true } && !Room.Player.IsInvincible)
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.Placed:
                _doing = Doing.Asleep;
                return;

            case Doing.PlacedAndWoken:
                _doing = Doing.Woken;
                return;

            case Doing.Posed:
                return;

            case Doing.Asleep:
                // Her shell is as tall as it stands under Samus, so that she walks over its curve.
                int? surface = ShellSurface(Target.X.Whole - Position.X.Whole);
                SetShellHeight(surface is { } height ? -height : 0);
                if (surface is null || Solid is not { Enabled: true } shell)
                    return;
                PixelRect rider = Room.Player.BodyRect;
                int sunk = rider.Bottom - shell.RoomRect.Top;
                if (sunk > 0 && Room.Player.Position.Y.Whole < Position.Y.Whole)
                    ShiftPlayer(PixelOffset.FromWhole(0, -sunk));
                return;

            case Doing.Woken:
                _doing = Doing.LeavingShell;
                if (_hurts is not null)
                    _hurts.Enabled = true;
                return;

            case Doing.LeavingShell:
                // Every other update of the short count, which a door's scroll starts over.
                if (Room.Session.Clock.ShortUpdates % 2 != 0)
                    return;
                // She shudders up out of the ground a pixel at a time, taking no rider with her: the cartridge moves one
                // standing on her only a pixel to the left, and leaves them a pixel inside her shell, which their own
                // moves then pass through.
                bool ridden = IsRiddenByPlayer(Riding.FeetAbove);
                int shudder = Position.Y.Whole % 2 == 0 ? -1 : 1;
                Position += PixelOffset.FromWhole(shudder, -1);
                if (ridden)
                    ShiftPlayer(PixelOffset.FromWhole(-1, 0));
                SetShellHeight(Values.AwakeHalfHeight);
                if (Room.Mover.MoveAcross(Shell(), Pixels.FromWhole(1), ShellMovesAcross).Blocked)
                    return;
                Play("leave_shell_left", restart: true);
                _doing = Doing.Posed;
                return;

            case Doing.EnteringShell:
                // Her left with Samus in her own pixel, as the cartridge's.
                Play(Position.X.Whole >= Target.X.Whole ? "enter_shell_left" : "enter_shell_right", restart: true);
                _doing = Doing.Posed;
                return;

            case Doing.RisingToHover:
                // She rises alone, as the cartridge moves her past whoever is there, and Samus on her is given the rise
                // to move by; stopped, she is put against what stopped her, and Samus is given nothing.
                bool risen = !Room.Mover.TryDown(Shell(), Pixels.FromWhole(-1), MovesDown, out PixelPosition rise).Blocked;
                Position = rise;
                if (!risen)
                    return;
                if (IsRiddenByPlayer(Riding.FeetAbove))
                    ShiftPlayer(PixelOffset.FromWhole(0, -1));
                if (_wait.IsOver)
                    return;
                _wait = _wait.Stepped();
                if (_wait.IsRunning)
                    return;
                // Leftward with Samus in her own pixel, as the cartridge's.
                _quickening = Position.X.Whole < Target.X.Whole ?Pixels.FromNumber(Values.HoverQuickening) : -Pixels.FromNumber(Values.HoverQuickening);
                Velocity = Velocity.WithX(Pixels.Zero);
                _doing = Doing.Hovering;
                return;

            case Doing.Hovering:
                // Her drift moves her alone, whether a wall stops it or not: it takes no rider with it, and pushes
                // nobody it meets, as the cartridge moves her through whoever stands there.
                bool walled = Room.Mover.TryAcross(Shell(), Velocity.X, ShellMovesAcross, out PixelPosition drift).Blocked;
                Position = drift;
                if (walled)
                {
                    // Off a wall she comes back the other way, by the cartridge's own lopsided arithmetic.
                    Pixels before = Velocity.X;
                    Velocity = Velocity.WithX(Reversed(before));
                    _quickening = Reversed(_quickening);
                    if (before.Whole == -1)
                        _quickening -= Pixels.FromWhole(1);
                    Room.Shake(Values.WallShakeStrength, Values.WallShakeUpdates, ShakeWay.Across, ShakeReach.Tiles);
                    Sound(Values.WallSound);
                    return;
                }

                // Samus landed on her is moved back by the speed she drifted at, as the cartridge moves her, and then
                // rides her up.
                if (IsRiddenByPlayer(Riding.FeetAbove))
                {
                    _doing = Doing.RisingToPeak;
                    ShiftPlayer(new PixelOffset(-Velocity.X, Pixels.Zero));
                }
                Pixels faster = Velocity.X + _quickening;
                if (faster.Whole >= Values.FastestHover || faster.Whole <= -Values.FastestHover)
                    faster = faster.WithWhole(Velocity.X.IsNegative ? -Values.FastestHover : Values.FastestHover);
                Velocity = Velocity.WithX(faster);
                return;

            case Doing.RisingToPeak:
                if (Position.Y.Whole < Values.RiddenPeak)
                {
                    _wait = Countdown.Of(Values.PeakPause);
                    _doing = Doing.HoveringAtPeak;
                    Velocity = Velocity.WithY(Pixels.Zero);
                }
                else if (IsRiddenByPlayer(Riding.FeetAbove))
                {
                    // She climbs through everything and alone, and Samus on her is given the climb to move by.
                    Position += PixelOffset.FromWhole(0, -Values.RiddenClimbSpeed);
                    ShiftPlayer(PixelOffset.FromWhole(0, -Values.RiddenClimbSpeed));
                }
                else
                {
                    _doing = Doing.Falling;
                    Velocity = Velocity.WithY(Pixels.Zero);
                }

                return;

            case Doing.HoveringAtPeak:
                if (_wait.IsOver)
                    return;
                _wait = _wait.Stepped();
                if (_wait.IsOver)
                    _doing = Doing.Falling;
                return;

            case Doing.Falling:
                if (Velocity.Y < Pixels.FromWhole(Values.FastestFall))
                    Velocity = Velocity.WithY(Velocity.Y + Pixels.FromNumber(Values.FallQuickening));
                // She falls by the whole pixels of her speed alone, and moves nobody with her: one standing on her is
                // left to fall by their own weight, and one she falls onto is not pushed.
                bool landed = Room.Mover.TryDown(Shell(), Pixels.FromWhole(Velocity.Y.Whole), MovesDown, out PixelPosition fall).Blocked;
                Position = fall;
                if (!landed)
                    return;

                Play(Velocity.X.IsNegative ? "leave_shell_left" : "leave_shell_right", restart: true);
                _doing = Doing.Posed;
                return;

            default:
                throw new InvalidOperationException($"Undefined Mama Turtle stage {_doing}.");
        }
    }

    /// <summary>Makes her shell, and the part of her that hurts, stand <paramref name="halfHeight"/> pixels each way from her middle.</summary>
    /// <param name="halfHeight">How many pixels; none, or fewer, and her shell stops no one.</param>
    protected virtual void SetShellHeight(int halfHeight)
    {
        if (Solid is not { } shell)
            return;
        shell.Rect = new PixelRect(-shell.Size.X / 2, -halfHeight, shell.Size.X, halfHeight * 2);
        shell.Enabled = halfHeight > 0;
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
