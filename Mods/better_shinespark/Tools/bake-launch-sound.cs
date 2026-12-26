// Makes the rush of air a shinespark launches with, with Launch Sound on: room_shinespark.1.ogg, a second layer of the game's own
// sound of a launch, room_shinespark.ogg, which the game plays along with it.
//
// It is made here by arithmetic alone: noise from a shift register as an old console's sound chip has it, a thump of a falling
// triangle wave, and filters. No recording, no instrument and nothing of the cartridge's is read or held in it. The same sound
// is made each time this is run.
//
//   dotnet run Mods/better_shinespark/Tools/bake-launch-sound.cs -- Mods/better_shinespark/Release/options/launch_sound/sounds
#:project ../../../Extractor/OggVorbisEncoder/OggVorbisEncoder.csproj
using System.Runtime.InteropServices;
using System.Text;
using OggVorbisEncoder;

return BakeLaunchSound.Start(args);

/// <summary>Makes the rush of air of a shinespark's launch, and writes it.</summary>
internal static class BakeLaunchSound
{
    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>How many samples a second the sound has, one channel of them.</summary>
    private const int Rate = 48000;

    /// <summary>The rate the air is made at, that of the chip, and that of the sample a chip would keep it as.</summary>
    private const int AirRate = 32000, SampleRate = AirRate / 2;

    /// <summary>How well the sound is encoded, as the asset maker encodes the game's.</summary>
    private const float Quality = 0.8f;

    /// <summary>How many updates of play the sound lasts, sixty to a second, the last of them dying away.</summary>
    private const int Updates = 115, DyingUpdates = 6;

    /// <summary>Its loudest moment, as a share of the most a sound can be: chosen by ear, and with room left for the launch it is played along with.</summary>
    private const double Level = 0.45;

    /// <summary>The rates the chip's noise can run at, near enough.</summary>
    private static readonly double[] NoiseRates = [500, 640, 800, 1000, 1300, 1600, 2000, 2700, 3200, 4000, 5300, 6400, 8000, 10700, 16000, 32000];

    /// <summary>Makes it; what goes wrong is written whole to the console's error output.</summary>
    /// <param name="args">The folder to write the sound in, alone.</param>
    /// <returns>The program's exit code: 0 when it is written, 1 when something failed.</returns>
    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            if (args.Length != 1)
                throw new ArgumentException("Give the folder to write the sound in.");
            Directory.CreateDirectory(args[0]);
            Write(Path.Combine(args[0], "room_shinespark.1.ogg"), Dying(Leveled(Played(Halved(Air())), Level)));
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>How loud the air is so many seconds in: up in three updates, down fast, then slowly.</summary>
    private static double Swell(double seconds) => seconds < 0.05
        ? 0.52 + 9.6 * seconds
        : 0.63 * Math.Exp((0.05 - seconds) / 0.045) + 0.15 * Math.Exp(-seconds / 0.9) + 0.21;

    /// <summary>A thump, and noise that opens wide and settles: its body and its hiss, each changed once an update.</summary>
    private static double[] Air()
    {
        int frames = AirRate * Updates / 60;
        double[] body = Noise(frames, seconds => 1000 + 3000 * Math.Exp(-seconds / 0.12)), high = Noise(frames, seconds => 3200 + 10000 * Math.Exp(-seconds / 0.25));
        body = Evened(Averaged(body, 20));
        high = Evened([.. high.Zip(Averaged(high, 24), (sound, low) => sound - low)]);
        double turned = 0;
        var air = new double[frames];
        for (int at = 0; at < frames; at++)
        {
            double seconds = at / (double)AirRate, step = Math.Floor(seconds * 60) / 60;
            turned += (44 + 90 * Math.Exp(-step / 0.09)) / AirRate;
            double thump = 2 / Math.PI * Math.Asin(Math.Sin(2 * Math.PI * turned)) * Math.Min(1, seconds / 0.008) * Math.Exp(-step / 0.2);
            air[at] = Swell(step) * (0.62 * body[at] + 0.42 * high[at] * (0.6 + 0.4 * Math.Exp(-step / 0.4))) + 1.5 * thump;
        }

        return air;
    }

    /// <summary>The chip's noise, a shift register of fifteen bits, clocked at the rate of the chip's nearest the one asked for on each update.</summary>
    private static double[] Noise(int frames, Func<double, double> rate)
    {
        int register = 0x4000;
        double clock = 0;
        var noise = new double[frames];
        for (int at = 0; at < frames; at++)
        {
            double asked = rate(Math.Floor(at * 60.0 / AirRate) / 60);
            clock += NoiseRates.MinBy(one => Math.Abs(Math.Log(one / asked))) / AirRate;
            if (clock >= 1)
            {
                clock--;
                register = register >> 1 | ((register ^ register >> 1) & 1) << 14;
            }

            noise[at] = register / 16384.0 - 1;
        }

        return noise;
    }

    /// <summary>Every other sample, what is too high for them taken out first.</summary>
    private static double[] Halved(double[] sound)
    {
        const int reach = 32;
        const double cut = 0.24;
        double[] taps = [.. Enumerable.Range(-reach, reach * 2 + 1).Select(tap =>
            (tap == 0 ? 2 * cut : Math.Sin(2 * Math.PI * cut * tap) / (Math.PI * tap)) * (0.54 + 0.46 * Math.Cos(Math.PI * tap / reach)))];
        var half = new double[sound.Length / 2];
        for (int at = 0; at < half.Length; at++)
        {
            for (int tap = -reach; tap <= reach; tap++)
            {
                int from = at * 2 + tap;
                if (from >= 0 && from < sound.Length)
                    half[at] += sound[from] * taps[tap + reach];
            }
        }

        return half;
    }

    /// <summary>The sample played, each frame smoothed between four of its samples, which dulls its top as a chip's playing does.</summary>
    private static double[] Played(double[] sample)
    {
        var played = new double[Updates * Rate / 60];
        for (int at = 0; at < played.Length; at++)
        {
            double place = at * (double)SampleRate / Rate;
            int from = (int)place;
            double past = place - from, left = 1 - past;
            double[] taps = [left * left * left / 6, (4 - 6 * past * past + 3 * past * past * past) / 6, (4 - 6 * left * left + 3 * left * left * left) / 6, past * past * past / 6];
            for (int tap = 0; tap < 4; tap++)
            {
                int index = from + tap - 1;
                if (index >= 0 && index < sample.Length)
                    played[at] += sample[index] * taps[tap];
            }
        }

        return played;
    }

    /// <summary>The sound let out over its last updates, so that it ends without a click.</summary>
    private static double[] Dying(double[] sound) =>
        [.. sound.Select((sample, at) => sample * Math.Min(1, (sound.Length - 1 - at) / (DyingUpdates * Rate / 60.0)))];

    /// <summary>Each sample the average of as many about it.</summary>
    private static double[] Averaged(double[] sound, int about)
    {
        var averaged = new double[sound.Length];
        double sum = 0;
        for (int at = -about; at < sound.Length; at++)
        {
            int coming = at + about / 2, going = coming - about;
            sum += coming >= 0 && coming < sound.Length ? sound[coming] : 0;
            sum -= going >= 0 && going < sound.Length ? sound[going] : 0;
            if (at >= 0)
                averaged[at] = sum / about;
        }

        return averaged;
    }

    /// <summary>The sound at a loudness of one, about its middle.</summary>
    private static double[] Evened(double[] sound)
    {
        double middle = sound.Average(), loudness = Math.Sqrt(sound.Average(sample => (sample - middle) * (sample - middle)));
        return [.. sound.Select(sample => sample / loudness)];
    }

    /// <summary>The sound with its loudest sample at <paramref name="most"/>.</summary>
    private static double[] Leveled(double[] sound, double most)
    {
        double loudest = Peak(sound);
        return [.. sound.Select(sample => sample / loudest * most)];
    }

    /// <summary>How loud the loudest sample is.</summary>
    private static double Peak(double[] sound) => sound.Max(Math.Abs);

    /// <summary>Writes a sound as an Ogg Vorbis file of one channel, played once.</summary>
    /// <param name="path">The file.</param>
    /// <param name="sound">Its samples, none louder than 1.</param>
    /// <exception cref="InvalidDataException">It is louder than a sound can be.</exception>
    private static void Write(string path, double[] sound)
    {
        double peak = Peak(sound);
        if (peak >= 1)
            throw new InvalidDataException($"{path} would be cut off at its loudest, {peak:0.00} of the most a sound can be.");
        VorbisInfo info = VorbisInfo.InitVariableBitRate(1, Rate, Quality);
        var stream = new OggStream(1);
        using FileStream file = File.Create(path);

        void Pages(bool flush)
        {
            while (stream.PageOut(out OggPage page, flush))
            {
                file.Write(page.Header, 0, page.Header.Length);
                file.Write(page.Body, 0, page.Body.Length);
            }
        }

        stream.PacketIn(HeaderPacketBuilder.BuildInfoPacket(info));
        stream.PacketIn(HeaderPacketBuilder.BuildCommentsPacket(new Comments()));
        stream.PacketIn(HeaderPacketBuilder.BuildBooksPacket(info));
        Pages(flush: true);
        var encoding = ProcessingState.Create(info);

        void Packets()
        {
            while (encoding.PacketOut(out OggPacket packet))
            {
                stream.PacketIn(packet);
                Pages(flush: false);
            }
        }

        const int most = 1024;
        for (int from = 0; from < sound.Length; from += most)
        {
            float[] block = [.. sound.Skip(from).Take(most).Select(s => (float)s)];
            encoding.WriteData([block], block.Length);
            Packets();
        }

        encoding.WriteEndOfStream();
        Packets();
        Pages(flush: true);
        Console.WriteLine($"{path}: {(double)sound.Length / Rate:0.00} seconds, {peak:0.00} at its loudest, {file.Length} bytes");
    }
}
