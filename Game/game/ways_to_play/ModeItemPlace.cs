using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>A place an item lies, and the item type that lies there.</summary>
/// <param name="Place">The place, by the name it is remembered by.</param>
/// <param name="Type">The item type, by its data file.</param>
[ModRecord("item_place")]
public sealed record ModeItemPlace(string Place, string Type);
