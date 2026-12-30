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

/// <content>
/// The swing a latched line holds her in.
/// </content>
public partial class SamusGrapple
{
    /// <summary>The numbers of the swing, read with her values; null before.</summary>
    private GrappleSwingRules? _swing;

    /// <summary>The numbers of the swing a latched line holds her in.</summary>
    public GrappleSwingRules Swing => _swing ?? throw new InvalidOperationException("The grapple beam's values were not read.");

    /// <summary>
    /// The swing the line holds her in, from the update it takes hold to swing her until it ends or comes to a stop
    /// that holds her in place; none otherwise. In her swinging pose it is her state's to play; in any other, as when a
    /// knockback's end gave her its pose on the update the line took hold, the line plays it on her itself.
    /// </summary>
    public GrappleSwing? Swinging { get; private set; }

    /// <summary>
    /// Her swinging pose, as the line asked it on the update it took hold, until that update has been played: it is
    /// hers only if that update takes it, as the cartridge's swinging pose is asked as a pose of an interruption,
    /// which the next update forgets.
    /// </summary>
    private GrapplingState? _swingAsked;

    /// <summary>Whether <paramref name="samus"/> holds on to the line: it has hold of something, and she is told to hold on.</summary>
    /// <param name="samus">Samus, by what she is told.</param>
    /// <param name="grapple">Her grapple beam.</param>
    internal static bool HoldsOn(Samus samus, SamusGrapple grapple) =>
        grapple.IsLatched && samus.Input.IsHeld(Actions.UseGrapple);

    /// <summary>Ends the line's swing, as a stop that holds her in place does: the line holds her there and swings her no more.</summary>
    internal void EndSwing() => Swinging = null;

    /// <summary>
    /// Forgets her swinging pose if the update the line took hold on did not take it, as when the end of a knockback
    /// gave her its own pose there, which outranks it: the swing goes on all the same, on the pose she has
    /// (<see cref="SwingHerAsSheIs"/>), as the cartridge's does in the grapple speed keep.
    /// </summary>
    /// <param name="samus">Samus, who no longer waits to be put in the pose.</param>
    private void ForgetSwingNotTaken(Samus samus)
    {
        if (_swingAsked is not { } asked)
            return;
        _swingAsked = null;
        if (!ReferenceEquals(samus.State, asked))
            samus.WithdrawInterruption(asked);
    }

    /// <summary>
    /// Plays the line's swing on her in a pose other than her swinging one, as the cartridge's swing plays on whatever
    /// pose a knockback's end gave her as the line took hold (the grapple speed keep): it puts her at the line's end,
    /// and her own movement then moves her on from there. Letting go leaves her the pose and gives her the swing's speeds,
    /// with the flight off a swing moving her in its place (<see cref="GrappleReleaseBeneathAPose"/>), or drops her as the
    /// line ends on the next update if the swing hangs still; a stop her hand comes to leaves her in its pose.
    /// </summary>
    /// <param name="samus">Samus, in the pose she keeps.</param>
    /// <param name="swing">The line's swing, stepped once here.</param>
    private void SwingHerAsSheIs(Samus samus, GrappleSwing swing)
    {
        if (!HoldsOn(samus, this))
        {
            LetGoOfSwing();
            if (swing.HangsStill)
            {
                _dropsHerAsItEnds = true;
                return;
            }

            // She keeps her pose, and the flight off the swing moves her in its place, the way she faces.
            Pixels across = swing.Release().Velocity.X.Abs();
            samus.BeGivenSpeed(new PixelVelocity(samus.Facing == Facing.Left ? -across : across, swing.Release().Velocity.Y));
            samus.MovedInsteadBy = new GrappleReleaseBeneathAPose();
            return;
        }

        if (swing.Step(samus, this) is { } stop)
            samus.ChangeState(StopAt(samus, swing, stop));
    }

    /// <summary>
    /// Leaves her in the pose of a stop her hand came to on the swing, at its place from what holds the line: held
    /// crouched aiming diagonally down, or against a wall. The line swings her no more.
    /// </summary>
    /// <param name="owner">Samus, turned the way the stop has her face.</param>
    /// <param name="swing">The swing that stopped, by what holds its line.</param>
    /// <param name="stop">The stop it came to.</param>
    /// <returns>What she is in from then: against a wall, or held crouched.</returns>
    internal PlayerState StopAt(Player owner, GrappleSwing swing, GrappleSwingRules.Stop stop)
    {
        EndSwing();
        owner.Facing = stop.FacesLeft ? Facing.Left : Facing.Right;
        PixelPosition at = swing.PlaceOf(stop);
        return stop.GrabsWall ? GrappleWallGrabState.Of(owner, at) : GrappleLockedState.Of(owner, crouched: true, at, Aim.DiagonalDown);
    }
}
