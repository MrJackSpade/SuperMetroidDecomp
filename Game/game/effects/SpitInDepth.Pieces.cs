using Engine.World.Effects;
using Engine.Content;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The pieces it is built of: how each is made, roughened and coloured.
/// </content>
public sealed partial class SpitInDepth
{
    /// <summary>How rough the eye door's spit's orb and ring are, in game pixels (a shot's full, and half of it), and a cannon's orb.</summary>
    private const float OrbRough = 3f, RingRough = 1.5f, TurretRough = 5f;

    /// <summary>A rough glow (<see cref="EffectNoise.RoughGlow"/>) as rough as <paramref name="pixels"/>.</summary>
    /// <param name="pixels">How far its surface is pushed in and out, in game pixels.</param>
    private ShaderMaterial Rough(float pixels)
    {
        var look = new ShaderMaterial { Shader = EffectNoise.RoughGlow };
        look.SetShaderParameter(RoughPxUniform, pixels);
        look.SetShaderParameter(DriftUniform, _random.RandfRange(0, 100));
        return look;
    }

    /// <summary>The spheres it is made of, made once for each size and kept.</summary>
    private static readonly Dictionary<float, SphereMesh> Spheres = [];

    /// <summary>The sphere of a size, made the first time it is asked for.</summary>
    /// <param name="radius">Its radius in game pixels, taken to the nearest tenth.</param>
    private static SphereMesh Sphere(float radius)
    {
        radius = MathF.Round(radius * 10) / 10;
        if (!Spheres.TryGetValue(radius, out SphereMesh? sphere))
            Spheres[radius] = sphere = new SphereMesh { Radius = radius, Height = radius * 2, RadialSegments = 20, Rings = 10 };
        return sphere;
    }

    /// <summary>A piece that shines in its own colour.</summary>
    private static MeshInstance3D Solid() => new()
    {
        MaterialOverride = new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded },
    };

    /// <summary>A see-through piece, added on.</summary>
    private static MeshInstance3D Glowing() => new()
    {
        MaterialOverride = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
        },
    };

    /// <summary>A soft round glow facing the camera, added on.</summary>
    private static MeshInstance3D Halo() => new()
    {
        Mesh = new QuadMesh { Size = Vector2.One },
        Position = new Vector3(0, 0, -4),
        MaterialOverride = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add, AlbedoTexture = LightPictures.Round,
        },
    };

    /// <summary>A colour at so much of its strength.</summary>
    /// <param name="colour">The colour at its full strength. What comes of it is opaque, whatever this one's alpha.</param>
    /// <param name="by">What its red, green and blue are multiplied by.</param>
    private static Color Shown(Color colour, float by) => new(colour.R * by, colour.G * by, colour.B * by);

    /// <summary>Gives a solid piece its colour.</summary>
    /// <param name="piece">A core, an iris, a pupil or a mote.</param>
    /// <param name="colour">The colour it shows as it is, no light of the scene's falling on it.</param>
    private static void Paint(MeshInstance3D piece, Color colour) => Tint(piece, colour);

    /// <summary>Gives a piece its colour: a rough glow's by its setting, any other's as its albedo.</summary>
    /// <param name="piece">Any piece of the spit, solid or see-through, told apart by its material.</param>
    /// <param name="colour">The colour, its alpha how much of a see-through piece is added.</param>
    private static void Tint(MeshInstance3D piece, Color colour)
    {
        if (piece.MaterialOverride is ShaderMaterial rough)
            rough.SetShaderParameter(ColourUniform, colour);
        else
            ((StandardMaterial3D)piece.MaterialOverride).AlbedoColor = colour;
    }
}
