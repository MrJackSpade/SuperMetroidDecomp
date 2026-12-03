using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The glow of the hot rooms' rock (the experiment of #3999): for every layout of a room that runs one of Norfair's heat
/// colour effects, and each such effect, the pixels of the room's blocks in a colour the effect changes, those in parts
/// of blocks drawn behind the room's things ("glow") apart from those in parts drawn in front ("glow_front"), as the
/// game shines each at its own depth, written beside the layout once so that the game only loads them (and softens
/// them into their light itself, as it takes out what glows no more). A pixel glows where its colour is one the
/// effect changes in any of its steps, in the region the change holds in, as the game's recolouring reads the blocks'
/// maps of regions. Mother Brain's room's flashing red lights glow the same way, by its colour effect's reds alone (its
/// glowing blocks are not its red lights); and the escape's red flashes, by the pixels a step turns red alone, which
/// the game shines in the colours the flash shows them in, as strongly as they are red (#4284). The throbbing blue star
/// holes of Spore Spawn's room glow by its spores' colour effect's colours, as the room's tiles show them (#4327).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The colour effects whose pixels glow where a step turns them red: the escape's red flashes (#4284).</summary>
    private static readonly ColourEffectId[] TurnedRedGlow =
    [
        ColourEffectId.TourianBackgroundRedFlashing, ColourEffectId.TourianGeneralLevelRedFlashing,
        ColourEffectId.TourianRedFlashingArkanoidBlocksAndRedOrbs, ColourEffectId.OldTourianRedFlashing,
        ColourEffectId.UpperCrateriaRedFlashing,
    ];

    /// <summary>
    /// The colour effects whose colours glow: a hot room's heat, Mother Brain's room's lights, the green lights all over
    /// the Wrecked Ship's tiles once its power is back, Spore Spawn's room's blue star holes, and the escape's red flashes.
    /// </summary>
    private static readonly ColourEffectId[] HeatColourEffects =
    [
        ColourEffectId.NorfairForegroundAndHeatPhase, ColourEffectId.NorfairGreenForegroundHeatGlow,
        ColourEffectId.NorfairPurpleForegroundHeatGlow, ColourEffectId.NorfairDarkForegroundHeatGlow,
        ColourEffectId.TourianGlowingArkanoidBlocksAndRedOrbs, ColourEffectId.WreckedShipGreenLights,
        ColourEffectId.SporeSpawnBlueBackgroundSpores, .. TurnedRedGlow,
    ];

    /// <summary>The colour effects whose reds alone glow: Mother Brain's room's, whose red lights flash beside its glowing blocks.</summary>
    private static readonly ColourEffectId[] RedsAloneGlow = [ColourEffectId.TourianGlowingArkanoidBlocksAndRedOrbs];

    /// <summary>Whether a colour is red: more red in it than green or blue, by a good deal.</summary>
    private static bool IsRed(int colour) => (colour >> 16 & 0xff) > 2 * Math.Max(colour >> 8 & 0xff, colour & 0xff) && (colour >> 16 & 0xff) > 0x30;

    /// <summary>
    /// Whether a colour a flash turns a pixel to is red enough to glow by: red over green and blue by a good part of the
    /// brightest, as the flash's greys turn (the game shines it as strongly as it is red, #4284).
    /// </summary>
    private static bool TurnsRed(int colour) => (colour >> 16 & 0xff) - Math.Max(colour >> 8 & 0xff, colour & 0xff) >= 0x30;

    /// <summary>The path of what glows of a layout in one heat effect's colours (<paramref name="part"/> "glow", "glow_front").</summary>
    internal static string HeatGlowPath(string layout, ColourEffectId effect, string part) =>
        $"{layout[..^".json".Length]}.{EngineSheets.FileName(effect.ToString())}.{part}.png";

    /// <summary>Writes, for every layout of a room that runs a heat colour effect, what glows in each such effect's colours.</summary>
    private void WriteHeatGlows()
    {
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States())
        {
            string layout = EngineLayouts.PathOf(room, state);
            foreach (ColourEffectId effect in RoomColourEffectsOf(state).Where(HeatColourEffects.Contains).Distinct())
            {
                if (_tree.Holds(HeatGlowPath(layout, effect, "glow")))
                    continue;
                WriteHeatGlow(state, layout, effect);
            }
        }
    }

    /// <summary>Writes what of one layout glows in one heat effect's colours.</summary>
    private void WriteHeatGlow(RoomStateSettings state, string layout, ColourEffectId effect)
    {
        // Every colour the effect changes on the set's blocks in any of its steps, with the region it holds in.
        string sheet = state.GraphicsSet.ToString();
        var changed = new HashSet<(int Colour, int Region)>();
        ColourSteps(effect, shade =>
        {
            foreach (ShadeSwap swap in _sheets.ShadeSwaps(RoomBlockFamily, sheet, shade))
            {
                if (!TurnedRedGlow.Contains(effect) || TurnsRed(swap.To))
                    changed.Add((swap.From, swap.Region));
            }

            return [];
        });

        (RgbaPixel[] pixels, int width, int height, _) = Layouts.RoomPixels(state);
        int[] regions = Layouts.RoomRegions(state);
        bool[] front = Layouts.RoomFront(state);
        var behind = new RgbaPixel[pixels.Length];
        var inFront = new RgbaPixel[pixels.Length];
        for (int i = 0; i < pixels.Length; i++)
        {
            RgbaPixel pixel = pixels[i];
            if (pixel.A == 0)
                continue;
            int colour = (pixel.R << 16) | (pixel.G << 8) | pixel.B;
            if (!changed.Contains((colour, ShadeSwap.Everywhere)) && !changed.Contains((colour, regions[i])))
                continue;
            if (RedsAloneGlow.Contains(effect) && !IsRed(colour))
                continue;
            (front[i] ? inFront : behind)[i] = pixel;
        }

        _tree.WritePicture(HeatGlowPath(layout, effect, "glow"), width, height, behind);
        _tree.WritePicture(HeatGlowPath(layout, effect, "glow_front"), width, height, inFront);
    }
}
