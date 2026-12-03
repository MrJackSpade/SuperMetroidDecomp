using System.Diagnostics;

namespace SuperMetroid.DebugRunner.Assets;

/// <summary>
/// Prints each step of a long asset command as it starts, with the time since the command began, so whoever runs it sees
/// what it is doing: the installation (#1530) and the Godot game's assets (<c>engine-assets</c>). Steps can run alongside
/// one another, so a step's own duration is not the gap to the next report.
/// </summary>
internal sealed class StepClock : IProgress<string>
{
    /// <summary>Times the whole command.</summary>
    private readonly Stopwatch total = Stopwatch.StartNew();

    /// <inheritdoc />
    public void Report(string value) => Console.WriteLine($"{total.Elapsed.TotalSeconds,7:F1} s  {value}");

    /// <summary>Prints the whole command's time.</summary>
    internal void Finish() => Console.WriteLine($"{total.Elapsed.TotalSeconds,7:F1} s  total");
}
