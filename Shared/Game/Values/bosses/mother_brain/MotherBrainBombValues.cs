namespace Rebirth.Values.Game;

/// <summary>What the data file of a mother brain bomb gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MotherBrainBombValues
{
    /// <summary>The data file of the shot of the fire it leaves.</summary>
    public string Flare { get; set; } = "";

    /// <summary>The damage the flames of the fire it leaves deal: that of the fire of its room's area.</summary>
    public int FlameDamage { get; set; }

    /// <summary>The effect it leaves when one of Samus's bombs destroys it.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of its burst.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>The sound of its burst.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>How far down the room the floor it bounces on is.</summary>
    public int Floor { get; set; } = 208;

    /// <summary>How far across the room the wall it turns back at is.</summary>
    public int RightWall { get; set; } = 240;

    /// <summary>The speed down it gains each update of its first fall.</summary>
    public Pixels FallAcceleration { get; set; }

    /// <summary>The speed across it loses each update of its first fall.</summary>
    public Pixels FallDrag { get; set; }

    /// <summary>The speed down each bounce starts with, which is up.</summary>
    public Pixels BounceRise { get; set; }

    /// <summary>The speed across of every bounce, whichever way it goes.</summary>
    public Pixels BounceSpeed { get; set; }

    /// <summary>How hard each bounce in turn is pulled back down; after the last it bursts.</summary>
    public List<Pixels> BounceGravities { get; set; } = [];
}
