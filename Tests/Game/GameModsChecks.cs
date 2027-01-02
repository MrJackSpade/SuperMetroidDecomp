using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Menus;
using Godot;

namespace Game.Tests;

/// <summary>
/// The mods left out while they lack what they need, and what a saved game and a recording have to do with mods (#4974), each in the
/// game itself, its title in control.
/// </summary>
public sealed class GameModsChecks
{
    /// <summary>The decisions of a mod that changes play: its <c>decisions.json</c>, turning the quick morph on.</summary>
    private const string Physics = "{\"rolling_builds_dash\": true}";

    /// <summary>A mod that needs another, or cannot be beside one, or whose code is for another version of what the game offers, is told of and left out until that is put right.</summary>
    [Check]
    public void AModIsLeftOutWhileWhatItNeedsIsNotOn()
    {
        using var play = new ModPlay();
        play.Install("needs", static _ => { }, "\"requires\": [\"base\"]");
        play.Start();
        Expect.Equal("needs mod_needs", Told(play));
        play.Install("base", static _ => { });
        play.Session.LayMods();
        Expect.Equal("", Told(play));
        play.Install("apart", static _ => { }, "\"conflicts\": [\"base\"]");
        play.Session.LayMods();
        Expect.Equal("apart mod_conflicts", Told(play));
        play.Session.Mods.Uninstall("apart");
        play.Install("later", static _ => { }, "\"api\": 1000");
        play.Session.LayMods();
        Expect.Equal("later mod_other_api", Told(play));

        static string Told(ModPlay play) => string.Join(" ", play.Session.Mods.AllSetAside.Select(wrong => $"{wrong.Mod} {wrong.Words?.Name}"));
    }

    /// <summary>Each of the cartridge's instruments plays A4 at A4, held far past its sample, and all but the whistle fall as they are held.</summary>
    [Check]
    public void TheCartridgesInstrumentsAreInTuneAndFallAsTheyAreHeld()
    {
        string[] names = [Data.Instruments.Brass, Data.Instruments.Whistle, Data.Instruments.Bass, Data.Instruments.Flute, Data.Instruments.Choir];
        Expect.Equal(5, names.Length);
        using var play = new ModPlay();
        play.Install("tunes", folder =>
        {
            foreach (string name in names)
                File.WriteAllText(InstalledMods.PlaceIn(folder, $"music/a_{name}.notes.json"),
                    $$"""{ "length": 1, "voices": { "a": { "instrument": "{{name}}" } }, "notes": [{ "voice": "a", "pitch": "A4", "at": 0, "lasts": 1 }] }""");
        });
        play.Start();
        foreach (string name in names)
        {
            byte[] data = ((Godot.AudioStreamWav)play.Session.Content.LoadMusic($"music/a_{name}.ogg", loops: false)).Data;
            double[] heard = [.. Enumerable.Range(0, data.Length / 4).Select(frame => (double)BitConverter.ToInt16(data, frame * 4))];

            // How strongly each pitch near A4 is heard in the first half second, a third of a semitone apart, over three octaves.
            double At(double hertz) => Math.Sqrt(
                Math.Pow(Enumerable.Range(0, 16000).Sum(frame => heard[frame] * Math.Cos(2 * Math.PI * hertz * frame / 32000)), 2)
                + Math.Pow(Enumerable.Range(0, 16000).Sum(frame => heard[frame] * Math.Sin(2 * Math.PI * hertz * frame / 32000)), 2));
            int nearest = Enumerable.Range(-15, 31).MaxBy(step => At(440 * Math.Pow(2, step / 36.0)));
            Expect.True(Math.Abs(nearest) <= 1, $"the {name} plays A4 {nearest} thirds of a semitone from it");
            Expect.True(At(220) < At(440) && (name == Data.Instruments.Brass || At(880) < At(440)), $"the {name} plays A4 in its own octave");

            double left = heard[15000..16000].Max(Math.Abs) / heard[..1000].Max(Math.Abs);
            Expect.True(name == Data.Instruments.Whistle ? left > 0.9 : left < 0.5, $"the {name} held half a second has {left} left");
        }
    }

    /// <summary>A mod whose music's notes cannot be played is set aside as it is laid, its file named, not as the piece is first heard.</summary>
    [Check]
    public void AModWhoseNotesCannotBePlayedIsSetAsideAsItIsLaid()
    {
        using var play = new ModPlay();
        play.Install("wrong", folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "music/wrong.notes.json"),
            """
            { "length": 1, "voices": {}, "notes": [
              { "voice": "horn", "pitch": "A4", "at": 0, "lasts": 1 }] }
            """));
        play.Start();
        ModFailure wrong = play.Session.Mods.AllSetAside.Single();
        Expect.Equal("wrong music/wrong.notes.json", $"{wrong.Mod} {wrong.File}");
        Expect.True(wrong.Problem!.Contains("none of its voices", StringComparison.Ordinal), wrong.Problem);
        Expect.Equal(2, wrong.Line);
    }

    /// <summary>A mod whose piece is played on an instrument there is none of is set aside, and the game starts without it.</summary>
    [Check]
    public void AModWhosePieceNamesNoInstrumentIsSetAside()
    {
        using var play = new ModPlay();
        play.Install("wrong", folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "music/wrong.notes.json"),
            """
            { "length": 1, "voices": {
              "lead": {
                "instrument": "bras" } },
              "notes": [{ "voice": "lead", "pitch": "A4", "at": 0, "lasts": 1 }] }
            """));
        play.Start();
        ModFailure wrong = play.Session.Mods.AllSetAside.Single();
        Expect.Equal("wrong music/wrong.notes.json", $"{wrong.Mod} {wrong.File}");
        Expect.True(wrong.Problem!.Contains("instruments/bras.wav", StringComparison.Ordinal), wrong.Problem);
        Expect.Equal(3, wrong.Line);
    }

    /// <summary>Of two mods that both give a piece as its notes, the upper's file is played whole: what it leaves out is not the lower's, and no voice of the lower's is looked for.</summary>
    [Check]
    public void OfTwoModsNotesForAPieceTheUppersArePlayedWhole()
    {
        const string plain = """{ "length": 1, "voices": {}, "notes": [] }""", wrong = """{ "length": 1, "voices": { "lead": { "instrument": "bras" } }, "notes": [] }""";
        string SetAside(params (string Mod, string Notes)[] mods)
        {
            using var play = new ModPlay();
            foreach ((string mod, string notes) in mods)
                play.Install(mod, folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "music/both.notes.json"), notes));
            play.Start();
            return string.Join(", ", play.Session.Mods.AllSetAside.Select(failure => $"{failure.Mod} {failure.File}"));
        }

        // Whichever of the two their order has uppermost, one way round the wrong one is beneath and is not read.
        string[] told = [SetAside(("a", plain), ("b", wrong)), SetAside(("a", wrong), ("b", plain))];
        Expect.Equal(1, told.Count(failures => failures.Length == 0));
        Expect.Equal(1, told.Count(failures => failures is "a music/both.notes.json" or "b music/both.notes.json"));
    }

    /// <summary>A mod whose piece has a track of another form beside it is set aside as it is laid, not as the piece is first heard.</summary>
    [Check]
    public void AModWhosePieceHasTwoTracksIsSetAsideAsItIsLaid()
    {
        using var play = new ModPlay();
        play.Install("twice", folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, "music/twice.notes.json"), """{ "length": 1, "voices": {}, "notes": [] }""");
            File.WriteAllBytes(InstalledMods.PlaceIn(folder, "music/twice.pcm"), []);
        });
        play.Start();
        ModFailure twice = play.Session.Mods.AllSetAside.Single();
        Expect.Equal("twice music/twice.pcm", $"{twice.Mod} {twice.File}");
        Expect.True(twice.Problem!.Contains("music/twice.notes.json", StringComparison.Ordinal), twice.Problem);
    }

    /// <summary>A mod that gives a piece two tracks is the one set aside, though another beneath it gives the piece's notes.</summary>
    [Check]
    public void AModWithTwoTracksOverAnothersNotesIsTheOneSetAside()
    {
        string SetAside(params string[] order)
        {
            using var play = new ModPlay();
            foreach (string mod in order)
            {
                play.Install(mod, folder =>
                {
                    if (mod == "notes")
                    {
                        File.WriteAllText(InstalledMods.PlaceIn(folder, "music/twice.notes.json"), """{ "length": 1, "voices": {}, "notes": [] }""");
                        return;
                    }

                    File.WriteAllBytes(InstalledMods.PlaceIn(folder, "music/twice.pcm"), []);
                    File.WriteAllBytes(InstalledMods.PlaceIn(folder, "music/twice.wav"), []);
                });
            }

            play.Start();
            return string.Join(", ", play.Session.Mods.AllSetAside.Select(failure => $"{failure.Mod} {failure.File}"));
        }

        // Beneath the notes, the two tracks are not played, and nothing is wrong.
        Expect.Equal(", twice music/twice.pcm", string.Join(", ", new[] { SetAside("notes", "twice"), SetAside("twice", "notes") }.Order(StringComparer.Ordinal)));
    }

    /// <summary>Of two mods that give a piece a track each, of two forms, the one laid over the other is heard and neither is set aside.</summary>
    [Check]
    public void OfTwoModsTracksForAPieceTheUpperIsHeard()
    {
        int Heard(params string[] order)
        {
            using var play = new ModPlay();
            foreach (string mod in order)
            {
                play.Install(mod, folder =>
                {
                    if (mod == "notes")
                        File.WriteAllText(InstalledMods.PlaceIn(folder, "music/twice.notes.json"), """{ "length": 1, "voices": {}, "notes": [] }""");
                    else
                        File.WriteAllBytes(InstalledMods.PlaceIn(folder, "music/twice.pcm"), [.. "MSU1"u8, .. new byte[4 + 400]]);
                });
            }

            play.Start();
            Expect.Equal(0, play.Session.Mods.AllSetAside.Count);
            Engine.Content.ContentLibrary content = play.Session.Content;
            int rate = ((Godot.AudioStreamWav)content.LoadMusic("music/twice.ogg", loops: false)).MixRate;
            Expect.Equal(content.RankOf("music/twice.notes.json") < content.RankOf("music/twice.pcm") ? 32000 : 44100, rate);
            return rate;
        }

        Expect.True(Heard("notes", "pack") != Heard("pack", "notes"), "their order says which is heard");
    }

    /// <summary>
    /// A mod installed by a game before 2.1.0, whose manifest gives its version and the game versions it was made for, is
    /// read and played with: a mod has no version, and those names are passed over.
    /// </summary>
    [Check]
    public void AModInstalledWithAVersionIsPlayedWith()
    {
        using var play = new ModPlay();
        play.Mods.Install(folder => File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile),
            "{ \"id\": \"older\", \"name\": \"Older\", \"version\": \"1.1.0\", \"game_versions\": \"[1.5.0-test, 2.1.0-unstable)\" }"));
        var again = new InstalledMods(Path.Combine(play.Folder, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound);
        InstalledMod older = again.Find("older");
        Expect.Equal("Older", older.Manifest.Name);
        Expect.True(older.Unread is null, $"its manifest is read: {older.Unread?.Problem}");
        Expect.Equal("nothing", again.Unfit(Engine.Mods.ModThings.Api)?.Mod ?? "nothing");
    }

    /// <summary>
    /// The game started with an options file whose aspect ratio is none of its own, and whose ending time is no number, starts
    /// with the defaults, tells of both before its title, and goes on to the title, where they are not told of again (#5803).
    /// </summary>
    [Check]
    public void TheGameStartsWithSettingsThatCannotBeAndTellsOfThem()
    {
        using var play = new ModPlay();
        Directory.CreateDirectory(play.Folder);
        File.WriteAllText(Path.Combine(play.Folder, "options.json"),
            """{ "Settings": { "DisplaySettings:AspectRatio": "2560X1440", "PlaySettings:EndingTime": "soon", "DisplaySettings:Resolution": "1440" } }""");
        play.Start();
        Expect.Equal(new Vector2I(2560, 1440), new Settings.WindowShape(play.Session.Configuration).WindowSize);
        play.Session.Step(new GameInput([], []));
        Expect.True(play.Session.Mode is SettingsPassedOverMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Press(GameAction.Confirm);
        play.Session.Step(new GameInput([], []));
        Expect.True(play.Session.Mode is TitleMode, $"{play.Session.Mode.GetType().Name} is in control");
    }

    /// <summary>A mod set aside and told of stays set aside, and is not told of again, as another is switched: the player stays where they are.</summary>
    [Check]
    public void AModSetAsideIsNotToldOfAgainAsAnotherIsSwitched()
    {
        using var play = new ModPlay();
        play.Install("needy", static _ => { }, "\"requires\": [\"gone\"]");
        play.Install("other", static _ => { });
        play.Start();
        Expect.True(play.Session.Mode is ModFailureMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Press(GameAction.Confirm);
        Expect.True(play.Session.Mode is TitleMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Session.Mods.Switch("other", on: false);
        play.Session.LayMods();
        play.Session.Step(new GameInput([], []));
        Expect.True(play.Session.Mode is TitleMode, $"{play.Session.Mode.GetType().Name} is in control, where the switch left the title");
        Expect.Equal("needy mod_needs", string.Join(" ", play.Session.Mods.AllSetAside.Select(wrong => $"{wrong.Mod} {wrong.Words?.Name}")));
    }

    /// <summary>A mod wrong in the same way once its files are read again is told of again, as one put right would not be.</summary>
    [Check]
    public void AModStillWrongAsItsFilesAreReadAgainIsToldOfAgain()
    {
        using var play = new ModPlay();
        play.Install("needy", static _ => { }, "\"requires\": [\"gone\"]");
        play.Start();
        Expect.True(play.Session.Mode is ModFailureMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Press(GameAction.Confirm);
        Expect.True(play.Session.Mode is TitleMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Session.ReadModsAgain();
        play.Session.Step(new GameInput([], []));
        Expect.True(play.Session.Mode is ModFailureMode, $"{play.Session.Mode.GetType().Name} is in control, with the mod still wrong");
    }

    /// <summary>A mod whose code goes on without end is named to the player by its own name though a game begun since, beside its own, has not got it.</summary>
    [Check]
    public void AModIsStillNamedOnceAGameWithoutItIsBegunBesideItsOwn()
    {
        using var play = new ModPlay();
        play.Install("mine", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{}"));
        play.Start();
        using var beside = new ModPlay();
        beside.Install("other", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{}"));
        beside.Start();
        foreach (InstalledMod mod in new[] { play.Mods.Find("mine"), beside.Mods.Find("other") })
            Expect.Equal(mod.Manifest.Name, Engine.Mods.HungScript.Names.GetValueOrDefault(mod.Folder, "none"));
    }

    /// <summary>The game started with a mod whose manifest is gone says so before its title, and goes on without the mod, which can be uninstalled (#5113).</summary>
    [Check]
    public void TheGameStartsWithoutAModThatCannotBeRead()
    {
        using var play = new ModPlay();
        play.Install("needs", static _ => { }, "\"requires\": [\"bare\"]");
        play.Install("bare", static _ => { });
        File.Delete(Path.Combine(play.Mods.Find("bare").Folder, InstalledMods.ManifestFile));
        play.Mods.ReadAgain();
        play.Start();
        Expect.Equal("bare mod_no_manifest, needs mod_needs", string.Join(", ", play.Session.Mods.AllSetAside.Select(wrong => $"{wrong.Mod} {wrong.Words?.Name}").Order()));
        Expect.True(play.Session.Mode is ModFailureMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Press(GameAction.Confirm);
        Expect.True(play.Session.Mode is TitleMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Session.Mods.Uninstall("needs");
        play.Session.Mods.Uninstall("bare");
        play.Session.LayMods();
        Expect.Equal(0, play.Session.Mods.AllSetAside.Count);
    }

    /// <summary>
    /// The game started with a mod that draws a picture from one the game no longer makes, as an older Redux's Spazer + Plasma does,
    /// says so before its title, naming the mod and its file, and goes on without it.
    /// </summary>
    [Check]
    public void TheGameStartsWithoutAModThatDrawsFromAPictureThatIsGone()
    {
        using var play = new ModPlay();
        play.Install("older", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "pictures.json"), """
            { "pictures": { "samus/shots/combined/spazer/a246.png": { "size": [8, 8], "parts": [{ "picture": "samus/shots/characters/plasma/spazer/3.png", "x": 0, "y": 0 }] } } }
            """));
        play.Start();
        Expect.Equal("older pictures.json", string.Join(", ", play.Session.Mods.AllSetAside.Select(wrong => $"{wrong.Mod} {wrong.File}")));
        Expect.True(play.Session.Mode is ModFailureMode, $"{play.Session.Mode.GetType().Name} is in control");
        play.Press(GameAction.Confirm);
        Expect.True(play.Session.Mode is TitleMode, $"{play.Session.Mode.GetType().Name} is in control");
    }

    /// <summary>
    /// A saved game holds nothing of mods, and is played with them as they are now: updated, switched, its options switched
    /// and taken away; and what a save of an earlier build holds of them is passed over.
    /// </summary>
    [Check]
    public void ASavedGameHoldsNothingOfModsAndIsPlayedWithThemAsTheyAre()
    {
        using var play = new ModPlay();
        void Install(string version) => play.Install("mod", folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, "made.json"), $"{{\"version\":{version}}}");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "options/part/rules.json"), "{}");
        }, "\"options\": [{ \"id\": \"part\", \"name\": \"Part\", \"on\": false }]");
        Install("1");
        play.Start();
        GameSession session = play.Session;
        NewGameData begins = GameLoad.NewGame(session.Content);
        SaveData save = SaveData.Capture(session, begins.Room, begins.EntryPoint);
        string text = save.Serialize();
        Expect.False(text.Contains("mod", StringComparison.OrdinalIgnoreCase), text);
        var earlier = new SaveData();
        earlier.Deserialize(text.Insert(1, "\"Mods\": [ { \"Id\": \"gone\", \"Version\": \"1\" } ],"));
        session.Saves.Write(1, earlier);

        Expect.Equal("1 False", Played());
        Install("2");
        session.LayModsAgain();
        Expect.Equal("2 False", Played());
        session.Mods.SwitchOption("mod", "part", on: true);
        Expect.Equal("2 True", Played());
        session.Mods.Switch("mod", on: false);
        Expect.Equal("none", Played());
        session.Mods.Switch("mod", on: true);
        Expect.Equal("2 True", Played());
        session.Mods.Uninstall("mod");
        Expect.Equal("none", Played());

        string Played()
        {
            session.LayMods();
            Expect.True(session.LoadSlot() is not null, "the game is loaded");
            if (!session.Content.Has("made.json"))
                return "none";
            string made = session.Content.Read("made.json", static text => text);
            return $"{made.Single(char.IsAsciiDigit)} {session.Content.Has("rules.json")}";
        }
    }

    /// <summary>
    /// Code requires its own mod's file where a mod laid over it holds one at the same path, and is refused one only the other
    /// mod holds (#5978).
    /// </summary>
    [Check]
    public void CodeRequiresItsOwnModsFileThoughAModOverItHasOneByItsName()
    {
        using var play = new ModPlay();
        play.Install("over", static folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, "code/shared.luau"), "return { whose = \"over\" }");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "code/theirs.luau"), "return { whose = \"over\" }");
        });
        play.Install("under", static folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{ \"rolling_builds_dash\": { \"code\": \"code/mine.luau\" } }");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "code/shared.luau"), "return { whose = \"under\" }");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "code/mine.luau"),
                "assert(require(\"code/shared.luau\").whose == \"under\", \"another mod's\")\nreturn { rolling_builds_dash = function() return true end }");
        });
        play.Start();
        GameSession session = play.Session;
        Expect.True(session.Decisions is not null, "its own file is the one required");

        File.WriteAllText(session.Content.ModFileOf("code/mine.luau"), "require(\"code/theirs.luau\")\nreturn {}");
        session.ReadModsAgain();
        ModFailure wrong = FailureOfDecisions(session);
        Expect.True(wrong.Mod == "under" && wrong.Problem?.Contains("code/theirs.luau: is a file of code that the mod laid from", StringComparison.Ordinal) == true, $"{wrong.Mod}: {wrong.Problem}");
    }

    /// <summary>RELOAD takes a mod's files as they are in its folder now, its data and its code, with no restart; code made wrong fails as it is read, and is told of by its file.</summary>
    [Check]
    public void AModsFilesAreReadAgainWithNoRestart()
    {
        using var play = new ModPlay();
        play.Install("mine", folder =>
        {
            File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{ \"rolling_builds_dash\": { \"code\": \"code/mine.luau\" } }");
            File.WriteAllText(InstalledMods.PlaceIn(folder, "code/mine.luau"), "return { rolling_builds_dash = function() return true end }");
        });
        play.Start();
        GameSession session = play.Session;
        string file = session.Content.ModFileOf("code/mine.luau");
        File.WriteAllText(file, "return { rolling_builds_dash = 1 }");
        session.ReadModsAgain();
        ModFailure wrong = FailureOfDecisions(session);
        Expect.Equal("code/mine.luau rolling_builds_dash", $"{wrong.File} {(wrong.Problem?.Contains("rolling_builds_dash", StringComparison.Ordinal) == true ? "rolling_builds_dash" : wrong.Problem)}");
        File.WriteAllText(file, "return { rolling_builds_dash = function() return false end }");
        session.ReadModsAgain();
        Expect.True(session.Decisions is not null, "the code is read as it is now");
    }

    /// <summary>The failure of a mod that reading the decisions the mods of <paramref name="session"/> answer comes to.</summary>
    /// <param name="session">The session whose mods, read afresh, hold something wrong.</param>
    /// <exception cref="CheckFailedException">Nothing was wrong.</exception>
    private static ModFailure FailureOfDecisions(GameSession session)
    {
        try
        {
            _ = session.Decisions;
        }
        catch (Exception exception) when (ModFailure.Of(exception, session.Mods, session.Content) is { } failure)
        {
            return failure;
        }

        throw new CheckFailedException("the decisions are read with nothing wrong");
    }

    /// <summary>
    /// A mod the command line names is played with where it lies, in place of an installed one of its id (#5073): none of it
    /// is listed or taken away; a failure names it; and a recording made with it holds it.
    /// </summary>
    [Check]
    public void AModIsPlayedWithWhereItLiesAndNothingOfItIsKept()
    {
        using var play = new ModPlay();
        play.Install("mine", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), "{ \"wall_jump_steered\": true }"));
        string list = Path.Combine(play.Folder, InstalledMods.Folder, "installed.json"), listed = File.ReadAllText(list);
        string lies = Path.Combine(play.Folder, "made", "mine");
        File.WriteAllText(InstalledMods.PlaceIn(lies, "mod.json"), "{ \"id\": \"mine\", \"name\": \"Mine Here\", \"api\": 1 }");
        File.WriteAllText(InstalledMods.PlaceIn(lies, "decisions.json"), "{ \"rolling_builds_dash\": { \"code\": \"code/mine.luau\" } }");
        string code = InstalledMods.PlaceIn(lies, "code/mine.luau");
        File.WriteAllText(code, "return { rolling_builds_dash = function() return true end }");
        Expect.Equal(lies, InstalledMods.AskedFolder(["--record", $"--mod={lies}"]));
        Expect.Equal(null, InstalledMods.AskedFolder([$"--assets={lies}"]));

        play.Mods.PlayWith(lies);
        play.Start();
        GameSession session = play.Session;
        Expect.Equal($"mine Mine Here {code}", $"{string.Join(" ", session.Mods.ForRecording().Select(mod => $"{mod.Id} {mod.Name}"))} {Path.GetFullPath(session.Content.ModFileOf("code/mine.luau"))}");
        Expect.Equal(listed, File.ReadAllText(list));

        File.WriteAllText(code, "return { rolling_builds_dash = 1 }");
        session.ReadModsAgain();
        ModFailure wrong = FailureOfDecisions(session);
        Expect.Equal("mine code/mine.luau", $"{wrong.Mod} {wrong.File}");
        File.WriteAllText(code, "return { rolling_builds_dash = function() return true end }");
        session.ReadModsAgain();

        play.Mods.CopyTo(Path.Combine(play.Folder, "copied"), play.Mods.ForRecording());
        var copied = new InstalledMods(Path.Combine(play.Folder, "copied"), ProjectDefinition.Loaded.IsLookOrSound);
        Expect.Equal("mine Mine Here", string.Join(" ", copied.ForRecording().Select(mod => $"{mod.Id} {mod.Name}")));

        play.Mods.Uninstall("mine");
        Expect.True(File.Exists(code), "its folder is left as it is");
        Expect.Equal("mine False", $"{play.Mods.Find("mine").Manifest.Name} {play.Mods.Find("mine").IsTemporary}");
        var next = new InstalledMods(Path.Combine(play.Folder, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound);
        Expect.Equal("mine", string.Join(" ", next.All.Select(mod => mod.Manifest.Name)));
    }

    /// <summary>A part of a mod that holds code changes play wherever the code lies, so TAS SYNC sets it aside.</summary>
    [Check]
    public void CodeChangesPlayWhereverItLies()
    {
        Expect.True(ProjectDefinition.Loaded.IsLookOrSound("languages/english.json"));
        Expect.False(ProjectDefinition.Loaded.IsLookOrSound("languages/code.luau"));
        Expect.False(ProjectDefinition.Loaded.IsLookOrSound("code/boss.luau"));
    }

    /// <summary>A recording holds the mods its session was played with, and is played with them out of the player's, and with nothing else.</summary>
    [Check]
    public void ARecordingIsPlayedWithTheModsItWasMadeWith()
    {
        using var play = new ModPlay();
        play.Install("physics", folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "decisions.json"), Physics));
        play.Install("other", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "rules.json"), "{}"));
        InstalledMods mods = play.Mods;
        mods.Switch("other", on: false);
        play.Install("controls", static folder => File.WriteAllText(InstalledMods.PlaceIn(folder, "controls/mine.luau"), "return {}"));
        string file = Path.Combine(play.Folder, "made.jsonl");
        using (InputRecording recording = InputRecording.Begin(file, play.Folder, Path.Combine(play.Folder, "options.json"), Path.Combine(play.Folder, "saves"), "2.1.0", mods.ForRecording()))
            recording.Played(1, InputSample.None);
        string unpacked = InputPlayback.Read(file).Unpack(Path.Combine(play.Folder, "playback"), mods);
        var with = new InstalledMods(Path.Combine(unpacked, InstalledMods.Folder), ProjectDefinition.Loaded.IsLookOrSound);
        Expect.Equal("physics controls", string.Join(" ", with.All.Select(mod => mod.Id)));
        mods.Uninstall("physics");
        Expect.Throws<InvalidDataException>(() => InputPlayback.Read(file).Unpack(Path.Combine(play.Folder, "again"), mods));
    }

    /// <summary>The game started from its title with the mods a check makes, in a folder of its own.</summary>
    internal sealed class ModPlay : IDisposable
    {
        /// <summary>The game's loop, in the check runner's stage but not stepped by itself; null until <see cref="Start"/>.</summary>
        private GameLoop? _loop;

        /// <summary>The folder the play keeps its files in.</summary>
        public string Folder { get; } = Path.Combine(Path.GetTempPath(), "game-mods-" + Guid.NewGuid().ToString("N"));

        /// <summary>A play with the project's own mods <paramref name="mods"/> installed, and none where none is given.</summary>
        /// <param name="mods">The mods of the project's own, each with the options it is played with.</param>
        public ModPlay(params ProjectMod[] mods)
        {
            Saves = new SaveFile(Path.Combine(Folder, "saves"), ProjectDefinition.Loaded.SaveSlots);
            string folder = Path.Combine(Folder, InstalledMods.Folder);
            Mods = mods.Length > 0 ? ProjectMods.InstallInto(folder, mods) : new InstalledMods(folder, ProjectDefinition.Loaded.IsLookOrSound);
        }

        /// <summary>The saved games.</summary>
        public SaveFile Saves { get; }

        /// <summary>The mods.</summary>
        public InstalledMods Mods { get; }

        /// <summary>The session, once started.</summary>
        public GameSession Session => (_loop ?? throw new InvalidOperationException("The play has not been started.")).Session;

        /// <summary>
        /// Installs a mod whose files <paramref name="fill"/> puts in the folder it is given, its manifest saying
        /// <paramref name="says"/> besides.
        /// </summary>
        /// <param name="id">The mod's id, which is its name too.</param>
        /// <param name="fill">Writes the mod's files, all but the manifest, given the folder they go in.</param>
        /// <param name="says">More of the manifest, as JSON's keys and values; no tags, for nothing more.</param>
        public void Install(string id, Action<string> fill, string says = "\"tags\": []") => Mods.Install(folder =>
        {
            fill(folder);
            File.WriteAllText(InstalledMods.PlaceIn(folder, InstalledMods.ManifestFile), $"{{ \"id\": \"{id}\", \"name\": \"{id}\", {says} }}");
        });

        /// <summary>Starts the game at its title.</summary>
        public void Start()
        {
            GameDefinition definition = ProjectDefinition.Loaded;
            Options options = Options.Load(Path.Combine(Folder, "options.json"), definition.StandardBindings);
            _loop = new GameLoop { Name = "ModLoop" };
            _loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), Mods, Saves, options);
            TestRunner.Stage.AddChild(_loop);
            _loop.SetPhysicsProcess(false);
        }

        /// <summary>Plays one update with <paramref name="action"/> pressed, and one with nothing held.</summary>
        /// <param name="action">What is newly pressed, held for that one update.</param>
        public void Press(GameAction action)
        {
            Session.Step(new GameInput([action], [action]));
            Session.Step(new GameInput([], []));
        }

        /// <summary>Takes the game out of the stage, if it was started, and deletes the play's folder.</summary>
        public void Dispose()
        {
            if (_loop is not null)
            {
                TestRunner.Stage.RemoveChild(_loop);
                _loop.Free();
            }

            Directory.Delete(Folder, recursive: true);
        }
    }
}
