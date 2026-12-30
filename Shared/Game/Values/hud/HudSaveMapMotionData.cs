namespace Rebirth.Values.Game;

/// <summary>When the map of where a saved game was saved moves, as a page in the style of the HUD, by the updates it has been shown.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class HudSaveMapMotionData
{
    /// <summary>The update the planet's title comes up on.</summary>
    public int TitleOn { get; set; }

    /// <summary>The update the name of the area saved in comes up on.</summary>
    public int NamesOn { get; set; }

    /// <summary>The update the view begins to close in on.</summary>
    public int ClosesInFrom { get; set; }

    /// <summary>The update the areas' maps begin to light up across the planet's land on, or as the view begins to close in where that is sooner.</summary>
    public int MapsFrom { get; set; }

    /// <summary>How many updates the maps take to light up.</summary>
    public int MapsFor { get; set; }

    /// <summary>How many updates the area's own map then takes to come up over it.</summary>
    public int AreaMapFor { get; set; }

    /// <summary>How many updates lie between one sound of the maps lighting up and the next.</summary>
    public int LightsHeardEvery { get; set; }

    /// <summary>How many updates the planet's title fades out in as the view begins to close in.</summary>
    public int TitleOffFor { get; set; }

    /// <summary>How many updates the view closes in for.</summary>
    public int ClosesInFor { get; set; }

    /// <summary>How many updates before the view has closed in the words come up, and the area's map takes an answer.</summary>
    public int WordsBeforeClosedIn { get; set; }

    /// <summary>How many updates after the words over the map those under it come up.</summary>
    public int AnswersAfterWords { get; set; }

    /// <summary>How many updates the words fade out in before the game is loaded.</summary>
    public int WordsOffFor { get; set; }

    /// <summary>How many updates the whole of it has to go in before it is left: its lines, five at most, power off an update apart, the display's whole last.</summary>
    public int AllOffFor { get; set; }

    /// <summary>How many updates the area's map takes to close onto the HUD's, which takes its place on the next: fewer than the room takes to come up in.</summary>
    public int ClosesOntoFor { get; set; }

    /// <summary>How many updates each picture fades in or out for with REDUCED MOTION on.</summary>
    public int FadesFor { get; set; }
}
