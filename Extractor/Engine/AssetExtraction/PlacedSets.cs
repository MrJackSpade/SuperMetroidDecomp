using SuperMetroid.Core.Rooms;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The sets of graphics the rooms that place a thing are drawn with.</summary>
/// <param name="Thing">The thing, as an error names it: "a gate".</param>
/// <param name="Rooms">A room that places it, by each set such a room is drawn with, by the old game's names for the sets.</param>
internal sealed partial record PlacedSets(string Thing, IReadOnlyDictionary<string, RoomDefinition> Rooms);
