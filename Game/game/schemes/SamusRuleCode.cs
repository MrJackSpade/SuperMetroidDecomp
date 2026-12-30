using Engine.Configuration;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Scripting;

namespace Game.Schemes;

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
