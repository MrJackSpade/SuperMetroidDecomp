using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Rooms;

/// <summary>
/// A cap of a door as the room's file says it, a part of its <see cref="StandardDoor"/>, which makes the cap itself of it
/// (a <see cref="Barrier"/>) and puts it at the doorway. The room knows the cap by the name the part has.
/// </summary>
public partial class DoorCap : Node
{
    /// <summary>The colours of a cap, each opened by hits of its own.</summary>
    public enum Colours
    {
        /// <summary>Opened by any shot.</summary>
        Blue,

        /// <summary>Opened by missiles.</summary>
        Red,

        /// <summary>Opened by a Super Missile.</summary>
        Green,

        /// <summary>Opened by a Power Bomb.</summary>
        Yellow,

        /// <summary>Held shut by a condition.</summary>
        Grey,

        /// <summary>Held shut by an eye, an enemy that stands before it.</summary>
        Eye,
    }

    /// <summary>Its colour.</summary>
    [Export]
    public Colours Colour { get; set; }

    /// <summary>
    /// How far before the doorway it stands, in pixels; 0 for what is standard: a tile in a side wall, and two in a floor or a
    /// ceiling. A few stand nearer or farther, as the shaft behind them is short or long, and one two screens away.
    /// </summary>
    [Export]
    public int Distance { get; set; }

    /// <summary>
    /// The thing of the room it comes straight after, by its name (<see cref="LaidThing.After"/>), where the caps of one door come at
    /// different places among the room's things; empty for one that comes straight after its door, as almost every one does.
    /// </summary>
    [Export]
    public string After { get; set; } = "";

    /// <summary>A condition that holds it shut while it is false (<see cref="Barrier.HeldShutBy"/>), as a grey one is held; null when nothing does.</summary>
    [Export]
    public Condition? HeldShutBy { get; set; }

    /// <summary>A condition that holds it open while it is true (<see cref="Barrier.HeldOpenBy"/>); null when nothing does.</summary>
    [Export]
    public Condition? HeldOpenBy { get; set; }

    /// <summary>Whether, held open no longer, it waits to be shut until Samus is clear of it (<see cref="Barrier.ShutsOnceClear"/>).</summary>
    [Export]
    public bool ShutsOnceClear { get; set; }

    /// <summary>The fact that, once recorded, has it come back as a blue one (<see cref="Barrier.PlainOnce"/>); empty for none.</summary>
    [Export]
    public string PlainOnce { get; set; } = "";

    /// <summary>Whether it stands open as Samus comes in by its door, and closes behind her: so for every cap but a few, which are shut as she comes in.</summary>
    [Export]
    public bool ClosesBehind { get; set; } = true;

    /// <summary>The condition under which it is there; null for always.</summary>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>The name it is remembered by once opened, coming back as a blue one; empty for one that is not remembered.</summary>
    [Export]
    public string RememberedAs { get; set; } = "";

    /// <summary>Whether it is drawn nowhere, the rock shown over its doorway showing there (<see cref="Barrier.DrawnNowhere"/>).</summary>
    [Export]
    public bool DrawnNowhere { get; set; }
}
