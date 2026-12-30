using Engine.World.Effects;
using Engine.Core;
using Godot;

namespace Game.Effects;

/// <content>
/// The form each piece of the picture is given: a bar, a bar of energy, a bullet, a star, a ring or a sphere.
/// </content>
public static partial class ShotModel
{
    /// <summary>Gives one piece its form, by what its pixels make.</summary>
    /// <param name="mesh">The mesh its form is added to.</param>
    /// <param name="jets">The list its jet is added to, where it is propelled.</param>
    /// <param name="picture">The picture it is a piece of.</param>
    /// <param name="piece">The piece's pixels, by column and row.</param>
    /// <param name="looks">The looks the forms are given.</param>
    /// <param name="inside">Whether it lies inside a ring already modelled.</param>
    /// <remarks>A piece <paramref name="inside"/> a ring is part of the ring's shot, never propelled itself.</remarks>
    private static void Model(ArrayMesh mesh, List<Jet> jets, Image picture, List<Vector2I> piece, Looks looks, bool inside = false)
    {
        if (RingOf(piece) is { } ring)
        {
            List<Vector2> round = ring.Select(p => Place(picture, p)).ToList();
            Vector2 centre = round.Aggregate(Vector2.Zero, (sum, p) => sum + p) / round.Count;
            float outer = round.Max(p => (p - centre).Length()) + 0.5f;
            float inner = round.Min(p => (p - centre).Length()) - 0.5f;
            var torus = new TorusMesh { InnerRadius = inner, OuterRadius = outer, Rings = 32, RingSegments = 12 };
            // A torus is made lying flat, about its up; stood up, it faces the camera.
            Add(mesh, torus, new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), new Vector3(centre.X, centre.Y, 0)), looks.Calmer);
            var within = piece.Where(p => !ring.Contains(p)).ToList();
            foreach (List<Vector2I> part in Connected(within))
                Model(mesh, jets, picture, part, looks, inside: true);
            return;
        }

        List<Vector2> pixels = piece.Select(p => Place(picture, p)).ToList();
        Vector2 middle = pixels.Aggregate(Vector2.Zero, (sum, p) => sum + p) / pixels.Count;

        // The line the piece spreads furthest along, and how far along and across it.
        float xx = 0, yy = 0, xy = 0;
        foreach (Vector2 at in pixels)
        {
            Vector2 d = at - middle;
            (xx, yy, xy) = (xx + d.X * d.X, yy + d.Y * d.Y, xy + d.X * d.Y);
        }

        float angle = 0.5f * Mathf.Atan2(2 * xy, xx - yy);
        var along = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        var across = new Vector2(-along.Y, along.X);
        float Spread(Vector2 way) => pixels.Max(p => (p - middle).Dot(way)) - pixels.Min(p => (p - middle).Dot(way)) + 1;
        float length = Spread(along), thickness = Spread(across);

        // A bar: long, or a block filling the rectangle it spans (as a spazer's short thick start does). A cylinder lying
        // along it, square at its ends.
        int spanned = (piece.Max(p => p.X) - piece.Min(p => p.X) + 1) * (piece.Max(p => p.Y) - piece.Min(p => p.Y) + 1);
        if (length >= thickness * 2.5f || (length >= thickness * 1.1f && piece.Count >= spanned * 0.92f))
        {
            if (RepeatOf(picture, piece, along, across) is { } period)
            {
                EnergyBar(mesh, picture, piece, middle, along, across, length, thickness, period, IsThin(thickness) ? Calmer : 1);
                return;
            }

            var bar = new CylinderMesh { TopRadius = thickness / 2, BottomRadius = thickness / 2, Height = length, RadialSegments = 20, Rings = RingsAlong(length) };
            Add(mesh, bar, Pointing(along, new Vector3(middle.X, middle.Y, 0)), IsThin(thickness) ? looks.Calmer : looks.Full);
            return;
        }

        // Propelled: its brightness climbs steadily toward one end, its nose; the rest of it trails as flame.
        List<Color> colours = piece.Select(p => picture.GetPixel(p.X, p.Y)).ToList();
        float top = colours.Max(Brightness), bottom = colours.Min(Brightness);
        var hottest = pixels.Where((_, i) => Brightness(colours[i]) >= top - 0.08f).ToList();
        Vector2 toward = hottest.Aggregate(Vector2.Zero, (sum, p) => sum + p) / hottest.Count - middle;
        if (!inside && toward.Length() > 0.25f && Climb(pixels, colours, middle, toward.Normalized()) >= 0.6f)
        {
            // Its nose points the nearest of the eight ways shots fly.
            Vector2 nose = Vector2.Right.Rotated(Mathf.Round(toward.Angle() / (Mathf.Pi / 4)) * (Mathf.Pi / 4));
            Bullet(mesh, jets, pixels, colours, middle, nose, (top + bottom) / 2, looks.Calmer);
            return;
        }

        // How far the piece reaches from its middle each sixteenth of the way around; its arms are the eight main ways
        // that reach well past the least of them, the notches between.
        float Reach(Vector2 way) => pixels.Where(p => Mathf.Abs((p - middle).Cross(way)) <= 0.75f && (p - middle).Dot(way) > 0)
            .Select(p => (p - middle).Dot(way) + 0.5f).DefaultIfEmpty(0).Max();
        float heart = Enumerable.Range(0, 16).Min(k => Reach(Vector2.Right.Rotated(k * Mathf.Pi / 8)));
        var arms = Enumerable.Range(0, 8).Select(k => Vector2.Right.Rotated(k * Mathf.Pi / 4))
            .Select(way => (Way: way, Reach: Reach(way)))
            .Where(arm => arm.Reach >= heart * 1.2f && arm.Reach >= heart + 1.5f)
            .ToList();
        if (arms.Count >= 3)
        {
            // A star: a sphere for its heart, a cone along each arm.
            Add(mesh, new SphereMesh { Radius = heart, Height = heart * 2, RadialSegments = 24, Rings = 12 }, Transform3D.Identity.Translated(new Vector3(middle.X, middle.Y, 0)), looks.Full);
            foreach ((Vector2 way, float reach) in arms)
            {
                float stretch = reach - heart * 0.6f;
                var cone = new CylinderMesh { TopRadius = 0, BottomRadius = heart * 0.45f, Height = stretch, RadialSegments = 12, Rings = RingsAlong(stretch) };
                Vector2 at = middle + way * (heart * 0.6f + stretch / 2);
                Add(mesh, cone, Pointing(way, new Vector3(at.X, at.Y, 0)), looks.Full);
            }

            return;
        }

        // Anything else: a sphere as large as the piece.
        float radius = Math.Max(length, thickness) / 2;
        Add(mesh, new SphereMesh { Radius = radius, Height = radius * 2, RadialSegments = 24, Rings = 12 }, Transform3D.Identity.Translated(new Vector3(middle.X, middle.Y, 0)), looks.Calmer);
    }

    /// <summary>How steadily brightness climbs along <paramref name="way"/>: the correlation of the two, from -1 to 1.</summary>
    /// <param name="pixels">The piece's pixels, from the picture's middle with up as up.</param>
    /// <param name="colours">Each one's colour, in the same order.</param>
    /// <param name="middle">The piece's middle.</param>
    /// <param name="way">The way, a unit long.</param>
    /// <returns>The correlation; 0 where the pixels are all as bright or all as far along.</returns>
    private static float Climb(List<Vector2> pixels, List<Color> colours, Vector2 middle, Vector2 way)
    {
        var along = pixels.Select(p => (p - middle).Dot(way)).ToList();
        var bright = colours.Select(Brightness).ToList();
        float meanAlong = along.Average(), meanBright = bright.Average();
        float together = 0, alongSpread = 0, brightSpread = 0;
        for (int i = 0; i < along.Count; i++)
        {
            together += (along[i] - meanAlong) * (bright[i] - meanBright);
            alongSpread += (along[i] - meanAlong) * (along[i] - meanAlong);
            brightSpread += (bright[i] - meanBright) * (bright[i] - meanBright);
        }

        return alongSpread * brightSpread == 0 ? 0 : together / Mathf.Sqrt(alongSpread * brightSpread);
    }

    /// <summary>
    /// A propelled shot: a bullet, its body as wide as the picture's brighter half (the pixels at least halfway from its
    /// darkest to its brightest) and running from that half's back to its front, a flat back and a long round nose;
    /// coloured from the picture. Its jet burns from a little inside its back, in the picture's own colours: its
    /// brightest, its most coloured and its darkest.
    /// </summary>
    /// <param name="mesh">The mesh its body and nose are added to.</param>
    /// <param name="jets">The list its jet is added to.</param>
    /// <param name="pixels">The piece's pixels, from the picture's middle with up as up.</param>
    /// <param name="colours">Each one's colour, in the same order.</param>
    /// <param name="middle">The piece's middle.</param>
    /// <param name="nose">The way its nose points, a unit long.</param>
    /// <param name="halfway">The brightness halfway from its darkest pixel to its brightest.</param>
    /// <param name="look">The look its body and nose are given.</param>
    private static void Bullet(ArrayMesh mesh, List<Jet> jets, List<Vector2> pixels, List<Color> colours, Vector2 middle, Vector2 nose,
        float halfway, Material look)
    {
        var bright = pixels.Where((_, i) => Brightness(colours[i]) >= halfway).ToList();
        Vector2 side = nose.Orthogonal();
        float back = bright.Min(p => (p - middle).Dot(nose)) - 0.5f, front = bright.Max(p => (p - middle).Dot(nose)) + 0.5f;
        float radius = (bright.Max(p => (p - middle).Dot(side)) - bright.Min(p => (p - middle).Dot(side)) + 1) / 2;
        float point = radius * 1.4f, body = Math.Max(0.5f, front - back - point);
        Vector2 rear = middle + nose * back;
        Vector2 bodyMiddle = rear + nose * (body / 2);
        Add(mesh, new CylinderMesh { TopRadius = radius, BottomRadius = radius, Height = body, RadialSegments = 20, Rings = RingsAlong(body), CapTop = false },
            Pointing(nose, new Vector3(bodyMiddle.X, bodyMiddle.Y, 0)), look);
        Vector2 shoulder = rear + nose * body;
        Transform3D nosePlace = Pointing(nose, new Vector3(shoulder.X, shoulder.Y, 0)) * new Transform3D(Basis.FromScale(new Vector3(1, 1.4f, 1)), Vector3.Zero);
        // A whole sphere, stretched: its back half lies inside the body.
        Add(mesh, new SphereMesh { Radius = radius, Height = radius * 2, RadialSegments = 20, Rings = 12 }, nosePlace, look);
        Color hot = colours.MaxBy(Brightness), cool = colours.MinBy(Brightness), most = colours.MaxBy(c => c.S * c.V);
        // The spray starts a little inside the body, toward the nose, so it bursts from around the back rather than behind it.
        jets.Add(new Jet(rear + nose * (radius * 0.6f), -nose, radius, hot, most, cool));
    }

    /// <summary>
    /// A bar of energy: a tube as thick as the bar glowing in its most coloured colour, going to its darkest at its
    /// edges, with a thin tube of its brightest colour inside it, seen through it as a bright line along its middle
    /// (worked out in the outer tube's look, from where the line of sight crosses the inner one); and over its face a
    /// bolt, a lighter shade of its colour, zigzagging a zig and a zag for each repeat of the picture's colours along
    /// it, and crawling along it.
    /// </summary>
    /// <param name="mesh">The mesh its tube is added to.</param>
    /// <param name="picture">The picture the bar is a piece of, which its colours are taken from.</param>
    /// <param name="piece">The bar's pixels, by column and row.</param>
    /// <param name="middle">The bar's middle, from the picture's middle with up as up.</param>
    /// <param name="along">The way it lies, a unit long.</param>
    /// <param name="across">The way across it, a unit long.</param>
    /// <param name="length">How long it is, in pixels.</param>
    /// <param name="thickness">How thick it is, in pixels.</param>
    /// <param name="period">How many pixels its colours take to repeat along it.</param>
    /// <param name="rough">How rough it is about its outside, 1 in full.</param>
    private static void EnergyBar(ArrayMesh mesh, Image picture, List<Vector2I> piece, Vector2 middle, Vector2 along, Vector2 across,
        float length, float thickness, int period, float rough)
    {
        List<Color> colours = piece.Select(p => picture.GetPixel(p.X, p.Y)).ToList();
        Color core = colours.MaxBy(Brightness), energy = colours.MaxBy(c => c.S * c.V), rim = colours.MinBy(Brightness);
        float innerRadius = Math.Max(0.45f, thickness * 0.17f);
        var outer = new ShaderMaterial { Shader = Bolt };
        outer.SetShaderParameter(RimUniform, rim);
        outer.SetShaderParameter(ShellUniform, energy);
        outer.SetShaderParameter(CoreUniform, core);
        outer.SetShaderParameter(InnerUniform, innerRadius / (thickness / 2));
        outer.SetShaderParameter(EnergyUniform, energy.Lerp(Colors.White, 0.8f));
        outer.SetShaderParameter(OriginUniform, middle);
        outer.SetShaderParameter(AxisUniform, along);
        outer.SetShaderParameter(SideUniform, across);
        outer.SetShaderParameter(PeriodUniform, (float)period);
        outer.SetShaderParameter(WidthUniform, 1.5f / thickness);
        outer.SetShaderParameter(RoughUniform, rough);
        Transform3D placed = Pointing(along, new Vector3(middle.X, middle.Y, 0));
        Add(mesh, new CylinderMesh { TopRadius = thickness / 2, BottomRadius = thickness / 2, Height = length, RadialSegments = 24, Rings = RingsAlong(length) }, placed, outer);
    }

    /// <summary>A placing at <paramref name="at"/> that turns a form's own up, its length, to lie along <paramref name="way"/>.</summary>
    /// <param name="way">The way it is to lie, across and up.</param>
    /// <param name="at">Where the form's middle is put.</param>
    private static Transform3D Pointing(Vector2 way, Vector3 at)
    {
        float turn = Mathf.Atan2(way.Y, way.X) - Mathf.Pi / 2;
        return new Transform3D(new Basis(Vector3.Back, turn), at);
    }

    /// <summary>How rough a calmer form is against a full one: an orb, a ring, a bullet and a thin bar (the owner's, 2026-11-30).</summary>
    private const float Calmer = 0.5f;

    /// <summary>A bar thinner than this, in pixels, is a thin one, roughened at half; a thicker one in full (a charged spazer's).</summary>
    private const float ThinBar = 3.5f;

    /// <summary>Whether a bar is a thin one (<see cref="ThinBar"/>).</summary>
    /// <param name="thickness">How thick it is, in pixels.</param>
    private static bool IsThin(float thickness) => thickness < ThinBar;

    /// <summary>A shot's looks: its forms' in full, and its calmer forms'.</summary>
    /// <param name="Full">The look rough in full: a thick bar's and a star's.</param>
    /// <param name="Calmer">The look half as rough: any other form's.</param>
    private sealed record Looks(Material Full, Material Calmer);

    /// <summary>
    /// How many rings a form so long is cut into along its length: one every pixel and a half, so the noise that pushes
    /// its surface in and out (<see cref="EffectNoise"/>) bends it along its whole length, not at its ends alone.
    /// </summary>
    /// <param name="length">How long the form is, in pixels.</param>
    private static int RingsAlong(float length) => Math.Max(1, (int)MathF.Ceiling(length / 1.5f));

    /// <summary>Adds a ready-made form to the mesh, placed, as a surface of its own with its look.</summary>
    /// <param name="mesh">The shot's mesh, which gains the surface.</param>
    /// <param name="form">The form, whose vertices are copied.</param>
    /// <param name="placed">Where it is put, and how it is turned and stretched.</param>
    /// <param name="look">The look its surface is given.</param>
    private static void Add(ArrayMesh mesh, PrimitiveMesh form, Transform3D placed, Material look)
    {
        Godot.Collections.Array arrays = form.GetMeshArrays();
        var vertices = (Vector3[])arrays[(int)Mesh.ArrayType.Vertex];
        var normals = (Vector3[])arrays[(int)Mesh.ArrayType.Normal];
        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] = placed * vertices[i];
            normals[i] = (placed.Basis * normals[i]).Normalized();
        }

        arrays[(int)Mesh.ArrayType.Vertex] = vertices;
        arrays[(int)Mesh.ArrayType.Normal] = normals;
        arrays[(int)Mesh.ArrayType.Tangent] = default;
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        mesh.SurfaceSetMaterial(mesh.GetSurfaceCount() - 1, look);
    }
}
