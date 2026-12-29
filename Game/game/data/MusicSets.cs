namespace Game.Data;

/// <summary>The names of the sets of music the cartridge loads, each asked for as a scene or a fight comes to it.</summary>
[Engine.Mods.ModNames("Music sets")]
public static class MusicSets
{
    /// <summary>The title sequence's.</summary>
    public const string TitleSequence = "title_sequence";

    /// <summary>The intro's.</summary>
    public const string Intro = "intro";

    /// <summary>The galaxy at peace, of the intro.</summary>
    public const string GalaxyAtPeace = "galaxy_at_peace";

    /// <summary>The last Metroid in captivity, of the intro.</summary>
    public const string LastMetroidInCaptivity = "last_metroid_in_captivity";

    /// <summary>Ceres station's.</summary>
    public const string Ceres = "ceres";

    /// <summary>Mother Brain's.</summary>
    public const string MotherBrain = "mother_brain";

    /// <summary>The battles with Ridley and Draygon, which Mother Brain's last fight takes up.</summary>
    public const string RidleyAndDraygonBattles = "ridley_and_draygon_battles";

    /// <summary>Samus's theme, of upper Crateria.</summary>
    public const string SamusThemeUpperCrateria = "samus_theme_upper_crateria";

    /// <summary>The planet's explosion.</summary>
    public const string ZebesExplosion = "zebes_explosion";

    /// <summary>The credits'.</summary>
    public const string Credits = "credits";
}
