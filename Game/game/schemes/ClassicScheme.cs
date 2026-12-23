using Engine.Configuration;
using Engine.Input;
using Game.Data;

namespace Game.Schemes;

/// <summary>
/// CLASSIC (#4295): the cartridge's controls, on the controls of its own controller, and beside its item select a button for
/// each item that chooses it, or, chosen already, puts it away. With none of those bound, play is the cartridge's, which is
/// what TAS SYNC, the title's demos and the recorded movies go by.
/// </summary>
/// <param name="configuration">The player's configuration.</param>
/// <param name="mapping">The player's buttons for the schemes' inputs.</param>
/// <param name="options">The player's options, which keep the control each action of play is on.</param>
public sealed class ClassicScheme(IConfiguration configuration, InputMapping mapping, Engine.Core.Options options) : SamusScheme(configuration, mapping)
{
    /// <summary>The name the settings keep it by.</summary>
    public const string Called = "CLASSIC";

    /// <summary>Those of its inputs that are named as the intent they give, and are answered as it: all but the items' buttons.</summary>
    private static readonly IReadOnlyList<SchemeInput> Passed =
        [.. PlayInputs.Moves, PlayInputs.OfPlay("mapping_item_select", Actions.ItemSelect), PlayInputs.OfPlay("mapping_item_cancel", Actions.ItemCancel), .. PlayInputs.Angles];

    /// <summary>Its inputs, in the order the player is shown them: the cartridge's controller's, and a button for each item.</summary>
    public static IReadOnlyList<SchemeInput> AllInputs { get; } = [.. Passed, .. PlayInputs.Items.Select(item => new SchemeInput(item.Input, $"mapping_select_{item.Input}", []))];

    /// <inheritdoc/>
    public override string Name => Called;

    /// <inheritdoc/>
    public override bool IsOnGameControls => true;

    /// <summary>An input's buttons are those of the cartridge's control its action is on (<see cref="CartridgeControls"/>).</summary>
    /// <inheritdoc/>
    public override string SharedNameOf(string input) => CartridgeControls.ControlOf(options, input);

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs => AllInputs;

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents) => Answer(inputs, intents);

    /// <summary>CLASSIC's answer to what its inputs are doing: each the intent of its own, and an item's button its choice. The touch screen's CLASSIC answers so too.</summary>
    /// <param name="inputs">What each input is doing on this update.</param>
    /// <param name="intents">What the player wants, which the answer is written into.</param>
    public static void Answer(SchemeInputs inputs, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        PlayInputs.Pass(Passed, inputs, intents);
        foreach ((string input, GameAction chooses, _) in PlayInputs.Items)
            intents.Give(chooses, inputs[input]);
    }
}
