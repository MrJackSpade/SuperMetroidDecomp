using Engine.Core;
using Engine.World;
using Godot;

namespace Game.Achievements;

/// <summary>
/// What earns the achievements RecompLauncher keeps for the game (#5971): a service of the session that, once each update of
/// play, reads what the game and Samus have come to, and fires each achievement's event to the launcher as its rule first
/// holds (<see cref="LauncherChannel"/>). It only reads: it changes nothing of play, and draws no random number.
/// </summary>
/// <remarks>
/// <para>
/// Most rules are read from the game's state: what Samus carries, what is recorded in progress, where she is, the escape's
/// countdown. What only happens for a moment is read as it happens, on the updates it does: her moves, a boss's fight, an
/// enemy's death (<see cref="StepMoves"/>, <see cref="StepFights"/>, <see cref="StepDeaths"/>). She tells it what she fires and
/// what her blows and her shinespark's echoes strike (<see cref="ISamusFollower"/>); what a few enemies keep of themselves it
/// asks them after the update, by what they are (<see cref="Enemies.IFliesIntoRage"/>, <see cref="Enemies.IDiesOfCurrent"/>,
/// <see cref="Enemies.IClings"/>, <see cref="Enemies.IGrowsToFight"/>). The loading of a game tells it of a game loaded or begun,
/// and the ending of a game finished. None of them knows what is made of it.
/// </para>
/// <para>
/// A game just loaded is read once as it is: what it already holds is sent as had before (<c>earlier</c>), which the
/// launcher keeps and never counts as Ranked, and <c>save_loaded</c> is sent first. What only happens in play is never read
/// from a save.
/// </para>
/// <para>
/// Nothing is fired in a demo, in play held to the cartridge's own (TAS SYNC, a recorded movie), in a recording played again,
/// or in a world laid out anew; and the launcher is told that no unlock counts as Ranked once the tester's assists, a debug
/// setting or a mod that changes play are seen, or in the diagnostic (<see cref="_casualBecause"/>).
/// </para>
/// </remarks>
/// <param name="casualBecause">Why no unlock of this build counts as Ranked, as the diagnostic's says; null for the game's own.</param>
public sealed partial class AchievementTracker(string? casualBecause) : ISessionService, ISamusFollower,
    ITakes<Assists.TesterAssists>, ITakes<Escape>
{
    /// <summary>Why no unlock of this build counts as Ranked; null where that is not so of the build.</summary>
    private readonly string? _casualBecause = casualBecause;

    /// <summary>The events fired in this session, each fired once.</summary>
    private readonly HashSet<string> _fired = [];

    /// <summary>The tester's assists, handed as this is made.</summary>
    private Assists.TesterAssists _assists = null!;

    /// <summary>The escape's countdown, handed as this is made.</summary>
    private Escape _escape = null!;

    /// <summary>Whether the launcher has been told that no unlock of this run counts as Ranked.</summary>
    private bool _madeCasual;

    /// <summary>Whether the next reading is of a game as it was loaded or begun, whose rules already holding were had before.</summary>
    private bool _readsAsLoaded = true;

    /// <summary>Whether the last update read was one whose play counts, for what Samus tells between updates.</summary>
    private bool _counts;

    /// <summary>The Samus followed.</summary>
    private Samus? _samus;

    /// <summary>What is kept of the game in the session's slot beyond its save (<see cref="AchievementRecord"/>); null until first asked.</summary>
    private AchievementRecord? _record;

    /// <summary>The world's places and rooms the rules count, worked out from the world once; null until first asked.</summary>
    private AchievementWorld? _world;

    /// <inheritdoc/>
    void ITakes<Assists.TesterAssists>.Take(Assists.TesterAssists service) => _assists = service;

    /// <inheritdoc/>
    void ITakes<Escape>.Take(Escape service) => _escape = service;

    /// <summary>Reads the update just played, where its play counts and there is a launcher to tell.</summary>
    /// <param name="session">The session whose play it is.</param>
    public void Step(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _counts = Counts(session);
        if (!_counts)
            return;
        LauncherChannel.Program.Start(RecompLauncher.Session, ProjectSettings.GetSetting(Engine.Content.NuGetVersion.VersionSetting, "").AsString());
        if (!LauncherChannel.Program.IsStarted)
        {
            _counts = false;
            return;
        }

        LauncherChannel.Program.CountUpdate();
        MakeCasualWhereSeen(session);
        if (session.Player is not Samus samus || session.RoomInPlay is not { } room)
            return;
        Follow(samus);
        bool asLoaded = _readsAsLoaded;
        _readsAsLoaded = false;
        var view = new AchievementView(session, samus, RecordOf(session), _world ??= AchievementWorld.Of(session));
        StepRules(view, asLoaded);
        StepDefeats(view, asLoaded);
        StepMoves(view, asLoaded);
        StepFights(view, room);
        StepDeaths(view, room);
    }

    /// <summary>
    /// A game has been loaded into <paramref name="session"/>: the launcher is told so, and the game is next read as it was
    /// loaded. Called by the loading of a game, as the load is done.
    /// </summary>
    /// <param name="session">The session the game was loaded into.</param>
    public void Loaded(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        ReadAfresh();
        if (Counts(session) && LauncherChannel.Program.IsStarted)
            LauncherChannel.Program.SaveLoaded();
    }

    /// <summary>
    /// A new game has begun in <paramref name="session"/>: what was kept of the slot's game beyond its save is forgotten.
    /// Called by the loading of a game, as the new game is begun.
    /// </summary>
    /// <param name="session">The session the game was begun in.</param>
    public void NewGame(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        ReadAfresh();
        if (Counts(session))
            RecordOf(session).Forget();
    }

    /// <summary>
    /// <paramref name="session"/>'s game has been finished: what its ending holds is read. Called by the ending as it begins.
    /// </summary>
    /// <param name="session">The session whose game is over.</param>
    /// <param name="fromZebes">Whether Samus escaped the planet, and not ended the game aboard Ceres.</param>
    public void Finished(GameSession session, bool fromZebes)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (!Counts(session) || !LauncherChannel.Program.IsStarted || session.Player is not Samus samus)
            return;
        FinishedWith(new AchievementView(session, samus, RecordOf(session), _world ??= AchievementWorld.Of(session)), fromZebes);
    }

    /// <summary>
    /// Whether <paramref name="session"/>'s play counts: not a demo, not held to the cartridge's own, not a recording played
    /// again, and in the world as authored.
    /// </summary>
    /// <param name="session">The session asked.</param>
    private static bool Counts(GameSession session) =>
        session.ModeOver<DemoMode>() is null
        && !session.Definition.HoldsPlayToItsOwn(session)
        && !session.Online.PlaysRecording
        && session.Layout.IsAuthored;

    /// <summary>Tells the launcher, once, that no unlock counts as Ranked, when this build or what it now sees says so.</summary>
    /// <param name="session">The session whose play it is.</param>
    private void MakeCasualWhereSeen(GameSession session)
    {
        if (_madeCasual)
            return;
        string? reason = _casualBecause
            ?? (AssistsAreOn(_assists.Now(session)) ? "assists"
                : DebugIsOn(session) ? "debug"
                : ModsChangePlay(session) ? "mods" : null);
        if (reason is null)
            return;
        LauncherChannel.Program.Casual(reason);
        _madeCasual = true;
    }

    /// <summary>Whether any of the tester's assists is on.</summary>
    /// <param name="settings">The assists in force.</param>
    private static bool AssistsAreOn(Assists.AssistSettings settings) =>
        settings.Invincible || settings.AmmoNeverRunsOut || settings.GrantsAllEquipment || settings.TourianOpen
        || settings.ResetsBossesOnLoad || settings.CountdownHolds || settings.MapReveal != Engine.Ui.MapReveal.AsPlayed;

    /// <summary>Whether a debug setting is on that changes what the game comes to: an ending time of the player's, or a glitch beam.</summary>
    /// <param name="session">The session whose settings and player are asked.</param>
    private static bool DebugIsOn(GameSession session) =>
        new Settings.PlayerSettings(session.Configuration).EndingTime is not null
        || Assists.GlitchBeams.All.Any(glitch => Assists.GlitchBeams.IsOn(session.Player.Inventory, glitch.Beams));

    /// <summary>Whether a mod is played with that changes play: files of its own that do, or an option on that does.</summary>
    /// <param name="session">The session whose mods are asked.</param>
    private static bool ModsChangePlay(GameSession session) =>
        session.Mods.All.Any(mod => session.Mods.IsPlayedWith(mod)
            && (mod.OwnFilesChangePlay || mod.Options.Any(option => option.On && option.ChangesPlay)));

    /// <summary>Goes by <paramref name="samus"/>, a new one as in a game begun or loaded, from now on.</summary>
    /// <param name="samus">The Samus in play.</param>
    private void Follow(Samus samus)
    {
        if (ReferenceEquals(samus, _samus))
            return;
        _samus = samus;
        samus.Followers.Add(this);
    }

    /// <summary>Has the next reading be of the game as it now is, its slot's record read again, and drops whatever was under way in play.</summary>
    private void ReadAfresh()
    {
        _readsAsLoaded = true;
        _record = null;
        _world = null;
        ForgetMoves();
        ForgetFight();
        ForgetDeaths();
    }

    /// <summary>What is kept of the game in <paramref name="session"/>'s slot beyond its save, read as first asked.</summary>
    /// <param name="session">The session whose slot it is.</param>
    private AchievementRecord RecordOf(GameSession session) => _record ??= AchievementRecord.Of(session.Slot);

    /// <summary>Fires <paramref name="name"/>'s event to the launcher, once.</summary>
    /// <param name="name">The event's name on the list (<see cref="AchievementEvents"/>).</param>
    /// <param name="earlier">Whether the game already held it, as loaded.</param>
    private void Fire(string name, bool earlier = false)
    {
        if (_fired.Add(name))
            LauncherChannel.Program.Event(name, earlier);
    }
}
