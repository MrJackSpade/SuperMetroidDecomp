using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The stages of its coming and of its draining Mother Brain, up to its rising from her to the ceiling.
/// </content>
public partial class MotherBrainBaby
{
    /// <summary>It waits out of view while Mother Brain's last beam gathers.</summary>
    private sealed class DashOntoScreen : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            (baby._heading, baby._speed) = (baby.Values.SwoopHeading * 256, baby.Values.SwoopSpeed);
            baby._timer = baby.Values.CurveUpdates;
            baby._phase.ChangeTo(new CurveTowardHead());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>It swoops in, curving slowly.</summary>
    private sealed class CurveTowardHead : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            baby.Swoop(baby.Values.CurveTurn, baby.Values.CurveHeading * 256, baby.Values.CurveSpeed);
            if (--baby._timer <= 0)
            {
                baby._timer = baby.Values.FaceUpdates;
                baby._phase.ChangeTo(new GetInHerFace());
            }
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It curves hard up toward Mother Brain's head, faster.</summary>
    private sealed class GetInHerFace : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            PixelPosition head = baby._motherHead;
            baby.Swoop(baby.Values.FaceTurn, baby.Values.FaceHeading * 256, baby.Values.FaceSpeed);
            if (!baby.IsAt(head, baby.Values.NearEnough) && --baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby._phase.ChangeTo(new LatchOntoMotherBrain());
            baby.PutSamus(samus, DrainedState.Pose.Standing);
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It is drawn onto the top of her head.</summary>
    private sealed class LatchOntoMotherBrain : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelPosition head = baby._motherHead;
            baby.FlyToward(head + baby._onHerHead, baby.Values.DrawnGently, baby.Values.HardKick);
            if (baby.IsAt(head + baby._onHerHead, baby.Values.OnHeadNearEnough))
                baby._phase.ChangeTo(new SetMotherBrainStumbling());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It has her stumble back a step.</summary>
    private sealed class SetMotherBrainStumbling : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            MotherBrain mother = baby._mother!;
            mother.StumbleFromBaby();
            baby._phase.ChangeTo(new BeginDraining());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>It closes the last of the way to her head, and begins to drain her there.</summary>
    private sealed class BeginDraining : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelPosition head = baby._motherHead;
            MotherBrain mother = baby._mother!;
            if (!baby.CloseOn(head + baby._onHerHead, baby.Values.HeadClosingGain))
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby.Velocity = PixelVelocity.Zero;
            baby.PlaceAt(head + baby._onHerHead);
            baby.Play("draining_mother_brain", restart: true);
            baby._phase.ChangeTo(new WaitForCorpse());
            mother.BeDrainedByBaby();
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It drains her until she is lifeless.</summary>
    private sealed class WaitForCorpse : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelPosition head = baby._motherHead;
            MotherBrain mother = baby._mother!;
            PixelOffset shake = SmallShake.At(baby.Updates);
            baby.PlaceAt(head + shake + baby._onHerHead);
            if (mother.IsDrainedLifeless)
            {
                baby._timer = baby.Values.HoldsOnUpdates;
                baby._phase.ChangeTo(new StopDraining());
            }
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It holds on to her a while longer.</summary>
    private sealed class StopDraining : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelPosition head = baby._motherHead;
            baby.PlaceAt(head + baby._onHerHead);
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby.Play("idle_pulse", restart: true);
            baby._timer = baby.Values.LetGoUpdates;
            baby._phase.ChangeTo(new LetGo());
            baby.Velocity = PixelVelocity.Zero;
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It lets go of her with a puff of dust, and begins to rise.</summary>
    private sealed class LetGo : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            PixelPosition head = baby._motherHead;
            if (--baby._timer <= 0)
            {
                foreach (Point dust in baby.Values.ReleaseDust)
                    baby.Leave(baby.Values.DustEffect, head + PixelOffset.FromWhole(dust.X, dust.Y));
                baby._phase.ChangeTo(new MoveToCeiling());
            }

            baby.RiseToCeiling(samus, head);
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It rises to the ceiling.</summary>
    private sealed class MoveToCeiling : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            PixelPosition head = baby._motherHead;
            baby.RiseToCeiling(samus, head);
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It rises from her head to the ceiling, and from there sets off for Samus, who sinks to her knees.</summary>
    /// <param name="samus">The player, put on her knees once it is there.</param>
    /// <param name="head">Where Mother Brain's head is, straight above which it rises.</param>
    protected virtual void RiseToCeiling(Player samus, PixelPosition head)
    {
        var target = new PixelPosition(head.X, Pixels.Zero);
        FlyToward(target, Values.DrawnGently, Values.HardKick);
        if (!IsAt(target, Values.NearEnough))
            return;
        PutSamus(samus, DrainedState.Pose.Kneeling);
        _leg = 0;
        _phase.ChangeTo(new MoveToSamus());
    }
}
