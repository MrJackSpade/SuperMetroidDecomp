namespace Rebirth.Values.Game;

/// <summary>
/// What the effects in depth draw for a thing that shows a step of a timeline that names this form
/// (<c>form</c> on the step): each thing it says is drawn, and what it leaves out is not.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthFormData
{
    /// <summary>The blast it begins, by its name among the blasts (<see cref="InDepthBlastsData.Forms"/>); left out where it begins none.</summary>
    public string? Blast { get; set; }

    /// <summary>Whether it is a space pirate's eye beam, its flare too.</summary>
    public bool? EyeBeam { get; set; }

    /// <summary>Whether an eye beam is a dim one (<see cref="InDepthEyeBeamData.DimStrength"/>).</summary>
    public bool? Dim { get; set; }

    /// <summary>Whether an eye beam is its flare: a knot alone, with no bolt.</summary>
    public bool? Flare { get; set; }

    /// <summary>Which spit it is: "fireball", "energy_ball", "blaze", "flame", "orb", "ring", "energy", "blue_ring" or "hand_fire"; left out where it is none.</summary>
    public string? Spit { get; set; }

    /// <summary>Whether a Fune's or a Namihe's fireball flies left; one without it flies right.</summary>
    public bool? Left { get; set; }

    /// <summary>Whether a shot of Draygon's wall cannons is still gathering its sparks.</summary>
    public bool? Sparks { get; set; }

    /// <summary>
    /// The stage a spit is at, by its name among its kind's stages (<see cref="InDepthSpitsData.EnergyBallStages"/>,
    /// <see cref="InDepthSpitsData.HandFireStages"/>, <see cref="InDepthSpitsData.EnergyStages"/>); left out for a spit with no stages.
    /// </summary>
    public string? Stage { get; set; }

    /// <summary>What it shows of a Wrecked Ship spark: "crackle", "drop", "skitter" or "trail"; left out where it is none.</summary>
    public string? Spark { get; set; }

    /// <summary>Whether a spark's crackle is a large one; one without it is a small one.</summary>
    public bool? Large { get; set; }

    /// <summary>Whether it is the picture of one of Samus's beam shots, which is modelled in depth.</summary>
    public bool? BeamShot { get; set; }

    /// <summary>Whether a shot whose own timeline begins with it is a hyper shot, which cycles through the rainbow.</summary>
    public bool? Hyper { get; set; }

    /// <summary>The look of the Morph Ball lying in its room it shows, by its name among the looks (<see cref="InDepthMorphBallData.Looks"/>); left out where it is none.</summary>
    public string? BallLook { get; set; }
}
