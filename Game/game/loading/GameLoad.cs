using Engine.Content;
using Engine.Core;
using Game.Compatibility;
using Game.Menus;

namespace Game.Loading;

/// <summary>
/// The update a game is loaded on, as the cartridge spends one in black: the update's random number is drawn, then
/// the game is set up and play is made, its room with it. Play does not begin at once: what is made is laid under
/// an <see cref="Arrival"/>, which holds the black and then brings play up.
/// </summary>
public partial class GameLoad : SetUpMode, Engine.Core.ITakes<KeptExploredMaps>, Engine.Core.ITakes<Assists.TesterAssists>, Engine.Core.ITakes<Game.Settings.HudStyles>, Engine.Core.ITakes<Achievements.AchievementTracker>
{
    /// <summary>The session's explored maps the cartridge keeps, handed as this is made.</summary>
    private KeptExploredMaps _keptMaps = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<KeptExploredMaps>.Take(KeptExploredMaps service) => _keptMaps = service;

    /// <summary>The session's tester's assists, handed as this is made.</summary>
    private Assists.TesterAssists _assists = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Assists.TesterAssists>.Take(Assists.TesterAssists service) => _assists = service;

    /// <summary>The session's styles of the HUD, handed as this is made.</summary>
    private Game.Settings.HudStyles _hudStyles = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Game.Settings.HudStyles>.Take(Game.Settings.HudStyles service) => _hudStyles = service;

    /// <summary>The session's achievements, told of each game loaded or begun, handed as this is made.</summary>
    private Achievements.AchievementTracker _achievements = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Achievements.AchievementTracker>.Take(Achievements.AchievementTracker service) => _achievements = service;

    /// <summary>A load that sets the game up as <paramref name="makes"/> does.</summary>
    /// <param name="makes">Called on the load's update, after its random number is drawn, with the session set up; it gives the mode that follows.</param>
    private GameLoad(Func<GameLoad, GameSession, GameMode> makes) => _makes = makes;

    /// <summary>Sets the game up, given the load itself for what it was handed.</summary>
    private readonly Func<GameLoad, GameSession, GameMode> _makes;

    /// <inheritdoc/>
    protected override GameMode SetUp(GameSession session) => _makes(this, session);

    /// <summary>
    /// The game in the session's save slot. <paramref name="appears"/> says Samus appears where she saved, as when
    /// the game is taken up from its map: she faces out of the screen while her suit comes to its colours
    /// (<see cref="AppearingState"/>), her fanfare plays, and the room's music behind it. A game saved at the
    /// arrival on Ceres does not. A game saved as she left Ceres is taken up with Ceres blowing up behind her, and
    /// she lands from there as she did then. With nothing in the slot a new game begins as this game's new games do.
    /// </summary>
    /// <param name="appears">True where the save map has shown where she saved; false for a game taken up at once.</param>
    public static GameLoad OfSlot(bool appears) => new((load, session) => Loaded(load, session, appears));

    /// <summary>Loads the game in the session's save slot and gives what follows it, as <see cref="OfSlot"/> says.</summary>
    /// <param name="load">The load, for what it was handed.</param>
    /// <param name="session">The game, which is set up from the slot; with nothing in it a new game begins.</param>
    /// <param name="appears">Whether Samus appears where she saved.</param>
    /// <param name="arrives">Makes what brings the play it is given up; null for the cartridge's arrival, out of black.</param>
    private static GameMode Loaded(GameLoad load, GameSession session, bool appears, Func<PlayingMode, Arrival>? arrives = null)
    {
        if (session.LoadSlot() is not { } save)
            return session.Definition.CreateModeForNewGame(session);
        SwitchOnUnswitchable(session);

        // Loading the game sets the copies of the explored map the cartridge keeps from it; the live map stays.
        load._keptMaps.LoadFile(session, save);

        // The tester's assists act on the game just loaded before any room is made from it.
        load._assists.AfterLoad(session);
        load._achievements.Loaded(session);

        // Nothing of Ceres is set up for the game saved as Ceres was left.
        if (SavedLeavingCeres(session))
            return new Cinematics.CeresDestruction { LandingRoom = save.Room, LandingEntry = save.EntryPoint };
        CartridgeSounds.Of(session).SavedGameAppears = appears;
        var playing = new PlayingMode(save.Room, save.EntryPoint);
        return arrives is null ? new Arrival(playing, Arrival.OrdinaryWaits, samusAppears: appears) : arrives(playing);
    }

    /// <summary>
    /// What Samus owns that the equipment page has no switch for is on, as its pickup left it: a reset on 1.2.3 or 1.2.4
    /// switched the Grapple Beam and X-ray Scope off with no way back on, and a game saved after it is mended as it is
    /// loaded (#4702).
    /// </summary>
    /// <param name="session">The game just loaded, whose player's inventory is mended.</param>
    private static void SwitchOnUnswitchable(GameSession session)
    {
        Engine.Actors.Inventory inventory = session.Player.Inventory;
        foreach (string equipment in inventory.Owned.Except(PauseFile.SwitchedEquipment(session.Content)).ToList())
            inventory.Switch(equipment, true);
    }

    /// <summary>What a new game just saved where the save map marks shows before it is loaded, which each build gives.</summary>
    /// <param name="load">The load, for what it was handed.</param>
    /// <param name="session">The game, whose save slot has just been written.</param>
    private static partial GameMode SavedGameMap(GameLoad load, GameSession session);

    /// <summary>
    /// Whether the game in <paramref name="session"/>'s save slot is the one the cartridge saved by itself as Ceres
    /// was left: it is saved for the place she lands.
    /// </summary>
    /// <param name="session">The game, whose save slot is looked in; an empty one is not that game.</param>
    public static bool SavedLeavingCeres(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Saves.Has(session.Slot) && session.Saves.Read(session.Slot).EntryPoint == Data.Gunship.LandingEntryPoint;
    }

    /// <summary>
    /// The area the game in <paramref name="session"/>'s save slot is kept in by the cartridge: that of the room it
    /// resumes in, but Ceres for the game saved as Ceres was left, which the cartridge keeps at Ceres's elevator.
    /// </summary>
    /// <param name="session">The game, whose save slot must hold something; the area is the one the saved world's own layout has the room in.</param>
    public static string SavedArea(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (SavedLeavingCeres(session))
            return Data.Areas.Ceres;
        SaveData save = session.Saves.Read(session.Slot);
        return save.LayoutIn(session.WorldIndex).PlaceOf(save.Room).Area;
    }

    /// <summary>The data file of where a new game begins.</summary>
    public const string NewGameFile = "menus/new_game.json";

    /// <summary>Where a new game begins, as <paramref name="content"/> has it.</summary>
    /// <param name="content">The game's content <see cref="NewGameFile"/> is read from, any mods laid over it.</param>
    /// <exception cref="ContentException">It begins in what is no room's file, or by no way in.</exception>
    public static NewGameData NewGame(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        NewGameData begins = content.Data<NewGameData>(NewGameFile);
        if (!content.Has(begins.Room))
            throw new ContentException(NewGameFile, $"begins a new game in \"{begins.Room}\", which is no room's file.");
        if (begins.EntryPoint.Length == 0)
            throw new ContentException(NewGameFile, "names no entry point a new game begins at.");
        return begins;
    }

    /// <summary>
    /// How a new game with <paramref name="facts"/> recorded, in the world as its rooms give it, begins once its difficulty
    /// is chosen: with the opening, which leads to <see cref="OfNewGame"/>, or with that at once where its data has no
    /// opening (<see cref="NewGameData.Opening"/>).
    /// </summary>
    /// <param name="session">The game, whose content says whether a new game has an opening.</param>
    /// <param name="facts">What is so from its start, by the facts' names: its difficulty where that is Hard.</param>
    public static GameMode OfNewGameBegun(GameSession session, IReadOnlyList<string> facts)
    {
        ArgumentNullException.ThrowIfNull(session);
        return NewGame(session.Content).Opening ? new Cinematics.Intro(facts) : OfNewGame(facts);
    }

    /// <summary>
    /// A new game, where its data has it begin (<see cref="NewGame"/>), in the world as its rooms give it. Whatever came
    /// before did with Samus is forgotten: she is as she starts. It begins with <paramref name="facts"/> recorded: its
    /// difficulty, chosen for it before its opening (#3038). It is saved to the session's slot as she arrives, so that it
    /// is taken up again there with its facts; or, where its data says so (<see cref="NewGameData.SavedFirst"/>), before
    /// anything of it is played, and the map of where it was saved is shown, which takes it up from the slot as any game
    /// saved there is, as START GAME saves the game it sends to the Landing Site's load station (the cartridge's own path
    /// for its debug mode, <c>$82:EEF6</c>).
    /// </summary>
    /// <param name="facts">What is so from its start, by the facts' names, copied as the load is made.</param>
    public static GameLoad OfNewGame(IReadOnlyList<string> facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        string[] recorded = [.. facts];
        return new((load, session) =>
        {
            NewGameData begins = NewGame(session.Content);
            BeginNewGame(load, session, recorded, session.WorldIndex.Authored);
            // After the opening the live map is as it was left, as on the cartridge; without it, it is loaded from its
            // area's, as at the landing on Zebes.
            if (!begins.Opening)
                load._keptMaps.LoadLive(session.Layout.PlaceOf(begins.Room).Area);
            if (!begins.SavedFirst)
                return ArrivalAt(session, begins.Room, begins.EntryPoint);
            if (!SaveMapFile.Marks(session.Content, begins.EntryPoint))
                throw new ContentException(NewGameFile, $"saves a new game first at \"{begins.EntryPoint}\", which the save map does not mark.");
            session.Progress.Record(SaveData.SavedAtFact(begins.EntryPoint));
            session.Saves.Write(session.Slot, SaveData.Capture(session, begins.Room, begins.EntryPoint));
            return SavedGameMap(load, session);
        });
    }

    /// <summary>
    /// A new game as a mod's way to play begins one (#4979): in <paramref name="room"/> at <paramref name="entryPoint"/> of the
    /// world laid out as <paramref name="layout"/> says (#5242), or as authored where it is null, <paramref name="facts"/>
    /// recorded and what <paramref name="gives"/> gives in her hands, saved there as it is made.
    /// </summary>
    /// <param name="room">The file of the room it begins in.</param>
    /// <param name="entryPoint">The way into that room she arrives by.</param>
    /// <param name="facts">What is so from its start, by the facts' names, copied as the load is made.</param>
    /// <param name="gives">Called with her inventory as a new game has it, to add what she begins with.</param>
    /// <param name="layout">Where the rooms lie and what their doors lead to; null for the world as authored.</param>
    public static GameLoad OfNewGameIn(string room, string entryPoint, IReadOnlyList<string> facts, Action<Engine.Actors.Inventory> gives, Engine.World.WorldLayout? layout = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(room);
        ArgumentException.ThrowIfNullOrEmpty(entryPoint);
        ArgumentNullException.ThrowIfNull(gives);
        string[] recorded = [.. facts];
        return new((load, session) =>
        {
            BeginNewGame(load, session, recorded, layout ?? session.WorldIndex.Authored);
            load._keptMaps.LoadLive(session.Layout.PlaceOf(room).Area);
            gives(session.Player.Inventory);
            return ArrivalAt(session, room, entryPoint);
        });
    }

    /// <summary>
    /// The arrival of a game just begun in <paramref name="room"/> at <paramref name="entryPoint"/>, saved there as she
    /// arrives. Where the save map marks the place, the game remembers being saved at it, as one saved there in play does.
    /// </summary>
    /// <param name="session">The game just begun, whose progress records the place.</param>
    /// <param name="room">The file of the room she arrives in, and resumes in.</param>
    /// <param name="entryPoint">The way into it she arrives by, and resumes at.</param>
    private static Arrival ArrivalAt(GameSession session, string room, string entryPoint)
    {
        if (SaveMapFile.Marks(session.Content, entryPoint))
            session.Progress.Record(SaveData.SavedAtFact(entryPoint));
        return new Arrival(new PlayingMode(room, entryPoint), Arrival.OrdinaryWaits, savesAt: (room, entryPoint));
    }

    /// <summary>Forgets whatever came before and begins a new game with <paramref name="facts"/>, its world laid out
    /// as <paramref name="layout"/> says.</summary>
    /// <param name="load">The load, for what it was handed.</param>
    /// <param name="session">The game, set back to its beginning, then given the tester's assists.</param>
    /// <param name="facts">What is recorded as so before anything of it is played.</param>
    /// <param name="layout">Where the rooms lie and what their doors lead to.</param>
    private static void BeginNewGame(GameLoad load, GameSession session, IEnumerable<string> facts, Engine.World.WorldLayout layout)
    {
        session.BeginAgain();
        session.UseLayout(layout);
        foreach (string fact in facts)
            session.Progress.Record(fact);
        load._assists.AfterNewGame(session);
        load._achievements.NewGame(session);
    }

    /// <summary>
    /// The Spacetime Beam's warp (<see cref="SpacetimeTravel"/>): play going on in <paramref name="room"/>, Samus as she
    /// is, put at the place <paramref name="findsPlace"/> finds in the room as it is set up, facing as she faced.
    /// Nothing of the game is saved.
    /// </summary>
    /// <param name="room">The file of the room she is taken to.</param>
    /// <param name="findsPlace">Given that room once built, says where in it she is put, in its pixels.</param>
    public static GameLoad OfSpacetimeWarp(string room, Func<Engine.World.Room, Engine.Shared.PixelPosition> findsPlace)
    {
        ArgumentException.ThrowIfNullOrEmpty(room);
        ArgumentNullException.ThrowIfNull(findsPlace);
        return new((load, session) =>
        {
            var entry = new Engine.World.RoomEntry("", Engine.Shared.PixelVelocity.Zero, session.Player.Facing) { AtFoundBy = findsPlace };
            return new Arrival(new PlayingMode(room, entry), Arrival.OrdinaryWaits);
        });
    }

    /// <summary>
    /// The Spacetime Beam's reset (<see cref="SpacetimeTravel"/>): the world begins again as a new game's does, but
    /// Samus carries over all she carries, her equipment and every amount of it, with the equipment the pause screen
    /// switches switched off (#4689), and comes down Ceres's elevator as at the game's beginning. What she carried over
    /// is hers to use and not the new world's doing: what the world does once she has something (Zebes waking, the eye by
    /// the Morph Ball watching her) waits for her to collect it again, and collecting it adds nothing to
    /// what she carried. Unlike a new game's arrival, this one is not saved: the file stays as it was until she
    /// saves again at a save location, so that quitting before then loses nothing of it.
    /// </summary>
    public static GameLoad OfSpacetimeReset() => new((load, session) =>
    {
        var carried = new Engine.Actors.Inventory();
        carried.TakeAllOf(session.Player.Inventory);
        session.BeginAgain();
        Engine.Actors.Inventory inventory = session.Player.Inventory;
        inventory.CarryOver(carried);
        // She keeps all she carries with what the equipment page switches switched off (#4689, #4719): she fires the
        // plain beam and wears nothing, and the Spacetime Beam, whose beams are switched off with the rest, is off on the
        // debug page. Everything else stays as it was.
        foreach (string equipment in PauseFile.SwitchedEquipment(session.Content).Where(inventory.Owns))
            inventory.Switch(equipment, false);
        NewGameData begins = NewGame(session.Content);
        return new Arrival(new PlayingMode(begins.Room, begins.EntryPoint), Arrival.OrdinaryWaits);
    });

    /// <summary>
    /// Play going on in <paramref name="room"/>, entered at <paramref name="entryPoint"/>, with the game as it
    /// stands and Samus made anew: the landing on Zebes after Ceres, whose black lasts longer than any other load's.
    /// </summary>
    /// <param name="room">The file of the room she lands in, whose area's explored map becomes the live one.</param>
    /// <param name="entryPoint">The way into it she arrives by.</param>
    public static GameLoad OfLanding(string room, string entryPoint)
    {
        ArgumentException.ThrowIfNullOrEmpty(room);
        return new((load, session) =>
        {
            // She is made anew for the landing, as the cartridge's is: only what she carries comes with her, with her
            // energy full, and whatever else Ceres left her (her speeds, a charge held, the safety of a hurt, what
            // she had selected) is gone. That starts the view's measure of her last move across again too.
            session.RenewPlayer();
            session.Player.Inventory.Fill(Engine.Actors.Inventory.Energy);

            // Landing moves the game to the landing's area, whose copy of the explored map the live map is loaded from.
            load._keptMaps.LoadLive(session.Layout.PlaceOf(room).Area);
            return new Arrival(new PlayingMode(room, entryPoint), Arrival.LandingWaits);
        });
    }
}
