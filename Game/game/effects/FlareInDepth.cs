using Engine.World.Effects;
using Engine.Content;
using Engine.Core;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The charge flare at the end of Samus's arm cannon, built in three dimensions from the flare's own pictures
/// (#3999). Its glow goes through the flare's stages as the pictures do, each its picture made solid: the
/// ember, a small sphere in the beam's colour; the glow, a little larger and lighter with a small cross of points; the
/// white ball, a white sphere in a shell of the beam's colour; the starburst, a white core in a shell with eight
/// points, as far as the picture's arms reach or as short as its shorter ones, coming out a new random way each update
/// and flickering: a ball of energy spiking out all ways, not a still cross. The sparks of the rings closing in are motes
/// in the room (<see cref="Mote"/>): each time a ring begins again from its widest, a small glowing sphere is born where
/// each of its pixels is, in its colour, and from then on lives in the room, not on her arm: drawn toward the cannon
/// where it is now, strongly close by and not at all from afar, so standing she gathers them in and running she leaves
/// them behind to fade (the owner's, 2026-11-30). Sizes and
/// colours come from the pictures; which stage shows is the flare's own picture's name. Its starburst is shown in a
/// colour asked for too (<see cref="ShowBurst"/>): the burst at her cannon as her grapple beam leaves it, in the beam's
/// colour. Its spheres, points and shell are not smooth about their outsides: pushed in and out by the moving noise as
/// a blast's orb is, as strongly for their size (the owner's, 2026-11-30). Presentation alone: nothing of play reads it.
/// </summary>
public sealed partial class FlareInDepth
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName ColourUniform = "colour";

    /// <summary>The uniform of the colour a solid piece gives off of itself.</summary>
    private static readonly StringName GlowUniform = "glow";

    /// <summary>The uniform of where in the noise a piece's roughness is taken from.</summary>
    private static readonly StringName SeedUniform = "seed";

    /// <summary>The uniform of the size a piece's roughness is reckoned at: a sphere's radius or a point's width.</summary>
    private static readonly StringName SizeUniform = "size";

    /// <summary>The uniform of how far a piece's unit form is stretched each way.</summary>
    private static readonly StringName StretchUniform = "stretch";

    /// <summary>What holds all of its pieces, standing where the flare does in the scene.</summary>
    private readonly Node3D _root = new() { Name = "Flare" };

    /// <summary>The solid ball at its middle.</summary>
    private readonly MeshInstance3D _core = Solid();

    /// <summary>The see-through shell about the ball, at the stages that have one.</summary>
    private readonly MeshInstance3D _shell = Glowing();

    /// <summary>The soft round glow behind it.</summary>
    private readonly MeshInstance3D _halo = Halo();

    /// <summary>Its spikes: all eight at the starburst, four at the glow, none at the other stages.</summary>
    private readonly MeshInstance3D[] _points = [.. Enumerable.Range(0, 8).Select(_ => Solid())];

    /// <summary>The cannon's place in the room as last seen, which the motes are drawn toward and fade away from.</summary>
    private Vector2? _cannonAt;

    /// <summary>How far each ring's sparks lay from the flare's place when last looked at, to tell when it begins again.</summary>
    private readonly Dictionary<string, float> _ringSpread = [];

    /// <summary>The update of the look clock the motes were last moved on (<see cref="Engine.Core.GameSession.PlayedUpdates"/>), so they hold while play is held; -1 while none have been.</summary>
    private long _movedOn = -1;

    /// <summary>Its own generator, never the game's random number.</summary>
    private readonly RandomNumberGenerator _random = new();

    /// <summary>The share of its strength its light is given, as last shown (<see cref="Engine.World.WorldLight.Given"/>).</summary>
    private float _given = 1;

    /// <summary>Its light's strength and colour, steadied with SOFT FLASHES.</summary>
    private readonly SteadyLight _steady = new();

    /// <summary>The strongest light any of its stages gives, before the share it is given, by which its light's steadying is measured.</summary>
    private readonly float _brightest;

    /// <summary>The light it gives the room, casting the shadows of what stands in it.</summary>
    private readonly PointLight2D _light = new()
    {
        Texture = LightPictures.Round, Height = 40, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5, ShadowItemCullMask = 1 | BlocksLight.Mask,
    };

    /// <summary>The flare's pieces, put into <paramref name="scene"/>, its light among <paramref name="lights"/>.</summary>
    /// <param name="scene">The 3D scene it lies in, drawn a unit to a game pixel.</param>
    /// <param name="lights">The node the lights of the effects in depth stand under.</param>
    /// <param name="data">What its glow is at each stage, and which stage its burst shows.</param>
    public FlareInDepth(Node scene, Node lights, InDepthFlareData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        foreach ((string stage, InDepthFlareStageData at) in data.Stages)
        {
            _stages[stage] = new Stage((float)at.Core, (float)at.Shell, (float)at.Straight, (float)at.Slanted, (float)at.Halo, (float)at.Light,
                ToneNamed(at.Centre), ToneNamed(at.ShellColour));
            _brightest = Math.Max(_brightest, 1.4f * (float)at.Light);
        }

        _burst = data.Burst;
        _root.AddChild(_halo);
        _root.AddChild(_shell);
        _root.AddChild(_core);
        foreach (MeshInstance3D point in _points)
            _root.AddChild(point);
        scene.AddChild(_root);
        lights.AddChild(_light);
    }

    /// <summary>Its glow at each stage, by the stage's picture's file name with no folder or ending.</summary>
    private readonly Dictionary<string, Stage> _stages = [];

    /// <summary>The stage shown as the burst at her cannon as her grapple beam leaves it.</summary>
    private readonly string _burst;

    /// <summary>Shows nothing; its light comes back from the dark.</summary>
    public void Hide()
    {
        Clear();
        _steady.Dark();
    }

    /// <summary>Shows nothing until it is laid again, its light's steadying kept.</summary>
    private void Clear()
    {
        _root.Visible = false;
        _light.Enabled = false;
    }

    /// <summary>
    /// Shows the flare's starburst at <paramref name="middle"/> (<paramref name="at"/> in the scene) in
    /// <paramref name="colour"/>, its light the colour made lighter, with no sparks: the burst at her cannon as her
    /// grapple beam leaves it. With SOFT FLASHES its light moves once for update <paramref name="update"/> of the look
    /// clock, by a fifth at most (<see cref="SteadyLight"/>).
    /// </summary>
    /// <param name="middle">Its middle on the canvas, where its light stands.</param>
    /// <param name="at">The same place in the 3D scene.</param>
    /// <param name="colour">The burst's colour.</param>
    /// <param name="given">The share of its strength its light is given.</param>
    /// <param name="world">The world's light, which says whether flashes are softened.</param>
    /// <param name="update">The number of the look clock's update.</param>
    public void ShowBurst(Vector2 middle, Vector3 at, Color colour, float given, WorldLight world, long update)
    {
        _given = given;
        HideSparksFrom(0);
        Lay(middle, at, _burst, new Colours(colour, colour.Lerp(Colors.White, 0.45f), []), world, update);
    }

    /// <summary>
    /// Shows the flare as Samus's is now, its pictures made clear; nothing while it shows nothing. Its light is given at
    /// <paramref name="given"/> of its strength, the share every light is (<see cref="Engine.World.WorldLight.Given"/>, #4673).
    /// </summary>
    /// <param name="samus">Samus, whose flare it is.</param>
    /// <param name="inScene">What takes a place on the canvas to the 3D scene.</param>
    /// <param name="given">The share of its strength its light is given.</param>
    public void Show(Samus samus, Func<Vector2, Vector3> inScene, float given)
    {
        _given = given;
        Clear();
        if (samus.Flare is not { } flare)
        {
            _steady.Dark();
            _motes.Clear();
            _ringSpread.Clear();
            _movedOn = -1;
            HideSparksFrom(0);
            return;
        }

        // Each of its pictures made clear, not the flare as a whole: the glow each gives off with the 3D effects off
        // (InPlaceGlow) goes dark only as its own picture is made clear.
        foreach (Node child in flare.GetChildren())
        {
            if (child is ActorVisual part)
                part.Modulate = new Color(1, 1, 1, 0);
        }

        Room room = samus.Room;
        ActorVisual? glow = flare.GetNodeOrNull<ActorVisual>("Glow") is { Visible: true, ShownPicture: not null } shownGlow ? shownGlow : null;
        Vector2? cannon = glow is null ? null : room.ToLocal(glow.ToGlobal(glow.ShownMiddle));
        if (glow is { ShownPicture: { } shown })
        {
            Vector2 middle = glow.ToGlobal(glow.ShownMiddle);
            Lay(middle, inScene(middle), glow.Form, ColoursOf(shown), room.Light, room.PlayedUpdates);
        }

        _cannonAt = cannon;
        // No glow shown (the charge fired, let go or lost, or her arm not held out): nothing of the flare shows, its
        // sparks neither. They are the charge's, gone with it on the same update, not left adrift where it was.
        if (glow is null)
        {
            _steady.Dark();
            _motes.Clear();
            _ringSpread.Clear();
            _movedOn = -1;
            HideSparksFrom(0);
            _root.Visible = false;
            return;
        }

        // Once an update: rings begun again give their motes, and every mote moves.
        long update = room.PlayedUpdates;
        if (update != _movedOn)
        {
            _movedOn = update;
            BeginMotes(flare, room);
            MoveMotes(cannon);
        }

        int sparks = 0;
        foreach (Mote mote in _motes)
        {
            float left = Math.Min(Math.Clamp((MoteLife - mote.Age) / (float)MoteFades, 0, 1), Near(mote));
            (MeshInstance3D spark, MeshInstance3D sparkHalo) = Spark(sparks++);
            spark.Position = inScene(room.ToGlobal(mote.At)) - _root.Position;
            // A spark faded to nothing has no form to give it.
            spark.Visible = left > 0;
            if (spark.Visible)
                Shape(spark, UnitSphere, Vector3.One * 0.75f * left, 0.75f * left);
            Paint(spark, mote.Colour, mote.Colour);
            sparkHalo.Position = spark.Position + new Vector3(0, 0, -2);
            sparkHalo.Scale = new Vector3(5 * left, 5 * left, 1);
            Tint(sparkHalo, mote.Colour with { A = 0.7f * left });
        }

        HideSparksFrom(sparks);
        _root.Visible = glow is not null || sparks > 0;
    }

    /// <summary>
    /// Lays the flare's glow at a stage, at <paramref name="middle"/> (<paramref name="at"/> in the scene), in its colours;
    /// with SOFT FLASHES its light's strength and colour go from stage to stage by a fifth an update at most.
    /// </summary>
    /// <param name="middle">Its middle on the canvas, where its light stands.</param>
    /// <param name="at">The same place in the 3D scene.</param>
    /// <param name="stage">The stage, by its picture's file name with no folder or ending; one it is not built for throws.</param>
    /// <param name="colours">The colours it is shown in.</param>
    /// <param name="world">The world's light, which says whether flashes are softened.</param>
    /// <param name="update">The number of the look clock's update.</param>
    private void Lay(Vector2 middle, Vector3 at, string stage, Colours colours, WorldLight world, long update)
    {
        _root.Visible = true;
        _root.Position = at;
        if (!_stages.TryGetValue(stage, out Stage? shows))
            throw new InvalidOperationException($"The flare shows a picture of no stage it is built for: \"{stage}\".");
        (float core, float shell, float straight, float slanted, float halo, float light) = (shows.Core, shows.Shell, shows.Straight, shows.Slanted, shows.Halo, shows.Light);
        Color centre = Toned(shows.Centre, colours);

        Shape(_core, UnitSphere, Vector3.One * core, core);
        Paint(_core, centre, centre.Lerp(colours.Light, 0.3f));
        // A stage without a shell shows none, and a ball of no size has no form to give it.
        _shell.Visible = shell > 0;
        if (_shell.Visible)
            Shape(_shell, UnitSphere, Vector3.One * shell, shell);
        Tint(_shell, Toned(shows.ShellColour, colours) with { A = 0.6f });
        _halo.Scale = new Vector3(halo, halo, 1);
        Tint(_halo, colours.Beam with { A = 0.8f });

        // The spikes: a ball of energy spiking out all ways (the owner's, 2026-11-30). As many as the picture has
        // points (four at the glow, eight at the starburst), each update every one comes out a new random way, mostly
        // across the picture and some toward or away from the eye, as long as the picture's points reach or as short as
        // its shorter ones, from inside the core; and each now and then goes out for an update, so they flicker.
        int spikes = slanted > 0 ? _points.Length : straight > 0 ? _points.Length / 2 : 0;
        float shortest = slanted > 0 ? slanted : straight * 0.5f;
        for (int i = 0; i < _points.Length; i++)
        {
            MeshInstance3D point = _points[i];
            point.Visible = i < spikes && _random.Randf() < 0.8f;
            if (!point.Visible)
                continue;
            float length = _random.RandfRange(shortest, straight) + core * 0.6f;
            float width = core * _random.RandfRange(0.3f, 0.45f);
            float angle = _random.RandfRange(0, Mathf.Tau);
            var way = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), _random.RandfRange(-0.6f, 0.6f)).Normalized();
            point.Basis = Pointing(way);
            Shape(point, UnitPoint, new Vector3(width, length, width), width);
            point.Position = way * (length / 2 + core * 0.35f);
            Paint(point, colours.Beam, colours.Beam);
        }

        _light.Enabled = true;
        _light.GlobalPosition = middle;
        _light.Color = _steady.Colour(world, update, colours.Beam);
        _light.Energy = _steady.Energy(world, update, 1.4f * light * _given, _brightest * _given);
        _light.TextureScale = 0.1f + 0.12f * light;
    }
}
