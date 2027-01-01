using Engine.Input;
using Game.Data;

namespace Game.Schemes;

/// <summary>
/// CLASSIC (#4295): the cartridge's controls, on the controls of its own controller. It is what TAS SYNC, the title's demos
/// and the recorded movies go by.
/// </summary>
/// <param name="shared">What every scheme goes by, what is armed among it.</param>
/// <param name="options">The player's options, which keep the control each action of play is on.</param>
public sealed class ClassicScheme(SharedControls shared, Engine.Core.Options options) : SamusScheme(shared)
{
    /// <summary>The name the settings keep it by.</summary>
    public const string Called = "CLASSIC";

    /// <summary>Its inputs, in the order the player is shown them, each named as the intent it mostly gives: the cartridge's controller's.</summary>
    public static IReadOnlyList<SchemeInput> AllInputs { get; } =
        [.. PlayInputs.Moves, PlayInputs.OfPlay("mapping_item_select", Actions.ItemSelect), PlayInputs.OfPlay("mapping_item_cancel", Actions.ItemCancel), .. PlayInputs.Angles];

    /// <summary>Those of its inputs passed on as the intent of their name: all but the shot, which is that of what is armed.</summary>
    private static readonly IReadOnlyList<SchemeInput> Passed = [.. AllInputs.Where(input => input.Name != GameAction.Attack.Name)];

    /// <inheritdoc/>
    public override string Name => Called;

    /// <inheritdoc/>
    public override bool IsOnGameControls => true;

    /// <summary>An input's buttons are those of the cartridge's control its action is on (<see cref="CartridgeControls"/>).</summary>
    /// <inheritdoc/>
    public override string SharedNameOf(string input) => CartridgeControls.ControlOf(options, input);

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs => AllInputs;

    /// <summary>Whether its dash, or the touch screen's CLASSIC's, is held on the update last read.</summary>
    private bool _dashHeld;

    /// <summary>The cartridge's scope, once out, is held by the dash alone, whatever is selected meanwhile.</summary>
    protected override bool HoldsScopeOpen => _dashHeld;

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        _dashHeld = false;
        Answer(inputs, situation, intents);
    }

    /// <summary>
    /// CLASSIC's answer to what its inputs are doing: each the intent of its own, but the shot, which is the intent of what is armed,
    /// and the dash, which with the X-ray scope armed looks through it as well. What is armed is what will be once the item
    /// select and the item cancel of this same update are applied, as the cartridge has them count at once. The touch
    /// screen's CLASSIC answers so too, by this one, after it has answered for the buttons.
    /// </summary>
    /// <param name="inputs">What each input is doing on this update.</param>
    /// <param name="situation">Samus as she stands.</param>
    /// <param name="intents">What the player wants, which the answer is written into.</param>
    public void Answer(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        _dashHeld |= inputs[Actions.Run.Name].Held;
        PlayInputs.Pass(Passed, inputs, intents);
        SamusSituation hers = SamusSituation.Of(situation);
        string selected = Armed.SelectedAfter(new GameInput(intents.Held, intents.Pressed), hers, readies: false);
        intents.Give(Armed.ShotOf(selected, hers.Form), inputs[GameAction.Attack.Name]);
        if (Equipment.IsLookedThrough(selected))
            intents.Give(Actions.UseXray, inputs[Actions.Run.Name]);
    }
}
