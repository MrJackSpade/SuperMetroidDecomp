using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Her being drained by the giant Metroid: her stagger, her slump and her greying.
/// </content>
public partial class MotherBrain
{
    /// <summary>The number in <see cref="MotherBrainValues.Staggers"/> of the stage of her stagger she is at.</summary>
    private int _stagger;

    /// <summary>How many more updates she pauses at the end of that stage; none while she walks.</summary>
    private int _staggerPause;

    /// <summary>How fast she staggers, as the walks are named, taken from the stage once a turn of it has begun.</summary>
    private string _staggerSpeed = "really_fast";

    // ---- Drained by the giant Metroid ----

    /// <summary>Plays one step of her being drained by the giant Metroid.</summary>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepDrain()
    {
        _drain.Step();
        return _again;
    }

    /// <summary>It has latched on, and her head is thrown back.</summary>
    private sealed class TakenAback : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.CurrentForm = Form.Drained;
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn) = (NeckMove.Raise, NeckMove.Raise, motherBrain.Values.NeckTakenAback);
            motherBrain.PhaseTimer = motherBrain.Values.TakenAbackUpdates;
            motherBrain._drain.ChangeTo(new RegainBalance());
            motherBrain._again = true;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>Her head is held back a while, her colours going round the rainbow.</summary>
    private sealed class RegainBalance : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain._rainbowColours = true;
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            (motherBrain._stagger, motherBrain._staggerPause, motherBrain._staggerSpeed) = (0, 0, "really_fast");
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (NeckMove.BobDown, NeckMove.BobUp);
            motherBrain._drain.ChangeTo(new FiringRainbowBeam());
            motherBrain._again = false;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>She staggers to and fro with her beam still firing, more and more slowly.</summary>
    private sealed class FiringRainbowBeam : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.BrainShake == 0)
                motherBrain.BrainShake = motherBrain.Values.BrainShakeUpdates;
            motherBrain._rainbowColours = true;
            motherBrain.StepStagger();
            MotherBrainStaggerData stage = motherBrain.Values.Staggers[motherBrain._stagger];
            (motherBrain._staggerSpeed, motherBrain.NeckTurn) = (stage.Speed, stage.NeckTurn);
            if (!stage.BeamRunsOut)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            // Her beam gives out, and she is left pale.
            motherBrain._rainbowColours = false;
            motherBrain.Colours.ShowDrainedRainbow();
            motherBrain.StopBeamSound();
            motherBrain._drain.ChangeTo(new RainbowBeamRunOut());
            motherBrain._again = false;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>Her beam has given out, and she staggers through the last of it.</summary>
    private sealed class RainbowBeamRunOut : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.StepStagger())
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            (motherBrain.NeckTurn, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (motherBrain.Values.NeckSlow, NeckMove.Raise, NeckMove.Raise);
            motherBrain.PlayHead("dying_drool");
            motherBrain._drain.ChangeTo(new MoveToBackOfRoom());
            motherBrain._again = true;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>She backs to the end of the room.</summary>
    private sealed class MoveToBackOfRoom : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.WalkBackward(motherBrain.Values.BackOfRoomX, "really_slow"))
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            motherBrain._drain.ChangeTo(new SlumpOnceNeckIsRaised());
            motherBrain.UpperNeckMove = NeckMove.None;
            motherBrain._again = true;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>She slumps into a crouch once her neck is still and she stands.</summary>
    private sealed class SlumpOnceNeckIsRaised : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.LowerNeckMove != NeckMove.None || motherBrain.UpperNeckMove != NeckMove.None)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            motherBrain.Drools = false;
            if (motherBrain.CurrentPose != Pose.Standing)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            motherBrain.Play("crouch_fast", restart: true);
            motherBrain.PhaseTimer = motherBrain.Values.SlumpedUpdates;
            motherBrain._drain.ChangeTo(new WaitBeforeGreying());
            motherBrain._again = false;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>She is slumped, her own colours still on her.</summary>
    private sealed class WaitBeforeGreying : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            // Her first step toward grey shows a step's length from now, counting this update.
            (motherBrain._greyStep, motherBrain._greyWait) = (0, motherBrain.Values.DrainedGreyStepUpdates);
            motherBrain._drain.ChangeTo(new TransitionToGrey());
            motherBrain._again = true;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>She greys a step at a time, and lies lifeless at the end of it.</summary>
    private sealed class TransitionToGrey : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            // Each step shows for its updates, the last as well: she lies grey only on the update after the last
            // has had them.
            if (--motherBrain._greyWait > 0)
            {
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }
            if (motherBrain._greyStep < motherBrain.Colours.DrainSteps)
            {
                motherBrain._greyWait = motherBrain.Values.DrainedGreyStepUpdates;
                motherBrain.Colours.ShowDrain(motherBrain._greyStep++);
                motherBrain._again = false;
                return motherBrain._drain.Current;
            }

            motherBrain.HeadHealth = motherBrain.Values.ThirdPhaseHealth;
            motherBrain._isCorpse = true;
            motherBrain.Breathes = false;
            motherBrain.CurrentForm = Form.SecondPhase;
            motherBrain.LateStage = Late.Reviving;
            motherBrain._revival.ChangeTo(new InanimateGrey());
            motherBrain._again = false;
            return motherBrain._drain.Current;
        }
    }

    /// <summary>
    /// Her stagger: forward and back across the room, more slowly each time, with a pause at each end. Returns
    /// whether the last of it is done.
    /// </summary>
    /// <returns>True once the last of it is over.</returns>
    protected virtual bool StepStagger()
    {
        if (_staggerPause > 0)
        {
            if (--_staggerPause > 0)
                return false;
            if (_stagger + 1 >= Values.Staggers.Count)
                return true;
            _stagger++;
            return false;
        }

        MotherBrainStaggerData stage = Values.Staggers[_stagger];
        bool reached = stage.Forward ? WalkForward(Values.StaggerForwardX, _staggerSpeed) : WalkBackward(Values.BackOfRoomX, _staggerSpeed);
        if (reached)
            _staggerPause = stage.Pause;
        return false;
    }
}
