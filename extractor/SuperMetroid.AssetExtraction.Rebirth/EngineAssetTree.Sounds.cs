using System.Globalization;
using OggVorbisEncoder;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The tree's sounds and music: each an Ogg Vorbis file, of one channel where both of the sound's are the same and of
/// two where they differ, which says where it loops when it does (#4081).
/// </summary>
internal sealed partial class EngineAssetTree
{
    /// <summary>
    /// The comment of a looping sound's file that holds the frame it loops back to from its end, counted from its
    /// start. The game reads it where it loads the sound (<c>ContentLibrary.LoadSound</c>).
    /// </summary>
    internal const string LoopStartComment = "LOOPSTART";

    /// <summary>
    /// The quality the sounds are encoded at, on libvorbis's scale from -0.1 to 1. At 0.8, about 256 kbit/s for the
    /// game's music, nobody is expected to hear it from the samples it was made from; the whole of the game's audio
    /// comes to about a ninth of its uncompressed size.
    /// </summary>
    private const float Quality = 0.8f;

    /// <summary>The frames handed to the encoder at a time.</summary>
    private const int EncodeBlockFrames = 4096;

    /// <summary>
    /// Encodes a sound as its Ogg Vorbis file. One that goes on and on says so in the file itself: from
    /// <paramref name="loopStart"/>, a count of frames from its start, to its end it is played over and over.
    /// </summary>
    /// <remarks>
    /// An Ogg Vorbis file holds exactly its frames: its last page's granule position is their count, which the decoder
    /// cuts the last block to, and the first frame decoded is the first one encoded. Godot's player (4.7.2,
    /// <c>AudioStreamPlaybackOggVorbis::_mix_internal</c>) plays to the end of the stream and then seeks to the loop's
    /// start, counting frames from the granule positions, so the loop is played frame for frame. A sound whose left and
    /// right are the same in every frame, as most of the old game's are, is written with that one channel, which Godot's
    /// player plays on both sides: the same sound in nearly half the bytes and half the encoding.
    /// </remarks>
    /// <param name="name">What the sound is called in a failure: the clip it is encoded from.</param>
    /// <param name="sampleRate">How many frames of it are played a second.</param>
    /// <param name="samples">Its samples, left then right for each frame.</param>
    /// <param name="loopStart">The frame it loops back to from its end, or null for a sound played once.</param>
    /// <returns>The file's bytes, which <see cref="WriteSound"/> writes.</returns>
    /// <exception cref="ArgumentException">The samples are not whole frames, there are none, or the loop starts outside them.</exception>
    internal static byte[] EncodeSound(string name, int sampleRate, ReadOnlySpan<short> samples, long? loopStart)
    {
        const int given = 2;
        if (samples.Length == 0 || samples.Length % given != 0)
            throw new ArgumentException($"The sound {name} has {samples.Length} samples, which is no whole number of stereo frames.", nameof(samples));
        int frames = samples.Length / given;
        if (loopStart is { } start && (start < 0 || start >= frames))
            throw new ArgumentException($"The sound {name} loops from frame {start} of {frames}.", nameof(loopStart));
        int channels = SameOnBothSides(samples) ? 1 : 2;

        VorbisInfo info = VorbisInfo.InitVariableBitRate(channels, sampleRate, Quality);
        var comments = new Comments();
        if (loopStart is { } loopsFrom)
            comments.AddTag(LoopStartComment, loopsFrom.ToString(CultureInfo.InvariantCulture));
        var stream = new OggStream(1);
        using var file = new MemoryStream();

        void Pages(bool flush)
        {
            while (stream.PageOut(out OggPage page, flush))
            {
                file.Write(page.Header, 0, page.Header.Length);
                file.Write(page.Body, 0, page.Body.Length);
            }
        }

        void Packets(ProcessingState state)
        {
            while (state.PacketOut(out OggPacket packet))
            {
                stream.PacketIn(packet);
                Pages(flush: false);
            }
        }

        // The three headers on pages of their own, so the first page of sound is where its first frame is.
        stream.PacketIn(HeaderPacketBuilder.BuildInfoPacket(info));
        stream.PacketIn(HeaderPacketBuilder.BuildCommentsPacket(comments));
        stream.PacketIn(HeaderPacketBuilder.BuildBooksPacket(info));
        Pages(flush: true);

        var encoding = ProcessingState.Create(info);
        float[][] block = new float[channels][];
        for (int channel = 0; channel < channels; channel++)
            block[channel] = new float[EncodeBlockFrames];
        for (int at = 0; at < frames; at += EncodeBlockFrames)
        {
            int count = Math.Min(EncodeBlockFrames, frames - at);
            for (int channel = 0; channel < channels; channel++)
            {
                for (int frame = 0; frame < count; frame++)
                    block[channel][frame] = samples[(at + frame) * given + channel] / 32768f;
            }

            encoding.WriteData(block, count);
            Packets(encoding);
        }

        encoding.WriteEndOfStream();
        Packets(encoding);
        Pages(flush: true);
        return file.ToArray();
    }

    /// <summary>Writes the sound at <paramref name="path"/>, as <see cref="EncodeSound"/> encoded it.</summary>
    /// <exception cref="ArgumentException">The path is not an Ogg file's.</exception>
    internal void WriteSound(string path, byte[] encoded)
    {
        if (!path.EndsWith(".ogg", StringComparison.Ordinal))
            throw new ArgumentException($"A sound is written as an Ogg Vorbis file, which {path} is not named as.", nameof(path));
        Write(path, encoded);
    }

    /// <summary>Whether every frame of <paramref name="samples"/>, left then right, has its left the same as its right.</summary>
    private static bool SameOnBothSides(ReadOnlySpan<short> samples)
    {
        for (int sample = 0; sample < samples.Length; sample += 2)
        {
            if (samples[sample] != samples[sample + 1])
                return false;
        }

        return true;
    }
}
