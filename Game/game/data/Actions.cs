using Engine.Input;

namespace Game.Data;

/// <summary>The intents this game adds to the engine's own: what play and the menus read, never buttons.</summary>
[Engine.Mods.ModNames("Intents")]
public static class Actions
{
    /// <summary>Run.</summary>
    public static GameAction Run { get; } = new("run");

    /// <summary>Run from now on without the run held, or, pressed again, stop: with AUTO RUN on, the first press has her walk and the next run again.</summary>
    public static GameAction ToggleRun { get; } = new("toggle_run");

    /// <summary>Move on to the next item.</summary>
    public static GameAction ItemSelect { get; } = new("item_select");

    /// <summary>Put the selected item away.</summary>
    public static GameAction ItemCancel { get; } = new("item_cancel");

    /// <summary>Aim diagonally up.</summary>
    public static GameAction AngleUp { get; } = new("angle_up");

    /// <summary>Aim diagonally down.</summary>
    public static GameAction AngleDown { get; } = new("angle_down");

    /// <summary>Choose the Missiles, or, chosen already, put them away for the beam.</summary>
    public static GameAction ChooseMissile { get; } = new("choose_missile");

    /// <summary>Choose the Super Missiles, or, chosen already, put them away for the beam.</summary>
    public static GameAction ChooseSuperMissile { get; } = new("choose_super_missile");

    /// <summary>Choose the Power Bombs, or, chosen already, put them away for the beam.</summary>
    public static GameAction ChoosePowerBomb { get; } = new("choose_power_bomb");

    /// <summary>Choose the X-ray scope, or, chosen already, put it away for the beam.</summary>
    public static GameAction ChooseXray { get; } = new("choose_xray");

    /// <summary>Choose the grapple beam, or, chosen already, put it away for the beam.</summary>
    public static GameAction ChooseGrapple { get; } = new("choose_grapple");

    /// <summary>Choosing an item, each with the thing it chooses (#4295, #4627): pressed by a scheme's button for it, or by the pointer on its icon on the HUD.</summary>
    public static IReadOnlyList<(GameAction Action, string Item)> ItemChoices { get; } =
    [
        (ChooseMissile, Amounts.Missiles), (ChooseSuperMissile, Amounts.SuperMissiles), (ChoosePowerBomb, Amounts.PowerBombs),
        (ChooseXray, Equipment.XrayScope), (ChooseGrapple, Equipment.GrappleBeam),
    ];

    /// <summary>Fire a Missile at once, whatever is chosen.</summary>
    public static GameAction UseMissile { get; } = new("use_missile");

    /// <summary>Fire a Super Missile at once, whatever is chosen.</summary>
    public static GameAction UseSuperMissile { get; } = new("use_super_missile");

    /// <summary>Lay a Power Bomb at once, whatever is chosen.</summary>
    public static GameAction UsePowerBomb { get; } = new("use_power_bomb");

    /// <summary>Look through the X-ray scope while this is held, whatever is chosen.</summary>
    public static GameAction UseXray { get; } = new("use_xray");

    /// <summary>Fire the grapple beam, and keep it out while this is held, whatever is chosen.</summary>
    public static GameAction UseGrapple { get; } = new("use_grapple");

    /// <summary>Use what is armed: its shot, the beam's or a bomb with nothing armed, or, for the X-ray scope, looking through it. It is what a scheme's own shot button gives; <c>attack</c> fires the beam or lays a bomb, whatever is armed.</summary>
    public static GameAction UseInHand { get; } = new("use_in_hand");

    /// <summary>Let loose the special attack of the one beam she carries, fully charged, for a Power Bomb.</summary>
    public static GameAction SpecialAttack { get; } = new("special_attack");

    /// <summary>
    /// Throw a spread of bombs in the ball, her beam charged for one: held, it is wound up to be thrown higher, and pressed, it is
    /// thrown.
    /// </summary>
    public static GameAction BombSpread { get; } = new("bomb_spread");

    /// <summary>A crystal flash, asked for as a power bomb's blast ends about her.</summary>
    public static GameAction CrystalFlash { get; } = new("crystal_flash");

    /// <summary>
    /// Aim up, and nothing else: straight up on the ground, and as near to it as her pose has elsewhere. Where <c>up</c> stands her up
    /// out of a crouch too, and with the way she faces held she sets off or stands, this does neither.
    /// </summary>
    public static GameAction AimUp { get; } = new("aim_up");

    /// <summary>Have ammunition out while this is held: the Power Bombs rolled up in the ball, and otherwise the Missiles or the Super Missiles.</summary>
    public static GameAction ReadyAmmunition { get; } = new("ready_ammunition");

    /// <summary>On the ground, stand and not walk: the directions turn her and aim. In the air she steers as ever.</summary>
    public static GameAction StandStill { get; } = new("stand_still");

    /// <summary>Jump off the wall within reach that she spins toward, with no turn away from it first.</summary>
    public static GameAction WallJump { get; } = new("wall_jump");

    /// <summary>With the pause, pause on the equipment page and not the map.</summary>
    public static GameAction PauseOnEquipment { get; } = new("pause_on_equipment");

    /// <summary>Turn the pause screen's page back.</summary>
    public static GameAction MenuPageLeft { get; } = new("menu_page_left");

    /// <summary>Turn the pause screen's page on.</summary>
    public static GameAction MenuPageRight { get; } = new("menu_page_right");

    /// <summary>Go to the title's menu before the one shown, round past the first: the saves, the settings and the mods.</summary>
    public static GameAction MenuPrevious { get; } = new("menu_previous");

    /// <summary>Go to the title's menu after the one shown, round past the last: the saves, the settings and the mods.</summary>
    public static GameAction MenuNext { get; } = new("menu_next");

    /// <summary>The menus' other button, the cartridge's SELECT: what it does is each screen's own.</summary>
    public static GameAction MenuOther { get; } = new("menu_other");

    /// <summary>The menus' third button, the cartridge's X: what it does is each screen's own.</summary>
    public static GameAction MenuThird { get; } = new("menu_third");

    /// <summary>The menus' fourth button, the cartridge's Y: what it does is each screen's own.</summary>
    public static GameAction MenuFourth { get; } = new("menu_fourth");

    /// <summary>
    /// Whether <paramref name="input"/> asks a menu for <paramref name="action"/>, but not with confirm or the pause, as one button the
    /// player put both on gives them: that press is confirm's.
    /// </summary>
    /// <param name="input">What is asked for on this update.</param>
    /// <param name="action">One of the menus' own whose doing is each screen's.</param>
    public static bool AsksInMenu(GameInput input, GameAction action) =>
        input.WasPressed(action) && !input.WasPressed(GameAction.Confirm) && !input.WasPressed(GameAction.Pause);

    /// <summary>Every one of them, each something the player asks for: what CUSTOM has an input for, and what a scheme may answer. What the settling alone tells Samus is among the <see cref="Commands"/>.</summary>
    public static IReadOnlyList<GameAction> All { get; } =
    [
        Run, ToggleRun, ItemSelect, ItemCancel, AngleUp, AngleDown, AimUp, .. ItemChoices.Select(choice => choice.Action), UseMissile, UseSuperMissile, UsePowerBomb, UseXray, UseGrapple,
        UseInHand, SpecialAttack, BombSpread, CrystalFlash, ReadyAmmunition, StandStill, WallJump, PauseOnEquipment, MenuPageLeft, MenuPageRight, MenuPrevious, MenuNext, MenuOther, MenuThird, MenuFourth,
    ];

    /// <summary>
    /// The intents that fire a shot, whichever it is: the beam or a bomb, an item's own, the special attack and the spread. A mod's item is
    /// fired by the intent it names (<see cref="Shots"/>).
    /// </summary>
    public static IReadOnlySet<GameAction> Firing { get; } = new HashSet<GameAction> { GameAction.Attack, UseMissile, UseSuperMissile, UsePowerBomb, UseGrapple, SpecialAttack, BombSpread };

    /// <summary>
    /// The seven actions of play, which the player puts on the controller's buttons, one on each, in the order the options
    /// page lists them: the shot, the jump, and this game's own.
    /// </summary>
    public static IReadOnlyList<GameAction> Play { get; } = [GameAction.Attack, GameAction.Jump, Run, ItemSelect, ItemCancel, AngleUp, AngleDown];

    /// <summary>
    /// The control each action of play is on in a new game: the cartridge's own layout of its controller's seven
    /// buttons that can be given an action. The cartridge keeps which is on which with each saved game; this game keeps it
    /// with the player's settings, one set shared by every game (#4647).
    /// </summary>
    public static Dictionary<string, string> StandardControls => new()
    {
        [GameAction.Attack.Name] = Controls.X,
        [GameAction.Jump.Name] = Controls.A,
        [Run.Name] = Controls.B,
        [ItemSelect.Name] = Controls.Select,
        [ItemCancel.Name] = Controls.Y,
        [AngleUp.Name] = Controls.R,
        [AngleDown.Name] = Controls.L,
    };

    /// <summary>
    /// The buttons each of the cartridge's controls is bound to until the player chooses otherwise: a key, and the
    /// button of a controller that lies where the control lies on the cartridge's own (its A to the right, its B at
    /// the bottom, its X at the top, its Y to the left). The menus' confirming and cancelling are the engine's actions,
    /// on the cartridge's keys for A and B; on a controller they follow the letters printed on it, confirming on its A
    /// and cancelling on its B wherever those lie (<see cref="FaceButtons.MenuButton"/>). (Start, the engine's pause,
    /// confirms too, as the menus themselves say.)
    /// </summary>
    public static Dictionary<string, List<string>> StandardBindings => new()
    {
        [GameAction.Confirm.Name] = ["key:X"],
        [GameAction.Cancel.Name] = ["key:C"],
        [Controls.A] = ["key:X", "face:1"],
        [Controls.B] = ["key:C", "face:0"],
        [Controls.X] = ["key:Z", "face:3"],
        [Controls.Y] = ["key:S", "face:2"],
        [Controls.Select] = ["key:A", "pad:4"],
        [Controls.R] = ["key:D", "pad:10"],
        [Controls.L] = ["key:F", "pad:9"],
    };

    /// <summary>The controller's triggers, which the cartridge's has none of: from one of the title's menus to the next.</summary>
    public static IReadOnlyList<string> LeftTrigger { get; } = ["axis:4+"];

    /// <inheritdoc cref="LeftTrigger"/>
    public static IReadOnlyList<string> RightTrigger { get; } = ["axis:5+"];
}

/// <summary>
/// The buttons of the cartridge's controller that an action of play can be on, by the names the options keep them
/// under. The directions and Start are not among them: the cartridge keeps those as they are.
/// </summary>
[NotForMods("The player's options name the cartridge's buttons by these; data and code go by the actions.")]
public static class Controls
{
    /// <summary>The A button.</summary>
    public const string A = "a";

    /// <summary>The B button.</summary>
    public const string B = "b";

    /// <summary>The X button.</summary>
    public const string X = "x";

    /// <summary>The Y button.</summary>
    public const string Y = "y";

    /// <summary>The Select button.</summary>
    public const string Select = "select";

    /// <summary>The left shoulder button.</summary>
    public const string L = "l";

    /// <summary>The right shoulder button.</summary>
    public const string R = "r";

    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<string> All { get; } = [A, B, X, Y, Select, L, R];
}
