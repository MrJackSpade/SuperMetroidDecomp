using Engine.Input;
using Game.Data;

namespace Game.Schemes;

/// <summary>
/// MODERN (#4295): each item on a button of its own that uses it at once, and so nothing to cycle through: it has no item select and
/// no item cancel (#4455, #4456). Its shot uses what is armed, as a tap on the HUD may have armed something (#5684), and fires the
/// beam otherwise.
/// </summary>
/// <param name="shared">What every scheme goes by.</param>
public sealed class ModernScheme(SharedControls shared) : SamusScheme(shared)
{
    /// <summary>The name the settings keep it by.</summary>
    public const string Called = "MODERN";

    /// <summary>Those of its inputs that are named as the intent they give, and are answered as it: all but the shot and the items' buttons.</summary>
    private static readonly IReadOnlyList<SchemeInput> Passed = [.. PlayInputs.Moves.Where(input => input.Name != GameAction.Attack.Name), .. PlayInputs.Angles];

    /// <summary>Its inputs, in the order the player is shown them.</summary>
    public static IReadOnlyList<SchemeInput> AllInputs { get; } = [.. PlayInputs.Moves, .. PlayInputs.Angles, .. PlayInputs.Items.Select(item => new SchemeInput(item.Input, $"mapping_{item.Input}", []))];

    /// <inheritdoc/>
    public override string Name => Called;

    /// <inheritdoc/>
    public override IReadOnlyList<SchemeInput> Inputs => AllInputs;

    /// <inheritdoc/>
    public override void Step(SchemeInputs inputs, SchemeSituation situation, SchemeIntents intents)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(intents);
        PlayInputs.Pass(Passed, inputs, intents);
        intents.Give(Actions.UseInHand, inputs[GameAction.Attack.Name]);
        foreach ((string input, GameAction uses) in PlayInputs.Items)
            intents.Give(uses, inputs[input]);
    }
}
