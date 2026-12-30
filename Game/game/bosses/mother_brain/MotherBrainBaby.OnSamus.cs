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
/// The stages of its flying to Samus, healing her and shielding her from Mother Brain's rings.
/// </content>
public partial class MotherBrainBaby
{
    /// <summary>It flies its way to Samus, crying now and then.</summary>
    private sealed class MoveToSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            if ((baby.Random.Last.Number & 0xFFF) >= baby.Values.RemorseCryChance)
                baby.Sound(baby.Values.RemorseCrySound);
            MotherBrainBabyLegData leg = baby.Values.Route[baby._leg];
            (PixelPosition target, Pixels kick) = (PixelPosition.FromWhole(leg.X, leg.Y), leg.Kick);
            baby.FlyToward(target, baby.Values.DrawnGently, kick);
            if (!baby.IsAt(target, baby.Values.NearEnough))
            {
                baby._again = false;
                return baby._phase.Current;
            }
            if (baby._leg + 1 < baby.Values.Route.Count)
                baby._leg++;
            else
                baby._phase.ChangeTo(new LatchOntoSamus());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It is drawn to Samus until it settles on her.</summary>
    private sealed class LatchOntoSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            baby.FlyToward(samus.Position + baby._onSamus, baby.Values.DrawnGently, baby.Values.HardKick);
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It gives her energy, one each update, until she is full, and fills her reserve.</summary>
    private sealed class HealSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            PixelOffset shake = SmallShake.At(baby.Updates);
            baby.PlaceAt(samus.Position + shake + baby._onSamus);
            Inventory inventory = samus.Inventory;
            if (inventory.Amount(Inventory.Energy) >= baby.Values.HealSoundFromEnergy && baby.Room.EnemyPasses % baby.Values.HealSoundEvery == 0 && baby.Values.HealSound.Length > 0)
                baby.Room.Sounds.Request(baby.Values.HealSound, channel: "pickups", priority: SoundPriority.Low, from: baby);
            samus.Restore(Inventory.Energy, baby.Values.HealEachUpdate);
            if (!inventory.IsFull(Inventory.Energy))
            {
                baby._again = false;
                return baby._phase.Current;
            }
            samus.RestoreAll(Amounts.ReserveEnergy);
            baby._phase.ChangeTo(new ShieldSamus());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It stays on her and takes Mother Brain's rings, until it can take no more.</summary>
    private sealed class ShieldSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            if (baby._ringShake > 0)
            {
                PixelOffset jolt = SmallShake.At(baby._ringShake);
                baby.PlaceAt(samus.Position + jolt + jolt + baby._onSamus);
            }

            if (baby._energyLeft != 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby._energyLeft = baby.Values.LastHealth;
            baby._phase.ChangeTo(new ReleaseSamus());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It lets go of her, and tells Mother Brain so.</summary>
    private sealed class ReleaseSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            MotherBrain mother = baby._mother!;
            mother.PrepareForLastBabyAttack();
            baby._phase.ChangeTo(new StareDown());
            baby._again = true;
            return baby._phase.Current;
        }
    }
}
