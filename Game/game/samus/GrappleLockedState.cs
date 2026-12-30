using Engine.Actors;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Game.Compatibility;
using Game.Data;

namespace Game;

/// <summary>
/// Held in place by the grapple beam, as the cartridge holds her when the line takes hold fired level or downward
/// from a body that is not moving up or down: she does not swing. She is put where the line's end is, less where a
/// line fired so leaves a standing body, and stays there, standing or crouched as she was, for as long as the
/// attack is held and the line holds. Then, on the update after, the line ends and she stands or crouches again with
/// her speeds cleared; she does not move meanwhile.
/// </summary>
[ModOverridable]
public partial class GrappleLockedState : PlayerState, IPlayerLook
{
    /// <summary>Whether she is held crouched, and not standing.</summary>
    private readonly bool _crouched;

    /// <summary>The place a swing that stopped leaves her at; null where she is put by the line's end.</summary>
    private readonly PixelPosition? _at;

    /// <summary>The aim that stop leaves her with; null where she keeps the aim the line was fired with.</summary>
    private readonly Aim? _aim;

    /// <summary>Where she was as the line took hold: the line's angle is reckoned from there.</summary>
    private readonly PixelPosition _hungFrom;

    /// <summary>Held by the line as it takes hold with her at <paramref name="hungFrom"/>, crouched or standing.</summary>
    /// <param name="crouched">Whether she was crouched, and is held so, or stood.</param>
    /// <param name="hungFrom">Where her middle was in the room.</param>
    public GrappleLockedState(bool crouched, PixelPosition hungFrom) => (_crouched, _hungFrom) = (crouched, hungFrom);

    /// <summary>Held by the line at a place and with an aim of the holder's own: a swing stopped by her hand at one of its exact angles.</summary>
    /// <param name="crouched">Whether she is held crouched, and not standing.</param>
    /// <param name="at">Where in the room her middle is put.</param>
    /// <param name="aim">The way she aims while she is held.</param>
    public GrappleLockedState(bool crouched, PixelPosition at, Aim aim) => (_crouched, _at, _aim) = (crouched, at, aim);

    /// <summary>The look the player is shown in, by its name.</summary>
    public virtual string Look => _crouched ? "grapple_crouching" : "grapple_standing";

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <summary>A knockback waits while she is in this state, as the cartridge refuses it here and tries again each update of its time.</summary>
    public override bool HoldsOffInterruptions => true;

    /// <summary>
    /// The body of standing or of the crouch, taken with no feeling for room and hers at once, as the cartridge sets
    /// the held pose and its size outright: as the line takes hold, and as a swing stops at one of its angles.
    /// </summary>
    /// <param name="owner">Samus, whose standing or crouched form is asked for.</param>
    public override FormAsked? EntersIn(Player owner) =>
        new FormAsked(owner.FormOr(_crouched ? Player.Crouching : Player.Standing), Unfitted: true, AtOnce: true);

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        var samus = (Samus)owner;
        SamusGrapple grapple = samus.Grapple ?? throw new InvalidOperationException("Samus is held by a grapple beam she has not got.");
        GrappleSwingRules rules = grapple.Swing;
        owner.LoseMomentum();
        GrappleSwing.StopKeepingRise(owner);
        if (_at is { } at && _aim is { } aim)
        {
            // She is put there outright, in the pose's body (EntersIn).
            (owner.Aim, owner.Position) = (aim, at);
            samus.CapViewAfterPlacing();
            return;
        }

        // The line's end is reckoned as a swing's is, from the angle of where she was and the line's length as it
        // took hold, a long line shortened; she is put there, less where the line leaves a standing body.
        int length = grapple.Length >= rules.Numbers.LongLine ? grapple.Length - rules.Numbers.LongLineShortening : grapple.Length;
        PixelOffset hanging = _hungFrom - grapple.Anchor;
        int angle = CartridgeAngles.AngleClockwiseFromUp(hanging.X.Whole, hanging.Y.Whole);
        PixelPosition end = GrappleSwing.EndOfLine(rules, grapple.Anchor, grapple.HoldsBlock, angle, length);

        // She is put there by the whole pixel, and keeps what part of a pixel she had.
        PixelPosition place = end - samus.StandingGrappleOrigin;
        owner.Position = new PixelPosition(owner.Position.X.WithWhole(place.X.Whole), owner.Position.Y.WithWhole(place.Y.Whole));
        grapple.ShowLineAs(angle, length);

        // Taking hold puts her where the line holds her, and the view follows that by no more than its cap.
        samus.CapViewAfterPlacing();
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        // Let go on the update before, she is as she was before the line held her, her speeds cleared, as the
        // cartridge's teardown puts her on the update after it is decided.
        if (_lettingGo)
        {
            owner.BeGivenSpeed(PixelVelocity.Zero);
            owner.FallFromRest();
            return _crouched ? CrouchingState.Of(owner) : StandingState.Of(owner);
        }

        var samus = (Samus)owner;
        SamusGrapple? grapple = samus.Grapple;
        if (grapple is { IsLatched: true } && owner.Input.IsHeld(Actions.UseGrapple))
            return null;

        // Let go, or the line lost: the line ends on the update after, and so does her hold, which keeps her where
        // she is until then.
        grapple?.EndOnNextUpdate();
        _lettingGo = true;
        return null;
    }

    /// <summary>Whether she has let go, to be let go of on the next update.</summary>
    private bool _lettingGo;
}
