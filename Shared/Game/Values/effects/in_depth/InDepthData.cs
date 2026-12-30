namespace Rebirth.Values.Game;

/// <summary>
/// What the effects drawn in depth are told of the things they are drawn for: what each form a timeline's step names is
/// drawn as, and each effect's form, length and brightness.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class InDepthData
{
    /// <summary>
    /// What is drawn for each form, by the name a timeline's step says it by (<c>form</c>). A step that names none, or one
    /// that is not here, is shown as its picture.
    /// </summary>
    public Dictionary<string, InDepthFormData> Forms { get; set; } = [];

    /// <summary>The blasts: which blast each is, and how long it burns.</summary>
    public InDepthBlastsData Blasts { get; set; } = new();

    /// <summary>The charge flare at Samus's cannon: what its glow is at each stage.</summary>
    public InDepthFlareData Flare { get; set; } = new();

    /// <summary>The Morph Ball lying in its room: the colours of each of its looks.</summary>
    public InDepthMorphBallData MorphBall { get; set; } = new();

    /// <summary>The space pirates' eye beams: how strong a dim one is, and how wide a flare.</summary>
    public InDepthEyeBeamData EyeBeams { get; set; } = new();

    /// <summary>What enemies spit and the energy they leave: what each shows at each stage.</summary>
    public InDepthSpitsData Spits { get; set; } = new();
}
