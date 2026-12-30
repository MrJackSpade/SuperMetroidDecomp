using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>Where Samus arriving through an exit is held across her screen in a layout (<see cref="ModeLayout.Clamps"/>, <see cref="ArrivalClamp"/>).</summary>
/// <param name="Room">The exit's room's scene.</param>
/// <param name="Exit">The exit's name.</param>
/// <param name="Least">The least X within her screen she arrives at.</param>
/// <param name="Most">The most.</param>
[ModRecord("clamp")]
public sealed record ModeClamp(string Room, string Exit, int Least, int Most);
