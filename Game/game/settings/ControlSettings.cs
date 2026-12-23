using System.Globalization;
using Engine.Core;
using Godot;

namespace Game.Settings;

/// <summary>
/// How the player controls the game (#5253): the control style, the sticks, the touch screen's controls, and how Samus
/// is played. The section of the configuration named for it; each setting's default is its own. A control scheme settles
/// what it says of Samus (AUTO RUN, MOONWALK) into the commands it gives; Samus reads none of it.
/// </summary>
public sealed record ControlSettings : Engine.Settings.ControlSettings
{
    /// <summary>The control STYLE (#4295): CLASSIC, the default, MODERN, or a mod's (<see cref="Schemes.SamusSchemes"/>).</summary>
    public string ControlStyle { get; init => field = Named(value, nameof(ControlStyle)); } = Schemes.ClassicScheme.Called;

    /// <summary>The scheme of the controls laid over play (#4814): MODERN, the default (#4839), CLASSIC, or a mod's.</summary>
    public string TouchScheme { get; init => field = Named(value, nameof(TouchScheme)); } = Schemes.ModernScheme.Called;

    /// <summary>AUTO RUN (#4290): Samus runs without the run held, as in the Game Boy Advance games. Off by default.</summary>
    public bool AutoRun { get; init; }

    /// <summary>The cartridge's MOONWALK, a special setting it keeps with each file (#4460): walking backwards while aiming. Off by default.</summary>
    public bool Moonwalk { get; init; }

    /// <summary>
    /// The input of CLASSIC the touch screen's button for the cartridge's control <paramref name="control"/> gives (#4814): the
    /// one the player mapped it to on the TOUCH MAPPING page, or, while it is not mapped, the one the player has on that
    /// control; none where there is neither.
    /// </summary>
    /// <param name="options">The player's options, for the control each action is on.</param>
    /// <param name="control">The cartridge's control the button stands for.</param>
    public string? TouchActionOf(Options options, string control)
    {
        ArgumentNullException.ThrowIfNull(options);
        return TouchMappings.GetValueOrDefault(control)
            ?? Data.Actions.Play.Select(action => action.Name).FirstOrDefault(action => Schemes.CartridgeControls.ControlOf(options, action) == control);
    }

    /// <summary>A scheme's name as a setting gives it. It may be one of a mod's that is not on, and only an empty one throws.</summary>
    /// <param name="value">The scheme's name as the setting has it, given back unchanged; empty or blank throws.</param>
    /// <param name="setting">The setting's own name, for the error.</param>
    private static string Named(string value, string setting) =>
        string.IsNullOrWhiteSpace(value) ? throw new InvalidDataException($"The setting \"{setting}\" names no scheme.") : value;
}
