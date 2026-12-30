namespace Rebirth.Values.Game;

/// <summary>
/// How the ending is staged: its fades and the gunship's shakes, how long the parts of the result, the credits' end and
/// Samus's reward last, the shooting stars, where she stands, and her leap.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class EndingStagingData
{
    /// <summary>How many updates a quick fade of the whole screen takes.</summary>
    public int FadeUpdates { get; set; }

    /// <summary>How many steps a quick fade of the whole screen goes in.</summary>
    public int FadeLevels { get; set; }

    /// <summary>How many steps a wash of white over the whole screen clears in.</summary>
    public int WashLevels { get; set; }

    /// <summary>How far the gunship is shaken from side to side each update as it leaves fast, taken round and round.</summary>
    public List<double> FastShake { get; set; } = [];

    /// <summary>How far the slow shake moves the gunship each update, in pixels of the floor, taken round and round.</summary>
    public List<double> SlowShake { get; set; } = [];

    /// <summary>How long a letter of the result takes.</summary>
    public int LetterUpdates { get; set; }

    /// <summary>How long the last letter of a word of the result takes.</summary>
    public int LastLetterUpdates { get; set; }

    /// <summary>How long each figure of the clear time takes to follow the one before.</summary>
    public int FigureUpdates { get; set; }

    /// <summary>How long the whole clear time is shown.</summary>
    public int ClearTimeUpdates { get; set; }

    /// <summary>How many updates each step of the white the blast left takes to clear, once it has been held.</summary>
    public int FlyawayWashPace { get; set; }

    /// <summary>How long the screen stays dark after the credits.</summary>
    public int BlankUpdates { get; set; }

    /// <summary>The update of its lighting after the credits on which the screen first comes up a level.</summary>
    public int PostCreditsFadeFirstStep { get; set; }

    /// <summary>How many updates pass between one level of that lighting and the next.</summary>
    public int PostCreditsFadeStepUpdates { get; set; }

    /// <summary>How long the waiting backdrop takes to come in.</summary>
    public int BackdropFadeUpdates { get; set; }

    /// <summary>How long the waiting backdrop is watched.</summary>
    public int BackdropUpdates { get; set; }

    /// <summary>How long the result is shown.</summary>
    public int ResultUpdates { get; set; }

    /// <summary>How long each half of Samus's reveal lasts.</summary>
    public int RevealHalfUpdates { get; set; }

    /// <summary>How long the copyright is held between the halves of her reveal.</summary>
    public int CopyrightUpdates { get; set; }

    /// <summary>How long a shooting star flies unseen before it shows.</summary>
    public int StarLeadIn { get; set; }

    /// <summary>The shooting stars.</summary>
    public List<ShootingStarData> ShootingStars { get; set; } = [];

    /// <summary>The clear time, in hours, below which she shows herself out of her suit.</summary>
    public int SuitlessBelowHours { get; set; }

    /// <summary>The clear time, in hours, below which she takes her helmet off.</summary>
    public int HelmetlessBelowHours { get; set; }

    /// <summary>Where she stands out of her suit.</summary>
    public Point SuitlessAt { get; set; } = new();

    /// <summary>Where her body stands in her suit.</summary>
    public Point SuitedBodyAt { get; set; } = new();

    /// <summary>Where her helmet is.</summary>
    public Point HelmetAt { get; set; } = new();

    /// <summary>Where her head is.</summary>
    public Point HeadAt { get; set; } = new();

    /// <summary>How fast she leaves the ground, in pixels an update; upward is below nought.</summary>
    public double LaunchSpeed { get; set; }

    /// <summary>How much faster she falls each update.</summary>
    public double JumpGravity { get; set; }

    /// <summary>The height on the screen she turns to fall at, above its top, in pixels.</summary>
    public int FallStartY { get; set; }

    /// <summary>The height on the screen she lands at, in pixels.</summary>
    public int LandingY { get; set; }

    /// <summary>How long her words wait before they are typed.</summary>
    public int TypingDelay { get; set; }

    /// <summary>How long each letter of her words takes.</summary>
    public int TypingLetterUpdates { get; set; }

    /// <summary>How long the share of items is held.</summary>
    public int PercentageUpdates { get; set; }

    /// <summary>How many updates the white flash after her shot lasts before her emblem begins.</summary>
    public int WhiteFlashUpdates { get; set; }

    /// <summary>How many steps, an update each, her shot and the stars take to fade out, and she after them.</summary>
    public int ShotFadeSteps { get; set; }

    /// <summary>How many updates the set-up waits out before the update that sets the clouds up.</summary>
    public int SetupWaits { get; set; }

    /// <summary>How many turns of the music's queue each of its pieces of music waits once at its front.</summary>
    public int MusicWait { get; set; }

    /// <summary>How many updates in a row shoot or start is held to end the credits' roll.</summary>
    public int SkipHeldUpdates { get; set; }

    /// <summary>The width of the loop the cartridge places its sprites round, in pixels.</summary>
    public int SpriteLoopWidth { get; set; }
}
