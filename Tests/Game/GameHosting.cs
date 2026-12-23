using Engine.Core;
using Godot;

namespace Game.Tests;

/// <summary>The game hosted another way: by what plays a recording through it or renders it, or a check that begins it its own way.</summary>
public static class GameHosting
{
    /// <summary>The game as <typeparamref name="T"/> runs it, everything <paramref name="game"/> was given kept.</summary>
    /// <typeparam name="T">The game's class with what is different of the host's added.</typeparam>
    /// <param name="game">The definition as the project keeps it, whose stored values are copied and which is left as it is.</param>
    /// <returns>A new definition.</returns>
    public static T Of<T>(GameDefinition game) where T : SuperMetroid, new()
    {
        ArgumentNullException.ThrowIfNull(game);
        var hosted = new T();
        foreach (Godot.Collections.Dictionary property in game.GetPropertyList())
        {
            var usage = (PropertyUsageFlags)property["usage"].AsInt64();
            if (!usage.HasFlag(PropertyUsageFlags.ScriptVariable) || !usage.HasFlag(PropertyUsageFlags.Storage))
                continue;
            StringName name = property["name"].AsStringName();
            hosted.Set(name, game.Get(name));
        }

        return hosted;
    }
}
