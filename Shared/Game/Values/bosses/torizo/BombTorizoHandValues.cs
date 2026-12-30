namespace Rebirth.Values.Game;

/// <summary>What the data file of a bomb torizo hand gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class BombTorizoHandValues : RoomObjectValues
{
    /// <summary>The look Bomb Torizo's body takes on as the hand begins to crumble.</summary>
    public string DebrisLook { get; set; } = "";
    /// <summary>The steps of its crumbling, in order; at least one.</summary>
    public List<BombTorizoCrumbleStepData> Crumble { get; set; } = [];

    /// <summary>The fragments that fall from it, each by its name.</summary>
    public Dictionary<string, BombTorizoFragmentData> Fragments { get; set; } = [];

    /// <summary>How fast a piece it throws starts to fall, in pixels an update.</summary>
    public int FragmentFallSpeed { get; set; } = 1;
}
