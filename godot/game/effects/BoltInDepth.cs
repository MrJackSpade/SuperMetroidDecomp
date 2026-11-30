using Godot;

namespace Game.Effects;

/// <summary>
/// A bolt of lightning in a 3D scene (the experiment of #3999): energy crackling from one point to another along a
/// jagged path that jumps to a new one every few updates, in one of its shapes (<see cref="Shape"/>): a sharp zigzag of
/// even teeth that still shivers (a pirate's eye beam), or a bundle of thin strands of tight, jumpy lightning (the
/// grapple's line, whose picture is a squiggle of electricity); drawn as a ribbon facing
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

    /// <summary>
    /// The shape of a bolt: a zigzag of even teeth (a pirate's eye beam, whose picture is one) or lightning; how far apart
    /// its points lie along it and how far they reach either way; how many strands it is (the grapple's line is a bundle
    /// of thin crackling strands, as its picture is a squiggle of electricity); and how often it jumps to a new path.
    /// </summary>
    /// <param name="Arcs">For lightning, whether its strands dance as a Tesla coil's arcs do: each bows out in a wide
    /// arc that swings across over time, a wiggle runs along it, it flickers on its own, and sparks fork off it.</param>
    public readonly record struct Shape(bool Zigzag, float Spacing, float Reach, int Strands, float Jumps, bool Arcs = false);

    /// <summary>A pirate's eye beam: one zigzag of even teeth that shivers.</summary>
    public static Shape Zigzag { get; } = new(true, 3.5f, 2.6f, 1, 0.05f);

    /// <summary>The grapple's line: four thin strands of tight lightning that dance as a Tesla coil's arcs do, jumping every update.</summary>
    public static Shape Crackling { get; } = new(false, 3f, 1.2f, 4, 0f, Arcs: true);

    private readonly ImmediateMesh _mesh = new();
    private readonly MeshInstance3D _ribbon;
    private readonly MeshInstance3D _knot;
    private readonly ShaderMaterial _look = new() { Shader = Look };
    private readonly ShaderMaterial _knotLook = new() { Shader = KnotLook };
    private readonly RandomNumberGenerator _random = new();
    private readonly Shape _shape;
    private float _sinceJump;
    private List<List<Vector2>>? _paths;
    private Vector3 _from, _to;

    /// <summary>How long it has shown, in seconds: what its arcs' swings and wiggles move by.</summary>
    private float _age;

    /// <summary>Each strand's own phases for its arc's swing and its wiggle, and how fast each turns.</summary>
    private readonly (float Swing, float SwingSpeed, float Wiggle, float WiggleSpeed)[] _strandPhases;

    /// <summary>The sparks forking off its strands now, each a short path.</summary>
    private List<List<Vector2>> _sparks = [];

    /// <summary>A bolt of a shape in <paramref name="scene"/>.</summary>
    public BoltInDepth(Node scene, Shape shape)
    {
        _shape = shape;
        _sinceJump = shape.Jumps;
        _random.Randomize();
        _strandPhases = [.. Enumerable.Range(0, Math.Max(1, shape.Strands)).Select(_ => (
            _random.RandfRange(0, Mathf.Tau), _random.RandfRange(2.5f, 5.5f) * (_random.Randf() < 0.5f ? -1 : 1),
            _random.RandfRange(0, Mathf.Tau), _random.RandfRange(9f, 16f)))];
        _ribbon = new MeshInstance3D { Mesh = _mesh, MaterialOverride = _look, Name = "Bolt" };
        _knot = new MeshInstance3D { Mesh = new QuadMesh { Size = Vector2.One }, MaterialOverride = _knotLook, Name = "Knot", Visible = false };
        scene.AddChild(_ribbon);
        scene.AddChild(_knot);
    }

    /// <summary>
    /// Shows the bolt from <paramref name="from"/> to <paramref name="to"/>, each strand so many units wide, in its colour
    /// and as strong as asked; a knot as large as asked glows at its end (none for a size of nothing). A bolt with no
    /// length shows only its knot.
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

        // It jumps to a new path every so often, and whenever its ends move far.
        _sinceJump += delta;
        _age += delta;
        if (_paths is null || _sinceJump >= _shape.Jumps || (from - _from).Length() > 3 || (to - _to).Length() > 3)
        {
            (_from, _to, _sinceJump) = (from, to, 0);
            _paths = [.. Enumerable.Range(0, _shape.Strands).Select(strand => Jagged(new Vector2(from.X, from.Y), new Vector2(to.X, to.Y), strand))];
            _sparks = _shape.Arcs ? Sparks(_paths) : [];
        }

        _mesh.ClearSurfaces();
        for (int strand = 0; strand < _paths.Count; strand++)
        {
            // An arc flickers on its own: now bright, now thin, now and then gone for an update.
            float flicker = _shape.Arcs ? (_random.Randf() < 0.08f ? 0 : _random.RandfRange(0.55f, 1.15f)) : 1;
            if (_paths[strand].Count >= 2 && flicker > 0)
                Ribbon(_paths[strand], width * flicker);
        }

        foreach (List<Vector2> spark in _sparks)
            Ribbon(spark, width * 0.55f);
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
    /// One path from one point to another: points between them its shape's spacing apart, thrown out across the line by
    /// its reach, by turns either way for a zigzag (each shivering a little) and at random for lightning; the ends on
    /// the line, lightning reaching least near them.
    /// </summary>
    private List<Vector2> Jagged(Vector2 from, Vector2 to, int strand)
    {
        Vector2 along = to - from;
        float length = along.Length();
        if (length < 0.5f)
            return [from, to];
        Vector2 across = new Vector2(-along.Y, along.X) / length;
        int count = Math.Max(2, (int)Math.Round(length / _shape.Spacing));
        var path = new List<Vector2> { from };
        for (int i = 1; i < count; i++)
        {
            float at = (float)i / count;
            float off = _shape.Zigzag
                ? (i % 2 == 0 ? 1 : -1) * _shape.Reach + _random.RandfRange(-0.6f, 0.6f)
                : _random.RandfRange(-_shape.Reach, _shape.Reach) * Math.Min(1, Math.Min(at, 1 - at) * 8);
            if (_shape.Arcs)
            {
                // A Tesla coil's arc: bowed out wide, the bow swinging across over time, a wiggle running along it.
                var phases = _strandPhases[strand % _strandPhases.Length];
                // Kept close about the line: a column, not a spray.
                float bow = Mathf.Sin(at * Mathf.Pi) * Math.Min(length * 0.07f, 4f) * Mathf.Sin(phases.Swing + _age * phases.SwingSpeed);
                float wiggle = Mathf.Sin(at * Mathf.Pi) * Math.Min(length * 0.03f, 1.5f) * Mathf.Sin(at * 9f + phases.Wiggle + _age * phases.WiggleSpeed);
                off += bow + wiggle;
            }
            path.Add(from + along * at + across * off);
        }

        path.Add(to);
        return path;
    }

    /// <summary>Short sparks forking off the strands at random points: a few each update, each a crooked little path.</summary>
    private List<List<Vector2>> Sparks(List<List<Vector2>> paths)
    {
        var sparks = new List<List<Vector2>>();
        foreach (List<Vector2> path in paths)
        {
            if (path.Count < 4 || _random.Randf() > 0.45f)
                continue;
            int at = _random.RandiRange(1, path.Count - 2);
            Vector2 start = path[at], way = Vector2.FromAngle(_random.RandfRange(0, Mathf.Tau));
            float reach = _random.RandfRange(2.5f, 5f);
            Vector2 bend = start + way * reach * 0.5f + new Vector2(_random.RandfRange(-2, 2), _random.RandfRange(-2, 2));
            sparks.Add([start, bend, start + way * reach]);
        }

        return sparks;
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
