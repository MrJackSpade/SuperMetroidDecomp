using Engine.Configuration;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Scripting;

namespace Game.Schemes;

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
