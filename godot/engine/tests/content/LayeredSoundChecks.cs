using Godot;

namespace Engine.Tests.Content;

/// <summary>
/// Checks of sounds made of layers: a sound with others numbered beside it is played as all of them together, each
/// looping on its own (an old game's channels); one with none beside it is played as itself.
/// </summary>
public sealed class LayeredSoundChecks
{
    /// <summary>A WAV file of <paramref name="frames"/> silent 16-bit stereo frames at 48 kHz.</summary>
    private static byte[] Silence(int frames)
    {
        const int channels = 2, bytesPerSample = 2, rate = 48000;
        int data = frames * channels * bytesPerSample;
        byte[] file = new byte[44 + data];
        "RIFF"u8.CopyTo(file);
        BitConverter.TryWriteBytes(file.AsSpan(4), file.Length - 8);
        "WAVEfmt "u8.CopyTo(file.AsSpan(8));
        BitConverter.TryWriteBytes(file.AsSpan(16), 16);
        BitConverter.TryWriteBytes(file.AsSpan(20), (short)1);
        BitConverter.TryWriteBytes(file.AsSpan(22), (short)channels);
        BitConverter.TryWriteBytes(file.AsSpan(24), rate);
        BitConverter.TryWriteBytes(file.AsSpan(28), rate * channels * bytesPerSample);
        BitConverter.TryWriteBytes(file.AsSpan(32), (short)(channels * bytesPerSample));
        BitConverter.TryWriteBytes(file.AsSpan(34), (short)(bytesPerSample * 8));
        "data"u8.CopyTo(file.AsSpan(36));
        BitConverter.TryWriteBytes(file.AsSpan(40), data);
        return file;
    }

    [Check]
    public void ASoundWithLayersBesideItIsThemAllTogether()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/hum.wav", Silence(100))
            .WithBytes("sounds/hum.1.wav", Silence(70))
            .WithBytes("sounds/hum.2.wav", Silence(30));

        AudioStream sound = assets.Library.LoadSound("sounds/hum.wav");

        Expect.True(sound is AudioStreamSynchronized);
        var together = (AudioStreamSynchronized)sound;
        Expect.Equal(3, together.StreamCount);
        for (int layer = 0; layer < 3; layer++)
            Expect.True(together.GetSyncStream(layer) is AudioStreamWav);
    }

    [Check]
    public void ASoundWithNoLayersBesideItIsItself()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.wav", Silence(50));

        AudioStream sound = assets.Library.LoadSound("sounds/beep.wav");

        Expect.True(sound is AudioStreamWav);
    }
}
