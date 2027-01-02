using Engine.Tests;

namespace Game.Tests.Mods.Randomizer;

/// <summary>
/// Runs the Randomizer mod's own checks (#5242), which are Luau as the mod is, kept beside it outside what is downloaded
/// (<c>Mods/randomizer/Tests</c>). Each file of them is run by the harness there (<c>tests/run.luau</c>), its every check
/// given what a job of the mod's is given (<see cref="Game.WaysToPlay.ModeWorker"/>): the game's content with the mod laid over it,
/// and the world as authored. A check that fails fails here, every failure of the file told with its line.
/// </summary>
public sealed class RandomizerModChecks
{
    /// <summary>The logic carries what a player has spent along a way, there and back, as Map Rando's does (#5008).</summary>
    [Check]
    public void Traversal() => Run("traversal.luau");

    /// <summary>The difficulties, the world as authored, the doors between areas, the pool of maps and the escape, as the logic judges them.</summary>
    [Check]
    public void Logic() => Run("logic.luau");

    /// <summary>A world the randomizer makes of items placed anew, finishable and laid as the game reads a layout.</summary>
    [Check]
    public void WorldsOfItems() => Run("worlds.luau", "a_world_of_items");

    /// <summary>A world it makes of areas: its doors between areas each joined to another, both ways, and finishable.</summary>
    [Check]
    public void WorldsOfAreas() => Run("worlds.luau", "a_world_of_areas");

    /// <summary>The worlds it makes of MAP: laid as a map of the pool, and finishable.</summary>
    [Check]
    public void WorldsOfMap() => Run("worlds.luau", "a_world_of_map");

    /// <summary>The pool of maps: each joins into one map of the world.</summary>
    [Check]
    public void MapsOfThePool() => Run("worlds.luau", "every_map");

    /// <summary>A world of MAP filled whole, its doors dealt.</summary>
    [Check]
    public void WorldsOfMapFilled() => Run("worlds.luau", "worlds_of_map");

    /// <summary>The objectives: how the logic finishes a world by them (#5068).</summary>
    [Check]
    public void Objectives() => Run("objectives.luau", "the_logic");

    /// <summary>What each choice of objectives gives, and how the layout holds them.</summary>
    [Check]
    public void ObjectivesChosen() => Run("objectives.luau", "each_choice");

    /// <summary>The doors of a world of MAP: the colours dealt, the caps kept, and what stands at them, the grey ones their scenes hold among them (#4956, #5007).</summary>
    [Check]
    public void Doors() => Run("doors.luau");

    /// <summary>The page of features: the rooms are laid out anew only with the items placed anew (#5270).</summary>
    [Check]
    public void Page() => Run("page.luau");

    /// <summary>Runs every check of one of the mod's files, and fails with all their failures, a line to each.</summary>
    /// <param name="file">The file's name in the folder of the mod's checks.</param>
    /// <param name="named">What the names of those run begin with; null for all of them.</param>
    private static void Run(string file, string? named = null) => Expect.Equal("", string.Join("\n", RandomizerMod.RunChecks(file, named)), $"{file}: its checks");
}
