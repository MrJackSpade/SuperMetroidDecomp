using Engine.Content;
using Godot;

namespace Engine.Tests.Content;

/// <summary>
/// Checks of the sounds a library loads: Ogg Vorbis files, one that says where it loops going on from there over and
/// over; and a sound with others numbered beside it played as all of them together, each looping on its own (an old
/// game's channels), one with none beside it played as itself; and a player's MSU-1 track beside a sound played in its
/// place, looping where the sound loops.
/// </summary>
public sealed class LayeredSoundChecks
{
    /// <summary>
    /// A sound of the fixtures folder: 100 frames of a tone at 48 kHz, as the asset extractor encodes a sound (#4081),
    /// <c>tone.ogg</c> played once and <c>tone-loops-from-40.ogg</c> saying in its comments that it loops from frame 40.
    /// </summary>
    public static byte[] Fixture(string name) =>
        File.ReadAllBytes(ProjectSettings.GlobalizePath($"res://engine/tests/content/fixtures/{name}"));

    [Check]
    public void ASoundWithLayersBesideItIsThemAllTogether()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/hum.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("sounds/hum.1.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("sounds/hum.2.ogg", Fixture("tone-loops-from-40.ogg"));

        AudioStream sound = assets.Library.LoadSound("sounds/hum.ogg");

        Expect.True(sound is AudioStreamSynchronized);
        var together = (AudioStreamSynchronized)sound;
        Expect.Equal(3, together.StreamCount);
        for (int layer = 0; layer < 3; layer++)
            Expect.True(together.GetSyncStream(layer) is AudioStreamOggVorbis { Loop: true });
    }

    [Check]
    public void ASoundGivenAsAListOfLayersIsThemAllTogether()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/hum.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("sounds/hum.1.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("sounds/caves/hum.0.ogg", Fixture("tone.ogg"))
            .With("sounds/caves/hum.layers.json", """{ "layers": ["sounds/caves/hum.0.ogg", "sounds/hum.1.ogg"] }""");

        AudioStream sound = assets.Library.LoadSound("sounds/caves/hum.ogg");

        Expect.True(sound is AudioStreamSynchronized);
        var together = (AudioStreamSynchronized)sound;
        Expect.Equal(2, together.StreamCount);
        Expect.True(together.GetSyncStream(0) is AudioStreamOggVorbis { Loop: false });
        Expect.True(together.GetSyncStream(1) is AudioStreamOggVorbis { Loop: true });
    }

    [Check]
    public void ASoundListedAsOneLayerIsThatLayer()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/beep.ogg", Fixture("tone.ogg"))
            .With("sounds/caves/beep.layers.json", """{ "layers": ["sounds/beep.ogg"] }""");

        Expect.True(assets.Library.LoadSound("sounds/caves/beep.ogg") is AudioStreamOggVorbis);
    }

    [Check]
    public void ASoundThatIsBothAFileAndAListIsAnError()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/beep.ogg", Fixture("tone.ogg"))
            .With("sounds/beep.layers.json", """{ "layers": ["sounds/beep.ogg"] }""");

        Expect.Throws<ContentException>(() => assets.Library.LoadSound("sounds/beep.ogg"));
    }

    [Check]
    public void ASoundWithNoLayersBesideItIsItself()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", Fixture("tone.ogg"));

        AudioStream sound = assets.Library.LoadSound("sounds/beep.ogg");

        Expect.True(sound is AudioStreamOggVorbis);
    }

    [Check]
    public void ASoundThatSaysNothingOfALoopIsPlayedOnce()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", Fixture("tone.ogg"));

        var sound = (AudioStreamOggVorbis)assets.Library.LoadSound("sounds/beep.ogg");

        Expect.False(sound.Loop);
        Expect.Equal(100, (int)Math.Round(sound.GetLength() * 48000));
    }

    [Check]
    public void ASoundThatSaysWhereItLoopsGoesBackToThatFrame()
    {
        using var assets = new TempAssets().WithBytes("sounds/hum.ogg", Fixture("tone-loops-from-40.ogg"));

        var sound = (AudioStreamOggVorbis)assets.Library.LoadSound("sounds/hum.ogg");

        Expect.True(sound.Loop);
        // Godot's player goes back to the frame the offset's seconds make, rounded down.
        Expect.Equal(40L, (long)(sound.LoopOffset * 48000));
    }

    [Check]
    public void TheHeadersGiveTheRateAndTheLoop()
    {
        OggVorbisHeaders looping = OggVorbisHeaders.Read(Fixture("tone-loops-from-40.ogg"));
        OggVorbisHeaders once = OggVorbisHeaders.Read(Fixture("tone.ogg"));

        Expect.Equal(48000, looping.SampleRate);
        Expect.Equal(40L, looping.LoopStart);
        Expect.Equal(null, once.LoopStart);
    }

    /// <summary>An MSU-1 track of <paramref name="frames"/> silent frames, saying it loops from <paramref name="loopStart"/>.</summary>
    private static byte[] Msu1Track(int frames, uint loopStart)
    {
        var file = new byte[8 + frames * 4];
        "MSU1"u8.CopyTo(file);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(4), loopStart);
        return file;
    }

    [Check]
    public void AnMsu1TrackBesideALoopingSoundIsPlayedInItsPlaceLoopingFromItsOwnFrame()
    {
        using var assets = new TempAssets()
            .WithBytes("music/hum.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("music/hum.1.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 120));

        var sound = (AudioStreamWav)assets.Library.LoadSound("music/hum.ogg");

        Expect.Equal(AudioStreamWav.LoopModeEnum.Forward, sound.LoopMode);
        Expect.Equal(120, sound.LoopBegin);
        Expect.Equal(300, sound.LoopEnd);
        Expect.Equal(44100, sound.MixRate);
        Expect.True(sound.Stereo);
        Expect.Equal(AudioStreamWav.FormatEnum.Format16Bits, sound.Format);
        Expect.Equal(1200, sound.Data.Length);
    }

    [Check]
    public void AnMsu1TrackBesideASoundPlayedOnceIsPlayedOnce()
    {
        using var assets = new TempAssets()
            .WithBytes("music/fanfare.ogg", Fixture("tone.ogg"))
            .WithBytes("music/fanfare.pcm", Msu1Track(frames: 300, loopStart: 0));

        var sound = (AudioStreamWav)assets.Library.LoadSound("music/fanfare.ogg");

        Expect.Equal(AudioStreamWav.LoopModeEnum.Disabled, sound.LoopMode);
    }

    [Check]
    public void AnMsu1TrackThatLoopsFromPastItsEndIsAnError()
    {
        using var assets = new TempAssets()
            .WithBytes("music/hum.ogg", Fixture("tone-loops-from-40.ogg"))
            .WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 300));

        Expect.Throws<ContentException>(() => assets.Library.LoadSound("music/hum.ogg"));
    }

    [Check]
    public void AnMsu1TrackWithNoSoundToStandInForIsAnError()
    {
        using var assets = new TempAssets().WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 0));

        Expect.Throws<ContentException>(() => assets.Library.LoadSound("music/hum.ogg"));
    }

    [Check]
    public void AFileThatIsNoOggVorbisSoundIsAnError()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", "RIFF...."u8.ToArray());

        Expect.Throws<ContentException>(() => assets.Library.LoadSound("sounds/beep.ogg"));
    }
}
