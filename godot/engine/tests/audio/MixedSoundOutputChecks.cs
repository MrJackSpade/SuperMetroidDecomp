using Engine.Audio;
using Engine.Tests.Content;
using Godot;

namespace Engine.Tests.Audio;

/// <summary>Checks of the sound output a recording mixes itself: what it plays is in its mix, and a sound that ends stops.</summary>
public sealed class MixedSoundOutputChecks
{
    [Check]
    public void ASoundPlayedIsInTheMixUntilItEnds()
    {
        using var assets = new TempAssets().WithBytes("sounds/beep.ogg", LayeredSoundChecks.Fixture("tone.ogg"));
        var output = new MixedSoundOutput();
        output.Play("player", assets.Library.LoadSound("sounds/beep.ogg"));

        // The fixture is 100 frames of a tone: the first 200 frames of the mix hold it, the next are silent.
        var first = new short[400];
        output.Mix(200, first);
        var after = new short[400];
        output.Mix(200, after);

        Expect.True(first.Take(200).Any(sample => sample != 0));
        Expect.True(after.All(sample => sample == 0));
    }

    [Check]
    public void StoppingTheChannelsLeavesTheMusic()
    {
        using var assets = new TempAssets()
            .WithBytes("sounds/hum.ogg", LayeredSoundChecks.Fixture("tone-loops-from-40.ogg"))
            .WithBytes("music/theme.ogg", LayeredSoundChecks.Fixture("tone-loops-from-40.ogg"));
        var output = new MixedSoundOutput();
        output.Play("player", assets.Library.LoadSound("sounds/hum.ogg"));
        output.PlayMusic(assets.Library.LoadSound("music/theme.ogg"));
        var both = new short[200];
        output.Mix(100, both);

        output.StopChannels();
        var music = new short[200];
        output.Mix(100, music);
        output.PlayMusic(null);
        var none = new short[200];
        output.Mix(100, none);

        Expect.True(music.Any(sample => sample != 0));
        Expect.True(both.Zip(music).Any(pair => pair.First != pair.Second));
        Expect.True(none.All(sample => sample == 0));
    }

    [Check]
    public void AMixOfTheWrongLengthIsAnError()
    {
        var output = new MixedSoundOutput();

        Expect.Throws<ArgumentException>(() => output.Mix(100, new short[100]));
    }
}
