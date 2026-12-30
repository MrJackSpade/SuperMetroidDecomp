using Engine.World.Effects;
using Engine.Core;
using Godot;

namespace Game.Effects;

/// <summary>
/// A shot of Samus's modelled in three dimensions from its picture (#3999): the picture is the
/// reference, not the geometry. Each separate piece of it (each of a spazer's bars, each of a wave shot's orbs) is
/// measured and given a smooth form of its own kind: a bar a cylinder lying along it, square at its ends as the
/// picture's are, and one whose colours repeat every few pixels along it (a zigzag across it) two tubes, a thin bright
/// one inside a dimmer one, with a bolt of energy zigzagging over the outer one's face; a piece whose brightness climbs
/// steadily to one end is propelled, a bullet with its nose at the bright end and a jet of flame from its back; a star
/// (arms reaching well past the notches between them) a sphere with a cone along each arm; a
/// ring (a piece closed about an empty middle) a torus, with whatever lies inside it modelled on its own; anything
/// else a sphere. Each is as large as the piece and lies as it lies. Every form is coloured from the picture itself,
/// smoothed: the picture's colours, spread into its empty pixels and enlarged smoothly, are laid onto the form from
/// the front, so a comet's white head, orange body and dark tail, an orb's bright middle and dark rim and a spazer's
/// twist fall where the picture has them, without a pixel's step; the form is then shaded as round, with a shine. Each
/// form keeps its shape but is not smooth about its outside (<see cref="EffectNoise"/>): its surface pushed in and out
/// by noise that moves with time, its edge ragged where the noise is low, its colours stirring, each form by as much as
/// the owner tuned it (2026-11-30): an orb, a ring and a bullet, and a thin bar, at half; a thick bar and a star in full.
/// Presentation alone: nothing of play reads it.
/// </summary>
public static partial class ShotModel
{
    /// <summary>A shot's form: its mesh, from the picture's middle with up as up, and the jets it trails.</summary>
    /// <param name="Mesh">The mesh, a surface for each part with its look, a unit to a pixel of the picture.</param>
    /// <param name="Jets">The jets, one for each piece that is propelled; none for a shot with no such piece.</param>
    public sealed record Form(ArrayMesh Mesh, IReadOnlyList<Jet> Jets);

    /// <summary>A jet of flame from a propelled shot's back: where, which way out, how wide, and its colours, hottest first.</summary>
    /// <param name="At">Where it burns from, from the picture's middle with up as up, in pixels.</param>
    /// <param name="Back">The way it burns, a unit long: away from the shot's nose.</param>
    /// <param name="Radius">The radius of the shot's body, by which the spray's width and droplets are sized, in pixels.</param>
    /// <param name="Hot">The colour a droplet begins in.</param>
    /// <param name="Body">The colour it goes through first.</param>
    /// <param name="Cool">The colour it cools to before it goes out.</param>
    public sealed record Jet(Vector2 At, Vector2 Back, float Radius, Color Hot, Color Body, Color Cool);

    /// <summary>The picture modelled.</summary>
    /// <param name="picture">The picture, four bytes to a pixel and not compressed; any other throws.</param>
    public static Form Build(Image picture)
    {
        var pixels = new Pixels(picture);
        var look = new ShaderMaterial { Shader = Look };
        look.SetShaderParameter(ColoursUniform, ImageTexture.CreateFromImage(Smoothed(pixels)));
        look.SetShaderParameter(SizeUniform, new Vector2(picture.GetWidth(), picture.GetHeight()));
        var calmer = (ShaderMaterial)look.Duplicate();
        calmer.SetShaderParameter(RoughUniform, Calmer);
        var looks = new Looks(look, calmer);
        var mesh = new ArrayMesh();
        var jets = new List<Jet>();
        foreach (List<Vector2I> piece in PiecesOf(pixels))
            Model(mesh, jets, picture, piece, looks);
        return new Form(mesh, jets);
    }

    /// <summary>Gives <paramref name="body"/> the form: its mesh, and a burning jet for each of its jets in place of any before.</summary>
    /// <param name="body">What shows the shot in the scene; one that has the form's mesh already is left as it is.</param>
    /// <param name="form">The form made of the shot's picture; its mesh is shared with every shot of that picture.</param>
    public static void Dress(MeshInstance3D body, Form form)
    {
        if (body.Mesh == form.Mesh)
            return;
        body.Mesh = form.Mesh;
        foreach (CpuParticles3D old in body.GetChildren().OfType<CpuParticles3D>())
            old.QueueFree();
        foreach (Jet jet in form.Jets)
            body.AddChild(Burning(jet));
    }
}
