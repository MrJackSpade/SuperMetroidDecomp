using System.Collections.Concurrent;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// The extraction's long loops: each runs its pieces at once, handed out one at a time in order, on the scheduler of the
/// work that runs it, the memory each piece is done with let go of as it ends (<see cref="ExtractionMemory"/>).
/// </summary>
internal static partial class ExtractionWork
{
    /// <summary>
    /// Runs <paramref name="body"/> for each index of a range at once, each a piece of work, handed out one at a time in
    /// order (<see cref="OneAtATime"/>), on the scheduler of the work that runs the loop (<see cref="WhereCalled"/>).
    /// </summary>
    /// <param name="from">The first index.</param>
    /// <param name="to">The index after the last; where it is not above <paramref name="from"/>, nothing is run.</param>
    /// <param name="body">The work of one index, run on whichever thread takes it, beside that of others.</param>
    internal static void For(int from, int to, Action<int> body) =>
        Parallel.ForEach(OneAtATime(from, to), WhereCalled, index =>
        {
            body(index);
            ExtractionMemory.Keep();
        });

    /// <summary>
    /// Has a loop run on the scheduler of the work that runs it: the thread pool for an extraction's, and the
    /// processors left idle for the Godot game's sounds and music, written alongside everything else
    /// (<c>Engine.IdleProcessorScheduler</c>). A loop given no options runs on the thread pool, whatever its caller runs on.
    /// </summary>
    internal static ParallelOptions WhereCalled => new() { TaskScheduler = TaskScheduler.Current };

    /// <summary>
    /// The indices from <paramref name="from"/> to before <paramref name="to"/>, each taken by the next thread free, in
    /// order. An extraction's pieces are few and long (a song, a sheet of pictures): handed out in growing runs, as
    /// <c>Parallel.For</c> hands out a range, one thread can take several of the longest together while the others run out
    /// of work.
    /// </summary>
    /// <param name="from">The first index handed out.</param>
    /// <param name="to">The index after the last; where it is not above <paramref name="from"/>, there are none.</param>
    private static OrderablePartitioner<int> OneAtATime(int from, int to) =>
        Partitioner.Create(Enumerable.Range(from, Math.Max(0, to - from)), EnumerablePartitionerOptions.NoBuffering);
}
