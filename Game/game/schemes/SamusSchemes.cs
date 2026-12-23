using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Game.Settings;
using Rebirth.Shared;

namespace Game.Schemes;

/// <summary>
/// This game's control schemes (#5088): its own CLASSIC and MODERN, for the player's buttons and for a touch screen, and
/// beside them the mods', as the engine keeps them (<see cref="InstalledSchemes"/>). The player's choice is the control
/// STYLE and the touch screen's SCHEME; play held to the cartridge's goes by CLASSIC whatever is chosen, and a mod's
/// scheme for the player's buttons is settled as Samus's own are (<see cref="SettledScheme"/>).
/// </summary>
public sealed class SamusSchemes : InstalledSchemes
{
    /// <summary>The game's own MODERN for a touch screen, kept as it remembers what the stick asked for in the update before.</summary>
    private readonly ModernTouchScheme _modernTouch = new();

    /// <summary>The game's own CLASSIC for the player's buttons; null until it is first asked for, and kept from then on.</summary>
    private ClassicScheme? _classic;

    /// <summary>The game's own MODERN for the player's buttons; null until it is first gone by, and kept from then on.</summary>
    private ModernScheme? _modern;

    /// <summary>
    /// The scheme the player's buttons go by now: the one chosen, or CLASSIC where the chosen one's mod is not on, and while
    /// play is held to the cartridge's (<see cref="CartridgePlay.Holds"/>).
    /// </summary>
    /// <param name="session">The game, by the player's choice, its content and whether it is held to the cartridge's.</param>
    public override SamusScheme Play(GameSession session)
    {
        string chosen = CartridgePlay.Holds(session) ? ClassicScheme.Called : Chosen(session, SchemeFor.Physical);
        if (!IsOwn(chosen))
            return (SamusScheme)OfMod(session, chosen);
        LeaveMods(SchemeFor.Physical);
        return chosen == ModernScheme.Called ? _modern ??= new ModernScheme(session.Configuration, session.Schemes.Mapping) : Classic(session);
    }

    /// <summary>CLASSIC, the game's own scheme on its own controls, made for <paramref name="session"/> with the player's configuration.</summary>
    /// <param name="session">The game, for the player's configuration and their buttons.</param>
    public ClassicScheme Classic(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return _classic ??= new ClassicScheme(session.Configuration, session.Schemes.Mapping, session.Options);
    }

    /// <summary>The scheme the touch screen goes by now: the one chosen, or MODERN where the chosen one's mod is not on, or is held back as play is held to the cartridge's.</summary>
    /// <param name="session">The game, by the player's choice, its content and whether it is held to the cartridge's.</param>
    public override TouchScheme Touch(GameSession session)
    {
        string chosen = Chosen(session, SchemeFor.Touch);
        if (!IsOwn(chosen) && !CartridgePlay.Holds(session))
            return TouchOfMod(session, chosen);
        LeaveMods(SchemeFor.Touch);
        return chosen == ClassicScheme.Called ? ClassicTouchScheme.Instance : _modernTouch;
    }

    /// <inheritdoc/>
    protected override IReadOnlyList<(string Name, string Words)> Own(SchemeFor what) => what == SchemeFor.Physical
        ? [(ClassicScheme.Called, "menu_control_style_classic"), (ModernScheme.Called, "menu_control_style_modern")]
        : [(ClassicScheme.Called, "menu_touch_scheme_classic"), (ModernScheme.Called, "menu_touch_scheme_modern")];

    /// <summary>The player's buttons fall to CLASSIC, and the touch screen to MODERN.</summary>
    /// <inheritdoc/>
    protected override string Default(SchemeFor what) => what == SchemeFor.Physical ? ClassicScheme.Called : ModernScheme.Called;

    /// <inheritdoc/>
    protected override string Written(GameSession session, SchemeFor what)
    {
        ArgumentNullException.ThrowIfNull(session);
        ControlSettings controls = session.Configuration.Get<ControlSettings>();
        return what == SchemeFor.Physical ? controls.ControlStyle : controls.TouchScheme;
    }

    /// <inheritdoc/>
    protected override void Write(GameSession session, SchemeFor what, string name)
    {
        ArgumentNullException.ThrowIfNull(session);
        session.Configuration.Update<ControlSettings>(controls => what == SchemeFor.Physical ? controls with { ControlStyle = name } : controls with { TouchScheme = name });
    }

    /// <inheritdoc/>
    protected override SchemeCode CodeOf(GameSession session, string file)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new SamusSchemeCode(session.Content, file);
    }

    /// <inheritdoc/>
    protected override ControlScheme Played(GameSession session, ScriptedScheme scheme)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new SettledScheme(scheme, session.Configuration, session.Schemes.Mapping);
    }
}
