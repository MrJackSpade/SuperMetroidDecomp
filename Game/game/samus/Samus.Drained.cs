using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>
/// Samus drained: the poses she is put in, the beam that pins her and lets her fall, her glow, and what the drain takes of a count.
/// </content>
public partial class Samus
{
    /// <summary>Whether she is drained now.</summary>
    public virtual bool IsDrained => State is DrainedState;

    /// <summary>Whether, drained, she has the strength to get up; false while she is not drained.</summary>
    public virtual bool CanStandDrained => State is DrainedState { CanStand: true };

    /// <summary>Puts her, drained, in a pose; she is left as she is while she is not drained.</summary>
    /// <param name="pose">The pose.</param>
    public virtual void PoseDrained(DrainedState.Pose pose)
    {
        if (State is DrainedState drained)
            drained.Put(pose);
    }

    /// <summary>
    /// Leaves her drained in a pose: drained already she is put in it, and up again she is drained again, what she was
    /// doing going on moving her beneath it.
    /// </summary>
    /// <param name="pose">The pose.</param>
    public virtual void BeDrainedIn(DrainedState.Pose pose)
    {
        if (State is DrainedState drained)
            drained.Put(pose);
        else
            ChangeState(DrainedState.Of(this, pose, canStand: false, movesAs: State));
    }

    /// <summary>Lets her go from the beam that pinned her; she is left as she is while she is not drained.</summary>
    public virtual void LetGoFromBeam() => (State as DrainedState)?.Release();

    /// <summary>Has her, drained, glow with every colour in turn, each held for an update.</summary>
    public virtual void BeginDrainedGlow() => (State as DrainedState)?.BeginGlow();

    /// <summary>Has each colour of her glow held an update longer, up to a most.</summary>
    /// <param name="most">The most updates a colour is held.</param>
    public virtual void SlowDrainedGlow(int most) => (State as DrainedState)?.SlowGlow(most);

    /// <summary>Ends her glow.</summary>
    public virtual void EndDrainedGlow() => (State as DrainedState)?.EndGlow();

    /// <summary>
    /// Pinned by a beam that drains her, as Mother Brain's great beam pins her (<see cref="DrainedState.Pose.Pinned"/>),
    /// able to get up later as <paramref name="canStand"/> says. A crystal flash she is in is held off beneath it, and
    /// goes on as the beam lets her go, as the cartridge's beam sets her pose and holds her movement without taking the
    /// flash's.
    /// </summary>
    /// <param name="canStand">Whether she has the strength to get up when Up is pressed, once she is let go.</param>
    public virtual void PinInBeam(bool canStand)
    {
        var pinned = DrainedState.Of(this, DrainedState.Pose.Pinned, canStand);
        if (State is CrystalFlashState)
            CoverWith(pinned);
        else
            ChangeState(pinned);
    }

    /// <summary>
    /// Lets her fall drained, on her knees with her feet where they were, as the cartridge's drained setup raises her
    /// by the difference of the two heights as it lets her fall, in the air as on the ground: as the giant Metroid's
    /// drain ends and as Mother Brain's beam lets her go, which come to the same setting of her pose. A shinespark's crash
    /// still playing out, or a crystal flash, goes on carrying her until her fall comes, as the cartridge's setup leaves
    /// her movement to the drained pose's own later command; a crash that ends first stands her up as any crash's end
    /// does, and a flash that has not ends there, its colouring kept.
    /// </summary>
    /// <param name="canStand">Whether she has the strength to get up when Up is pressed. A spark's crash takes no notice of it.</param>
    public virtual void LetFallDrained(bool canStand)
    {
        TakeFormOutright(Standing, feetKept: true);
        int updates = LetFallUpdates();
        if (State is ShinesparkState { IsCrashing: true } crash)
            crash.LetFallDrained(updates);
        else if (State is CrystalFlashState flash)
            flash.LetFallDrained(updates, canStand);
        else
            ChangeState(DrainedState.Of(this, DrainedState.Pose.Kneeling, canStand, collapseLeft: updates));
    }

    /// <summary>
    /// Takes one of a count that holds any, as Mother Brain's beam drains her: one run below nought, as a crystal flash
    /// can leave it, is emptied, and the controls are told that it was, as the cartridge's drain puts the item away.
    /// </summary>
    /// <param name="amount">The count's name, one of her ammunition's.</param>
    public virtual void LoseOneToDrain(string amount)
    {
        int left = Inventory.Amount(amount);
        if (left == 0)
            return;
        Inventory.Lose(amount, 1);
        if (left >= 2)
            return;
        foreach (ISamusFollower follower in Followers)
            follower.DrainedOfLast(amount);
    }
}
