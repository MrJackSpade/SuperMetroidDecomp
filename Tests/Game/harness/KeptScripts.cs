using Godot;

namespace Game.Tests;

/// <summary>
/// The script of each class of node the checks have made, held for the rest of the process. Godot lets a class's script go with
/// the last node of it, as every one is between two plays, and then works the class out afresh for the next, which took a
/// fifth of each play.
/// </summary>
internal static class KeptScripts
{
    /// <summary>The scripts held, by their classes; null for a class of Godot's own, which has none.</summary>
    private static readonly Dictionary<Type, Script?> Held = [];

    /// <summary>Holds the scripts of <paramref name="node"/> and of all beneath it, as it is about to be let go.</summary>
    /// <param name="node">The node; its children the engine keeps to itself count too.</param>
    public static void Keep(Node node)
    {
        if (!Held.ContainsKey(node.GetType()))
            Held[node.GetType()] = node.GetScript().As<Script>();
        foreach (Node child in node.GetChildren(includeInternal: true))
            Keep(child);
    }
}
