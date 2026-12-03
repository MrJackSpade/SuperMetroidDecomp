using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Fog filling a room (the experiment of #3999, in place of the cartridge's tiled fog picture): banks of mist of a
/// changing thickness, two layers of soft noise drifting past each other at the cartridge fog's own drift, anchored in the room so they stay where
/// they are as the view moves. It lies over everything, what a room keeps hidden too, and takes none of the room's
/// lights, whose shadows would show in it. With fog switched off (<see cref="Look.Fog"/>) the overlay's own pictures
/// show. Presentation alone: nothing of play reads it.
/// </summary>
public partial class RealFog : OverlayEffect
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName DriftUniform = "drift";
    private static readonly StringName FloorYUniform = "floor_y";
    private static readonly StringName LowUniform = "low";

    private const string Code = """
        shader_type canvas_item;
        uniform vec4 tint : source_color = vec4(0.66, 0.68, 0.78, 1.0);
        uniform float density = 0.6;
        // How far the fog drifts each second, in the room's pixels: the cartridge fog's own drift.
        uniform vec2 drift;
        // A low haze: thick over the room's floor and gone a little way up, where the room's bottom is.
        uniform bool low = false;
        uniform float floor_y = 0.0;
        varying vec2 world;
        void vertex() {
            world = VERTEX;
        }
        float hash(vec2 p) {
            return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
        }
        float noise(vec2 p) {
            vec2 i = floor(p);
            vec2 f = fract(p);
            vec2 u = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
        }
        float fbm(vec2 p) {
            float v = 0.0;
            float a = 0.5;
            for (int k = 0; k < 5; k++) {
                v += a * noise(p);
                p *= 2.03;
                a *= 0.5;
            }
            return v;
        }
        void fragment() {
            // The banks drift as the cartridge's fog does; the wisps a little faster, so the two pass each other.
            vec2 banked = (world - drift * TIME) / 110.0;
            vec2 wisped = (world - drift * 1.4 * TIME) / 110.0;
            float banks = fbm(banked * vec2(0.7, 1.4));
            float wisps = fbm(wisped * 2.1 + vec2(7.3, 2.1));
            float thick = smoothstep(0.32, 0.82, banks * 0.65 + wisps * 0.35);
            if (low) {
                // Lying over the floor: full at the room's bottom, thinning to nothing four tiles up.
                thick = (0.35 + 0.65 * thick) * (1.0 - smoothstep(0.0, 64.0, floor_y - world.y)) * step(world.y, floor_y + 4.0) * 0.75;
            }
            COLOR = vec4(tint.rgb, thick * density);
        }
        """;

    /// <summary>How many updates the game plays a second, over which the look's drift each update is spread.</summary>
    private const int UpdatesPerSecond = 60;

    private Room? _room;
    private ShaderMaterial? _look;

    /// <summary>Whether it is a low haze lying over the room's floor, not fog through the whole room.</summary>
    [Export]
    public bool Low { get; set; }

    /// <inheritdoc/>
    protected override Look? Own => Look.Fog;

    /// <inheritdoc/>
    protected override Material? OwnMaterial => _look;

    /// <summary>Over what a room keeps hidden, too: fog reveals nothing of what lies behind the dark that hides it.</summary>
    protected override int OwnDepth => RoomDepth.Hidden + 1;

    /// <inheritdoc/>
    protected override void OnSetup(Room room)
    {
        _room = room;
        DataNode drift = room.Content.ReadData(LookFile).Get("drift");
        _look = new ShaderMaterial { Shader = new Shader { Code = Code } };
        _look.SetShaderParameter(DriftUniform, new Vector2(drift.Distance("x").ToDisplay(), drift.Distance("y").ToDisplay()) * UpdatesPerSecond);
        _look.SetShaderParameter(LowUniform, Low);
        _look.SetShaderParameter(FloorYUniform, (float)FloorOf(room.Terrain));
        // It takes no light of the room's (its own light mask is none): a light's shadows fall on all it lights, so a
        // closed door's would show in it as a dark box.
        base.OnSetup(room);
    }

    /// <summary>
    /// Where the room's floor lies, for a low haze: the first solid ground down the room's middle from halfway down it,
    /// by the room's own collision (its shadows are not yet built as it is set up).
    /// </summary>
    private static int FloorOf(Terrain terrain)
    {
        int middle = terrain.WidthInPixels / 2;
        for (int y = terrain.HeightInPixels / 2; y < terrain.HeightInPixels; y++)
        {
            if (terrain.IsSolidIn(new PixelRect(middle, y, 1, 1), Engine.Collision.SlopeTreatment.Climb))
                return y;
        }

        return terrain.HeightInPixels;
    }

    /// <inheritdoc/>
    public override void _Process(double delta) => QueueRedraw();

    /// <inheritdoc/>
    protected override void DrawOwn()
    {
        if (_room is not { } room || !IsActive)
            return;
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        Rect2 area = new(shown.Left, shown.Top, shown.Width, shown.Height);
        // A low haze lies within the room, not over the dark about it.
        if (Low)
            area = area.Intersection(room.DrawnArea);
        DrawRect(new Rect2(area.Position.X - Position.X, area.Position.Y - Position.Y, area.Size.X, area.Size.Y), Colors.White);
    }
}
