namespace Rebirth.Values.Game;

/// <summary>How the options menu's pages are laid out as a page of the pause screen, in pixels but where it says otherwise.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class PauseOptionsLookData
{
    /// <summary>How tall the frame is, in cells, from the screen's top: its last row lies under the bar.</summary>
    public int FrameCells { get; set; }

    /// <summary>The room between the frame's inside and the tabs and box.</summary>
    public int Gap { get; set; }

    /// <summary>A box's edge, as its picture draws it, to where its black begins.</summary>
    public int Edge { get; set; }

    /// <summary>The room inside a box's edge to the rows.</summary>
    public int Inside { get; set; }

    /// <summary>How far down a tab the box's top lies.</summary>
    public int TabJoin { get; set; }

    /// <summary>The room between tabs.</summary>
    public int TabGap { get; set; }

    /// <summary>How far down a tab its name is written.</summary>
    public int TabWords { get; set; }

    /// <summary>How far apart rows lie.</summary>
    public int Pitch { get; set; }

    /// <summary>The room a group's heading has above it, but at the top of a column.</summary>
    public int GroupRoom { get; set; }

    /// <summary>How far apart the lines about the row chosen lie, closer than rows.</summary>
    public int AboutPitch { get; set; }

    /// <summary>How far under their rule the first of the lines about the row chosen stands.</summary>
    public int AboutRoom { get; set; }

    /// <summary>The room around a page's notice within its band.</summary>
    public int NoticeInset { get; set; }

    /// <summary>The room between the two columns of rows.</summary>
    public int Gutter { get; set; }

    /// <summary>Where a row's name starts within its band.</summary>
    public int NameIndent { get; set; }

    /// <summary>With no bar, the room between the frame's foot and the corner's words.</summary>
    public int FootRoom { get; set; }

    /// <summary>The least room between a row's name and its setting.</summary>
    public int SettingRoom { get; set; }

    /// <summary>How long a slider is.</summary>
    public int SliderLength { get; set; }

    /// <summary>The arrow before a choice chosen, as rows of pixels, 1 its colour.</summary>
    public List<string> ChoiceBack { get; set; } = [];

    /// <summary>The arrow after a choice chosen, as rows of pixels, 1 its colour.</summary>
    public List<string> ChoiceNext { get; set; } = [];

    /// <summary>The lock before why a row is held, as rows of pixels, 1 its colour.</summary>
    public List<string> Lock { get; set; } = [];

    /// <summary>How many updates each bob of the scroll marks holds.</summary>
    public int BobUpdates { get; set; }

    /// <summary>The room between a chosen choice's words and its arrows.</summary>
    public int ChoiceRoom { get; set; }
}
