namespace Rebirth.Values.Game;

/// <summary>
/// What the pieces the pause screen's options page is drawn with have that is not the pause screen's own: their colours,
/// each written as a picture's colour is, "#" and six figures; the marks of rows hidden; and where a page's heading stands.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class OptionsPiecesData
{
    /// <summary>An ON's green.</summary>
    public string On { get; set; } = "";

    /// <summary>The band behind the row chosen.</summary>
    public string Band { get; set; } = "";

    /// <summary>A group's heading, the box's own lilac.</summary>
    public string GroupWords { get; set; } = "";

    /// <summary>The line after a group's heading.</summary>
    public string GroupLine { get; set; } = "";

    /// <summary>The rule under a page's rows, a grey darker than its words.</summary>
    public string Rule { get; set; } = "";

    /// <summary>The mark saying rows are hidden above, as rows of pixels, 1 its colour.</summary>
    public List<string> ScrollUp { get; set; } = [];

    /// <summary>The mark saying rows are hidden below, as rows of pixels, 1 its colour.</summary>
    public List<string> ScrollDown { get; set; } = [];

    /// <summary>Where a page's heading in the large lettering stands down.</summary>
    public int HeadingY { get; set; }

    /// <summary>Where the short rule under a page's heading stands down.</summary>
    public int HeadingRuleY { get; set; }

    /// <summary>How wide that rule is.</summary>
    public int HeadingRuleWidth { get; set; }
}
