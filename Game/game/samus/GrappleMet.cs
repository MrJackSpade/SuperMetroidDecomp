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

/// <summary>What the end of the grapple beam's line met, as a mod's code is asked whether the line takes hold of it (<see cref="Data.Decisions.GrappleAttaches"/>).</summary>
/// <param name="Type">What kind of thing it is.</param>
/// <param name="X">How far across the room the line's end is, in pixels.</param>
/// <param name="Y">How far down the room it is.</param>
/// <param name="Definition">The thing's data file, by its path, as <c>enemies/ripper.json</c>; a block's for terrain, and nil for plain ground or a thing with none.</param>
/// <param name="Enemy">The enemy; nil for anything else.</param>
/// <param name="Object">The room's thing; nil for anything else.</param>
[ModRecord("grapple_met")]
public sealed record GrappleMet(GrappleMetType Type, double X, double Y, string? Definition, Enemy? Enemy, RoomObject? Object);
