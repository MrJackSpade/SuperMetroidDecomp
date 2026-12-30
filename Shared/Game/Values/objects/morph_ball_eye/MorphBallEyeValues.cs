namespace Rebirth.Values.Game;

/// <summary>What the data file of a morph ball eye gives it.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MorphBallEyeValues : RoomObjectValues
{
    /// <summary>How many updates each level of its glow lasts.</summary>
    public int GlowUpdates { get; set; } = 16;

    /// <summary>How many updates it takes to open or close.</summary>
    public int TransitionUpdates { get; set; } = 32;

    /// <summary>How wide its beam is to each side at its fullest, in 256ths of a step of angle.</summary>
    public int BeamFullHalfWidth { get; set; } = 1024;

    /// <summary>How much faster its beam widens each update, in 256ths of a step of angle.</summary>
    public int BeamWidthGrowth { get; set; } = 64;

    /// <summary>How many shades its light goes through, down and back up, and how bright the dimmest is.</summary>
    public int LightShades { get; set; } = 16;

    /// <summary>The sound of it opening and its beam coming on, by name.</summary>
    public string ActivationSound { get; set; } = "";

    /// <summary>The sound that takes the place of its beam's when the beam goes off.</summary>
    public string BeamStopSound { get; set; } = "";

    /// <summary>The picture of its mount, as it is below the eye; on another side it is turned to that side.</summary>
    public string MountPicture { get; set; } = "";

    /// <summary>Where its mount sits, by the side.</summary>
    public Dictionary<string, MorphBallEyeMountData> Mounts { get; set; } = [];

    /// <summary>
    /// The pictures it looks to its left with, by aim, evenly apart clockwise from straight down to straight up; it looks
    /// to its right with them mirrored. At least one.
    /// </summary>
    public List<string> Aims { get; set; } = [];

    /// <summary>The levels of its glow; at least one.</summary>
    public List<ColourChangeData> Glow { get; set; } = [];
}
