namespace Rebirth.Values.Game;

/// <summary>What a mod is shown by where the player looks through their mods: a scene played as it is with the mod on, over and over, in place of its pictures.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModPreviewData
{
    /// <summary>
    /// The scene, written as the demos the title plays are: the room, where Samus starts, what she has, what is pressed and
    /// how long it lasts. A few seconds that show what the mod does are enough. It plays by itself, so it is best without
    /// what flashes the whole screen, as a Power Bomb does. What is pressed is named as CLASSIC's inputs are, or, for a mod
    /// that gives a control scheme, as that scheme's are, which it is played with.
    /// </summary>
    public AttractDemoData Scene { get; set; } = new();

    /// <summary>Whether the whole of the display is shown, with the HUD, and not the room close about Samus; close when not given.</summary>
    public bool? ShowsHud { get; set; }
}
