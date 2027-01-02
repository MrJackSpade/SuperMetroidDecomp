using Engine.Content;
using Engine.World;

namespace Game.Tests;

/// <summary>
/// The project's assets as the checks read them: found, and every data file read, once for the process, where each library
/// made from the disk (<see cref="ContentLibrary.ForProject"/>) reads all of it again. A check that is about that reading
/// itself makes its own.
/// </summary>
public static class ProjectContent
{
    /// <summary>The library the rest are opened beside, which nothing is laid over or loaded into.</summary>
    private static readonly Lazy<ContentLibrary> Whole = new(() =>
    {
        ContentLibrary whole = ContentLibrary.ForProject();
        // A door is made and freed for each the rooms have, as the world is worked out here and again for each mod that touches a
        // room: with no other of its class alive, Godot works the class out again each time.
        Room doored = ProjectDefinition.Loaded.CreateRoom("rooms/crateria/landing_site.room", whole);
        KeptScripts.Keep(doored);
        doored.Free();
        // What every room says is read before any file is added, so that no library with files of its own reads it again.
        WorldIndex.Of(ProjectDefinition.Loaded, whole);
        return whole;
    });

    /// <summary>A library of the project's assets with nothing laid over it, the asker's own to lay mods over and load into.</summary>
    public static ContentLibrary Library() => Whole.Value.WithNothingLaid();

    /// <summary>A library of the project's assets with the data files <paramref name="added"/> among them.</summary>
    /// <param name="added">The text of each, by its path in the assets.</param>
    public static ContentLibrary With(IReadOnlyDictionary<string, string> added) => Whole.Value.With(added);
}
