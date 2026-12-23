using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Ridley;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;

/// <summary>Lower Norfair Ridley's extracted initial and arena-reveal colours, kept as extracted.</summary>
public sealed partial class NorfairRidleyColorCatalog
{
    /// <summary>The extracted initial colours.</summary>
    private readonly ColourRows initial;
    /// <summary>The extracted reveal steps.</summary>
    private readonly ColourRows reveal;

    /// <summary>Keeps the complete extracted initial palette and reveal steps.</summary>
    /// <param name="initial">The initial palette's colours.</param>
    /// <param name="reveal">Each reveal step's colours.</param>
    /// <exception cref="InvalidDataException">A step or a colour is missing.</exception>
    internal NorfairRidleyColorCatalog(RgbColor[] initial, RgbColor[][] reveal)
    {
        this.initial = new ColourRows(initial, NorfairRidleyColorFormat.InitialColorCount, "Norfair Ridley initial");
        this.reveal = new ColourRows(reveal, NorfairRidleyRevealDefinitions.RevealStepCount,
            NorfairRidleyColorFormat.RevealColorCount, "Norfair Ridley reveal");
    }

    /// <summary>One of Ridley's extracted initial colours.</summary>
    /// <param name="color">The colour's place in the run his initialization loads, from 0, colour zero of the first row.</param>
    internal RgbColor ResolveInitial(int color) => initial.Colour(color);

    /// <summary>One extracted colour of a reveal step.</summary>
    /// <param name="step">The step of his arena's fading in, from 0.</param>
    /// <param name="color">The colour, from 0, the palette's transparent first colour not counted.</param>
    internal RgbColor ResolveReveal(int step, int color) => reveal.Colour(step, color);
}
