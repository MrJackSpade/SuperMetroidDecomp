using Godot;

namespace Engine.World;

/// <summary>
/// The light that stands still, shown in the room's air (#4715): beside each layer of the air (<see cref="AirLight"/>),
/// drawn over what it is drawn over, the terrain's bake (<see cref="AirBake"/>) times what each pixel's air takes of it,
/// the same source as the air's own. It is drawn unshaded, so the world's dark does not darken it, as it does not darken
/// light Godot's loop adds; and added on, as the air's light is. Hidden while lights are (the cartridge's look), as the
/// lights are. Presentation alone: nothing of play reads it.
/// </summary>
public partial class BakedAir : AirLayer
{
    private static readonly StringName BakeUniform = "bake";
    private static readonly StringName ShareUniform = "bake_share";

    private const string Code = $$"""
        shader_type canvas_item;
        render_mode blend_add, unshaded;
        {{TakesUniforms}}
        // The light that stands still, summed over the room, as a share of it (AirBake.Share).
        uniform sampler2D bake : filter_linear, repeat_disable;
        uniform float bake_share;
        void fragment() {
        {{TakesWorkedOut}}
            if (air_takes == 0.0) {
                discard;
            }
            // Added as much as the air's light would be: each light's share times what the air takes, over what is drawn.
            // The bake is laid as the lights and the rock's shadows are, where the room is shown: turned with it.
            COLOR = vec4(texture(bake, shown / room_size).rgb / bake_share * air_takes, drawn);
        }
        """;

    private static readonly Shader Baked = new() { Code = Code };

    public BakedAir()
        : base(Baked) => LightMask = 0;

    /// <summary>Shows <paramref name="bake"/>, holding <paramref name="share"/> of the light it sums.</summary>
    internal void Show(Texture2D bake, float share)
    {
        ArgumentNullException.ThrowIfNull(bake);
        Look.SetShaderParameter(BakeUniform, bake);
        Look.SetShaderParameter(ShareUniform, share);
    }
}
