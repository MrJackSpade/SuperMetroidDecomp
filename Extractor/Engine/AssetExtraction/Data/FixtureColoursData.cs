namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The colour effects each fixture of each layout is shown, for the rooms' files (RoomFileWriter): by the layout's path and the fixture's name.</summary>
internal sealed partial class FixtureColoursData
{
    /// <summary>Each layout's fixtures, each with the colour effects it is shown, by their names.</summary>
    public Dictionary<string, Dictionary<string, List<string>>> Layouts { get; set; } = [];
}
