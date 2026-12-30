using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// What the modern menus stand over, drawn whole by a shader: Zebes and its
/// stars, in the colours the cartridge paints them. Each menu along the top looks at it from its own side. It moves by the session's look clock
/// (<see cref="GameSession.PlayedUpdates"/>), slowly, so it goes on unbroken from one menu to
/// the next, each laying its own; it holds still where the player asked for less motion.
/// </summary>
internal sealed partial class ModernScene : ScreenCover, ITakes<MenusCarried>
{
    /// <summary>What the session's menus leave one another, handed as this is made: how the scene was last seen among it.</summary>
    private MenusCarried _carried = null!;

    /// <inheritdoc/>
    void ITakes<MenusCarried>.Take(MenusCarried service) => _carried = service;

    private readonly ShaderMaterial _drawn;

    /// <summary>The session whose look clock it moves by.</summary>
    private readonly GameSession _session;

    /// <summary>The look clock's update it last moved on (<see cref="GameSession.PlayedUpdates"/>): as it was made, before it first has.</summary>
    private long _movedOn;

    /// <summary>How many updates of the look clock a scene not shown stays as it was last seen, for the menu that follows to go on from: 400 ms of them.</summary>
    private const int SeenForUpdates = 24;
    private Vector2 _shown;
    private float _risen;
    private bool _waited;
    private readonly bool _still = false;

    /// <summary>
    /// How Zebes is looked at: where it stands, in from the right edge and down, and how large, in ninetieths of the
    /// display's height; where its sun is; and how far it leans.
    /// </summary>
    internal readonly record struct View(Vector3 Place, Vector3 Sun, float Lean)
    {
        public View Toward(View to, float share) => new(Place.Lerp(to.Place, share), Sun.Lerp(to.Sun, share), Mathf.Lerp(Lean, to.Lean, share));

        /// <summary>The one <paramref name="data"/> gives.</summary>
        public static View Of(ModernSceneViewData data) => new(new((float)data.Place[0], (float)data.Place[1], (float)data.Place[2]),
            new((float)data.Sun[0], (float)data.Sun[1], (float)data.Sun[2]), (float)data.Lean);
    }

    /// <summary>
    /// From each menu along the top: the saved games stand by their map with it out of sight past the display's right
    /// side, and the settings and mods beside it, the mods, of which there is more to read, on its night.
    /// </summary>
    private readonly View[] _views;

    /// <summary>
    /// Where a question is asked: Zebes in the display's middle with its sun behind it, the words on its night. It darkens
    /// further as <see cref="Leaving"/> is chosen, and its last light goes as the game is <see cref="Left"/>.
    /// </summary>
    public const int Asking = 3, Leaving = 4, Left = 5;

    /// <summary>What it is seen as from a menu on a narrow display.</summary>
    private readonly View _low;

    /// <summary>How far down the display the night of <see cref="_low"/> begins.</summary>
    private readonly float _lowNight;

    /// <summary>What it is seen as where a question comes up over no menu, its sun then going down behind it.</summary>
    private readonly View _dusk;

    /// <summary>The menu along the top it is looked at from.</summary>
    public int Section { get; set; }

    /// <summary>Where it is seen instead of on the whole display: the sheet it is on.</summary>
    public Rect2? Within { get; set; }

    /// <summary>How far down the display words stand on it from; past the display with none.</summary>
    public float ReadFrom { get; set; } = float.MaxValue;

    /// <summary>How near it has come, as a saved game is gone into: 0 in its place, 1 all the display shows.</summary>
    public float Near { get; set; }

    /// <summary>How far down it stands and how large it is, come near: its clouds fill the display.</summary>
    private readonly float _nearDown, _nearLarge;

    private float _night = 1.4f;

    /// <summary>The scene, looked at as <paramref name="data"/> says, moving by the look clock of <paramref name="session"/>.</summary>
    public ModernScene(GameSession session, bool still, ModernSceneData data)
    {
        ArgumentNullException.ThrowIfNull(session);
        Name = "Scene";
        _session = session;
        _movedOn = session.PlayedUpdates;
        _still = still;
        _views = [.. data.Views.Select(View.Of)];
        (_low, _lowNight, _dusk) = (View.Of(data.Low), (float)data.LowNight, View.Of(data.Dusk));
        (_nearDown, _nearLarge) = (data.NearDown, data.NearLarge);
        _drawn = new ShaderMaterial { Shader = KeptShaders.Of(Planet) };
        _drawn.SetShaderParameter("moves", still ? 0f : 1f);
        Material = _drawn;
    }

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        base._EnterTree();
        ZebesMap.Begin();
        Shape();
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (Within is { } within)
            (Position, Size) = (within.Position, within.Size);
        Shape();
        // The look clock's seconds since the frame before, and its shader's clock given as it is now.
        long played = _session.PlayedUpdates;
        float passed = (played - _movedOn) * GameSession.LookClockStep;
        _movedOn = played;
        _session.GiveLookClock();
        Look(passed, played);
        if (ZebesMap.Made is { } map && _risen < 1)
        {
            // It comes up as its map is made, or is there at once where it was made before this.
            _risen = _waited ? Math.Min(1, _risen + passed * 1.6f) : 1;
            _drawn.SetShaderParameter("map", map);
            _drawn.SetShaderParameter("shown", _risen);
        }

        _waited |= ZebesMap.Made is null;
    }

    /// <summary>Looks at it from the menu shown, eased toward it over <paramref name="delta"/> seconds of the look clock, at its update <paramref name="now"/>.</summary>
    private void Look(float delta, long now)
    {
        if (Size.Y <= 0)
            return;
        // A narrow display has no room for it beside the rows: its edge rises at the foot, under them.
        bool asks = Section >= Asking;
        View Placed(View view) => asks ? view with { Place = view.Place with { X = 45 * Size.X / Size.Y } } : view;
        bool low = !asks && Section > 0 && Size.X < Size.Y * 1.5f;
        View to = Placed(low ? _low : _views[Section]);
        // On a sheet, a little narrower than the display, it keeps as far from the tabs.
        if (Within is not null && !asks)
            to = to with { Place = to.Place with { X = to.Place.X - 3 } };
        View seen = _carried.SceneView;
        if (_still || seen == default || now - _carried.SceneViewedAt > SeenForUpdates)
            seen = asks && !_still ? Placed(_dusk) : to;
        seen = seen.Toward(to, 1 - MathF.Exp(-delta * 7));
        (_carried.SceneView, _carried.SceneViewedAt) = (seen, now);
        // Its night comes up as far as the words do.
        float night = Math.Min(1.4f, (ReadFrom - Position.Y) / Size.Y);
        // At the foot, the buttons are said on it.
        if (low)
            night = Math.Min(night, _lowNight);
        _night = _still ? night : Mathf.Lerp(_night, night, 1 - MathF.Exp(-delta * 9));
        _drawn.SetShaderParameter("night", _night);
        _drawn.SetShaderParameter("view", _still || Near <= 0 ? seen.Place : Neared(seen.Place));
        _drawn.SetShaderParameter("sun_at", seen.Sun);
        _drawn.SetShaderParameter("lean", seen.Lean);
    }

    /// <summary><paramref name="place"/> come <see cref="Near"/>: it swings in front at once, as the words go, and grows the faster the nearer it is, as what is flown to does.</summary>
    private Vector3 Neared(Vector3 place)
    {
        float across = 1 - (1 - Near) * (1 - Near);
        return new Vector3(Mathf.Lerp(place.X, 45 * Size.X / Size.Y, across), Mathf.Lerp(place.Y, _nearDown, across),
            place.Z * MathF.Pow(_nearLarge / place.Z, Near * Near));
    }

    private void Shape()
    {
        if (Size == _shown || Size.Y <= 0)
            return;
        _shown = Size;
        _drawn.SetShaderParameter("aspect", Size.X / Size.Y);
    }

    private const string Planet = """
        shader_type canvas_item;
        uniform sampler2D map : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform float aspect = 1.7778;
        uniform float moves = 1.0;
        uniform float shown = 0.0;
        uniform vec3 view = vec3(30.0, 50.0, 36.0);
        uniform vec3 sun_at = vec3(0.12, -0.86, 0.36);
        uniform float lean = 0.5;
        uniform float night = 1.4;
        // The look clock, in seconds.
        global uniform highp float game_time;

        """ + ZebesMap.Storms + """

        float hash(vec2 p) { p = fract(p * vec2(123.34, 456.21)); p += dot(p, p + 45.32); return fract(p.x * p.y); }

        // The cartridge's own colours of Zebes, from its night to its brightest cloud.
        vec3 ramp(float tone) {
            const vec3 STEPS[9] = { vec3(0.094, 0.0, 0.063), vec3(0.094, 0.0, 0.161), vec3(0.322, 0.063, 0.161), vec3(0.451, 0.161, 0.161),
                vec3(0.612, 0.290, 0.224), vec3(0.776, 0.451, 0.290), vec3(0.871, 0.549, 0.353), vec3(0.969, 0.647, 0.353), vec3(1.0, 0.808, 0.420) };
            float at = clamp(tone, 0.0, 0.999) * 8.0;
            int step_ = int(at);
            return mix(STEPS[step_], STEPS[step_ + 1], smoothstep(0.0, 1.0, fract(at)));
        }

        vec3 cloud_colour(float tone, float rust) {
            vec3 c = mix(vec3(0.050, 0.014, 0.012), vec3(0.200, 0.066, 0.030), smoothstep(0.0, 0.25, tone));
            c = mix(c, mix(vec3(0.500, 0.255, 0.085), vec3(0.440, 0.165, 0.060), rust), smoothstep(0.18, 0.46, tone));
            c = mix(c, mix(vec3(0.850, 0.580, 0.255), vec3(0.760, 0.430, 0.150), rust), smoothstep(0.42, 0.72, tone));
            return mix(c, vec3(0.980, 0.800, 0.500), smoothstep(0.70, 1.1, tone));
        }

        void fragment() {
            vec2 p = UV * vec2(90.0 * aspect, 90.0);
            float t = game_time * moves;
            vec3 col = mix(vec3(0.004, 0.002, 0.006), vec3(0.002, 0.001, 0.003), clamp((UV.x + UV.y) * 0.6, 0.0, 1.0));

            // Small stars, one at most to a cell, a few of them breathing.
            for (int layer = 0; layer < 2; layer++) {
                float cell = layer == 0 ? 9.0 : 4.1;
                vec2 at = p / cell + float(layer) * 31.7, id = floor(at);
                float rare = hash(id + 3.1);
                if (rare > 0.55) {
                    vec2 spot = vec2(hash(id + 11.0), hash(id + 23.0)) * 0.7 + 0.15;
                    float far = length(fract(at) - spot) * cell, wide = layer == 0 ? 0.20 : 0.13;
                    float lit = pow(hash(id + 41.0), 2.2) * (0.85 + 0.15 * sin(t * (0.3 + rare) + rare * 40.0)) * mix(0.45, 1.0, smoothstep(0.3, 0.7, UV.x));
                    vec3 hue = 2.6 * mix(vec3(0.61, 0.02, 0.68), vec3(0.95, 0.50, 1.0), step(0.7, hash(id + 57.0)));
                    col += hue * (smoothstep(wide, 0.0, far) + 0.10 * smoothstep(wide * 4.0, 0.0, far)) * lit * (layer == 0 ? 1.0 : 0.6);
                }
            }

            // Zebes, as the game shows it, made real: its clouds torn into streaks, lit from above, and its lower
            // side in the night, where words stand on it.
            vec2 centre = vec2(90.0 * aspect - view.x, view.y);
            float radius = view.z;
            vec2 q = (p - centre) / radius;
            float d = length(q);
            vec3 sun = normalize(sun_at);
            float behind = smoothstep(0.0, -0.4, sun.z);
            float edge = 0.09 / radius * 2.0;

            float inside = (1.0 - smoothstep(1.0 - edge, 1.0 + edge, d)) * shown;
            if (inside > 0.0) {
                float z = sqrt(max(0.0, 1.0 - d * d));
                vec3 n = vec3(q, z);
                float nod = 0.25;
                vec3 m = vec3(n.x * cos(lean) + n.y * sin(lean), -n.x * sin(lean) + n.y * cos(lean), n.z);
                m = vec3(m.x, m.y * cos(nod) - m.z * sin(nod), m.y * sin(nod) + m.z * cos(nod));
                vec2 at = vec2(atan(m.x, m.z) - t * 6.2831853 / 240.0, asin(clamp(m.y, -1.0, 1.0)));
                float narrow = max(cos(at.y), 0.05);

                // Which way the cloud here goes: with its belt, and round any storm near.
                vec2 wind = vec2(sin(at.y * 11.0 + 0.6) * 0.030, 0.0);
                for (int i = 0; i < 9; i++) {
                    vec2 off = at - STORMS[i].xy;
                    off.x -= 6.2831853 * round(off.x / 6.2831853);
                    off.x *= cos(STORMS[i].y);
                    wind += vec2(-off.y / narrow, off.x) * exp(-dot(off, off) / (STORMS[i].z * STORMS[i].z)) * sign(STORMS[i].w) * -0.9;
                }
                float one = fract(t / 24.0), two = fract(t / 24.0 + 0.5), over = abs(one * 2.0 - 1.0);
                const vec2 whole = vec2(6.2831853, 3.1415927);
                vec2 uv = at / whole + vec2(0.0, 0.5);
                vec2 dx = dFdx(uv), dy = dFdy(uv);
                dx.x -= round(dx.x); dy.x -= round(dy.x);
                vec2 uv1 = uv - wind * (one - 0.5) / whole, uv2 = uv - wind * (two - 0.5) / whole;
                vec3 seen = mix(textureGrad(map, uv1, dx, dy).rgb, textureGrad(map, uv2, dx, dy).rgb, over);

                // The clouds stand a little over one another, and the low sun picks that out.
                vec2 tall = vec2(0.0016, 0.0032);
                float east = mix(textureGrad(map, uv1 + vec2(tall.x, 0.0), dx, dy).g, textureGrad(map, uv2 + vec2(tall.x, 0.0), dx, dy).g, over);
                float south = mix(textureGrad(map, uv1 + vec2(0.0, tall.y), dx, dy).g, textureGrad(map, uv2 + vec2(0.0, tall.y), dx, dy).g, over);
                vec2 slope = vec2(east, south) - seen.g;
                // Those two ways, as they lie on the display.
                vec2 slope_up = vec2(slope.x * cos(lean) - slope.y * sin(lean), slope.x * sin(lean) + slope.y * cos(lean));
                vec3 bumped = normalize(n - vec3(slope_up, 0.0) * 0.42);

                float face = dot(n, sun), light = mix(face, dot(bumped, sun), smoothstep(-0.02, 0.34, face) * smoothstep(0.0, 0.35, z));
                float day = smoothstep(-0.10, 0.30, face);
                float shine = pow(max(light, 0.0), 0.85) * day;
                vec3 ground = cloud_colour(seen.r, seen.b);
                vec3 c = ground * shine * 1.65;
                // Low sun through more air, and more of it toward the edge.
                c *= mix(0.4, 1.0, smoothstep(0.02, 0.42, face)) * (1.0 - 0.62 * pow(1.0 - z, 3.0));
                // What little the night gives back.
                c += (vec3(0.022, 0.010, 0.036) * (0.4 + seen.r) + vec3(0.070, 0.022, 0.110) * pow(1.0 - z, 4.0)) * (1.0 - day);
                // As film takes the brightest.
                c = c * (1.0 + c * 0.10) / (1.0 + c * 0.32);
                float tone = clamp(pow(max(dot(c, vec3(0.42, 0.46, 0.12)), 0.0), 0.62) * 1.16, 0.0, 1.0);
                c = mix(vec3(0.070, 0.002, 0.050) * (0.35 + 0.65 * z), ramp(tone), smoothstep(0.02, 0.16, tone));
                // With all of it in the night its clouds still show, barely, and it is rounder for it.
                c += behind * (1.0 - day) * vec3(0.105, 0.030, 0.100) * (smoothstep(0.25, 0.85, seen.r) * z - 0.25 * pow(z, 3.0));
                c *= mix(1.0, 0.16, smoothstep(night - 0.14, night + 0.03, UV.y));
                col = mix(col, c, inside);
            }
            // With its sun behind it, its air is lit past its edge, on the sun's side.
            if (behind > 0.0 && d > 1.0 - edge) {
                float toward = max(dot(q / d, normalize(sun.xy)), 0.0), out_ = max(d - 1.0, 0.0);
                vec3 air = vec3(1.0, 0.62, 0.30) * 0.55 * exp(-out_ * 55.0) + vec3(0.55, 0.16, 0.20) * 0.22 * exp(-out_ * 11.0);
                col += air * pow(toward, 2.5) * smoothstep(0.05, 0.6, length(sun.xy)) * behind * shown * (1.0 - inside);
            }
            col += (hash(FRAGCOORD.xy) - 0.5) / 200.0;
            COLOR = vec4(col, COLOR.a);
        }
        """;
}
