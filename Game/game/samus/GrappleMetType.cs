using Engine.Actors;
using Engine.Mods;
using Engine.World;

namespace Game;

/// <summary>What kind of thing the end of the grapple beam's line met.</summary>
public enum GrappleMetType
{
    /// <summary>The room's terrain: a wall, a floor, a slope or a block.</summary>
    Terrain,

    /// <summary>An enemy, a boss among them.</summary>
    Enemy,

    /// <summary>One of the room's things: an item, a door, a gate.</summary>
    Object,
}
