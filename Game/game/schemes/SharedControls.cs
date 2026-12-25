using Engine.Configuration;
using Engine.Input;

namespace Game.Schemes;

/// <summary>
/// What every control scheme of a session goes by, one for them all (#5684): so many things need the same state that it is no one
/// scheme's. The service that has the schemes owns it (<see cref="SamusSchemes"/>) and hands it to each as it is made.
/// </summary>
/// <param name="configuration">The player's configuration.</param>
/// <param name="mapping">The player's buttons for the schemes' inputs.</param>
/// <param name="rules">Asked for the rules of the controls the mods that are on give, each time they are, as mods are switched meanwhile.</param>
public sealed class SharedControls(IConfiguration configuration, InputMapping mapping, Func<ControlRules> rules)
{
    /// <summary>The player's configuration.</summary>
    public IConfiguration Configuration { get; } = configuration;

    /// <summary>The player's buttons for the schemes' inputs.</summary>
    public InputMapping Mapping { get; } = mapping;

    /// <summary>What Samus is armed with.</summary>
    public Armament Armed { get; } = new(configuration);

    /// <summary>What the player holds together.</summary>
    public HeldTogether Held { get; } = new();

    /// <summary>Whether the player has toggled the run (<see cref="Data.Actions.ToggleRun"/>): she then runs unheld where she would walk, and with AUTO RUN on walks where she would run.</summary>
    public bool RunIsToggled { get; set; }

    /// <summary>The rules of the controls the mods that are on give.</summary>
    public ControlRules Rules => rules();
}
