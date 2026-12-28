using System.Threading.Tasks;
using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The map of Zebes's clouds, unrolled, that <see cref="ModernScene"/> wraps round
/// its globe: how bright each place is, how high its cloud stands and how rust it is. Its weather is reckoned once, each
/// place followed back along jets, eddies and storms, which is too much to do on every frame; it is drawn a slice to a
/// frame, so that no frame waits on it, and kept until the game is left.
/// </summary>
internal sealed partial class ZebesMap : Node
{
    private const int Slices = 32;

    /// <summary>How large the map is: on a handheld, whose display and memory are smaller, half as large each way.</summary>
    private static readonly Vector2I Whole = OS.HasFeature("mobile") ? new(2048, 1024) : new(4096, 2048);

    private static ZebesMap? s_making;

    private SubViewport _sheet = null!;
    private Control _slice = null!;
    private ColorRect _whole = null!;
    private int _drawn = -1;

    /// <summary>The map drawn, as its smaller sizes are made of it on another thread; null until all of it is drawn.</summary>
    private Task<Image>? _shrinking;

    /// <summary>The map, once it is made.</summary>
    public static Texture2D? Made { get; private set; }

    /// <summary>Begins on the map, where it is neither made nor begun; it goes on whatever menu is left meanwhile.</summary>
    public static void Begin()
    {
        if (Made is not null || s_making is not null || DisplayServer.GetName() == "headless")
            return;
        s_making = new ZebesMap { Name = "ZebesMap", ProcessMode = ProcessModeEnum.Always };
        ((SceneTree)Godot.Engine.GetMainLoop()).Root.CallDeferred(Node.MethodName.AddChild, s_making);
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        _sheet = new SubViewport
        {
            Name = "Sheet", Size = Whole, Disable3D = true, RenderTargetClearMode = SubViewport.ClearMode.Never,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };
        _slice = new Control { Name = "Slice", ClipContents = true, Size = new Vector2(Whole.X, Whole.Y / Slices) };
        _whole = new ColorRect { Name = "Whole", Size = Whole, Material = new ShaderMaterial { Shader = KeptShaders.Of(Weather) } };
        _slice.AddChild(_whole);
        _sheet.AddChild(_slice);
        AddChild(_sheet);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (++_drawn < Slices)
        {
            float top = _drawn * (Whole.Y / Slices);
            _slice.Position = new Vector2(0, top);
            _whole.Position = new Vector2(0, -top);
            return;
        }

        // What is left is parted over frames too: it is read back on one, made smaller beside the game, and kept on another.
        if (_shrinking is null)
        {
            Image drawn = _sheet.GetTexture().GetImage();
            _sheet.QueueFree();
            _shrinking = Task.Run(() =>
            {
                drawn.GenerateMipmaps();
                return drawn;
            });
            return;
        }

        if (!_shrinking.IsCompleted)
            return;
        Made = ImageTexture.CreateFromImage(_shrinking.Result);
        s_making = null;
        QueueFree();
    }

    /// <summary>The storms, which the map winds its clouds round and the globe goes on turning.</summary>
    internal const string Storms = """
        // Each storm: its place round the globe and up it, its size, and how it turns.
        const vec4 STORMS[9] = {
            vec4(0.62, -0.22, 0.150, 11.0), vec4(1.62, -0.98, 0.060, 10.0), vec4(2.45, -0.10, 0.085, 10.0), vec4(3.30, -0.30, 0.120, 11.0),
            vec4(4.05, -0.98, 0.065, 10.0), vec4(4.75, -0.16, 0.130, 11.0), vec4(5.65, -0.90, 0.055, 10.0), vec4(1.35, -0.42, 0.050, -9.0), vec4(5.30, -0.44, 0.050, -9.0)
        };
        """;

    private const string Weather = """
        shader_type canvas_item;
        render_mode unshaded;

        """ + Storms + """

        float hash(ivec3 p) {
            uvec3 u = uvec3(p + 4096) * uvec3(1597334673u, 3812015801u, 2798796415u);
            uint n = (u.x ^ u.y ^ u.z) * 1597334673u;
            n = (n ^ (n >> 15u)) * 2246822519u;
            return float(n >> 8u) / 16777215.0;
        }

        // Noise, and which way it climbs.
        vec4 climb(vec3 x) {
            ivec3 i = ivec3(floor(x));
            vec3 w = fract(x), u = w * w * w * (w * (w * 6.0 - 15.0) + 10.0), du = 30.0 * w * w * (w * (w - 2.0) + 1.0);
            float a = hash(i), b = hash(i + ivec3(1, 0, 0)), c = hash(i + ivec3(0, 1, 0)), d = hash(i + ivec3(1, 1, 0));
            float e = hash(i + ivec3(0, 0, 1)), f = hash(i + ivec3(1, 0, 1)), g = hash(i + ivec3(0, 1, 1)), h = hash(i + ivec3(1, 1, 1));
            float k1 = b - a, k2 = c - a, k3 = e - a, k4 = a - b - c + d, k5 = a - c - e + g, k6 = a - b - e + f, k7 = -a + b + c - d + e - f - g + h;
            return vec4(a + k1 * u.x + k2 * u.y + k3 * u.z + k4 * u.x * u.y + k5 * u.y * u.z + k6 * u.z * u.x + k7 * u.x * u.y * u.z,
                du * vec3(k1 + k4 * u.y + k6 * u.z + k7 * u.y * u.z, k2 + k5 * u.z + k4 * u.x + k7 * u.z * u.x, k3 + k6 * u.x + k5 * u.y + k7 * u.x * u.y));
        }
        float layers(vec3 p, int many) {
            float sum = 0.0, by = 0.5;
            for (int i = 0; i < many; i++) {
                sum += climb(p).x * by;
                p = p.yzx * 2.03 + 11.7;
                by *= 0.54;
            }
            return sum;
        }
        vec3 on_globe(float round_, float up) { return vec3(cos(up) * sin(round_), sin(up), cos(up) * cos(round_)); }

        void fragment() {
            vec3 p = on_globe(UV.x * 6.2831853, (UV.y - 0.5) * 3.1415927), q = p;

            // Each place is followed back along the wind to where its cloud came from: jets from belt to belt, eddies large
            // and small between them, and the storms.
            float eye = 0.0;
            for (int i = 0; i < 9; i++) {
                vec3 off = p - on_globe(STORMS[i].x, STORMS[i].y);
                eye += exp(-dot(off, off) / (STORMS[i].z * STORMS[i].z * 0.35)) * sign(STORMS[i].w);
            }
            for (int s = 0; s < 26; s++) {
                float up = asin(clamp(q.y, -1.0, 1.0));
                vec3 wind = cross(vec3(0.0, 1.0, 0.0), q) * sin(up * 11.0 + 0.6) * 0.95;
                wind += cross(q, climb(q * 2.7 + 3.1).yzw) * 0.15;
                wind += cross(q, climb(q * 7.0 + 17.0).yzw) * 0.15;
                wind += cross(q, climb(q * 17.0 + 41.0).yzw) * 0.13;
                wind += cross(q, climb(q * 41.0 + 71.0).yzw) * 0.075;
                wind += cross(q, climb(q * 97.0 + 91.0).yzw) * 0.034;
                for (int i = 0; i < 9; i++) {
                    vec3 at = on_globe(STORMS[i].x, STORMS[i].y), off = q - at;
                    wind += cross(at, q) * exp(-dot(off, off) / (STORMS[i].z * STORMS[i].z)) * STORMS[i].w;
                }
                q = normalize(q - wind * 0.013);
            }

            float up = asin(clamp(q.y, -1.0, 1.0));
            vec3 long_ = vec3(q.x * 2.2, up * 1.0, q.z * 2.2);
            float broad = layers(long_ * vec3(1.0, 4.0, 1.0) + 5.0, 3);
            float belts = climb(vec3(up * 7.0, 3.7, broad * 0.8)).x * 0.5 + climb(vec3(up * 19.0, 9.1, broad)).x * 0.3 + climb(vec3(up * 47.0, 1.3, broad)).x * 0.2;
            float streaks = layers(long_ * vec3(2.0, 26.0, 2.0) + 31.0, 5);
            float fine = layers(q * 46.0 + 53.0, 6);
            float zone = exp(-pow((up + 0.72 + (broad - 0.45) * 0.30) / 0.27, 2.0)) + 0.5 * exp(-pow((up + 0.20) / 0.12, 2.0)) * smoothstep(0.30, 0.60, broad);
            float cap = smoothstep(-1.02, -1.25, up);
            float tone = 0.31 + zone * 0.36 + (belts - 0.5) * 0.62 + (streaks - 0.48) * 0.66 + (broad - 0.45) * 0.26 + (fine - 0.48) * 0.42 - cap * 0.16 - eye * 0.10;
            float height = 0.5 + (streaks - 0.48) * 0.9 + (fine - 0.48) * 1.3 + (belts - 0.5) * 0.3;
            // How rust the cloud is, or how pale.
            float rust = 0.5 + (climb(vec3(up * 9.0, 21.0, broad * 2.0)).x - 0.5) * 0.9 + (layers(long_ * vec3(1.5, 9.0, 1.5) + 77.0, 3) - 0.45) * 0.8 + eye * 0.25;
            COLOR = vec4(clamp(vec3(tone, height, rust), 0.0, 1.0), 1.0);
        }
        """;
}
