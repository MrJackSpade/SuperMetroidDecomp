using Engine.Audio;
using Engine.Core;
using Game.Saves;
using Engine.Input;
using Godot;

namespace Game.Tests.Movies;

/// <summary>
/// One recorded movie played through the game, an update of the game at a time, and checked against the cartridge on
/// every update of the movie: what the movie runner (<see cref="MovieRunner"/>) plays straight through and the
/// recorder (<c>Game.Tools.Recorder</c>) plays a frame at a time. The game is given one update for each update of the
/// movie, with the movie's buttons; hardware lag is not played. It never puts the game right from the movie. What
/// the host of a recording stands in for is the hardware the recording was made on: its sound program answers the
/// game when the cartridge's answered, and its doors load their rooms at the pace the console did
/// (<see cref="MovieGame"/>).
/// </summary>
/// <remarks>
/// A movie that begins as the console is switched on begins the game as a player's is, on an empty folder of saves
/// holding the cartridge's saved games. One that begins from a snapshot is brought to the snapshot first
/// (<see cref="MovieStart"/>), as it is made. A reset of the console inside a movie ends the game and begins it again
/// on the same saves. A message box, which the cartridge plays inside one of its updates reading the controller
/// itself, is played with the movie's own frames (<see cref="MovieFile"/>) for as long as the cartridge's lasted.
/// A movie recorded on a ROM hack is played with the project's mods of it installed, and its buttons read by their scheme
/// on the buttons the cartridge's controls give it (<see cref="MovieTrace.RecordedWith"/>, <see cref="MovieTrace.Scheme"/>, #5894).
/// </remarks>
public sealed class MoviePlayback : IDisposable
{
    /// <summary>The node each game begun is put under.</summary>
    private readonly Node _host;
    /// <summary>Makes what plays the sounds of a game, once for each game begun.</summary>
    private readonly Func<GameSession, AudioDirector> _directorOf;
    /// <summary>Told of each game once it has been begun and has its sounds.</summary>
    private readonly Action<GameLoop> _begun;
    /// <summary>The movie's own file: its starting memory, and its buttons frame by frame for a message box.</summary>
    private readonly MovieFile _file;
    /// <summary>The game as a movie's host begins it, always a <see cref="MovieGame"/>.</summary>
    private readonly GameDefinition _definition;
    /// <summary>The folder made for this play's saves and options, deleted as it is closed.</summary>
    private readonly string _saves;
    /// <summary>The settings of the display each game is begun with.</summary>
    private readonly Game.Tools.RecordedLook _look;
    /// <summary>The folder the movie's mods are installed in, in the saves' folder; null for a movie of the cartridge alone.</summary>
    private readonly string? _mods;

    /// <summary>The game being played; null between the end of one and the beginning of the next.</summary>
    private GameLoop? _loop;
    /// <summary>What plays that game's sounds, given its turn after each update; null with no game.</summary>
    private AudioDirector? _director;
    /// <summary>The controller that game is played with, given the movie's buttons; null with no game.</summary>
    private MovieController? _controller;

    /// <summary>The states of the cartridge's sound handler in the record of the update last played; null when that update had none.</summary>
    private int[]? _soundStates;

    /// <summary>The special settings and the controls the cartridge has with each file, by its slot; and the slot of the file being played.</summary>
    private readonly Dictionary<int, (CartridgeFileSettings Settings, Dictionary<string, string> Controls)> _ofFile = [];
    /// <summary>The slot of the file being played; null before one is taken and after a reset.</summary>
    private int? _playing;

    /// <summary>
    /// Opens the movie whose trace is the folder <paramref name="folder"/>, played from <paramref name="folders"/>, and
    /// begins its game under <paramref name="host"/>: <paramref name="directorOf"/> makes the host of a game's sounds,
    /// and <paramref name="begun"/> is told of each game begun, the first and any begun again by a reset; each is drawn
    /// in <paramref name="look"/>.
    /// </summary>
    /// <param name="host">A node in the tree, which the game is put under and taken from.</param>
    /// <param name="folder">The trace's folder, whole or from the folder the program runs in.</param>
    /// <param name="folders">Where the movie's file is read from and the saves are kept.</param>
    /// <param name="directorOf">Makes the player of a game's sounds, given the game.</param>
    /// <param name="begun">Told of each game begun, to fit it to a window or do nothing.</param>
    /// <param name="look">Which of the game's lights and 3D effects it is drawn with.</param>
    public MoviePlayback(Node host, string folder, MovieFolders folders, Func<GameSession, AudioDirector> directorOf, Action<GameLoop> begun, Game.Tools.RecordedLook look)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(folders);
        ArgumentNullException.ThrowIfNull(directorOf);
        ArgumentNullException.ThrowIfNull(begun);
        ArgumentNullException.ThrowIfNull(look);
        (_host, _directorOf, _begun, _look) = (host, directorOf, begun, look);
        Trace = MovieTrace.Open(folder);
        Check = new MovieCheck(Trace);
        _file = MovieFile.Of(Trace, folders.Repository);
        Console.WriteLine($"MOVIE {Trace.Name}: {Trace.Updates.Count} updates, {Trace.RecordCount} records, layout {Trace.Layout}, " +
            (Trace.StartsFromReset ? "from switching on" : "from a snapshot"));

        MovieGame game = MovieGame.Of(ProjectDefinition.Loaded);
        game.RecordedOnMods = Trace.RecordedWith.Count > 0;
        _definition = game;
        _saves = Path.Combine(folders.Scratch, "movie-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_saves);
        if (game.RecordedOnMods)
        {
            // Installed once, as a player installs them; each game begun, a reset's among them, takes them up from there.
            _mods = Path.Combine(_saves, Engine.Content.InstalledMods.Folder);
            ProjectMods.InstallInto(_mods, Trace.RecordedWith);
            Console.WriteLine("RECORDED WITH " + string.Join(", ", Trace.RecordedWith.Select(mod => $"{mod.Id} ({string.Join(" ", mod.On)})"))
                + (Trace.Scheme is { } scheme ? $", read by {scheme.Name}" : ""));
        }
        if (Trace.StartsFromReset)
        {
            // The cartridge's saved games, and the slot its choice of saved game begins on, as the game keeps them.
            var kept = new SaveFile(_saves, _definition.SaveSlots);
            for (int slot = 0; slot < _definition.SaveSlots; slot++)
            {
                if (!CartridgeSave.Holds(_file.KeptMemory, slot))
                    continue;
                CartridgeSave save = CartridgeSave.OfSlot(_file.KeptMemory, slot, Engine.Content.ContentLibrary.ForProject());
                kept.Write(slot + 1, save.Data);
                _ofFile[slot + 1] = (save.FileSettings, save.FileControls);
                Console.WriteLine($"SAVED GAME in slot {slot + 1} of the cartridge: {save.Data.Room} at {save.Data.EntryPoint}, {save.Data.Facts.Count} facts, {save.Data.Explored.Count} cells explored.");
                foreach (string missing in save.NotCarried)
                    Console.WriteLine("  not carried: " + missing);
            }

            kept.ChosenSlot = CartridgeSave.ChosenSlot(_file.KeptMemory) + 1;
            Begin();

            // The cartridge keeps controls and special settings with each file; the game keeps one set (#4647): the
            // file the choice begins on gives them until the movie takes one (TakeFile).
            int chosen = kept.ChosenSlot - 1;
            if (CartridgeSave.Holds(_file.KeptMemory, chosen))
                CartridgeSave.OfSlot(_file.KeptMemory, chosen, Engine.Content.ContentLibrary.ForProject()).ApplySettings(Session.Options, Session.Configuration);
            CarryAutoRun();
        }
        else
        {
            // A snapshot of a new game being set up begins the game in its loading; any other, at the title, which the start
            // plays through to the snapshot's map of where the game was saved, or to its play.
            byte[] memory = Trace.InitialMemory();
            bool newGame = MovieStart.BeginsNewGame(memory);
            if (newGame)
                game.FirstMode = MovieStart.NewGame;
            Begin();
            IReadOnlyList<string> missed = newGame ? MovieStart.FromNewGame(Session, memory, Step)
                : MovieStart.BeginsOnSaveMap(memory) ? MovieStart.FromSaveMap(Session, memory, Step)
                : MovieStart.FromSnapshot(Session, memory, Step, InputOf);
            CarryAutoRun();
            _playing = Session.Slot;
            Console.WriteLine("BEGUN from the snapshot. Not carried from it yet:");
            foreach (string missing in missed)
                Console.WriteLine("  " + missing);
        }
    }

    /// <summary>The movie's trace.</summary>
    public MovieTrace Trace { get; }

    /// <summary>The comparison of the game with the cartridge, and what of it is not decided yet.</summary>
    public MovieCheck Check { get; }

    /// <summary>The game being played: the one begun last.</summary>
    public GameSession Session => (_loop ?? throw new InvalidOperationException("The game has not been begun.")).Session;

    /// <summary>
    /// Plays the movie: each step of the enumeration plays exactly one update of the game, and says which update of the
    /// movie it was part of, whether it ended it, and, where it did, how the game then differed from the cartridge.
    /// It plays on past a difference for as long as it is enumerated.
    /// </summary>
    public IEnumerable<MovieStep> Play()
    {
        IReadOnlyList<MovieUpdate> updates = Trace.Updates;
        for (int index = 0; index < updates.Count; index++)
        {
            MovieUpdate update = updates[index];
            MovieUpdate? next = index + 1 < updates.Count ? updates[index + 1] : null;
            bool boxContinues = Session.Mode is MessageBoxMode;
            ExpectSounds(update);
            ((MovieGame)_definition).Loads.Expect(updates, index);
            ((MovieGame)_definition).MusicLoads.Expect(updates, index);
            bool choosing = Session.Mode is Menus.FileSelectMode;
            Step(InputOf(update.Buttons, update.Pressed));
            if (choosing && Session.Mode is not (Menus.FileSelectMode or Menus.TitleMode))
                TakeFile(Session.Slot);

            var differences = new List<string>();
            foreach (MovieStep within in PlayMessageBox(update, next, boxContinues, differences))
                yield return within;

            if (next is { ConsoleReset: true })
            {
                // The cartridge's record at a reset is of the console before its start-up has run: it is not
                // compared, and the game is ended and begun again on the same saves.
                Console.WriteLine($"RESET of the console before update {next.Number} (movie frame {next.SourceFrame}).");
                PutFileAway();
                End();
                Begin();
                _soundStates = null;
            }
            else if (update.ExpectedRecord is { } record)
            {
                Trace.ReadTo(record);
                differences.AddRange(Check.Differences(Session, update));
            }

            yield return new MovieStep(update, true, next is null, differences);
        }
    }

    /// <summary>Ends the game and closes the movie, the saves it was played on deleted.</summary>
    public void Dispose()
    {
        End();
        Trace.Dispose();
        Directory.Delete(_saves, recursive: true);
    }

    /// <summary>Begins the game on the movie's saves, as switching the console on does.</summary>
    private void Begin()
    {
        // The options as the game's own start makes them: the game's standard buttons, and its actions on its controls.
        Options options = Options.Load(Path.Combine(_saves, "options.json"), _definition.StandardBindings);
        _look.Apply(_definition.ConfigurationOf(options));
        if (Trace.Scheme is { } scheme)
            new Game.Settings.PlayerSettings(_definition.ConfigurationOf(options)).ControlStyle = scheme.Name;

        // A movie recorded on a mod's ROM plays with the options that change play, which the game then lets take effect, as the
        // original has them, but for what its ROM always does.
        if (_mods is not null)
            Game.Settings.SettingPreset.All.Single(preset => preset.Name == "menu_preset_original").PutOn(_definition.ConfigurationOf(options), shaped: false);
        foreach (string setting in Trace.Settings)
        {
            if (Engine.Configuration.ConfiguredSettings.At(setting) is not Engine.Configuration.SwitchSetting on)
                throw new InvalidDataException($"The trace switches on \"{setting}\", which is no setting that is on or off.");
            on.Write(_definition.ConfigurationOf(options), true);
        }
        Engine.Content.InstalledMods mods = _mods is null ? Engine.Content.InstalledMods.None : new Engine.Content.InstalledMods(_mods, _definition.IsLookOrSound);
        _controller = new MovieController();
        _loop = new GameLoop { Name = "MovieLoop" };
        _loop.Start(_definition, _controller, Engine.Content.ContentLibrary.ForProject(), mods, new SaveFile(_saves, _definition.SaveSlots), options);
        if (mods.AllSetAside.Any())
            throw new InvalidOperationException("The movie's mods are not all laid: " + string.Join("; ", mods.AllSetAside));
        _host.AddChild(_loop);
        _loop.SetPhysicsProcess(false);
        _director = _directorOf(_loop.Session);
        _loop.AddChild(_director);
        _director.SetPhysicsProcess(false);
        _begun(_loop);
    }

    /// <summary>Ends the game, as switching the console off does.</summary>
    private void End()
    {
        if (_loop is null)
            return;
        _host.RemoveChild(_loop);
        _loop.Free();
        (_loop, _director, _controller) = (null, null, null);
    }

    /// <summary>Plays one update of the game with <paramref name="input"/>, and gives the sounds' host its turn after it.</summary>
    /// <param name="input">What is held and newly pressed in the update, as the game's actions.</param>
    private void Step(GameInput input)
    {
        Session.Step(input);
        (_director ?? throw new InvalidOperationException("The game has not been begun.")).Step();
    }

    /// <summary>
    /// Makes the player's settings those of the file the movie has just taken, as the cartridge does, which keeps its own
    /// with each (the game keeps one set, #4647): a saved game's, or a new one's, the special settings off, in English, with
    /// the standard controls. What the movie then changes in the options it changes from there.
    /// </summary>
    /// <param name="slot">The slot of the file taken, counted from one.</param>
    private void TakeFile(int slot)
    {
        Options options = Session.Options;
        PutFileAway();
        _playing = slot;
        if (!Session.Saves.Has(slot))
        {
            _ofFile[slot] = (new CartridgeFileSettings(Game.Settings.CartridgeLanguage.Default, Moonwalk: false, IconCancel: false), new Dictionary<string, string>(Data.Actions.StandardControls));
        }

        if (!_ofFile.TryGetValue(slot, out (CartridgeFileSettings Settings, Dictionary<string, string> Controls) file))
            throw new InvalidOperationException($"The movie took the saved game of slot {slot}, whose settings on the cartridge are not known.");
        file.Settings.ApplyTo(Session.Configuration);
        CarryAutoRun();
        options.Controls = new Dictionary<string, string>(file.Controls);
    }

    /// <summary>
    /// Makes what the cartridge's settings gave as MOONWALK the game's AUTO RUN, and MOONWALK off, for a ROM hack that keeps its AUTO
    /// RUN in that word (<see cref="RecordedScheme.AutoRunAsMoonwalk"/>); nothing for any other movie.
    /// </summary>
    private void CarryAutoRun()
    {
        if (Trace.Scheme is not { AutoRunAsMoonwalk: true })
            return;
        var settings = new Game.Settings.PlayerSettings(Session.Configuration);
        settings.AutoRun = settings.Moonwalk;
        settings.Moonwalk = false;
    }

    /// <summary>
    /// Keeps the settings of the file being played as they are now, as the cartridge has them with it, for the movie to
    /// take it again: as it takes another file, or the console is reset, whose game begins with settings of its own.
    /// </summary>
    private void PutFileAway()
    {
        if (_playing is not { } slot)
            return;
        Options options = Session.Options;
        CartridgeFileSettings settings = CartridgeFileSettings.Of(Session.Configuration);
        if (Trace.Scheme is { AutoRunAsMoonwalk: true })
            settings = settings with { Moonwalk = new Game.Settings.PlayerSettings(Session.Configuration).AutoRun };
        _ofFile[slot] = (settings, new Dictionary<string, string>(options.Controls));
        _playing = null;
    }

    /// <summary>What the movie's buttons do in an update, by the controls the game has at that moment.</summary>
    /// <param name="held">The buttons held, by their bits in the cartridge's controller word.</param>
    /// <param name="pressed">Those of them newly pressed, by the same bits.</param>
    private GameInput InputOf(int held, int pressed)
    {
        BindRecordedScheme();
        return Session.Schemes.IntentsOf((_controller ?? throw new InvalidOperationException("The game has not been begun.")).SampleOf(held, pressed, Session.Schemes));
    }

    /// <summary>
    /// Puts each input of the movie's recorded scheme that one of the cartridge's controls of play is on the button the game's
    /// options have that control on now: the ROM hack keeps its buttons where the cartridge does, so a movie that changes them in
    /// the options plays by them. Its other inputs, the directions, are where a scheme first used has them. Nothing is done for a
    /// movie read by the game's own scheme.
    /// </summary>
    /// <exception cref="InvalidOperationException">The options have one of the cartridge's controls of play on no button.</exception>
    private void BindRecordedScheme()
    {
        if (Trace.Scheme is not { } scheme)
            return;
        Options options = Session.Options;
        if (!options.SchemeBindings.TryGetValue(scheme.Name, out Dictionary<string, List<string>>? kept))
            options.SchemeBindings[scheme.Name] = kept = [];
        for (int index = 0; index < scheme.SetupInputs.Count; index++)
        {
            string action = CartridgeSave.ActionsInOrder[index];
            string control = options.Controls.GetValueOrDefault(action)
                ?? throw new InvalidOperationException($"The options put the cartridge's \"{action}\" on no button.");
            kept[scheme.SetupInputs[index]] = [MovieController.ButtonOfControl[control]];
        }
    }

    /// <summary>
    /// Tells the game's sound program what the recording shows of the update about to be played: the states of the
    /// cartridge's sound handler as it began and as it ended, where the update and the one before it have records and
    /// the trace's layout keeps them.
    /// </summary>
    /// <param name="update">The movie's update about to be played.</param>
    private void ExpectSounds(MovieUpdate update)
    {
        CapturedSoundProgram program = ((MovieGame)_definition).Program ?? throw new InvalidOperationException("The game has not been begun.");
        int[]? before = _soundStates;
        _soundStates = null;
        if (update.ExpectedRecord is { } record && Trace.Keeps(Cartridge.SoundStates, Cartridge.SoundLibraries + 1))
        {
            Trace.ReadTo(record);
            _soundStates = [.. Enumerable.Range(0, Cartridge.SoundLibraries).Select(library => Trace.Word(Cartridge.SoundStates + library) & 0xFF)];
        }

        program.Expect(before, _soundStates);
    }

    /// <summary>
    /// Plays the frames of a message box the cartridge played inside <paramref name="update"/>, with the movie's own
    /// buttons on each, a step of the enumeration before each, and adds to <paramref name="differences"/> how the game's
    /// box differed from the cartridge's.
    /// </summary>
    /// <param name="update">The movie's update, of which the game has just played its one update.</param>
    /// <param name="next">The update after it; null for the movie's last.</param>
    /// <param name="boxContinues">Whether the game had a box open already as the update began.</param>
    /// <param name="differences">The differences of the update so far, added to as the steps are taken.</param>
    private IEnumerable<MovieStep> PlayMessageBox(MovieUpdate update, MovieUpdate? next, bool boxContinues, List<string> differences)
    {
        if (Session.Mode is not MessageBoxMode)
        {
            if (update.MessageBoxStartFrame is { } opened)
                differences.Add($"the cartridge opened a message box on movie frame {opened}; the game opened none");
            else if (update.MessageBoxEndFrame is { } closed)
                differences.Add($"the cartridge closed a message box on movie frame {closed}; the game had none open");
            yield break;
        }

        if (boxContinues && update.MessageBoxStartFrame is not null)
        {
            differences.Add("the cartridge opened a new message box while the game's was still open");
            yield break;
        }

        if (!boxContinues && update.MessageBoxStartFrame is null)
        {
            differences.Add("the game opened a message box; the cartridge opened none in this update");
            yield break;
        }

        int start = boxContinues ? update.SourceFrame : update.MessageBoxStartFrame!.Value;

        // The cartridge's box returns on its last frame; frames of the update past it are hardware lag.
        int limit = update.MessageBoxEndFrame is { } end ? end + 1 : update.EndSourceFrame;
        int frame = start + 1;
        for (; frame < limit && Session.Mode is MessageBoxMode; frame++)
        {
            // The update played before this one ends here.
            yield return new MovieStep(update, false, false, []);
            Step(InputOf(_file.ButtonsOn(frame), _file.ButtonsOn(frame) & ~_file.ButtonsOn(frame - 1)));
        }

        if (update.MessageBoxEndFrame is { } last)
        {
            if (Session.Mode is MessageBoxMode)
                differences.Add($"the cartridge's message box closed on movie frame {last}; the game's is still open after it");
            else if (frame != last + 1)
                differences.Add($"the cartridge's message box closed on movie frame {last}; the game's closed after movie frame {frame - 1}");
            yield break;
        }

        // A box that asks a question reads the controller in an update of its own, which follows.
        if (Session.Mode is not MessageBoxMode)
            differences.Add($"the cartridge's message box is open past movie frame {update.EndSourceFrame - 1}; the game's closed after movie frame {frame - 1}");
        else if (next is not { Kind: MovieUpdate.Continuation })
            differences.Add("the cartridge's message box is open past this update, and the next is not an update that goes on inside it");
    }
}

/// <summary>
/// One update of the game played for a movie (<see cref="MoviePlayback.Play"/>): part of the movie's
/// <paramref name="Update"/>, whether it <paramref name="Ends"/> that update and whether that update is the movie's
/// <paramref name="Last"/>, and, where it ends one, the <paramref name="Differences"/> of the game from the cartridge
/// after it.
/// </summary>
/// <param name="Update">The movie's update that the game's was part of; several of the game's share one inside a message box.</param>
/// <param name="Ends">Whether the movie's update is over, and so has been compared where it has a record.</param>
/// <param name="Last">Whether there is no update of the movie after it; false on every step that does not end one.</param>
/// <param name="Differences">Each difference in a line, with both values; empty where they agree, and on a step that does not end an update.</param>
public sealed record MovieStep(MovieUpdate Update, bool Ends, bool Last, IReadOnlyList<string> Differences);
