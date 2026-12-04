using Engine.Core;

namespace Game.Settings;

/// <summary>The game's own settings, each with its name and default.</summary>
public static class PlayerSettings
{
    /// <summary>The most a level (the darkness, a volume) is set to, and how far a step of it goes.</summary>
    public const int FullLevel = 100, LevelStep = 10;

    /// <summary>Every lighting effect: the rooms' darkness, the light things give off and throw, and their shadows.</summary>
    public static readonly FlagSetting Lights = new("lights", fallback: true);

    /// <summary>How dark the rooms are while the lights are on, from none, the cartridge's, to the full darkness of the lighting.</summary>
    public static readonly LevelSetting Darkness = new("darkness", FullLevel, FullLevel, LevelStep);

    /// <summary>Every effect drawn in depth in place of the cartridge's pictures: shots, blasts, liquids and particles.</summary>
    public static readonly FlagSetting Effects3D = new("effects_3d", fallback: true);

    /// <summary>
    /// Play held to the cartridge's frame for frame, for recorded movies (#4375): play goes by the cartridge's own view,
    /// and the options that change what happens in play are set aside (<see cref="CartridgePlay"/>). Off by default.
    /// </summary>
    public static readonly FlagSetting TasSync = new("tas_sync", fallback: false);

    /// <summary>The time the ending takes the game to have been cleared in, in place of the time played; off for the time played.</summary>
    public static readonly MinutesSetting EndingTime = new("ending_time");

    /// <summary>The darkness as a share of its full strength: none while the lights are off.</summary>
    public static float DarknessShare(LayeredSettings settings) =>
        Lights.In(settings) ? Darkness.In(settings) / (float)FullLevel : 0;
}
