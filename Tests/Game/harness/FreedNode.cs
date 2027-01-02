namespace Game.Tests;

/// <summary>
/// Frees a node a check made and no tree holds, as the <c>using</c> it is held in ends: disposing a node itself lets go of its
/// wrapper alone, and the node would lie unparented for the rest of the run, with all it reaches.
/// </summary>
/// <param name="Node">The node.</param>
public readonly record struct FreedNode(Godot.Node Node) : IDisposable
{
    /// <summary>Frees the node, where it is still there.</summary>
    public void Dispose()
    {
        if (Godot.GodotObject.IsInstanceValid(Node))
            Node.Free();
    }
}
