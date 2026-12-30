using Engine.World.Effects;
using Engine.Content;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// What an enemy spits, drawn in flight as a designed 3D effect (#3999), built from what its pictures
/// mean and not from their pixels. The Fune's fireball is, in the owner's words, an example of a perfect "reimagining"
/// (2026-11-30): a sprite's meaning, a ball of blue fire spat across the room, designed anew in three dimensions, not a
/// copy of its pixels; the way every effect of the experiment is to be made.
/// <list type="bullet">
/// <item>A Fune's or a Namihe's fireball: a white-hot core of blue fire in a blue shell, a tail of blue flame streaming
/// behind it the way it flies, licking and flickering (a flame shader of its own), a soft glow about it.</item>
/// <item>An eye door's spit as it forms and flies: a ring of blue energy that tightens and fills into a ball, as its
/// pictures go (a faint ring, a ring, a ring with a core, the whole ball), the ball white at its heart in a blue shell,
/// pulsing, a soft glow about it.</item>
/// <item>Ridley's fireball: the Fune's fireball's make in Ridley's fire, its tail streaming behind it the way it flies,
/// whichever way that is.</item>
/// <item>A flame of Phantoon's: the same make in his ghostly blue, burning upward as a flame stands, as large as its
/// picture is tall, so it kindles, falls and gutters out as its pictures do; it looks out of its head as the cartridge's
/// flames do, an iris of its deep blue and a white pupil (#4511).</item>
/// <item>A shot of Draygon's wall cannons: an orb of green energy, its heart white, as large as its picture, pulsing, a
/// soft glow about it; and the sparks drawing in as it gathers, motes of light where its picture's sparks lie.</item>
/// <item>A rinka: a ring of fire turning slowly, glowing in the colours its picture pulses through.</item>
/// <item>The energy an enemy leaves to be picked up: an orb of its magenta energy, white at its heart, that swells and
/// throws off a ring of light as its pictures pulse (bright, ringed, dark, scattered), as large as its pictures; where it
/// lies, when it blinks out and how it is picked up stay the pickup's own.</item>
/// <item>Mother Brain's blue ring (#4427): a thin hoop of cyan energy, white-hot along its middle, its edge boiling, as
/// large as its picture as it forms and spreads, tilting as it flies and shimmering, nothing in its middle; it lights the
/// room about it in its cyan, more widely as it grows.</item>
/// <item>The beam from Mother Brain's hand (#4428): a fire of its own, redder and fiercer than any other, each piece a
/// ball of boiling red fire about a white-yellow heart, flames licking up from it, as large and as hot as its picture
/// (small and red as it is laid, white as it flares); it lights the room about it in its red.</item>
/// </list>
/// Its colours are its picture's (its brightest, its most coloured and its darkest). Each lights the room about it in its
/// colour, flickering, the eye door's spit more brightly as it fills. Its burst, and the cloud of fire a shot leaves of
/// the eye door's spit, are blasts (<see cref="BlastInDepth"/>). It lies in a scene drawn a unit to a game pixel
/// (<see cref="ShotsInDepth"/>). Presentation alone: nothing of play reads it.
/// </summary>
public sealed partial class SpitInDepth
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName ColourUniform = "colour";

    /// <summary>The uniform of a flame's colour at its coolest.</summary>
    private static readonly StringName DeepUniform = "deep";

    /// <summary>The uniform of where in the noise a rough glow's roughness is taken from.</summary>
    private static readonly StringName DriftUniform = "drift";

    /// <summary>The uniform of a flame's colour at its hottest.</summary>
    private static readonly StringName HotUniform = "hot";

    /// <summary>The uniform of a flame's colour between the two.</summary>
    private static readonly StringName MidUniform = "mid";

    /// <summary>The uniform of how rough a rough glow is, in game pixels.</summary>
    private static readonly StringName RoughPxUniform = "rough_px";

    /// <summary>The uniform of where in the noise a flame's flickering is taken from.</summary>
    private static readonly StringName SeedUniform = "seed";

    /// <summary>What is spat.</summary>
    public enum Kind
    {
        /// <summary>A Fune's or a Namihe's fireball.</summary>
        Fireball,

        /// <summary>An eye door's spit as it forms and flies.</summary>
        EnergyBall,

        /// <summary>Ridley's fireball, flying any way.</summary>
        Blaze,

        /// <summary>A flame of Phantoon's, burning upward.</summary>
        Flame,

        /// <summary>A shot of Draygon's wall cannons, and the sparks it gathers.</summary>
        Orb,

        /// <summary>A rinka's ring of fire.</summary>
        Ring,

        /// <summary>The energy an enemy leaves to be picked up.</summary>
        Energy,

        /// <summary>Mother Brain's blue ring.</summary>
        BlueRing,

        /// <summary>A piece of the beam from Mother Brain's hand.</summary>
        HandFire,
    }

    /// <summary>What a form is the spit of, if it is one's in flight (<see cref="InDepthFormData.Spit"/>).</summary>
    /// <param name="form">What the data says of the form a thing shows; none for a thing that shows no form.</param>
    public static Kind? Of(InDepthFormData? form) => form?.Spit is { } kind ? KindNamed(kind) : null;

    /// <summary>The spit the data names <paramref name="name"/>; a name that is no spit's throws.</summary>
    /// <param name="name">The spit's name, as <see cref="InDepthFormData.Spit"/> says it.</param>
    private static Kind KindNamed(string name) => name switch
    {
        "fireball" => Kind.Fireball,
        "energy_ball" => Kind.EnergyBall,
        "blaze" => Kind.Blaze,
        "flame" => Kind.Flame,
        "orb" => Kind.Orb,
        "ring" => Kind.Ring,
        "energy" => Kind.Energy,
        "blue_ring" => Kind.BlueRing,
        "hand_fire" => Kind.HandFire,
        _ => throw new InvalidOperationException($"The effects in depth are told of a spit of no kind there is: \"{name}\"."),
    };

    /// <summary>How long the fireball's tail of flame is, and how tall, in game pixels; how far along it its round head's middle lies.</summary>
    private const float FlameLength = 26, FlameHeight = 13, FlameHead = 0.22f * FlameLength;

    /// <summary>
    /// How much of their own colours its pieces show: the scene is brightened as it is laid over the room (the world's dark
    /// undone), and at full strength they would wash out to one flat colour.
    /// </summary>
    private const float CoreShows = 0.5f, ShellShows = 0.25f, HaloShows = 0.3f;

    /// <summary>How much of its deep colour the iris of a flame of Phantoon's shows: dark against the flame's bright head.</summary>
    private const float IrisShows = 0.6f;

    /// <summary>What is spat, which it was made as and stays.</summary>
    private readonly Kind _kind;

    /// <summary>What the effects in depth are told of what is spat: what it is at each stage.</summary>
    private readonly InDepthSpitsData _told;

    /// <summary>What holds all of its pieces, standing where it does in the scene.</summary>
    private readonly Node3D _root = new() { Name = "Spit" };

    /// <summary>The ball at its heart.</summary>
    private readonly MeshInstance3D _core = Solid();

    /// <summary>The see-through shell about its heart.</summary>
    private readonly MeshInstance3D _shell = Glowing();

    /// <summary>Its ring, facing the camera: a rinka, Mother Brain's, the eye door's spit's, or the one energy throws off.</summary>
    private readonly MeshInstance3D _ring = Glowing();

    /// <summary>The white-hot line along the middle of Mother Brain's blue ring.</summary>
    private readonly MeshInstance3D _glint = Glowing();

    /// <summary>The soft round glow behind it.</summary>
    private readonly MeshInstance3D _halo = Halo();

    /// <summary>
    /// The eye of a flame of Phantoon's, as the cartridge's flames have one (#4511): its iris, a ball of the flame's deep
    /// colour at the middle of its head, and its pupil, a smaller white ball high on the iris toward the left, where the
    /// cartridge's glint is. Shown for its flames alone.
    /// </summary>
    private readonly MeshInstance3D _iris = Solid(), _pupil = Solid();

    /// <summary>The tail of flame: a fireball's, a flame's or the hand's fire's.</summary>
    private readonly MeshInstance3D _flame;

    /// <summary>What the flame is drawn with.</summary>
    private readonly ShaderMaterial _flameLook = new() { Shader = EffectNoise.Flame };

    /// <summary>Its own generator, never the game's random number.</summary>
    private readonly RandomNumberGenerator _random = new();

    /// <summary>How long it has been shown, in seconds, which its pulsing and turning go by.</summary>
    private float _age;

    /// <summary>Its light in the room.</summary>
    private readonly PointLight2D _light = new()
    {
        Texture = LightPictures.Round, Height = 40, ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5,
        ShadowItemCullMask = 1 | BlocksLight.Mask,
    };

    /// <summary>Its light's strength and colour, steadied with SOFT FLASHES.</summary>
    private readonly SteadyLight _steady = new();

    /// <summary>The strongest its light has wanted to be, by which its steadying is measured.</summary>
    private float _peak;

    /// <summary>A spit of a kind, put into <paramref name="scene"/>, its light among <paramref name="lights"/>.</summary>
    /// <param name="scene">The 3D scene it lies in, drawn a unit to a game pixel.</param>
    /// <param name="lights">The node the lights of the effects in depth stand under.</param>
    /// <param name="kind">What is spat.</param>
    /// <param name="told">What the effects in depth are told of what is spat (<see cref="InDepthData.Spits"/>).</param>
    public SpitInDepth(Node scene, Node lights, Kind kind, InDepthSpitsData told)
    {
        ArgumentNullException.ThrowIfNull(told);
        _kind = kind;
        _told = told;
        _random.Randomize();
        if (kind == Kind.EnergyBall)
        {
            // The eye door's spit is not smooth about its outside: its ring at half a shot's full roughness, its orb in
            // full (the owner's, 2026-11-30). The Fune's fireball is left as the owner took it, untouched.
            _core.MaterialOverride = Rough(OrbRough);
            _shell.MaterialOverride = Rough(OrbRough);
            _ring.MaterialOverride = Rough(RingRough);
        }
        else if (kind == Kind.BlueRing)
        {
            _ring.MaterialOverride = Rough(RingRough);
        }
        else if (kind == Kind.HandFire)
        {
            // The hand's fire boils all over, its heart less than its shell.
            _core.MaterialOverride = Rough(HandFireHeartRough);
            _shell.MaterialOverride = Rough(TurretRough);
        }
        else if (kind == Kind.Orb)
        {
            // A cannon's orb boils over all its outside, its heart too (the owner's, 2026-12-01: a smooth ball had not
            // nearly enough to it).
            _core.MaterialOverride = Rough(TurretRough);
            _shell.MaterialOverride = Rough(TurretRough);
        }
        _flame = new MeshInstance3D { Mesh = new QuadMesh { Size = new Vector2(FlameLength, FlameHeight) }, MaterialOverride = _flameLook, Visible = kind is Kind.Fireball or Kind.Blaze or Kind.Flame or Kind.HandFire };
        _flameLook.SetShaderParameter(SeedUniform, _random.RandfRange(0, 100));
        // A rinka's ring is thicker than the eye door's (the owner's, 2026-12-01); Mother Brain's is a thin hoop.
        _ring.Mesh = kind switch
        {
            Kind.Ring => new TorusMesh { InnerRadius = 3.3f, OuterRadius = 6.1f, Rings = 32, RingSegments = 12 },
            Kind.BlueRing => new TorusMesh { InnerRadius = 4.7f, OuterRadius = 5.6f, Rings = 48, RingSegments = 10 },
            _ => new TorusMesh { InnerRadius = 4, OuterRadius = 5.6f, Rings = 32, RingSegments = 12 },
        };
        _glint.Mesh = new TorusMesh { InnerRadius = 5.05f, OuterRadius = 5.25f, Rings = 48, RingSegments = 6 };
        _glint.Visible = false;
        // A torus lies flat; stood up, it faces the camera.
        _ring.Rotation = new Vector3(Mathf.Pi / 2, 0, 0);
        _ring.AddChild(_glint);
        _root.AddChild(_halo);
        _root.AddChild(_flame);
        _root.AddChild(_ring);
        _root.AddChild(_shell);
        _root.AddChild(_core);
        (_iris.Visible, _pupil.Visible) = (false, false);
        _root.AddChild(_iris);
        _root.AddChild(_pupil);
        scene.AddChild(_root);
        AirLight.ShowIn(_light);
        lights.AddChild(_light);
    }

    /// <summary>Shows nothing; its light comes back from the dark.</summary>
    public void Hide()
    {
        _root.Visible = false;
        _light.Enabled = false;
        _steady.Dark();
    }

    /// <summary>
    /// Shows it at <paramref name="middle"/> (<paramref name="at"/> in the scene) as the form <paramref name="form"/>
    /// and its picture <paramref name="shown"/> have it, its colours as <paramref name="shownAs"/>
    /// shows them now (a frozen enemy's, or one flashing from a hit), <paramref name="delta"/> seconds on, flying
    /// the way <paramref name="going"/> points in the room (none while it stands); its light given at <paramref
    /// name="given"/> of its strength, the share every light is (<see cref="Engine.World.WorldLight.Given"/>, #4673), and
    /// with SOFT FLASHES its strength and colour moving once for update <paramref name="update"/> of the look clock, by a
    /// fifth at most (<see cref="SteadyLight"/>).
    /// </summary>
    /// <param name="middle">Its picture's middle on the canvas, where its light stands.</param>
    /// <param name="at">The same place in the 3D scene.</param>
    /// <param name="form">What the data says of the form the step it shows names: which stage of it is shown, and which way it flies.</param>
    /// <param name="shown">The picture itself, which its size and colours are taken from.</param>
    /// <param name="shownAs">What takes a colour of the picture to the one it is shown as now.</param>
    /// <param name="delta">How long has passed since the frame before, in seconds.</param>
    /// <param name="going">How far it has moved since then, in the room's pixels; its way alone is used.</param>
    /// <param name="given">The share of its strength its light is given.</param>
    /// <param name="world">The world's light, which says whether flashes are softened.</param>
    /// <param name="update">The number of the look clock's update.</param>
    public void Show(Vector2 middle, Vector3 at, InDepthFormData form, Texture2D shown, Func<Color, Color> shownAs, float delta, Vector2 going, float given, WorldLight world, long update)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentNullException.ThrowIfNull(shownAs);
        ArgumentNullException.ThrowIfNull(world);
        _age += delta;
        Colours pictured = _kind == Kind.HandFire ? HandFireColours : ColoursOf(shown);
        Colours colours = _kind == Kind.HandFire ? pictured : new Colours(shownAs(pictured.Hot), shownAs(pictured.Mid), shownAs(pictured.Deep));
        float flicker = _random.RandfRange(0.85f, 1.15f);
        _root.Visible = true;
        _root.Position = at;
        float light = _kind switch
        {
            Kind.Fireball => ShowFireball(colours, flicker, new Vector2(form.Left == true ? -1 : 1, 0), 1, FireballShape),
            Kind.EnergyBall => ShowEnergyBall(form, colours),
            // Ridley's fireball flies any way; standing, its tail hangs behind it as it last flew.
            Kind.Blaze => ShowFireball(colours, flicker, going == Vector2.Zero ? _lastGoing : _lastGoing = going.Normalized(), 1, FireballShape),
            // A flame burns upward: its round head below, its tip above, as large as its picture is tall.
            Kind.Flame => ShowFireball(colours, flicker, Vector2.Down, Math.Clamp(ExtentOf(shown).Y / FlameStands, 0.2f, 1.4f), FlameShape),
            Kind.Orb => ShowOrb(form, shown, colours, flicker),
            Kind.Ring => ShowRing(shown, colours, recoloured: colours != pictured, flicker),
            Kind.BlueRing => ShowBlueRing(shown, colours, flicker),
            Kind.HandFire => ShowHandFire(form, shown, colours, flicker),
            _ => ShowEnergy(form, shown, colours),
        };
        _light.Enabled = true;
        _light.GlobalPosition = middle;
        _light.Color = _steady.Colour(world, update, colours.Mid);
        // With SOFT FLASHES its flicker is narrowed, and its jumps from stage to stage spread over several updates.
        _peak = Math.Max(_peak, 2.0f * light * 1.15f * given);
        _light.Energy = _steady.Energy(world, update, 2.0f * light * flicker * given, _peak);
        // A cannon's orb lights the chamber about it far and wide; Mother Brain's ring more widely as it grows; a spit,
        // the room just about it.
        _light.TextureScale = _kind switch
        {
            Kind.Orb => 1.2f,
            Kind.BlueRing => 0.2f + ExtentOf(shown).X / 60f,
            _ => 0.3f,
        };
    }

    /// <summary>Takes it out of the scene and the room.</summary>
    public void Free()
    {
        _root.QueueFree();
        _light.QueueFree();
    }

    /// <summary>The way it last flew, for one that stands: its tail hangs behind it as it was.</summary>
    private Vector2 _lastGoing = Vector2.Right;

    /// <summary>How tall a flame of Phantoon's stands at its full size, in game pixels: its picture burning brightest, 16 by 32.</summary>
    private const float FlameStands = 32;
}
