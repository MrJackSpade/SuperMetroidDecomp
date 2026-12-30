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
/// The way it faces: whether it faces Samus, its turning about, and its sides as its timelines name them.
/// </content>
public partial class Torizo
{
    /// <summary>Whether it faces right.</summary>
    public virtual bool FacesRight => Facing == Facing.Right;

    /// <summary>A place given for when it faces right, turned to the way it faces.</summary>
    /// <param name="facingRight">How far the place lies from it when it faces right.</param>
    /// <returns>The place, for the way it faces.</returns>
    public virtual PixelOffset Ahead(PixelOffset facingRight) => FacesRight ? facingRight : new PixelOffset(-facingRight.X, facingRight.Y);

    /// <summary>Whether it faces Samus; one facing left faces her when she is level with it too.</summary>
    /// <returns>True while it does.</returns>
    protected virtual bool FacesSamus() => FacesRight == Position.X.Whole < Room.Player.Position.X.Whole;

    /// <summary>Whether Samus is behind it; behind one facing right is anywhere left of it, behind one facing left anywhere not left of it.</summary>
    /// <returns>True while she is behind it.</returns>
    protected virtual bool FacesAwayFromSamus() => FacesRight == Room.Player.Position.X.Whole < Position.X.Whole;

    /// <summary>The timeline that turns it about, for the kind of Torizo it is now.</summary>
    /// <returns>The timeline's name.</returns>
    protected virtual string TurnAbout()
    {
        string kind = _breakage == Breakage.GutAndFaceBlownUp ? "faceless_" : TurningKind;
        return $"{kind}turning_{(FacesRight ? "left" : "right")}";
    }

    /// <summary>What begins the names of the timelines a whole one of its kind turns about by.</summary>
    protected virtual string TurningKind => "";

    /// <summary>The way it faces, as its timelines name it.</summary>
    protected virtual string Side => FacesRight ? "right" : "left";

    /// <summary>The way a cue names.</summary>
    /// <param name="side">"left" or "right"; anything else throws.</param>
    /// <returns>The way.</returns>
    protected virtual Facing SideNamed(string side) => side switch
    {
        "left" => Facing.Left,
        "right" => Facing.Right,
        _ => throw new InvalidOperationException($"A Torizo's cue names the side \"{side}\", which is neither left nor right."),
    };
}
