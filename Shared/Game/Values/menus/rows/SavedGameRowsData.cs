namespace Rebirth.Values.Game;

/// <summary>Where the saved games' rows of IMPORT's page stand, and what is in each, in pixels of the standard screen.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class SavedGameRowsData
{
    /// <summary>The room a row's name takes.</summary>
    public int NameWidth { get; set; }

    /// <summary>The rest of a row: the helmet, ENERGY over the tanks, and TIME over the time.</summary>
    public int RowRest { get; set; }

    /// <summary>How far ENERGY stands past the name.</summary>
    public int EnergyRight { get; set; }

    /// <summary>How far TIME stands past ENERGY.</summary>
    public int TimeRight { get; set; }

    /// <summary>Where the first row stands down.</summary>
    public int RowsY { get; set; }

    /// <summary>How far apart the rows stand.</summary>
    public int RowStep { get; set; }

    /// <summary>How far above what is under the rows the rule over it stands.</summary>
    public int RuleGap { get; set; }

    /// <summary>Where the line under that rule stands down.</summary>
    public int UnderY { get; set; }

    /// <summary>On a page that asks whether: how far below the saved game asked about the words under it stand.</summary>
    public int SaidBelow { get; set; }

    /// <summary>On a page that asks whether: how far below the saved game asked about the saved game put over it stands.</summary>
    public int IncomingBelow { get; set; }

    /// <summary>How far below the words the rule stands.</summary>
    public int RuleBelowSaid { get; set; }

    /// <summary>How far below the saved game put over the other the rule stands.</summary>
    public int RuleBelowIncoming { get; set; }

    /// <summary>How far below the rule YES stands.</summary>
    public int AnswersBelowRule { get; set; }

    /// <summary>How far NO stands below YES.</summary>
    public int AnswerStep { get; set; }

    /// <summary>How far left of a row's name the cursor stands.</summary>
    public int CursorLeft { get; set; }

    /// <summary>How far down from a row's name's top the cursor stands.</summary>
    public int CursorDown { get; set; }

    /// <summary>In a row: how far across and down from the name's room the helmet's middle stands.</summary>
    public int HelmetMiddle { get; set; }

    /// <summary>How far the helmet stands above the name's top, taken from how far down its middle is.</summary>
    public int HelmetAbove { get; set; }

    /// <summary>How far below the name's top the tanks stand.</summary>
    public int TanksBelow { get; set; }

    /// <summary>How far below the name's top the time stands.</summary>
    public int TimeBelow { get; set; }

    /// <summary>How far below the name's top HARD stands.</summary>
    public int HardBelow { get; set; }
}
