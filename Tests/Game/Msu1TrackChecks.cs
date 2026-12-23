using Engine.Content;
using Engine.Tests;
using Engine.Tests.Content;
using Godot;

namespace Game.Tests;

/// <summary>Checks of an MSU-1 track played as a player's own music (<see cref="MusicPacks.Msu1Track"/>).</summary>
public sealed class Msu1TrackChecks
{
    private static TempAssets Assets() => new();

    /// <summary>The library of <paramref name="assets"/>, reading an MSU-1 track as the game's does.</summary>
    private static ContentLibrary LibraryOf(TempAssets assets)
    {
        assets.Library.PlayersTrackForms = [MusicPacks.Msu1Track.Form];
        return assets.Library;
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
    public void MusicTellsWhetherAPlayersTrackLiesBesideIt()
    {
        using var assets = Assets()
            .WithBytes("music/hum.ogg", [0])
            .WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 120))
            .WithBytes("music/theme.ogg", [0]);

        Expect.True(LibraryOf(assets).HasPlayersTrack("music/hum.ogg"));
        Expect.False(LibraryOf(assets).HasPlayersTrack("music/theme.ogg"));
    }

    /// <summary>The music's own file says nothing of a loop: whether it loops is the game's to say (#4781).</summary>
    [Check]
    public void AnMsu1TrackBesideMusicThatLoopsIsPlayedInItsPlaceLoopingFromItsOwnFrame()
    {
        using var assets = Assets()
            .WithBytes("music/hum.ogg", [0])
            .WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 120));

        var sound = (AudioStreamWav)LibraryOf(assets).LoadMusic("music/hum.ogg", loops: true);

        Expect.Equal(AudioStreamWav.LoopModeEnum.Forward, sound.LoopMode);
        Expect.Equal(120, sound.LoopBegin);
        Expect.Equal(300, sound.LoopEnd);
        Expect.Equal(44100, sound.MixRate);
        Expect.True(sound.Stereo);
        Expect.Equal(AudioStreamWav.FormatEnum.Format16Bits, sound.Format);
        Expect.Equal(1200, sound.Data.Length);
    }

    /// <summary>A pack's one-shot track may give a loop past its end (Nova pasta's item fanfare, #4780): it is never read.</summary>
    [Check]
    public void AnMsu1TrackForMusicPlayedOnceIsPlayedOnceWhateverItsHeaderSays()
    {
        using var assets = Assets()
            .WithBytes("music/fanfare.ogg", [0])
            .WithBytes("music/fanfare.pcm", Msu1Track(frames: 300, loopStart: 918749));

        var sound = (AudioStreamWav)LibraryOf(assets).LoadMusic("music/fanfare.ogg", loops: false);

        Expect.Equal(AudioStreamWav.LoopModeEnum.Disabled, sound.LoopMode);
        Expect.Equal(1200, sound.Data.Length);
    }

    [Check]
    public void AnMsu1TrackForMusicThatLoopsThatLoopsFromPastItsEndIsAnError()
    {
        using var assets = Assets()
            .WithBytes("music/hum.ogg", [0])
            .WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 300));

        Expect.Throws<ContentException>(() => LibraryOf(assets).LoadMusic("music/hum.ogg", loops: true));
    }

    [Check]
    public void AnMsu1TrackIsPlayedWithNoFileOfTheGamesBesideIt()
    {
        using var assets = Assets().WithBytes("music/hum.pcm", Msu1Track(frames: 300, loopStart: 0));

        var sound = (AudioStreamWav)LibraryOf(assets).LoadMusic("music/hum.ogg", loops: true);

        Expect.Equal(AudioStreamWav.LoopModeEnum.Forward, sound.LoopMode);
    }
}
