using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Game.Data;
using Godot;

namespace Game.Objects;

/// <content>
/// Its look: its visor's colours and the light of its band.
/// </content>
public partial class Gunship
{
    /// <summary>The name its visor's colours are changed under.</summary>
    private const string VisorColours = "GunshipVisor";

    /// <summary>
    /// Its visor's greens, shown greener: the cartridge's lean to teal (much blue in them), and the owner found the visor
    /// too teal (2026-11-30). Each keeps its brightness; its blue is mostly taken out.
    /// </summary>
    private static readonly ColourSwap[] VisorGreener =
    [
        new(Color.Color8(0x00, 0xff, 0x73), Color.Color8(0x1a, 0xff, 0x3a)),
        new(Color.Color8(0x00, 0xa5, 0x4a), Color.Color8(0x10, 0xa5, 0x2a)),
        new(Color.Color8(0x00, 0x63, 0x29), Color.Color8(0x00, 0x63, 0x18)),
    ];

    /// <summary>The region of its hull's picture the band lies in, by which it is told from others in the same colour.</summary>
    private const int BandRegion = 1;

    /// <summary>The red of the band's light: the owner's, "the original was just black to red", not the band's pink.</summary>
    private static readonly Color Red = new(1f, 0.06f, 0.02f);

    /// <summary>How strongly the band's light falls at its brightest.</summary>
    private const float BandStrength = 4f;

    /// <summary>Where its hull's visual is, named once and not made from its text each frame.</summary>
    private static readonly NodePath HullPath = "Hull";

    /// <summary>The band's light, made once, as it is first shown, and a child of the gunship from then on, freed with it; none before.</summary>
    private PointLight2D? _bandLight;

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (GetNodeOrNull<ActorVisual>(HullPath) is not { } hull)
            return;
        if (_bandLight is null)
        {
            _bandLight = new PointLight2D { Name = "BandLight", Height = 40, ShadowEnabled = false, Enabled = false };
            AirLight.ShowIn(_bandLight);
            AddChild(_bandLight);
        }

        // The band's red as its glow shows it now, its light as strong as that is bright.
        Color red = hull.ShownAs(GunshipBandLight.BandPictured, BandRegion);
        float level = Math.Max(red.R, Math.Max(red.G, red.B));
        _bandLight.Enabled = hull.IsVisibleInTree() && hull.ShownEmission is not null && level > 0 && Room.Light.Shows(Look.Lighting);
        if (!_bandLight.Enabled || hull.ShownEmission is not { } map)
            return;
        _bandLight.Texture = BandFan(map);
        // The light thrown down is red, black to full as the band pulses: the band's own reds lean to pink (their blue).
        _bandLight.Color = Red;
        _bandLight.Energy = BandStrength * level * Room.Light.Given;
        // At the middle of the rows it is made about, at the foot of the hull's picture.
        _bandLight.GlobalPosition = hull.ToGlobal(hull.ShownMiddle + new Vector2(0, (map.GetSize().Y - GunshipBandLight.BandRows) / 2));
    }

    /// <summary>The light the band throws down, as a picture (<see cref="GunshipBandLight.BandFan"/>).</summary>
    /// <param name="map">The glow's map of the picture its hull shows, in which the band is black.</param>
    /// <returns>The picture of the light.</returns>
    protected virtual ImageTexture BandFan(Texture2D map) => GunshipBandLight.BandFan(map, FanOf);

    /// <summary>The light a band of pixels throws down (<see cref="GunshipBandLight.FanOf"/>).</summary>
    /// <param name="band">Where each of the band's pixels lies in the rows the light is made about.</param>
    /// <param name="mapWidth">How many pixels wide the map is.</param>
    /// <returns>The picture of the light.</returns>
    protected virtual ImageTexture FanOf(List<(int X, int Y)> band, int mapWidth) => GunshipBandLight.FanOf(band, mapWidth);
}
