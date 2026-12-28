using Engine.Core;
using Engine.Input;
using Game.Data;

namespace Game.Schemes;

/// <summary>
/// CUSTOM (#5680): an input for every intent there is, the menus' among them, each named as its intent and answered as it. Its
/// inputs are made of the list of intents itself, the engine's, the game's (<see cref="Actions.All"/>) and those the mods that are on
/// declare (<see cref="DeclaredIntents"/>, #5690), so that one added to it has its row on the Mapping page with nothing added
/// here. A scheme's rule and a command of the settling are no intents (#5687, #5689), and have none. It begins on the buttons CLASSIC and the menus have by
/// default, CLASSIC's shot being the use of what is armed, and an intent neither has a button for is on none until the player gives it one.
/// </summary>
/// <param name="shared">What every scheme goes by.</param>
/// <param name="declared">Asked for the intents the mods that are on declare, each time its inputs are, as mods are switched meanwhile.</param>
public sealed class CustomScheme(SharedControls shared, Func<IReadOnlyList<DeclaredIntent>> declared) : SamusScheme(shared)
{
    /// <summary>The name the settings keep it by.</summary>
    public const string Called = "CUSTOM";

    /// <summary>The words of the intents that are no input of CLASSIC's, by name. One that has none here is known by its name (<see cref="InputOf"/>).</summary>
    private static readonly Dictionary<GameAction, string> Words = new()
    {
        [GameAction.Crawl] = "mapping_morph",
        [GameAction.FaceLeft] = "mapping_face_left",
        [GameAction.FaceRight] = "mapping_face_right",
        [GameAction.Pause] = "mapping_pause",
        [GameAction.Confirm] = "mapping_confirm",
        [GameAction.Cancel] = "mapping_cancel",
        [GameAction.MenuUp] = "mapping_menu_up",
        [GameAction.MenuDown] = "mapping_menu_down",
        [GameAction.MenuLeft] = "mapping_menu_left",
        [GameAction.MenuRight] = "mapping_menu_right",
        [Actions.ChooseMissile] = "mapping_select_missile",
        [Actions.ChooseSuperMissile] = "mapping_select_super_missile",
        [Actions.ChoosePowerBomb] = "mapping_select_power_bomb",
        [Actions.ChooseXray] = "mapping_select_xray",
        [Actions.ChooseGrapple] = "mapping_select_grapple",
        [Actions.UseMissile] = "mapping_missile",
        [Actions.UseSuperMissile] = "mapping_super_missile",
        [Actions.UsePowerBomb] = "mapping_power_bomb",
        [Actions.UseXray] = "mapping_xray",
        [Actions.UseGrapple] = "mapping_grapple",
        [GameAction.Attack] = "mapping_beam",
        [Actions.ToggleRun] = "mapping_toggle_run",
        [Actions.StandStill] = "mapping_stand_still",
        [Actions.ReadyAmmunition] = "mapping_ready_ammunition",
        [Actions.WallJump] = "mapping_wall_jump",
        [Actions.PauseOnEquipment] = "mapping_pause_on_equipment",
        [Actions.MenuPageLeft] = "mapping_menu_page_left",
        [Actions.MenuPageRight] = "mapping_menu_page_right",
        [Actions.MenuPrevious] = "mapping_menu_previous",
        [Actions.MenuNext] = "mapping_menu_next",
        [Actions.MenuOther] = "mapping_menu_other",
        [Actions.MenuThird] = "mapping_menu_third",
        [Actions.MenuFourth] = "mapping_menu_fourth",
        [Actions.AimUp] = "mapping_aim_up",
        [Actions.SpecialAttack] = "mapping_special_attack",
        [Actions.BombSpread] = "mapping_bomb_spread",
        [Actions.CrystalFlash] = "mapping_crystal_flash",
    };

    /// <summary>The buttons the menus and the pause have by default, by their intents: the menus' directions are on the player's.</summary>
    private static readonly Dictionary<GameAction, IReadOnlyList<string>> MenuButtons = new()
    {
        [GameAction.Pause] = Options.StandardBindings[GameAction.Pause.Name],
        [GameAction.Confirm] = [.. Actions.StandardBindings[GameAction.Confirm.Name], InputMapping.PrintedConfirm],
        [GameAction.Cancel] = [.. Actions.StandardBindings[GameAction.Cancel.Name], InputMapping.PrintedCancel],
        [GameAction.MenuUp] = Options.StandardBindings[GameAction.Up.Name],
        [GameAction.MenuDown] = Options.StandardBindings[GameAction.Down.Name],
        [GameAction.MenuLeft] = Options.StandardBindings[GameAction.Left.Name],
        [GameAction.MenuRight] = Options.StandardBindings[GameAction.Right.Name],
        [Actions.MenuPageLeft] = Actions.StandardBindings[Controls.L],
        [Actions.MenuPageRight] = Actions.StandardBindings[Controls.R],
        [Actions.MenuPrevious] = Actions.LeftTrigger,
        [Actions.MenuNext] = Actions.RightTrigger,
        [Actions.MenuOther] = Actions.StandardBindings[Controls.Select],
        [Actions.MenuThird] = Actions.StandardBindings[Controls.X],
        [Actions.MenuFourth] = Actions.StandardBindings[Controls.Y],
    };

    /// <summary>Its inputs for the engine's intents and the game's, in the order the player is shown them: CLASSIC's, and then every other intent's.</summary>
    private static readonly IReadOnlyList<SchemeInput> OwnInputs =
        [.. ClassicScheme.AllInputs.Select(input => OfClassic(input)).Concat(GameAction.Standard).Concat(Actions.All).Distinct().Select(InputOf)];

    /// <inheritdoc/>
    public override string Name => Called;

    /// <summary>The mods' intents its inputs were last made of, and its inputs with them.</summary>
    private (IReadOnlyList<DeclaredIntent> Of, IReadOnlyList<SchemeInput> Inputs) _made = ([], OwnInputs);

    /// <summary>Its inputs, in the order the player is shown them: CLASSIC's, every other intent of the game's, and then the mods'.</summary>
    public override IReadOnlyList<SchemeInput> Inputs
    {
        get
        {
            IReadOnlyList<DeclaredIntent> now = declared();
            if (!ReferenceEquals(now, _made.Of))
                _made = (now, [.. OwnInputs, .. now.Select(each => new SchemeInput(each.Intent.Name, each.Words, []))]);
            return _made.Inputs;
        }
    }

    /// <summary>With a button for readying ammunition, ammunition is out only while it is held.</summary>
    protected override IReadOnlySet<string> Rules => IsMapped(Actions.ReadyAmmunition.Name) ? Readying : base.Rules;

    /// <summary>Its rules while ammunition is readied by a button.</summary>
    private static readonly IReadOnlySet<string> Readying = new HashSet<string> { SchemeRule.ReadiesAmmunition };

    /// <summary>The intent CLASSIC's <paramref name="input"/> asks for: that of its name, but the shot, which there is the use of what is armed.</summary>
    /// <param name="input">One of CLASSIC's inputs.</param>
    private static GameAction OfClassic(SchemeInput input) => input.Name == GameAction.Attack.Name ? Actions.UseInHand : new GameAction(input.Name);

    /// <summary>The input for <paramref name="intent"/>: with CLASSIC's words and buttons where CLASSIC has it, and known by the intent's own name, written out, where it has no words.</summary>
    /// <param name="intent">Any intent.</param>
    public static SchemeInput InputOf(GameAction intent) => ClassicScheme.AllInputs.FirstOrDefault(input => OfClassic(input) == intent) is { } classic
        ? classic with { Name = intent.Name }
        : new SchemeInput(intent.Name, Words.GetValueOrDefault(intent) ?? intent.Name.Replace('_', ' ').ToUpperInvariant(), MenuButtons.GetValueOrDefault(intent) ?? []);

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        PlayInputs.Pass(Inputs, inputs, intents);
    }

    /// <summary>
    /// Makes <paramref name="pressed"/> the one button of <paramref name="input"/> among <paramref name="kept"/>, taking it from
    /// any other that has it. One of play and one of the menus may share a button, as they do by default: a button given to a
    /// shot is not taken from the menus' confirming.
    /// </summary>
    /// <param name="kept">The player's buttons for the scheme, by its inputs' names.</param>
    /// <param name="input">The input's name.</param>
    /// <param name="pressed">The button, as a binding writes it.</param>
    public static void Bind(Dictionary<string, List<string>> kept, string input, string pressed)
    {
        ArgumentNullException.ThrowIfNull(kept);
        bool ofMenus = new GameAction(input).IsOfMenus;
        foreach ((string other, List<string> buttons) in kept)
        {
            if (new GameAction(other).IsOfMenus == ofMenus)
                buttons.Remove(pressed);
        }
        kept[input] = [pressed];
    }
}
