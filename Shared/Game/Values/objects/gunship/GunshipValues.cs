namespace Rebirth.Values.Game;

/// <summary>What the data file of a gunship gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class GunshipValues : RoomObjectValues
{
    /// <summary>The timelines of its hatch, by their data files.</summary>
    public string PadClosed { get; set; } = "";

    /// <summary>The timeline of its hatch opening.</summary>
    public string PadOpening { get; set; } = "";

    /// <summary>The timeline of its hatch closing.</summary>
    public string PadClosing { get; set; } = "";

    /// <summary>The picture of its hull.</summary>
    [Engine.Json.JsonName("hull")]
    public string HullPicture { get; set; } = "";

    /// <summary>The steps of its lights' glow, by their data file.</summary>
    [Engine.Json.JsonName("glow")]
    public string GlowFile { get; set; } = "";

    /// <summary>How far its hatch lies above its hull, in pixels.</summary>
    public int PadAboveTop { get; set; }

    /// <summary>
    /// How far above where it rests it slows, coming down to land with her aboard, from 4.5 pixels an update to 2.5, in
    /// pixels.
    /// </summary>
    public int DescentSlowsAbove { get; set; } = 351;

    /// <summary>How far down each update of its settling moves it as it lands, in pixels, one after another.</summary>
    public int[] LandingBrakes { get; set; } = [];

    /// <summary>How far down each beat of its bobbing moves it, in pixels, over and over.</summary>
    public int[] Bobs { get; set; } = [];

    /// <summary>How far across from Samus the clouds of dust rise to each side, in pixels, in the order of its dust effects.</summary>
    public int[] DustAcross { get; set; } = [];

    /// <summary>How many updates its hatch takes to open or close.</summary>
    public int HatchUpdates { get; set; }

    /// <summary>How many updates each beat of its bobbing lasts.</summary>
    public int BobUpdates { get; set; }

    /// <summary>How far above her middle its place sits while she is aboard, in pixels.</summary>
    public int TopAboveSamus { get; set; }

    /// <summary>How much of each thing she carries the ship gives her each update she is aboard.</summary>
    public int RefillEach { get; set; }

    /// <summary>The sound of it hovering, by name.</summary>
    public string HoverSound { get; set; } = "";

    /// <summary>The sound of its hatch opening.</summary>
    public string PadOpeningSound { get; set; } = "";

    /// <summary>The sound of its hatch closing.</summary>
    public string PadClosingSound { get; set; } = "";

    /// <summary>The sound of the game being saved, heard as its question goes away answered yes.</summary>
    public string SavingSound { get; set; } = "";

    /// <summary>
    /// How many updates pass between its question going away answered yes and its message of having saved.
    /// </summary>
    public int SavingUpdates { get; set; }

    /// <summary>How many updates its message of having saved stays up before it can be dismissed.</summary>
    public int SavedMessageHoldUpdates { get; set; }

    /// <summary>How many updates nothing shows before its message of having saved begins to open.</summary>
    public int SavedMessageBeforeOpeningUpdates { get; set; }

    /// <summary>
    /// The dust effects, one for each place its engines raise dust to its right, from the nearest out; mirrored, they are
    /// those of its left.
    /// </summary>
    public List<string> DustEffects { get; set; } = [];
}
