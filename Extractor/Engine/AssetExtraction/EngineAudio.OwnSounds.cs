using System.Globalization;
using SuperMetroid.AssetExtraction.Audio;
using SuperMetroid.AssetExtraction.Audio.Synthesis;
using SuperMetroid.Core.Audio;

namespace SuperMetroid.AssetExtraction.Engine;

internal sealed partial class EngineAudio
{
    /// <summary>
    /// The request whose place the project's own sounds are played in (<see cref="OwnSounds"/>): Samus's library's
    /// saving sound, which plays four channels.
    /// </summary>
    private const SoundEffectLibrary OwnSoundLibrary = SoundEffectLibrary.Samus;

    /// <inheritdoc cref="OwnSoundLibrary"/>
    private const int OwnSoundCommand = 0x2E;

    /// <summary>
    /// Sounds of the project's own, no request of the old game's, written as sound programs in its instructions and
    /// played through its driver and the shared bank's instruments from the ROM, so each is made from the player's own
    /// ROM as the old game's are. Each is one or more layers, rendered apart and heard together; a layer is its
    /// channels' programs, split by <c>;</c>. A channel is notes, each <c>instrument,volume,pan,note,length</c> in hex,
    /// and slides, <c>s:delay,note</c>, which glide the next note to that note after the delay.
    /// </summary>
    /// <remarks>
    /// The light that puts on a suit: its rise out of Samus, a soft tone up over the ice sparkle; each piece clamping
    /// on, a heavy metal hit over a low thump and a clank; and its closing, the piece's hit drawn out and doubled with
    /// the suit's own tones beneath it.
    /// </remarks>
    private static readonly (string Name, string[] Layers)[] OwnSounds =
    [
        ("suit_light_rise",
        [
            "s:60,B0 06,50,0A,94,20 06,40,0A,B0,30 06,20,0A,B0,20 ; s:60,BB 06,38,0A,9F,20 06,30,0A,BB,30 06,14,0A,BB,20 ; "
            + "10,30,0A,B9,06 10,28,0A,BE,06 10,20,0A,C2,06 10,18,0A,C5,06 10,10,0A,C7,08",
        ]),
        ("suit_light_piece",
        [
            "08,D0,0A,A0,02 08,C8,0A,94,14 ; 00,D0,0A,88,12 ; 02,A0,0A,A4,02 02,60,0A,A6,03 02,30,0A,A6,03",
        ]),
        ("suit_light_closes",
        [
            "08,D0,0A,A0,02 08,D0,0A,8C,04 08,D0,0A,87,10 08,A0,0A,87,10 08,70,0A,87,10 08,40,0A,87,10 08,20,0A,87,10 ; "
            + "00,D8,0A,80,10 00,D8,0A,80,10 00,A0,0A,80,10 00,60,0A,80,10 00,30,0A,80,10 ; "
            + "02,D0,0A,A4,02 02,80,0A,A6,02 02,D0,0A,A1,02 02,A0,0A,A3,03 02,60,0A,A3,05 02,30,0A,A3,06 ; "
            + "09,D0,0A,87,06 s:C0,C7 05,D0,0A,80,30 05,70,0A,C7,20 05,30,0A,C7,20",
            "05,D0,0A,80,60 05,A0,0A,80,30 05,60,0A,80,30 05,30,0A,80,30 05,10,0A,80,30 ; "
            + "06,D0,0A,80,60 06,90,0A,80,30 06,50,0A,80,30 06,20,0A,80,30 ; "
            + "08,D0,0A,80,06 08,D0,0A,80,30 08,A0,0A,80,20 08,60,0A,80,20 08,30,0A,80,20 08,10,0A,80,20 ; "
            + "00,00,0A,80,05 00,D8,0A,80,18 00,C0,0A,80,18 00,80,0A,80,18 00,50,0A,80,18 00,28,0A,80,18 00,10,0A,80,18",
        ]),
    ];

    /// <summary>Writes the project's own sounds (<see cref="OwnSounds"/>), each rendered from <paramref name="catalog"/>.</summary>
    private void WriteOwnSounds(ExtractedAudioAssetCatalog catalog)
    {
        foreach ((string name, string[] layers) in OwnSounds)
        {
            short[] heard = Together(layers.Select(layer => SoundEffectRendering.RenderOwnPrograms(
                catalog, OwnSoundLibrary, OwnSoundCommand, [.. layer.Split(';').Select(Program)], Rate)));
            _tree.WriteSound($"{SoundFolder}/{name}.ogg", EngineAssetTree.EncodeSound(name, Rate.SampleRate, heard).File(null));
        }
    }

    /// <summary>The sound-program bytes of one channel of <see cref="OwnSounds"/>, ended.</summary>
    internal static byte[] Program(string channel)
    {
        static IEnumerable<byte> Hex(string values) => values.Split(',').Select(value => byte.Parse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture));

        const byte slide = 0xF5, end = 0xFF;
        var bytes = new List<byte>();
        foreach (string token in channel.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (token.StartsWith("s:", StringComparison.Ordinal))
            {
                bytes.Add(slide);
                bytes.AddRange(Hex(token[2..]));
            }
            else
            {
                bytes.AddRange(Hex(token));
            }
        }

        bytes.Add(end);
        return [.. bytes];
    }

    /// <summary>Clips heard together: their samples added, from each one's start, held within a sample's reach.</summary>
    internal static short[] Together(IEnumerable<short[]> clips)
    {
        short[][] all = [.. clips];
        int[] sum = new int[all.Max(clip => clip.Length)];
        foreach (short[] clip in all)
        {
            for (int i = 0; i < clip.Length; i++)
                sum[i] += clip[i];
        }

        return [.. sum.Select(sample => (short)Math.Clamp(sample, short.MinValue, short.MaxValue))];
    }
}
