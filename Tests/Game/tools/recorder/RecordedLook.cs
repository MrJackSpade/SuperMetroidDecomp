using Game.Tests;
using Engine.Configuration;
using Game.Settings;

namespace Game.Tools;

/// <summary>
/// How the game the recorder plays is drawn: with the lights or without them (ENABLE LIGHTS), with the 3D effects or
/// without them (3D EFFECTS), and at a darkness (DARKNESS), so that the same play can be shown in each look the player
/// can choose.
/// </summary>
/// <param name="Lights">Whether ENABLE LIGHTS is on.</param>
/// <param name="Effects3D">Whether 3D EFFECTS is on.</param>
/// <param name="Darkness">The level of DARKNESS, from nought to <see cref="Engine.Settings.StandardSettings.FullLevel"/>; the game's own unless told.</param>
/// <param name="HudStyle">The style of the HUD, by its look's file, as a mod's; null for the game's own.</param>
/// <param name="Mods">The ids of the project's mods it is played with, the first laid over the rest, each with its options as they come; null for none.</param>
public sealed record RecordedLook(bool Lights, bool Effects3D, int Darkness = Engine.Settings.StandardSettings.DefaultDarkness, string? HudStyle = null, IReadOnlyList<string>? Mods = null)
{
    /// <summary>Sets this look in a game's <paramref name="configuration"/>, as the player's choices would.</summary>
    /// <param name="configuration">The game's settings, of which the other ones of the display are left as they are.</param>
    public void Apply(Engine.Configuration.IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        new PlayerChoices(configuration).Lights = Lights;
        new PlayerChoices(configuration).Effects3D = Effects3D;
        new PlayerChoices(configuration).Darkness = Darkness;
        if (HudStyle is not null)
            new PlayerChoices(configuration).HudStyle = HudStyle;
    }
}
