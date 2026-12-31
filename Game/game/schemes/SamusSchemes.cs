using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Game.Settings;
using Engine.Shared;

namespace Game.Schemes;

/// <summary>
/// This game's control schemes (#5088): its own CLASSIC and MODERN, for the player's buttons and for a touch screen,
/// and CUSTOM, for the player's buttons (#5680), and beside them the mods', as the engine keeps them (<see cref="InstalledSchemes"/>). The player's choice is the control
/// STYLE and the touch screen's SCHEME; play held to the game's own (<see cref="GameDefinition.HoldsPlayToItsOwn"/>, which is
/// play held to the cartridge's but in a movie recorded on a mod's ROM, #5894) goes by CLASSIC whatever is chosen, and a mod's
/// scheme for the player's buttons is settled as Samus's own are (<see cref="SettledScheme"/>).
/// </summary>
public sealed class SamusSchemes : InstalledSchemes
{
    /// <summary>What every scheme goes by, what Samus is armed with among it (#5684); null until a session first asks for a scheme.</summary>
    private SharedControls? _shared;

    /// <summary>The game's own CLASSIC for a touch screen; null until it is first gone by.</summary>
    private ClassicTouchScheme? _classicTouch;

    /// <summary>The game's own MODERN for a touch screen, kept as it remembers what the stick asked for in the update before; null until it is first gone by.</summary>
    private ModernTouchScheme? _modernTouch;

    /// <summary>The game's own CLASSIC for the player's buttons; null until it is first asked for, and kept from then on.</summary>
    private ClassicScheme? _classic;

    /// <summary>The game's own MODERN for the player's buttons; null until it is first gone by, and kept from then on.</summary>
    private ModernScheme? _modern;

    /// <summary>The game's own CUSTOM; null until it is first gone by, and kept from then on.</summary>
    private CustomScheme? _custom;

    /// <summary>
    /// The scheme the player's buttons go by now: the one chosen, or CLASSIC where the chosen one's mod is not on, and while
    /// play is held to the game's own (<see cref="GameDefinition.HoldsPlayToItsOwn"/>), as the mods' schemes are set aside with
    /// the rest of what they change of play.
    /// </summary>
    /// <param name="session">The game, by the player's choice, its content and whether play is held to its own.</param>
    public override SamusScheme Play(GameSession session)
    {
        SharedControls shared = Shared(session);
        string chosen = session.Definition.HoldsPlayToItsOwn(session) ? ClassicScheme.Called : Chosen(session, SchemeFor.Physical);
        if (!IsOwn(chosen))
            return (SamusScheme)OfMod(session, chosen);
        LeaveMods(SchemeFor.Physical);
        return chosen switch
        {
            ModernScheme.Called => _modern ??= new ModernScheme(shared),
            CustomScheme.Called => _custom ??= Custom(session),
            _ => Classic(session),
        };
    }

    /// <summary>
    /// What every scheme goes by: the player's configuration and buttons, what Samus is armed with, what is held together, and the
    /// rules of the controls the mods that are on give, none while play is held to the game's own (<see cref="GameDefinition.HoldsPlayToItsOwn"/>):
    /// a scheme's files are laid even then, as how the game is asked is the player's, but what a rule adds is play. There is one
    /// for the session, and no scheme's own. It goes by the Samus in the room in play, found each time it is asked for: a new one is
    /// armed with nothing, and nothing is held together yet.
    /// </summary>
    /// <param name="session">The game, for the player's configuration and their buttons.</param>
    private SharedControls Shared(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _shared ??= new SharedControls(session.Configuration, session.Schemes.Mapping,
            () => session.Definition.HoldsPlayToItsOwn(session) ? ControlRules.None : Rules(session));
        if (session.RoomInPlay is not null && session.Player is Samus samus && _shared.Armed.Follow(samus))
            _shared.Held.LetGo();
        return _shared;
    }

    /// <summary>What Samus is armed with: what the HUD shows, and what a scene or a demo begins with.</summary>
    /// <param name="session">The game.</param>
    public Armament Armed(GameSession session) => Shared(session).Armed;

    /// <summary>What the player holds together, which something that clings to Samus counts her struggles by.</summary>
    /// <param name="session">The game.</param>
    public HeldTogether Held(GameSession session) => Shared(session).Held;

    /// <summary>CUSTOM, made for <paramref name="session"/>: first used, it is put on its own standard buttons, and not on those the player has on CLASSIC (#5680).</summary>
    /// <param name="session">The game, for the player's configuration and their buttons.</param>
    private CustomScheme Custom(GameSession session)
    {
        var custom = new CustomScheme(Shared(session), () => Declared(session));
        if (!session.Options.SchemeBindings.ContainsKey(CustomScheme.Called))
            session.Schemes.Mapping.Restore(custom);
        return custom;
    }

    /// <summary>CLASSIC, the game's own scheme on its own controls, made for <paramref name="session"/> with the player's configuration.</summary>
    /// <param name="session">The game, for the player's configuration and their buttons.</param>
    public ClassicScheme Classic(GameSession session)
    {
        SharedControls shared = Shared(session);
        return _classic ??= new ClassicScheme(shared, session.Options);
    }

    /// <summary>The scheme the touch screen goes by now: the one chosen, or MODERN where the chosen one's mod is not on, or is held back as play is held to the game's own (<see cref="GameDefinition.HoldsPlayToItsOwn"/>).</summary>
    /// <param name="session">The game, by the player's choice, its content and whether play is held to its own.</param>
    public override TouchScheme Touch(GameSession session)
    {
        string chosen = Chosen(session, SchemeFor.Touch);
        if (!IsOwn(chosen) && !session.Definition.HoldsPlayToItsOwn(session))
            return TouchOfMod(session, chosen);
        LeaveMods(SchemeFor.Touch);
        return chosen == ClassicScheme.Called ? _classicTouch ??= new ClassicTouchScheme(Classic(session)) : _modernTouch ??= new ModernTouchScheme();
    }

    /// <inheritdoc/>
    protected override IReadOnlyList<(string Name, string Words)> Own(SchemeFor what) => what == SchemeFor.Physical
        ? [(ClassicScheme.Called, "menu_control_style_classic"), (ModernScheme.Called, "menu_control_style_modern"), (CustomScheme.Called, "menu_control_style_custom")]
        : [(ClassicScheme.Called, "menu_touch_scheme_classic"), (ModernScheme.Called, "menu_touch_scheme_modern")];

    /// <summary>The player's buttons fall to CLASSIC, and the touch screen to MODERN.</summary>
    /// <inheritdoc/>
    protected override string Default(SchemeFor what) => what == SchemeFor.Physical ? ClassicScheme.Called : ModernScheme.Called;

    /// <inheritdoc/>
    protected override string Written(GameSession session, SchemeFor what)
    {
        ArgumentNullException.ThrowIfNull(session);
        var settings = new PlayerSettings(session.Configuration);
        string named = what == SchemeFor.Physical ? settings.ControlStyle : settings.TouchScheme;
        return string.IsNullOrWhiteSpace(named) ? throw new InvalidDataException($"The setting of the scheme for {what} names no scheme.") : named;
    }

    /// <inheritdoc/>
    protected override void Write(GameSession session, SchemeFor what, string name)
    {
        ArgumentNullException.ThrowIfNull(session);
        var settings = new PlayerSettings(session.Configuration);
        if (what == SchemeFor.Physical)
            settings.ControlStyle = name;
        else
            settings.TouchScheme = name;
    }

    /// <inheritdoc/>
    protected override SchemeCode CodeOf(GameSession session, string file)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new SamusSchemeCode(session.Content, file, Intents(session), () => Armed(session).Selected);
    }

    /// <inheritdoc/>
    protected override ControlRuleCode RuleOf(GameSession session, string file, IReadOnlyList<GameAction> intents)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new SamusRuleCode(session.Content, file, intents, () => _shared?.Armed.Selected ?? "");
    }

    /// <inheritdoc/>
    protected override ControlScheme Played(GameSession session, ScriptedScheme scheme)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new SettledScheme(scheme, Shared(session));
    }
}
