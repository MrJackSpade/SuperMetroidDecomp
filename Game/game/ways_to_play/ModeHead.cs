using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>What stands at an exit in a layout (<see cref="ModeLayout.Heads"/>, <see cref="ExitHead"/>).</summary>
/// <param name="Room">The exit's room's scene.</param>
/// <param name="Exit">The exit's name.</param>
/// <param name="DataFile">The barrier's data file.</param>
/// <param name="RememberedAs">What its opening is remembered by; empty for one shut again on each visit.</param>
/// <param name="PlainOnce">The fact that, once recorded, has it set up as one opened and remembered; empty for none.</param>
/// <param name="SceneHolds">Whether the barrier the exit's scene puts there stands as the scene has it, and this only says how the maps draw it.</param>
[ModRecord("head")]
public sealed record ModeHead(string Room, string Exit, string DataFile, string RememberedAs, string PlainOnce, bool SceneHolds);
