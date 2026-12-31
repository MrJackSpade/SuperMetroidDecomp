namespace Rebirth.Values.Game;

/// <summary>
/// Ridley's tail as it is made: its links, its swings and its limits. Angles are in 256ths of a turn from straight
/// down, growing toward the right.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class RidleyTailData
{
    /// <summary>Its links, from its base to its tip.</summary>
    public List<RidleyTailLinkData> Links { get; set; } = [];

    /// <summary>How far each link swings in an update of a slow sway.</summary>
    public int SlowSwing { get; set; }

    /// <summary>How far each link swings in an update of a fast sway.</summary>
    public int FastSwing { get; set; }

    /// <summary>How far each link swings in an update of a lash.</summary>
    public int WhipSwing { get; set; }

    /// <summary>How far each link swings in an update of a stab.</summary>
    public int StabSwing { get; set; }

    /// <summary>How far through its wait each link begins as the tail is made: at its spacing or beyond, a link swings the moment it is set in motion.</summary>
    public int FirstStagger { get; set; }

    /// <summary>How far a link that is lashing out stretches toward, in pixels.</summary>
    public Pixels LashStretch { get; set; }

    /// <summary>How far a link swings before the next sets off, as the tail is made.</summary>
    public int Spacing { get; set; }

    /// <summary>How fast a link stretches out, as the tail is made, in pixels an update.</summary>
    public Pixels ExtensionSpeed { get; set; }

    /// <summary>How far it sways the way Ridley faces.</summary>
    public int SwayAhead { get; set; }

    /// <summary>How far it sways the way Ridley does not face.</summary>
    public int SwayBehind { get; set; }

    /// <summary>The angle to a place at which a lash to it would begin to pass through Ridley's body; the lash is made to this angle instead as he faces right.</summary>
    public int BodyArcStart { get; set; }

    /// <summary>The angle to a place at which a lash to it no longer passes through Ridley's body; the lash is made to this angle instead as he faces left.</summary>
    public int BodyArcEnd { get; set; }

    /// <summary>How many updates its tip's hit knocks Samus back for, whatever her own knockback lasts ($A6:DF70, $A6:E003).</summary>
    public int KnockbackUpdates { get; set; } = 5;
}
