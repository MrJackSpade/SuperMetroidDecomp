using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>Where an exit leads in a layout (<see cref="ModeLayout"/>).</summary>
/// <param name="Room">The exit's room's scene.</param>
/// <param name="Exit">The exit's name.</param>
/// <param name="ToRoom">The room of the exit it leads to; nil for nowhere.</param>
/// <param name="ToExit">That exit's name.</param>
[ModRecord("lead")]
public sealed record ModeLead(string Room, string Exit, string? ToRoom, string? ToExit);
