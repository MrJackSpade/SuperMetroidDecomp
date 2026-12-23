using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Enemies;
using SuperMetroid.Core;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.Core.Bosses.Ridley.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>
/// The shades of the Ridley encounters (#1512), which the extractor pre-colours their sprite sheets and their rooms'
/// pictures in, from each encounter's extracted colours over the rows and colour groups its loads write: the door's,
/// container's and Baby's rows, Ridley's own row, and the room's tile groups the retreat, floor zoom and Norfair's reveal
/// recolour; and the colours and alarm of the self-destruct warning's own written pictures (#1544).
/// </summary>
internal static partial class RidleySheetShades
{
    /// <summary>The Baby's shades in the order Ceres Ridley's sheet lists them (#2567).</summary>
    private static readonly IReadOnlyList<CeresBabyShade> BabyShadeOrder = Ensure.EveryMemberOnce<CeresBabyShade>(
    [
        CeresBabyShade.Resting,
        CeresBabyShade.HorizontalSquish,
        CeresBabyShade.Round,
        CeresBabyShade.VerticalSquish,
    ]);

    /// <summary>The colours of one row or colour group.</summary>
    private const int Group = 16;

    /// <summary>The first ink of the door's and container's row, which the Baby's row follows.</summary>
    private const int StartFirstInk = 2 * Group;

    /// <summary>The first ink of the Baby's row.</summary>
    private const int BabyRow = 3 * Group;

    /// <summary>The first ink of the row Ridley's body shadow fades in.</summary>
    private const int ShadowRow = 1 * Group;

    /// <summary>The first ink of Ridley's own row, and of a room picture's sixth tile group.</summary>
    private const int OwnRow = 7 * Group;

    /// <summary>The colour of Ridley's own row his eyes start at.</summary>
    private const int EyeFirstColour = 12;

    /// <summary>The first ink of a room picture's first tile group.</summary>
    private const int TilesFirst = 2 * Group;

    /// <summary>The first ink of a room picture's fourth tile group.</summary>
    private const int TilesFourth = 5 * Group;

    /// <summary>The first ink of a room picture's fifth tile group.</summary>
    private const int TilesFifth = 6 * Group;

    /// <summary>The first ink of the HUD's effect colours, which the warning's typed text shows two of.</summary>
    private const int HudEffects = 1 * Group;

    /// <summary>The colours of a tile group the warning's pictures show from the HUD's: its first and third.</summary>
    private static readonly int[] WarningColoursFromHud = [1, 3];

    /// <summary>The shades of both encounters' sprite sheets and the objects they spawn.</summary>
    /// <param name="ceres">The Ceres encounter's colours.</param>
    /// <param name="bosses">The bosses' artwork, which holds the Norfair encounter's.</param>
    internal static IReadOnlyList<SheetShade> Sprites(CeresRidleyColorCatalog ceres, BossSourceArtwork bosses)
    {
        Ensure.NotNull(ceres);
        Ensure.NotNull(bosses);
        return [.. CeresSprites(ceres), .. NorfairSprites(bosses.NorfairRidleyColors)];
    }

    /// <summary>The shades of both encounters' rooms' pictures.</summary>
    /// <param name="maps">The map and menu presentation, which holds the Ceres encounter's colours and its floor's.</param>
    /// <param name="bosses">The bosses' artwork, which holds the Norfair encounter's.</param>
    internal static IReadOnlyList<SheetShade> Room(DecodedAreaMapPresentation maps, BossSourceArtwork bosses)
    {
        Ensure.NotNull(maps);
        Ensure.NotNull(bosses);
        return [.. CeresRoom(maps.CeresRidleyColors, maps.CeresRidleyFloorColors),
            .. NorfairRoom(bosses.NorfairRidleyColors)];
    }

    /// <summary>
    /// The colours the self-destruct warning's written pictures show (#1544), whose room's standard colours are
    /// <paramref name="standard"/>: its own, the room's standard colours except where its typed text shows the HUD's
    /// effect colours one and three and its EMERGENCY title the HUD's own colours one and three, as the cartridge copied
    /// them before writing the warning. No other picture shows them.
    /// </summary>
    /// <param name="standard">The room's background colours, the HUD's first; they are copied.</param>
    /// <exception cref="InvalidDataException">The standard colours are not a whole colour table.</exception>
    internal static RgbColor[] CeresWarningColours(ReadOnlySpan<RgbColor> standard)
    {
        if (standard.Length <= TilesFifth + Group - 1)
            throw new InvalidDataException($"The Ceres warning is coloured over a whole room colour table, not {standard.Length} colours.");
        RgbColor[] colours = standard.ToArray();
        foreach (int colour in WarningColoursFromHud)
        {
            colours[TilesFourth + colour] = standard[HudEffects + colour];
            colours[TilesFifth + colour] = standard[colour];
        }
        return colours;
    }

    /// <summary>The shades of the self-destruct warning's written pictures: its EMERGENCY title at each alarm step.</summary>
    /// <param name="ceres">The Ceres encounter's colours, which hold the alarm's.</param>
    internal static IReadOnlyList<SheetShade> CeresWarning(CeresRidleyColorCatalog ceres)
    {
        Ensure.NotNull(ceres);
        var shades = new List<SheetShade>();
        foreach (RidleyFadeImage alarm in RidleyFadeDefinitions.SelfDestructAlarm.Images)
        {
            shades.Add(SheetShade.Run(RidleyShades.Fade(alarm), TilesFifth + 1,
                Colours(CeresRidleyColorFormat.AlarmColorCount, colour => ceres.ResolveAlarm(alarm.Step, colour))));
        }
        return shades;
    }

    /// <summary>
    /// The shades of Ceres Ridley's sprites: the door's, container's and Baby's start colours, his cleared own row, his
    /// eye and body fades, his health bands, and the Baby's shades.
    /// </summary>
    /// <param name="ceres">The Ceres encounter's colours.</param>
    internal static List<SheetShade> CeresSprites(CeresRidleyColorCatalog ceres)
    {
        Ensure.NotNull(ceres);
        var shades = new List<SheetShade>
        {
            SheetShade.Run(RidleyShades.CeresStart, StartFirstInk, Colours(CeresRidleyColorFormat.StartColorCount, ceres.ResolveStart)),
            SheetShade.Run(RidleyShades.CeresHidden, OwnRow + 1, new RgbColor[Group - 1]),
        };
        foreach (RidleyFadeImage eyes in RidleyFadeDefinitions.EyeFade.Images)
        {
            // The cartridge stores the eye shades from his own eye colours to the darkest, the reverse of the order the
            // fade shows them in, which is the order its images take (#2409).
            int stored = CeresRidleyColorFormat.EyeFadeShadeCount - 1 - eyes.Step;
            shades.Add(SheetShade.Run(RidleyShades.Fade(eyes), OwnRow + EyeFirstColour,
                Colours(CeresRidleyColorFormat.EyeFadeColorCount, colour => ceres.ResolveEyeFade(stored, colour))));
        }
        foreach (RidleyFadeImage image in RidleyFadeDefinitions.BodyFade.Images)
        {
            RgbColor[] body = Colours(CeresRidleyColorFormat.BodyFadeColorCount, colour => ceres.ResolveBodyFade(image.Step, colour));
            shades.Add(SheetShade.Combined(RidleyShades.Fade(image),
                [SheetShade.Run(RidleyShades.Fade(image), ShadowRow + 1, body), SheetShade.Run(RidleyShades.Fade(image), OwnRow + 1, body)]));
        }
        foreach (RidleyHealthShade band in RidleyHealthShadeDefinitions.LeastHurtFirst)
        {
            shades.Add(SheetShade.Run(RidleyShades.Health(band), OwnRow + 1,
                Colours(CeresRidleyColorFormat.HealthColorCount, colour => ceres.ResolveHealth(band, colour))));
        }
        foreach (CeresBabyShade baby in BabyShadeOrder)
            shades.Add(SheetShade.Run(RidleyShades.Baby(baby), BabyRow + 1,
                Colours(CeresRidleyColorFormat.BabyColorCount, colour => ceres.ResolveBaby(baby, colour))));
        return shades;
    }

    /// <summary>The shades of Norfair Ridley's sprites: the colours his initialization loads and his cleared own row.</summary>
    /// <param name="norfair">The Norfair encounter's colours.</param>
    internal static IReadOnlyList<SheetShade> NorfairSprites(NorfairRidleyColorCatalog norfair)
    {
        Ensure.NotNull(norfair);
        return [SheetShade.Run(RidleyShades.NorfairStart, StartFirstInk, Colours(NorfairRidleyColorFormat.InitialColorCount, norfair.ResolveInitial)),
            SheetShade.Run(RidleyShades.NorfairHidden, OwnRow + 1, new RgbColor[Group - 1])];
    }

    /// <summary>The shades of Ceres Ridley's room: his retreat and the getaway floor's zoom.</summary>
    /// <param name="ceres">The Ceres encounter's colours, for his retreat.</param>
    /// <param name="floor">The getaway floor's colours at each step of its zoom.</param>
    internal static List<SheetShade> CeresRoom(CeresRidleyColorCatalog ceres, CeresRidleyFloorColorCatalog floor)
    {
        Ensure.NotNull(ceres);
        Ensure.NotNull(floor);
        var shades = new List<SheetShade>
        {
            SheetShade.Run(RidleyShades.RetreatRoom, TilesFourth + 1, Colours(CeresRidleyColorFormat.RetreatBgColorCount, ceres.ResolveRetreatBg)),
            SheetShade.Run(RidleyShades.RetreatShared, TilesFirst + 1, Colours(CeresRidleyColorFormat.RetreatSharedColorCount, ceres.ResolveRetreatShared)),
        };
        foreach (RidleyFadeImage zoom in RidleyFadeDefinitions.GetawayFloorZoom.Images)
        {
            shades.Add(SheetShade.Run(RidleyShades.Fade(zoom), TilesFourth + 1,
                Colours(CeresRidleyColorFormat.GetawayZoomColorCount, colour => floor.Resolve(zoom.Step, colour))));
        }
        return shades;
    }

    /// <summary>The shades of Norfair Ridley's arena: its sixth tile group cleared as he arrives, and each step of its reveal.</summary>
    /// <param name="norfair">The Norfair encounter's colours, for the reveal.</param>
    internal static List<SheetShade> NorfairRoom(NorfairRidleyColorCatalog norfair)
    {
        Ensure.NotNull(norfair);
        var shades = new List<SheetShade> { SheetShade.Run(RidleyShades.NorfairHidden, OwnRow + 1, new RgbColor[Group - 1]) };
        foreach (RidleyFadeImage reveal in RidleyFadeDefinitions.ArenaReveal.Images)
        {
            shades.Add(SheetShade.Run(RidleyShades.Fade(reveal), OwnRow + 1,
                Colours(NorfairRidleyColorFormat.RevealColorCount, colour => norfair.ResolveReveal(reveal.Step, colour))));
        }
        return shades;
    }

    /// <summary><paramref name="count"/> colours, each from <paramref name="colour"/>.</summary>
    /// <param name="count">How many.</param>
    /// <param name="colour">Gives a colour by its place, from 0.</param>
    private static RgbColor[] Colours(int count, Func<int, RgbColor> colour) => [.. Enumerable.Range(0, count).Select(colour)];

}
