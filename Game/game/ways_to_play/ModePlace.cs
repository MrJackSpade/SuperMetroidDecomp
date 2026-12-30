using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>Where a room lies on the maps in a layout (<see cref="ModeLayout"/>).</summary>
/// <param name="Room">The room's scene.</param>
/// <param name="Area">The area it is in; empty for none.</param>
/// <param name="MapX">The column of its map's top-left cell.</param>
/// <param name="MapY">The row of its map's top-left cell.</param>
[ModRecord("place")]
public sealed record ModePlace(string Room, string Area, int MapX, int MapY);
