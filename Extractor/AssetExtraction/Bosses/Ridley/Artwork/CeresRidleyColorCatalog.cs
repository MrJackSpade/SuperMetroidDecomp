using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Ridley;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;

/// <summary>
/// The extracted Ceres Ridley, shared Norfair Ridley health, and private Baby draw colors, every family kept as extracted.
/// </summary>
public sealed partial class CeresRidleyColorCatalog
{
    /// <summary>The extracted start colours: the door's, the container's and the Baby's.</summary>
    private readonly ColourRows start;
    /// <summary>The extracted eye-fade shades.</summary>
    private readonly ColourRows eyeFade;
    /// <summary>The extracted body-fade shades.</summary>
    private readonly ColourRows bodyFade;
    /// <summary>The extracted health bands.</summary>
    private readonly KeyedColourRows<RidleyHealthShade> health;
    /// <summary>The extracted alarm steps.</summary>
    private readonly ColourRows alarm;
    /// <summary>The extracted retreat background colours.</summary>
    private readonly ColourRows retreatBg;
    /// <summary>The extracted retreat shared colours.</summary>
    private readonly ColourRows retreatShared;
    /// <summary>Each Baby shade's extracted colours.</summary>
    private readonly Dictionary<CeresBabyShade, ColourRows> baby;

    /// <summary>Keeps every complete extracted colour family.</summary>
    /// <param name="start">The start colours.</param>
    /// <param name="eyeFade">The eye fade's shades.</param>
    /// <param name="bodyFade">The body fade's shades.</param>
    /// <param name="health">The health bands.</param>
    /// <param name="alarm">The alarm steps.</param>
    /// <param name="retreat">The retreat's background and shared colours.</param>
    /// <param name="baby">Each Baby shade's colours.</param>
    /// <exception cref="InvalidDataException">A family is missing a row, a shade or a colour.</exception>
    internal CeresRidleyColorCatalog(RgbColor[] start, RgbColor[][] eyeFade, RgbColor[][] bodyFade, IReadOnlyDictionary<RidleyHealthShade, RgbColor[]> health,
        RgbColor[][] alarm, CeresRidleyRetreatColours retreat, CeresBabyShadeColours baby)
    {
        this.start = new ColourRows(start, CeresRidleyColorFormat.StartColorCount, "Ceres Ridley start");
        this.eyeFade = new ColourRows(eyeFade, CeresRidleyColorFormat.EyeFadeShadeCount,
            CeresRidleyColorFormat.EyeFadeColorCount, "Ceres Ridley eye fade");
        this.bodyFade = new ColourRows(bodyFade, RidleyShadeDefinitions.BodyFadeShadeCount,
            CeresRidleyColorFormat.BodyFadeColorCount, "Ceres Ridley body fade");
        this.health = new KeyedColourRows<RidleyHealthShade>(health, RidleyHealthShadeDefinitions.LeastHurtFirst,
            CeresRidleyColorFormat.HealthColorCount, "Ceres Ridley health");
        this.alarm = new ColourRows(alarm, CeresRidleyColorFormat.AlarmStepCount,
            CeresRidleyColorFormat.AlarmColorCount, "Ceres Ridley alarm");
        Ensure.NotNull(retreat);
        retreatBg = new ColourRows(retreat.Background, CeresRidleyColorFormat.RetreatBgColorCount, "Ceres Ridley retreat BG");
        retreatShared = new ColourRows(retreat.Shared, CeresRidleyColorFormat.RetreatSharedColorCount,
            "Ceres Ridley retreat shared");
        this.baby = Enum.GetValues<CeresBabyShade>().ToDictionary(shade => shade,
            shade => new ColourRows(baby.Of(shade), CeresRidleyColorFormat.BabyColorCount, $"Ceres Ridley Baby {shade}"));
    }

    /// <summary>One of the fifteen extracted colours of Ridley's retreat background.</summary>
    /// <param name="color">The colour, 0 through 14, the palette's transparent first colour not counted.</param>
    public RgbColor ResolveRetreatBg(int color) => retreatBg.Colour(color);

    /// <summary>One of the eight extracted colours the retreat shares with the start's first palette.</summary>
    /// <param name="color">The colour, 0 through 7, the palette's transparent first colour not counted.</param>
    public RgbColor ResolveRetreatShared(int color) => retreatShared.Colour(color);

    /// <summary>One of the extracted start colours.</summary>
    /// <param name="color">The colour's place in the run, from 0: the door's and container's row, then the Baby's.</param>
    internal RgbColor ResolveStart(int color) => start.Colour(color);

    /// <summary>One extracted colour of an eye-fade shade.</summary>
    /// <param name="shade">The shade as the cartridge stores them, from 0, his eyes' own colours, to the darkest.</param>
    /// <param name="color">The colour among his eyes', from 0.</param>
    internal RgbColor ResolveEyeFade(int shade, int color) => eyeFade.Colour(shade, color);

    /// <summary>One extracted colour of a body-fade shade.</summary>
    /// <param name="shade">The fade's step, from 0 in the order they show.</param>
    /// <param name="color">The colour, from 0, the palette's transparent first colour not counted.</param>
    internal RgbColor ResolveBodyFade(int shade, int color) => bodyFade.Colour(shade, color);

    /// <summary>One extracted colour of a health band.</summary>
    /// <param name="band">How hurt he is.</param>
    /// <param name="color">The colour, from 0, the palette's transparent first colour not counted.</param>
    internal RgbColor ResolveHealth(RidleyHealthShade band, int color) =>
        health.Colour(band, color);

    /// <summary>One extracted colour of an alarm step.</summary>
    /// <param name="step">The self-destruct alarm's step, from 0.</param>
    /// <param name="color">The colour among the warning title's, from 0, the transparent first colour not counted.</param>
    internal RgbColor ResolveAlarm(int step, int color) => alarm.Colour(step, color);

    /// <summary>One extracted colour of a Baby shade.</summary>
    /// <param name="shade">The shade the Baby glows with.</param>
    /// <param name="color">The colour, 0 through 14, the palette's transparent first colour not counted.</param>
    /// <exception cref="ArgumentOutOfRangeException">The shade is undefined or the colour is outside it.</exception>
    internal RgbColor ResolveBaby(CeresBabyShade shade, int color) => baby.TryGetValue(shade, out ColourRows? colours)
        ? colours.Colour(color)
        : throw new ArgumentOutOfRangeException(nameof(shade), shade, "Undefined Ceres Baby shade.");
}
