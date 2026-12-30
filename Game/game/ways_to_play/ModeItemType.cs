using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>What an item type gives the one who takes it.</summary>
/// <param name="File">The item type's data file.</param>
/// <param name="GrantsEquipment">The equipment it grants, by its name; empty for none.</param>
/// <param name="Expands">The amount whose capacity it raises, by its name; empty for none.</param>
/// <param name="ExpandsBy">How much it raises that capacity by.</param>
[ModRecord("item_type")]
public sealed record ModeItemType(string File, string GrantsEquipment, string Expands, int ExpandsBy);
