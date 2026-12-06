using Godot;

namespace Game.Tests.Movies;

/// <summary>
/// Plays one recorded movie through the game and checks the game against the cartridge on every update: the scene
/// <c>godot/movie.ps1</c> runs. The movie is played as <see cref="MoviePlayback"/> plays it, straight through, and it
/// stops at the first update on which the game and the cartridge differ.
/// </summary>
/// <remarks>
/// Arguments, after Godot's <c>--</c>: the trace's folder, and optionally <c>--until N</c> to stop, as agreeing, once
/// the movie's update N has been played and found to agree. It ends with 0 when the movie agrees as far as it was
/// played, 1 at the first difference, 2 on an error, and 3 when every update agrees but kinds of enemy the movie met
/// are not yet compared (<see cref="CartridgeEnemies"/>).
/// </remarks>
public partial class MovieRunner : Node
{
    /// <summary>How many of the latest updates a difference is reported with.</summary>
    private const int Remembered = 12;

    /// <inheritdoc/>
    public override void _Ready()
    {
        int exitCode;
        try
        {
            exitCode = Run(OS.GetCmdlineUserArgs());
        }
        catch (Exception exception)
        {
            // The process boundary: nothing may escape to the engine, which would log it and carry on.
            Console.Error.WriteLine(exception.ToString());
            exitCode = 2;
        }

        GetTree().Quit(exitCode);
    }

    private int Run(string[] arguments)
    {
        if (arguments.Length == 0)
            throw new ArgumentException("Give the folder of the movie's trace.");
        string folder = arguments[0];
        int until = int.MaxValue;
        for (int index = 1; index < arguments.Length; index++)
        {
            if (arguments[index] == "--until" && index + 1 < arguments.Length)
                until = int.Parse(arguments[++index], System.Globalization.CultureInfo.InvariantCulture);
            else
                throw new ArgumentException($"The argument \"{arguments[index]}\" is not known.");
        }

        using var movie = new MoviePlayback(this, folder, session => new Engine.Audio.AudioDirector(session), _ => { }, new Game.Tools.RecordedLook(Lights: true, Effects3D: true));
        string name = movie.Trace.Name;
        var latest = new Queue<string>();
        foreach (MovieStep step in movie.Play())
        {
            if (!step.Ends)
                continue;
            MovieUpdate update = step.Update;
            latest.Enqueue($"  update {update.Number} (movie frame {update.SourceFrame}, {update.Kind}) buttons {update.Buttons:X4} new {update.Pressed:X4}: {MovieCheck.Describe(movie.Session)}");
            if (latest.Count > Remembered)
                latest.Dequeue();

            if (step.Differences.Count > 0)
            {
                Console.WriteLine($"DIFFERENCE at update {update.Number} of {name} (movie frame {update.SourceFrame}, {update.Kind}):");
                foreach (string difference in step.Differences)
                    Console.WriteLine("  " + difference);
                Console.WriteLine("The latest updates, as the game played them:");
                foreach (string line in latest)
                    Console.WriteLine(line);
                Console.WriteLine("The room, as the game has it:");
                foreach (string line in MovieCheck.DescribeRoom(movie.Session))
                    Console.WriteLine(line);
                ReportUndecided(movie.Check);
                return 1;
            }

            if (update.Number >= until)
            {
                Console.WriteLine($"AGREED through update {update.Number} of {name}, as far as was asked.");
                ReportUndecided(movie.Check);
                return 0;
            }
        }

        Console.WriteLine($"AGREED on all {movie.Trace.Updates.Count} updates of {name}.");
        if (ReportUndecided(movie.Check))
            return 3;
        Console.WriteLine($"PASSED {name}.");
        return 0;
    }

    /// <summary>Prints the kinds of enemy the movie has met that are not compared yet, and returns whether there are any.</summary>
    private static bool ReportUndecided(MovieCheck check)
    {
        if (check.UndecidedEnemyKinds.Count == 0)
            return false;
        Console.WriteLine($"NOT COMPARED: {check.UndecidedEnemyKinds.Count} kinds of enemy met in play are not decided in CartridgeEnemies.cs: " +
            string.Join(" ", check.UndecidedEnemyKinds.Select(kind => $"${kind:X4}")));
        return true;
    }
}
