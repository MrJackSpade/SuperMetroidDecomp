using Engine.World.Effects;
using Engine.Content;
using Engine.Core;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The pieces it is built of: how each is made, shaped and coloured, and the sparks about it.
/// </content>
public sealed partial class FlareInDepth
{
    /// <summary>The pieces the motes are shown by, a small ball and its glow for each, made as they are first needed and kept.</summary>
    private readonly List<(MeshInstance3D Spark, MeshInstance3D Halo)> _sparks = [];

    /// <summary>Hides the sparks from the one numbered <paramref name="first"/> on.</summary>
    /// <param name="first">The first one's number, counted from none.</param>
    private void HideSparksFrom(int first)
    {
        for (int unused = first; unused < _sparks.Count; unused++)
        {
            _sparks[unused].Spark.Visible = false;
            _sparks[unused].Halo.Visible = false;
        }
    }

    /// <summary>The ball and the glow that show one mote, both made visible, made now where there are not so many yet.</summary>
    /// <param name="index">The number of the mote among those shown, counted from none.</param>
    private (MeshInstance3D Spark, MeshInstance3D Halo) Spark(int index)
    {
        while (_sparks.Count <= index)
        {
            (MeshInstance3D spark, MeshInstance3D halo) made = (Solid(), Halo());
            _root.AddChild(made.halo);
            _root.AddChild(made.spark);
            _sparks.Add(made);
        }

        (MeshInstance3D spark, MeshInstance3D halo) = _sparks[index];
        spark.Visible = true;
        halo.Visible = true;
        return (spark, halo);
    }

    /// <summary>
    /// The forms the flare is made of, each made once at a unit size and stretched by the piece showing it: the flare
    /// changes size every update while she charges, its spikes a random size each, and a form made for each size held
    /// a new mesh on the graphics card for every one it ever took (#4103).
    /// </summary>
    private static readonly SphereMesh UnitSphere = new() { Radius = 1, Height = 2, RadialSegments = 20, Rings = 10 };

    /// <summary>The form of a spike: a cone a unit tall along its up, a unit in radius at its foot and coming to a point.</summary>
    private static readonly CylinderMesh UnitPoint = new() { TopRadius = 0, BottomRadius = 1, Height = 1, RadialSegments = 12, Rings = 8 };

    /// <summary>A turn that stands a point (made along its up) pointing <paramref name="way"/>.</summary>
    /// <param name="way">The way it is to point in the scene, a unit long.</param>
    private static Basis Pointing(Vector3 way)
    {
        Vector3 side = way.Cross(Mathf.Abs(way.Z) < 0.9f ? Vector3.Back : Vector3.Right).Normalized();
        return new Basis(side, way, side.Cross(way).Normalized());
    }

    /// <summary>A solid, shaded piece that glows with its own colour too.</summary>
    private static MeshInstance3D Solid() => new() { MaterialOverride = Rough(SolidLook) };

    /// <summary>A see-through shell, added on.</summary>
    private static MeshInstance3D Glowing() => new() { MaterialOverride = Rough(ShellLook) };

    /// <summary>A rough look of its own, its noise begun at a place of its own so no two pieces move alike.</summary>
    /// <param name="look">The shader it is made with, which must have the uniforms of <see cref="RoughCode"/>.</param>
    private static ShaderMaterial Rough(Shader look)
    {
        var made = new ShaderMaterial { Shader = look };
        made.SetShaderParameter(SeedUniform, GD.Randf() * 100);
        return made;
    }

    /// <summary>
    /// Gives a rough piece its form, and the size its noise is reckoned at: shows <paramref name="form"/> on
    /// <paramref name="piece"/> stretched by <paramref name="stretch"/>, rough at <paramref name="size"/>.
    /// </summary>
    /// <param name="piece">The piece, one with a rough look.</param>
    /// <param name="form">The unit form it shows.</param>
    /// <param name="stretch">How far the form is stretched each way, in pixels; nothing any way leaves it no form.</param>
    /// <param name="size">What its roughness is reckoned at, in pixels: a sphere's radius or a point's width.</param>
    private static void Shape(MeshInstance3D piece, Mesh form, Vector3 stretch, float size)
    {
        piece.Mesh = form;
        piece.Scale = stretch;
        var look = (ShaderMaterial)piece.MaterialOverride;
        look.SetShaderParameter(SizeUniform, size);
        look.SetShaderParameter(StretchUniform, stretch);
    }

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

    /// <summary>Gives a solid piece its colours.</summary>
    /// <param name="piece">The piece, one of <see cref="Solid"/>'s.</param>
    /// <param name="colour">The colour light shows it in.</param>
    /// <param name="glow">The colour it gives off of itself.</param>
    private static void Paint(MeshInstance3D piece, Color colour, Color glow)
    {
        var look = (ShaderMaterial)piece.MaterialOverride;
        look.SetShaderParameter(ColourUniform, colour);
        look.SetShaderParameter(GlowUniform, glow);
    }

    /// <summary>Gives a shell or a halo its colour, its alpha how much of it is added.</summary>
    /// <param name="piece">The shell or the halo.</param>
    /// <param name="colour">What is added over the room: a colour of the flare's, at the strength of its alpha.</param>
    private static void Tint(MeshInstance3D piece, Color colour)
    {
        if (piece.MaterialOverride is ShaderMaterial shell)
            shell.SetShaderParameter(ColourUniform, colour);
        else
            ((StandardMaterial3D)piece.MaterialOverride).AlbedoColor = colour;
    }
}
