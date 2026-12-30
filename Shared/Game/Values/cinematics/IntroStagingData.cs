namespace Rebirth.Values.Game;

/// <summary>How the opening is staged: how long its fades, its holds and its crossfades last, and how its pages are typed and skipped.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class IntroStagingData
{
    /// <summary>How many updates a fade of the whole screen takes.</summary>
    public int FadeUpdates { get; set; }

    /// <summary>How many steps a fade of the whole screen goes in.</summary>
    public int FadeLevels { get; set; }

    /// <summary>How many turns of the music's queue a scene's piece of music waits once at its front.</summary>
    public int SceneMusicWait { get; set; }

    /// <summary>How long the card is held before its first piece of music.</summary>
    public int FirstLineUpdates { get; set; }

    /// <summary>How long the card is held before its second piece of music.</summary>
    public int CaptivityUpdates { get; set; }

    /// <summary>How long the card is held after its second piece of music has come.</summary>
    public int PeaceUpdates { get; set; }

    /// <summary>How long a crossfade lasts.</summary>
    public int CrossfadeUpdates { get; set; }

    /// <summary>How many steps a crossfade goes in.</summary>
    public int CrossfadeLevels { get; set; }

    /// <summary>How many updates each step of a crossfade lasts.</summary>
    public int CrossfadeStepUpdates { get; set; }

    /// <summary>How many updates pass between one letter and the next.</summary>
    public int LetterUpdates { get; set; }

    /// <summary>How long the last page is held.</summary>
    public int FinalPageUpdates { get; set; }

    /// <summary>How long the page must wait, once the second press has come, before it may be turned.</summary>
    public int SecondPressHoldUpdates { get; set; }

    /// <summary>How many updates in a row shoot or start is held to skip the opening.</summary>
    public int SkipHeldUpdates { get; set; }

    /// <summary>How many updates each letter of the caption of the flight to Ceres shows before the next.</summary>
    public int CaptionLetterUpdates { get; set; }

    /// <summary>How many updates the caption's second wording shows before the hold.</summary>
    public int CaptionSecondUpdates { get; set; }

    /// <summary>How many updates the whole caption is then held.</summary>
    public int CaptionHoldUpdates { get; set; }

    /// <summary>How many steps the white flash into the view from behind the gunship goes in, one an update.</summary>
    public int FlashLevels { get; set; }

    /// <summary>The point of the gunship's picture that stays put as it turns.</summary>
    public PlaceData FlightCentre { get; set; } = new();

    /// <summary>How wide the loop is that what drifts round one drifts round, in pixels.</summary>
    public int DriftLoopWidth { get; set; }

    /// <summary>How near the egg Samus runs before she stops to look, in pixels across the room.</summary>
    public int DiscoveryStopX { get; set; }
}
