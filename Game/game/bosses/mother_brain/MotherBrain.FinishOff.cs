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
/// Her finishing off a weak Samus, up to the giant Metroid's coming.
/// </content>
public partial class MotherBrain
{
    // ---- Finishing Samus off ----

    /// <summary>Plays one step of her finishing off a weak Samus.</summary>
    /// <param name="samus">The player she toys with.</param>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepFinishOff(Player samus)
    {
        _finishOff.Step();
        return _again;
    }

    /// <summary>She toys with Samus until a volley of rings would nearly kill her.</summary>
    private sealed class AttackUntilSamusIsLow : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            Player samus = motherBrain.Room.Player;
            motherBrain.ToyWithSamus(samus);
            motherBrain._again = false;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>She gets to her feet.</summary>
    private sealed class StandUp : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.TryStand())
            {
                motherBrain._again = false;
                return motherBrain._finishOff.Current;
            }
            motherBrain.PhaseTimer = motherBrain.Values.AdmireUpdates;
            motherBrain._finishOff.ChangeTo(new Admire());
            motherBrain._again = true;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>She looks on for a moment, and then stretches.</summary>
    private sealed class Admire : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._finishOff.Current;
            }
            motherBrain.PlayHead("stretching_phase2");
            motherBrain.PhaseTimer = motherBrain.Values.LastStretchUpdates;
            motherBrain._finishOff.ChangeTo(new ChargeFinalBeam());
            motherBrain._again = false;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>She stretches, and then begins to gather her last beam.</summary>
    private sealed class ChargeFinalBeam : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._finishOff.Current;
            }
            motherBrain.PlayHead("charging_rainbow_beam");
            motherBrain.PhaseTimer = motherBrain.Values.BeforeBabyUpdates;
            motherBrain._finishOff.ChangeTo(new BringInBaby());
            motherBrain._again = true;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>A few updates later she draws her head back, and the giant Metroid comes into the room.</summary>
    private sealed class BringInBaby : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._finishOff.Current;
            }
            motherBrain.RetractHead();
            motherBrain.CallBaby();
            motherBrain.PhaseTimer = motherBrain.Values.LastBeamChargeUpdates;
            motherBrain._finishOff.ChangeTo(new FireFinalBeam());
            motherBrain._again = false;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>The beam gathers until she swings her head down and fires.</summary>
    private sealed class FireFinalBeam : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._finishOff.Current;
            }
            motherBrain.PlayHead("firing_rainbow_beam");
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn) = (NeckMove.Lower, NeckMove.Lower, motherBrain.Values.NeckFast);
            motherBrain.Sound(motherBrain.Values.ChargeStopSound);
            motherBrain._rainbowColour = 0;
            motherBrain._finishOff.ChangeTo(new FinalBeamHolding());
            motherBrain._again = false;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>She fires, until the giant Metroid takes her.</summary>
    private sealed class FinalBeamHolding : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain._again = false;
            return motherBrain._finishOff.Current;
        }
    }

    /// <summary>
    /// With Samus on her knees she mostly watches, now and then leaning down over her or standing again, and now and
    /// then spitting rings or a bomb, though never what would kill. Once four rings would nearly do it, she stops.
    /// </summary>
    /// <param name="samus">The player, asked how much energy they have and would lose to her shots.</param>
    protected virtual void ToyWithSamus(Player samus)
    {
        int energy = samus.Inventory.Amount(Inventory.Energy);
        if (samus.EnergyLostTo(HitOf("ring")) * Values.ToyRings + Values.ToyEnergyMargin >= energy)
        {
            _finishOff.ChangeTo(new StandUp());
            return;
        }

        uint roll = Random.Last.Number & 0xFFFF;
        if ((roll & 0xFFF) < Values.ToyWatchChance)
        {
            if (Updates % Values.PostureEvery == 0)
                MaybeChangePosture(roll);
            return;
        }

        bool bomb = samus.EnergyLostTo(HitOf("bomb")) + Values.ToyEnergyMargin < energy && (roll & 0xFFF) >= Values.ToyBombChance;
        PlayHead(bomb ? "bomb_phase2" : "two_onion_rings_phase2");
    }

    /// <summary>The hit of one of her shots.</summary>
    /// <param name="shot">The shot's name in her data.</param>
    /// <returns>The hit, as the shot would do it.</returns>
    protected virtual Hit HitOf(string shot)
    {
        ShotType type = Shot(shot);
        return new Hit(type.Damage, HitSide.Enemies, [.. type.Kinds]) { Source = this };
    }

    /// <summary>One time in four she changes how she stands: leaning down if upright, and upright if leaning.</summary>
    /// <param name="roll">The number drawn, whose lowest eight binary digits decide it.</param>
    protected virtual void MaybeChangePosture(uint roll)
    {
        if ((roll & 0xFF) < Values.PostureKeptChance)
            return;
        if (CurrentPose == Pose.Standing)
            Play("lean_down", restart: true);
        else if (CurrentPose == Pose.Leaning)
            TryStand();
    }

    /// <summary>Brings the giant Metroid into the room.</summary>
    protected virtual void CallBaby()
    {
        _babyCalled = true;
        _baby = (MotherBrainBaby)Room.Content.MakeEnemy(Baby);
        _babyBrought = _baby;
        _baby.ComeFor(this);
        Room.Spawn(_baby, from: this);
    }
}
