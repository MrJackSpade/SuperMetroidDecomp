using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The glow of the hot rooms' rock (the experiment of #3999): for every layout of a room that runs one of Norfair's heat
/// colour effects, and each such effect, the pixels of the room's blocks in a colour the effect changes, those in parts
/// of blocks drawn behind the room's things ("glow") apart from those in parts drawn in front ("glow_front"), as the
/// game shines each at its own depth, and the light they give ("light"), written beside the layout once so that the
/// game only loads them. A pixel glows where its colour is one the
/// effect changes in any of its steps, in the region the change holds in, as the game's recolouring reads the blocks'
/// maps of regions.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The colour effects of a hot room's heat, whose colours glow.</summary>
    private static readonly ColourEffectId[] HeatColourEffects =
    [
        ColourEffectId.NorfairForegroundAndHeatPhase, ColourEffectId.NorfairGreenForegroundHeatGlow,
        ColourEffectId.NorfairPurpleForegroundHeatGlow, ColourEffectId.NorfairDarkForegroundHeatGlow,
    ];

    /// <summary>How far a glowing pixel's light spreads, in pixels: the side of each of the three boxes it is softened by.</summary>
    private const int HeatGlowSpread = 25;

    /// <summary>How bright the brightest of a room's softened glow is laid down, of 255: the light is brightened to it, as so few pixels glow.</summary>
    private const float HeatGlowBrightest = 235f;

    /// <summary>The path of what glows of a layout in one heat effect's colours (<paramref name="part"/> "glow", "glow_front"), or the light it gives ("light").</summary>
    internal static string HeatGlowPath(string layout, ColourEffectId effect, string part) =>
        $"{layout[..^".json".Length]}.{EngineSheets.FileName(effect.ToString())}.{part}.png";

    /// <summary>Writes, for every layout of a room that runs a heat colour effect, what glows in each such effect's colours and the light it gives.</summary>
    private void WriteHeatGlows()
    {
        foreach ((RoomDefinition room, RoomStateSettings state) in EngineLayouts.States())
        {
            string layout = EngineLayouts.PathOf(room, state);
            foreach (ColourEffectId effect in (state.Fx?.Effects ?? []).SelectMany(record => record.ColourEffects).Where(HeatColourEffects.Contains).Distinct())
            {
                if (_tree.Holds(HeatGlowPath(layout, effect, "glow")))
                    continue;
                WriteHeatGlow(state, layout, effect);
            }
        }
    }

    /// <summary>Writes what of one layout glows in one heat effect's colours, and the light it gives.</summary>
    private void WriteHeatGlow(RoomStateSettings state, string layout, ColourEffectId effect)
    {
        // Every colour the effect changes on the set's blocks in any of its steps, with the region it holds in.
        string sheet = state.GraphicsSet.ToString();
        var changed = new HashSet<(int Colour, int Region)>();
        ColourSteps(effect, shade =>
        {
            foreach (ShadeSwap swap in _sheets.ShadeSwaps(RoomBlockFamily, sheet, shade))
                changed.Add((swap.From, swap.Region));
            return [];
        });

        (RgbaPixel[] pixels, int width, int height, _) = Layouts.RoomPixels(state);
        int[] regions = Layouts.RoomRegions(state);
        bool[] front = Layouts.RoomFront(state);
        var glow = new RgbaPixel[pixels.Length];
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
            glow[i] = pixel;
            (front[i] ? inFront : behind)[i] = pixel;
        }

        _tree.WritePicture(HeatGlowPath(layout, effect, "glow"), width, height, behind);
        _tree.WritePicture(HeatGlowPath(layout, effect, "glow_front"), width, height, inFront);
        _tree.WritePicture(HeatGlowPath(layout, effect, "light"), width, height, HeatGlowLight(glow, width, height));
    }

    /// <summary>
    /// The light of the glowing pixels: each spread out and softened by three boxes <see cref="HeatGlowSpread"/>
    /// pixels on a side, close to a bell's falloff, in its own colour, brightened so that its brightest reaches
    /// <see cref="HeatGlowBrightest"/>, as so few pixels glow; opaque all over, black where none reaches.
    /// </summary>
    private static RgbaPixel[] HeatGlowLight(RgbaPixel[] glow, int width, int height)
    {
        var channels = new float[3][];
        for (int c = 0; c < 3; c++)
        {
            var values = new float[glow.Length];
            for (int i = 0; i < values.Length; i++)
                values[i] = (c == 0 ? glow[i].R : c == 1 ? glow[i].G : glow[i].B) * (glow[i].A / 255f);
            for (int pass = 0; pass < 3; pass++)
            {
                values = Boxed(values, width, height, across: true);
                values = Boxed(values, width, height, across: false);
            }

            channels[c] = values;
        }

        float brightest = channels.Max(channel => channel.Length == 0 ? 0 : channel.Max());
        float gain = brightest > 0 ? HeatGlowBrightest / brightest : 0;
        var light = new RgbaPixel[glow.Length];
        for (int i = 0; i < light.Length; i++)
        {
            byte Of(float value) => (byte)Math.Min(255f, value * gain);
            light[i] = new RgbaPixel(Of(channels[0][i]), Of(channels[1][i]), Of(channels[2][i]));
        }

        return light;
    }

    /// <summary>Each value the mean of those within half a box of it, along rows or along columns; past the edges counts as none.</summary>
    private static float[] Boxed(float[] values, int width, int height, bool across)
    {
        var boxed = new float[values.Length];
        int lines = across ? height : width, length = across ? width : height, half = HeatGlowSpread / 2;
        for (int line = 0; line < lines; line++)
        {
            int At(int along) => across ? line * width + along : along * width + line;
            float sum = 0;
            for (int along = 0; along < Math.Min(half, length); along++)
                sum += values[At(along)];
            for (int along = 0; along < length; along++)
            {
                if (along + half < length)
                    sum += values[At(along + half)];
                if (along - half - 1 >= 0)
                    sum -= values[At(along - half - 1)];
                boxed[At(along)] = sum / HeatGlowSpread;
            }
        }

        return boxed;
    }
}
