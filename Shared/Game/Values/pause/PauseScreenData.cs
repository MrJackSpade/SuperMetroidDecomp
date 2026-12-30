namespace Rebirth.Values.Game;

/// <summary>
/// What the pause screen lays out that is the game's own and not the cartridge's (<see cref="PauseData"/>): the plate of the
/// options' button, the quicker fade, the shoulder buttons pressed, the slide of a page turned, the map page as wide as the
/// display, the page of a randomizer game's objectives, and the blocks the screen opens out of.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class PauseScreenData
{
    /// <summary>Where CONFIG's word begins on its plate.</summary>
    public PlaceData OptionsButtonWords { get; set; } = new();

    /// <summary>How much of each edge of the options' button's plate is kept as it is where the plate is drawn wider than its picture.</summary>
    public EdgesData OptionsButtonMargins { get; set; } = new();

    /// <summary>How many levels a step of the quicker fade goes, so that each way takes about eight updates.</summary>
    public int QuickFadeStep { get; set; }

    /// <summary>The colour a shoulder button's body lights to as it is pressed, written as a picture's colour is, "#" and six figures: the orange of the bar's lit page names.</summary>
    public string PressedLit { get; set; } = "";

    /// <summary>The colour its lower edge lights to, written so: the dark orange of the bar's lit page names.</summary>
    public string PressedLitEdge { get; set; } = "";

    /// <summary>The colour the bar's picture draws a shoulder button's body in, written so: what lights to <see cref="PressedLit"/> as the button is pressed.</summary>
    public string PressedBody { get; set; } = "";

    /// <summary>The colour the bar's picture draws the part of the button's lower edge that lights in, written so: the well's grey, which lights to <see cref="PressedLitEdge"/> there alone.</summary>
    public string PressedEdge { get; set; } = "";

    /// <summary>The left shoulder button drawn pressed.</summary>
    public PressedShoulderData PressedLeft { get; set; } = new();

    /// <summary>The right shoulder button drawn pressed.</summary>
    public PressedShoulderData PressedRight { get; set; } = new();

    /// <summary>How many updates a page takes to slide away and the next to slide in.</summary>
    public int SlideUpdates { get; set; }

    /// <summary>On the map page as wide as the display, how wide each end of the backdrop kept as it is is: past its edge, into the grid.</summary>
    public int WideEnd { get; set; }

    /// <summary>The page that lists a randomizer game's objectives.</summary>
    public PauseObjectivesData Objectives { get; set; } = new();

    /// <summary>The blocks the screen opens out of and closes into.</summary>
    public PauseMosaicData Mosaic { get; set; } = new();
}
