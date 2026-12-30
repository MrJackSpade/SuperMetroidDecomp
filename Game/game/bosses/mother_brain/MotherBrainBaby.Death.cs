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
/// The stages of its last charge and of its death, up to the room's lights coming back.
/// </content>
public partial class MotherBrainBaby
{
    /// <summary>It rises over Samus.</summary>
    private sealed class StareDown : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            var stare = PixelPosition.FromWhole(samus.Position.X.Whole - baby.Values.StareLeftOfSamus, baby.Values.StareY);
            baby.FlyToward(stare, baby.Values.DrawnGently, baby.Values.GentleKick);
            if (baby.IsAt(stare, baby.Values.NearEnough))
                baby._phase.ChangeTo(new FlyToRightEdge());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It flies to the room's right edge.</summary>
    private sealed class FlyToRightEdge : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            var edge = PixelPosition.FromWhole(baby.Values.RightEdge.X, baby.Values.RightEdge.Y);
            baby.FlyToward(edge, baby.Values.DrawnGently, baby.Values.GentleKick);
            if (baby.IsAt(edge, baby.Values.NearEnough))
                baby._phase.ChangeTo(new MoveToChargeStart());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It drops to where its charge starts, and has Mother Brain fire her last volley.</summary>
    private sealed class MoveToChargeStart : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            MotherBrain mother = baby._mother!;
            var start = PixelPosition.FromWhole(baby.Values.ChargeStart.X, baby.Values.ChargeStart.Y);
            baby.FlyToward(start, baby.Values.DrawnGently, baby.Values.GentleKick);
            if (!baby.IsAt(start, baby.Values.NearEnough))
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby._energyLeft = baby.Values.ChargeHealth;
            mother.FireLastBabyAttack();
            baby._phase.ChangeTo(new BeginCharge());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It sets off toward her.</summary>
    private sealed class BeginCharge : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            var aim = PixelPosition.FromWhole(baby.Values.ChargeAim.X, baby.Values.ChargeAim.Y);
            baby.FlyToward(aim, baby.Values.ChargeAimDraw, baby.Values.HardKick);
            if (baby.IsAt(aim, baby.Values.NearEnough))
                baby._phase.ChangeTo(new Charge());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It charges her, until her rings have killed it.</summary>
    private sealed class Charge : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelPosition head = baby._motherHead;
            MotherBrain mother = baby._mother!;
            baby.FlyToward(head + PixelOffset.FromWhole(baby.Values.ChargeAtHead.X, baby.Values.ChargeAtHead.Y), baby.Values.ChargeDraw, baby.Values.HardKick);
            if (baby._energyLeft != 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby.Play("taking_fatal_blow", restart: true);
            baby.Velocity = PixelVelocity.Zero;
            baby._timer = baby.Values.FatalBlowUpdates;
            baby._phase.ChangeTo(new TakeFinalBlow());
            baby._struckAt = baby.Position;
            baby.Sound(baby.Values.DeathSound);
            mother.PutLightsOut();
            baby.Room.Sounds.RequestMusic("");
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>It shakes where it was struck, the room dark and silent.</summary>
    private sealed class TakeFinalBlow : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            PixelOffset shake = SmallShake.At(baby.Updates);
            baby.Velocity = baby.Velocity.WithY(baby.Velocity.Y - baby.Values.FatalBlowLift);
            baby.PlaceAt(baby._struckAt + shake);
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby.PlaceAt(baby._struckAt);
            baby._timer = baby.Values.BeforeThemeUpdates;
            baby._phase.ChangeTo(new PlaySamusTheme());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>It begins to sink, and the music that plays for Samus is asked for at the end of it.</summary>
    private sealed class PlaySamusTheme : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            Compatibility.CartridgeSounds.Of(baby.Room.Session).AskMusicSet(Game.Data.MusicSets.SamusThemeUpperCrateria);
            if (baby.SamusThemeMusic.Length > 0)
                baby.Room.Sounds.RequestMusic(baby.SamusThemeMusic);
            baby._timer = baby.Values.BeforeSamusHeldUpdates;
            baby._phase.ChangeTo(new PrepareSamus());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>Samus is held still to take in what it leaves her.</summary>
    private sealed class PrepareSamus : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            // Only a drained Samus is frozen as she takes in the hyper beam: the cartridge sets no pose here, only
            // the picture of her drained animation, so one who got away from the drain is left as she is.
            ((IDrained)samus).PoseDrained(DrainedState.Pose.Frozen);
            baby._samusGlow.ChangeTo(new WhenItHasFallenToHer());
            baby._phase.ChangeTo(new DeathSequence());
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It sinks, flickering and bursting, and fades to black.</summary>
    private sealed class DeathSequence : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            baby.StepSamusGlow(samus);
            // It sinks, slowing across.
            Pixels across = baby.Velocity.X.Abs() - baby.Values.SinkDrag;
            across = across.IsNegative ? Pixels.Zero : baby.Velocity.X.IsNegative ? -across : across;
            baby.Velocity = new PixelVelocity(across, baby.Velocity.Y + baby.Values.SinkGravity);
            if (baby.FadeToBlack())
            {
                baby.Visual?.SetShown(false);
                baby._timer = baby.Values.AfterFadeUpdates;
                baby._phase.ChangeTo(new PauseAfterFade());
                baby._again = false;
                return baby._phase.Current;
            }

            if (baby._blasts.Step() is { } from)
            {
                baby.Leave(baby.Values.ExplosionEffect, baby.Position + from);
                baby.Sound(baby.Values.ExplosionSound);
            }

            baby.Visual?.SetShown(baby.Updates % 2 != 0);
            baby._again = false;
            return baby._phase.Current;
        }
    }

    /// <summary>It is gone from sight, and Samus's glow slows on.</summary>
    private sealed class PauseAfterFade : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            baby.StepSamusGlow(samus);
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby._timer = baby.Values.GlowUpdates;
            baby._phase.ChangeTo(new LetSamusGlow());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>Samus glows on as she is.</summary>
    private sealed class LetSamusGlow : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            if (--baby._timer > 0)
            {
                baby._again = false;
                return baby._phase.Current;
            }
            baby._lightsShown = 0;
            baby._phase.ChangeTo(new LightsReturn());
            baby._again = true;
            return baby._phase.Current;
        }
    }

    /// <summary>The room's lights come back, after which Samus has the hyper beam and Mother Brain fights on.</summary>
    private sealed class LightsReturn : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            MotherBrain mother = baby._mother!;
            // Each update shows the next step of the lights' coming back, the first on the update the glow's wait
            // ran out; the update after the last ends the scene.
            if (baby._lightsShown < mother.LightsBackSteps)
            {
                mother.ShowLightsBack(baby._lightsShown++);
                baby._again = false;
                return baby._phase.Current;
            }

            mother.BeginThirdPhase();
            // Samus stops glowing, is released and gets to her feet, and has the hyper beam.
            var her = (IDrained)samus;
            her.EndDrainedGlow();
            her.PoseDrained(DrainedState.Pose.Released);

            ((ITakesTheHyperBeam)samus).GiveHyperBeam();
            baby.Vanish();
            baby._again = false;
            return baby._phase.Current;
        }
    }
}
