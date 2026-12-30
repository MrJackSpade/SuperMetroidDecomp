using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The room's door, drawn for the fight and as it was again.
/// </content>
public partial class Phantoon
{
    /// <summary>
    /// Has the room's door drawn for the fight, or as it was: what he lists of the door (<see cref="ToldOfDoor"/>) is told "close" or "open", and changes the
    /// room's blocks where the door is not so already. The door changes as the room's objects take their turn on this
    /// update, not in his own: until then, through Samus's move and the enemies' shots, the top block of its column is
    /// solid and the rest is as it was.
    /// </summary>
    /// <param name="walled">Whether the door is drawn shut for the fight, or as it was.</param>
    protected virtual void SetFightDoor(bool walled)
    {
        this.Tell(ToldOfDoor, walled ? "close" : "open");
    }
}
