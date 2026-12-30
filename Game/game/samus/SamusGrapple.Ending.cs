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
/// The line's ending: its giving up and letting go, and how it leaves her as it ends.
/// </content>
public partial class SamusGrapple
{
    /// <summary>
    /// Whether the line stands her where she is as it ends, on her next update: an enemy died with the line's end on
    /// it, or something asked the line to drop her (<see cref="Drop"/>), which it does whether it is out or not.
    /// </summary>
    private bool _standsHerAsItEnds;

    /// <summary>The least her body reaches above and below its middle for the line's end to stand her; lower, it crouches her.</summary>
    private const int StandsFromHalfHeight = 17;

    /// <summary>Whether she drops, standing, as the line ends on her next update: she let go of a swing hanging still in another pose than her swinging one.</summary>
    private bool _dropsHerAsItEnds;

    /// <summary>Drops her as the line ends: her speeds cleared and standing, as a swing let go of hanging still drops her.</summary>
    /// <param name="samus">Samus, stood at once and falling from rest, on the ground or not.</param>
    private void DropHer(Samus samus)
    {
        _dropsHerAsItEnds = false;
        samus.BeGivenSpeed(PixelVelocity.Zero);
        samus.FallFromRest();
        samus.ChangeState(StandingState.Of(samus));
    }

    /// <summary>
    /// Stops short an enemy that gives the line up, or shocks her through it: it does nothing of its own on its turn
    /// of this update or of the next, and on the first its timeline stands. The cartridge has the enemy its line's
    /// end reaches play its answer to the line in place of its own turn, and these answers leave it to its frozen
    /// routine, which only lets it go on the turn after (<c>$A0:9E9A</c>, <c>$A0:9FDF</c>).
    /// </summary>
    /// <param name="enemy">The enemy the line's end reached; null, for what is no enemy, stops nothing.</param>
    private static void StopShort(Enemy? enemy) => enemy?.HoldOff(turns: 2, timelineTurns: 1);

    /// <summary>
    /// Stands her where she is, in the air too, as the cartridge's line does on the update after an enemy has died
    /// with the line's end on it (<c>EnemyDeathAnimation</c>, <c>$9B:C8C5</c>) or has asked it to drop her
    /// (<see cref="Drop"/>): her speeds across and down are
    /// cleared before she moves on this update, she moves as she was, and then she stands, or crouches if her body
    /// is low, aiming as she aimed; an aim straight down is let go. The body is taken where she is, about its middle,
    /// with no feeling for room, as the cartridge sets the pose: a low body over a floor crouches a pixel into it.
    /// </summary>
    /// <param name="samus">Samus, stood or crouched by how high her body is; held by something, she stays held.</param>
    private void StandWhereSheIs(Samus samus)
    {
        _standsHerAsItEnds = false;
        samus.BeGivenSpeed(PixelVelocity.Zero);
        samus.FallFromRest();
        if (samus.Aim == Aim.Down)
            samus.Aim = Aim.Forward;
        // She is stood so whatever she is already: the cartridge sets the pose though it is hers, and that outranks
        // what her input asks on the update, as a stand already standing does too.
        bool low = samus.HalfHeight < StandsFromHalfHeight;

        // Held by something, she is stood within its hold, as the cartridge's pose is set while a Yapping Maw holds
        // her: held as one standing or crouched, her body taken where she is, and at rest when it lets her go.
        if (samus.State is HeldState)
        {
            samus.TakeFormOutright(low ? Engine.Actors.Player.Crouching : Engine.Actors.Player.Standing);
            samus.ChangeState(HeldState.Of(samus, low ? CrouchingState.Of(samus) : StandingState.Of(samus)));
            return;
        }

        samus.Interrupt(low ? CrouchingState.Of(samus, takenWhereTheyAre: true) : StandingState.Of(samus, takenWhereTheyAre: true));
    }

    /// <summary>
    /// Lets go as her swing ends, by her letting go or by a drop: the line stays as it is for this update, still
    /// holding what it held, and ends on the next, when its end is heard and her beams' colours are her own again.
    /// </summary>
    public void EndOnNextUpdate()
    {
        if (!IsOut)
            return;
        _tip = Anchor;
        _phase.ChangeTo(new CancelPending());
        if (_samus is { } samus)
            _spentOn = samus.Room.UpdateNumber;
    }

    /// <summary>
    /// Lets go as she lets go of her swing (<see cref="EndOnNextUpdate"/>), and an enemy the line held is held no more
    /// from this update on: the cartridge's swing holds an enemy only on the updates it is played with the attack held,
    /// each finding the enemy at the line's end anew (<c>$9B:C79D</c>), so the enemies' pass of this update finds it free.
    /// </summary>
    public void LetGoOfSwing()
    {
        EndOnNextUpdate();
        _held?.Unlatched();
        _held = null;
    }

    /// <summary>Gives up a line that is reaching out: it stays as it is for this update and ends on the next.</summary>
    private void GiveUp()
    {
        _phase.ChangeTo(new CancelPending());
    }
}
