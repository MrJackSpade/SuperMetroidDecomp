using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>Where an area lies on one map of the world (<see cref="ModeLayout.JoinedAt"/>): how far its own map's cells are moved there.</summary>
/// <param name="Area">The area.</param>
/// <param name="X">How many columns they are moved.</param>
/// <param name="Y">How many rows they are moved.</param>
[ModRecord("joined")]
public sealed record ModeJoined(string Area, int X, int Y);
