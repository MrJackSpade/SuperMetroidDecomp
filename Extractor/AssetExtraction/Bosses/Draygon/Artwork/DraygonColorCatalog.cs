using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Bosses.Draygon;

namespace SuperMetroid.AssetExtraction.Bosses.Draygon.Artwork;

/// <summary>
/// Draygon's extracted RGB5 opening, normal, flash, and health-band colors, each set kept as extracted. Health
/// thresholds, hit reactions, and flash timing remain mechanics code.
/// </summary>
public sealed partial class DraygonColorCatalog
{
    /// <summary>The extracted opening colours.</summary>
    private readonly ColourRows intro;
    /// <summary>The extracted normal background colours.</summary>
    private readonly ColourRows background;
    /// <summary>The extracted normal sprite colours.</summary>
    private readonly ColourRows sprite;
    /// <summary>The extracted white-flash colours.</summary>
    private readonly ColourRows whiteFlash;
    /// <summary>The extracted health bands' colours.</summary>
    private readonly KeyedColourRows<DraygonHealthBand> healthBands;

    /// <summary>Keeps every complete extracted colour set.</summary>
    /// <param name="intro">The opening's <see cref="DraygonColorDefinitions.IntroCount"/> colours.</param>
    /// <param name="background">The background's <see cref="DraygonColorDefinitions.BackgroundCount"/> colours.</param>
    /// <param name="sprite">The sprite's <see cref="DraygonColorDefinitions.SpriteCount"/> colours.</param>
    /// <param name="whiteFlash">The white flash's <see cref="DraygonColorDefinitions.WhiteFlashCount"/> colours.</param>
    /// <param name="healthBands">Each health band's <see cref="DraygonColorDefinitions.HealthBandColorCount"/> colours.</param>
    /// <exception cref="InvalidDataException">A set is missing a band or a colour.</exception>
    internal DraygonColorCatalog(RgbColor[] intro, RgbColor[] background, RgbColor[] sprite, RgbColor[] whiteFlash,
        IReadOnlyDictionary<DraygonHealthBand, RgbColor[]> healthBands)
    {
        this.intro = new ColourRows(intro, DraygonColorDefinitions.IntroCount, "Draygon intro");
        this.background = new ColourRows(background, DraygonColorDefinitions.BackgroundCount, "Draygon background");
        this.sprite = new ColourRows(sprite, DraygonColorDefinitions.SpriteCount, "Draygon sprite");
        this.whiteFlash = new ColourRows(whiteFlash, DraygonColorDefinitions.WhiteFlashCount, "Draygon white flash");
        this.healthBands = new KeyedColourRows<DraygonHealthBand>(healthBands, DraygonHealthBandDefinitions.HighestFirst,
            DraygonColorDefinitions.HealthBandColorCount, "Draygon health band");
    }

    /// <summary>Gets one of the 25 extracted colours of Draygon's opening palette.</summary>
    /// <param name="color">The colour, 0 through 24: a whole sprite row's and the next row's first nine.</param>
    public RgbColor ResolveIntro(int color) => intro.Colour(color);
    /// <summary>Gets one of the 16 extracted normal background colors.</summary>
    /// <param name="color">The colour's place in the body layer's tile palette, 0 through 15.</param>
    public RgbColor ResolveBackground(int color) => background.Colour(color);
    /// <summary>Gets one of the 16 extracted normal sprite colors.</summary>
    /// <param name="color">The colour's place in his sprite palette, 0 through 15.</param>
    public RgbColor ResolveSprite(int color) => sprite.Colour(color);
    /// <summary>Gets one of the 16 extracted white-flash colors, including transparent entry zero.</summary>
    /// <param name="color">The colour's place, 0 through 15, in the palette both his body and his sprites flash with.</param>
    public RgbColor ResolveWhiteFlash(int color) => whiteFlash.Colour(color);

    /// <summary>Gets one of the four extracted colors of one of Draygon's eight health bands.</summary>
    /// <param name="band">The band of health he is in.</param>
    /// <param name="color">The colour, 0 through 3, which takes the place of the body layer's colour 9 through 12.</param>
    public RgbColor ResolveHealthBand(DraygonHealthBand band, int color) =>
        healthBands.Colour(band, color);
}
