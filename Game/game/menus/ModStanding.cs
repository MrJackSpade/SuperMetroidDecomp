using Engine.Content;
using Engine.Core;

namespace Game.Menus;

/// <summary>
/// A mod installed, as switching another on asks of it: whether it is switched on, whether it can be on at
/// all (its manifest is read), the mods it needs, as its manifest names them, whether
/// its code is for the version of what the game offers code, and the mods it cannot be beside.
/// </summary>
public readonly record struct ModStanding(bool On, bool CanBeOn, IReadOnlyList<string>? Requires, bool CodeFits = true, IReadOnlyList<string>? Conflicts = null);
