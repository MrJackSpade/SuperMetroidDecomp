using System.Diagnostics;
using Engine.Content;
using Engine.Mods;
using Engine.Scripting;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>
/// What a job's function is given first (#5242): all that its state of the code reaches of the game. It reads the content's
/// data files, the world as authored, and draws seeded chance, and it reads how long it has worked. Mods' code may take the
/// place of any member of it.
/// </summary>
/// <param name="content">The content whose data files it reads.</param>
/// <param name="world">The world, as read on the game's own thread.</param>
[ModKind("worker")]
[ModOverridable]
public partial class ModeWorker(ContentLibrary content, ModeWorld world) : IJobWorker
{
    /// <summary>When the job began, by the clock that only goes forward; none before it is first asked, where no job began it.</summary>
    private long? _began;

    /// <summary>The job begins: the time it has worked is counted from here.</summary>
    public virtual void Begin() => _began = Stopwatch.GetTimestamp();

    /// <summary>A data file of the content, as the mods switched on lay it, read as a table.</summary>
    /// <param name="path">The file, by its path, as "randomizer/logic.json".</param>
    /// <returns>What it holds: an object as a table by its names, an array as one by 1 to its count.</returns>
    protected virtual ModValue ReadData(string path) => ModeData.Read(content, path);

    /// <summary>The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.</summary>
    /// <returns>The world.</returns>
    protected virtual ModeWorld World() => world;

    /// <summary>Chance drawn from <paramref name="seed"/>: the same seed draws the same numbers.</summary>
    /// <param name="seed">What the numbers are drawn from.</param>
    /// <returns>What draws them.</returns>
    protected virtual ModeRandom Random(int seed) => new(seed);

    /// <summary>
    /// How long the job has worked, in seconds since it began: its own time, on its own thread, and not the processor time
    /// of all the game's threads, which go on drawing and playing meanwhile, and which counted with it once ran the
    /// Randomizer's seconds out on a phone before it had worked them (#5269).
    /// </summary>
    /// <returns>The seconds.</returns>
    protected virtual double SecondsSpent() => Stopwatch.GetElapsedTime(_began ??= Stopwatch.GetTimestamp()).TotalSeconds;
}
