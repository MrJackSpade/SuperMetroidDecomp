using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Game.Rooms;
using Godot;

namespace Game.Objects;

/// <summary>
/// The downward gate: a barrier its switches open and shut, which holds one of the room's places for what its enemies
/// launch while its column stands, as the cartridge's column is one of its enemies' shots. Shut as the room is set up,
/// it takes a place, unless the player holds still what enemies launch then, as in indirect G-Mode, when the
/// cartridge drops the column's shot; opening, it gives it back once its column has risen out of sight; shutting, it
/// takes one as its column starts down after the open gate's wait. With no place free it holds none, and goes on as it
/// would. It shows itself on its first turn (<see cref="Engine.Values.BarrierValues.ShownOnFirstTurn"/>).
/// It lays its switch beside itself (<see cref="Lays"/>), which a room's file does not place.
/// </summary>
/// <remarks>
/// It is drawn as its housing, one picture that reaches over the near half of its switch's block, and its column, one
/// picture that slides up behind the housing: its timelines show the two together (#5499). They are drawn for a switch on
/// its left, and its visual, which stands at the middle of its column, is turned about there for one on its right.
/// </remarks>
[ModOverridable]
public partial class Gate : Barrier, ILaysThings, IShownAtRest
{
    /// <summary>The colours a gate's switch may be, each set off by shots of its own.</summary>
    public enum Colour
    {
        /// <summary>Set off by any shot but a Power Bomb.</summary>
        Blue,

        /// <summary>Set off by a Missile or a Super Missile.</summary>
        Red,

        /// <summary>Set off by a Super Missile.</summary>
        Green,

        /// <summary>Set off by a Power Bomb alone on the gate's left, and by any shot but one on its right.</summary>
        Yellow,
    }

    /// <summary>The colour of its switch.</summary>
    [Export]
    public virtual Colour SwitchColour { get; set; } = Colour.Blue;

    /// <summary>The side of it its switch is on, which its housing reaches out to.</summary>
    [Export]
    public virtual Facing SwitchSide { get; set; } = Facing.Left;

    /// <summary>
    /// The updates from the one it opens on to the one its column has risen out of sight: four blocks at a pixel an
    /// update.
    /// </summary>
    [Export]
    public virtual int RiseUpdates { get; set; }

    /// <summary>The updates from the one it starts to shut on to the one its column starts down: the open gate's wait.</summary>
    [Export]
    public virtual int LowerDelay { get; set; }

    /// <summary>The place its column holds, or null while it holds none.</summary>
    private Effect? _place;

    /// <summary>Whether it was open as its last turn ended.</summary>
    private bool _wasOpen;

    /// <summary>The updates since it began to open or to shut, counting that one as nought; null once neither is under way.</summary>
    private int? _moving;

    /// <summary>What it showed as its last turn ended, its housing and its column as they lay, by the name of the picture they make, and whether that turn moved it on to another.</summary>
    private (string Picture, bool Moved) _shown = ("", false);

    /// <summary>
    /// Its lamps, red and yellow, light the room only while its column moves (#4628): on a turn that showed it at
    /// another place than the turn before, not while it rests open or shut, nor through the open gate's wait.
    /// </summary>
    public override bool IsDark => base.IsDark || !_shown.Moved;

    /// <summary>
    /// Its switch, of its colour and on its side: at the gate's own place, from which it stands out to
    /// that side, and there when the gate is. It never opens, and tells the gate each time the right shot lands, which
    /// opens it or shuts it.
    /// </summary>
    /// <param name="content">What makes the switch from its definition.</param>
    /// <returns>What it lays in the room with it.</returns>
    public virtual IEnumerable<LaidThing> Lays(ContentLibrary content)
    {
        yield return new LaidThing(RoomLaying.Numbered("GateSwitch", this), LaidPlace.Beside, () => Switch(content));
    }

    /// <summary>A new switch of its own.</summary>
    /// <param name="content">What makes the switch from its definition.</param>
    /// <returns>The switch.</returns>
    protected virtual GateSwitch Switch(ContentLibrary content)
    {
        const string file = "objects/gate_switch.json";
        var made = (GateSwitch)content.MakeFrom(file);
        (made.DataFile, made.Colour, made.Side) = (file, SwitchColour, SwitchSide);
        ((Node2D)made).Position = ((Node2D)this).Position;
        made.ComesBack = ComesBackWhen.AtOnce;
        made.TellsWhenOpened = [new NodePath($"../{Name}")];
        made.TellsWhat = "toggle";
        made.PresentWhen = PresentWhen;
        return made;
    }

    /// <summary>What it shows as its room is entered: shut, turned to its switch's side, and its switch beside it, which it lays.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>Its housing and column, and its switch over them.</returns>
    public virtual IReadOnlyList<RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        ActorVisual own = EntityNode.ChildrenOf<ActorVisual>(this).First();
        own.Turned = SwitchSide == Facing.Right ? PictureTurn.FlipX : PictureTurn.None;
        GateSwitch laid = Switch(content);
        try
        {
            return [RestPicture.Of(content, own, TimelineSet.From(DataFile, Values.Timelines).Get("closed").Steps[0]), .. ((IShownAtRest)laid).ShownAtRest(content)];
        }
        finally
        {
            laid.Free();
        }
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        foreach (ActorVisual visual in EntityNode.ChildrenOf<ActorVisual>(this))
            visual.Turned = SwitchSide == Facing.Right ? PictureTurn.FlipX : PictureTurn.None;
        base.OnEnterRoom();
        (_place, _wasOpen, _moving, _shown) = (null, IsOpen, null, ("", false));
        if (!IsOpen && !Room.Player.Stops.HasFlag(Stopped.Launched))
            TakePlace();
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        base.OnStep();
        string picture = EntityNode.ChildrenOf<ActorVisual>(this).FirstOrDefault()?.ShownName ?? "";
        _shown = (picture, _shown.Picture.Length > 0 && picture != _shown.Picture);
        if (IsOpen != _wasOpen)
            _moving = 0;
        else if (_moving is { } since)
            _moving = since + 1;
        _wasOpen = IsOpen;

        if (IsOpen && _moving == RiseUpdates)
        {
            GiveBackPlace();
            _moving = null;
        }
        else if (!IsOpen && _moving == LowerDelay)
        {
            TakePlace();
            _moving = null;
        }
    }

    /// <summary>Takes one of the room's places for its column, if one is free.</summary>
    protected virtual void TakePlace()
    {
        Effect place = Effect.HoldingPlace(Position);
        _place = Room.Spawn(place) ? place : null;
    }

    /// <summary>Gives back the place its column held, if it held one.</summary>
    protected virtual void GiveBackPlace()
    {
        if (_place is { } place)
            Room.Remove(place);
        _place = null;
    }
}
