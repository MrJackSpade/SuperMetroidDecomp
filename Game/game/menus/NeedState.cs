using Engine.Content;
using Engine.Core;

namespace Game.Menus;

/// <summary>How a mod the MODS page shows stands with what it needs (<see cref="ModsMode"/>).</summary>
public enum NeedState
{
    /// <summary>The mod needed is installed and switched on.</summary>
    Met,

    /// <summary>No mod of its id is installed.</summary>
    NotInstalled,

    /// <summary>One is installed, but switched off.</summary>
    Off,

    /// <summary>One is installed, off, and cannot be switched on: it cannot be read, or its code is for another version of what the game offers.</summary>
    CannotBeOn,

    /// <summary>One is installed, off, and cannot be beside a mod that is on or would go on with it (<see cref="ModNeed.Beside"/>).</summary>
    CannotBeBeside,
}
