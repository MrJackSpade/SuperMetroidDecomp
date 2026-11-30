using Godot;

namespace Game.Effects;

/// <summary>
/// A shot of Samus's modelled in three dimensions from its picture (the experiment of #3999): the picture is the
/// reference, not the geometry. Each separate piece of it (each of a spazer's bars, each of a wave shot's orbs) is
/// measured and given a smooth form of its own kind: a bar a cylinder lying along it, square at its ends as the
/// picture's are; a star (arms reaching well past the notches between them) a sphere with a cone along each arm; a
/// ring (a piece closed about an empty middle) a torus, with whatever lies inside it modelled on its own; anything
/// else a sphere. Each is as large as the piece and lies as it lies. Every form is coloured from the picture itself,
/// smoothed: the picture's colours, spread into its empty pixels and enlarged smoothly, are laid onto the form from
/// the front, so a comet's white head, orange body and dark tail, an orb's bright middle and dark rim and a spazer's
/// twist fall where the picture has them, without a pixel's step; the form is then shaded as round, with a shine.
/// Presentation alone: nothing of play reads it.
/// </summary>
public static class ShotModel
{
    /// <summary>How much larger than the picture the smoothed colours are made.</summary>
    private const int Smoothing = 8;

    private const string Code = """
        shader_type spatial;
        render_mode unshaded, cull_disabled;
        uniform sampler2D colours : source_color, filter_linear, repeat_disable;
        uniform vec2 size;
        varying vec2 at;
        void vertex() {
            // The picture's own place under this point, the form being built in the picture's pixels with up as up.
            at = vec2(VERTEX.x / size.x + 0.5, 0.5 - VERTEX.y / size.y);
        }
        void fragment() {
            vec3 colour = texture(colours, at).rgb;
            vec3 normal = FRONT_FACING ? NORMAL : -NORMAL;
            vec3 light = normalize(vec3(-0.35, 0.55, 0.75));
            float lit = max(dot(normal, light), 0.0);
            float facing = clamp(dot(normal, VIEW), 0.0, 1.0);
            float shine = pow(max(dot(reflect(-light, normal), VIEW), 0.0), 20.0);
            colour *= 0.8 + 0.35 * lit;
            colour *= mix(0.7, 1.0, smoothstep(0.0, 0.5, facing));
            ALBEDO = colour + vec3(0.3 * shine);
        }
        """;

    private static readonly Shader Look = new() { Code = Code };

    /// <summary>The picture modelled: a mesh of a surface for each form, from the picture's middle with up as up.</summary>
    public static ArrayMesh Build(Image picture)
    {
        var look = new ShaderMaterial { Shader = Look };
        look.SetShaderParameter("colours", ImageTexture.CreateFromImage(Smoothed(picture)));
        look.SetShaderParameter("size", new Vector2(picture.GetWidth(), picture.GetHeight()));
        var mesh = new ArrayMesh();
        foreach (List<Vector2I> piece in PiecesOf(picture))
            Model(mesh, picture, piece, look);
        return mesh;
    }

    private static bool Opaque(Image picture, int x, int y) =>
        x >= 0 && y >= 0 && x < picture.GetWidth() && y < picture.GetHeight() && picture.GetPixel(x, y).A >= 0.5f;

    /// <summary>
    /// The picture's colours spread into its empty pixels (each empty pixel taking its filled neighbours' mean, ring by
    /// ring outward), so nothing at a form's edge is mixed with the empty black, then enlarged smoothly.
    /// </summary>
    private static Image Smoothed(Image picture)
    {
        int width = picture.GetWidth(), height = picture.GetHeight();
        var colours = new Color?[width, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
                colours[x, y] = Opaque(picture, x, y) ? picture.GetPixel(x, y) with { A = 1 } : null;
        }

        bool spread = true;
        while (spread)
        {
            spread = false;
            var next = (Color?[,])colours.Clone();
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (colours[x, y] != null)
                        continue;
                    Color sum = new(0, 0, 0, 0);
                    int count = 0;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx, ny = y + dy;
                            if (nx >= 0 && ny >= 0 && nx < width && ny < height && colours[nx, ny] is { } near)
                                (sum, count) = (sum + near, count + 1);
                        }
                    }

                    if (count > 0)
                    {
                        next[x, y] = sum / count;
                        spread = true;
                    }
                }
            }

            colours = next;
        }

        var filled = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
                filled.SetPixel(x, y, colours[x, y] ?? Colors.Black);
        }

        filled.Resize(width * Smoothing, height * Smoothing, Image.Interpolation.Cubic);
        return filled;
    }

    /// <summary>The picture's opaque pixels, gathered into pieces that touch, corners included.</summary>
    private static IEnumerable<List<Vector2I>> PiecesOf(Image picture)
    {
        int width = picture.GetWidth(), height = picture.GetHeight();
        var seen = new bool[width, height];
        for (int y0 = 0; y0 < height; y0++)
        {
            for (int x0 = 0; x0 < width; x0++)
            {
                if (seen[x0, y0] || !Opaque(picture, x0, y0))
                    continue;
                var piece = new List<Vector2I>();
                var open = new Stack<Vector2I>();
                open.Push(new Vector2I(x0, y0));
                seen[x0, y0] = true;
                while (open.Count > 0)
                {
                    Vector2I at = open.Pop();
                    piece.Add(at);
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = at.X + dx, ny = at.Y + dy;
                            if (Opaque(picture, nx, ny) && !seen[nx, ny])
                            {
                                seen[nx, ny] = true;
                                open.Push(new Vector2I(nx, ny));
                            }
                        }
                    }
                }

                yield return piece;
            }
        }
    }

    /// <summary>
    /// The piece's pixels that its empty middle does not reach: those that touch, side by side, the empty pixels
    /// joined to the picture's edge. With an empty middle of more than a few pixels the piece is a ring and these are
    /// it; the rest lie inside it. Null when the piece has no such middle.
    /// </summary>
    private static HashSet<Vector2I>? RingOf(List<Vector2I> piece)
    {
        var inPiece = piece.ToHashSet();
        int left = piece.Min(p => p.X) - 1, right = piece.Max(p => p.X) + 1;
        int top = piece.Min(p => p.Y) - 1, bottom = piece.Max(p => p.Y) + 1;
        var outside = new HashSet<Vector2I>();
        var open = new Stack<Vector2I>();
        open.Push(new Vector2I(left, top));
        outside.Add(new Vector2I(left, top));
        Vector2I[] sides = [Vector2I.Left, Vector2I.Right, Vector2I.Up, Vector2I.Down];
        while (open.Count > 0)
        {
            Vector2I at = open.Pop();
            foreach (Vector2I side in sides)
            {
                Vector2I next = at + side;
                if (next.X < left || next.X > right || next.Y < top || next.Y > bottom || inPiece.Contains(next) || !outside.Add(next))
                    continue;
                open.Push(next);
            }
        }

        int enclosed = (right - left + 1) * (bottom - top + 1) - outside.Count - piece.Count;
        if (enclosed < 6)
            return null;
        return piece.Where(p => sides.Any(side => outside.Contains(p + side))).ToHashSet();
    }

    /// <summary>A pixel's middle, from the picture's middle with up as up.</summary>
    private static Vector2 Place(Image picture, Vector2I pixel) =>
        new(pixel.X + 0.5f - picture.GetWidth() / 2f, picture.GetHeight() / 2f - pixel.Y - 0.5f);

    /// <summary>Gives one piece its form, by what its pixels make.</summary>
    private static void Model(ArrayMesh mesh, Image picture, List<Vector2I> piece, Material look)
    {
        if (RingOf(piece) is { } ring)
        {
            List<Vector2> round = ring.Select(p => Place(picture, p)).ToList();
            Vector2 centre = round.Aggregate(Vector2.Zero, (sum, p) => sum + p) / round.Count;
            float outer = round.Max(p => (p - centre).Length()) + 0.5f;
            float inner = round.Min(p => (p - centre).Length()) - 0.5f;
            var torus = new TorusMesh { InnerRadius = inner, OuterRadius = outer, Rings = 32, RingSegments = 12 };
            // A torus is made lying flat, about its up; stood up, it faces the camera.
            Add(mesh, torus, new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), new Vector3(centre.X, centre.Y, 0)), look);
            var within = piece.Where(p => !ring.Contains(p)).ToList();
            foreach (List<Vector2I> part in Connected(within))
                Model(mesh, picture, part, look);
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
            var bar = new CylinderMesh { TopRadius = thickness / 2, BottomRadius = thickness / 2, Height = length, RadialSegments = 20, Rings = 1 };
            Add(mesh, bar, Pointing(along, new Vector3(middle.X, middle.Y, 0)), look);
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
            Add(mesh, new SphereMesh { Radius = heart, Height = heart * 2, RadialSegments = 24, Rings = 12 }, Transform3D.Identity.Translated(new Vector3(middle.X, middle.Y, 0)), look);
            foreach ((Vector2 way, float reach) in arms)
            {
                float stretch = reach - heart * 0.6f;
                var cone = new CylinderMesh { TopRadius = 0, BottomRadius = heart * 0.45f, Height = stretch, RadialSegments = 12, Rings = 1 };
                Vector2 at = middle + way * (heart * 0.6f + stretch / 2);
                Add(mesh, cone, Pointing(way, new Vector3(at.X, at.Y, 0)), look);
            }

            return;
        }

        // Anything else: a sphere as large as the piece.
        float radius = Math.Max(length, thickness) / 2;
        Add(mesh, new SphereMesh { Radius = radius, Height = radius * 2, RadialSegments = 24, Rings = 12 }, Transform3D.Identity.Translated(new Vector3(middle.X, middle.Y, 0)), look);
    }

    /// <summary>The pixels gathered into pieces that touch, corners included.</summary>
    private static IEnumerable<List<Vector2I>> Connected(List<Vector2I> pixels)
    {
        var left = pixels.ToHashSet();
        while (left.Count > 0)
        {
            Vector2I first = left.First();
            left.Remove(first);
            var part = new List<Vector2I> { first };
            for (int i = 0; i < part.Count; i++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        var next = new Vector2I(part[i].X + dx, part[i].Y + dy);
                        if (left.Remove(next))
                            part.Add(next);
                    }
                }
            }

            yield return part;
        }
    }

    /// <summary>A placing at <paramref name="at"/> that turns a form's own up, its length, to lie along <paramref name="way"/>.</summary>
    private static Transform3D Pointing(Vector2 way, Vector3 at)
    {
        float turn = Mathf.Atan2(way.Y, way.X) - Mathf.Pi / 2;
        return new Transform3D(new Basis(Vector3.Back, turn), at);
    }

    /// <summary>Adds a ready-made form to the mesh, placed, as a surface of its own with its look.</summary>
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
