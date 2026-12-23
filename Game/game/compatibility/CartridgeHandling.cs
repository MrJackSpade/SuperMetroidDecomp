using Engine.Actors;
using Engine.World;

namespace Game.Compatibility;

/// <summary>
/// The cartridge's answers to the engine's decisions of how a player handles: the ways of Samus that are its pose
/// table's and not a plain player's. A mod's answer lies over each.
/// </summary>
internal static class CartridgeHandling
{
    /// <summary>The cartridge's answers.</summary>
    public static IReadOnlyDictionary<Decision, bool> Answers { get; } = new Dictionary<Decision, bool>
    {
        // Left and right held together are never nothing to her poses: each reads them as the way ahead or behind.
        [PlayerDecisions.BothAcrossReadAsOneWay] = true,

        // Her falling poses with the arm out or aiming down are entered by up and down before the way behind.
        [PlayerDecisions.FallAimsBeforeTurning] = true,

        // Her ball keeps through a knockback the pose it had as the update began.
        [PlayerDecisions.ThrowKeepsLowFormsPose] = true,

        // Her pose answers its input's asking nothing after the movement, under a knockback too.
        [PlayerDecisions.ThrownAnswersInput] = true,

        // The speed is asked as the pose the input chooses is looked up.
        [PlayerDecisions.JumpAtRestLetsAimGo] = true,

        // The way she faces held as she is hit keeps her knockback low.
        [PlayerDecisions.KnockbackLowHoldingAhead] = true,

        // Her jump's start, where it lasts longer than an update, is ended by what is held on its updates before the last.
        [PlayerDecisions.JumpGathersUnheard] = false,

        // Her wall jump gains its speed across whether or not a direction is held.
        [PlayerDecisions.WallJumpSteered] = false,

        // A touch while the speed booster, the shinespark or the screw attack is active clears her invincibility.
        [PlayerDecisions.SafetyOutlastsAttack] = false,
    };
}
