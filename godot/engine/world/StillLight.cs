using Godot;

namespace Engine.World;

/// <summary>
/// A light that stands still in its room (#4715): a lava lamp, a glowing rock's softened light. What it gives the room's
/// air does not change from frame to frame (the air's shader reads neither its energy nor its way), so it is shown in the
/// air by the terrain's bake (<see cref="AirBake"/>) and not by Godot's per-pixel light loop: the light itself, cast by
/// <see cref="Cast"/>, lights everything else as any light does, and carries neither of the air's masks. Everything
/// the bake is made from is here, so two equal ones give the air the same light: where it stands in its terrain, its
/// picture (and how many times that picture has been drawn again in place, <see cref="PictureMade"/>), its scale and
/// offset, its colour and height, and its shadows.
/// </summary>
/// <param name="At">Where it stands, in its terrain's pixels.</param>
/// <param name="Picture">Its picture.</param>
/// <param name="PictureMade">How many times its picture has been drawn again in place: a light keeps a copy of its picture, made as it is handed one.</param>
/// <param name="Scale">Its picture's scale.</param>
/// <param name="Offset">How far its picture is moved from where it stands, in its own pixels (not scaled).</param>
/// <param name="Colour">Its colour.</param>
/// <param name="Height">How high over the room it stands, which the rock's light takes its way from.</param>
/// <param name="Shadows">Whether it casts shadows.</param>
/// <param name="Filter">How its shadows' edges are softened.</param>
/// <param name="ShadowMask">The occluders it takes shadows from, and the items it casts them on, but for the air's.</param>
public readonly record struct StillLight(
    Vector2 At, Texture2D Picture, int PictureMade, float Scale, Vector2 Offset, Color Colour, float Height, bool Shadows,
    Light2D.ShadowFilterEnum Filter, int ShadowMask)
{
    /// <summary>The air's masks, which a still light never carries: the bake shows it there.</summary>
    public const int AirMasks = AirLight.Mask | AirLight.FrontMask;

    /// <summary>The rectangle it lights, in its terrain's pixels: its picture's size times its scale, centred where it stands, moved by its offset.</summary>
    public Rect2 Lights
    {
        get
        {
            Vector2 size = Picture.GetSize() * Scale;
            return new Rect2(At - size / 2 + Offset, size);
        }
    }

    /// <summary>
    /// Has <paramref name="light"/> be this light, standing at <paramref name="at"/> in its parent's pixels: its picture,
    /// scale, offset, colour, height and shadows. It reaches every item but the air: no still light shows in the air
    /// through Godot's light loop.
    /// </summary>
    public void Cast(PointLight2D light, Vector2 at)
    {
        ArgumentNullException.ThrowIfNull(light);
        if ((ShadowMask & AirMasks) != 0)
            throw new InvalidOperationException($"A still light's shadow mask {ShadowMask} holds the air's: the bake shows it there.");
        light.Position = at;
        // A picture drawn again in place is handed to its light again by whoever drew it (a heat glow, as each softening
        // finishes): handed the same one here, a light would copy it again every frame.
        if (light.Texture != Picture)
            light.Texture = Picture;
        light.TextureScale = Scale;
        light.Offset = Offset;
        light.Color = Colour;
        light.Height = Height;
        light.ShadowEnabled = Shadows;
        light.ShadowFilter = Filter;
        light.ShadowItemCullMask = ShadowMask;
        light.RangeItemCullMask &= ~AirMasks;
    }
}

/// <summary>
/// What has lights that stand still (#4715), which the terrain's bake shows in the air: every one it has, whether or not
/// a Godot light stands for it now (a lake of lava keeps lamps only near the view, and the bake is of the whole room).
/// </summary>
public interface IStillLights
{
    /// <summary>Adds to <paramref name="into"/> every still light it has now, each standing where it stands in <paramref name="terrain"/>'s pixels.</summary>
    void StillLights(Terrain terrain, List<StillLight> into);
}
