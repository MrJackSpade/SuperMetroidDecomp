using Engine.Actors;
using Engine.Configuration;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Game.Settings;

namespace Game.Schemes;

/// <summary>
/// A control scheme of Samus's (#5254): its own answer to the inputs, and then what it settles of that answer in her
/// situation and with the player's configuration, into the commands she carries out. Every scheme play is in is one, the
/// game's own and a mod's alike, and a touch scheme's answer laid over it is settled with it. Samus settles nothing of the
/// controls: what a press does in the state she is in is the scheme's to say.
/// </summary>
/// <remarks>
/// It settles, in this order:
/// <list type="bullet">
/// <item>the player's AUTO RUN, which gives the run (#5253, #5682), and the run toggled, which gives it or takes AUTO RUN's away;</item>
/// <item>the scheme's own rules of how its inputs are read (<see cref="SchemeRule"/>, #5689): aiming as she runs, and keeping to a diagonal;</item>
/// <item>what she is armed with (<see cref="Armament"/>, #5684): the item intents change it, and each shot becomes what it fires;</item>
/// <item>what a code of things held together comes to (<see cref="HeldTogether"/>, #5683), and the spread of bombs (#5691);</item>
/// <item>rolling up (<see cref="GameAction.Crawl"/>): a press of down where the cartridge has it curl her up, while the player has not
/// given MORPH a button; and a press of MORPH, into the ball or out of it, from what she is doing (#5255);</item>
/// <item>standing still, and the way away from a wall held after the touch screen's wall jump (#4854);</item>
/// <item>walking backwards, by the player's MOONWALK, and shooting as aimed (#5685); and both diagonals held, which are aiming up (#5692);</item>
/// <item>what the mods' own rules of the controls add (<see cref="ControlRules"/>, #5700).</item>
/// </list>
/// The rules any game may have are the engine's parts (<see cref="SchemeRules"/>, <see cref="HeldAway"/>); what is hers alone is here.
/// The item intents stay among what she is given, as something the player asks for; she carries none of them out.
/// </remarks>
/// <param name="shared">What every scheme of hers goes by: the player's configuration and buttons, what is armed, what is held together, and the mods' rules.</param>
public abstract partial class SamusScheme(SharedControls shared) : ControlScheme
{
    /// <summary>For how many played updates the touch controls' wall jump holds the way away from its wall: 300 ms (#4854).</summary>
    private const int HeldAwayUpdates = 18;

    /// <summary>The intents her aim's diagonals are asked by.</summary>
    private static readonly AngleIntents Angles = new(Actions.AngleUp, Actions.AngleDown);

    /// <summary>The way away from the wall the touch controls' wall jump launched her from, held for her (#4854).</summary>
    private readonly HeldAway _heldAway = new(HeldAwayUpdates);

    /// <summary>
    /// Whether the shot has been held on since her beam was charged as far as a spread of bombs asks for: as her weapons last took a
    /// shot, and as they will have it if they take this update's.
    /// </summary>
    private bool _heldSinceCharged, _heldSinceChargedNow;

    /// <summary>What the scheme's settings are read from.</summary>
    private IConfiguration Configuration => shared.Configuration;

    /// <summary>AUTO RUN (#4290): Samus runs without the run held, as in the Game Boy Advance games.</summary>
    [Configuration("Controls:AutoRun")]
    private partial bool AutoRun { get; }

    /// <summary>The cartridge's MOONWALK (#4460): walking backwards while aiming.</summary>
    [Configuration("Gameplay:Moonwalk")]
    private partial bool Moonwalk { get; }

    /// <summary>What she is armed with, which every scheme in use shares.</summary>
    protected Armament Armed => shared.Armed;

    /// <summary>The rules the scheme plays by (<see cref="SchemeRule"/>), for as long as it is in use. Plainly none.</summary>
    protected virtual IReadOnlySet<string> Rules { get; } = new HashSet<string>();

    /// <summary>What the scheme says is chosen, which the HUD shows under <see cref="SchemeRule.ShowsItsChoice"/>. Plainly nothing.</summary>
    protected virtual string ChoiceShown => "";

    /// <summary>Whether an input of the scheme's own is held that keeps an open scope where it is, though something else has been armed since. Plainly none.</summary>
    protected virtual bool HoldsScopeOpen => false;

    /// <inheritdoc/>
    /// <remarks>Asked once each played update, which counts the hold of the way away from a wall down, and applies what the update asks of what is armed.</remarks>
    public sealed override GameInput Settle(GameInput intents, SchemeSituation given)
    {
        ArgumentNullException.ThrowIfNull(intents);
        SamusSituation situation = SamusSituation.Of(given);
        IReadOnlySet<string> rules = Rules;

        if (intents.WasPressed(Actions.ToggleRun))
            shared.RunIsToggled = !shared.RunIsToggled;

        // Run held at rest keeps her dash's momentum, which AUTO RUN has never done: it is held for her only while she goes a way. A
        // scheme whose run AUTO RUN turns about has her run unheld at rest too, and walk with it held.
        bool turnsRunAbout = rules.Contains(SchemeRule.TurnsRunAbout);
        GameInput input = AutoRun != shared.RunIsToggled && !situation.HeldToCartridge && !rules.Contains(SchemeRule.SettlesRunning) && !turnsRunAbout
            && SchemeRules.GoesAcross(intents) ? intents.With([Actions.Run], []) : intents;
        // What asks whether anything is held still asks of the player's hands, as Redux's own turning about leaves its
        // controller's buttons as they are.
        if (turnsRunAbout && AutoRun && !situation.HeldToCartridge)
            input = (input.IsHeld(Actions.Run) ? input.Without(Actions.Run) : input.With([Actions.Run], [])).HoldingAnything(intents.AnyHeld);

        // A scheme that says itself when she runs has her walk there while the run is toggled.
        if (rules.Contains(SchemeRule.SettlesRunning) && shared.RunIsToggled)
            input = input.Without(Actions.Run);
        if (rules.Contains(SchemeRule.AimsRunning))
            input = AimingAsSheRuns(input, situation);
        if (rules.Contains(SchemeRule.KeepsAngle) && (input.IsHeld(Actions.AngleUp) || input.IsHeld(Actions.AngleDown)))
            input = SchemeRules.KeepingAngle(input, situation, StanceOf(situation.State), Angles, shoots: Armed.PressesShot(input));

        bool forgetsCharge = Armed.Choose(input, situation, rules.Contains(SchemeRule.ReadiesAmmunition));
        Armed.ShowChoice(rules.Contains(SchemeRule.ShowsItsChoice) ? ChoiceShown : null);
        shared.Held.Take(input, Armed.Shots, usesScope: Equipment.IsLookedThrough(Armed.Selected));
        input = Codes(BombSpread(Shots(input, situation, forgetsCharge), situation, forgetsCharge));
        if (forgetsCharge)
            input = input.With([], [Commands.ForgetCharge]);
        if (HoldsScopeOpen && situation.ScopeIsOpen && !input.IsHeld(Actions.UseXray))
            input = input.With([Commands.HoldScopeOpen], []);

        bool morphs = (input.WasPressed(GameAction.Crawl) && MorphFits(situation)) || (!MorphIsMapped && RollsUp(input, situation));
        input = input.Without(GameAction.Crawl);
        if (morphs)
            input = input.With([], [GameAction.Crawl]);
        if (input.IsHeld(Actions.StandStill) && SchemeRules.StandsOnFeet(situation))
            input = SchemeRules.StandingStill(input, Angles);
        input = _heldAway.In(input, situation.LaunchedAway);

        if (Moonwalk && !rules.Contains(SchemeRule.NeverMoonwalks) && WalksBackwards(input, situation))
            input = input.With([Commands.Moonwalk], []);
        if (rules.Contains(SchemeRule.ShootsAsAimed) && situation.State is SpinJumpingState && Armed.Shots.ArePressedAfresh(input))
            input = input.With([], [Commands.ShootAsAimed]);
        if (input.IsHeld(Actions.AngleUp) && input.IsHeld(Actions.AngleDown))
            input = input.Without(Actions.AngleUp).Without(Actions.AngleDown).With([Actions.AimUp], []);
        // The mods' rules are none while play is held to the game's own (SamusSchemes.Shared).
        return shared.Rules.AddTo(input, intents, situation, this, shared.Mapping);
    }

    /// <summary>
    /// <paramref name="input"/> with each shot asked for as what it fires: an item used by a button of its own fires what the item does as
    /// she now is, or the plain shot where it has none there or she has none of it; what is armed is used as itself; the shot
    /// with the Power Bombs armed and the beam fully charged is its special attack. A shot pressed on the update before, or
    /// handed to this one by a change of pose, is given as what is armed now, with a mark that it is no fresh press.
    /// </summary>
    /// <param name="input">What is asked, as the scheme's rules have it read.</param>
    /// <param name="situation">Samus as she stands.</param>
    /// <param name="forgetsCharge">Whether the update's item intents have her forget her charge.</param>
    private GameInput Shots(GameInput input, SamusSituation situation, bool forgetsCharge)
    {
        string armed = Armed.Selected;
        foreach ((string item, HandItemData data) in Armed.Items)
        {
            if (data.UsedBy is { } name && new GameAction(name) is var uses && (input.IsHeld(uses) || input.WasPressed(uses)))
                input = As(input, uses, item == armed || Armed.CanTake(item) ? UseOf(item, situation) : Equipment.IsLookedThrough(item) ? null : GameAction.Attack);
        }

        input = As(input, Actions.UseInHand, UseOf(armed, situation));

        bool mayAttack = situation.Form != Player.Crawling && situation.State is not (SpinJumpingState or WallJumpingState);
        bool charged = situation.ChargedForSpecialAttack && !forgetsCharge;
        if (!(mayAttack && charged && Armed.CanTake(Amounts.PowerBombs)))
            input = input.Without(Actions.SpecialAttack);
        if (mayAttack && charged && armed == Amounts.PowerBombs && input.IsHeld(GameAction.Attack))
            input = As(input, GameAction.Attack, Actions.SpecialAttack);

        // Neither is a press the player makes on this update: the marks say so, for her firing alone, which takes a press made too soon for
        // some weapons and a shot her last change of pose left it, and needs to be told what each fires now.
        bool wasPressed = Armed.PressesShot(situation.InputBefore);
        if ((wasPressed || situation.ShotIsHanded) && !Armed.Shots.ArePressed(input))
        {
            input = input.With([], [Armed.ShotOf(armed, situation.Form), .. wasPressed ? new[] { Commands.ShotKept } : [], .. situation.ShotIsHanded ? new[] { Commands.ShotHanded } : []]);
        }

        return input;
    }

    /// <summary>What using <paramref name="item"/> is as she now is: looking through the X-ray scope, or its shot.</summary>
    /// <param name="item">The item, by name; empty for the beam alone.</param>
    /// <param name="situation">Samus as she stands, by her form.</param>
    private GameAction UseOf(string item, SamusSituation situation) => Equipment.IsLookedThrough(item) ? Actions.UseXray : Armed.ShotOf(item, situation.Form);

    /// <summary><paramref name="input"/> with <paramref name="means"/> held and pressed as <paramref name="intent"/> is, in its place; only without it where it means nothing.</summary>
    /// <param name="input">The commands as settled so far.</param>
    /// <param name="intent">What is asked for.</param>
    /// <param name="means">What it is told her as; null for nothing.</param>
    private static GameInput As(GameInput input, GameAction intent, GameAction? means)
    {
        if (means == intent)
            return input;
        bool held = input.IsHeld(intent), pressed = input.WasPressed(intent);
        input = input.Without(intent);
        return means is { } told && (held || pressed) ? input.With(held ? [told] : [], pressed ? [told] : []) : input;
    }

    /// <summary>
    /// The spread of bombs (#5691): the shot held on since her beam was charged for one, in the ball with bombs to lay there, is a
    /// spread, wound up higher for as long as down is held and thrown otherwise. What the player has been holding is kept here;
    /// her charge, what she can lay and how far the throw is wound are hers. A spread asked for by itself is given where she
    /// is charged for one and can throw it, and is nothing otherwise.
    /// </summary>
    /// <param name="input">The commands as settled so far, the shots among them as what they fire.</param>
    /// <param name="situation">Samus as she stands.</param>
    /// <param name="forgetsCharge">Whether the update's item intents have her forget her charge: it is then none.</param>
    private GameInput BombSpread(GameInput input, SamusSituation situation, bool forgetsCharge)
    {
        // Remembered by what her weapons took and not by what was held: while something else has her hands, a shot held is none to them.
        if (situation.TookShot)
            _heldSinceCharged = _heldSinceChargedNow;
        if (situation.ChargeWasForgotten)
            _heldSinceCharged = false;
        bool asked = input.IsHeld(Actions.BombSpread) || input.WasPressed(Actions.BombSpread);
        bool throws = situation.Form == Player.Crawling && situation.CanThrowSpread;
        if (asked && !throws)
            (input, asked) = (input.Without(Actions.BombSpread), false);
        bool charged = situation.ChargedForSpread && !forgetsCharge;
        _heldSinceChargedNow = Armed.Shots.AreHeld(input) && !forgetsCharge && (_heldSinceCharged || charged);
        if (asked)
            return input.Without(_heldSinceChargedNow ? GameAction.Attack : Actions.BombSpread);
        if (!throws || !_heldSinceChargedNow || !input.IsHeld(GameAction.Attack))
            return input;
        input = input.Without(GameAction.Attack);
        return input.IsHeld(GameAction.Down) ? input.With([Actions.BombSpread], []) : input.With([], [Actions.BombSpread]);
    }

    /// <summary><paramref name="input"/> with what the things held together ask for, where they are a code (<see cref="HeldTogether"/>).</summary>
    /// <param name="input">The commands as settled so far.</param>
    private GameInput Codes(GameInput input)
    {
        if (shared.Held.AsksCrystalFlash)
            input = input.With([Actions.CrystalFlash], []);
        return shared.Held.AsksGoldenTorizo ? input.With([Commands.GoldenTorizoCode], []) : input;
    }

    /// <summary>
    /// Whether she walks backwards: the way behind her is held, and she stands or walks backwards already with a shot held, or is
    /// stopped at a wall with an angle asked for. Both ways held are the way behind her in the first two, where the
    /// cartridge reads them as one.
    /// </summary>
    /// <param name="input">The commands as settled so far.</param>
    /// <param name="situation">Samus as she stands.</param>
    private bool WalksBackwards(GameInput input, SamusSituation situation)
    {
        (GameAction ahead, GameAction behind) = situation.Facing == Facing.Right ? (GameAction.Right, GameAction.Left) : (GameAction.Left, GameAction.Right);
        if (!input.IsHeld(behind))
            return false;
        return situation.State switch
        {
            StandingState or MoonwalkingState => Armed.Shots.AreHeld(input) && (!input.IsHeld(ahead) || situation.BothWaysReadAsOne),
            WallStoppedState => input.IsHeld(Actions.AngleUp) || input.IsHeld(Actions.AngleDown) || input.IsHeld(Actions.AimUp),
            _ => false,
        };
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
    public bool MorphIsMapped => Has(GameAction.Crawl.Name) && IsMapped(GameAction.Crawl.Name);

    /// <summary>Whether the player has a button on the scheme's input named <paramref name="input"/>.</summary>
    /// <param name="input">The name of one of the scheme's inputs.</param>
    public bool IsMapped(string input) => shared.Mapping.ButtonsOf(this, input).Count > 0;

    /// <summary>
    /// Whether a press of MORPH asks something of what she is doing: out of the ball, to a crouch; into it out of standing, a
    /// run, a crouch, a turn, a moonwalk, a stop at a wall, or any jump or fall, where she may crawl. Held to the cartridge's,
    /// whose CLASSIC has no MORPH, it asks nothing.
    /// </summary>
    private static bool MorphFits(SamusSituation situation) =>
        !situation.HeldToCartridge && (situation.State is CrawlingState || (situation.MayCrawl && situation.State is StandingState or RunningState or CrouchingState
            or TurningState or MoonwalkingState or WallStoppedState or JumpingState or FallingState or SpinJumpingState or WallJumpingState));

    /// <summary>How she stands in <paramref name="state"/>, for keeping to a diagonal: stopped at a wall she stands, and her spin jump spins; the rest as every player's.</summary>
    /// <param name="state">Her state; none with no one in play.</param>
    private static SchemeStance StanceOf(PlayerState? state) => state switch
    {
        WallStoppedState => SchemeStance.Standing,
        SpinJumpingState => SchemeStance.Spinning,
        _ => SchemeRules.StanceOf(state),
    };

    /// <summary>
    /// <paramref name="input"/> as she aims down and runs (<see cref="SchemeRule.AimsRunning"/>), as in Zero Mission and Fusion: down
    /// pressed with a way held is down held, and as a runner at full boost has the way let go, down held is down pressed.
    /// </summary>
    private static GameInput AimingAsSheRuns(GameInput input, SamusSituation situation)
    {
        if (!input.IsHeld(GameAction.Down))
            return input;
        if (SchemeRules.GoesAcross(input))
            return situation.State is StandingState or RunningState or TurningState ? input.Without(GameAction.Down).With([GameAction.Down], []) : input;
        return situation.State is RunningState && situation.Boosting ? input.With([], [GameAction.Down]) : input;
    }
}
