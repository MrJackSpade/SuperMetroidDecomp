using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its grab of a Samus slowed by goop: the chase, the carry, the spiral and the lashes of its tail, and letting her go.
/// </content>
public partial class Draygon
{
    /// <summary>The grip it holds Samus in, from its grab until she breaks free or it lets her go; none while it holds her not.</summary>
    private Grip? _grip;

    /// <summary>Whether its touch and her shots pass each other by, from its chase after her until it has let her go or flown off.</summary>
    private bool _passesThroughSamus;

    /// <summary>The name of its hitbox that is its belly met by Samus's touch.</summary>
    private const string BellyTouch = "BellyTouch";

    /// <summary>How far across its spiral reaches from the chamber's middle, which grows as it winds.</summary>
    private Pixels _spiralRadius;

    /// <summary>How far round its spiral it is, as an angle.</summary>
    private int _spiralAngle;

    /// <summary>How far it turns along its spiral each update, in 256ths of an angle's step, which slowly lessens.</summary>
    private int _spiralTurn;

    /// <summary>The height in the room its spiral winds about, which rises as it winds.</summary>
    private Pixels _spiralY;

    /// <summary>It chases a Samus slowed by goop, to close its claws on her.</summary>
    private sealed class TryGrab : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (samus.SpeedHalvings == 0)
            {
                draygon._phase.ChangeTo(new FlyUp());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon._passesThroughSamus = true;
            int claw = draygon.Position.X.Whole + (draygon.Facing == Facing.Right ? draygon.Values.ClawAcross : -draygon.Values.ClawAcross);
            // Its claw reaches her where she is nearer than its grab's nearness, across and down each by itself: every
            // pixel that near the claw is one rectangle, and her place is in it or not.
            int nearness = draygon.Values.GrabNearness;
            var reach = new PixelRect(claw - nearness + 1, draygon.Position.Y.Whole - nearness + 1, nearness * 2 - 1, nearness * 2 - 1);
            if (!reach.Contains(samus.Position.X.Whole, samus.Position.Y.Whole))
            {
                draygon.MoveToward(samus.Position, draygon.Values.ChaseSpeed);
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.PlayPart("Arms", draygon.Facing == Facing.Right ? "arms_grab_right" : "arms_grab_left");
            if (samus is IGrapples { LineIsOut: true })
            {
                // Her grapple beam, out as its claws close, wards it off.
                draygon._phase.ChangeTo(new RepelGrapple());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            samus.BeTurnedToFace(draygon.Facing);
            draygon._grip = new Grip(draygon.Values.EscapePresses);
            ((ICanBeSeized)samus).Seize(draygon._grip);
            // A grab sets the whole pixels of the height its spiral winds about and leaves the part of a pixel the
            // fight's last spiral lifted it to, so that part decides on which updates this one rises a pixel.
            (draygon._spiralRadius, draygon._spiralAngle, draygon._spiralTurn, draygon._spiralY) =
                (Pixels.Zero, draygon.Values.SpiralStartAngle, draygon.Values.SpiralStartTurn, draygon._spiralY.WithWhole(draygon.Values.SpiralMiddle.Y));
            draygon._phase.ChangeTo(new Carry());
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>Her grapple beam was out as its claws closed, and wards it off.</summary>
    private sealed class RepelGrapple : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            // Her line drops her: on her next update it ends and stands her where she is, as the cartridge sets
            // the line to its dropped step as her line repels it.
            ((IGrapples)samus).DropFromLine();
            draygon._phase.ChangeTo(new Release());
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It carries her to the middle of the chamber.</summary>
    private sealed class Carry : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (draygon.TakesCurrent(samus))
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            if (Math.Abs(draygon.Position.X.Whole - draygon.Values.SpiralMiddle.X) < draygon.Values.CarryNearness
                && Math.Abs(draygon.Position.Y.Whole - draygon.Values.SpiralMiddle.Y) < draygon.Values.CarryNearness)
            {
                draygon._phase.ChangeTo(new Flail());
                draygon.Play(draygon.Facing == Facing.Right ? "roar_right" : "roar_left", restart: true);
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.MoveToward(PixelPosition.FromWhole(draygon.Values.SpiralMiddle.X, draygon.Values.SpiralMiddle.Y), draygon.Values.ChaseSpeed);
            draygon.CarrySamus(samus);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It winds upward with her in a widening spiral.</summary>
    private sealed class Flail : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            if (draygon.TakesCurrent(samus))
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            if (draygon.Random.Last.Part(0, 8) == 0)
            {
                draygon._phase.ChangeTo(new BeginTailWhip());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            // It winds upward in a widening spiral, four times as wide as it is tall.
            draygon.PutAt(
                draygon.Values.SpiralMiddle.X + CartridgeAngles.CircleCosine(draygon._spiralAngle, draygon._spiralRadius.Whole).Whole,
                draygon._spiralY.Whole + CartridgeAngles.CircleSine(draygon._spiralAngle + Turns.PerTurn / 2, draygon._spiralRadius.Whole / draygon.Values.SpiralFlatness).Whole);
            if (draygon.Updates % draygon.Values.SpiralFoamEvery == 0 && draygon.Values.FoamEffect.Length > 0)
                draygon.LeaveEffect(draygon.Values.FoamEffect, draygon.Mouth);
            draygon._spiralRadius += Pixels.FromNumber(draygon.Values.SpiralWidening);
            if (draygon._spiralRadius.Whole >= draygon.Values.SpiralWidest)
            {
                draygon._phase.ChangeTo(new FinalWhips());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            // Its turning slows by a little each update; only whole steps of it count.
            draygon._spiralTurn -= draygon.Values.SpiralTurnSlowing;
            draygon._spiralAngle = Turns.Wrap(draygon._spiralAngle + (draygon._spiralTurn >> 8));
            draygon._spiralY -= Pixels.FromNumber(draygon.Values.SpiralRise);
            if (draygon._spiralY.Whole < draygon.Values.SpiralTop)
            {
                draygon._phase.ChangeTo(new FinalWhips());
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.CarrySamus(samus);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It begins a lash of its tail in the midst of the spiral.</summary>
    private sealed class BeginTailWhip : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon._wait = draygon.Values.TailWhipUpdates;
            draygon._phase.ChangeTo(new TailWhip());
            draygon.StepTailWhip(samus);
            draygon.PlayPart("Tail", draygon.Facing == Facing.Right ? "tail_whip_right" : "tail_whip_left", restart: true);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It hangs where it is while its tail lashes her.</summary>
    private sealed class TailWhip : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon.StepTailWhip(samus);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>The spiral is over, and it begins its last lashes.</summary>
    private sealed class FinalWhips : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon.PlayPart("Tail", draygon.Facing == Facing.Right ? "tail_final_whips_right" : "tail_final_whips_left", restart: true);
            draygon._phase.ChangeTo(new FinalWhipsWait());
            draygon.CarrySamus(samus);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It lashes her until its tail's timeline says to let her go.</summary>
    private sealed class FinalWhipsWait : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            Player samus = draygon.Room.Player;
            draygon.CarrySamus(samus);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It lets her go.</summary>
    private sealed class Release : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            draygon.LetSamusGo();
            draygon._phase.ChangeTo(new FlyUp());
            draygon._passesThroughSamus = false;
            draygon.PlayPart("Tail", draygon.Facing == Facing.Right ? "tail_right" : "tail_left");
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>It flies up out of the chamber, to begin its swoops again from the left.</summary>
    private sealed class FlyUp : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            draygon.Position -= PixelOffset.FromWhole(0, draygon.Values.FlyUpSpeed);
            if (draygon.Position.Y.Whole >= 0)
            {
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }
            draygon._passesThroughSamus = false;
            draygon._phase.ChangeTo(new SwoopSetupRight());
            draygon._pass = Facing.Right;
            draygon.PutAt(draygon._leftStart.X.Whole, draygon._leftStart.Y.Whole);
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>
    /// Keeps Samus in its claws. Once she has struggled free it lets her be and flies off, but only after it has put
    /// her in its claws once more: it sees that she is free as it carries her, so the first carry after she breaks
    /// free still drags her.
    /// </summary>
    /// <param name="samus">The player, put in its claws while it holds them and left alone otherwise.</param>
    protected virtual void CarrySamus(Player samus)
    {
        if (_grip is not { } grip)
            return;

        // She is put there by whole pixels, and keeps the part of a pixel she lay at.
        samus.BeMovedTo(new PixelPosition(
            samus.Position.X.WithWhole(Position.X.Whole + (Facing == Facing.Right ? Values.ClawAcross : -Values.ClawAcross)), samus.Position.Y.WithWhole(Position.Y.Whole + Values.HeldBelow)));

        // The view follows where he carries her by twelve pixels and one more at most. Whatever she does in his grip, a
        // crystal flash too, he carries her until she has broken free of it.
        ((ICanBeSeized)samus).CapViewAsHeld();
        if (!grip.IsBroken)
            return;
        _grip = null;
        _phase.ChangeTo(new FlyUp());
    }

    /// <summary>Holds Samus through one update of a lash of its tail, and goes back to its spiral when the lash is over.</summary>
    /// <param name="samus">The player it holds, who may struggle free meanwhile.</param>
    protected virtual void StepTailWhip(Player samus)
    {
        CarrySamus(samus);
        if (_phase.Current is TailWhip && --_wait <= 0)
            _phase.ChangeTo(new Flail());
    }

    /// <summary>Lets Samus go, if it holds her: she stands, on the ground or not, as the cartridge lets her go.</summary>
    protected virtual void LetSamusGo()
    {
        if (_grip is not { } grip)
            return;
        ((ICanBeSeized)Room.Player).LetGoOf(grip);
        _grip = null;
    }

    /// <summary>
    /// While it carries Samus or winds upward with her and she has her grapple beam on a live wire, the current runs
    /// through it: it is made hurt, flashing as long as a shot makes it (its own flash and eight updates more, on the
    /// cartridge as here), and does nothing else on that update. The current's harm is done while it is hurt (<see cref="WhileHurt"/>). Returns whether that is so.
    /// </summary>
    /// <param name="samus">The player it holds, whose grapple's line is asked whether it holds onto something.</param>
    /// <returns>True on an update the current runs through it.</returns>
    protected virtual bool TakesCurrent(Player samus)
    {
        if (samus is not IGrapples { LineHolds: true })
            return false;
        BeHurtFor(HurtFlashUpdates);
        return true;
    }
}
