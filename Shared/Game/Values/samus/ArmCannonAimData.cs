namespace Rebirth.Values.Game;

/// <summary>How the cover of Samus's arm cannon is shown at one aim.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ArmCannonAimData
{
    /// <summary>Its pictures, from slightly to fully open, which other aims may show turned otherwise.</summary>
    public List<string> Pictures { get; set; } = [];

    /// <summary>The turn they are shown by, as the number of its flags; 0 as they lie.</summary>
    public int Turn { get; set; }
}
