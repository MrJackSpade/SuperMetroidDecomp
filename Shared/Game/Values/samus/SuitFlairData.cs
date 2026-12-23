namespace Rebirth.Values.Game;

/// <summary>
/// The suit put on her piece by piece from the item she took as she takes one up, in place of the light's look, which
/// the cartridge has not. The light lasts as long as the cartridge's does and she is where the cartridge puts her; only where
/// the item's message waits for the suit to be on (<see cref="MessageAfter"/>) is she held longer.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SuitFlairData
{
    /// <summary>
    /// The pieces the suit comes in, each by name: its part of her front view, as [left, top, width, height] in her
    /// pixels from the middle of her picture.
    /// </summary>
    public Dictionary<string, List<int>> Pieces { get; set; } = [];

    /// <summary>The pieces by name in the order they come to her, the pieces of one step coming together.</summary>
    public List<List<string>> Order { get; set; } = [];

    /// <summary>
    /// How fast she is shown walking from where she stood to where the light puts her, which the cartridge does at
    /// once, in pixels an update.
    /// </summary>
    public float WalkSpeed { get; set; }

    /// <summary>The most updates that walk takes: from further away she is shown walking faster.</summary>
    public int WalkMost { get; set; }

    /// <summary>
    /// How many updates she is shown hopping up at the end of that walk, where the light puts her higher than she stood,
    /// and how high over her way she hops, in pixels.
    /// </summary>
    public int Hop { get; set; }

    /// <inheritdoc cref="Hop"/>
    public int HopHeight { get; set; }

    /// <summary>How many updates she is shown turning to face the screen once there.</summary>
    public int Turn { get; set; }

    /// <summary>How many updates each picture of her stride is shown as she walks.</summary>
    public int Stride { get; set; }

    /// <summary>
    /// The colour each suit, by name, glows in, as hex; a suit it does not name glows in the mean of the colours it
    /// gives her, which for one of mixed hues is paler or redder than it looks.
    /// </summary>
    public Dictionary<string, string> Glows { get; set; } = [];

    /// <summary>
    /// How dark the room is made while the suit is put on her, nought to one: darkening as the item rises out of her
    /// and lit again as the last pieces close the suit on her.
    /// </summary>
    public float Dim { get; set; }

    /// <summary>How many updates the item she took takes to rise out of her to its place over her, once she stands there.</summary>
    public int Rise { get; set; }

    /// <summary>How many updates pass before the first piece sets out.</summary>
    public int Lead { get; set; }

    /// <summary>How many updates pass between one step's pieces setting out and the next's.</summary>
    public int Every { get; set; }

    /// <summary>How many updates a piece takes to come to her.</summary>
    public int Travel { get; set; }

    /// <summary>How many updates a piece glows in the suit's colour once it is on her.</summary>
    public int Settle { get; set; }

    /// <summary>How many more updates pass before the last step's pieces set out, which end it.</summary>
    public int FinalePause { get; set; }

    /// <summary>How many updates the last step's pieces take to come to her.</summary>
    public int FinaleTravel { get; set; }

    /// <summary>How many updates the burst lasts as the last pieces come on, and how far it reaches, in pixels.</summary>
    public int FinaleUpdates { get; set; }

    /// <inheritdoc cref="FinaleUpdates"/>
    public int FinaleReach { get; set; }

    /// <summary>Where the item hangs over her, as [across, down] in pixels from the middle of her picture.</summary>
    public List<int> HangsAt { get; set; } = [];

    /// <summary>The levels of her outline's pulses once she is let go, of the light's full level.</summary>
    public List<int> Afterglow { get; set; } = [];

    /// <summary>How many updates pass from one pulse of her outline to the next; it shows for the first half of them.</summary>
    public int AfterglowEvery { get; set; }

    /// <summary>
    /// How many updates pass after the light goes out before the item's sound and message come, where its announcement
    /// waits for the suit to be on: she is held where she was put until then, as play goes on about her.
    /// </summary>
    public int MessageAfter { get; set; }

    /// <summary>The sound heard as the item begins to rise out of her, by its name among the game's sounds; none when empty.</summary>
    public string RiseSound { get; set; } = "";

    /// <summary>The sound heard as each step's pieces come on her, by its name among the game's sounds; none when empty.</summary>
    public string PieceSound { get; set; } = "";

    /// <summary>How much higher each step's piece sound is pitched than the step's before, of its own pitch.</summary>
    public float PieceRise { get; set; }

    /// <summary>The sound heard as the last step's pieces close the suit on her, in place of the piece sound; the piece sound when empty.</summary>
    public string FinaleSound { get; set; } = "";
}
