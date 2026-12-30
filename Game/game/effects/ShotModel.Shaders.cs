using Engine.World.Effects;
using Engine.Core;
using Godot;

namespace Game.Effects;

/// <content>
/// The shaders its forms are drawn by, and the names of what they are told.
/// </content>
public static partial class ShotModel
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName AxisUniform = "axis";

    /// <summary>The uniform of the picture's colours, spread into its empty pixels, which a form is coloured from.</summary>
    private static readonly StringName ColoursUniform = "colours";

    /// <summary>The uniform of the colour of an energy bar's inner tube.</summary>
    private static readonly StringName CoreUniform = "core";

    /// <summary>The uniform of the colour of the bolt over an energy bar's face.</summary>
    private static readonly StringName EnergyUniform = "energy";

    /// <summary>The uniform of an energy bar's inner tube's radius, as a share of the outer's.</summary>
    private static readonly StringName InnerUniform = "inner";

    /// <summary>The uniform of the middle of an energy bar, in the form's own place.</summary>
    private static readonly StringName OriginUniform = "origin";

    /// <summary>The uniform of how long one zig and zag of an energy bar's bolt is, in pixels.</summary>
    private static readonly StringName PeriodUniform = "period";

    /// <summary>The uniform of an energy bar's colour at its edges.</summary>
    private static readonly StringName RimUniform = "rim";

    /// <summary>The uniform of how rough a form is about its outside: 1 in full, nothing for smooth.</summary>
    private static readonly StringName RoughUniform = "rough";

    /// <summary>The uniform of the colour an energy bar's outer tube glows in.</summary>
    private static readonly StringName ShellUniform = "shell";

    /// <summary>The uniform of the way across an energy bar.</summary>
    private static readonly StringName SideUniform = "side";

    /// <summary>The uniform of how large the picture is, in its pixels.</summary>
    private static readonly StringName SizeUniform = "size";

    /// <summary>The uniform of how wide an energy bar's bolt is, as a share of the tube's radius.</summary>
    private static readonly StringName WidthUniform = "width";

    /// <summary>The shader of every form but an energy bar: the picture's colours laid on from the front, shaded as round, its outside rough.</summary>
    private const string Code = """
        shader_type spatial;
        render_mode unshaded, cull_disabled;
        uniform sampler2D colours : source_color, filter_nearest, repeat_disable;
        uniform vec2 size;
        uniform float rough = 1.0;
        // All it hands from the vertex to the pixel, as one: a graphics card may take no more than one besides Godot's own,
        // and a shader with more is not drawn at all there (a PowerVR BXM-8-256's 16, in Vulkan: #4898).
        varying vec3 place;
        """ + EffectNoise.Code + """
        // A cubic's weight at a distance, Catmull-Rom's (as Godot's own cubic enlarging of a picture weighs pixels).
        float cubic(float x) {
            x = abs(x);
            return x <= 1.0 ? (1.5 * x - 2.5) * x * x + 1.0 : (x < 2.0 ? ((-0.5 * x + 2.5) * x - 4.0) * x + 2.0 : 0.0);
        }
        // The picture's colours enlarged smoothly: a cubic through the sixteen pixels about the point, the edge pixels
        // standing for what lies past the edge.
        vec3 smoothed(vec2 uv) {
            ivec2 cells = textureSize(colours, 0);
            vec2 p = uv * vec2(cells) - 0.5;
            vec2 corner = floor(p);
            vec2 f = p - corner;
            vec3 sum = vec3(0.0);
            for (int n = -1; n <= 2; n++) {
                float down = cubic(f.y - float(n));
                for (int m = -1; m <= 2; m++) {
                    ivec2 cell = clamp(ivec2(corner) + ivec2(m, n), ivec2(0), cells - 1);
                    sum += texelFetch(colours, cell, 0).rgb * down * cubic(f.x - float(m));
                }
            }
            return clamp(sum, 0.0, 1.0);
        }
        void vertex() {
            place = VERTEX;
            // Its surface pushed a little in and out by moving noise: its own shape, not quite smooth about its outside.
            VERTEX += NORMAL * churn(VERTEX * 0.6, 0.0) * 3.0 * rough;
        }
        void fragment() {
            // Its colours stir a little with the noise, and its edge is a little ragged: frayed where the noise is low.
            float n = churn(place * 0.8, 3.1);
            // The picture's own place under this point, the form being built in the picture's pixels with up as up.
            vec2 at = vec2(place.x / size.x + 0.5, 0.5 - place.y / size.y);
            vec3 colour = smoothed(at) * (1.0 - 0.3 * rough + 0.75 * rough * (n + 0.5));
            vec3 seenFrom = FRONT_FACING ? NORMAL : -NORMAL;
            if (clamp(dot(seenFrom, VIEW), 0.0, 1.0) < (0.39 + n * 0.84) * rough) {
                discard;
            }
            vec3 normal = FRONT_FACING ? NORMAL : -NORMAL;
            vec3 light = normalize(vec3(-0.35, 0.55, 0.75));
            float lit = max(dot(normal, light), 0.0);
            float facing = clamp(dot(normal, VIEW), 0.0, 1.0);
            float shine = pow(max(dot(reflect(-light, normal), VIEW), 0.0), 20.0);
            colour *= 0.8 + 0.35 * lit;
            colour *= mix(0.7, 1.0, smoothstep(0.0, 0.5, facing));
            ALBEDO = colour + vec3(0.3 * shine);
        }
        """;

    /// <summary>The outer tube of a bar of energy: a dim glow, brighter facing out, and a bolt zigzagging over it.</summary>
    private const string BoltCode = """
        shader_type spatial;
        render_mode unshaded, cull_disabled;
        uniform vec4 rim : source_color;
        uniform vec4 shell : source_color;
        uniform vec4 core : source_color;
        uniform vec4 energy : source_color;
        uniform float inner;
        uniform vec2 origin;
        uniform vec2 axis;
        uniform vec2 side;
        uniform float period;
        uniform float width;
        uniform float rough = 1.0;
        // How far along the tube a point lies (w) and which way its surface faces there (xyz), handed on as one, as the
        // form's own place is above.
        varying vec4 surface;
        """ + EffectNoise.Code + """
        void vertex() {
            surface = vec4(NORMAL, dot(VERTEX.xy - origin, axis));
            // Its tube pushed a little in and out by moving noise, as every form of a shot is.
            VERTEX += NORMAL * churn(VERTEX * 0.6, 1.7) * 2.55 * rough;
        }
        void fragment() {
            float along = surface.w;
            float across = dot(surface.xy, side);
            vec3 seen = (VIEW_MATRIX * MODEL_MATRIX * vec4(surface.xyz, 0.0)).xyz;
            float facing = normalize(seen).z;
            // Only the near face: the bolt runs over the side seen.
            if (facing <= 0.0) {
                discard;
            }
            // The outer tube glows in the bar's own colour, going to its rim colour over its outer part, as the picture's bands do.
            vec3 colour = mix(shell.rgb, rim.rgb, smoothstep(0.45, 1.0, abs(across)));
            // The inner tube, seen through the outer: where the line of sight crosses it, brighter the more of it the
            // line passes through. (The point seen across the face is at the tube's radius times its across.)
            float through = sqrt(max(0.0, 1.0 - pow(across / inner, 2.0)));
            colour = mix(colour, core.rgb, 0.85 * through);
            // A zigzag a period long, from one side of the face to the other and back, crawling along the tube: a hot
            // line in a softer glow.
            float zig = abs(fract(along / period + game_time * 2.0) * 2.0 - 1.0) * 2.0 - 1.0;
            float off = abs(across - zig * 0.75);
            float line = smoothstep(width, width * 0.3, off);
            float glow = smoothstep(width * 3.0, 0.0, off) * 0.6;
            float bolt = max(line, glow);
            ALBEDO = mix(colour, energy.rgb, bolt);
        }
        """;

    /// <summary>The look of the forms coloured from the picture, compiled once.</summary>
    private static readonly Shader Look = KeptShaders.Of(Code);

    /// <summary>The look of a bar of energy, compiled once.</summary>
    private static readonly Shader Bolt = KeptShaders.Of(BoltCode);
}
