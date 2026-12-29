using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>A thing to do at the far end of a page's top: its name, a shorter one where that does not fit, and whether it waits on the player.</summary>
internal sealed record ModernSide(string Name, string Short, bool Lit = false, bool Leaves = false);
