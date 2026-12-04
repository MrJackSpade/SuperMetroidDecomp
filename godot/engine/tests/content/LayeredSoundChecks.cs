using Engine.Content;
using Godot;

namespace Engine.Tests.Content;

/// <summary>
/// Checks of the sounds a library loads: Ogg Vorbis files, one that says where it loops going on from there over and
/// over; and a sound with others numbered beside it played as all of them together, each looping on its own (an old
/// game's channels), one with none beside it played as itself.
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

    [Check]
    public void AFileThatIsNoOggVorbisSoundIsAnError()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", "RIFF...."u8.ToArray());

        Expect.Throws<ContentException>(() => assets.Library.LoadSound("sounds/beep.ogg"));
    }
}
