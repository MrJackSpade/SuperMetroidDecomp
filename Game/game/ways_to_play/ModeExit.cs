using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>An exit of the world (<see cref="ModeWorld"/>): a door, or another way out of a room, as a fall through sand.</summary>
/// <param name="Room">Its room's scene.</param>
/// <param name="Name">Its name in its room.</param>
/// <param name="LeadsToRoom">The room of the exit it leads to as authored; nil for one that only leads in.</param>
/// <param name="LeadsToExit">That exit's name.</param>
/// <param name="Way">The way Samus leaves by it, for a door; nil for another exit.</param>
/// <param name="SamusStep">How far Samus is moved on each update of the scroll as she arrives through a door, in pixels; 0 for an elevator's.</param>
/// <param name="Caps">The data files of the caps that stand at a door, in its room's order; none for one without.</param>
/// <param name="CellAt">The cell of its room's map a door's place is in; nil for another exit.</param>
/// <param name="LeftFrom">The cell of its room's map a door is left from, its room being on that side of it; nil for another exit.</param>
[ModRecord("exit")]
public sealed record ModeExit(
    string Room, string Name, string? LeadsToRoom, string? LeadsToExit, Door.Way? Way, double SamusStep, IReadOnlyList<string> Caps, ModeCell? CellAt, ModeCell? LeftFrom);
