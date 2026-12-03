using Engine.Core;
using Engine.Tests;
using Game.Compatibility;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// The cartridge's exchange of its sounds with the sound program, which a door's passage waits on: Classic's
/// processing verifications (#422), each against the original CPU's records its capture keeps. The probes queued
/// sounds 1 to 3 at the lowest priority that admits three (the cartridge's "Max3" queueing) and answered each library's
/// port with what the game had written to it, <c>lag</c> updates and one later; the game's library queues
/// (<see cref="SoundLibraryQueue"/>) are played with the same answers.
/// </summary>
public sealed class DoorSoundChecks
{
    /// <summary>
    /// The three libraries together, 0 to 3 sounds queued in each (the 64 combinations), the ring begun at 0 or 14,
    /// and each library answered after a lag of 0, 1 or 2 updates, rising or falling with the library: on each of 32
    /// updates, how many sounds wait in each library, what each writes to its port (a sound, nothing asked, or no write)
    /// and whether any sound waits at all, the door's question, match the original CPU's: Classic's combined sound
    /// queues (#422, <c>door-sound-422.zip</c>, entry <c>combined-sound-422.csv</c>, all 24,576 rows). Where the ring
    /// begins is the cartridge's bookkeeping; the count waiting is what it keeps.
    /// </summary>
    [Check]
    public void SoundQueuesTakeTurnsAsOnTheCartridge()
    {
        string[] lines = Lines("door-sound-422.zip", "combined-sound-422.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int countsColumn, int startColumn, int reverseColumn, int frameColumn, int libraryColumn, int readColumn, int writeColumn, int portColumn, int queuedColumn) =
            (Column("counts"), Column("start"), Column("reverse"), Column("frame"), Column("library"), Column("read"), Column("write"), Column("port"), Column("queued"));
        var failures = new List<string>();
        int cases = 0;
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(fields => (Counts: int.Parse(fields[countsColumn]), Start: fields[startColumn], Reverse: fields[reverseColumn] == "1")))
        {
            cases++;
            var queues = new SoundLibraryQueue[3];
            var answers = new Answers[3];
            for (int library = 0; library < 3; library++)
            {
                queues[library] = Queued((group.Key.Counts >> (library * 2)) & 3);
                answers[library] = new Answers(group.Key.Reverse ? 2 - library : library);
            }

            var rows = group.ToLookup(fields => int.Parse(fields[frameColumn]));
            for (int frame = 0; frame < 32; frame++)
            {
                string[] ports = new string[3];
                for (int library = 0; library < 3; library++)
                    ports[library] = answers[library].Turn(queues[library], frame);
                bool queued = queues.Any(queue => queue.Waiting > 0);
                foreach (string[] fields in rows[frame])
                {
                    int library = int.Parse(fields[libraryColumn]);
                    int waiting = (int.Parse(fields[writeColumn]) - int.Parse(fields[readColumn])) & 15;
                    string expected = $"{waiting},{fields[portColumn]},{fields[queuedColumn]}";
                    string actual = $"{queues[library].Waiting},{ports[library]},{(queued ? 1 : 0)}";
                    if (actual != expected && failures.Count < 10)
                        failures.Add($"counts {group.Key.Counts} start {group.Key.Start} reverse {group.Key.Reverse} update {frame} library {library}: waiting,port,queued expected {expected}, got {actual}");
                }
            }
        }

        Expect.Equal(256, cases);
        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>
    /// A door's passage waiting for the sounds to run out: one library at a time, 0 to 3 sounds queued and answered
    /// after a lag of 0, 1 or 2 updates. The door asks whether any sound waits on its turn, before the update's sound
    /// turns (<see cref="Engine.Core.SoundRequests.HasQueuedSounds"/>, read by the passage's wait): it goes on on the
    /// first update that finds none, an empty queue on its first, one sound on its second whatever its answer, and what
    /// each update writes to the port matches the original CPU's: Classic's door wait hand-off (#422, entry
    /// <c>door-wait-handoff-422.csv</c>, all 36 cases). Samus is held where she is meanwhile, as the capture keeps her.
    /// </summary>
    [Check]
    public void DoorsWaitForTheSoundsAsOnTheCartridge()
    {
        string[] lines = Lines("door-sound-422.zip", "door-wait-handoff-422.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int libraryColumn, int countColumn, int lagColumn, int frameColumn, int phaseColumn, int portColumn) =
            (Column("library"), Column("count"), Column("lag"), Column("frame"), Column("phase"), Column("port"));
        var failures = new List<string>();
        int cases = 0;
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(fields => (Library: fields[libraryColumn], Count: int.Parse(fields[countColumn]), Lag: int.Parse(fields[lagColumn]))))
        {
            cases++;
            SoundLibraryQueue queue = Queued(group.Key.Count);
            var answers = new Answers(group.Key.Lag);
            foreach (string[] fields in group.OrderBy(fields => int.Parse(fields[frameColumn])))
            {
                int frame = int.Parse(fields[frameColumn]);
                bool goesOn = queue.Waiting == 0;
                string port = answers.Turn(queue, frame);
                string expected = $"{(fields[phaseColumn] == "E29E" ? "waits" : "goes on")},{fields[portColumn]}";
                string actual = $"{(goesOn ? "goes on" : "waits")},{port}";
                if (actual != expected)
                {
                    failures.Add($"library {group.Key.Library} count {group.Key.Count} lag {group.Key.Lag} update {frame}: door,port expected {expected}, got {actual}");
                    break;
                }
            }
        }

        Expect.Equal(36, cases);
        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>A library's queue with sounds 1 to <paramref name="count"/> waiting, queued as the probes queued them.</summary>
    private static SoundLibraryQueue Queued(int count)
    {
        var queue = new SoundLibraryQueue();
        for (int sound = 1; sound <= count; sound++)
            Expect.True(queue.Admit(sound.ToString(System.Globalization.CultureInfo.InvariantCulture), SoundPriority.Low, turnedAway: false).Admitted, "the probe's three sounds are let in");
        return queue;
    }

    /// <summary>
    /// The sound program as the probes answered it: a library's port reports what the game last wrote to it, as it stood
    /// <c>lag</c> updates and one before.
    /// </summary>
    private sealed class Answers(int lag)
    {
        private readonly int[] _written = new int[32];

        /// <summary>Plays the library's turn of <paramref name="frame"/> and says what it wrote to its port: a sound, 0 for nothing asked, or 255 for no write.</summary>
        public string Turn(SoundLibraryQueue queue, int frame)
        {
            int reported = frame > lag ? _written[frame - lag - 1] : 0;
            bool wrote = queue.TakeTurn(reported == 0 ? null : reported.ToString(System.Globalization.CultureInfo.InvariantCulture), out string? asked);
            int port = wrote ? asked is null ? 0 : int.Parse(asked, System.Globalization.CultureInfo.InvariantCulture) : 255;
            _written[frame] = port != 255 ? port : frame > 0 ? _written[frame - 1] : 0;
            return port.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
