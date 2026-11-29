using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// The shimmer of the air in a hot room (the experiment of #3999, in place of the cartridge's swaying of what lies
/// behind the room): everything the room has drawn, seen through rising, wavering heat. It reads back what is already
/// on the screen and draws it again a little bent, the bending drifting upward and stronger toward the display's
/// bottom. What is laid over play (the HUD) is not bent. Presentation alone: nothing of play reads it.
/// </summary>
public partial class HeatShimmer : RoomEffect
{
    private const string Code = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_linear_mipmap;
        uniform float strength = 0.0032;
        float hash(vec2 p) {
            return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
        }
        float noise(vec2 p) {
            vec2 i = floor(p);
            vec2 f = fract(p);
            vec2 u = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
        }
        void fragment() {
            vec2 p = SCREEN_UV * vec2(22.0, 12.0);
            vec2 rising = vec2(0.0, TIME * 1.6);
            float a = noise(p + rising) - 0.5;
            float b = noise(p * 1.9 + rising * 1.4 + vec2(3.7, 1.3)) - 0.5;
            vec2 bend = vec2(a + b * 0.6, (a - b) * 0.35) * strength * mix(0.45, 1.25, SCREEN_UV.y);
            COLOR = texture(screen, SCREEN_UV + bend);
        }
        """;

    private Room? _room;

    /// <inheritdoc/>
    protected override void OnSetup(Room room)
    {
        _room = room;
        Material = new ShaderMaterial { Shader = new Shader { Code = Code } };
        ZIndex = RoomDepth.Hidden - 1;
        ZAsRelative = false;
    }

    /// <inheritdoc/>
    public override void _Process(double delta) => QueueRedraw();

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (_room is not { } room || !IsActive)
            return;
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        DrawRect(new Rect2(shown.Left - Position.X, shown.Top - Position.Y, shown.Width, shown.Height), Colors.White);
    }
}
