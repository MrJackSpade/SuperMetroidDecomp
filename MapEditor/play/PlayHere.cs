using Engine.Content;
using Engine.Core;
using Engine.World.Objects;
using Game;
using Godot;

namespace MapEditor;

/// <summary>
/// Playing a room as it is being made: the editor's program started again, told the room and the folder of the mod, plays the game there from
/// a new game's beginning, with everything Samus can carry, so that any room can be got about in. Nothing of it is kept.
/// </summary>
internal static class PlayHere
{
    /// <summary>What tells the program the room, and the way into it.</summary>
    private const string RoomArgument = "--play-room=", EntryArgument = "--play-entry=";

    /// <summary>Every argument the program was started with.</summary>
    private static readonly string[] Given = [.. OS.GetCmdlineArgs(), .. OS.GetCmdlineUserArgs()];

    /// <summary>Whether the program was started to play a room.</summary>
    public static bool IsAsked => Asked(RoomArgument).Length > 0;

    /// <summary>The room to play, by its file.</summary>
    public static string Room => Asked(RoomArgument);

    /// <summary>The way into it Samus comes by.</summary>
    public static string Entry => Asked(EntryArgument);

    /// <summary>What the program is started with to play a room.</summary>
    /// <param name="room">The room's file.</param>
    /// <param name="mod">The folder of the mod it is of.</param>
    /// <param name="entry">The way into it.</param>
    public static string[] Arguments(string room, string mod, string entry) => [RoomArgument + room, InstalledMods.FolderArgument + mod, EntryArgument + entry];

    /// <summary>What follows an argument; empty where it was not given.</summary>
    private static string Asked(string argument) => Given.FirstOrDefault(each => each.StartsWith(argument, StringComparison.Ordinal))?[argument.Length..] ?? "";
}

/// <summary>The game as the editor plays it: from the room asked for, and not from its title.</summary>
public sealed partial class PlayedRoom : SuperMetroid
{
    /// <summary>The game with every value the project's definition has.</summary>
    internal static PlayedRoom Of(GameDefinition game)
    {
        var played = new PlayedRoom();
        foreach (Godot.Collections.Dictionary property in game.GetPropertyList())
        {
            var usage = (PropertyUsageFlags)property["usage"].AsInt64();
            if (!usage.HasFlag(PropertyUsageFlags.ScriptVariable) || !usage.HasFlag(PropertyUsageFlags.Storage))
                continue;
            StringName name = property["name"].AsStringName();
            played.Set(name, game.Get(name));
        }

        return played;
    }

    /// <summary>Begins a new game in the room, with everything Samus can carry in her hands.</summary>
    public override GameMode CreateFirstMode()
    {
        ContentLibrary? content = null;
        return Game.Loading.GameLoad.OfNewGameIn(PlayHere.Room, PlayHere.Entry, [Game.Data.StoryEvents.ZebesAwake], carried =>
        {
            // Only what the game has: an item of the mod's own is there to be found.
            content ??= ContentLibrary.ForProject().WithNothingLaid();
            carried.SetCapacity(Engine.Actors.Inventory.Energy, EnergyWithNoTank);
            foreach (string item in content.DataNamesIn("items").Where(name => !name.EndsWith("_looks", StringComparison.Ordinal)))
                Give(carried, ItemType.Read(content, $"items/{item}.json"));
        });
    }

    /// <summary>The energy Samus has with no tank found.</summary>
    private const int EnergyWithNoTank = 99;

    /// <summary>A death begins the room again.</summary>
    public override GameMode CreateDeathMode(PlayingMode playing) => CreateFirstMode();

    /// <summary>Gives Samus an item: what she wears or fires, but for what another she has takes the place of; or as many tanks as fill a good part of what there are.</summary>
    private static void Give(Engine.Actors.Inventory carried, ItemType item)
    {
        const int tanks = 10;
        if (item.GrantsEquipment.Length > 0)
        {
            carried.Grant(item.GrantsEquipment);
            foreach (string apart in item.SwitchesOff.Where(carried.Owns))
                carried.Switch(apart, on: false);
        }

        if (item.Expands.Length > 0)
        {
            carried.Expand(item.Expands, item.ExpandsBy * tanks);
            carried.Fill(item.Expands);
        }
    }
}
