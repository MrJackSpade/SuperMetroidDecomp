using Engine.Ui;
using Engine.Configuration;
using Game.Settings;
using Engine.Core;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game;

/// <summary>
/// Super Metroid, as the engine sees it: the one thing the engine is pointed at. It names this game's actions and their
/// buttons; the player's scene and everything else that is a setting is in its resource, <c>game_definition.tres</c>.
/// </summary>
/// <remarks>
/// This is its play, which every build of it compiles. What is shown around play (where it starts, its pause, a new
/// game, a death, a mod that fails) and how its assets are made are each build's own: the game's is its title, its
/// menus and its screens, and its asset makers (SuperMetroid.FrontEnd.cs).
/// </remarks>
[Tool]
[GlobalClass]
public partial class SuperMetroid : GameDefinition
{
    /// <summary>The width and height of one screen of a room, in pixels.</summary>
    public const int RoomScreen = 256;

    /// <summary>The file of a mod's folder that says what scene shows it, which changes nothing of play.</summary>
    internal const string PreviewFile = "preview.json";

    /// <summary>The definition, with this game's intents.</summary>
    public SuperMetroid()
    {
        Actions = [.. Data.Actions.All.Select(action => action.Name)];
        // The world is always somewhat dark: a tenth of what light was left (0.38) taken again.
        WorldDark = 0.658f;
        // A lit room is dark slightly, so that what gives off light still stands out a little in it (the owner's,
        // 2026-12-02, #4274); a little darker again, so it stands out a little more (the owner's, 2026-12-03, #4408),
        // and darker again on seeing that: "still too bright".
        LitRoomDark = 0.45f;
        // An item glows faintly as the red Waver does (#4336), which the owner found "the perfect balance of visible
        // and subtle" (2026-12-03, #4395), as items glow (#4403).
        ItemGlow = 0.35f;
        // An enemy, what it launches and a creature glow 30% less than an item (the owner's, 2026-12-03, #4395: "dim
        // the general enemy emission by 30%"), and 30% less again (the owner's, 2026-12-04, #4466: "lower the emit by
        // 30%"), and 20% less again, the glows set for particular parts as they are (the owner's, 2026-12-05, #4559:
        // "lower the global enemy brightness by another 20%. Only the global emit though, not the specifically
        // targeted areas with their own emit").
        EnemyGlow = LaunchedGlow = CreatureGlow = ItemGlow * 0.7f * 0.7f * 0.8f;
        // It rains out of doors half the time, decided again each quarter of an hour (the owner's, #4331).
        WeatherSpellMinutes = 15;
        ChanceOfRain = 0.5f;
        // The cartridge's tiles do not say what is rock: a wall Samus walks through is drawn as the wall beside it.
        RockToldBy = Engine.World.RockTold.ByPictures;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Engine.World.Decision> Decisions => Data.Decisions.All;

    /// <inheritdoc/>
    public override IReadOnlyDictionary<Engine.World.Decision, bool> OwnAnswers => Compatibility.CartridgeHandling.Answers;

    /// <inheritdoc/>
    public override IReadOnlyList<Engine.World.Moment> Moments => Data.StoryMoments.All;

    /// <inheritdoc/>
    public override IReadOnlyList<Engine.World.PlacedKind> PlacedKinds => Rooms.RoomKinds.All;

    /// <inheritdoc/>
    public override IReadOnlySet<string> ItemScenes => Rooms.RoomKinds.ItemScenes;

    /// <inheritdoc/>
    public override IReadOnlySet<string> BarrierScenes => Rooms.RoomKinds.BarrierScenes;

    /// <summary>A room is built from its file and then has laid in it what the things the file places lay beside themselves (<see cref="Rooms.RoomLaying"/>).</summary>
    /// <param name="path">The room's file, by its path in the assets tree.</param>
    /// <param name="content">The library its file and all it names are read from.</param>
    public override Engine.World.Room CreateRoom(string path, Engine.Content.ContentLibrary content) =>
        Rooms.RoomLaying.LayIn(base.CreateRoom(path, content), content);

    /// <summary>What the world's index takes of a room is what its file gives, and what the things the file places lay beside themselves.</summary>
    /// <param name="path">The room's file, by its path in the assets tree.</param>
    /// <param name="content">The library its file is read from.</param>
    public override Engine.World.RoomOutline OutlineOf(string path, Engine.Content.ContentLibrary content) =>
        Rooms.RoomLaying.Outlined(base.OutlineOf(path, content), content, this);

    /// <inheritdoc/>
    public override void TakeUpMods(GameSession session) => Made<Settings.ShownSettings>(session).TakeUpMods(session);

    /// <inheritdoc/>
    public override Dictionary<string, List<string>> StandardBindings => Data.Actions.StandardBindings;

    /// <inheritdoc/>
    public override IReadOnlySet<Engine.Input.GameAction> Commands => Data.Commands.All;

    /// <summary>
    /// The pause is not asked for while a power bomb's blast is under way, as on the cartridge. On Ceres the cartridge
    /// gives no pause; the game gives one there too, but where play is held to the cartridge's (TAS SYNC, #4459).
    /// </summary>
    /// <param name="session">The session being played, whose sounds know of the blast.</param>
    /// <param name="room">The room in play, whose area is asked.</param>
    public override bool PauseMayBeAsked(GameSession session, Engine.World.Room room) =>
        (room.Place.Area != Data.Areas.Ceres || !Settings.CartridgePlay.Holds(session)) && !Compatibility.CartridgeSounds.Of(session).PowerBombExploding;

    /// <summary>The game's words are in the language set (<see cref="Settings.PlayerSettings.Language"/>).</summary>
    /// <param name="configuration">The player's configuration, which holds the language chosen.</param>
    public override string Language(IConfiguration configuration) => new Settings.PlayerSettings(configuration).LanguageNow;

    /// <inheritdoc/>
    public override (string Key, string Value)? SettingNow(string key, string value) => Settings.SettingNames.Now(key, value);

    /// <inheritdoc/>
    public override string FromEarlierVersion(PlayerFile file, string text) => file switch
    {
        PlayerFile.Save => Saves.EarlierVersions.Save(text),
        PlayerFile.RecordingLine => Saves.EarlierVersions.RoomsRenamed(text),
        _ => throw new ArgumentOutOfRangeException(nameof(file), file, "is no file of the player's the game reads."),
    };

    /// <summary>
    /// A language's words are laid out on the cartridge's screens as those of the cartridge's language it is built on
    /// (<see cref="Game.Settings.CartridgeLanguage.Of(GameText)"/>), English's or Japanese's.
    /// </summary>
    /// <param name="words">The words of the language to be laid out, a mod's or the cartridge's own.</param>
    public override string LayoutLanguage(GameText words) => Game.Settings.CartridgeLanguage.Of(words);

    /// <summary>Play goes by the display unless it is held to the cartridge's (TAS SYNC, a movie, a demo, the opening).</summary>
    /// <param name="session">The session asked whether its play is held to the cartridge's.</param>
    public override bool PlaysByDisplay(GameSession session) => !Settings.CartridgePlay.Holds(session);

    /// <inheritdoc/>
    public override Engine.Collision.MoveOptions EnemyMoves => Compatibility.CartridgeMoves.Enemy;

    /// <inheritdoc/>
    public override Engine.Collision.MoveOptions EnemyMovesAcross => Compatibility.CartridgeMoves.EnemyAcross;

    /// <summary>A player's own music may be an MSU-1 track, as the packs made for the cartridge are.</summary>
    public override IReadOnlyList<Engine.Content.PlayersTrackForm> PlayersTrackForms => [MusicPacks.Msu1Track.Form];

    /// <summary>Started by RecompLauncher, the game keeps all of the player's files in the folder it names (#4669, #4971).</summary>
    public override string? PlayerFilesFolder => RecompLauncher.DataFolder;

    /// <summary>How the game's assets are made from the ROM the player supplies, which each build gives as its own.</summary>
    internal partial AssetsMaker AssetsMaker { get; }

    /// <summary>The game's assets are files on the disk, made on the player's machine: the engine reads them there (<see cref="DiskAssets"/>).</summary>
    public override Engine.Content.IAssetResolver Assets() => DiskAssets.OfProject();

    /// <summary>Started as RecompLauncher's setup step, the game makes its assets without a window and ends (#4672).</summary>
    /// <param name="arguments">The arguments the game was started with, which ask for the step or do not.</param>
    /// <param name="settings">The player's settings, which say what language the step's words are in (#4834).</param>
    public override int? StepInPlaceOfPlay(IReadOnlyList<string> arguments, IConfiguration settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (!AssetsPreparation.IsAsked(arguments))
            return null;
        var assets = new InstalledAssets(AssetsMaker, DiskAssets.InstalledFolder);
        return AssetsPreparation.Run(assets, assets.Maker.Words(settings), arguments, Console.Out, Console.Error);
    }

    /// <summary>
    /// An exported game with no assets installed, or another version's, has them made before anything of it is shown
    /// (<see cref="AssetsSetup"/>). Assets read from a folder the command line names are read as they are: nothing is
    /// made into it. A game run from the editor reads the assets it is run among.
    /// </summary>
    /// <param name="settings">The player's settings, which say what language the setup's words are in (#4834).</param>
    /// <param name="then">Goes on with the start once the assets are there.</param>
    public override Node? SetupBeforePlay(IConfiguration settings, Action then)
    {
#if TOOLS
        return null;
#else
        var assets = new InstalledAssets(AssetsMaker, DiskAssets.InstalledFolder);
        if (DiskAssets.IsFolderAsked || !assets.IsNeeded)
            return null;
        return AssetsSetup.Of(assets, assets.Maker.Words(settings), then);
#endif
    }

    /// <summary>The small rules of play are the cartridge's (<see cref="Compatibility.CartridgeRules"/>).</summary>
    public override PlayRules PlayRules => Compatibility.CartridgeRules.Rules;

    /// <summary>Things are in view by the cartridge's square from the camera's corner, and all play goes by besides (<see cref="Compatibility.EnemyView"/>).</summary>
    public override PixelRect ThingsView(GameSession session) => Compatibility.EnemyView.Of(session);

    /// <summary>
    /// The music and the sound effects play as loud as the player's settings have them; a piece of music heard as a
    /// sound effect (<see cref="Data.Music.HeardAsSounds"/>) plays as loud as the sound effects.
    /// </summary>
    /// <param name="session">The session heard: its player's volumes, and the piece of music it plays now.</param>
    public override (float Music, float Sounds) Volumes(GameSession session)
    {
        var settings = new Engine.Settings.StandardSettings(session.Configuration);
        float sounds = settings.SoundShare;
        return (Data.Music.HeardAsSounds.Contains(session.Sounds.Music) ? sounds : settings.MusicShare, sounds);
    }

    /// <summary>
    /// A mod's file is only look or sound (#4860) where it is a picture, a sound or a piece of music (the game's Ogg, or a
    /// player's MSU-1 or WAV track), a sound's list of layers, a piece of music's notes, an instrument they are played on, a language's words, a RetroArch filter's file, Samus's
    /// colours, which a sprite set gives, the list of the pictures' names, or the scene it is shown by; or a control scheme's, its code among them
    /// (<see cref="Engine.Input.ScriptedScheme"/>); or a look's, its code among them (<see cref="Engine.Looks.LookFile"/>). Every
    /// other data file may change play.
    /// </summary>
    /// <param name="path">The file's path in the mod, laid out as the assets tree is.</param>
    public override bool IsLookOrSound(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        // How the game is asked is the player's, whatever game they go on with (#5088): TAS SYNC sets the scheme aside itself.
        if (path.StartsWith(Engine.Input.ControlScheme.Folder + "/", StringComparison.Ordinal))
            return true;

        // A look sees play and cannot touch it, its code among it, which is run apart and offered nothing of play (#5311).
        if (path.StartsWith(Engine.Looks.LookFile.Folder + "/", StringComparison.Ordinal))
            return true;

        // Code may do anything code can, wherever it lies.
        if (path.EndsWith(Engine.Content.ContentLibrary.CodeEnding, StringComparison.OrdinalIgnoreCase))
            return false;
        string[] endings = [".png", ".ogg", ".ttf", ".otf", MusicPacks.Msu1Track.Ending, Engine.Content.ContentLibrary.WavEnding, Engine.Content.ContentLibrary.SoundLayersEnding,
            Engine.Content.ContentLibrary.MusicNotesEnding];
        return endings.Any(ending => path.EndsWith(ending, StringComparison.OrdinalIgnoreCase))
            || path.StartsWith(LanguagesFolder + "/", StringComparison.Ordinal)
            || path.StartsWith(Engine.Content.ContentLibrary.InstrumentFolder + "/", StringComparison.Ordinal)
            || path.StartsWith(Engine.Filters.FilterPresets.Folder + "/", StringComparison.Ordinal)
            || path == Sprites.SamusSpriteImport.ColoursFile
            // The scene the mod is shown by where the player looks through their mods, and nowhere else.
            || path == PreviewFile
            // The pictures' names, which say which stored picture shows each and at what size (#4860).
            || path == Engine.Content.PictureNames.File;
    }

    /// <inheritdoc/>
    public override int ScreenSize => RoomScreen;

    /// <summary>The display's conditions a look may ask of (<see cref="Data.DisplayConditions"/>), as the player's GRAPHICS have it now.</summary>
    /// <param name="session">The session shown: its player's display settings, its light and its HUD's style.</param>
    /// <param name="condition">The condition's name, one of <see cref="Data.DisplayConditions"/>; any other throws.</param>
    public override bool DisplayShows(GameSession session, string condition)
    {
        ArgumentNullException.ThrowIfNull(session);
        return condition switch
        {
            Data.DisplayConditions.ReducedMotion => new Settings.PlayerSettings(session.Configuration).ReducedMotion,
            Data.DisplayConditions.Flashing => new Settings.PlayerSettings(session.Configuration).Flashing,
            Data.DisplayConditions.HudClassic => Made<HudStyles>(session).Chosen(session) == HudStyles.Classic,
            Data.DisplayConditions.HudFloating => Made<HudStyles>(session).Chosen(session) == HudStyles.Floating,
            _ => base.DisplayShows(session, condition),
        };
    }

    /// <summary>Play is held to the game's own while it is held to the cartridge's (<see cref="Settings.CartridgePlay"/>): TAS SYNC, a movie, or a recording played.</summary>
    /// <param name="session">The session whose play is asked of.</param>
    public override bool HoldsPlayToItsOwn(GameSession session) => Settings.CartridgePlay.Holds(session);

    /// <summary>
    /// The window is as the player's ASPECT RATIO, RESOLUTION and FULL SCREEN have it (#4446); filling the screen, it is
    /// as large as the screen it is on, in the shape ASPECT RATIO names (<see cref="Settings.WindowShape.FullScreenSize"/>).
    /// </summary>
    /// <param name="session">The session whose player's display settings are asked.</param>
    /// <returns>The size asked for, in the display's pixels, and whether the game fills the screen.</returns>
    public override (Vector2I Size, bool FullScreen) DisplayWindow(GameSession session)
    {
        bool full = new Engine.Settings.StandardSettings(session.Configuration).FullScreen;
        var shape = new Settings.WindowShape(session.Configuration);
        return (full ? shape.FullScreenSize(DisplayServer.ScreenGetSize(DisplayServer.WindowGetCurrentScreen()))
            : shape.WindowSize, full);
    }

    /// <summary>The picture is shown through the RetroArch preset the player's settings name, if any (#4288).</summary>
    /// <param name="session">The session shown, whose settings name the preset and whose service keeps the filter made of it.</param>
    public override PictureFilter? FiltersPicture(GameSession session) => Made<Settings.ShownSettings>(session).Filter(session);

    /// <summary>A RetroArch preset whose filter was drawing the picture is not drawn on this device again (#4934).</summary>
    /// <param name="session">The session that was being drawn as the graphics card was lost.</param>
    public override void ContextLost(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        Made<Settings.ShownSettings>(session).ContextLost();
    }

    /// <summary>An item is announced as its type has it, or as NO ITEM FANFARE has it where that is allowed.</summary>
    /// <param name="session">The session the item is collected in, whose player's setting is asked.</param>
    /// <param name="type">The type of the item collected, which gives the announcement of its own.</param>
    public override Engine.World.Objects.ItemAnnouncement AnnouncesItem(GameSession session, Engine.World.Objects.ItemType type) =>
        Settings.NoItemFanfare.Announces(session, type);

    /// <summary>The game's own controls are CLASSIC, the cartridge's.</summary>
    public override Engine.Input.ControlScheme FirstScheme(GameSession session) => Made<Schemes.SamusSchemes>(session).Classic(session);

    /// <summary>Play goes by the player's STYLE (<see cref="Schemes.SamusSchemes.Play"/>).</summary>
    public override Engine.Input.ControlScheme SchemeOfPlay(GameSession session) => Made<Schemes.SamusSchemes>(session).Play(session);

    /// <inheritdoc/>
    public override Engine.Input.ControlScheme MenuScheme => Schemes.PlayInputs.Menus;

    /// <summary>The schemes are given Samus as she stands in the room she is in (<see cref="Samus.SituationOf"/>), and nothing of her while she is in none.</summary>
    /// <param name="session">The session played, with its room, its player and whether play is held to the cartridge's.</param>
    public override Engine.Input.SchemeSituation SituationOf(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.RoomInPlay is not null && session.Player is Samus samus ? samus.SituationOf(Settings.CartridgePlay.Holds(session)) : Engine.Input.SchemeSituation.None;
    }

    /// <summary>A message box cuts off the sounds playing as it opens, as on the cartridge, but under NO ITEM FANFARE.</summary>
    /// <param name="session">The session the message is shown in, whose player's setting is asked.</param>
    public override bool MessagesCutSoundsOff(GameSession session) => Settings.NoItemFanfare.MessagesCutSoundsOff(session);

    /// <summary>The item messages are written out, the manual's description of each item under its name (<see cref="Menus.ItemMessages"/>).</summary>
    /// <param name="session">The session the message is shown in, whose words it is written with.</param>
    /// <param name="message">The message's name.</param>
    /// <param name="lettering">How the lines of a message box are laid out, and in which fonts.</param>
    /// <returns>The words laid out, or null for a message that is shown as its picture.</returns>
    public override Engine.Ui.WrittenMessage? WritesMessage(GameSession session, string message, Engine.Ui.MessageLettering lettering) =>
        Menus.ItemMessages.Write(session, message, lettering);

    /// <summary>
    /// With MODERN BANNERS the item messages and the stations' notices are on the band (<see cref="VisorBand"/>), under the
    /// HUD, curved and with its corners dark as a mod's style of the HUD has it.
    /// </summary>
    /// <param name="session">The session the message is shown in: its settings, its words and its HUD.</param>
    /// <param name="message">The message's name.</param>
    /// <param name="asks">Whether the message is a question, answered yes or no.</param>
    /// <param name="style">The style of the box it would otherwise be shown in, whose lettering and height on the screen the band takes.</param>
    /// <returns>The band, or null for a message shown in the engine's own box.</returns>
    public override Engine.Ui.ShownMessage? ShowsMessage(GameSession session, string message, bool asks, Engine.Ui.MessageBoxStyle style)
    {
        ArgumentNullException.ThrowIfNull(style);
        if (!new Settings.PlayerSettings(session.Configuration).ModernBanners)
            return null;
        BandMessage? shown = Menus.ItemMessages.ForBand(session, message, style.Lettering, VisorBand.DataOf(session.Content)) ?? Menus.StationMessages.ForBand(session, message, asks);
        if (shown is null)
            return null;
        Engine.Values.LookHudData? look = Made<HudStyles>(session).LookOf(session);
        return new VisorBand(session, shown, style.Lettering.TextFont, style.CentreY, session.HudOfPlay?.StripHeight ?? 0, curved: look?.CurvesBanners == true, darkens: look?.DarkensBanners != false);
    }

    /// <summary>A station says that its work is done but where the look of a mod's style does (<see cref="Menus.StationMessages.HudTells"/>).</summary>
    /// <param name="session">The session the station stands in, whose HUD's style is asked.</param>
    /// <param name="message">The name of the message the station would show.</param>
    public override bool ShowsDoneMessage(GameSession session, string message) => !Menus.StationMessages.HudTells(session, Made<HudStyles>(session), message);

    /// <summary>
    /// Its save stations ease their saves as FAST SAVES, NO SAVE PROMPT and NO SAVE PAUSE say, and ask again after a no
    /// once Samus steps out and back in, unless play is held to the cartridge's, whose station asks nothing more until
    /// its room is entered again.
    /// </summary>
    /// <param name="session">The session saved, whose player's settings are asked.</param>
    /// <returns>Every ease that is on now, together.</returns>
    public override Engine.World.Objects.SaveEase SaveEaseOf(GameSession session)
    {
        Engine.World.Objects.SaveEase ease = Engine.World.Objects.SaveEase.None;
        var settings = new Settings.PlayerSettings(session.Configuration);
        if (Settings.CartridgePlay.Allows(session, settings.FastSaves))
            ease |= Engine.World.Objects.SaveEase.Fast;
        if (Settings.CartridgePlay.Allows(session, settings.NoSavePrompt))
            ease |= Engine.World.Objects.SaveEase.NoPrompt;
        if (Settings.CartridgePlay.Allows(session, settings.NoSavePause))
            ease |= Engine.World.Objects.SaveEase.NoPause;
        if (Settings.CartridgePlay.Holds(session))
            ease |= Engine.World.Objects.SaveEase.NoHoldsForVisit;
        return ease;
    }

    /// <summary>
    /// This game adds the escape countdown, the random number the cartridge drew every frame, the elevator's journey,
    /// the count of steps the cartridge's gradual fades share, the count Ceres's falling ceiling goes by, the pace of a
    /// stride the cartridge never wrote, the explored maps the cartridge keeps for its scroll checks, and the tester's
    /// assists, the looks shown as the player's settings have them, and the control schemes there are to choose from;
    /// and those of what is shown around play (<see cref="AddServicesAroundPlay"/>).
    /// </summary>
    public override void AddServices(SessionServices services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.Add(new Escape());
        services.Add(new Compatibility.FrameRandom(_random ?? throw new InvalidOperationException("The session's services were asked for before its random numbers.")));
        AddServicesAroundPlay(services);
        services.Add(new ElevatorJourney());
        services.Add(new SpacetimeTravel());
        services.Add(new Compatibility.EscapeAndDrainCount());
        services.Add(new Compatibility.EnemySlotLeftovers());
        services.Add(new Compatibility.SharedFadeCount());
        services.Add(new Rooms.Ceres.CeresDebrisCount());
        services.Add(new Compatibility.LeftoverStridePace());
        services.Add(new Compatibility.KeptExploredMaps());
        services.Add(CreateAssists());
        services.Add(new Settings.ShownSettings(Engine.Filters.UndrawablePresets.OfPlayer()));
        services.Add(new Schemes.SamusSchemes());
        services.Add(new Settings.HudStyles());
    }

    /// <summary>Adds the services of what the build shows around play, which each build gives as its own.</summary>
    /// <param name="services">The session's services.</param>
    private partial void AddServicesAroundPlay(SessionServices services);

    /// <summary>
    /// The service of a kind this game added to <paramref name="session"/>, for the game's own answers about a session,
    /// which is made for no one session and so is handed none: everything else is handed what it takes
    /// (<see cref="ITakes{TService}"/>).
    /// </summary>
    /// <typeparam name="TService">The service's class.</typeparam>
    /// <param name="session">The session asked about.</param>
    private static TService Made<TService>(GameSession session)
        where TService : class, ISessionService
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Services.All.OfType<TService>().Single();
    }

    /// <summary>Makes the tester's assists for a session: with the settings the tester last kept.</summary>
    protected virtual Assists.TesterAssists CreateAssists() => new();

    /// <summary>The sequence of random numbers made for the session, which the service that draws each update's number also stirs.</summary>
    private Compatibility.CartridgeRandom? _random;

    /// <summary>This game's outcomes follow the cartridge's own sequence of random numbers.</summary>
    public override IRandomSequence CreateRandomSequence() => _random = new Compatibility.CartridgeRandom();

    /// <summary>An enemy stays frozen only while the ice beam is switched on: switched off, it thaws on its next turn.</summary>
    /// <param name="session">The session the enemy is in, whose player's beams are asked.</param>
    /// <param name="status">The status's name; every one but frozen lasts.</param>
    public override bool StatusLasts(GameSession session, string status) =>
        status != Engine.Actors.Enemy.Frozen || session.Player.Inventory.Can(Data.Abilities.IceShots);

    /// <summary>Sounds and music wait their turn as the cartridge's do, the sound program answering by its own clock.</summary>
    /// <param name="content">The game's assets, whose data says which sets of music there are and how the sounds are heard over them.</param>
    public override ISoundFlow CreateSoundFlow(Engine.Content.ContentLibrary content) =>
        new CartridgeSounds(content, new SoundProgramClock(CartridgeSounds.Libraries), MusicLoadedAtOnce.Instance);

    /// <summary>
    /// Every way out of this game's rooms is a door, an elevator's and a fall through sand among them, and is passed
    /// through as the cartridge passes Samus through it.
    /// </summary>
    /// <param name="playing">The play the door is entered in, which the passage takes over from.</param>
    /// <param name="exit">The way out Samus entered.</param>
    /// <exception cref="InvalidOperationException">The way out is not a door.</exception>
    public override GameMode CreateRoomTransition(PlayingMode playing, Engine.World.RoomExit exit) =>
        exit is Door door
            ? new DoorTransitionMode(playing, door, RoomLoadPace)
            : throw new InvalidOperationException($"The way out \"{exit.Name}\" is not a door, and this game passes between its rooms only through doors.");

    /// <summary>The pace a door's passage loads its room at: the game's own, at once.</summary>
    protected virtual Compatibility.IRoomLoadPace RoomLoadPace => Compatibility.RoomLoadedAtOnce.Instance;

    /// <summary>The room's scroll cells are the cartridge's fifty, which outlive each room.</summary>
    /// <param name="session">The session the cells last as long as.</param>
    public override Engine.World.IScrollCells CreateScrollCells(GameSession session) => new Compatibility.KeptScrollCells(Made<Compatibility.KeptExploredMaps>(session));

    /// <summary>The cartridge's death explosion in the first of the enemies' places never becomes a pickup, though its drop is rolled.</summary>
    public override bool RemainsLeaveDrop(Engine.World.Room room, Engine.Actors.Remains remains) =>
        Compatibility.CartridgeEnemySlots.Of(room).PlaceOf(remains) is not 0;

    /// <summary>Each room says how it is shown on a display larger than the cartridge's screen (<see cref="Rooms.Display.WideDisplayRules"/>).</summary>
    public override Engine.World.IShownRules? ShownRulesOf(Engine.World.Room room) => new Rooms.Display.WideDisplayRules(room);

    /// <summary>What a room's enemies launch and leave is kept in the cartridge's numbered places (<see cref="Compatibility.CartridgeEnemySlots"/>).</summary>
    public override Engine.World.LaunchedThings LaunchedIn(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new Compatibility.CartridgeEnemySlots(MostLaunched, Made<Compatibility.EnemySlotLeftovers>(session));
    }

    /// <summary>A game's difficulty is set aside while play is held to the cartridge's (<see cref="Settings.CartridgePlay"/>).</summary>
    public override Difficulty? DifficultyOf(GameSession session) =>
        Settings.CartridgePlay.Holds(session) ? null : base.DifficultyOf(session);

    /// <summary>Samus's speed is read against its limits as the cartridge reads it.</summary>
    public override Engine.Actors.ISpeedReadings CreateSpeedReadings() => new Compatibility.CartridgeSpeedReadings();

    /// <summary>Samus's body is read for the blocks she is in as the cartridge reads it.</summary>
    public override Engine.Actors.IBodyReadings CreateBodyReadings() => new Compatibility.CartridgeBodyReadings();

    /// <summary>
    /// Samus's moves are tried as the cartridge tries them: only where each would end, so that she keeps her part of
    /// a pixel beside what she has not yet run into, rests at the far end of her pixel on the ground and against a
    /// wall to her right, passes what a fast move steps over, and is put on a slope's surface under her middle. The
    /// blocks under a move up or down are tried from her left on the clock's even updates and from her right on its
    /// odd ones, as the cartridge's scans alternate. What enemies she passes through is
    /// hers to say (<see cref="Samus.PassesThrough"/>).
    /// </summary>
    /// <param name="session">The session played, whose clock says which side the blocks are tried from.</param>
    /// <param name="plain">The engine's own moves of a player's body, whose treatment of slopes is kept.</param>
    public override Engine.Collision.MoveOptions BodyMoves(GameSession session, Engine.Collision.MoveOptions plain) =>
        plain with
        {
            Tries = Engine.Collision.WayTried.WhereItEnds,
            TriesFromRight = session.Clock.Updates % 2 != 0,
            PassesSolid = static (solid, downward) => solid.CollisionOwner is Engine.Actors.Enemy enemy && enemy.Room.Player is Samus samus && samus.PassesThrough(enemy, downward),
        };
}
