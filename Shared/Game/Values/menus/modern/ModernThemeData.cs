namespace Rebirth.Values.Game;

/// <summary>Every colour and lettering the modern menus draw with, each colour written as a picture's colour is, "#" and six figures.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernThemeData
{
    /// <summary>The capitals' height, as a share of the lettering's size.</summary>
    public float Capitals { get; set; }

    /// <summary>The light lettering.</summary>
    public ModernLetteringData Light { get; set; } = new();

    /// <summary>The lettering most words are in.</summary>
    public ModernLetteringData Regular { get; set; } = new();

    /// <summary>The strong lettering.</summary>
    public ModernLetteringData Strong { get; set; } = new();

    /// <summary>The colour of the words.</summary>
    public string Ink { get; set; } = "";

    /// <summary>The colour of words said more quietly.</summary>
    public string Muted { get; set; } = "";

    /// <summary>The colour of the quietest words.</summary>
    public string Dim { get; set; } = "";

    /// <summary>The colour of a slider's track, before how much of it shows.</summary>
    public string Track { get; set; } = "";

    /// <summary>How much of a slider's track shows, 1 being all of it.</summary>
    public float TrackShown { get; set; }

    /// <summary>The colour of what is marked: the cursor's bar, and how far a slider is filled.</summary>
    public string Accent { get; set; } = "";

    /// <summary>A button's letter, on its ring; and the words the cursor's bar stands under.</summary>
    public string Key { get; set; } = "";

    /// <summary>A warning's colour, over the look's ground.</summary>
    public string Warning { get; set; } = "";

    /// <summary>The edge of a sheet over a paused game, against the game.</summary>
    public string Edge { get; set; } = "";
}
