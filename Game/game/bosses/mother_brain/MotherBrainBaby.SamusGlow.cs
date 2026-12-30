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
/// The glow it gives Samus as it dies.
/// </content>
public partial class MotherBrainBaby
{
    /// <summary>How the glow it gives Samus stands, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrainBaby> _samusGlow;

    /// <summary>How far on the glow is toward holding each colour an update longer, in 256ths.</summary>
    private int _glowPart;

    /// <summary>Samus begins to glow once it has fallen nearly to her, and the glow slows as it goes on.</summary>
    /// <param name="samus">The player; one no longer drained has no glow from it.</param>
    protected virtual void StepSamusGlow(Player samus)
    {
        var drained = (IDrained)samus;
        if (!drained.IsDrained)
            return;
        _samusGlow.Step();
    }

    /// <summary>It gives her none yet.</summary>
    private sealed class None : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            return baby._samusGlow.Current;
        }
    }

    /// <summary>She is to glow once it has sunk nearly to her.</summary>
    private sealed class WhenItHasFallenToHer : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            var drained = (IDrained)samus;
            if (baby.Position.Y.Whole + baby.Values.GlowWhenWithin < samus.Position.Y.Whole)
                return baby._samusGlow.Current;
            drained.BeginDrainedGlow();
            baby._samusGlow.ChangeTo(new Slowing());
            return baby._samusGlow.Current;
        }
    }

    /// <summary>She glows, each colour held longer as time goes on.</summary>
    private sealed class Slowing : State<MotherBrainBaby>
    {
        /// <inheritdoc/>
        public override State<MotherBrainBaby> Step(MotherBrainBaby baby)
        {
            Player samus = baby.Room.Player;
            var drained = (IDrained)samus;
            baby._glowPart += baby.Values.GlowSlowing;
            if (baby._glowPart < 256)
                return baby._samusGlow.Current;
            baby._glowPart -= 256;
            drained.SlowDrainedGlow(baby.Values.GlowSlowest);
            return baby._samusGlow.Current;
        }
    }
}
