namespace Rebirth.Values.Game;

/// <summary>What the data file of a baby metroid gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class BabyMetroidValues : EnemyValues
{
    /// <summary>Its cry while it is calm.</summary>
    public string CrySound { get; set; } = "";

    /// <summary>Its cry while it feeds.</summary>
    public string FeedingCrySound { get; set; } = "";

    /// <summary>Its cry as it flies from Samus's back.</summary>
    public string FlyAwayCrySound { get; set; } = "";

    /// <summary>Its cry of remorse.</summary>
    public string RemorseCrySound { get; set; } = "";

    /// <summary>How many updates each beat of its membrane lasts while it is calm.</summary>
    public int CalmPulseUpdates { get; set; } = 11;

    /// <summary>How many updates each beat of its membrane lasts while it feeds.</summary>
    public int FeedingPulseUpdates { get; set; } = 2;

    /// <summary>How many beats its membrane goes round.</summary>
    public int PulseBeats { get; set; } = 8;

    /// <summary>The beat, counted from nought, on which it may cry.</summary>
    public int CryBeat { get; set; } = 5;

    /// <summary>How many times its membrane comes to that beat for each cry.</summary>
    public int BeatsACry { get; set; } = 4;

    /// <summary>Where its middle is from its prey's as it clamps on.</summary>
    public Point OnItsPrey { get; set; } = new();

    /// <summary>What more turns it about, in pixels an update, when it is out of view and flying away across.</summary>
    public Pixels Kick { get; set; }
}
