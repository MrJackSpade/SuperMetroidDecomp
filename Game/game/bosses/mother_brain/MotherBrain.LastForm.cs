using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Her fight in her last form: what she does, how she walks, and what her neck does.
/// </content>
public partial class MotherBrain
{
    /// <summary>What she is doing in her last form, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _third;

    /// <summary>How she walks in her last form, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _thirdWalk;

    /// <summary>The number her last walk was given this update, whose second binary digit says how fast a step forward is.</summary>
    private uint _walkRoll;

    /// <summary>What her neck does in her last form, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _thirdNeck;

    /// <summary>How many more updates her neck is thrown back, or swings down after it.</summary>
    private int _thirdNeckTimer;

    /// <summary>How far across the room her step takes her in her last form, in pixels.</summary>
    private int _thirdTargetX;

    // ---- Her last form ----

    /// <summary>Plays one step of her fight in her last form.</summary>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepThirdPhase()
    {
        _third.Step();
        return _again;
    }

    /// <summary>The giant Metroid is dead, and she takes her last form and a step back.</summary>
    private sealed class RecoverMakeSomeDistance : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.CurrentForm = Form.ThirdPhase;
            motherBrain.PhaseTimer = motherBrain.Values.LastFormPauseUpdates;
            motherBrain._third.ChangeTo(new RecoverSetupForFighting());
            motherBrain.WalkBackward(motherBrain.Position.X.Whole - motherBrain.Values.LastFormRetreat, "really_fast");
            motherBrain._again = false;
            return motherBrain._third.Current;
        }
    }

    /// <summary>A short pause before the fight goes on.</summary>
    private sealed class RecoverSetupForFighting : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._third.Current;
            }
            motherBrain._thirdNeck.ChangeTo(new Normal());
            motherBrain._thirdWalk.ChangeTo(new TryToInchForward());
            motherBrain._third.ChangeTo(new FightingMain());
            motherBrain._again = true;
            return motherBrain._third.Current;
        }
    }

    /// <summary>She walks, bobs, and attacks as chance has it, until her health is gone.</summary>
    private sealed class FightingMain : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.HeadHealth == 0)
            {
                motherBrain.LateStage = Late.Dying;
                motherBrain._death.ChangeTo(new DeathMoveToBackOfRoom());
                motherBrain._again = false;
                return motherBrain._third.Current;
            }

            uint roll = motherBrain.Random.Last.Number & 0xFFFF;
            motherBrain.StepThirdNeck();
            motherBrain.StepThirdWalk(roll);
            if (motherBrain.CurrentPose != Pose.Standing || motherBrain._thirdNeck.Current is HyperBeamRecoil || roll < motherBrain.Values.LastFormAttackChance)
            {
                motherBrain._again = false;
                return motherBrain._third.Current;
            }
            motherBrain.PlayHead((roll & 0xFF) < motherBrain.Values.LastFormBombChance ? "bomb_phase3" : "four_onion_rings_phase3");
            motherBrain.PhaseTimer = motherBrain.Values.LastFormRestUpdates;
            motherBrain._third.ChangeTo(new FightingAttackCooldown());
            motherBrain._again = false;
            return motherBrain._third.Current;
        }
    }

    /// <summary>She stands where she is after an attack.</summary>
    private sealed class FightingAttackCooldown : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer <= 0)
                motherBrain._third.ChangeTo(new FightingMain());
            motherBrain._again = false;
            return motherBrain._third.Current;
        }
    }

    /// <summary>
    /// Her walking in her last form. Left alone she earns her way to a step forward and then keeps coming; with her
    /// advance spent by Samus's shots she backs off fast, then a little more, and starts again.
    /// </summary>
    /// <param name="roll">The number last drawn, whose second binary digit says how fast a step forward is.</param>
    protected virtual void StepThirdWalk(uint roll)
    {
        if (CurrentPose != Pose.Standing)
            return;
        _walkRoll = roll;
        _thirdWalk.Step();
    }

    /// <summary>She does not walk, as before the fight goes on.</summary>
    private sealed class Inactive : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            return motherBrain._thirdWalk.Current;
        }
    }

    /// <summary>She earns her way to a step forward, unless Samus's shots have spent her advance.</summary>
    private sealed class TryToInchForward : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            uint roll = motherBrain._walkRoll;
            if (motherBrain.WalkCredit == 0)
            {
                motherBrain._thirdTargetX = motherBrain.Position.X.Whole - motherBrain.Values.LastFormRetreat;
                motherBrain._thirdWalk.ChangeTo(new RetreatQuickly());
                return motherBrain._thirdWalk.Current.Step(motherBrain);
            }

            motherBrain.WalkCredit += motherBrain.Values.LastFormCredit;
            if (motherBrain.WalkCredit < motherBrain.Values.WalkCreditForStep)
                return motherBrain._thirdWalk.Current;
            motherBrain._thirdTargetX = motherBrain.Position.X.Whole + motherBrain.Values.LastFormAdvance;
            if (motherBrain.Position.X.Whole >= motherBrain.Values.FrontWallX)
            {
                motherBrain.WalkCredit = motherBrain.Values.WalkCreditAfterStep;
                return motherBrain._thirdWalk.Current;
            }

            motherBrain.WalkForward(motherBrain._thirdTargetX, (roll & 2) != 0 ? "medium" : "fast");
            return motherBrain._thirdWalk.Current;
        }
    }

    /// <summary>She backs off at her fastest.</summary>
    private sealed class RetreatQuickly : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.WalkBackward(motherBrain._thirdTargetX, "really_fast"))
                return motherBrain._thirdWalk.Current;
            motherBrain._thirdTargetX = motherBrain.Position.X.Whole - motherBrain.Values.LastFormRetreat;
            motherBrain._thirdWalk.ChangeTo(new RetreatSlowly());
            return motherBrain._thirdWalk.Current;
        }
    }

    /// <summary>She backs off a little more, not quite so fast.</summary>
    private sealed class RetreatSlowly : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.WalkBackward(motherBrain._thirdTargetX, "fast"))
                return motherBrain._thirdWalk.Current;
            (motherBrain.WalkCredit, motherBrain._thirdTargetX) = (motherBrain.Values.WalkCreditAfterRetreat, motherBrain.Position.X.Whole + motherBrain.Values.LastFormAdvance);
            motherBrain._thirdWalk.ChangeTo(new TryToInchForward());
            return motherBrain._thirdWalk.Current;
        }
    }

    /// <summary>Her neck in her last form: it bobs, and after the hyper beam throws her head back, swings down again for a volley.</summary>
    protected virtual void StepThirdNeck()
    {
        _thirdNeck.Step();
    }

    /// <summary>It goes on with what it was last told.</summary>
    private sealed class ThirdNeckInactive : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override string Name => "Inactive";

        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            return motherBrain._thirdNeck.Current;
        }
    }

    /// <summary>It is told to bob.</summary>
    private sealed class Normal : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            (motherBrain.NeckTurn, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (motherBrain.Values.NeckBobbing, NeckMove.BobDown, NeckMove.BobUp);
            motherBrain._thirdNeck.ChangeTo(new ThirdNeckInactive());
            return motherBrain._thirdNeck.Current;
        }
    }

    /// <summary>Her head, thrown back, begins to swing down again.</summary>
    private sealed class StartRecoilRecovery : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            (motherBrain.NeckMoves, motherBrain.NeckTurn, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (true, motherBrain.Values.NeckFast, NeckMove.Lower, NeckMove.Lower);
            motherBrain._thirdNeckTimer = motherBrain.Values.RecoilRecoveryUpdates;
            motherBrain._thirdNeck.ChangeTo(new RecoilRecovery());
            return motherBrain._thirdNeck.Current.Step(motherBrain);
        }
    }

    /// <summary>Her head swings down, and she fires a volley of rings at the end of it.</summary>
    private sealed class RecoilRecovery : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain._thirdNeckTimer > 0)
                return motherBrain._thirdNeck.Current;
            motherBrain.PlayHead("four_onion_rings_phase3");
            motherBrain._thirdNeck.ChangeTo(new Normal());
            return motherBrain._thirdNeck.Current;
        }
    }

    /// <summary>A shot of the hyper beam throws her head back.</summary>
    private sealed class StartHyperBeamRecoil : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.NeckMoves = true;
            motherBrain.PlayHead("hyper_beam_recoil");
            motherBrain.BrainShake = motherBrain.Values.BrainShakeUpdates;
            (motherBrain.NeckTurn, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (motherBrain.Values.NeckRecoil, NeckMove.Raise, NeckMove.Raise);
            motherBrain._thirdNeckTimer = motherBrain.Values.RecoilUpdates;
            motherBrain._thirdNeck.ChangeTo(new HyperBeamRecoil());
            return motherBrain._thirdNeck.Current.Step(motherBrain);
        }
    }

    /// <summary>Her head is thrown back, and she begins no attack.</summary>
    private sealed class HyperBeamRecoil : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain._thirdNeckTimer > 0)
                return motherBrain._thirdNeck.Current;
            motherBrain.NeckTurn = motherBrain.Values.NeckBobbing;
            motherBrain._thirdNeck.ChangeTo(new StartRecoilRecovery());
            return motherBrain._thirdNeck.Current;
        }
    }
}
