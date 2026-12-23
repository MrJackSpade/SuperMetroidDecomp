// Makes the three sounds of Maridia's glass tube with Pixel Effects on. The look of the liquids has two of them heard
// (glass_tube.luau): glass_tube_crack.ogg, the crack running; and glass_tube_water.ogg, from the burst, the sea breaking in and
// the water rushing in, with what is left ringing of the crack. The game plays the third in place of its own sound of the tube
// breaking, in the version heard with the music of the tube's room: red_brinstar/enemy_glass_tube_shatter.ogg, the glass
// shattering. The water is apart from it since the game's next sound of an enemy's or a shot's end cuts its last one off. All are
// muffled as the water closes over the tube. They are benwolfram's of pull request #5266.
//
// They are made here by arithmetic alone: noise drawn from a seeded chance, sine waves and filters. No recording, no
// instrument and nothing of the cartridge's is read or held in them. Recordings of real glass and water were listened to
// and measured to choose the numbers below (how loud over time, how the energy lies over the frequencies, how many ticks a
// second); none of their sound is here. The same sounds are made each time this is run.
//
//   dotnet run Mods/pixel_effects/Tools/bake-glass-tube-sounds.cs -- Mods/pixel_effects/Release/sounds
#:project ../../../Extractor/OggVorbisEncoder/OggVorbisEncoder.csproj
using System.Runtime.InteropServices;
using System.Text;
using OggVorbisEncoder;

return BakeGlassTubeSounds.Start(args);

/// <summary>Makes the sounds of the glass tube cracking and bursting, and writes them.</summary>
internal static class BakeGlassTubeSounds
{
    /// <summary>Windows's own: which failures of this program it shows in a dialog.</summary>
    /// <param name="mode">The failures kept from being shown, a bit each.</param>
    /// <returns>What they were before.</returns>
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    /// <summary>How many samples a second the sounds have, one channel of them, and how many of those an update of play lasts.</summary>
    private const int Rate = 48000, Update = Rate / 60;

    /// <summary>How well the sounds are encoded, as the asset maker encodes the game's.</summary>
    private const float Quality = 0.8f;

    /// <summary>The updates, from the crack's first picture, its pictures start on that are shown for longer than one.</summary>
    private static readonly int[] CrackSteps = [0, 12, 22, 30, 36, 42];

    /// <summary>How long the crack's sound grows for, and when the tube bursts, both in updates from the crack's first picture.</summary>
    private const int CrackGrows = 49, Bursts = 50;

    /// <summary>When the water is heard rushing in, and from when to when it closes over the tube, in updates after the burst.</summary>
    private const int RushesInAt = 3, EngulfsFrom = 35, EngulfedBy = 70;

    /// <summary>Each part's loudest moment, as a share of the most a sound can be: chosen by ear.</summary>
    private const double CrackLevel = 0.33, ShatterLevel = 0.27, BoomLevel = 0.11, RiverLevel = 0.23;

    /// <summary>How dull the sounds end, once the water has closed over the tube: they fall away above about this, in Hz.</summary>
    private const double EngulfedCutoff = 450;

    /// <summary>How much quieter the sounds end, once the water has closed over the tube, as a share of what they were, before their loud parts are squeezed.</summary>
    private const double EngulfedLevel = 0.6;

    /// <summary>Makes them; what goes wrong is written whole to the console's error output.</summary>
    /// <param name="args">The folder to write the sounds in, alone.</param>
    /// <returns>The program's exit code: 0 when they are written, 1 when something failed.</returns>
    public static int Start(string[] args)
    {
        if (OperatingSystem.IsWindows())
            SetErrorMode(0x0001 | 0x0002 | 0x8000);
        try
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            if (args.Length != 1)
                throw new ArgumentException("Give the folder to write the sounds in.");
            string room = Path.Combine(args[0], "red_brinstar");
            Directory.CreateDirectory(room);
            double[] crack = Crack();
            Write(Path.Combine(args[0], "glass_tube_crack.ogg"), crack);
            Write(Path.Combine(args[0], "glass_tube_water.ogg"), Water(crack));
            Write(Path.Combine(room, "enemy_glass_tube_shatter.ogg"), Shatter());
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.ToString());
            return 1;
        }
    }

    /// <summary>The crack running, from its first picture, with what is left ringing of it after the burst.</summary>
    private static double[] Crack() =>
        Levelled(Engulfed(Space(Crackle(new Maker(7), CrackSteps, CrackGrows), 0.8, 0.2), -Bursts), 2.0, CrackLevel);

    /// <summary>The glass shattering, from the burst.</summary>
    private static double[] Shatter() => Levelled(Engulfed(Space(Shower(new Maker(11)), 1.0, 0.2), 0), 4.0, ShatterLevel);

    /// <summary>
    /// The water, from the burst: the sea breaking in; a moment after, the water rushing in; and what is left ringing of the
    /// crack, whose own sound the look plays this in place of.
    /// </summary>
    /// <param name="crack">The crack's sound, whole.</param>
    private static double[] Water(double[] crack)
    {
        double[] boom = Levelled(Engulfed(WithOvertones(UnderwaterBoom(new Maker(31), 4.0)), 0), 3.0, BoomLevel);
        double[] river = Rushing(new Maker(41), 3.2);
        for (int i = 0; i < river.Length; i++)
        {
            double t = (double)i / Rate;
            river[i] *= 0.25 * Math.Pow(Math.Clamp(t / 0.25, 0, 1), 1.5) * (t < 1.4 ? 1 : Math.Exp(-(t - 1.4) / 0.6));
        }

        river = Levelled(Engulfed(Space(river, 0.8, 0.15), RushesInAt), 3.0, RiverLevel);
        double[] left = crack[(Bursts * Update)..];
        var water = new double[new[] { left.Length, boom.Length, (RushesInAt * Update) + river.Length }.Max()];
        Lay(water, 0, left);
        Lay(water, 0, boom);
        Lay(water, RushesInAt * Update, river);
        return water;
    }

    /// <summary>A sound of the burst muffled as the water closes over the tube.</summary>
    /// <param name="sound">The sound.</param>
    /// <param name="heardFrom">When it starts, in updates after the burst; below nought before it.</param>
    private static double[] Engulfed(double[] sound, int heardFrom) => Muffled(sound, (EngulfsFrom - heardFrom) / 60.0, (EngulfedBy - heardFrom) / 60.0);

    /// <summary>The sound with its loudest moment at <paramref name="level"/>, its loud parts squeezed by <paramref name="drive"/>.</summary>
    /// <param name="sound">The sound, at any level.</param>
    /// <param name="drive">How hard they are squeezed: near nought not at all.</param>
    /// <param name="level">The loudest it is to be, 1 being the most a sound can be.</param>
    private static double[] Levelled(double[] sound, double drive, double level)
    {
        double peak = Peak(sound), full = Math.Tanh(drive);
        return [.. sound.Select(s => Math.Tanh(drive * s / peak) / full * level)];
    }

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

    /// <summary>
    /// The sound as the water closing over it from <paramref name="from"/> to <paramref name="by"/> seconds in muffles
    /// it: open until then, then faded into a copy of itself with its top gone above <see cref="EngulfedCutoff"/> and
    /// its level at <see cref="EngulfedLevel"/>, and held there. A fade, not a filter swept down: a moving edge across a
    /// noisy sound is heard as a whoosh. The copy is filtered forward and back, so it keeps the sound's timing and the
    /// fade leaves its lows as they are; and with no resonance, so nothing rings at the edge.
    /// </summary>
    private static double[] Muffled(double[] sound, double from, double by)
    {
        Filter dull = Filter.Low(EngulfedCutoff, 0.5);
        double[] backward = dull.Run([.. dull.Run(sound).Reverse()]);
        double[] muffled = new double[sound.Length];
        for (int i = 0; i < sound.Length; i++)
        {
            double closed = Math.Clamp(((double)i / Rate - from) / (by - from), 0, 1);
            closed = closed * closed * (3 - (2 * closed));
            muffled[i] = (sound[i] * (1 - closed)) + (backward[sound.Length - 1 - i] * EngulfedLevel * closed);
        }

        return muffled;
    }

    private static double Peak(double[] sound) => Math.Max(1e-12, sound.Max(Math.Abs));

    // ---- The sounds ----

    /// <summary>
    /// A crack running: a few ticks a second all along, louder as it nears the burst, and a dense cluster of ticks at
    /// the start of each of its steps, opened by a strike, the later ones louder and with more knock in them.
    /// </summary>
    private static double[] Crackle(Maker maker, IReadOnlyList<int> steps, int burstAt)
    {
        double seconds = burstAt / 60.0;
        double[] sound = new double[(int)((seconds + 0.5) * Rate)];
        Lay(sound, 0, Texture(maker, seconds, _ => 25, t => 0.15 * (0.3 + t / seconds), _ => 1500, _ => 12000, 60, 250, 0.15, 0));
        for (int step = 0; step < steps.Count; step++)
        {
            double strength = (step + 1.0) / steps.Count;
            int at = (int)(steps[step] / 60.0 * Rate);
            // The step opens on a strike, so each cluster is heard on the update its picture shows, whatever the draw.
            Lay(sound, at, [.. Piece(maker, 1500, 12000, 60, 250, 0.15, 0.25 * strength).Select(s => s * 1.5 * (0.5 + 0.5 * strength))]);
            Lay(sound, at,
                Texture(maker, 0.12 + 0.1 * strength, _ => 120, t => (0.5 + 0.5 * strength) * Math.Exp(-t / 0.07), _ => 1500, _ => 12000, 60, 250, 0.15, 0.25 * strength));
        }

        return Top(sound);
    }

    /// <summary>The glass shattering: a bright strike with a little body, then a shower of pieces that fades after a second.</summary>
    private static double[] Shower(Maker maker)
    {
        double[] sound = Texture(maker, 1.5, t => t < 1.2 ? 110 : 30, t => t < 0.6 ? 1 : Math.Pow(10, -(t - 0.6) * 35 / 20),
            t => t < 0.15 ? 1200 : t < 0.6 ? 2500 : 1000, t => t < 0.6 ? 9000 : 14000, 150, 600, 0.06, 0);
        Lay(sound, 0, Texture(maker, 0.15, _ => 300, t => 0.45 * Math.Exp(-t / 0.05), _ => 800, _ => 9000, 20, 120, 0.4, 1.0));
        return Top(sound);
    }

    /// <summary>
    /// A large explosion under water: almost all under 250 Hz, nothing past about 1 kHz; full for over a second, then
    /// falling away fast; churning as the gas bubble pulses; a muffled thump first, falling in pitch.
    /// </summary>
    private static double[] UnderwaterBoom(Maker maker, double seconds)
    {
        int n = (int)(seconds * Rate);
        double[] sound = new double[n];
        (double Low, double High, double Gain)[] bands = [(15, 30, 0.6), (30, 60, 1.3), (60, 100, 0.85), (100, 160, 0.5), (160, 300, 0.4), (300, 700, 0.17), (700, 1100, 0.05)];
        foreach ((double low, double high, double gain) in bands)
        {
            double[] churn = Normalized(Filter.Low(maker.Next(3, 5)).Run(maker.Noise(n)));
            double[] band = Normalized(Filter.Band(low, high).Run(maker.Noise(n)));
            for (int i = 0; i < n; i++)
                sound[i] += band[i] * Math.Clamp(1 + 0.5 * churn[i], 0.25, 2.0) * gain;
        }

        double phase = 0;
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / Rate;
            double envelope = (1 - Math.Exp(-t / 0.015)) * (t < 1.3 ? Math.Pow(10, -t * 6 / 20) : Math.Pow(10, -(1.3 * 6 + (t - 1.3) * 22) / 20));
            phase += 2 * Math.PI * (35 + 45 * Math.Exp(-t / 0.08)) / Rate;
            sound[i] = sound[i] * envelope + 1.5 * Math.Sin(phase) * Math.Exp(-t / 0.25);
        }

        return Filter.Low(1100, Filter.FirstOfFour).Then(Filter.Low(1100, Filter.SecondOfFour)).Run(sound);
    }

    /// <summary>The boom with its own overtones, 150 to 400 Hz, beside it: small speakers carry those.</summary>
    private static double[] WithOvertones(double[] boom)
    {
        double peak = Peak(boom);
        double[] over = Filter.Band(150, 400).Run([.. boom.Select(s => Math.Tanh(4 * s / peak))]);
        double overPeak = Peak(over);
        return [.. boom.Select((s, i) => s / peak + 0.6 * over[i] / overPeak)];
    }

    /// <summary>
    /// A heavy river flowing: most of it 250 Hz to 2 kHz, falling about 6 dB an octave above, a fast churn deepest in
    /// the low end, and a dense mass of small bubbles in it.
    /// </summary>
    private static double[] Rushing(Maker maker, double seconds)
    {
        int n = (int)(seconds * Rate);
        double[] flow = new double[n];
        (double Low, double High, double Gain, double Depth)[] bands =
            [(120, 250, 0.55, 0.62), (250, 500, 0.75, 0.5), (500, 1000, 1.0, 0.42), (1000, 2000, 0.8, 0.35), (2000, 4000, 0.45, 0.31), (4000, 8000, 0.25, 0.3), (8000, 14000, 0.12, 0.3)];
        foreach ((double low, double high, double gain, double depth) in bands)
        {
            double[] band = Normalized(Filter.Band(low, high).Run(maker.Noise(n)));
            double[] churn = Normalized(Filter.Band(4, 25).Run(maker.Noise(n)));
            for (int i = 0; i < n; i++)
                flow[i] += band[i] * Math.Clamp(1 + depth * 1.4 * churn[i], 0.05, 3) * gain;
        }

        double[] bubbles = new double[n];
        for (double time = maker.Exponential(2500); (int)(time * Rate) < n; time += maker.Exponential(2500))
        {
            // A bubble rings at about 3.26 kHz over its radius in millimetres, rising as it goes, and dies fast.
            double radius = maker.LogNormal(0.6, 0.5), pitch = 3260 / radius, decay = 0.002 + 0.003 * radius, rise = maker.Next(0.05, 0.2);
            double loudness = maker.Next(0.2, 1), phase = 0;
            int start = (int)(time * Rate), length = (int)(decay * 6 * Rate);
            for (int i = 0; i < length && start + i < n; i++)
            {
                double t = (double)i / Rate;
                phase += 2 * Math.PI * pitch * (1 + rise * t / decay) / Rate;
                bubbles[start + i] += Math.Sin(phase) * Math.Exp(-t / decay) * loudness;
            }
        }

        double flowSpread = Spread(flow), bubbleSpread = Spread(bubbles);
        return Top([.. flow.Select((f, i) => f / flowSpread + 0.6 * bubbles[i] / bubbleSpread)]);
    }

    // ---- Glass ----

    /// <summary>
    /// Pieces of glass struck, laid <paramref name="rate"/> a second and as loud as <paramref name="loudness"/> says, each
    /// ringing between <paramref name="low"/> and <paramref name="high"/>, over <paramref name="seconds"/>.
    /// </summary>
    private static double[] Texture(Maker maker, double seconds, Func<double, double> rate, Func<double, double> loudness,
        Func<double, double> low, Func<double, double> high, double sharpest, double sharpestOf, double click, double knock)
    {
        double[] sound = new double[(int)((seconds + 0.1) * Rate)];
        for (double time = maker.Exponential(rate(0)); time < seconds; time += maker.Exponential(Math.Max(rate(time), 1e-3)))
        {
            double[] piece = Piece(maker, low(time), high(time), sharpest, sharpestOf, click, knock);
            double gain = loudness(time) * maker.LogNormal(0, 0.5);
            int start = (int)(time * Rate);
            for (int i = 0; i < piece.Length && start + i < sound.Length; i++)
                sound[start + i] += piece[i] * gain;
        }

        return sound;
    }

    /// <summary>
    /// One piece struck: a very short burst of noise rung through four resonances of the glass (noisy, not pure tones,
    /// as the real thing measured), with a little of the strike's click, and a low knock where the pane is hit hard.
    /// </summary>
    private static double[] Piece(Maker maker, double low, double high, double qLow, double qHigh, double click, double knock)
    {
        int n = (int)(0.06 * Rate);
        double strikeDecay = maker.Next(0.0002, 0.0012);
        double[] strike = maker.Noise(n);
        for (int i = 0; i < n; i++)
            strike[i] *= Math.Exp(-i / (strikeDecay * Rate));
        double[] piece = new double[n];
        for (int mode = 0; mode < 4; mode++)
        {
            double pitch = Math.Exp(maker.Next(Math.Log(low), Math.Log(high))), q = maker.Next(qLow, qHigh);
            double gain = maker.Next(0.4, 1.0) * Math.Sqrt(q / 30);
            double[] rung = Filter.Peak(pitch, q).Run(strike);
            for (int i = 0; i < n; i++)
                piece[i] += rung[i] * gain;
        }

        double[] snap = Filter.High(1500).Run(strike);
        for (int i = 0; i < n; i++)
            piece[i] += click * snap[i];
        if (knock > 0)
        {
            double[] body = Filter.Band(250, 1500).Run(maker.Noise(n));
            for (int i = 0; i < n; i++)
                piece[i] += knock * body[i] * Math.Exp(-i / (0.008 * Rate));
        }

        return piece;
    }

    // ---- Shared work ----

    /// <summary>
    /// The sound in a cave: itself, and itself heard through a fading, darkened noise that lasts
    /// <paramref name="seconds"/>, <paramref name="wet"/> of the way.
    /// </summary>
    private static double[] Space(double[] sound, double seconds, double wet)
    {
        var maker = new Maker(97);
        int n = (int)(seconds * Rate);
        double[] echo = Filter.Low(4000).Run(maker.Noise(n));
        double energy = 0;
        for (int i = 0; i < n; i++)
        {
            echo[i] *= Math.Exp(-i / (0.22 * Rate));
            energy += echo[i] * echo[i];
        }

        double scale = 1 / Math.Sqrt(energy);
        double[] heard = Convolve(sound, echo);
        for (int i = 0; i < heard.Length; i++)
            heard[i] = heard[i] * scale * wet * 1.5 + (i < sound.Length ? sound[i] * (1 - wet) : 0);
        return heard;
    }

    /// <summary>Nothing above 14 kHz: past that it only hisses.</summary>
    private static double[] Top(double[] sound) => Filter.Low(14000, Filter.FirstOfFour).Then(Filter.Low(14000, Filter.SecondOfFour)).Run(sound);

    private static void Lay(double[] into, int at, double[] sound)
    {
        for (int i = 0; i < sound.Length && at + i < into.Length; i++)
            into[at + i] += sound[i];
    }

    private static double Spread(double[] sound) => Math.Max(1e-12, Math.Sqrt(sound.Sum(s => s * s) / sound.Length));

    private static double[] Normalized(double[] sound)
    {
        double spread = Spread(sound);
        return [.. sound.Select(s => s / spread)];
    }

    /// <summary><paramref name="a"/> convolved with <paramref name="b"/>, by way of the Fourier transform.</summary>
    private static double[] Convolve(double[] a, double[] b)
    {
        int length = a.Length + b.Length - 1, size = 1;
        while (size < length)
            size <<= 1;
        double[] aRe = new double[size], aIm = new double[size], bRe = new double[size], bIm = new double[size];
        a.CopyTo(aRe, 0);
        b.CopyTo(bRe, 0);
        Fourier(aRe, aIm, false);
        Fourier(bRe, bIm, false);
        for (int i = 0; i < size; i++)
            (aRe[i], aIm[i]) = ((aRe[i] * bRe[i]) - (aIm[i] * bIm[i]), (aRe[i] * bIm[i]) + (aIm[i] * bRe[i]));
        Fourier(aRe, aIm, true);
        return [.. aRe.Take(length).Select(v => v / size)];
    }

    /// <summary>The fast Fourier transform in place, of a length that is a power of two; unscaled either way.</summary>
    private static void Fourier(double[] re, double[] im, bool inverse)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1)
                j ^= bit;
            j ^= bit;
            if (i < j)
            {
                (re[i], re[j]) = (re[j], re[i]);
                (im[i], im[j]) = (im[j], im[i]);
            }
        }

        for (int span = 2; span <= n; span <<= 1)
        {
            double angle = (inverse ? 2 : -2) * Math.PI / span;
            double stepRe = Math.Cos(angle), stepIm = Math.Sin(angle);
            for (int start = 0; start < n; start += span)
            {
                double wRe = 1, wIm = 0;
                for (int k = 0; k < span / 2; k++)
                {
                    int even = start + k, odd = even + (span / 2);
                    double oddRe = (re[odd] * wRe) - (im[odd] * wIm), oddIm = (re[odd] * wIm) + (im[odd] * wRe);
                    (re[odd], im[odd]) = (re[even] - oddRe, im[even] - oddIm);
                    (re[even], im[even]) = (re[even] + oddRe, im[even] + oddIm);
                    (wRe, wIm) = ((wRe * stepRe) - (wIm * stepIm), (wRe * stepIm) + (wIm * stepRe));
                }
            }
        }
    }

    /// <summary>The random numbers a sound is made from: the same every time for the same seed.</summary>
    private sealed class Maker(int seed)
    {
        private readonly Random _random = new(seed);

        public double Next(double from, double to) => from + (_random.NextDouble() * (to - from));

        public double Normal()
        {
            double u = 1 - _random.NextDouble(), v = _random.NextDouble();
            return Math.Sqrt(-2 * Math.Log(u)) * Math.Cos(2 * Math.PI * v);
        }

        public double LogNormal(double mean, double spread) => Math.Exp(mean + (spread * Normal()));

        public double Exponential(double rate) => -Math.Log(1 - _random.NextDouble()) / rate;

        public double[] Noise(int length)
        {
            double[] noise = new double[length];
            for (int i = 0; i < length; i++)
                noise[i] = Normal();
            return noise;
        }
    }

    /// <summary>Second-order filter sections run one after another, each designed by the bilinear transform.</summary>
    private sealed class Filter
    {
        /// <summary>The Butterworth fourth order's two sections' sharpness.</summary>
        public const double FirstOfFour = 0.5411961001461970, SecondOfFour = 1.3065629648763766;

        /// <summary>The Butterworth second order's sharpness, the square root of a half.</summary>
        public const double Butterworth = 0.7071067811865476;

        private readonly List<(double B0, double B1, double B2, double A1, double A2)> _sections = [];

        public static Filter Low(double cutoff, double q = Butterworth)
        {
            (double cos, double alpha) = Angle(cutoff, q);
            return new Filter().With((1 - cos) / 2, 1 - cos, (1 - cos) / 2, 1 + alpha, -2 * cos, 1 - alpha);
        }

        public static Filter High(double cutoff, double q = Butterworth)
        {
            (double cos, double alpha) = Angle(cutoff, q);
            return new Filter().With((1 + cos) / 2, -(1 + cos), (1 + cos) / 2, 1 + alpha, -2 * cos, 1 - alpha);
        }

        /// <summary>Between <paramref name="low"/> and <paramref name="high"/>: a high-pass and a low-pass, each second order.</summary>
        public static Filter Band(double low, double high) => High(low).Then(Low(high));

        /// <summary>A resonance at <paramref name="centre"/>, its peak at unity, its width the centre over <paramref name="q"/>.</summary>
        public static Filter Peak(double centre, double q)
        {
            double w = 2 * Math.PI * Math.Min(centre, Rate * 0.45) / Rate, beta = Math.Tan(w / q / 2), gain = 1 / (1 + beta);
            return new Filter().With(1 - gain, 0, -(1 - gain), 1, -2 * gain * Math.Cos(w), (2 * gain) - 1);
        }

        public Filter Then(Filter next)
        {
            _sections.AddRange(next._sections);
            return this;
        }

        public double[] Run(double[] input)
        {
            double[] output = [.. input];
            foreach ((double b0, double b1, double b2, double a1, double a2) in _sections)
            {
                double z1 = 0, z2 = 0;
                for (int i = 0; i < output.Length; i++)
                {
                    double x = output[i], y = (b0 * x) + z1;
                    z1 = (b1 * x) - (a1 * y) + z2;
                    z2 = (b2 * x) - (a2 * y);
                    output[i] = y;
                }
            }

            return output;
        }

        private static (double Cos, double Alpha) Angle(double cutoff, double q)
        {
            double w = 2 * Math.PI * Math.Min(cutoff, Rate * 0.45) / Rate;
            return (Math.Cos(w), Math.Sin(w) / (2 * q));
        }

        private Filter With(double b0, double b1, double b2, double a0, double a1, double a2)
        {
            _sections.Add((b0 / a0, b1 / a0, b2 / a0, a1 / a0, a2 / a0));
            return this;
        }
    }
}
