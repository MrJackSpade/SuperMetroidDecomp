namespace Rebirth.Values.Game;

/// <summary>How the modern title's prompt and its copyright are written over the lab.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ModernCornerData
{
    /// <summary>The size of the prompt's words.</summary>
    public int PromptSize { get; set; }

    /// <summary>The size of the letter of the button that begins, in its ring.</summary>
    public int PromptLetterSize { get; set; }

    /// <summary>How large that ring is.</summary>
    public float PromptRing { get; set; }

    /// <summary>The room between the prompt's words and the ring.</summary>
    public float PromptGap { get; set; }

    /// <summary>The size of the copyright's words.</summary>
    public int CopyrightSize { get; set; }

    /// <summary>The colour of one layer of the shade behind words over the lab, before how much of it shows.</summary>
    public string Shade { get; set; } = "";

    /// <summary>How much of one layer of the shade shows, 1 being all of it: laid over itself half a unit at a time, it is darkest at the letters and has no edge.</summary>
    public float ShadeShown { get; set; }

    /// <summary>How many units past the words the shade reaches.</summary>
    public int ShadeReach { get; set; }
}
