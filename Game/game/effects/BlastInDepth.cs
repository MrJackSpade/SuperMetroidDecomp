using Engine.World.Effects;
using Engine.Content;
using Engine.Core;
using Godot;

namespace Game.Effects;

/// <summary>
/// One blast of Samus's weapons drawn as a designed 3D effect (the experiment of #3999), not a copy of its pictures:
/// what the pictures mean, built from an orb or a fireball with a shader of its own, a shockwave, particles and a light,
/// timed over the blast's whole life. The blasts:
/// <list type="bullet">
/// <item>An energy burst (each beam's, in the beam's colour, and a shot's spark on what it cannot hurt): a small bright orb
/// of the beam's energy that swells outward crackling with arcs, throwing sparks in a bright flash, the flash fading and
/// the orb thinning to a shell that dims away.</item>
/// <item>A missile's explosion: a white-hot fireball bursting out with yellow flame at its edge, breaking into flame and
/// purple smoke, its embers scattering and dying.</item>
/// <item>A super missile's: the same fire, bigger and longer, throwing off a white-hot shockwave that races outward and
/// cools to purple as it fades.</item>
/// <item>A bomb's: a green plasma charge flashing white, popping into a pulse of green energy with a dark heart, a fast
/// ring of green energy going out from it scattering sparkles.</item>
/// <item>An enemy's death is fire too: a small one's, and a small explosion's, the missile's fireball; an enemy's usual
/// death the fireball with its ring; one Samus's touch kills, a cluster of fireballs bursting apart into four that fly
/// outward, shrinking and cooling to smoke, throwing embers.</item>
/// <item>An eye door's spit bursting on the room is an energy burst in its blue; struck by a shot, the missile's fire.</item>
/// </list>
/// Which blast it is comes from its first picture, and from the timeline that shows it where two blasts share pictures; how far through its life, from how long it has burned against how
/// long the blast's pictures last. It lies in a scene drawn a unit to a game pixel (<see cref="ShotsInDepth"/>).
/// Presentation alone: nothing of play reads it.
/// </summary>
public sealed class BlastInDepth
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName SeedUniform = "seed";

    /// <summary>The uniform of how large a shockwave's ring is, in pixels, by which its roughness stays the same whatever its size.</summary>
    private static readonly StringName SizeUniform = "size";

    /// <summary>The kinds of blast.</summary>
    public enum Kind
    {
        /// <summary>A beam's burst, or a shot's spark on what it cannot hurt.</summary>
        Energy,

        /// <summary>A missile's explosion.</summary>
        Missile,

        /// <summary>A super missile's explosion.</summary>
        SuperMissile,

        /// <summary>A bomb's explosion.</summary>
        Bomb,

        /// <summary>A cluster of fireballs bursting apart into four that fly outward: an enemy killed by Samus's touch.</summary>
        Cluster,

        /// <summary>A puff of hot smoke a big death scatters: it rises, swells and cools from white-hot through yellow to nothing.</summary>
        Puff,
    }

    /// <summary>The shader code of the moving noise its three looks are made with.</summary>
    private const string Noise = EffectNoise.Code;

    /// <summary>
    /// An orb of energy: hot white at its heart and its colour about it while it is whole, going over to a bright rim
    /// as it thins to a shell; arcs crackling over it where a moving noise crosses its middle; a dark heart for a
    /// bomb's pulse.
    /// </summary>
    private static readonly Shader Orb = KeptShaders.Of("""
        shader_type spatial;
        render_mode unshaded, blend_add, depth_draw_never, cull_back;
        uniform vec3 colour : source_color;
        uniform float glow;
        uniform float shell;
        uniform float heart;
        uniform float crackle;
        uniform float seed;
        varying vec3 local;
        """ + Noise + """
        void vertex() {
            local = normalize(VERTEX);
            // Pushed in and out by moving noise: an amorphous outline, alive, as the Fune's fireball's is.
            VERTEX += NORMAL * churn(local * 2.4, seed) * 0.38;
        }
        void fragment() {
            float facing = clamp(dot(NORMAL, VIEW), 0.0, 1.0);
            float rim = pow(1.0 - facing, 1.5);
            vec3 hot = mix(colour, vec3(1.0), 0.8);
            vec3 whole = mix(colour * 1.25, hot, facing * facing) * (0.85 + 0.6 * facing);
            vec3 thin = colour * rim * 2.4;
            vec3 shown = mix(whole, thin, shell);
            shown *= 1.0 - heart * smoothstep(0.35, 0.95, facing);
            float n = noise(local * 3.2 + vec3(seed, seed * 0.7, game_time * 7.0));
            float arcs = smoothstep(0.1, 0.0, abs(n - 0.5)) * crackle;
            ALBEDO = (shown + hot * arcs * 1.6) * glow;
        }
        """);

    /// <summary>
    /// A fireball: turbulent flame, white-hot where it is hottest, through yellow and orange to red, cooling toward its
    /// edge and as it burns down, and going over to a dim purple smoke.
    /// </summary>
    private static readonly Shader Fire = KeptShaders.Of("""
        shader_type spatial;
        render_mode unshaded, blend_add, depth_draw_never, cull_back;
        uniform float heat;
        uniform float smoke;
        uniform float glow;
        uniform float seed;
        varying vec3 local;
        """ + Noise + """
        void vertex() {
            local = normalize(VERTEX);
            // Pushed in and out by moving noise: an amorphous outline, alive, as the Fune's fireball's is.
            VERTEX += NORMAL * churn(local * 2.4, seed) * 0.38;
        }
        void fragment() {
            float facing = clamp(dot(NORMAL, VIEW), 0.0, 1.0);
            float n = noise(local * 2.6 + vec3(seed, 0.0, game_time * 3.0)) * 0.6 + noise(local * 5.5 - vec3(0.0, game_time * 4.0, seed)) * 0.4;
            float t = clamp(heat * (0.45 + 0.75 * facing) + (n - 0.5) * 0.7, 0.0, 1.0);
            vec3 fire = t > 0.75 ? mix(vec3(1.0, 0.85, 0.3), vec3(1.0, 1.0, 0.92), (t - 0.75) / 0.25)
                : t > 0.45 ? mix(vec3(1.0, 0.45, 0.05), vec3(1.0, 0.85, 0.3), (t - 0.45) / 0.3)
                : t > 0.2 ? mix(vec3(0.55, 0.08, 0.04), vec3(1.0, 0.45, 0.05), (t - 0.2) / 0.25)
                : mix(vec3(0.0), vec3(0.55, 0.08, 0.04), t / 0.2);
            vec3 purple = vec3(0.35, 0.08, 0.45) * (0.4 + 0.6 * n) * pow(1.0 - facing, 0.6);
            ALBEDO = mix(fire, purple, smoke) * glow;
        }
        """);

    /// <summary>A shockwave's ring: brightest along its middle, its colour going from hot to cool over its life.</summary>
    private static readonly Shader Wave = KeptShaders.Of("""
        shader_type spatial;
        render_mode unshaded, blend_add, depth_draw_never, cull_disabled;
        uniform vec3 hot : source_color;
        uniform vec3 cool : source_color;
        uniform float cooled;
        uniform float glow;
        uniform float size = 1.0;
        """ + Noise + """
        void vertex() {
            // Not smooth about its outside: pushed in and out by the moving noise, as far as half a shot's full
            // roughness (1.5 pixels), the noise as fine as a shot's, whatever the ring's size.
            VERTEX += NORMAL * churn(VERTEX * size * 0.6, 2.3) * 1.5 / size;
        }
        void fragment() {
            float facing = clamp(abs(dot(NORMAL, VIEW)), 0.0, 1.0);
            ALBEDO = mix(hot, cool, cooled) * (0.35 + 0.65 * facing) * glow;
        }
        """);

    /// <summary>What lights a particle: its own colour, added on.</summary>
    /// <remarks>Its colours are given as sRGB, as the Compatibility renderer takes them; Vulkan and Direct3D 12 would take them as linear, and draw them paler.</remarks>
    private static readonly StandardMaterial3D Glowing = new()
    {
        ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, VertexColorUseAsAlbedo = true, VertexColorIsSrgb = true,
        BlendMode = BaseMaterial3D.BlendModeEnum.Add, Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
    };

    /// <summary>What holds all of it, standing where the blast does in the scene.</summary>
    private readonly Node3D _root = new() { Name = "Blast" };

    /// <summary>The orb or the fireball at its middle, scaled to its radius in pixels.</summary>
    private readonly MeshInstance3D _body = new();

    /// <summary>The shockwave's ring, facing the camera: a super missile's and a bomb's alone are shown.</summary>
    private readonly MeshInstance3D _wave = new() { Visible = false };

    /// <summary>The soft halo of an energy burst's flash.</summary>
    private readonly MeshInstance3D _halo = new() { Visible = false };

    /// <summary>The halo's look.</summary>
    private readonly ShaderMaterial _haloLook = new() { Shader = Orb };

    /// <summary>The look of the orb or the fireball.</summary>
    private readonly ShaderMaterial _bodyLook;

    /// <summary>The ring's look.</summary>
    private readonly ShaderMaterial _waveLook = new() { Shader = Wave };

    /// <summary>The sparks or embers thrown out as it begins; a puff's are made and never thrown.</summary>
    private readonly CpuParticles3D _sparks;

    /// <summary>The smoke a fire leaves; null for a blast that is not a missile's, a super missile's or a cluster.</summary>
    private readonly CpuParticles3D? _smoke;

    /// <summary>A cluster's four fireballs, each of its own flame.</summary>
    private readonly (MeshInstance3D Body, ShaderMaterial Look)[] _parts = [];

    /// <summary>Where in the noise its body and halo are taken from, by chance, so that no two blasts look alike.</summary>
    private readonly float _seed = GD.Randf() * 50;

    /// <summary>Which blast it is.</summary>
    public Kind Is { get; }

    /// <summary>Its colour, which it lights the room with.</summary>
    public Color Colour { get; }

    /// <summary>How long it burns, in seconds: as long as its pictures last.</summary>
    public float Seconds { get; }

    /// <summary>How long it has burned, in seconds.</summary>
    public float Age { get; private set; }

    /// <summary>How far across it reaches now, in game pixels: what its light reaches by.</summary>
    public float Reach { get; private set; }

    /// <summary>How strongly it lights the room now, from nothing to its brightest flash.</summary>
    public float Brightness { get; private set; }

    /// <summary>Makes a blast's parts and puts them in the scene; it throws out nothing until it is first shown.</summary>
    /// <param name="scene">The 3D scene it lies in, drawn a unit to a game pixel.</param>
    /// <param name="kind">Which blast it is.</param>
    /// <param name="colour">Its colour: what an orb, its sparks and its ring are drawn in, and the light it gives; fire has colours of its own.</param>
    /// <param name="seconds">How long it burns, in seconds.</param>
    private BlastInDepth(Node scene, Kind kind, Color colour, float seconds)
    {
        (Is, Colour, Seconds) = (kind, colour, seconds);
        _bodyLook = new ShaderMaterial { Shader = kind is Kind.Missile or Kind.SuperMissile or Kind.Cluster or Kind.Puff ? Fire : Orb };
        _bodyLook.SetShaderParameter(SeedUniform, _seed);
        _body.Mesh = new SphereMesh { Radius = 1, Height = 2, RadialSegments = 32, Rings = 16 };
        _body.MaterialOverride = _bodyLook;
        _root.AddChild(_body);

        // The flash: a soft halo about the orb, gone as the flash dies.
        _halo.Mesh = _body.Mesh;
        _halo.MaterialOverride = _haloLook;
        _haloLook.SetShaderParameter(SeedUniform, _seed);
        _root.AddChild(_halo);
        _wave.Mesh = new TorusMesh { InnerRadius = 0.86f, OuterRadius = 1, Rings = 48, RingSegments = 10 };
        // A torus is made lying flat, about its up; stood up, it faces the camera.
        _wave.Rotation = new Vector3(Mathf.Pi / 2, 0, 0);
        _wave.MaterialOverride = _waveLook;
        _root.AddChild(_wave);

        // Sparks (a burst, a bomb) or embers (a missile): thrown out in the flash, slowing, dying in their colour.
        bool fire = kind is Kind.Missile or Kind.SuperMissile or Kind.Cluster;
        _sparks = Particles(
            amount: kind switch { Kind.Energy => 20, Kind.Bomb => 22, Kind.Missile => 26, Kind.Cluster => 36, _ => 34 },
            life: seconds * 1.1f, speed: kind switch { Kind.Energy => 120f, Kind.Bomb => 140f, Kind.Missile => 80f, Kind.Cluster => 90f, _ => 100f },
            size: fire ? 1.5f : 1.3f,
            ramp: fire ? [new Color(1, 1, 0.85f), new Color(1, 0.6f, 0.1f), new Color(0.7f, 0.15f, 0.25f), new Color(0.3f, 0.05f, 0.3f, 0)]
                       : [new Color(1, 1, 1), Lighter(colour), colour, new Color(colour.R, colour.G, colour.B, 0)]);
        _root.AddChild(_sparks);

        // A missile's fire leaves smoke, a dim purple drifting out slowly.
        if (fire)
        {
            _smoke = Particles(amount: kind == Kind.SuperMissile ? 18 : 12, life: seconds * 1.3f, speed: 18f, size: 3.2f,
                ramp: [new Color(0.45f, 0.12f, 0.35f, 0), new Color(0.4f, 0.1f, 0.45f, 0.55f), new Color(0.2f, 0.05f, 0.3f, 0)]);
            _root.AddChild(_smoke);
        }

        // A cluster's four fireballs start as one burst and fly apart.
        if (kind == Kind.Cluster)
        {
            _parts = [.. Enumerable.Range(0, 4).Select(_ =>
            {
                var look = new ShaderMaterial { Shader = Fire };
                look.SetShaderParameter(SeedUniform, GD.Randf() * 50);
                var body = new MeshInstance3D { Mesh = _body.Mesh, MaterialOverride = look };
                _root.AddChild(body);
                return (body, look);
            })];
        }

        scene.AddChild(_root);
    }

    /// <summary>
    /// The blast a picture begins, its colour and how long its pictures last, or null for a picture that begins none.
    /// Her missile's burst shows a small explosion's pictures and her super missile's a big one's (#5528), and each burns as
    /// long as its own timeline shows them, by which it is known; so is the death of an enemy Samus's touch kills, shown in
    /// other effects' pictures (#5532). A picture with the pixels of one that begins a blast
    /// (<see cref="ContentLibrary.TwinsOf"/>: a boss's explosion cut from an enemy's death, a statue's orb bursting as a dud
    /// shot flashes) begins that blast, wherever it comes from.
    /// </summary>
    /// <param name="scene">The 3D scene the blast is to lie in.</param>
    /// <param name="picture">The picture's path in the assets tree.</param>
    /// <param name="timeline">The name of the timeline that shows it, as <see cref="Engine.Actors.Effect.LookName"/> gives an effect's and <see cref="Engine.Actors.Remains.LookName"/> an enemy's remains'; empty for a thing that has none.</param>
    /// <param name="colour">The colour the blast is to have.</param>
    /// <param name="content">The library that knows which pictures have the same pixels.</param>
    public static BlastInDepth? Begin(Node scene, string picture, string timeline, Color colour, ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (IsShownFlat(timeline))
            return null;
        foreach (string twin in content.TwinsOf(picture))
        {
            if (Begin(scene, twin, timeline, colour) is { } begun)
                return begun;
        }

        return null;
    }

    /// <summary>The names of the timelines of her missile's burst and her super missile's.</summary>
    private const string MissileBurst = "missile_burst", SuperMissileBurst = "super_missile_burst";

    /// <summary>
    /// The name of the timeline of the explosions of Mother Brain's rainbow beam: it shows the pictures of the burst of
    /// Samus's bomb, and is no blast.
    /// </summary>
    private const string RainbowBeamExplosion = "dust_mother_brain_rainbow_beam_explosion";

    /// <summary>The name of the timeline of the death of an enemy Samus's touch kills, a blast by that name alone: it shows other effects' pictures, together.</summary>
    private const string TouchDeath = "enemy_death_samus_contact";

    /// <summary>The blast a picture of a blast's own begins, by its name; null for a picture that begins none.</summary>
    /// <param name="scene">The 3D scene the blast is to lie in.</param>
    /// <param name="picture">The picture's path in the assets tree.</param>
    /// <param name="timeline">The name of the timeline that shows it; empty for a thing that has none.</param>
    /// <param name="colour">The colour the blast is to have.</param>
    private static BlastInDepth? Begin(Node scene, string picture, string timeline, Color colour)
    {
        string name = Path.GetFileNameWithoutExtension(picture);
        (Kind Kind, float Updates)? begun =
            // The death of an enemy Samus's touch kills: a cluster flying apart, whichever of its pictures it is first seen on.
            timeline == TouchDeath ? (Kind.Cluster, 33)
            : picture.StartsWith("effects/dud_shot/", StringComparison.Ordinal) ? (Kind.Energy, 24)
            // A small explosion, which a small enemy's death is too: a fireball. A big one, an enemy's usual death: a fireball
            // with its ring.
            // Her missile's burst is a small explosion on its spark, and a big one where it is first seen on a later picture.
            : picture.StartsWith("effects/small_explosion/", StringComparison.Ordinal)
                ? timeline != MissileBurst ? (Kind.Missile, 31) : name.EndsWith("_spark", StringComparison.Ordinal) ? (Kind.Missile, 18) : (Kind.SuperMissile, 30)
            : picture.StartsWith("effects/dust_big_explosion/", StringComparison.Ordinal) ? (Kind.SuperMissile, timeline == SuperMissileBurst ? 30 : 31)
            : name.StartsWith("beam_explosion_", StringComparison.Ordinal) ? (Kind.Energy, 18)
            : name.StartsWith("bomb_explosion_", StringComparison.Ordinal) ? (Kind.Bomb, 10)
            : picture.StartsWith("effects/smoke/", StringComparison.Ordinal) ? (Kind.Puff, 32)
            // An eye door's spit bursting on the room, a burst of its blue energy; struck by a shot, a cloud of fire.
            : picture.StartsWith("enemies/eye_door_spit/burst/", StringComparison.Ordinal) ? (Kind.Energy, 10)
            : picture.StartsWith("enemies/eye_door_spit/shot/", StringComparison.Ordinal) ? (Kind.Missile, 16)
            : null;
        return begun is { } found ? new BlastInDepth(scene, found.Kind, colour, found.Updates / 60f) : null;
    }

    /// <summary>
    /// Whether the timeline named <paramref name="timeline"/> shows a blast's pictures and is no blast: that of the explosions
    /// of Mother Brain's rainbow beam, drawn as the burst of Samus's bomb, whose pictures show as they are.
    /// </summary>
    /// <param name="timeline">The timeline's name, as <see cref="Engine.Actors.Effect.LookName"/> gives an effect's.</param>
    public static bool IsShownFlat(string timeline) => timeline == RainbowBeamExplosion;

    /// <summary>Whether a thing that shows <paramref name="picture"/> by the timeline named <paramref name="timeline"/> shows a blast.</summary>
    /// <param name="picture">The picture's path in the assets tree.</param>
    /// <param name="timeline">The timeline's name, as <see cref="Begin(Node, string, string, Color, ContentLibrary)"/> is given it; empty for a thing that has none.</param>
    /// <param name="content">The library that knows which pictures have the same pixels.</param>
    public static bool IsShownBy(string picture, string timeline, ContentLibrary content) =>
        timeline == TouchDeath || (!IsShownFlat(timeline) && IsBlast(picture, content));

    /// <summary>Whether a picture is one of a blast's, or has the pixels of one, wherever it comes from.</summary>
    /// <param name="picture">The picture's path in the assets tree.</param>
    /// <param name="content">The library that knows which pictures have the same pixels.</param>
    public static bool IsBlast(string picture, ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        Dictionary<string, bool> blasts = Blasts.For(content);
        if (!blasts.TryGetValue(picture, out bool blast))
            blasts[picture] = blast = content.TwinsOf(picture).Any(IsBlastPicture);
        return blast;
    }

    /// <summary>
    /// Which pictures are a blast's, as each is first asked of: asked of every shot and effect shown each frame, a
    /// picture's twins were read as a new list each time, for the collector to take up (#4326).
    /// </summary>
    private static readonly KeptOfLibrary<string, bool> Blasts = new();

    /// <summary>Whether a picture is one of a blast's own, by its name.</summary>
    /// <param name="picture">The picture's path in the assets tree.</param>
    private static bool IsBlastPicture(string picture) =>
        (picture.StartsWith("samus/shots/", StringComparison.Ordinal) && picture.Contains("_explosion_", StringComparison.Ordinal))
        || picture.StartsWith("effects/dud_shot/", StringComparison.Ordinal)
        || picture.StartsWith("effects/dust_big_explosion/", StringComparison.Ordinal)
        || picture.StartsWith("effects/small_explosion/", StringComparison.Ordinal)
        || picture.StartsWith("effects/smoke/", StringComparison.Ordinal)
        || picture.StartsWith("enemies/eye_door_spit/burst/", StringComparison.Ordinal)
        || picture.StartsWith("enemies/eye_door_spit/shot/", StringComparison.Ordinal);

    /// <summary>Moves it on by <paramref name="delta"/> seconds, standing at <paramref name="at"/> in the scene.</summary>
    /// <param name="at">Where its middle is in the scene.</param>
    /// <param name="delta">How long has passed since it was last shown, in seconds.</param>
    public void Show(Vector3 at, float delta)
    {
        // The sparks and the smoke are thrown out once, as it begins; a puff of smoke throws none.
        if (Age == 0)
        {
            _sparks.Emitting = Is != Kind.Puff;
            if (_smoke is not null)
                _smoke.Emitting = true;
        }
        Age += delta;
        _root.Position = at;
        float life = Mathf.Clamp(Age / Seconds, 0, 1);
        switch (Is)
        {
            case Kind.Energy:
                ShowEnergy(life);
                break;
            case Kind.Missile:
                ShowFire(life, most: 11, wave: false);
                break;
            case Kind.SuperMissile:
                ShowFire(life, most: 13, wave: true);
                break;
            case Kind.Bomb:
                ShowBomb(life);
                break;
            case Kind.Cluster:
                ShowCluster(life);
                break;
            case Kind.Puff:
                ShowPuff(life);
                break;
        }
    }

    /// <summary>Takes it out of the scene.</summary>
    public void Free() => _root.QueueFree();

    /// <summary>
    /// One blast of every kind, made in <paramref name="scene"/> and shown far out of its camera's sight, to be drawn
    /// once and freed: the first blast of a kind made its shaders and meshes ready on the update it burst, and a bomb's
    /// first blast took three updates' time (the owner's, 2026-12-01: a bomb's blast lagged heavily).
    /// </summary>
    /// <param name="scene">The 3D scene they are made in.</param>
    /// <returns>The blasts, for the caller to show and free.</returns>
    public static List<BlastInDepth> WarmUp(Node scene)
    {
        var made = new List<BlastInDepth>();
        foreach (Kind kind in Enum.GetValues<Kind>())
        {
            var blast = new BlastInDepth(scene, kind, Colors.White, 1f);

            made.Add(blast);
        }

        return made;
    }

    /// <summary>The orb swells fast, flashes, crackles, then thins to a shell that dims away.</summary>
    /// <param name="life">How far through its life it is, 0 to 1.</param>
    private void ShowEnergy(float life)
    {
        float radius = Mathf.Lerp(1.2f, 7.5f, 1 - Mathf.Pow(1 - life, 3));
        float glow = life < 0.25f ? 1.8f : Mathf.Lerp(1.8f, 0, Mathf.Pow((life - 0.25f) / 0.75f, 1.6f));
        _body.Scale = Vector3.One * radius;
        Set(_bodyLook, ("colour", Colour), ("glow", glow), ("shell", Mathf.SmoothStep(0.5f, 0.9f, life)), ("heart", 0f), ("crackle", 1 - life * 0.3f));
        float flash = Mathf.Clamp(1 - life / 0.35f, 0, 1);
        _halo.Visible = flash > 0;
        _halo.Scale = Vector3.One * radius * 1.7f;
        Set(_haloLook, ("colour", Colour), ("glow", 0.9f * flash), ("shell", 1f), ("heart", 0f), ("crackle", 0f));
        (Reach, Brightness) = (radius * (1 + flash * 0.7f), Math.Min(glow / 1.6f + flash * 0.4f, 1.3f));
    }

    /// <summary>The puff rises, swelling, white-hot at first and cooling through yellow and brown to nothing.</summary>
    /// <param name="life">How far through its life it is, 0 to 1.</param>
    private void ShowPuff(float life)
    {
        float radius = Mathf.Lerp(2.5f, 6f, 1 - Mathf.Pow(1 - life, 2));
        float heat = Mathf.Lerp(0.95f, 0.08f, life);
        float glow = life < 0.6f ? 1f : Mathf.Lerp(1f, 0, (life - 0.6f) / 0.4f);
        _body.Scale = Vector3.One * radius;
        // It rises as it burns: up the screen, as the cartridge's puff rises.
        _body.Position = new Vector3(0, Mathf.Lerp(0, 9, life), 0);
        Set(_bodyLook, ("heat", heat), ("smoke", 0f), ("glow", glow));
        (Reach, Brightness) = (radius, Mathf.Clamp(heat * glow * 0.45f, 0, 0.6f));
    }

    /// <summary>The fireball bursts out white-hot, flares, cools through flame to purple smoke; a super missile's throws a shockwave.</summary>
    /// <param name="life">How far through its life it is, 0 to 1.</param>
    /// <param name="most">The radius the fireball grows to, in pixels.</param>
    /// <param name="wave">Whether it throws a shockwave, and so burns out sooner.</param>
    private void ShowFire(float life, float most, bool wave)
    {
        float radius = Mathf.Lerp(2f, most, 1 - Mathf.Pow(1 - Mathf.Min(life * 1.4f, 1), 2.5f));
        float heat = Mathf.Lerp(1.1f, 0.05f, life);
        float smoke = Mathf.SmoothStep(0.45f, 0.95f, life);
        float burnsOut = wave ? 0.6f : 0.85f;
        float glow = life < burnsOut ? 1.25f : Mathf.Lerp(1.25f, 0, Mathf.Min((life - burnsOut) / (1 - burnsOut) * (wave ? 1.6f : 1), 1));
        _body.Scale = Vector3.One * radius;
        Set(_bodyLook, ("heat", heat), ("smoke", smoke), ("glow", glow));
        float reach = radius;
        if (wave)
        {
            // The shockwave leaves the fireball once it has flared and races out, thinning, cooling white to purple.
            float out_ = Mathf.Clamp((life - 0.45f) / 0.55f, 0, 1);
            _wave.Visible = out_ > 0;
            float ring = Mathf.Lerp(11, 23, 1 - Mathf.Pow(1 - out_, 2));
            _wave.Scale = Vector3.One * ring;
            _waveLook.SetShaderParameter(SizeUniform, ring);
            ((TorusMesh)_wave.Mesh).InnerRadius = 1 - Mathf.Lerp(0.32f, 0.08f, out_);
            Set(_waveLook, ("hot", new Color(1, 1, 0.9f)), ("cool", new Color(0.55f, 0.1f, 0.6f)), ("cooled", out_), ("glow", 1.3f * (1 - out_ * out_)));
            reach = Math.Max(reach, ring);
        }

        (Reach, Brightness) = (reach, Mathf.Clamp(heat * glow, 0, 1.2f));
    }

    /// <summary>The charge flashes white, pops into a green pulse with a dark heart, and sends its ring out fast with sparkles.</summary>
    /// <param name="life">How far through its life it is, 0 to 1.</param>
    private void ShowBomb(float life)
    {
        float radius = Mathf.Lerp(2.5f, 8.5f, 1 - Mathf.Pow(1 - Mathf.Min(life / 0.75f, 1), 2));
        float pulse = life < 0.7f ? Mathf.Lerp(1.8f, 1.1f, life / 0.7f) : Mathf.Lerp(1.1f, 0, (life - 0.7f) / 0.15f);
        _body.Visible = pulse > 0;
        _body.Scale = Vector3.One * radius;
        Set(_bodyLook, ("colour", Colour), ("glow", Math.Max(pulse, 0)), ("shell", Mathf.SmoothStep(0.55f, 0.8f, life)),
            ("heart", Mathf.SmoothStep(0.3f, 0.5f, life) * 0.9f), ("crackle", 0.5f));
        float out_ = Mathf.Clamp((life - 0.65f) / 0.35f, 0, 1);
        _wave.Visible = out_ > 0;
        float ring = Mathf.Lerp(8, 16, 1 - Mathf.Pow(1 - out_, 2));
        _wave.Scale = Vector3.One * ring;
        ((TorusMesh)_wave.Mesh).InnerRadius = 1 - Mathf.Lerp(0.25f, 0.1f, out_);
        Set(_waveLook, ("hot", Lighter(Colour)), ("cool", Colour), ("cooled", out_), ("glow", 1.5f * (1 - out_ * 0.7f)));
        (Reach, Brightness) = (Math.Max(radius, ring), Mathf.Lerp(1.3f, 0.2f, life));
    }

    /// <summary>
    /// The cluster bursts as one white-hot fireball, then flings four small fireballs out on the diagonals, far, arcing
    /// down as they fall, shrinking and cooling to embers and then to ash.
    /// </summary>
    /// <param name="life">How far through its life it is, 0 to 1.</param>
    private void ShowCluster(float life)
    {
        // The one fireball, before it bursts apart.
        float burst = Mathf.Clamp(1 - life / 0.18f, 0, 1);
        _body.Visible = burst > 0;
        _body.Scale = Vector3.One * Mathf.Lerp(4, 8, Mathf.Min(life / 0.12f, 1));
        Set(_bodyLook, ("heat", 1.1f), ("smoke", 0f), ("glow", 1.3f * burst));

        float flung = Mathf.Clamp((life - 0.1f) / 0.9f, 0, 1);
        float out_ = (1 - Mathf.Pow(1 - flung, 2)) * 24;
        float fall = flung * flung * 12;
        float radius = Mathf.Lerp(4.5f, 0.8f, Mathf.Pow(flung, 0.6f));
        float heat = Mathf.Lerp(1.05f, 0.15f, flung);
        float glow = flung < 0.85f ? 1.25f : Mathf.Lerp(1.25f, 0, (flung - 0.85f) / 0.15f);
        for (int i = 0; i < _parts.Length; i++)
        {
            float angle = Mathf.Pi / 4 + i * Mathf.Pi / 2;
            _parts[i].Body.Visible = flung > 0;
            _parts[i].Body.Position = new Vector3(Mathf.Cos(angle) * out_, Mathf.Sin(angle) * out_ * 0.7f - fall, 0);
            _parts[i].Body.Scale = Vector3.One * radius;
            Set(_parts[i].Look, ("heat", heat), ("smoke", Mathf.SmoothStep(0.55f, 0.95f, flung)), ("glow", glow));
        }

        (Reach, Brightness) = (Math.Max(out_ + radius, 8 * burst), Mathf.Clamp(Math.Max(heat * glow * 0.8f, 1.3f * burst), 0, 1.3f));
    }

    /// <summary>Gives a look several of its uniforms at once.</summary>
    /// <param name="look">The material of the one part of the blast that is changed.</param>
    /// <param name="values">Each uniform's name in the shader, and what it is to be.</param>
    private static void Set(ShaderMaterial look, params (string Name, Variant Value)[] values)
    {
        foreach ((string name, Variant value) in values)
            look.SetShaderParameter(name, value);
    }

    /// <summary>A colour taken rather more than half of the way to white.</summary>
    /// <param name="colour">The blast's own colour, which the hottest of it is a paler shade of.</param>
    private static Color Lighter(Color colour) => colour.Lerp(Colors.White, 0.55f);

    /// <summary>Particles thrown out flat across the screen in a single burst, slowing as they go, dying through their colours.</summary>
    /// <param name="amount">How many are thrown.</param>
    /// <param name="life">How long each lasts, in seconds.</param>
    /// <param name="speed">How fast the fastest is thrown, in pixels a second; the slowest is half as fast.</param>
    /// <param name="size">How far across one is, in pixels, before each is made a little smaller or larger by chance.</param>
    /// <param name="ramp">The colours each goes through over its life, evenly spaced, two or more of them.</param>
    /// <returns>The particles, not yet thrown.</returns>
    private static CpuParticles3D Particles(int amount, float life, float speed, float size, Color[] ramp)
    {
        var gradient = new Gradient();
        gradient.RemovePoint(1);
        gradient.SetColor(0, ramp[0]);
        for (int i = 1; i < ramp.Length; i++)
            gradient.AddPoint((float)i / (ramp.Length - 1), ramp[i]);
        var mesh = new SphereMesh { Radius = size / 2, Height = size, RadialSegments = 8, Rings = 4, Material = Glowing };
        // Spread flat (Flatness keeps them in the particles' own X/Z plane), stood up so that plane faces the camera.
        return new CpuParticles3D
        {
            Amount = amount, Lifetime = life, OneShot = true, Explosiveness = 1, Emitting = false, LocalCoords = true,
            Mesh = mesh, Direction = Vector3.Right, Spread = 180, Flatness = 1, Gravity = Vector3.Zero,
            InitialVelocityMin = speed * 0.5f, InitialVelocityMax = speed, DampingMin = speed * 0.9f, DampingMax = speed * 1.5f,
            ScaleAmountMin = 0.7f, ScaleAmountMax = 1.3f, ColorRamp = gradient, Rotation = new Vector3(Mathf.Pi / 2, 0, 0),
        };
    }
}
