using System.Text.RegularExpressions;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.Tests.Content;
using Game.Data;
using Godot;

namespace Game.Tests;

/// <summary>Checks that the engine is pointed at this game, and that the names this game's code refers to are sound.</summary>
public sealed class GameDefinitionChecks
{
    /// <summary>The project's setting names the definition the checks load, and that definition is Super Metroid's.</summary>
    [Check]
    public void TheProjectIsPointedAtThisGame()
    {
        string path = ProjectSettings.GetSetting(GameLoop.GameDefinitionSetting, "").AsString();
        Expect.Equal(ProjectDefinition.Path, path);
        Expect.True(ProjectDefinition.Loaded is SuperMetroid);
    }

    /// <summary>The game opens widescreen (#4445): its window shows the standard screen whole and more of the room either side.</summary>
    [Check]
    public void TheGameOpensWidescreen()
    {
        var window = new Vector2I(
            ProjectSettings.GetSetting("display/window/size/window_width_override").AsInt32(),
            ProjectSettings.GetSetting("display/window/size/window_height_override").AsInt32());
        Expect.Equal(new Vector2I(1280, 720), window);
        Vector2I screen = GameLoop.ScreenFor(window, GameSession.StandardScreen);
        Expect.Equal(new Vector2I(426, 240), screen);
    }

    /// <summary>
    /// Of a mod's files, pictures, sounds and music, a player's tracks, a sound's layers, languages, filters and Samus's
    /// colours are look or sound alone, and so is all of a look, its code among it (#5311), and a mod of nothing else is laid
    /// under TAS SYNC; any other data, and code anywhere else, may change play (#4860).
    /// </summary>
    [Check]
    public void AModsPicturesSoundsWordsAndFiltersAreLookOrSoundAndItsOtherDataChangesPlay()
    {
        GameDefinition game = ProjectDefinition.Loaded;
        foreach (string path in (string[])["samus/pose.png", "music/crateria_arrival.ogg", "music/crateria_arrival.pcm", "music/crateria_arrival.wav",
            "sounds/hum.layers.json", "music/crateria_arrival.notes.json", "instruments/bell.json", "languages/klingon.json", "filters/crt/royale.slangp", "filters/crt/shaders/royale.slang", "samus/colours.json", "pictures.json",
            "looks/rain/look.json", "looks/rain/rain.gdshader", "looks/rain/rain.luau"])
            Expect.True(game.IsLookOrSound(path), $"{path} is look or sound");
        foreach (string path in (string[])["samus/samus.json", "rooms/crateria/landing_site.json", "enemies/zoomer.json", "code/rain.luau"])
            Expect.False(game.IsLookOrSound(path), $"{path} may change play");
    }

    /// <summary>The player the game's definition makes is a <see cref="Samus"/>.</summary>
    [Check]
    public void TheGamesPlayerIsSamus()
    {
        Engine.Actors.Player player = ProjectDefinition.Loaded.CreatePlayer();
        Expect.True(player is Samus);
        player.Free();
    }

    /// <summary>
    /// The game's actions are none of the engine's own; on a fresh options file every action of play and every input of the
    /// menus has a button, the items' inputs have none, and the menus confirm and cancel by keys alone.
    /// </summary>
    [Check]
    public void TheGameAddsItsActionsAndBindsEachOne()
    {
        var definition = new SuperMetroid();
        Expect.False(definition.Actions.Intersect(GameAction.Standard.Select(action => action.Name)).Any());

        using var assets = new TempAssets();
        Options options = Options.Load(Path.Combine(assets.Folder, "options.json"), definition.StandardBindings);

        // The menus confirm with the cartridge's key for A; on a controller they follow its printed letters, so no
        // controller button is bound to them (FaceButtons.MenuButton).
        Expect.True(options.ButtonsOf(GameAction.Confirm.Name).Contains(Schemes.CartridgeControls.ButtonsOf(options, GameAction.Jump.Name).Single(button => button.StartsWith("key:", StringComparison.Ordinal))));
        Expect.False(options.ButtonsOf(GameAction.Confirm.Name).Concat(options.ButtonsOf(GameAction.Cancel.Name)).Any(button => !button.StartsWith("key:", StringComparison.Ordinal)));
        // They cancel with the cartridge's key for B, so the menus' corner buttons on its X, Y and SELECT keep their own keys.
        Expect.True(options.ButtonsOf(GameAction.Cancel.Name).SequenceEqual(Schemes.CartridgeControls.ButtonsOf(options, Actions.Run.Name).Where(Options.IsKey)));
        foreach (string control in (string[])[Controls.X, Controls.Y, Controls.Select])
            Expect.False(options.Bindings[control].Intersect(options.ButtonsOf(GameAction.Cancel.Name)).Any(), $"{control} shares a key with cancel");
        // The actions of play have buttons from the start; the items' inputs have none until the player gives them some.
        foreach (GameAction action in Actions.Play)
            Expect.True(Schemes.CartridgeControls.ButtonsOf(options, action.Name).Count > 0);
        foreach ((string item, _) in Schemes.PlayInputs.Items)
            Expect.Equal(0, options.ButtonsOf(item).Count);

        // Every input of the menus has a button, as the game maps them: the cartridge's L, R and SELECT are the
        // controller's own, fixed whatever play has on them (#5227).
        var mapping = new InputMapping(options, () => Schemes.PlayInputs.Menus);
        foreach (SchemeInput input in Schemes.PlayInputs.Menus.Inputs)
            Expect.True(mapping.ButtonsOf(Schemes.PlayInputs.Menus, input.Name).Count > 0, $"the menus' {input.Name} has no button");
    }

    /// <summary>
    /// An options file kept from when the menus cancelled on the cartridge's X key has its cancel moved to the B key, the
    /// standard of now, where it was the standard of then and nothing else; one the player bound otherwise is kept, and so is
    /// any cancel of a file written since.
    /// </summary>
    [Check]
    public void AnOptionsFileOfTheOldStandardCancelHasItMovedToTheNewOne()
    {
        var definition = new SuperMetroid();
        using var assets = new TempAssets();
        List<string> CancelOf(int version, string buttons)
        {
            string file = Path.Combine(assets.Folder, $"options-{version}-{buttons.Length}.json");
            File.WriteAllText(file, $"{{ \"Version\": {version}, \"Bindings\": {{ \"{GameAction.Cancel.Name}\": [{buttons}] }} }}");
            return Options.Load(file, definition.StandardBindings).Bindings[GameAction.Cancel.Name];
        }

        Expect.Equal("key:C", string.Join(" ", CancelOf(1, "\"key:Z\"")), "the old standard moves");
        Expect.Equal("key:C", string.Join(" ", CancelOf(0, "\"key:Z\"")), "from a file older still too");
        Expect.Equal("key:Z key:V", string.Join(" ", CancelOf(1, "\"key:Z\", \"key:V\"")), "one the player bound otherwise is kept");
        Expect.Equal("key:V", string.Join(" ", CancelOf(1, "\"key:V\"")), "and so is another key");
        Expect.Equal("key:Z", string.Join(" ", CancelOf(2, "\"key:Z\"")), "and Z chosen since");
    }

    /// <summary>The names of equipment, amounts, kinds of hit, areas, bosses, events, music and actions are all in small letters and figures with underscores between, none twice in its list.</summary>
    [Check]
    public void EveryListOfNamesIsWrittenTheSameWayWithNoNameTwice()
    {
        IReadOnlyList<string>[] lists =
        [
            Equipment.All, Amounts.All, HitKinds.All, Areas.All, Bosses.All, StoryEvents.All, Music.All,
            [.. Actions.All.Select(action => action.Name)],
        ];
        foreach (IReadOnlyList<string> list in lists)
        {
            Expect.True(list.Count > 0);
            Expect.Equal(list.Count, list.Distinct(StringComparer.Ordinal).Count());
            foreach (string name in list)
                Expect.True(Regex.IsMatch(name, "^[a-z0-9]+(_[a-z0-9]+)*$"), name);
        }
    }

    /// <summary>No story event has the name a boss's defeat is recorded by, which is the boss's name and "_defeated".</summary>
    [Check]
    public void NoTwoFactsInProgressShareAName()
    {
        // Equipment is not a fact, but story events and boss defeats are recorded side by side in progress.
        var facts = StoryEvents.All.Concat(Bosses.All.Select(Bosses.Defeated)).ToList();
        Expect.Equal(facts.Count, facts.Distinct(StringComparer.Ordinal).Count());
        Expect.Equal("kraid_defeated", Bosses.Defeated(Bosses.Kraid));
    }

    /// <summary>The amount the engine takes a player's health from has the name this game gives Samus's energy.</summary>
    [Check]
    public void TheEnginesEnergyIsThisGamesEnergy() =>
        Expect.Equal(Engine.Actors.Inventory.Energy, Amounts.Energy);
}
