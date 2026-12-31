using Engine.Configuration;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Scripting;

namespace Game.Schemes;

/// <summary>
/// A way to play with the controls that is a mod's code (#5088). Its data says which inputs it has; once an update its code is
/// given what each is doing, and gives what the player wants. What you keep in <c>self</c> is there on the next update.
/// </summary>
[ModKind("scheme")]
[ModCodeTypes("""
    -- What an input of the scheme is doing: whether it is down, whether it went down on this update, and for a stick how far it is pulled each way, from -1 to 1, right and down being more.
    export type SchemeInput = { held: boolean, pressed: boolean, x: number, y: number }

    -- What the player wants, by the names of the intents, the game's and those the mods declare: an input passed on as it is, or true or false. One left out is not asked for.
    export type SchemeIntents = { [string]: SchemeInput | boolean }

    -- Samus as she stands as the update's input is read (#5254): her state ("standing", "crouching", "spin_jumping" and the rest, "" with no one in play), her form, her aim ("forward", "up", "down", "diagonal_up" or "diagonal_down"), the way she faces ("left" or "right"), whether she is on the ground, in another's hands or boosting, whether she may crawl, which she needs to roll up, how her arm is held in a jump or a fall ("at_rest", "out" or "forward"), what the controls have armed ("" for the beam alone), whether she spins toward a wall within reach, and whether play is held to the cartridge's.
    export type SchemeSituation = { state: string, form: string, aim: string, facing: string, on_ground: boolean, in_anothers_hands: boolean, boosting: boolean, may_crawl: boolean, arm: string, in_hand: string, spins_toward_wall: boolean, held_to_cartridge: boolean, owns: { [string]: boolean }, may_take: { [string]: boolean } }

    -- The player's settings of the controls (#5253): the control style and the touch screen's scheme, how solid the touch controls are, the sticks' deadzone and diagonal, AUTO RUN, MOONWALK, HAPTICS and BACKGROUND INPUT.
    export type SchemeConfiguration = { control_style: string, touch_scheme: string, touch_opacity: number, deadzone: number, diagonal: number, auto_run: boolean, moonwalk: boolean, haptics: boolean, background_input: boolean }

    -- What the code of a control scheme gives.
    export type SchemeCode = {
        -- One update: what the player wants, by what the scheme's own inputs are doing, each by its name. One the scheme does not declare is an error to ask for.
        -- It is given Samus as she stands and the player's settings of the controls too, and what it answers is settled into what Samus does as the game's own schemes' answers are: AUTO RUN and MOONWALK by the player's settings, unless the rules its data lists say otherwise.
        step: (self: Scheme, inputs: { [string]: SchemeInput }, situation: SchemeSituation, configuration: SchemeConfiguration) -> SchemeIntents,
        -- What the scheme has chosen of the items, by name, for one whose data plays by shows_its_choice: the HUD shows it whether or not it is armed. Nil or "" for nothing.
        shown: ((self: Scheme) -> string?)?,
        [string]: any,
    }
    """)]
internal sealed class SamusSchemeCode : SchemeCode
{
    /// <summary>What is armed as the code is told of it.</summary>
    private readonly Func<string> _armed;

    /// <summary>The code in <paramref name="content"/>'s file <paramref name="file"/>.</summary>
    /// <exception cref="ModCodeException">It cannot be run, or gives no <c>step</c>.</exception>
    /// <param name="content">The game's content, with the mods laid over it.</param>
    /// <param name="file">The file's path within the content.</param>
    /// <param name="intents">Every intent there is, the mods' among them.</param>
    /// <param name="armed">Asked for what the controls have armed.</param>
    public SamusSchemeCode(ContentLibrary content, string file, IReadOnlyList<GameAction> intents, Func<string> armed)
        : base(content, file, intents.Select(intent => intent.Name).ToHashSet())
    {
        _armed = armed;
    }

    /// <summary>Samus's situation as the code is given it (<c>SchemeSituation</c>).</summary>
    /// <inheritdoc/>
    protected override IEnumerable<(string Name, ModValue Value)> Told(SchemeSituation situation) => ToldOf(situation, _armed());

    /// <summary>Samus's situation as any control code is given it, with what is armed beside it.</summary>
    /// <param name="situation">Samus as she stands.</param>
    /// <param name="armed">What the controls have armed, by name; empty for the beam alone.</param>
    internal static IEnumerable<(string Name, ModValue Value)> ToldOf(SchemeSituation situation, string armed)
    {
        SamusSituation hers = SamusSituation.Of(situation);
        return
        [
            .. OfAnyPlayer(hers),
            ("boosting", ModValue.Of(hers.Boosting)),
            ("may_crawl", ModValue.Of(hers.MayCrawl)),
            ("arm", ModValue.Of(Words(hers.Arm.ToString()))),
            ("in_hand", ModValue.Of(armed)),
            ("spins_toward_wall", ModValue.Of(hers.SpinsTowardWall)),
            ("held_to_cartridge", ModValue.Of(hers.HeldToCartridge)),
            ("owns", Names(hers.Owns)),
            ("may_take", Names(hers.MayTake)),
        ];
    }

    /// <summary>A table of <paramref name="names"/>, each true.</summary>
    /// <param name="names">The names.</param>
    private static ModValue Names(IEnumerable<string> names) =>
        ModValue.Of(names.Select(name => new KeyValuePair<ModValue, ModValue>(ModValue.Of(name), ModValue.Of(true))).ToList());

    /// <summary>The player's settings of the controls as the code is given them (<c>SchemeConfiguration</c>).</summary>
    /// <inheritdoc/>
    protected override IEnumerable<(string Name, ModValue Value)> Told(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var settings = new Settings.PlayerSettings(configuration);
        var standard = new Engine.Settings.StandardSettings(configuration);
        return
        [
            ("control_style", ModValue.Of(settings.ControlStyle)),
            ("touch_scheme", ModValue.Of(settings.TouchScheme)),
            ("touch_opacity", ModValue.Of(settings.TouchOpacity)),
            ("deadzone", ModValue.Of(standard.Deadzone)),
            ("diagonal", ModValue.Of(standard.Diagonal)),
            ("auto_run", ModValue.Of(settings.AutoRun)),
            ("moonwalk", ModValue.Of(settings.Moonwalk)),
            ("haptics", ModValue.Of(standard.Haptics)),
            ("background_input", ModValue.Of(standard.BackgroundInput)),
        ];
    }
}

/// <summary>
/// A mod's scheme for the player's buttons as Samus is played by it: the mod's own answer (<see cref="ScriptedScheme"/>),
/// settled as every scheme of hers is (<see cref="SamusScheme"/>).
/// </summary>
/// <param name="scheme">The mod's scheme, whose name, inputs, rules and answer it has.</param>
/// <param name="shared">What every scheme goes by.</param>
public sealed class SettledScheme(ScriptedScheme scheme, SharedControls shared) : SamusScheme(shared)
{
    /// <inheritdoc/>
    public override string Name => scheme.Name;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs => scheme.Inputs;

    /// <inheritdoc/>
    protected override IReadOnlySet<string> Rules { get; } = RulesOf(scheme);

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents) => scheme.Step(inputs, situation, intents);

    /// <inheritdoc/>
    protected override string ChoiceShown => scheme.Shown;

    /// <summary>The rules the mod's data lists.</summary>
    /// <param name="scheme">The mod's scheme.</param>
    /// <exception cref="ContentException">It lists one there is not.</exception>
    private static HashSet<string> RulesOf(ScriptedScheme scheme)
    {
        if (scheme.Rules.FirstOrDefault(rule => !SchemeRule.All.Contains(rule)) is { } unknown)
            throw new ContentException($"{ControlScheme.Folder}/{scheme.Name}.json", $"plays by \"{unknown}\", which is none of the rules a scheme may play by: {string.Join(", ", SchemeRule.All)}.");
        return [.. scheme.Rules];
    }
}

/// <summary>
/// A rule of the controls that is a mod's code (#5700), laid over whichever scheme the player uses: it says which presses, as
/// Samus then is, ask for a thing, and gives the intent of it. What you keep in <c>self</c> is there on the next update.
/// </summary>
[ModKind("control_rule")]
[ModCodeTypes("""
    -- What the code of a rule of the controls gives.
    export type ControlRuleCode = {
        -- Once each played update: the intents to add to what the player asks for, by every intent there is and whether it is held and pressed, Samus as her update begins, and which of the scheme's inputs have a button, each by its name.
        -- What the player asks for is the schemes' own answer, before the game settles anything of it: the player's AUTO RUN is not in it. It adds, and takes nothing away. It is not asked while play is held to the cartridge's.
        settle: (self: ControlRule, intents: { [string]: SchemeInput }, situation: SchemeSituation, scheme: { [string]: boolean }) -> SchemeIntents,
        [string]: any,
    }
    """)]
internal sealed class SamusRuleCode : ControlRuleCode
{
    /// <summary>What is armed as the code is told of it.</summary>
    private readonly Func<string> _armed;

    /// <summary>The code in <paramref name="content"/>'s file <paramref name="file"/>.</summary>
    /// <exception cref="ModCodeException">It cannot be run, or gives no <c>settle</c>.</exception>
    /// <param name="content">The game's content, with the mods laid over it.</param>
    /// <param name="file">The file's path within the content.</param>
    /// <param name="intents">Every intent there is, the mods' among them.</param>
    /// <param name="armed">Asked for what the controls have armed.</param>
    public SamusRuleCode(ContentLibrary content, string file, IReadOnlyList<GameAction> intents, Func<string> armed)
        : base(content, file, intents)
    {
        _armed = armed;
    }

    /// <inheritdoc/>
    protected override IEnumerable<(string Name, ModValue Value)> Told(SchemeSituation situation) => SamusSchemeCode.ToldOf(situation, _armed());
}
