namespace Rebirth.Values.Game;

/// <summary>How the glass of a message's band on the visor opens, closes and lives once open. Times are in seconds.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class VisorGlassData
{
    /// <summary>How much of the full focus pull is used: a light touch, so the words never look smeared.</summary>
    public float Focus { get; set; }

    /// <summary>How long the closing takes once begun: it must be over within the window's closing.</summary>
    public float ClosingSeconds { get; set; }

    /// <summary>How long the opening takes: from then the band holds still until it closes.</summary>
    public float SettledSeconds { get; set; }

    /// <summary>How much faster than its own timing the closing is played, to end within the closing's time.</summary>
    public float ClosingPace { get; set; }

    /// <summary>How wide a line of words is, in pixels, that takes its full typing time.</summary>
    public float LongLine { get; set; }

    /// <summary>How long the band takes to come in, and to go out, where nothing of it moves.</summary>
    public float ComesIn { get; set; }

    /// <summary>How long one breath of the glass's light takes, once open.</summary>
    public float BreathSeconds { get; set; }

    /// <summary>How often a light runs along the band's edges, once open.</summary>
    public float RimEvery { get; set; }

    /// <summary>How long that light takes to cross.</summary>
    public float RimSeconds { get; set; }

    /// <summary>How long the faint bright bar behind the words takes to roll once down the band.</summary>
    public float RollSeconds { get; set; }

    /// <summary>How many times a second the letters' dots that spark are picked anew.</summary>
    public float SparkRate { get; set; }

    /// <summary>How large a share of the letters' dots sparks at each turn.</summary>
    public float SparkShare { get; set; }

    /// <summary>How much brighter a spark is at its height.</summary>
    public float SparkGain { get; set; }

    /// <summary>How many times a second a letter may flare.</summary>
    public float FlareRate { get; set; }

    /// <summary>How large a share of letters flares.</summary>
    public float FlareShare { get; set; }

    /// <summary>How bright a flare is.</summary>
    public float FlareGain { get; set; }

    /// <summary>How quickly a flare fades.</summary>
    public float FlareFade { get; set; }
}
