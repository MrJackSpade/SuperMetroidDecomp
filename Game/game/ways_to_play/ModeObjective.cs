using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>An objective of a layout (<see cref="ModeLayout.Objectives"/>, <see cref="LayoutObjective"/>).</summary>
/// <param name="Done">The fact play records as it is done.</param>
/// <param name="Words">The words that name it on the page that lists them.</param>
/// <param name="Kind">The words that name its kind, beneath which the page lists it.</param>
/// <param name="Room">The room whose map marks it.</param>
/// <param name="Cells">The cells of that room's map it marks.</param>
[ModRecord("objective")]
public sealed record ModeObjective(string Done, string Words, string Kind, string Room, IReadOnlyList<ModeCell> Cells);
