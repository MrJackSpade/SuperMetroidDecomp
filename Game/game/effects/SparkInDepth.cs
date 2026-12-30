using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The Wrecked Ship's sparks drawn as a designed 3D effect (#4224, #3999), built from what their
/// pictures mean, electricity leaking from broken machinery, and not from their pixels; the pictures are made clear and
/// go on being read by everything of play.
/// <list type="bullet">
/// <item>A spark crackling (<see cref="Kind.Crackle"/>): a white-hot knot where the electricity jumps, arcs of
/// lightning lashing out from it a new way every few updates (<see cref="BoltInDepth"/>), and a spray of hot sparks,
/// short streaks drawn along the way they fly, thrown out every way and falling, white-hot cooling through its colour
/// to nothing; a large crackle reaches further, with more arcs, and bursts out a shower of sparks as it begins.</item>
/// <item>A spark dripping from it as it falls (<see cref="Kind.Drop"/>), or skittering along the floor where it lands
/// (<see cref="Kind.Skitter"/>): a hot glob, a short arc spitting off it, shedding sparks behind it as it goes.</item>
/// </list>
/// Each lights the room in its colour, flickering as electricity does, the flicker narrowed with SOFT FLASHES to a fifth of
/// its strength an update (<see cref="SteadyLight"/>). It lies in a scene drawn a unit to a game pixel
/// (<see cref="ShotsInDepth"/>), up its Y. Presentation alone: nothing of play reads it.
/// </summary>
public sealed class SparkInDepth
{
    /// <summary>What a spark's picture shows.</summary>
    public enum Kind
    {
        /// <summary>A spark crackling where it leaks from the machinery.</summary>
        Crackle,

        /// <summary>A spark dripping, falling.</summary>
        Drop,

        /// <summary>A dripped spark skittering along the floor.</summary>
        Skitter,

        /// <summary>A falling spark's trail of pictures, which its sparks stand in for: nothing is drawn of it.</summary>
        Trail,
    }

    /// <summary>What a form shows of a spark, if it is a spark's (<see cref="InDepthFormData.Spark"/>).</summary>
    /// <param name="form">What the data says of the form a thing shows; none for a thing that shows no form.</param>
    public static Kind? Of(InDepthFormData? form) => form?.Spark is { } kind ? KindNamed(kind) : null;

    /// <summary>What the data names <paramref name="name"/> of a spark; a name that is none throws.</summary>
    /// <param name="name">The name, as <see cref="InDepthFormData.Spark"/> says it.</param>
    private static Kind KindNamed(string name) => name switch
    {
        "crackle" => Kind.Crackle,
        "drop" => Kind.Drop,
        "skitter" => Kind.Skitter,
        "trail" => Kind.Trail,
        _ => throw new InvalidOperationException($"The effects in depth are told of a spark of no kind there is: \"{name}\"."),
    };

    /// <summary>How many arcs lash out of a large crackle and a small one, and how far they reach at most, in game pixels.</summary>
    private const int LargeArcs = 4, SmallArcs = 2;

    /// <summary>The furthest an arc of a large crackle reaches from its knot, and of a small one, in game pixels.</summary>
    private const float LargeReach = 15, SmallReach = 8;

    /// <summary>How long an arc holds its way before lashing out another, in seconds.</summary>
    private const float ArcHolds = 0.07f;

    /// <summary>The scene's gravity on a spark, in game pixels a second each second, down the scene's Y.</summary>
    private const float Gravity = 260;

    /// <summary>What the spark was made as, which it stays.</summary>
    private readonly Kind _kind;

    /// <summary>The white-hot knot at its middle: a bolt with no length, shown by its end's glow alone.</summary>
    private readonly BoltInDepth _knot;

    /// <summary>The arcs that lash out of it: as many as a large crackle has, or one for a drop or a skitter.</summary>
    private readonly List<BoltInDepth> _arcs = [];

    /// <summary>The way each arc lashes now, a unit long, and how far it reaches, in game pixels.</summary>
    private readonly List<(Vector3 Way, float Reach)> _arcWays = [];

    /// <summary>The sparks it throws all the while it shows.</summary>
    private readonly CpuParticles3D _spray;

    /// <summary>The shower of sparks a large crackle begins with.</summary>
    private readonly CpuParticles3D _burst;

    /// <summary>Its own generator, never the game's random number.</summary>
    private readonly RandomNumberGenerator _random = new();

    /// <summary>Its light in the room.</summary>
    private readonly PointLight2D _light = new() { Texture = LightPictures.Round, Height = 40, Enabled = false };

    /// <summary>Its light's strength, steadied with SOFT FLASHES, and its strongest as it was last shown, which it fades from.</summary>
    private readonly SteadyLight _steady = new();

    /// <summary>The strongest its light was let be as it was last shown, by which its fading is measured.</summary>
    private float _peak;

    /// <summary>The path of the picture it was last shown as; empty while it is hidden.</summary>
    private string _lastPicture = "";

    /// <summary>Whether the form it was last shown as is a large crackle's (<see cref="InDepthFormData.Large"/>); not while it is hidden.</summary>
    private bool _lastLarge;

    /// <summary>
    /// The colours its spray and its burst are tinted for, kept as they are tinted: read back from the sparks' ramp, they
    /// were a new array each update (#4326).
    /// </summary>
    private Color? _sprayTint, _burstTint;

    /// <summary>How long its arcs have held their ways, in seconds; long enough at first for new ones at once.</summary>
    private float _sinceArcs = ArcHolds;

    /// <summary>A spark of a kind, put into <paramref name="scene"/>, its light among <paramref name="lights"/>.</summary>
    /// <param name="scene">The 3D scene it lies in, drawn a unit to a game pixel.</param>
    /// <param name="lights">The node the lights of the effects in depth stand under.</param>
    /// <param name="kind">What the form it first shows is of.</param>
    public SparkInDepth(Node scene, Node lights, Kind kind)
    {
        _kind = kind;
        _random.Randomize();
        _knot = new BoltInDepth(scene, BoltInDepth.Discharge);
        int arcs = kind == Kind.Crackle ? LargeArcs : 1;
        for (int arc = 0; arc < arcs; arc++)
        {
            _arcs.Add(new BoltInDepth(scene, BoltInDepth.Discharge));
            _arcWays.Add((Vector3.Right, 0));
        }

        _spray = Sparks(kind == Kind.Crackle ? 28 : 18, kind == Kind.Crackle ? 0.55 : 0.4, oneShot: false);
        _burst = Sparks(46, 0.75, oneShot: true);
        scene.AddChild(_spray);
        scene.AddChild(_burst);
        AirLight.ShowIn(_light);
        lights.AddChild(_light);
    }

    /// <summary>
    /// Shows it about <paramref name="at"/> in the scene (<paramref name="global"/> in the room's world, for its light),
    /// in its picture's colour, as its picture <paramref name="picture"/> shows it now, a large crackle where its form is one's (<paramref name="largeForm"/>); its light given at the share every
    /// light is (<see cref="WorldLight.Given"/>, #4673) of the world's light <paramref name="world"/>, and with SOFT FLASHES
    /// moving once for update <paramref name="update"/> of the look clock, by a fifth of its strength at most.
    /// </summary>
    /// <param name="global">Its middle on the canvas, where its light stands.</param>
    /// <param name="at">The same place in the 3D scene.</param>
    /// <param name="picture">Its picture's path, by which it is known to have changed.</param>
    /// <param name="largeForm">Whether the form the step it shows names is a large crackle's (<see cref="InDepthFormData.Large"/>).</param>
    /// <param name="colour">The picture's most coloured colour.</param>
    /// <param name="delta">How long has passed since the frame before, in seconds.</param>
    /// <param name="world">The world's light, which says how lights are given and whether flashes are softened.</param>
    /// <param name="update">The number of the look clock's update.</param>
    public void Show(Vector2 global, Vector3 at, string picture, bool largeForm, Color colour, float delta, WorldLight world, long update)
    {
        float given = world.Given;
        if (_kind == Kind.Trail)
            return;
        bool large = _kind == Kind.Crackle && largeForm;
        bool changed = picture != _lastPicture;

        // A large crackle beginning bursts out a shower of sparks.
        if (changed && large && !_lastLarge)
        {
            Tint(_burst, ref _burstTint, colour);
            _burst.Position = at;
            _burst.Restart();
        }

        (_lastPicture, _lastLarge) = (picture, largeForm);

        // The knot where the electricity jumps, white-hot, flickering.
        float flicker = _random.RandfRange(0.7f, 1.15f);
        _knot.Show(at, at, 0, colour, flicker, (large ? 7 : _kind == Kind.Crackle ? 5 : 4.5f) * flicker, delta);

        // Its arcs lash out a new way every few updates, and whenever its picture changes.
        _sinceArcs += delta;
        int shownArcs = _kind == Kind.Crackle ? large ? LargeArcs : SmallArcs : 1;
        if (_sinceArcs >= ArcHolds || changed)
        {
            _sinceArcs = 0;
            float reach = _kind == Kind.Crackle ? large ? LargeReach : SmallReach : 5;
            for (int arc = 0; arc < _arcWays.Count; arc++)
            {
                float angle = _random.RandfRange(0, Mathf.Tau);
                _arcWays[arc] = (new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0), _random.RandfRange(reach * 0.45f, reach));
            }
        }

        for (int arc = 0; arc < _arcs.Count; arc++)
        {
            // Now and then an arc is out for an update, as electricity is.
            if (arc >= shownArcs || _random.Randf() < 0.15f)
            {
                _arcs[arc].Hide();
                continue;
            }

            (Vector3 way, float reach) = _arcWays[arc];
            _arcs[arc].Show(at, at + way * reach, large ? 1.1f : 0.85f, colour, _random.RandfRange(0.6f, 1f), 0, delta);
        }

        Tint(_spray, ref _sprayTint, colour);
        _spray.Position = at;
        _spray.Emitting = true;

        _light.Enabled = true;
        _light.GlobalPosition = global;
        _light.Color = colour;
        // With SOFT FLASHES its flicker that washes the walls is narrowed, and its jumps spread over several updates.
        _peak = (large ? 2.6f : 1.5f) * given;
        _light.Energy = _steady.Energy(world, update, (large ? 2.6f : 1.5f) * _random.RandfRange(0.3f, 1f) * given, _peak);
        _light.TextureScale = large ? 0.55f : 0.35f;
    }

    /// <summary>
    /// Shows nothing new: its arcs and knot go out and it throws no more sparks, those thrown burning out; its light goes out
    /// at once, or with SOFT FLASHES fades a fifth of its strength an update, once for update <paramref name="update"/> of
    /// the look clock, of the world's light <paramref name="world"/>.
    /// </summary>
    /// <param name="world">The world's light, which says whether flashes are softened.</param>
    /// <param name="update">The number of the look clock's update.</param>
    public void Hide(WorldLight world, long update)
    {
        _knot.Hide();
        foreach (BoltInDepth arc in _arcs)
            arc.Hide();
        _spray.Emitting = false;
        float left = _light.Enabled ? _steady.Energy(world, update, 0, _peak) : 0;
        if (left > 0)
            _light.Energy = left;
        else
        {
            _light.Enabled = false;
            _steady.Dark();
        }

        (_lastPicture, _lastLarge) = ("", false);
    }

    /// <summary>Takes it out of the scene.</summary>
    public void Free()
    {
        _knot.Free();
        foreach (BoltInDepth arc in _arcs)
            arc.Free();
        _spray.QueueFree();
        _burst.QueueFree();
        _light.QueueFree();
    }

    /// <summary>
    /// Sparks thrown out every way from where it lies, falling, each a short streak drawn along the way it flies, left
    /// where they were thrown as it moves on; so many in a life so long, all at once for a burst.
    /// </summary>
    /// <param name="amount">How many there are in one life.</param>
    /// <param name="lifetime">How long each lasts, in seconds.</param>
    /// <param name="oneShot">Whether they are thrown nearly all at once, faster, and then no more, as a burst is.</param>
    /// <returns>The sparks, none thrown yet and with no colours (<see cref="Tint"/>).</returns>
    private static CpuParticles3D Sparks(int amount, double lifetime, bool oneShot) => new()
    {
        Amount = amount, Lifetime = lifetime, OneShot = oneShot, Explosiveness = oneShot ? 0.92f : 0, Emitting = false,
        LocalCoords = false, Direction = Vector3.Up, Spread = 180, Gravity = new Vector3(0, -Gravity, 0),
        InitialVelocityMin = oneShot ? 30 : 12, InitialVelocityMax = oneShot ? 75 : 40, DampingMin = 30, DampingMax = 80,
        ScaleAmountMin = 0.7f, ScaleAmountMax = 1.3f, ParticleFlagAlignY = true,
        Mesh = new QuadMesh { Size = new Vector2(0.7f, 3.2f) },
        // Its colours are given as sRGB, as the Compatibility renderer takes them; Vulkan and Direct3D 12 would take them as linear, and draw them paler.
        MaterialOverride = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha, VertexColorUseAsAlbedo = true, VertexColorIsSrgb = true, CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            NoDepthTest = true,
        },
    };

    /// <summary>Its sparks' colours: white-hot as they leave, cooling through the spark's colour and out.</summary>
    /// <param name="sparks">The burst or the spray, whose sparks are given the colours.</param>
    /// <param name="tinted">The colour they are tinted for, null for none yet; left as the new one. The same again changes nothing.</param>
    /// <param name="colour">The spark's colour.</param>
    private static void Tint(CpuParticles3D sparks, ref Color? tinted, Color colour)
    {
        if (tinted is { } known && known.IsEqualApprox(colour))
            return;
        tinted = colour;
        Color hot = colour.Lightened(0.35f);
        sparks.ColorRamp = new Gradient
        {
            Offsets = [0, 0.25f, 1],
            Colors = [Colors.White, hot, colour.Darkened(0.5f) with { A = 0 }],
        };
    }
}
