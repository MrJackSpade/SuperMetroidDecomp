namespace Rebirth.Values.Game;

/// <summary>What the data file of a gamet gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class GametValues : EnemyValues
{
    /// <summary>How far it rises, and spreads, each update, in pixels.</summary>
    public int RiseSpeed { get; set; } = 1;

    /// <summary>The places of the five, the leader's first and then the others in the order they are made.</summary>
    public List<GametPlaceData> Formation { get; set; } = [];
}
