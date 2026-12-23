namespace Game.Tests.Movies;

/// <summary>
/// What a movie's play comes to, told as it is played: the first update on which the game and the cartridge differ,
/// with the updates before it and the room, or that every update played agreed. The movie runner
/// (<see cref="MovieRunner"/>) and the movie on a device (<see cref="AndroidMovie"/>) both tell it so, on the standard
/// output, and end with the code it gives: 0 when the movie agrees as far as it was played, 1 at the first difference,
/// and 3 when every update agrees to the movie's end but kinds of enemy it met are not compared yet
/// (<see cref="CartridgeEnemies"/>); stopped at the update it was asked to stop at, it names those kinds and gives 0.
/// </summary>
/// <param name="movie">The movie being played, whose game is described when it differs.</param>
/// <param name="until">The movie's update to stop at once it has been found to agree; <see cref="int.MaxValue"/> to play to the end.</param>
public sealed class MovieReport(MoviePlayback movie, int until)
{
    /// <summary>How many of the latest updates a difference is reported with.</summary>
    private const int Remembered = 12;

    /// <summary>A line for each of the latest updates, <see cref="Remembered"/> at most, the oldest first.</summary>
    private readonly Queue<string> _latest = new();

    /// <summary>
    /// Takes a step of the movie's play: gives the exit code once the movie is done with it, at a difference or at the
    /// update it was asked to stop at; null while it plays on.
    /// </summary>
    /// <param name="step">The step just played; one that does not end an update of the movie is passed over.</param>
    public int? After(MovieStep step)
    {
        ArgumentNullException.ThrowIfNull(step);
        if (!step.Ends)
            return null;
        MovieUpdate update = step.Update;
        _latest.Enqueue($"  update {update.Number} (movie frame {update.SourceFrame}, {update.Kind}) buttons {update.Buttons:X4} new {update.Pressed:X4}: {MovieCheck.Describe(movie.Session)}");
        if (_latest.Count > Remembered)
            _latest.Dequeue();

        if (step.Differences.Count > 0)
        {
            Console.WriteLine($"DIFFERENCE at update {update.Number} of {movie.Trace.Name} (movie frame {update.SourceFrame}, {update.Kind}):");
            foreach (string difference in step.Differences)
                Console.WriteLine("  " + difference);
            Console.WriteLine("The latest updates, as the game played them:");
            foreach (string line in _latest)
                Console.WriteLine(line);
            Console.WriteLine("The room, as the game has it:");
            foreach (string line in MovieCheck.DescribeRoom(movie.Session))
                Console.WriteLine(line);
            ReportUndecided();
            return 1;
        }

        if (update.Number >= until)
        {
            Console.WriteLine($"AGREED through update {update.Number} of {movie.Trace.Name}, as far as was asked.");
            ReportUndecided();
            return 0;
        }

        return null;
    }

    /// <summary>Tells that the movie has been played to its end, every update agreeing, and gives the exit code.</summary>
    public int Ended()
    {
        Console.WriteLine($"AGREED on all {movie.Trace.Updates.Count} updates of {movie.Trace.Name}.");
        if (ReportUndecided())
            return 3;
        Console.WriteLine($"PASSED {movie.Trace.Name}.");
        return 0;
    }

    /// <summary>Prints the kinds of enemy the movie has met that are not compared yet, and returns whether there are any.</summary>
    private bool ReportUndecided()
    {
        MovieCheck check = movie.Check;
        if (check.UndecidedEnemyKinds.Count == 0)
            return false;
        Console.WriteLine($"NOT COMPARED: {check.UndecidedEnemyKinds.Count} kinds of enemy met in play are not decided in CartridgeEnemies.cs: " +
            string.Join(" ", check.UndecidedEnemyKinds.Select(kind => $"${kind:X4}")));
        return true;
    }
}
