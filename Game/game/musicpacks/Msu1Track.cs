using System.Buffers.Binary;
using Engine.Content;
using Godot;

namespace Game.MusicPacks;

/// <summary>
/// A track of an MSU-1 pack, a <c>.pcm</c> file, as players make their own music for the cartridge: "MSU1", then the
/// frame it loops back to from its end, counted from its start, as a 32-bit little-endian number, then its frames,
/// each a left and a right signed 16-bit little-endian sample, at 44100 a second. The file does not say whether it
/// loops; the cartridge's own player decides that as it starts it.
/// </summary>
public sealed class Msu1Track
{
    /// <summary>The ending of a track's file.</summary>
    public const string Ending = ".pcm";

    /// <summary>How many frames of a track are played a second.</summary>
    public const int SampleRate = 44100;

    /// <summary>The bytes of a frame: a left and a right 16-bit sample.</summary>
    private const int FrameBytes = 4;

    /// <summary>The bytes before the frames: "MSU1" and the loop's frame.</summary>
    private const int HeaderBytes = 8;

    /// <summary>What a track's file begins with.</summary>
    public static ReadOnlySpan<byte> Mark => "MSU1"u8;

    /// <summary>A track of what its file was read as (<see cref="Read"/>).</summary>
    /// <param name="loopStart">The frame it goes back to from its end, as its header gives it.</param>
    /// <param name="frames">Its frames, four bytes each.</param>
    private Msu1Track(long loopStart, byte[] frames)
    {
        LoopStart = loopStart;
        Frames = frames;
    }

    /// <summary>
    /// The frame the track goes back to from its end, where it loops. A track played once never goes back, and may give
    /// any frame here, past its end too, as packs' one-shot tracks do (#4780).
    /// </summary>
    public long LoopStart { get; }

    /// <summary>The track's frames as they lie in the file, after its header.</summary>
    public byte[] Frames { get; }

    /// <summary>How many frames the track has.</summary>
    public long FrameCount => Frames.Length / FrameBytes;

    /// <summary>The form of a player's own track for a piece of music that an MSU-1 track is, which the game gives the library.</summary>
    public static PlayersTrackForm Form { get; } = new(Ending, Play);

    /// <summary>
    /// The MSU-1 track at <paramref name="file"/>, whose bytes are <paramref name="bytes"/>, going back from its end to
    /// the frame it gives where <paramref name="loops"/>, and otherwise played once.
    /// </summary>
    private static AudioStream Play(string file, byte[] bytes, bool loops)
    {
        Msu1Track track;
        try
        {
            track = Read(bytes);
        }
        catch (InvalidDataException problem)
        {
            throw new ContentException(file, problem.Message);
        }

        if (track.FrameCount > int.MaxValue)
            throw new ContentException(file, $"has {track.FrameCount} frames, more than Godot's player counts.");
        var sound = new AudioStreamWav
        {
            Data = track.Frames,
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            Stereo = true,
            MixRate = SampleRate,
            LoopMode = AudioStreamWav.LoopModeEnum.Disabled,
        };
        // A track played once never reads its loop's frame, which packs leave as anything, past its end too.
        if (!loops)
            return sound;
        if (track.LoopStart >= track.FrameCount)
            throw new ContentException(file, $"loops from frame {track.LoopStart}, past its end at frame {track.FrameCount}.");
        sound.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
        // Godot's player goes back to the loop's start on reaching its end, a count of frames: the track's last.
        sound.LoopBegin = (int)track.LoopStart;
        sound.LoopEnd = (int)track.FrameCount;
        return sound;
    }

    /// <summary>Reads the track in the file <paramref name="file"/>.</summary>
    /// <param name="file">The whole file's bytes.</param>
    /// <exception cref="InvalidDataException">
    /// The file does not begin "MSU1", or holds no frame or no whole number of frames.
    /// </exception>
    public static Msu1Track Read(ReadOnlySpan<byte> file)
    {
        if (file.Length < HeaderBytes || !file[..Mark.Length].SequenceEqual(Mark))
            throw new InvalidDataException("The file does not begin \"MSU1\", as an MSU-1 track does.");
        ReadOnlySpan<byte> frames = file[HeaderBytes..];
        if (frames.Length == 0 || frames.Length % FrameBytes != 0)
            throw new InvalidDataException($"The file's {frames.Length} bytes after its header are no whole number of stereo 16-bit frames.");
        return new Msu1Track(BinaryPrimitives.ReadUInt32LittleEndian(file[4..]), frames.ToArray());
    }
}
