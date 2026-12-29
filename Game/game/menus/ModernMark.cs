using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>What stands at the right end of a <see cref="ModernRow"/>.</summary>
internal enum ModernMark
{
    None,
    Switch,
    Slider,
    Choice,
    Opens,
    Key,
    Back,
}
