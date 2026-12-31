namespace Rebirth.Values.Game;

/// <summary>Where the options menu's pages stand what is theirs, whatever draws them, in pixels of the standard screen; and the steps of the ending's time on its debug page.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class OptionsMenuPagesData
{
    /// <summary>Where a list of the Mapping page's rows stands its buttons across, clear of its longest row.</summary>
    public int MappingValueX { get; set; }

    /// <summary>Where a list of a page with long names and short settings stands its settings across, clear of its longest row.</summary>
    public int WideValueX { get; set; }

    /// <summary>Where the Controls page's list stands its settings across: clear of BACKGROUND INPUT, which ends where the other pages' settings begin, with its longest setting, CLASSIC, ending at the screen's edge.</summary>
    public int ControlsValueX { get; set; }

    /// <summary>Where the Touch Mapping page's list stands its actions across: clear of SELECT, the longest of them, SELECT SUPER, ending within the screen.</summary>
    public int TouchMappingValueX { get; set; }

    /// <summary>Where the Filter page's rows stand their names across, nearer the screen's left than other pages' for the presets' long names.</summary>
    public int FilterNameX { get; set; }

    /// <summary>How far above the screen's foot the Filter page's search is typed.</summary>
    public int SearchAboveFoot { get; set; }

    /// <summary>How tall the strip the search is typed in is.</summary>
    public int SearchHeight { get; set; }

    /// <summary>How many minutes one step of the ending's time is.</summary>
    public int EndingStep { get; set; }

    /// <summary>The most the ending's time can be set to, in minutes.</summary>
    public int EndingMost { get; set; }

    /// <summary>
    /// Where a page's list stands its settings across, by the name a category of settings gives the column
    /// (<c>Values</c> of its <c>[ConfigurationCategory]</c>): "wide", <see cref="WideValueX"/>; "controls", <see cref="ControlsValueX"/>.
    /// </summary>
    /// <param name="name">The column's name.</param>
    /// <exception cref="ArgumentException">The data has no column of that name.</exception>
    public int ValueColumn(string name) => name switch
    {
        "wide" => WideValueX,
        "controls" => ControlsValueX,
        _ => throw new ArgumentException($"The options menu's data has no column of settings named \"{name}\".", nameof(name)),
    };
}
