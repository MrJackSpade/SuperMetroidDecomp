using SuperMetroid.AssetExtraction.Audio;
using SuperMetroid.AssetExtraction.Audio.Synthesis;
using SuperMetroid.Core.Audio;

namespace SuperMetroid.AssetExtraction.Engine;

/// <content>The cartridge's instruments, written by themselves for music that is written as its notes.</content>
internal sealed partial class EngineAudio
{
    /// <summary>The folder of the instruments.</summary>
    private const string InstrumentFolder = "instruments";

    /// <summary>The pitch every instrument sounds at its file's own rate, A4, in waves a second.</summary>
    private const double A4 = 440;

    /// <summary>The frames the S-DSP plays a second.</summary>
    private const double DspRate = 32000;

    /// <summary>How many frames a note held falls to a fifth of itself in where a step of its envelope is one frame long: each step takes a 256th of it, and it is a fifth after 1.6 times as many.</summary>
    private const double FramesOfAFall = 1.6 * 256;

    /// <summary>
    /// Writes the instruments of the bank every set of music is laid over that hold a note, each named for what it sounds as and in tune: its
    /// file's rate is the one its sample sounds A4 at. Beside it is how fast a note held on it falls, as its record has the
    /// S-DSP's envelope do; every one comes at once and is held from its loudest.
    /// </summary>
    private void WriteInstruments(ExtractedAudioAssetCatalog catalog)
    {
        AudioBank shared = AudioAssetCatalogDefinitions.Common.AudioSet;
        foreach ((int number, string name, double waves) in SharedInstrumentDefinitions.Held)
        {
            AudioInstrumentMetadata instrument = catalog.GetInstrumentBank(shared).Single(instrument => instrument.Instrument == number);
            ManagedPcmSample sample = catalog.GetSampleBank(shared).Samples[instrument.SourceOrNoiseRate];
            int loop = sample.LoopSampleIndex ?? throw new InvalidDataException($"The sample of instrument {number:x2}, the {name}, has no loop to be held by.");
            _tree.WriteInstrument($"{InstrumentFolder}/{name}.wav", (int)Math.Round(A4 * (sample.Samples.Length - loop) / waves), sample.Samples.Span, loop);
            int period = SnesDspTables.RatePeriod(instrument.Adsr2 & SnesDspRegisterLayout.Fields.AdsrSustainRateMask);
            _tree.WriteData($"{InstrumentFolder}/{name}.json", new InstrumentData { Decay = Math.Round(FramesOfAFall * period / DspRate, 3) }.Serialize());
        }
    }
}
