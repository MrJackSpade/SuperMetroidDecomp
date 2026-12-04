using Engine.Core;
using Engine.Tests.Content;

namespace Engine.Tests.Core;

/// <summary>Checks of a game's own settings read through their layers: the home layer, the game's over it, and the save that keeps the game's.</summary>
public sealed class LayeredSettingsChecks
{
    [Check]
    public void ASettingIsReadFromTheTopmostLayerThatHoldsIt()
    {
        var home = new Dictionary<string, string> { ["lights"] = "false", ["darkness"] = "40" };
        var game = new Dictionary<string, string> { ["darkness"] = "70" };
        var settings = new LayeredSettings(home, game);

        Expect.False(settings.Flag("lights", fallback: true));
        Expect.Equal(70, settings.Number("darkness", 100));
        Expect.True(settings.Flag("effects", fallback: true));

        game.Remove("darkness");
        Expect.Equal(40, settings.Number("darkness", 100));
        home.Clear();
        Expect.Equal(100, settings.Number("darkness", 100));
    }

    [Check]
    public void AValueThatCannotBeReadSaysSo()
    {
        var settings = new LayeredSettings(new Dictionary<string, string> { ["lights"] = "maybe", ["darkness"] = "dim" });
        Expect.Throws<InvalidDataException>(() => settings.Flag("lights", fallback: true));
        Expect.Throws<InvalidDataException>(() => settings.Number("darkness", 100));
    }

    [Check]
    public void TheGameLayerIsKeptWithASaveAndANewGameStartsFromTheHomeLayer()
    {
        using var game = new StandInGame();
        GameSession session = game.Session;
        session.Options.Settings["lights"] = "true";
        session.GameLayer["lights"] = "false";
        Expect.False(session.Settings.Flag("lights", fallback: true));
        SaveData save = SaveData.Capture(session, "b", "West");

        // A game begun again starts from the home layer alone.
        session.BeginAgain();
        Expect.True(session.Settings.Flag("lights", fallback: false));

        // A saved game loaded has its own layer back over the home layer.
        save.ApplyTo(session);
        Expect.False(session.Settings.Flag("lights", fallback: true));
        session.Player.Free();
    }

    [Check]
    public void TheHomeLayerIsKeptInTheOptionsFile()
    {
        using var assets = new TempAssets();
        string file = Path.Combine(assets.Folder, "options.json");
        Options options = Options.Load(file, new Dictionary<string, List<string>>());
        options.Settings["darkness"] = "30";
        options.Save();

        Options read = Options.Load(file, new Dictionary<string, List<string>>());
        Expect.Equal("30", read.Settings["darkness"]);
    }
}
