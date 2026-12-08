using Godot;

namespace Engine.World;

/// <summary>
/// The air of a room, as a lamp's beam shows in it (the experiment of #3999): a faint glow where a light falls through
/// the open room, none within rock (<see cref="TerrainShadows.Depth"/>), in front of all the room's tiles (the open part of a
/// rock's edge tile glows as the mid-ground beside it does) and behind what stands in the room, over its
/// backdrop, so a beam crossing open space shows where nothing in the room stands for it to light. Only the lights
/// that reach it show in it (<see cref="Mask"/>: Samus's visor and lamps like hers), and the terrain's shadows stop
/// them as they stop all light. A light that stands still shows in it through the terrain's bake instead
/// (<see cref="StillLight"/>, <see cref="BakedAir"/>, #4715). It covers the room's terrain; its terrain makes it, and
/// makes a second over the tiles' pieces drawn in front of the room's things (drawn in pieces beneath it,
/// <see cref="TileChunks"/>), whose pictures hold some of the cave wall's open pixels beside the rock: there the air
/// glows as it does over the wall beside them. Presentation alone: nothing of play reads it.
/// </summary>
public partial class AirLight : AirLayer
{
    /// <summary>The light mask of the air: a light that shows in it reaches this.</summary>
    public const int Mask = 4;

    /// <summary>
    /// The light mask of the air over the pieces of the room's tiles drawn in front of the player: a light that shows in
    /// it reaches this, as every light shown in the air does but one thrown from behind the front (<see cref="BehindFront"/>).
    /// </summary>
    public const int FrontMask = 64;

    /// <summary>
    /// Has <paramref name="lamp"/> show in the air, the air over the tiles drawn in front too, and its shadows fall
    /// there: an item takes a light's shadows only where its own light mask is among those the light casts shadows for.
    /// </summary>
    public static void ShowIn(PointLight2D lamp)
    {
        ArgumentNullException.ThrowIfNull(lamp);
        lamp.RangeItemCullMask |= Mask | FrontMask;
        lamp.ShadowItemCullMask |= Mask | FrontMask;
    }

    private const string Code = $$"""
        shader_type canvas_item;
        render_mode blend_add;
        {{TakesUniforms}}
        // How much of a light this pixel's air takes, whichever light it is: worked out once a pixel, not once a light
        // (#4608).
        varying float takes;
        void fragment() {
        {{TakesWorkedOut}}
            takes = air_takes;
            // Air that takes none of any light adds nothing: it is let go before the lights are worked out for it (#4608).
            if (takes == 0.0) {
                discard;
            }
            COLOR = vec4(0.0, 0.0, 0.0, drawn);
        }
        void light() {
            LIGHT = vec4(LIGHT_COLOR.rgb * takes, LIGHT_COLOR.a);
        }
        """;

    private static readonly Shader Lit = new() { Code = Code };

    public AirLight()
        : base(Lit) => LightMask = Mask;
}
