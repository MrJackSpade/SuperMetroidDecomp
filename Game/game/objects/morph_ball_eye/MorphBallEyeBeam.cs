using Engine.Actors.Components;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Objects;

/// <summary>
/// The Morph Ball eye's beam of light, as it is drawn: the cartridge's wedge added to the screen, and the wedge as a
/// light of the room. The eye says which is shown, where it points, how wide it is and how bright; how each is made
/// is here.
/// </summary>
internal static class MorphBallEyeBeam
{
    /// <summary>How much red and green the light adds at its brightest: level 16 of the cartridge's 31.</summary>
    private const float FullLight = 16f / 31f;

    /// <summary>How strong its cone is at its brightest, against the cartridge's level of added light.</summary>
    private const float LightStrength = 3.5f;

    /// <summary>
    /// Makes the wedge as the cartridge draws it, as the game looked before its lights: the light added to everything
    /// already drawn, the room's front tiles and Samus too, from a line above the eye, each edge leaving the eye the way
    /// the cartridge's fine sine points it, out to its end 512 pixels away.
    /// </summary>
    /// <param name="beam">The eye's wedge of added light, which is shown.</param>
    /// <param name="angle">The way the light points, in 256ths of a turn clockwise from the right.</param>
    /// <param name="halfWidth">How wide the light is to each side, in 256ths of a step of angle.</param>
    /// <param name="light">How bright the light is, from 0 to 1 of its brightest.</param>
    public static void ShowAdded(Polygon2D beam, int angle, int halfWidth, float light)
    {
        beam.ZAsRelative = false;
        beam.ZIndex = RoomDepth.Overlay;
        beam.Position = new Vector2(0, -1);
        beam.Material ??= new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        int half = halfWidth >> 8;
        const float reach = 512f / 32767f;
        Vector2 Edge(int at) => new Vector2(CartridgeAngles.FineSignedSine(at + Turns.PerTurn / 4), CartridgeAngles.FineSignedSine(at)) * reach;
        beam.Polygon = [Vector2.Zero, Edge(angle - half), Edge(angle + half)];
        beam.Color = new Color(light * FullLight, light * FullLight, 0f);
    }

    /// <summary>
    /// Makes the wedge as a light of the room (#3999), evenly bright to its sides as the cartridge's wedge is: stopped
    /// by the terrain, as her visor's is, fading into rock and showing in the room's air.
    /// </summary>
    /// <param name="beam">The eye's light, which is on.</param>
    /// <param name="angle">The way the light points, in 256ths of a turn clockwise from the right.</param>
    /// <param name="halfWidth">How wide the light is to each side, in 256ths of a step of angle.</param>
    /// <param name="light">How bright the light is, from 0 to 1 of its brightest.</param>
    /// <param name="given">The share every light of the room is given (#4673).</param>
    public static void ShowLight(PointLight2D beam, int angle, int halfWidth, float light, float given)
    {
        beam.Position = new Vector2(0, -1);
        // Its angles are 256 to a turn, clockwise from the right, as a turn of the light is; each step to a side is
        // 360/256 of a degree. It reaches 512 pixels out.
        // An even wedge, as bright to its sides as along its middle, as the cartridge's wedge of added light is.
        beam.Rotation = angle * Mathf.Tau / Turns.PerTurn;
        LightPictures.Cast(beam, LightPictures.Wedge(Math.Max(1, halfWidth >> 8) * 2 * 360f / Turns.PerTurn), 2f);
        beam.Color = new Color(1f, 1f, 0f);
        // At the share every light is given (#4673).
        beam.Energy = light * FullLight * LightStrength * given;
        beam.Height = 160;
        beam.ShadowEnabled = true;
        beam.ShadowItemCullMask = 1 | BlocksLight.Mask;
        beam.ShadowFilter = Light2D.ShadowFilterEnum.Pcf13;
        AirLight.ShowIn(beam);
    }
}
