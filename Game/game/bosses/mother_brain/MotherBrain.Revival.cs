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
/// Her coming back to life, and her killing the giant Metroid.
/// </content>
public partial class MotherBrain
{
    // ---- Coming back to life ----

    /// <summary>Plays one step of her coming back to life and of her killing the giant Metroid.</summary>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepRevival()
    {
        _revival.Step();
        return _again;
    }

    /// <summary>She is grey and lifeless, and how long she stays so is set.</summary>
    private sealed class InanimateGrey : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.PhaseTimer = motherBrain.Values.LifelessUpdates;
            motherBrain._revival.ChangeTo(new ShowSignsOfLife());
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She is grey and lifeless, until she breathes and drools again.</summary>
    private sealed class ShowSignsOfLife : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            (motherBrain.Breathes, motherBrain.Drools) = (true, true);
            (motherBrain._greyStep, motherBrain._greyWait) = (motherBrain.Colours.DrainSteps, motherBrain.Values.BeforeColoursReturnUpdates);
            motherBrain._revival.ChangeTo(new TransitionFromGrey());
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>Her colours come back a step at a time.</summary>
    private sealed class TransitionFromGrey : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            // Each step shows for its updates, the last as well: she wakes only on the update after the last has
            // had them.
            if (--motherBrain._greyWait > 0)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            if (motherBrain._greyStep > 0)
            {
                motherBrain._greyWait = motherBrain.Values.DrainedGreyStepUpdates;
                motherBrain.Colours.ShowRevival(motherBrain.Colours.DrainSteps - motherBrain._greyStep--);
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }

            motherBrain._revival.ChangeTo(new WakeUp());
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She gets to her feet.</summary>
    private sealed class WakeUp : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.TryStand())
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn, motherBrain.NeckMoves) = (NeckMove.Lower, NeckMove.Lower, motherBrain.Values.NeckFast, true);
            motherBrain.PhaseTimer = motherBrain.Values.WakingUpdates;
            motherBrain._revival.ChangeTo(new WakeUpStretch());
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>Her head swings down for a moment before she stretches.</summary>
    private sealed class WakeUpStretch : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            motherBrain.PlayHead("stretching_phase3");
            motherBrain.PhaseTimer = motherBrain.Values.WakeStretchUpdates;
            motherBrain._revival.ChangeTo(new WalkUpToBaby());
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She stretches, and then walks up to the Metroid and Samus.</summary>
    private sealed class WalkUpToBaby : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.PhaseTimer > 0 && --motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            motherBrain.WalkForward(motherBrain.Values.BabyApproachX, "fast");
            if (motherBrain.Position.X.Whole <= motherBrain.Values.BabyApproachX)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            (motherBrain._isCorpse, motherBrain._hasRevived, motherBrain._showsHealth) = (false, true, true);
            motherBrain._revival.ChangeTo(new PrepareNeckForBabyDeath());
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>Her head begins to bob.</summary>
    private sealed class PrepareNeckForBabyDeath : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain._babyAttacks = 0;
            (motherBrain.NeckMoves, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn) = (true, NeckMove.BobDown, NeckMove.BobUp, motherBrain.Values.NeckSlow);
            motherBrain._revival.ChangeTo(new FinishPreparingForBabyDeath());
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She makes sure that she stands, and comes on.</summary>
    private sealed class FinishPreparingForBabyDeath : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.TryStand())
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            motherBrain._revival.ChangeTo(new MurderBabyAttack());
            motherBrain.WalkForward(motherBrain.Values.BabyApproachX, "really_slow");
            motherBrain._again = true;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She waits for chance to have her fire a volley at the Metroid, shifting how she stands meanwhile.</summary>
    private sealed class MurderBabyAttack : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            uint roll = motherBrain.Random.Last.Number & 0xFFFF;
            motherBrain.MaybeChangePosture(roll);
            if (roll < motherBrain.Values.BabyAttackChance)
            {
                motherBrain._again = false;
                return motherBrain._revival.Current;
            }
            motherBrain.PlayHead(motherBrain._babyCalled ? "attacking_baby_metroid" : "four_onion_rings_phase3");
            motherBrain.PhaseTimer = motherBrain.Values.BabyAttackRestUpdates;
            motherBrain._revival.ChangeTo(new MurderBabyAttackCooldown());
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She rests after a volley.</summary>
    private sealed class MurderBabyAttackCooldown : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer <= 0)
                motherBrain._revival.ChangeTo(new MurderBabyAttack());
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>The Metroid has let go of Samus, and she backs off for her last volley at it.</summary>
    private sealed class PrepareForFinalBabyAttack : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.TryStand();
            motherBrain.WalkBackward(motherBrain.Values.LastBabyAttackX, "fast");
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>The Metroid comes at her, and she fires it.</summary>
    private sealed class ExecuteFinalBabyAttack : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.PlayHead("attacking_baby_metroid");
            motherBrain._revival.ChangeTo(new FinalBabyAttackHolding());
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }

    /// <summary>She stands while the Metroid dies, until it says that her last form begins.</summary>
    private sealed class FinalBabyAttackHolding : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain._again = false;
            return motherBrain._revival.Current;
        }
    }
}
