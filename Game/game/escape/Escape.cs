using Engine.Core;
using Engine.Shared;
using Game.Cinematics;

namespace Game;

/// <summary>
/// The escape countdown: the engine's countdown over play (<see cref="PlayCountdown"/>) as the cartridge runs it, and
/// what this game's has besides: how long each escape gives, its harder shaking, Samus's leaving of Ceres and of the
/// planet, and the time up that takes play over when none is left.
/// </summary>
public sealed class Escape() : PlayCountdown(Cartridge), ITakes<Assists.TesterAssists>
{
    /// <summary>How long Samus has to leave Ceres station, in hundredths of a second.</summary>
    public const int CeresTime = 1 * 60 * 100;

    /// <summary>How long Samus has to leave the planet, in hundredths of a second.</summary>
    public const int ZebesTime = 3 * 60 * 100;

    /// <summary>
    /// What a game whose world was laid out anew on a map (the randomizer's MAP) records as it begins, kept with its save:
    /// how long Samus has to leave the planet there, in hundredths of a second, the time of the shortest way from Mother
    /// Brain to the ship on its map, as Map Rando times it (the Randomizer mod's escape timings, <see cref="LaidEscape.Time"/>).
    /// </summary>
    /// <param name="hundredths">The time, in hundredths of a second, which the fact ends with.</param>
    public static string ZebesTimeFact(int hundredths) => $"{ZebesTimeFactBegins}{hundredths.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

    /// <summary>How each world's escape time fact begins (<see cref="ZebesTimeFact"/>).</summary>
    private const string ZebesTimeFactBegins = "zebes escape time: ";

    /// <summary>
    /// How long Samus has to leave the planet in <paramref name="session"/>'s game, in hundredths of a second: as its
    /// layout's escape gives it (<see cref="LaidEscape"/>, #5242), or as a game saved before that
    /// records it, or the game's own.
    /// </summary>
    /// <param name="session">The game being played, whose layout is asked first and then what it has recorded.</param>
    /// <exception cref="InvalidDataException">The game records a time that is not a whole number.</exception>
    public static int ZebesTimeOf(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (LaidEscape.Of(session.Layout)?.Time is { } laid)
            return laid;
        string? fact = session.Progress.Facts.FirstOrDefault(fact => fact.StartsWith(ZebesTimeFactBegins, StringComparison.Ordinal));
        if (fact is null)
            return ZebesTime;
        return int.TryParse(fact[ZebesTimeFactBegins.Length..], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int hundredths)
            ? hundredths : throw new InvalidDataException($"The game records an escape time it cannot read: \"{fact}\".");
    }

    /// <summary>
    /// The escape <paramref name="session"/>'s layout gives its game, once it is under way (<see cref="Data.StoryEvents.EscapeStarted"/>);
    /// none before, and none for a game whose escape is the game's own.
    /// </summary>
    public static LaidEscape? LaidUnderWay(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return LaidEscape.Of(session.Layout) is { } escape && session.Progress.Has(Data.StoryEvents.EscapeStarted) ? escape : null;
    }

    /// <summary>Records, as the escape begins, what the layout's escape says is so from then on.</summary>
    /// <param name="session">The game being played, in whose progress it is recorded; nothing is where no escape of a layout's is under way.</param>
    public static void BeginLaid(GameSession session)
    {
        if (LaidUnderWay(session) is not { } escape)
            return;
        foreach (string fact in escape.RecordsAsItBegins)
            session.Progress.Record(fact);
    }

    /// <summary>Where its readout is while it waits in the middle of the screen, and where it settles, in screen pixels.</summary>
    public const int CentreX = 128, CentreY = 128, SettledX = 220, SettledY = 48;

    /// <summary>
    /// How many hundredths of a second each update of a run of 128 takes off: the game's sixty updates a second, as
    /// nearly as whole hundredths allow.
    /// </summary>
    private static readonly int[] Cadence =
    [
        1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 2, 1, 2, 2,
        1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2,
        1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 2, 1, 2, 2,
        1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2,
        1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 2, 1, 2, 2,
        1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2,
        1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 2, 1, 2, 2,
        1, 2, 2, 1, 2, 2, 1, 2, 2, 1, 2, 2, 2, 1, 2, 2,
    ];

    /// <summary>The countdown as the cartridge runs it.</summary>
    private static readonly CountdownRun Cartridge = new(
        (CentreX, CentreY), (SettledX, SettledY), InitialDelay, CentreCounting, Pixels.FromNumber(7 / 8.0), Pixels.FromNumber(193 / 256.0), Cadence);

    /// <summary>How many updates it waits before it counts, and then counts in the middle before it moves.</summary>
    private const int InitialDelay = 16, CentreCounting = 80;

    /// <summary>How many parts the white-out that follows time running out whitens the screen in.</summary>
    public const int WhiteOutParts = 9;

    /// <summary>
    /// How many updates are left of a harder spell of the escape's shaking. It is the escape's and no room's: a spell
    /// goes on through a door into the next of the escape's rooms that shakes harder by turns, standing still through
    /// any room between that does not, unless a room starts its shaking afresh.
    /// </summary>
    public int HarderShakeLeft { get; private set; }

    /// <summary>Begins a spell of the harder shaking.</summary>
    /// <param name="updates">How many updates it lasts.</param>
    public void BeginHarderShake(int updates) => HarderShakeLeft = updates;

    /// <summary>Ends the spell of the harder shaking.</summary>
    public void EndHarderShake() => HarderShakeLeft = 0;

    /// <summary>Counts an update of the spell of the harder shaking. Returns whether that was its last.</summary>
    /// <returns>True as the spell runs out.</returns>
    public bool CountHarderShake() => --HarderShakeLeft == 0;

    /// <summary>
    /// The room play goes on in after her departure from Ceres, and the entry she comes in by, from when the station's
    /// elevator has her until the departure takes over; null otherwise.
    /// </summary>
    private (string Room, string EntryPoint)? _leavingFor;

    /// <summary>Whether Samus has left Zebes and the ending has yet to take over.</summary>
    private bool _leftZebes;

    /// <summary>Whether the time up is asked for: it takes over once the update is done, and the asking ends then.</summary>
    private bool _timeUpDue;

    /// <summary>How many steps of the white-out that follows time running out have been taken, the first of which changes nothing.</summary>
    private int _whiteOutSteps;

    /// <summary>How many of its <see cref="WhiteOutParts"/> parts time running out has whitened the screen by.</summary>
    public int Whitened => Math.Clamp(_whiteOutSteps - 1, 0, WhiteOutParts);

    /// <inheritdoc/>
    protected override void OnBegun() => (_timeUpDue, _whiteOutSteps) = (false, 0);

    /// <summary>Samus has left Zebes: the countdown stops, and after this update the ending follows.</summary>
    public void LeaveZebes() => _leftZebes = true;

    /// <summary>
    /// The elevator of Ceres has Samus: after this update her departure begins, at whose end the station is seen
    /// blowing up behind her, before play goes on in <paramref name="room"/>, entered at <paramref name="entryPoint"/>.
    /// </summary>
    /// <param name="room">The room she lands in, by the name rooms are loaded by; never empty.</param>
    /// <param name="entryPoint">The entry of that room she comes in by, by its name.</param>
    public void Depart(string room, string entryPoint)
    {
        ArgumentException.ThrowIfNullOrEmpty(room);
        _leavingFor = (room, entryPoint);
    }

    /// <summary>Stopped, as when the escape is over, no time up is asked for.</summary>
    protected override void OnStopped() => _timeUpDue = false;

    /// <inheritdoc/>
    protected override void OnExpired() => _timeUpDue = true;

    /// <summary>The session's tester's assists, handed as the session is made.</summary>
    private Assists.TesterAssists _assists = null!;

    /// <inheritdoc/>
    void ITakes<Assists.TesterAssists>.Take(Assists.TesterAssists service) => _assists = service;

    /// <summary>The tester's assists hold the countdown from running out (<see cref="Assists.TesterAssists.CountdownHeldAt"/>).</summary>
    /// <inheritdoc/>
    protected override int? HeldAt(GameSession session) =>
        _assists.Now(session).CountdownHolds ? Assists.TesterAssists.CountdownHeldAt : null;

    /// <inheritdoc/>
    public override void BeginAgain()
    {
        base.BeginAgain();
        _leavingFor = null;
        _leftZebes = false;
        (_timeUpDue, _whiteOutSteps) = (false, 0);
        HarderShakeLeft = 0;
    }

    /// <inheritdoc/>
    public override void Step(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        // Time up is asked for on the update the countdown runs out. Once the planet's escape is on it is asked for
        // again on every update of play that finds the countdown run out, so a time up that a door or a refill from
        // her reserves took play from comes back; on Ceres it does not.
        _timeUpDue = IsExpired && session.Progress.Has(Data.StoryEvents.EscapeStarted);

        // Only an update Samus plays in her own hands is one of the countdown's: held for a refill from her reserves,
        // dying, riding an elevator, putting on a suit or aboard her ship, it neither waits, moves nor counts.
        base.Step(session);
    }

    /// <inheritdoc/>
    public override bool WantsToTakeOver => _timeUpDue || _leftZebes || _leavingFor is not null;

    /// <inheritdoc/>
    public override GameMode? TakesOver(PlayingMode playing)
    {
        // Time up comes before her leaving either place, as on the cartridge. The countdown stays run out, and shown,
        // until the time up has gone black and stops it.
        if (_timeUpDue)
        {
            _timeUpDue = false;
            return new TimeUpMode(playing);
        }

        if (_leftZebes)
        {
            // What the ending tells of her is taken down now, while she is still here to be asked.
            _leftZebes = false;
            Stop();
            return Ending.Of(playing.Room.Session);
        }

        // The countdown still stands, and shows, beneath the departure, which stops it once the screen is black.
        if (_leavingFor is { } landing)
        {
            _leavingFor = null;
            return new CeresDeparture(playing) { LandingRoom = landing.Room, LandingEntry = landing.EntryPoint };
        }

        return null;
    }

    /// <summary>
    /// Takes one step of the white-out that follows time running out, and returns whether the screen was white
    /// already, when no step is taken and the white-out is over. Its first step leaves the screen as it was and each
    /// of the next <see cref="WhiteOutParts"/> whitens it by a part. Whatever takes play from the time up leaves
    /// the white-out where it stood. When it is over is by <paramref name="count"/>, the count every fade shares.
    /// </summary>
    /// <param name="count">The session's shared count of fades, a step of which is taken with each of the white-out's.</param>
    public bool StepWhiteOut(Compatibility.SharedFadeCount count)
    {
        ArgumentNullException.ThrowIfNull(count);
        if (count.TakeStep(WhiteOutParts))
        {
            _whiteOutSteps = WhiteOutParts + 1;
            return true;
        }

        _whiteOutSteps++;
        return false;
    }
}
