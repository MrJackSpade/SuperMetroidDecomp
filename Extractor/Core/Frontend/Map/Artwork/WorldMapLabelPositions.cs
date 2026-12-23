using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Frontend.Map.Artwork;

/// <summary>Cosmetic world-map label anchors. Area availability and navigation are not content.</summary>
public sealed partial class WorldMapLabelPositions
{
    /// <summary>Drawing anchor for Crateria's world-map name.</summary>
    private readonly Offset16<ScreenPixels> crateria;
    /// <summary>Drawing anchor for Brinstar's world-map name.</summary>
    private readonly Offset16<ScreenPixels> brinstar;
    /// <summary>Drawing anchor for Norfair's world-map name.</summary>
    private readonly Offset16<ScreenPixels> norfair;
    /// <summary>Drawing anchor for the Wrecked Ship's world-map name.</summary>
    private readonly Offset16<ScreenPixels> wreckedShip;
    /// <summary>Drawing anchor for Maridia's world-map name.</summary>
    private readonly Offset16<ScreenPixels> maridia;
    /// <summary>Drawing anchor for Tourian's world-map name.</summary>
    private readonly Offset16<ScreenPixels> tourian;

    /// <summary>Retains six independently supplied label positions without deriving one area from another.</summary>
    /// <param name="crateria">Where Crateria's label is drawn, in screen pixels, as each of these is.</param>
    /// <param name="brinstar">Brinstar's.</param>
    /// <param name="norfair">Norfair's.</param>
    /// <param name="wreckedShip">The Wrecked Ship's.</param>
    /// <param name="maridia">Maridia's.</param>
    /// <param name="tourian">Tourian's.</param>
    internal WorldMapLabelPositions(Offset16<ScreenPixels> crateria, Offset16<ScreenPixels> brinstar, Offset16<ScreenPixels> norfair,
        Offset16<ScreenPixels> wreckedShip, Offset16<ScreenPixels> maridia, Offset16<ScreenPixels> tourian)
    {
        this.crateria = crateria;
        this.brinstar = brinstar;
        this.norfair = norfair;
        this.wreckedShip = wreckedShip;
        this.maridia = maridia;
        this.tourian = tourian;
    }

    /// <summary>The extracted place of a Zebes area's label.</summary>
    /// <param name="area">The area whose name the label is.</param>
    /// <remarks>Each of the six Zebes areas' labels is drawn at its own extracted place; only they have
    /// labels.</remarks>
    public Offset16<ScreenPixels> Get(ZebesArea area) => Labels[area];

    /// <summary>Where each of the six Zebes areas' labels lies; Ceres has none.</summary>
    private IdentityTable<ZebesArea, Offset16<ScreenPixels>> Labels => field ??= new(new Dictionary<ZebesArea, Offset16<ScreenPixels>>
    {
        [ZebesArea.Crateria] = crateria,
        [ZebesArea.Brinstar] = brinstar,
        [ZebesArea.Norfair] = norfair,
        [ZebesArea.WreckedShip] = wreckedShip,
        [ZebesArea.Maridia] = maridia,
        [ZebesArea.Tourian] = tourian,
    });

}
