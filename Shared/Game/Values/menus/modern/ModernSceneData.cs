namespace Rebirth.Values.Game;

/// <summary>How Zebes is looked at behind the modern menus.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernSceneData
{
    /// <summary>
    /// How it is seen from each menu along the top, then where a question is asked, as leaving is chosen, and as the game
    /// is left: the saved games stand by their map with it out of sight past the display's right side, and the settings
    /// and mods beside it, the mods, of which there is more to read, on its night.
    /// </summary>
    public List<ModernSceneViewData> Views { get; set; } = [];

    /// <summary>What it is seen as from a menu on a narrow display.</summary>
    public ModernSceneViewData Low { get; set; } = new();

    /// <summary>How far down the display its night begins on a narrow display.</summary>
    public double LowNight { get; set; }

    /// <summary>What it is seen as where a question comes up over no menu, its sun then going down behind it.</summary>
    public ModernSceneViewData Dusk { get; set; } = new();

    /// <summary>How far down it stands come near, as a saved game is gone into, in ninetieths of the display's height.</summary>
    public float NearDown { get; set; }

    /// <summary>How large it is come near, its clouds filling the display, in ninetieths of the display's height.</summary>
    public float NearLarge { get; set; }
}
