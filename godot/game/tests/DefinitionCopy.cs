using Engine.Core;
using Godot;

namespace Game.Tests;

/// <summary>
/// The game's own definition copied into a host's subclass of it: everything the definition was given kept, for a host
/// that begins or times the game its own way, as a movie's host and a glitch check do.
/// </summary>
public static class DefinitionCopy
{
    /// <summary>Gives <paramref name="into"/> everything <paramref name="game"/> was given, and returns it.</summary>
    public static T Into<T>(GameDefinition game, T into)
        where T : GameDefinition
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(into);
        foreach (Godot.Collections.Dictionary property in game.GetPropertyList())
        {
            var usage = (PropertyUsageFlags)property["usage"].AsInt64();
            if (!usage.HasFlag(PropertyUsageFlags.ScriptVariable) || !usage.HasFlag(PropertyUsageFlags.Storage))
                continue;
            StringName name = property["name"].AsStringName();
            into.Set(name, game.Get(name));
        }

        return into;
    }
}
