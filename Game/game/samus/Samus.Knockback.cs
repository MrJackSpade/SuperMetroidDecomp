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
/// The knockback she carries on once she has left a damage boost, and what a hurt does to a knockback.
/// </content>
public partial class Samus
{
    /// <summary>What is left of a knockback she left a damage boost with, which still runs out.</summary>
    private Countdown _knockbackCarried = Countdown.Over;

    /// <summary>Whether the boost she left has counted this update of the knockback she carries already.</summary>
    private bool _knockbackCountedThisUpdate;

    /// <summary>
    /// Takes on what is left of the knockback a damage boost was counting as she leaves the boost. It goes on
    /// counting at the end of each of her updates, and as it runs out her rise is over, whatever she is doing by
    /// then. <paramref name="countedThisUpdate"/> says the boost has counted this update of it already, as one that
    /// is let go has and one left by landing has not: it is then next counted on the update after.
    /// </summary>
    /// <param name="left">The updates of the knockback still to come; one that is over leaves her none to carry.</param>
    /// <param name="countedThisUpdate">Whether this update is among those already counted off it.</param>
    public virtual void CarryKnockbackOn(Countdown left, bool countedThisUpdate) =>
        (_knockbackCarried, _knockbackCountedThisUpdate) = (left, countedThisUpdate);

    /// <summary>Ends what she carries of a knockback she left a damage boost with, as a shinespark's windup ends a knockback.</summary>
    public virtual void EndCarriedKnockback() => _knockbackCarried = Countdown.Over;

    /// <summary>Whether the knockback she carries runs out as this update ends: its last update is this one, not yet counted.</summary>
    public virtual bool CarriedKnockbackEndsNow => _knockbackCarried.Remaining == 1 && !_knockbackCountedThisUpdate && LooksForKnockbackEnd;

    /// <summary>
    /// Whether a knockback she left for a damage boost is still the one she is in. Its movement went back to her
    /// pose, but, as the cartridge has it, only its time running out finishes it (or a shinespark's windup, which
    /// ends any knockback). Until then no hit knocks her back: a hit's time becomes the time it has left.
    /// </summary>
    protected virtual bool KnockbackIsHandedBack => State is DamageBoostState { KnockbackRuns: true } || _knockbackCarried.IsRunning;

    /// <summary>Whether a refill from her reserves ended as this update began.</summary>
    private bool _refillEndedThisUpdate;

    /// <summary>A refill from her reserves has ended as this update begins: she is her own again on it.</summary>
    public virtual void NoteRefillEnded() => _refillEndedThisUpdate = true;

    /// <summary>
    /// Whether the end of a knockback she carries is looked for on this update: on an update of her own, and not
    /// while she is refilled from her reserves nor on the update that refill ends on. The cartridge's refill does not
    /// run the part of her update that finishes a knockback, though the knockback's time is counted through it; so
    /// its last update waits, and a hit taken before she is next her own gives it a hit's time to run again.
    /// </summary>
    protected virtual bool LooksForKnockbackEnd => State is not RefillingFromReservesState && !_refillEndedThisUpdate;

    /// <summary>
    /// On the update the knockback she carries runs out she stays in the state she is in: the cartridge's end of a
    /// hit outranks the pose her movement would have her take, a landing among them, and the pose her input chose;
    /// only a pose her own pictures end in is still taken. She has moved all the same, and is left falling from rest.
    /// </summary>
    protected internal override bool StaysInStateThisUpdate => CarriedKnockbackEndsNow;

    /// <inheritdoc/>
    /// <remarks>
    /// A knockback she left for a damage boost, or carries out of one, is the one she is still in until its time runs
    /// out, as the cartridge has one installed: a knockback asked for meanwhile, by a hit or outright, only gives it
    /// its time anew, counted from her next update.
    /// </remarks>
    protected override bool RenewsKnockbackCarried(int updates)
    {
        if (!KnockbackIsHandedBack)
            return false;
        if (State is DamageBoostState boost)
            boost.RenewKnockbackTime(updates);
        else
            (_knockbackCarried, _knockbackCountedThisUpdate) = (Countdown.Of(updates), true);
        return true;
    }

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Facing from)
    {
        // A hurt keeps her charge, as the cartridge's does: a knockback neither counts it on nor lets it go. Her hurt
        // is heard from the hurt's flash, on its second count.

        if (State is RefillingFromReservesState)
            return;

        // What strikes her by a boss's own code knocks her back for its own time.
        int knockback = hit.Source is IKnocksBackForItsOwnTime own ? own.KnockbackUpdates : Values.KnockbackUpdates;

        // A knockback handed back to her pose and not yet finished is still the one she is in: the hit starts no
        // other, and its time is what the handed-back one now has left to run, counted from her next update.
        if (KnockbackIsHandedBack)
        {
            bool spiked = hit.Carries(HitKind.Hazard);
            if (spiked)
                BeInvincibleFor(Values.HazardInvincibleUpdates);
            RenewsKnockbackCarried(spiked ? Values.HazardKnockbackUpdates : knockback);
            return;
        }

        // A state that holds a knockback off still has it waiting: it begins once she is out of that state, if its
        // time has not run out by then.
        // A ball already being thrown is not thrown afresh, as an upright Samus already knocked back is not.
        // So is one held only by what locks her out of her controls, as the cartridge's Yapping Maw does.
        bool takesKnockback = (State.InControl || State.HoldsOffInterruptions || IsOnlyLockedOut) && Thrown is null;
        if (!hit.Carries(HitKind.Hazard))
        {
            // A hit while a knockback's throw carries her renews that throw, its way and its time, as the cartridge's
            // touch renews the hold of the knockback under way whatever moves her; it starts none afresh.
            if (Thrown is not null)
                KnockBack(from, knockback);
            else if (takesKnockback)
                KnockBack(from, knockback);
            return;
        }

        // A spike's hurt has its own lengths. It renews a throw under way as any other hit does: the cartridge's spike
        // sets the knockback's time, and the knockback carrying her goes on by it, as when a refill has held her
        // throw past the safety of the spike before.
        BeInvincibleFor(Values.HazardInvincibleUpdates);
        if (Thrown is not null)
            KnockBack(from, Values.HazardKnockbackUpdates);
        else if (takesKnockback)
            KnockBack(from, Values.HazardKnockbackUpdates);
    }
}
