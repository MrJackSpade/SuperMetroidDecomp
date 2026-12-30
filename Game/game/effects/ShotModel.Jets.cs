using Engine.World.Effects;
using Engine.Core;
using Godot;

namespace Game.Effects;

/// <content>
/// The jet of flame a bullet trails: its droplets, made once and shared.
/// </content>
public static partial class ShotModel
{
    /// <summary>
    /// What every jet's droplets share, made once: their form and look, and how they swell; and each kind of jet's
    /// colours, made the first time a jet of it burns. A shot is fired every few updates, and anything made new for each
    /// holds its buffers on the graphics card until it is collected.
    /// </summary>
    private static readonly SphereMesh Droplet = new()
    {
        Radius = 1, Height = 2, RadialSegments = 8, Rings = 4,
        // Its colours are given as sRGB, as the Compatibility renderer takes them; Vulkan and Direct3D 12 would take them as linear, and draw them paler.
        Material = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, VertexColorUseAsAlbedo = true, VertexColorIsSrgb = true,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add, DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Disabled,
        },
    };

    /// <summary>How a droplet swells over its life.</summary>
    private static readonly Curve Swell = SwellCurve();

    /// <summary>The colours each jet's droplets go through over their life, kept from the first time the jet burned.</summary>
    private static readonly Dictionary<Jet, Gradient> Ramps = [];

    /// <summary>A droplet's size over its life: from rather more than half its own to half as large again.</summary>
    private static Curve SwellCurve()
    {
        var swell = new Curve();
        swell.AddPoint(new Vector2(0, 0.6f));
        swell.AddPoint(new Vector2(1, 1.5f));
        return swell;
    }

    /// <summary>
    /// A jet's flame: a short, wide spray of fine glowing droplets fanning out of the back and slowing as they spread,
    /// hottest colour first, swelling a little as they cool and fade. It rides with the shot, so it keeps its shape
    /// however fast the shot flies.
    /// </summary>
    /// <param name="jet">Where it burns from on the shot, which way, how wide and in what colours.</param>
    private static CpuParticles3D Burning(Jet jet)
    {
        if (!Ramps.TryGetValue(jet, out Gradient? colours))
        {
            Ramps[jet] = colours = new Gradient();
            colours.SetColor(0, jet.Hot);
            colours.SetColor(1, Colors.Black);
            colours.AddPoint(0.25f, jet.Body);
            colours.AddPoint(0.6f, jet.Cool);
        }

        return new CpuParticles3D
        {
            Mesh = Droplet, Amount = 960, Lifetime = 0.12, Preprocess = 0.12, LocalCoords = true,
            Transform = Pointing(jet.Back, new Vector3(jet.At.X, jet.At.Y, 0)),
            EmissionShape = CpuParticles3D.EmissionShapeEnum.Sphere, EmissionSphereRadius = jet.Radius * 0.6f,
            Direction = Vector3.Up, Spread = 60, Gravity = Vector3.Zero, InitialVelocityMin = 40, InitialVelocityMax = 70,
            DampingMin = 250, DampingMax = 350,
            ScaleAmountMin = jet.Radius * 0.06f, ScaleAmountMax = jet.Radius * 0.12f, ScaleAmountCurve = Swell, ColorRamp = colours,
        };
    }
}
