namespace Rebirth.Values.Game;

/// <summary>What the data file of an etecoon gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class EtecoonValues : RoomObjectValues
{
    /// <summary>Its cry as it wakes, by name.</summary>
    public string WakeSound { get; set; } = "";

    /// <summary>The sound of it hopping.</summary>
    public string JumpSound { get; set; } = "";

    /// <summary>The sound of it kicking off a wall.</summary>
    public string WallSound { get; set; } = "";

    /// <summary>The speed a hop or a kick off a wall sends it up at, in pixels an update, as a number below nothing.</summary>
    public Pixels Hop { get; set; }

    /// <summary>How fast it goes to the right, on the ground or in the air, in pixels an update.</summary>
    public Pixels RunRight { get; set; }

    /// <summary>How fast it goes to the left, in pixels an update, as a number below nothing.</summary>
    public Pixels RunLeft { get; set; }

    /// <summary>The speed past which its fall gathers no more, in pixels an update.</summary>
    public Pixels FastestFall { get; set; }

    /// <summary>How long it crouches before a hop, in updates.</summary>
    public int HopCrouch { get; set; }

    /// <summary>How near Samus counts as near, in pixels.</summary>
    public int Near { get; set; }
}
