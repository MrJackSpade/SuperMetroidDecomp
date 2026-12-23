using Engine.Core;

namespace Game.Compatibility;

/// <summary>
/// One of the cartridge's three libraries of sounds, as the game deals with it: the sounds asked for that wait their
/// turn, oldest first, and the exchange by which one at a time is handed to the sound program. A sound is let in
/// while fewer wait than its priority bears. On each turn a library that is ready asks the program for its oldest
/// waiting sound; it asks again every turn until the program reports that sound back; it then holds for two turns
/// and withdraws what it asked on the second; and it withdraws again every turn until the program reports nothing,
/// when it is ready and asks for the next on that same turn.
/// </summary>
internal sealed class SoundLibraryQueue
{
    /// <summary>The most sounds that can wait.</summary>
    public const int Most = 15;

    /// <summary>The turns a sound the program reported back is held before it is withdrawn, the withdrawal on the last.</summary>
    private const int HoldTurns = 2;

    /// <summary>Where the exchange with the sound program stands.</summary>
    private enum Phase
    {
        /// <summary>Nothing is asked: the next sound waiting may be.</summary>
        Ready,

        /// <summary>A sound is asked for, until the program reports it back.</summary>
        AwaitingSound,

        /// <summary>The program has reported it, and it is held for its turns.</summary>
        Holding,

        /// <summary>It is withdrawn, until the program reports nothing.</summary>
        AwaitingWithdrawal,
    }

    /// <summary>The sounds waiting, oldest first; the one asked of the program is no longer among them.</summary>
    private readonly List<string> _waiting = [];

    /// <summary>Where the exchange stands.</summary>
    private Phase _phase = Phase.Ready;

    /// <summary>What the program is to report back before a sound is held; null for nothing, once a change of music has dropped it.</summary>
    private string? _awaited;

    /// <summary>How many more turns the sound reported back is held.</summary>
    private int _hold;

    /// <summary>How many sounds wait.</summary>
    public int Waiting => _waiting.Count;

    /// <summary>
    /// Takes a sound that is asked for. It is let in while fewer wait than its priority bears; one let in joins those
    /// waiting unless the game is turning sounds away, and counts as let in all the same.
    /// </summary>
    /// <param name="sound">The sound's name.</param>
    /// <param name="priority">How many may already wait for it to be let in.</param>
    /// <param name="turnedAway">Whether the game is turning sounds away.</param>
    /// <returns>Whether it was let in, and how many waited before it.</returns>
    public SoundAdmission Admit(string sound, SoundPriority priority, bool turnedAway)
    {
        var admission = new SoundAdmission(_waiting.Count < Bears(priority), _waiting.Count);
        if (admission.Admitted && !turnedAway)
            _waiting.Add(sound);
        return admission;
    }

    /// <summary>
    /// Plays one turn against what the program reports back for this library. True when the turn asks something of
    /// the program: <paramref name="asked"/>, or the withdrawal of what was asked when it is nothing.
    /// </summary>
    /// <param name="reported">The sound the program reports back for this library; null for nothing.</param>
    /// <param name="asked">The sound asked of the program; null for a withdrawal, and where nothing is asked.</param>
    public bool TakeTurn(string? reported, out string? asked)
    {
        asked = null;
        switch (_phase)
        {
            case Phase.Ready:
                return AskNext(out asked);

            case Phase.AwaitingSound:
                if (reported != _awaited)
                {
                    asked = _awaited;
                    return true;
                }

                _phase = Phase.Holding;
                _hold = HoldTurns;
                return false;

            case Phase.Holding:
                if (--_hold > 0)
                    return false;
                _phase = Phase.AwaitingWithdrawal;
                _awaited = null;
                return true;

            case Phase.AwaitingWithdrawal:
                if (reported is not null)
                    return true;
                _phase = Phase.Ready;
                return AskNext(out asked);

            default:
                throw new InvalidOperationException($"Undefined phase {_phase} of a library's exchange with the sound program.");
        }
    }

    /// <summary>Puts the library back as at power-on: nothing waiting, and ready to ask.</summary>
    public void Reset()
    {
        _waiting.Clear();
        (_phase, _awaited, _hold) = (Phase.Ready, null, 0);
    }

    /// <summary>
    /// Forgets the sound the exchange awaits, where it stands, as a change of music does: a library awaiting its
    /// sound then waits for the program to report nothing.
    /// </summary>
    public void DropAwaited() => _awaited = null;

    /// <summary>Takes the oldest sound waiting and asks for it.</summary>
    /// <param name="asked">The sound; null where none waits.</param>
    /// <returns>Whether one was waiting.</returns>
    private bool AskNext(out string? asked)
    {
        asked = null;
        if (_waiting.Count == 0)
            return false;
        asked = _waiting[0];
        _waiting.RemoveAt(0);
        _awaited = asked;
        _phase = Phase.AwaitingSound;
        return true;
    }

    /// <summary>How many sounds may wait before one of <paramref name="priority"/> is turned away.</summary>
    /// <param name="priority">The priority the sound is asked for with.</param>
    private static int Bears(SoundPriority priority) => priority switch
    {
        SoundPriority.WhenIdle => 1,
        SoundPriority.Low => 3,
        SoundPriority.Normal => 6,
        SoundPriority.High => 9,
        SoundPriority.Essential => Most,
        _ => throw new InvalidOperationException($"Undefined priority {priority} of a sound."),
    };
}
