using Engine.Content;

namespace Engine.Actors;

/// <content>What the map editor asks of an enemy: whether its data can be read.</content>
public abstract partial class Enemy
{
    /// <summary>Reads its values as it does when it enters a room, for what is wrong in them, in no room.</summary>
    /// <param name="content">The files they are read from.</param>
    internal virtual void TryValues(ContentLibrary content) => ReadDefinition(content);
}
