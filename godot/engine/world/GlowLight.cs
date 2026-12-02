using Godot;

namespace Engine.World;

/// <summary>
/// The light a glowing surface throws onto what is about it (<see cref="Actors.Components.SurfaceEmission"/>): it falls
/// on everything lit (the room's tiles, its things, what is drawn in front of the player) and shows in the room's air,
/// but not on a picture lit by a glow of its own over part of it. Its lamp stands at the glow's middle, nearer to that
/// picture than to anything, and fell on it hardest of all: a sova's legs shone in its flames' light as if they glowed
/// themselves, and a lava horse's body in its throat's. The rest of such a picture takes every other light. Presentation
/// alone: nothing of play reads it.
/// </summary>
public static class GlowLight
{
    /// <summary>The light mask a glow's light reaches: everything lit has it but a picture lit by a glow of its own over part of it.</summary>
    public const int Mask = 128;

    /// <summary>Has <paramref name="lamp"/>, a glow's, fall on what has <see cref="Mask"/> and show in the room's air, the air over the tiles drawn in front too.</summary>
    public static void Throw(PointLight2D lamp)
    {
        ArgumentNullException.ThrowIfNull(lamp);
        lamp.RangeItemCullMask = Mask | AirLight.Mask | AirLight.FrontMask;
        lamp.ShadowItemCullMask |= AirLight.Mask | AirLight.FrontMask;
    }
}
