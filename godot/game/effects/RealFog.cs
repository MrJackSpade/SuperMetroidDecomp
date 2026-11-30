using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Fog filling a room (the experiment of #3999, in place of the cartridge's tiled fog picture): banks of mist of a
/// changing thickness, two layers of soft noise drifting slowly past each other, anchored in the room so they stay where
/// they are as the view moves. It lies over everything, what a room keeps hidden too, and takes none of the room's
/// lights, whose shadows would show in it. Presentation alone: nothing of play reads it.
/// </summary>
public partial class RealFog : RoomEffect
{
    private const string Code = """
        shader_type canvas_item;
        uniform vec4 tint : source_color = vec4(0.66, 0.68, 0.78, 1.0);
        uniform float density = 0.6;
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
            vec2 p = world / 110.0;
            float banks = fbm(p * vec2(0.7, 1.4) + vec2(TIME * 0.035, TIME * 0.006));
            float wisps = fbm(p * 2.1 - vec2(TIME * 0.06, -TIME * 0.015) + vec2(7.3, 2.1));
            float thick = smoothstep(0.32, 0.82, banks * 0.65 + wisps * 0.35);
            COLOR = vec4(tint.rgb, thick * density);
        }
        """;

    private Room? _room;

    /// <inheritdoc/>
    protected override void OnSetup(Room room)
    {
        _room = room;
        Material = new ShaderMaterial { Shader = new Shader { Code = Code } };
        // Over what a room keeps hidden, too: fog reveals nothing of what lies behind the dark that hides it.
        ZIndex = RoomDepth.Hidden + 1;
        // It takes no light of the room's: a light's shadows fall on all it lights, so a closed door's would show in it
        // as a dark box.
        LightMask = 0;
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
