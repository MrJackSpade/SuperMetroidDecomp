namespace Rebirth.Values.Game;

/// <summary>When an item's words on the visor's band are read out of the Chozo's script, in updates, and how much of a button's key lies around its letter, in pixels.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class VisorScriptData
{
    /// <summary>When the caret begins, in updates since the band first showed: once the title's line is typed.</summary>
    public int Begins { get; set; }

    /// <summary>How many updates the caret takes over the lines of the title and the use together, however wide they are.</summary>
    public int TitleUpdates { get; set; }

    /// <summary>How many updates the wave takes to cross the description.</summary>
    public int RestUpdates { get; set; }

    /// <summary>How many updates each line of the description lags the one above.</summary>
    public int LagPerLine { get; set; }

    /// <summary>How many updates the lowest line of the description lags the highest at most.</summary>
    public int LagMost { get; set; }

    /// <summary>How much of a button's key lies around its letter's ink across, both sides together.</summary>
    public int RimAcross { get; set; }

    /// <summary>How much of a button's key lies around its letter's ink down, both sides together.</summary>
    public int RimDown { get; set; }
}
