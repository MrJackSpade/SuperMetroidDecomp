namespace Rebirth.Values.Game;

/// <summary>One stage of Botwoon's fight: how fast it moves and spits, and how closely its body follows.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class BotwoonStageData
{
    /// <summary>How many steps of a path, or pixels toward a hole, it goes each update.</summary>
    public int Speed { get; set; }

    /// <summary>How many updates of its trail lie between one segment and the next.</summary>
    public int Spacing { get; set; }

    /// <summary>How fast its spit flies, in pixels an update.</summary>
    public int SpitSpeed { get; set; }
}
