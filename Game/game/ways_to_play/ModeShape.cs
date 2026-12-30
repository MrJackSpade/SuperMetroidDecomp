using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>The cells a room takes in a layout (<see cref="ModeLayout.Shapes"/>).</summary>
/// <param name="Room">The room's scene.</param>
/// <param name="Cells">The cells it takes, each from its top-left one.</param>
[ModRecord("shape")]
public sealed record ModeShape(string Room, IReadOnlyList<ModeCell> Cells);
