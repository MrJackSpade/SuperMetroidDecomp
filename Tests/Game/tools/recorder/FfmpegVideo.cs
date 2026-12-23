using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using Godot;

namespace Game.Tools;

/// <summary>
/// The recording's video (<see cref="IFrameSink"/>): each frame handed to ffmpeg, which encodes it on the graphics
/// card's own HEVC encoder while the game goes on (<see cref="Encoder"/>), written straight from where the reader read it
/// into the encoder's input.
/// </summary>
public sealed class FfmpegVideo : IFrameSink
{
    /// <summary>The ffmpeg that is encoding, which ends once its input is closed.</summary>
    private readonly Process _encoder;
    /// <summary>The handle of its standard input, which each frame's bytes are written to.</summary>
    private readonly SafeFileHandle _input;

    /// <summary>
    /// Begins a video of frames of <paramref name="size"/> at <paramref name="framesPerSecond"/>, encoded by the ffmpeg at
    /// <paramref name="ffmpeg"/> into <paramref name="video"/>.
    /// </summary>
    /// <param name="ffmpeg">The path of the ffmpeg program.</param>
    /// <param name="video">The video file, whose ending tells ffmpeg its container; one already there is written over.</param>
    /// <param name="size">The frames' width and height in pixels.</param>
    /// <param name="framesPerSecond">How many frames make a second of the video.</param>
    public FfmpegVideo(string ffmpeg, string video, Vector2I size, int framesPerSecond)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ffmpeg);
        ArgumentException.ThrowIfNullOrWhiteSpace(video);
        string[] encoder = Encoder(ffmpeg);
        Name = encoder[1];
        var start = new ProcessStartInfo(ffmpeg) { UseShellExecute = false, RedirectStandardInput = true };
        foreach (string argument in new[]
        {
            "-hide_banner", "-loglevel", "error", "-y",
            "-f", "rawvideo", "-pix_fmt", "x2bgr10le", "-s", $"{size.X}x{size.Y}", "-framerate", $"{framesPerSecond}", "-i", "-",
        }.Concat(encoder).Append(video))
        {
            start.ArgumentList.Add(argument);
        }

        _encoder = Process.Start(start) ?? throw new InvalidOperationException($"ffmpeg at {ffmpeg} did not start.");
        _input = ((FileStream)_encoder.StandardInput.BaseStream).SafeFileHandle;
    }

    /// <summary>The ffmpeg encoder the video is encoded with (<see cref="Encoder"/>).</summary>
    public string Name { get; }

    /// <summary>
    /// The encoders the 10-bit frames as read may be given to, in the order they are tried, each as ffmpeg's arguments for
    /// it: a graphics card's own HEVC encoder at its fastest preset first, so encoding takes next to none of the processor
    /// the game runs on (x264 at any preset took several threads' worth and held the game back). NVIDIA's encodes
    /// losslessly; AMD's has no lossless mode and encodes at quantiser 0, the least loss it has; with neither, the
    /// processor encodes losslessly in x265. The video's one lossy encode is made from it once the recording is whole
    /// (record.ps1).
    /// </summary>
    private static readonly string[][] Encoders =
    [
        ["-c:v", "hevc_nvenc", "-preset", "p1", "-tune", "lossless", "-pix_fmt", "p010le"],
        ["-c:v", "hevc_amf", "-quality", "speed", "-rc", "cqp", "-qp_i", "0", "-qp_p", "0", "-pix_fmt", "p010le"],
        ["-c:v", "libx265", "-preset", "ultrafast", "-x265-params", "lossless=1:log-level=error", "-pix_fmt", "yuv420p10le"],
    ];

    /// <summary>
    /// The first of <see cref="Encoders"/> the ffmpeg at <paramref name="ffmpeg"/> can encode a frame with on this
    /// machine: what it was built with and the cards present and their drivers decide it, and asking ffmpeg is the one
    /// sure way to know, a machine having one card's encoder whichever card draws the game.
    /// </summary>
    /// <param name="ffmpeg">The path of the ffmpeg program, run once for each encoder tried; the last is taken untried.</param>
    private static string[] Encoder(string ffmpeg)
    {
        foreach (string[] encoder in Encoders[..^1])
        {
            var probe = new ProcessStartInfo(ffmpeg) { UseShellExecute = false, RedirectStandardError = true };
            foreach (string argument in new[] { "-hide_banner", "-loglevel", "error", "-f", "lavfi", "-i", "color=size=256x256", "-frames:v", "1" }
                .Concat(encoder).Concat(["-f", "null", "-"]))
            {
                probe.ArgumentList.Add(argument);
            }

            using Process? process = Process.Start(probe);
            if (process is null)
                continue;
            process.StandardError.ReadToEnd();
            process.WaitForExit();
            if (process.ExitCode == 0)
                return encoder;
        }

        return Encoders[^1];
    }

    /// <inheritdoc/>
    public void Take(nint frame, int bytes)
    {
        for (int written = 0; written < bytes;)
        {
            if (!WriteFile(_input, frame + written, bytes - written, out int wrote, 0))
                throw new IOException($"Writing a frame to ffmpeg failed (Windows error {Marshal.GetLastPInvokeError()}).");
            written += wrote;
        }
    }

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">ffmpeg ended with an error.</exception>
    public void Finish()
    {
        _encoder.StandardInput.BaseStream.Dispose();
        _encoder.WaitForExit();
        if (_encoder.ExitCode != 0)
            throw new InvalidOperationException($"ffmpeg ended with {_encoder.ExitCode} encoding the video.");
    }

    /// <summary>Windows' own write, for writing from memory the reader keeps rather than from an array.</summary>
    /// <param name="file">What is written to: ffmpeg's input.</param>
    /// <param name="buffer">The address of the first byte to write.</param>
    /// <param name="count">How many bytes to write.</param>
    /// <param name="written">How many were written, which may be fewer.</param>
    /// <param name="overlapped">Nought, for a write that returns once it is done.</param>
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool WriteFile(SafeFileHandle file, nint buffer, int count, out int written, nint overlapped);
}
