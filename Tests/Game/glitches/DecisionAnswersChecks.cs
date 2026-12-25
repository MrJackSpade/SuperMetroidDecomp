using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>What the game answers its decisions with no mod on, and the arithmetic of the rules a mod may switch on by them.</summary>
public sealed class DecisionAnswersChecks
{
    /// <summary>
    /// The game's own data switches no rule on but the cartridge's ways of handling her, which are the game's answers to
    /// the engine's decisions, and her stored shine's glow, whose plain answer is that it shows.
    /// </summary>
    [Check]
    public void TheGameAnswersNoToEveryDecisionButTheCartridgesWaysOfHandlingHer()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("decisions_unanswered", 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), Facing.Right, tasSync: false);
        Engine.World.Decision[] decisions = [.. PlayerDecisions.All, .. Decisions.All];
        Expect.Equal(
            "both_across_read_as_one_way fall_aims_before_turning throw_keeps_low_forms_pose thrown_answers_input jump_at_rest_lets_aim_go knockback_low_holding_ahead stored_shine_glows",
            string.Join(" ", decisions.Where(play.Samus.Decides).Select(decision => decision.Name)), "the decisions the game answers yes");
    }

    /// <summary>
    /// A backflip's lift goes by its count, and how long each picture of the spring ball's roll is held by her dash and
    /// whether she is wholly under water.
    /// </summary>
    [Check]
    public void ABackflipsLiftAndTheSpringBallsRollGoByTheirCounts()
    {
        Expect.Equal("0 5 5 5 5 3 3 0 0", string.Join(" ", new[] { 0, 1, 2, 3, 4, 5, 0x24, 0x25, 0x40 }.Select(SwitchedRules.BackflipLift)));
        Expect.Equal(116, Enumerable.Range(1, 0x40).Sum(SwitchedRules.BackflipLift));
        Expect.Equal("3 2 1 1 7 4", string.Join(" ",
            new[] { (0, false), (1, false), (2, false), (5, false), (0, true), (3, true) }.Select(each => SwitchedRules.RollPictureLength(each.Item1, each.Item2))));
    }
}
