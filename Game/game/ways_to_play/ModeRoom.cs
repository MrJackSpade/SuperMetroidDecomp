using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>A room of the world (<see cref="ModeWorld"/>).</summary>
/// <param name="Scene">Its scene's path, as "rooms/crateria/landing_site.room".</param>
/// <param name="Area">The area it is in as authored; empty for a room on no map.</param>
/// <param name="MapX">The column of its map's top-left cell, as authored.</param>
/// <param name="MapY">The row of its map's top-left cell, as authored.</param>
/// <param name="CellWidth">How wide a cell of its map is, in pixels.</param>
/// <param name="CellHeight">How high a cell of its map is, in pixels.</param>
/// <param name="Cells">The cells of its map it takes, each from its top-left one.</param>
[ModRecord("room")]
public sealed record ModeRoom(string Scene, string Area, int MapX, int MapY, int CellWidth, int CellHeight, IReadOnlyList<ModeCell> Cells);
