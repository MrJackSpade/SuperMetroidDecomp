using Godot;

namespace Game.Effects;

/// <summary>
/// A bolt of lightning in a 3D scene (the experiment of #3999): energy crackling from one point to another along a
/// jagged path that jumps to a new one every few updates, now and then throwing a short fork, or, for a zigzag bolt (a
/// pirate's eye beam, whose picture is a zigzag), a sharp zigzag of even teeth that still shivers; drawn as a ribbon facing
/// the camera, white-hot along its core and its colour in a soft glow about it, added on. A space pirate's eye beam and
/// Samus's grapple beam are each one, laid where their pictures lie; it may end in a glowing knot (the grapple's end, the
/// flare at a pirate's eye before its beam). Presentation alone: nothing of play reads it.
/// </summary>
public sealed class BoltInDepth
{
    private const string Code = """
        shader_type spatial;
        render_mode unshaded, blend_add, depth_draw_never, cull_disabled;
        uniform vec3 colour : source_color;
        uniform float strength = 1.0;
        void fragment() {
            // Across the ribbon, from its middle (0) to its edges (1): a white core, its colour about it, fading out.
            float across = abs(UV.y * 2.0 - 1.0);
            float core = exp(-across * across * 60.0);
            float glow = exp(-across * across * 6.0);
            ALBEDO = (colour * glow * 0.9 + vec3(1.0) * core) * strength;
        }
        """;

    private const string KnotCode = """
        shader_type spatial;
        render_mode unshaded, blend_add, depth_draw_never, cull_disabled;
        uniform vec3 colour : source_color;
        uniform float strength = 1.0;
        void fragment() {
            float from_middle = length(UV * 2.0 - 1.0);
            float core = exp(-from_middle * from_middle * 18.0);
            float glow = exp(-from_middle * from_middle * 3.5);
            ALBEDO = (colour * glow + vec3(1.0) * core) * strength;
        }
        """;

    private static readonly Shader Look = new() { Code = Code };
    private static readonly Shader KnotLook = new() { Code = KnotCode };

    /// <summary>How often the bolt jumps to a new path, in seconds.</summary>
    private const float Jumps = 0.05f;

    private readonly ImmediateMesh _mesh = new();
    private readonly MeshInstance3D _ribbon;
    private readonly MeshInstance3D _knot;
    private readonly ShaderMaterial _look = new() { Shader = Look };
    private readonly ShaderMaterial _knotLook = new() { Shader = KnotLook };
    private readonly RandomNumberGenerator _random = new();
    private float _sinceJump = Jumps;
    private List<Vector2>? _path;
    private List<List<Vector2>> _forks = [];
    private Vector3 _from, _to;

    /// <summary>For a zigzag bolt, how long each tooth is and how far it reaches either way; none for lightning.</summary>
    private readonly (float Length, float Reach)? _zigzag;

    /// <summary>A bolt in <paramref name="scene"/>: lightning, or a zigzag of teeth so long and reaching so far either way.</summary>
    public BoltInDepth(Node scene, (float Length, float Reach)? zigzag = null)
    {
        _zigzag = zigzag;
        _ribbon = new MeshInstance3D { Mesh = _mesh, MaterialOverride = _look, Name = "Bolt" };
        _knot = new MeshInstance3D { Mesh = new QuadMesh { Size = Vector2.One }, MaterialOverride = _knotLook, Name = "Knot", Visible = false };
        scene.AddChild(_ribbon);
        scene.AddChild(_knot);
        _random.Randomize();
    }

    /// <summary>
    /// Shows the bolt from <paramref name="from"/> to <paramref name="to"/>, so many units wide, in its colour and as
    /// strong as asked; a knot as large as asked glows at its end (none for a size of nothing). A bolt with no length
    /// shows only its knot.
    /// </summary>
    public void Show(Vector3 from, Vector3 to, float width, Color colour, float strength, float knot, float delta)
    {
        _ribbon.Visible = true;
        _look.SetShaderParameter("colour", colour);
        _look.SetShaderParameter("strength", strength);
        _knotLook.SetShaderParameter("colour", colour);
        _knotLook.SetShaderParameter("strength", strength);
        _knot.Visible = knot > 0;
        _knot.Position = to + new Vector3(0, 0, 1);
        _knot.Scale = new Vector3(knot, knot, 1);

        // It jumps to a new path every few updates, and whenever its ends move far.
        _sinceJump += delta;
        if (_path is null || _sinceJump >= Jumps || (from - _from).Length() > 3 || (to - _to).Length() > 3)
        {
            (_from, _to, _sinceJump) = (from, to, 0);
            (_path, _forks) = Jagged(new Vector2(from.X, from.Y), new Vector2(to.X, to.Y));
        }

        _mesh.ClearSurfaces();
        if (_path.Count >= 2)
        {
            Ribbon(_path, width);
            foreach (List<Vector2> fork in _forks)
                Ribbon(fork, width * 0.6f);
        }
    }

    /// <summary>Shows nothing.</summary>
    public void Hide()
    {
        _ribbon.Visible = false;
        _knot.Visible = false;
    }

    /// <summary>Takes it out of the scene.</summary>
    public void Free()
    {
        _ribbon.QueueFree();
        _knot.QueueFree();
    }

    /// <summary>
    /// A jagged path from one point to another: some points between, each thrown out across the line by a share of its
    /// length, least at the ends; and now and then a short fork off one of them.
    /// </summary>
    private (List<Vector2> Path, List<List<Vector2>> Forks) Jagged(Vector2 from, Vector2 to)
    {
        Vector2 along = to - from;
        float length = along.Length();
        var path = new List<Vector2> { from };
        var forks = new List<List<Vector2>>();
        if (length < 0.5f)
            return ([from, to], forks);
        Vector2 across = new Vector2(-along.Y, along.X) / length;
        if (_zigzag is { } teeth)
        {
            // Even teeth, up and down in turn, each shivering a little; the ends on the line.
            int count = Math.Max(2, (int)Math.Round(length / teeth.Length));
            for (int i = 1; i < count; i++)
            {
                float side = i % 2 == 0 ? 1 : -1;
                path.Add(from + along * ((float)i / count) + across * (side * teeth.Reach + _random.RandfRange(-0.6f, 0.6f)));
            }

            path.Add(to);
            return (path, forks);
        }

        int points = Math.Clamp((int)(length / 7), 2, 40);
        float throw_ = Math.Min(length * 0.08f, 5f);
        for (int i = 1; i < points; i++)
        {
            float at = (float)i / points;
            float taper = Mathf.Sin(at * Mathf.Pi);
            path.Add(from + along * at + across * _random.RandfRange(-throw_, throw_) * taper);
            if (_random.Randf() < 0.06f && length > 24)
            {
                Vector2 start = path[^1];
                Vector2 way = (along.Normalized() * _random.RandfRange(0.3f, 0.9f) + across * _random.RandfRange(-1, 1)).Normalized();
                float reach = _random.RandfRange(5, 12);
                forks.Add([start, start + way * reach * 0.5f + across * _random.RandfRange(-2, 2), start + way * reach]);
            }
        }

        path.Add(to);
        return (path, forks);
    }

    /// <summary>Lays a ribbon along a path, so wide, facing the camera, its across from one edge (0) to the other (1).</summary>
    private void Ribbon(List<Vector2> path, float width)
    {
        _mesh.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip);
        for (int i = 0; i < path.Count; i++)
        {
            Vector2 before = path[Math.Max(i - 1, 0)], after = path[Math.Min(i + 1, path.Count - 1)];
            Vector2 way = (after - before).Normalized();
            Vector2 side = new Vector2(-way.Y, way.X) * width / 2;
            _mesh.SurfaceSetUV(new Vector2(0, 0));
            _mesh.SurfaceAddVertex(new Vector3(path[i].X + side.X, path[i].Y + side.Y, 0));
            _mesh.SurfaceSetUV(new Vector2(0, 1));
            _mesh.SurfaceAddVertex(new Vector3(path[i].X - side.X, path[i].Y - side.Y, 0));
        }

        _mesh.SurfaceEnd();
    }
}
