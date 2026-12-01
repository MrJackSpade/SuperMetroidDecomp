using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Engine.Audio;
using Microsoft.Win32.SafeHandles;
using Godot;

namespace Game.Tools;

/// <summary>
/// A recording of the game as fast as the machine draws it: each frame the window draws, read back and handed to
/// ffmpeg, which encodes it on the graphics card's own HEVC encoder while the game goes on, and the game's sound, mixed an update at a
/// time (<see cref="MixedSoundOutput"/>) into a WAV file beside it. A frame is read back without waiting for the card
/// (<see cref="GlFrameReader"/>) and written to ffmpeg straight from where it was read into, on a thread of its own. The game is run one update a frame, each frame a
/// fixed sixtieth of a second however long it takes to draw (Godot's <c>--fixed-fps</c>), so pictures and sound keep
/// step: every update is one frame of the video and one sixtieth of a second of the sound.
/// </summary>
public sealed class Recording
{
    /// <summary>Frames a second of the video, and updates a second of the game.</summary>
    public const int FramesPerSecond = 60;

    /// <summary>
    /// Frames read back and not yet taken by the encoder that the game may run ahead by before it waits: fewer than the
    /// reader's buffers left once those still being copied are counted.
    /// </summary>
    private const int FramesAhead = GlFrameReader.Buffers - GlFrameReader.Lag - 2;

    /// <summary>Sound frames each update is: the mix rate's share of a sixtieth of a second, a whole number.</summary>
    private const int SoundFramesPerUpdate = MixedSoundOutput.SampleRate / FramesPerSecond;

    private readonly Viewport _viewport;
    private readonly Vector2I _size;
    private readonly Process _encoder;
    private readonly BlockingCollection<(nint Frame, int Buffer)> _frames = new(FramesAhead);
    private readonly System.Threading.Thread _writer;
    private readonly FileStream _sound;
    private readonly short[] _update = new short[SoundFramesPerUpdate * 2];
    private readonly byte[] _updateBytes = new byte[SoundFramesPerUpdate * 4];
    private Exception? _writeFailed;
    private long _framesRecorded;
    private long _updatesRecorded;

    /// <summary>Godot's own measure of the time spent drawing the frames, on the processor and on the graphics card, in milliseconds.</summary>
    private double _drawingCpu, _drawingGpu;

    /// <summary>Where the recording's time went, for the summary it prints once it is done.</summary>
    private readonly Stopwatch _clock = Stopwatch.StartNew(), _readingBack = new(), _waitingOnEncoder = new(), _mixing = new(), _updating = new();

    /// <summary>What reads the frames back from the graphics card, a few frames behind the drawing.</summary>
    private readonly GlFrameReader _reader;

    /// <summary>
    /// The first frame as Godot itself reads it back, kept until the reader gives the same frame: the two must be the
    /// same bytes, or the reader reads the wrong thing (another texture, upside down, another format).
    /// </summary>
    private byte[]? _firstAsGodotReadsIt;

    /// <summary>Frames handed to the encoder.</summary>
    private long _framesEncoded;

    /// <summary>
    /// Begins a recording of what <paramref name="viewport"/> draws, which must be <paramref name="size"/>: its video
    /// encoded by the ffmpeg at <paramref name="ffmpeg"/> into <paramref name="video"/>, and its sound written to
    /// <paramref name="sound"/>, a WAV file of sixteen-bit stereo.
    /// </summary>
    public Recording(Viewport viewport, Vector2I size, string ffmpeg, string video, string sound)
    {
        ArgumentNullException.ThrowIfNull(viewport);
        ArgumentException.ThrowIfNullOrWhiteSpace(ffmpeg);
        ArgumentException.ThrowIfNullOrWhiteSpace(video);
        ArgumentException.ThrowIfNullOrWhiteSpace(sound);
        _viewport = viewport;
        _size = size;
        _reader = new GlFrameReader(viewport, size);
        RenderingServer.ViewportSetMeasureRenderTime(viewport.GetViewportRid(), true);
        Sound = new MixedSoundOutput();

        var start = new ProcessStartInfo(ffmpeg) { UseShellExecute = false, RedirectStandardInput = true };
        foreach (string argument in new[]
        {
            "-hide_banner", "-loglevel", "error", "-y",
            "-f", "rawvideo", "-pix_fmt", "x2bgr10le", "-s", $"{size.X}x{size.Y}", "-framerate", $"{FramesPerSecond}", "-i", "-",
            // The graphics card's own HEVC encoder at its fastest preset, given the 10-bit frames as read: it converts them
            // itself, so encoding takes next to none of the processor the game runs on (x264 at any preset took several
            // threads' worth and held the game back). The files are larger; recordings are for review.
            "-c:v", "hevc_nvenc", "-preset", "p1", "-rc", "constqp", "-qp", "16", video,
        })
        {
            start.ArgumentList.Add(argument);
        }

        _encoder = Process.Start(start) ?? throw new InvalidOperationException($"ffmpeg at {ffmpeg} did not start.");
        _writer = new System.Threading.Thread(Write) { Name = "Recording writer", IsBackground = true };
        _writer.Start();

        _sound = File.Create(sound);
        // The header is written once the sound's length is known; its room is kept now.
        _sound.Write(new byte[44]);
    }

    /// <summary>The updates recorded so far: the frame drawn after the last is frame <c>UpdatesRecorded - 1</c> of the video.</summary>
    public long UpdatesRecorded => _updatesRecorded;

    /// <summary>The sound output the game's director plays into, mixed into the recording an update at a time.</summary>
    public MixedSoundOutput Sound { get; }

    /// <summary>Runs one update of the game, <paramref name="update"/>, timed as the game's share of the recording.</summary>
    public void Update(Action update)
    {
        ArgumentNullException.ThrowIfNull(update);
        _updating.Start();
        update();
        _updating.Stop();
    }

    /// <summary>Mixes the sound of the update just run into the recording.</summary>
    public void Updated()
    {
        _mixing.Start();
        Sound.Mix(SoundFramesPerUpdate, _update);
        for (int sample = 0; sample < _update.Length; sample++)
            BinaryPrimitives.WriteInt16LittleEndian(_updateBytes.AsSpan(sample * 2), _update[sample]);
        _sound.Write(_updateBytes);
        _updatesRecorded++;
        _mixing.Stop();
    }

    /// <summary>Reads back the frame just drawn and hands it to the encoder, waiting while the encoder is that far behind.</summary>
    /// <exception cref="InvalidDataException">The frame is not of the recording's size.</exception>
    public void Drawn()
    {
        _drawingCpu += RenderingServer.ViewportGetMeasuredRenderTimeCpu(_viewport.GetViewportRid()) + RenderingServer.GetFrameSetupTimeCpu();
        _drawingGpu += RenderingServer.ViewportGetMeasuredRenderTimeGpu(_viewport.GetViewportRid());
        if (_framesRecorded == 0)
        {
            Image first = _viewport.GetTexture().GetImage();
            if (first.GetSize() != _size)
                throw new InvalidDataException($"The window drew a frame of {first.GetSize()}, not the recording's {_size}; is the screen too small for it?");
            if (first.GetFormat() != Image.Format.Rgba8)
                first.Convert(Image.Format.Rgba8);
            _firstAsGodotReadsIt = first.GetData();
        }

        _readingBack.Start();
        (nint Frame, int Buffer)? given = _reader.Read();
        _readingBack.Stop();
        if (given is { } frame)
            Encode(frame);
        _framesRecorded++;
    }

    /// <summary>Hands a frame read back to the encoder, waiting while the encoder is that far behind.</summary>
    /// <exception cref="InvalidDataException">The first frame read back is not what Godot reads back for it.</exception>
    private void Encode((nint Frame, int Buffer) frame)
    {
        if (_firstAsGodotReadsIt is { } godots)
        {
            var pixels = new byte[_reader.FrameBytes];
            Marshal.Copy(frame.Frame, pixels, 0, pixels.Length);
            // Godot reads it as a byte a colour; the reader gives ten bits a colour, red lowest: the same colours to within
            // the rounding of ten bits to eight.
            for (int pixel = 0; pixel < godots.Length / 4; pixel++)
            {
                uint word = BinaryPrimitives.ReadUInt32LittleEndian(pixels.AsSpan(pixel * 4));
                for (int colour = 0; colour < 3; colour++)
                {
                    int eight = (int)((((word >> (colour * 10)) & 0x3FF) * 255 + 511) / 1023);
                    if (Math.Abs(eight - godots[pixel * 4 + colour]) > 1)
                        throw new InvalidDataException($"The first frame read back is not the frame Godot reads back for it (pixel {pixel}): the recording would be wrong.");
                }
            }
            _firstAsGodotReadsIt = null;
        }

        _waitingOnEncoder.Start();
        try
        {
            _frames.Add(frame);
        }
        catch (InvalidOperationException) when (_writeFailed is not null)
        {
            throw new IOException("The encoder stopped taking frames.", _writeFailed);
        }

        _waitingOnEncoder.Stop();
        _framesEncoded++;
    }

    /// <summary>
    /// Ends the recording: every frame encoded and the encoder done, the sound's header written. Returns what the
    /// recording's time went on.
    /// </summary>
    /// <exception cref="InvalidDataException">The video and the sound are not of the same number of updates.</exception>
    public string Finish()
    {
        // The last frames, still being read back.
        _readingBack.Start();
        while (_reader.Finish() is { } frame)
        {
            _readingBack.Stop();
            Encode(frame);
            _readingBack.Start();
        }

        _readingBack.Stop();
        if (_framesEncoded != _framesRecorded)
            throw new InvalidDataException($"{_framesRecorded} frames were drawn and {_framesEncoded} read back.");
        _frames.CompleteAdding();
        _waitingOnEncoder.Start();
        _writer.Join();
        _encoder.WaitForExit();
        _waitingOnEncoder.Stop();
        if (_writeFailed is not null)
            throw new IOException("Writing the frames to the encoder failed.", _writeFailed);
        if (_encoder.ExitCode != 0)
            throw new InvalidOperationException($"ffmpeg ended with {_encoder.ExitCode} encoding the video.");

        long dataBytes = _updatesRecorded * SoundFramesPerUpdate * 4;
        Span<byte> header = stackalloc byte[44];
        "RIFF"u8.CopyTo(header);
        BinaryPrimitives.WriteUInt32LittleEndian(header[4..], checked((uint)(36 + dataBytes)));
        "WAVEfmt "u8.CopyTo(header[8..]);
        BinaryPrimitives.WriteInt32LittleEndian(header[16..], 16);
        BinaryPrimitives.WriteInt16LittleEndian(header[20..], 1);
        BinaryPrimitives.WriteInt16LittleEndian(header[22..], 2);
        BinaryPrimitives.WriteInt32LittleEndian(header[24..], MixedSoundOutput.SampleRate);
        BinaryPrimitives.WriteInt32LittleEndian(header[28..], MixedSoundOutput.SampleRate * 4);
        BinaryPrimitives.WriteInt16LittleEndian(header[32..], 4);
        BinaryPrimitives.WriteInt16LittleEndian(header[34..], 16);
        "data"u8.CopyTo(header[36..]);
        BinaryPrimitives.WriteUInt32LittleEndian(header[40..], checked((uint)dataBytes));
        _sound.Position = 0;
        _sound.Write(header);
        _sound.Dispose();

        if (_framesRecorded != _updatesRecorded)
            throw new InvalidDataException($"The recording drew {_framesRecorded} frames for {_updatesRecorded} updates; each update is one frame.");

        double seconds = _clock.Elapsed.TotalSeconds, played = _framesRecorded / (double)FramesPerSecond;
        return $"Recorded {_framesRecorded} frames ({played:F1} s) in {seconds:F1} s, {played / seconds:F2}x real time. " +
            $"Reading frames back {_readingBack.Elapsed.TotalSeconds:F1} s (asking {_reader.Asking.Elapsed.TotalSeconds:F1} s, " +
            $"waiting for the card {_reader.Waiting.Elapsed.TotalSeconds:F1} s), waiting on the encoder {_waitingOnEncoder.Elapsed.TotalSeconds:F1} s, " +
            $"mixing the sound {_mixing.Elapsed.TotalSeconds:F1} s, the game's updates {_updating.Elapsed.TotalSeconds:F1} s; the rest, " +
            $"{(seconds - _readingBack.Elapsed.TotalSeconds - _waitingOnEncoder.Elapsed.TotalSeconds - _mixing.Elapsed.TotalSeconds - _updating.Elapsed.TotalSeconds):F1} s, " +
            $"is drawing the frames and Godot's own work between them, of which Godot measured drawing at {_drawingCpu / 1000:F1} s on the processor " +
            $"and {_drawingGpu / 1000:F1} s on the graphics card. Drawn by {RenderingServer.GetVideoAdapterName()} through " +
            $"{RenderingServer.GetCurrentRenderingDriverName()}, vsync {DisplayServer.WindowGetVsyncMode()}, frames a second held to {(Godot.Engine.MaxFps == 0 ? "none" : Godot.Engine.MaxFps)}.";
    }

    /// <summary>
    /// The writer: hands each frame to the encoder as it comes, written straight from the reader's buffer into the
    /// encoder's input, and gives the buffer back; then closes the input.
    /// </summary>
    private void Write()
    {
        try
        {
            var input = (FileStream)_encoder.StandardInput.BaseStream;
            SafeFileHandle handle = input.SafeFileHandle;
            foreach ((nint frame, int buffer) in _frames.GetConsumingEnumerable())
            {
                for (int written = 0; written < _reader.FrameBytes;)
                {
                    if (!WriteFile(handle, frame + written, _reader.FrameBytes - written, out int wrote, 0))
                        throw new IOException($"Writing a frame to ffmpeg failed (Windows error {Marshal.GetLastPInvokeError()}).");
                    written += wrote;
                }

                _reader.Release(buffer);
            }

            input.Dispose();
        }
        catch (Exception exception)
        {
            // Recorded for the game's thread, which throws it on the next frame or at the end; the queue is closed so
            // that the game never waits on a writer that is gone.
            _writeFailed = exception;
            _frames.CompleteAdding();
        }
    }

    /// <summary>Windows' own write, for writing from memory the reader keeps rather than from an array.</summary>
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool WriteFile(SafeFileHandle file, nint buffer, int count, out int written, nint overlapped);
}
