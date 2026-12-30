using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// What falls and is thrown from it: its drool, and what it spews ahead of it.
/// </content>
public partial class Torizo
{
    /// <summary>Now and then, when its health is low, a drop falls from it.</summary>
    protected virtual void MaybeDrool()
    {
        if (Health.Current == 0 || Health.Current >= Values.GutHealth)
            return;
        RandomDraw chance = Random.Last;
        if (chance.Part(1, 1) == 0 && chance.Part(6, 1) == 0 && chance.Part(8, 1) == 0 && chance.Part(15, 1) == 0)
            Drool();
    }

    /// <summary>Lets a drop fall from about its middle; with no place free in the room none falls, and no number is drawn for it.</summary>
    protected virtual void Drool()
    {
        if (!Room.HasFreePlace)
            return;
        RandomDraw draw = Random.Draw();
        int y = Position.Y.Whole + draw.Part(0, 2) + Values.MouthOffset.Y;
        Pixels fall = Pixels.FromNumber((Values.DroolLeastFall + draw.Part(0, 5)) / 256.0);
        int x = Position.X.Whole + Random.Draw().Part(0, 2);
        if (!_turning)
            x += FacesRight ? Values.MouthOffset.X : -Values.MouthOffset.X;
        Fire("initial_drool", PixelPosition.FromWhole(x, y), new PixelVelocity(Pixels.Zero, fall));
    }

    /// <summary>Throws a gob out of its broken gut; with no place free in the room none is thrown, and no number is drawn for it.</summary>
    protected virtual void SpewDrool()
    {
        if (!Room.HasFreePlace)
            return;
        int form = Random.Draw().Part(2, 3) % 3;
        RandomDraw draw = Random.Draw();
        int heading = _turning ? draw.Part(1, 8) : (FacesRight ? Values.DroolHeading : Turns.PerTurn - Values.DroolHeading) + draw.Part(0, 4) - 8;
        Fire($"drool_{form}", Position + Ahead(PixelOffset.FromWhole(Values.MouthOffset.X, Values.MouthOffset.Y)), CartridgeAngles.AlongHeadingFromUp(Values.DroolSpeed, heading));
    }

    /// <summary>
    /// Spews something ahead of it, up and forward, with chance nudging its speed each way, and returns it. With no place
    /// free in the room nothing is spewed and no number is drawn for it, and this returns null.
    /// </summary>
    /// <param name="shot">The shot's name in its data: "orb" or "egg".</param>
    /// <param name="from">Where it leaves the Torizo, from its place, as when it faces right.</param>
    /// <param name="across">Its speed the way the Torizo faces, before chance's nudge of up to half a pixel.</param>
    /// <param name="up">Its speed up, before the same.</param>
    /// <returns>The shot; none where the room had no place for it.</returns>
    protected virtual Projectile? SpewOrb(string shot, PixelOffset from, Pixels across, Pixels up)
    {
        if (!Room.HasFreePlace)
            return null;
        Pixels nudgeAcross = Pixels.FromNumber((Random.Draw().Part(0, 8) - 128) / 256.0);
        Pixels nudgeDown = Pixels.FromNumber((Random.Draw().Part(0, 8) - 128) / 256.0);
        return Fire(shot, Position + Ahead(from), new PixelVelocity(Facing.Toward(across) + nudgeAcross, -up + nudgeDown));
    }
}
