using Engine.Content;
using Engine.Core;

namespace Game.Menus;

/// <summary>A mod another needs: its id, and how it stands; and the mod it cannot be beside, where that is how it stands.</summary>
public readonly record struct ModNeed(string Id, NeedState State, string? Beside = null);
