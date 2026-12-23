using Engine.Actors;
using Engine.Configuration;
using Engine.Input;
using Game.Data;
using Game.Settings;
using Rebirth.Shared;

namespace Game.Schemes;

/// <summary>
/// A control scheme of Samus's (#5254): its own answer to the inputs, and then what it settles of that answer in her
/// situation and with the player's configuration, into the commands she carries out. Every scheme play is in is one, the
/// game's own and a mod's alike, and a touch scheme's answer laid over it is settled with it. Samus settles nothing of the
/// controls: what a press does in the state she is in is the scheme's to say.
/// </summary>
/// <remarks>
/// It settles:
/// <list type="bullet">
/// <item>the manners a scheme gives (<see cref="Actions.Manners"/>): keeping to a diagonal, aiming as she runs, never walking
/// backwards, the touch screen's wall jump, and running unasked;</item>
/// <item>the player's AUTO RUN and MOONWALK, given as the commands <see cref="Actions.AutoRun"/> and <see cref="Actions.Moonwalk"/>
/// (#5253);</item>
/// <item>the items used at once, and the one in her hand;</item>
/// <item>standing still, and the way away from a wall held after the touch screen's wall jump (#4854);</item>
/// <item>rolling up (<see cref="GameAction.Crawl"/>): a press of down where the cartridge has it curl her up, and the quick morph,
/// while the player has not given MORPH a button; and a press of MORPH, into the ball or out of it, from what she is doing (#5255).</item>
/// </list>
/// The manners any game may have are the engine's parts (<see cref="SchemeManners"/>, <see cref="HeldAway"/>); what is hers alone
/// is here: the rolling up, the moonwalk, aiming as she runs, and what play held to the cartridge's leaves out.
/// </remarks>
/// <param name="configuration">The player's configuration, which it settles AUTO RUN and MOONWALK by.</param>
/// <param name="mapping">The player's buttons for the schemes' inputs: whether MORPH has one.</param>
public abstract class SamusScheme(IConfiguration configuration, InputMapping mapping) : ControlScheme
{
    /// <summary>For how many played updates the touch controls' wall jump holds the way away from its wall: 300 ms (#4854).</summary>
    private const int HeldAwayUpdates = 18;

    /// <summary>The manners settled here, which are not among the commands.</summary>
    private static readonly GameAction[] Settled = [Actions.KeepAngle, Actions.AimRunning, Actions.NoMoonwalk, Actions.EasyWallJump];

    /// <summary>The intents her aim's diagonals are asked by.</summary>
    private static readonly AngleIntents Angles = new(Actions.AngleUp, Actions.AngleDown);

    /// <summary>The way away from the wall the touch controls' wall jump launched her from, held for her (#4854).</summary>
    private readonly HeldAway _heldAway = new(HeldAwayUpdates);

    /// <inheritdoc/>
    /// <remarks>
    /// Using an item at once, or whatever is in her hand, is the shot, or for the X-ray scope the run it is looked through
    /// by. Keeping to a diagonal, up and down do no aiming (<see cref="KeepingAngle"/>). Standing still, on the ground, makes
    /// a way held a turn to face it, and a way held with up or down an aim that way. And the way away from a wall is held
    /// where it is held for her (<see cref="HeldAway"/>). Asked once each played update, which counts that hold down.
    /// </remarks>
    public sealed override GameInput Settle(GameInput intents, SchemeSituation given)
    {
        ArgumentNullException.ThrowIfNull(intents);
        SamusSituation situation = SamusSituation.Of(given);
        GameInput input = intents;
        ControlSettings controls = configuration.Get<ControlSettings>();
        bool runsUnasked = SchemeManners.RunsUnasked(input, Actions.AutoRun, controls.AutoRun && !situation.HeldToCartridge);
        bool moonwalks = controls.Moonwalk && !input.IsHeld(Actions.NoMoonwalk);
        bool wallJumps = input.IsHeld(Actions.EasyWallJump) && situation.SpinsTowardWall && !situation.HeldToCartridge;
        bool keepsAngle = input.IsHeld(Actions.KeepAngle), aimsRunning = input.IsHeld(Actions.AimRunning);
        foreach (GameAction manner in Settled.Append(Actions.AutoRun))
            input = input.Without(manner);
        input = input.With([.. runsUnasked ? new[] { Actions.AutoRun } : [], .. moonwalks ? new[] { Actions.Moonwalk } : [], .. wallJumps ? new[] { Actions.WallJump } : []], []);
        if (aimsRunning)
            input = AimingAsSheRuns(input, situation);
        if (keepsAngle)
            input = SchemeManners.KeepingAngle(input, situation, StanceOf(situation.State), Angles);
        foreach ((GameAction uses, string item) in Actions.ItemUses)
            input = SchemeManners.Meaning(input, uses, UsedBy(item));
        input = SchemeManners.Meaning(input, Actions.UseInHand, UsedBy(situation.InHand)).Without(Actions.UseInHand);
        bool morphs = (input.WasPressed(GameAction.Crawl) && MorphFits(situation)) || (!MorphIsMapped && (RollsUp(input, situation) || QuickMorphs(input, situation)));
        input = input.Without(GameAction.Crawl);
        if (morphs)
            input = input.With([], [GameAction.Crawl]);
        return _heldAway.In(input.IsHeld(Actions.StandStill) && SchemeManners.StandsOnFeet(situation) ? SchemeManners.StandingStill(input, Angles) : input, situation.LaunchedAway);
    }

    /// <summary>
    /// Whether a press of down rolls her up, as the cartridge has it: crouched, out of a wall jump, or aiming straight down in
    /// a jump, a fall or a spin, where she may crawl.
    /// </summary>
    private static bool RollsUp(GameInput input, SamusSituation situation) =>
        input.WasPressed(GameAction.Down) && situation.MayCrawl && situation.State switch
        {
            CrouchingState or WallJumpingState => true,
            JumpingState or FallingState or SpinJumpingState => situation.Aim == Aim.Down,
            _ => false,
        };

    /// <summary>Whether the player has given the scheme's MORPH a button: then down rolls her up nowhere, and MORPH alone does (#5255). A scheme without MORPH has none.</summary>
    public bool MorphIsMapped => Has(GameAction.Crawl.Name) && mapping.ButtonsOf(this, GameAction.Crawl.Name).Count > 0;

    /// <summary>
    /// Whether a press of MORPH asks something of what she is doing: out of the ball, to a crouch; into it out of standing, a
    /// run, a crouch, a turn, a moonwalk, a stop at a wall, or any jump or fall, where she may crawl. Held to the cartridge's,
    /// whose CLASSIC has no MORPH, it asks nothing.
    /// </summary>
    private static bool MorphFits(SamusSituation situation) =>
        !situation.HeldToCartridge && (situation.State is CrawlingState || (situation.MayCrawl && situation.State is StandingState or RunningState or CrouchingState
            or TurningState or MoonwalkingState or WallStoppedState or JumpingState or FallingState or SpinJumpingState or WallJumpingState));

    /// <summary>Whether the item cancel and down held together ask for the quick morph, where her rules have one (<see cref="SamusSituation.QuickMorphs"/>).</summary>
    private static bool QuickMorphs(GameInput input, SamusSituation situation) =>
        situation.QuickMorphs && input.IsHeld(Actions.ItemCancel) && input.IsHeld(GameAction.Down);

    /// <summary>How she stands in <paramref name="state"/>, for keeping to a diagonal: stopped at a wall she stands, and her spin jump spins; the rest as every player's.</summary>
    /// <param name="state">Her state; none with no one in play.</param>
    private static SchemeStance StanceOf(PlayerState? state) => state switch
    {
        WallStoppedState => SchemeStance.Standing,
        SpinJumpingState => SchemeStance.Spinning,
        _ => SchemeManners.StanceOf(state),
    };

    /// <summary>
    /// <paramref name="input"/> as she aims down and runs (<see cref="Actions.AimRunning"/>), as in Zero Mission and Fusion: down
    /// pressed with a way held is down held, and as a runner at full boost has the way let go, down held is down pressed.
    /// </summary>
    private static GameInput AimingAsSheRuns(GameInput input, SamusSituation situation)
    {
        if (!input.IsHeld(GameAction.Down))
            return input;
        if (SchemeManners.GoesAcross(input))
            return situation.State is StandingState or RunningState or TurningState ? input.Without(GameAction.Down).With([GameAction.Down], []) : input;
        return situation.State is RunningState && situation.Boosting ? input.With([], [GameAction.Down]) : input;
    }

    /// <summary>What uses <paramref name="item"/> once it is in hand: the run for the X-ray scope, the shot for every other.</summary>
    /// <param name="item">The item's name; empty for none in hand, when it is the shot.</param>
    private static GameAction UsedBy(string item) => item == Equipment.XrayScope ? Actions.Run : GameAction.Attack;
}
