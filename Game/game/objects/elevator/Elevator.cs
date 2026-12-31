using Engine.Configuration;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// An elevator, update for update as the cartridge's. Samus arms it by standing on the blocks it rests on; a press
/// of its way on its next turn starts the ride. It then moves each turn with Samus held above it until her own step
/// down meets the door of its shaft. In the room the ride reaches, the elevator there starts from where rides arrive,
/// with Samus on it, and comes back to rest before she is let go, still facing forward. One whose door the world's
/// layout leads nowhere, which the room walls up as it comes in, takes no ride: it would carry her into a shaft no door
/// leaves (#4941).
/// It lays the door of its shaft and the place play begins at on it (<see cref="Lays"/>), which a room's file does not place.
/// </summary>
/// <remarks>
/// It takes its turn among the enemies, and holds still through a door's passage. The ride itself is the session's
/// (<see cref="ElevatorJourney"/>). Its data names the timeline that shows it: "rest".
/// </remarks>
[ModOverridable]
public partial class Elevator : RoomObject, Rooms.ILaysThings, Engine.Core.ITakes<ElevatorJourney>, IStoodAtItsDoor
{
    /// <summary>The session's elevator's journey, handed as this is made.</summary>
    private ElevatorJourney _journey = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ElevatorJourney>.Take(ElevatorJourney service) => _journey = service;

    /// <summary>Whether it takes Samus down; otherwise up.</summary>
    [Export]
    public virtual bool GoesDown { get; set; }

    /// <summary>What the door of its shaft is called in the room; empty for an elevator with none.</summary>
    [Export]
    public virtual string WayOut { get; set; } = "";

    /// <summary>The room that door leads to, by its file.</summary>
    [Export]
    public virtual string LeadsToRoom { get; set; } = "";

    /// <summary>The door of that room it leads to, by its name there.</summary>
    [Export]
    public virtual string LeadsToExit { get; set; } = "";

    /// <summary>What the place on it is called where a game taken up here begins; empty for an elevator with none.</summary>
    [Export]
    public virtual string BeginsAt { get; set; } = "";

    /// <summary>The height in the room at which it stands as a ride arrives, in pixels.</summary>
    [Export]
    public virtual int ArrivesAtY { get; set; }

    /// <summary>The blocks it rests on, which Samus stands on to arm it: their rectangle in the room, in pixels.</summary>
    [Export]
    public virtual Rect2I RestsOn { get; set; }

    /// <summary>How far it moves each update of a ride, as a number of pixels.</summary>
    [Export]
    public virtual double Speed { get; set; } = 1.5;

    /// <summary>How far above it Samus's middle is held, in pixels.</summary>
    [Export]
    public virtual int HoldsSamusAbove { get; set; } = 26;

    /// <summary>The sound of it setting off, by name.</summary>
    [Export]
    public virtual string DepartureSound { get; set; } = "";

    /// <summary>The sound asked for as it comes to rest, by name.</summary>
    [Export]
    public virtual string RestSound { get; set; } = "";

    /// <summary>The width and height of the door of a shaft, in pixels.</summary>
    private static readonly Vector2I DoorSize = new(32, 16);

    /// <summary>How far the door of a shaft lies above where rides through it arrive, in pixels: of one that leads up, and of one that leads down.</summary>
    private const int UpperDoorAboveArrival = 24, LowerDoorAboveArrival = 80;

    /// <summary>Where Samus arriving through the door of a shaft is put, in pixels from its top left corner: of one that leads up, and of one that leads down.</summary>
    private static readonly Vector2I ArrivalAtUpperDoor = new(16, 40), ArrivalAtLowerDoor = new(16, -24);

    /// <summary>How far above the blocks it rests on the place play begins at is, in pixels.</summary>
    private const int BeginsAboveRest = 24;

    /// <summary>
    /// The door of its shaft (<see cref="WayOut"/>), across the shaft's end its way, and the place play begins at
    /// (<see cref="BeginsAt"/>), over the middle of the blocks it rests on with the view on the screen that place is on: both
    /// there whether or not the elevator is, as the way up from Green Brinstar's main shaft is when Samus comes in where the
    /// elevator is not.
    /// </summary>
    /// <param name="content">Not needed: neither has a definition.</param>
    /// <returns>What it lays in the room with it.</returns>
    public virtual IEnumerable<Rooms.LaidThing> Lays(ContentLibrary content)
    {
        if (WayOut.Length > 0)
        {
            yield return new Rooms.LaidThing(WayOut, Rooms.LaidPlace.AmongWaysOut, () => new Door
            {
                Position = new Vector2(((Node2D)this).Position.X - DoorSize.X / 2, ArrivesAtY - (GoesDown ? LowerDoorAboveArrival : UpperDoorAboveArrival)),
                Travel = GoesDown ? Door.Way.Down : Door.Way.Up,
                Size = DoorSize,
                LeadsToRoom = LeadsToRoom,
                LeadsToExit = LeadsToExit,
                ArrivalOffset = GoesDown ? ArrivalAtLowerDoor : ArrivalAtUpperDoor,
            });
        }

        if (BeginsAt.Length > 0)
        {
            var begins = new Vector2I(RestsOn.Position.X + RestsOn.Size.X / 2, RestsOn.Position.Y - BeginsAboveRest);
            yield return new Rooms.LaidThing(BeginsAt, Rooms.LaidPlace.Last,
                () => new EntryPoint { Position = begins, PlacesView = true, ViewAt = begins / SuperMetroid.RoomScreen * SuperMetroid.RoomScreen });
        }
    }

    /// <summary>The height in the room at which it rests, in whole pixels: where the room's scene has it.</summary>
    private int _restY;

    /// <summary>Whether its shaft has a door its way over it: none where the world's layout leads its door nowhere.</summary>
    private bool _shaftLeads;

    /// <summary>The timelines its data gives; none until that is read.</summary>
    private TimelineSet _timelines = TimelineSet.None;

    /// <inheritdoc/>
    public override bool ActsWithEnemies => true;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _timelines = TimelineSet.From(DataFile, Values.Timelines);
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _restY = Position.Y.Whole;
        ShowNoLook();
        // The room has taken out by now every door its layout leads nowhere, walled up (Room.WallUpExitsLeadingNowhere).
        Door.Way way = GoesDown ? Door.Way.Down : Door.Way.Up;
        int x = Position.X.Whole;
        _shaftLeads = Room.GetChildren().OfType<Door>().Any(door => door.Travel == way && door.Area.Left <= x && x < door.Area.Right);
        ElevatorJourney journey = _journey;
        if (journey.Status == ElevatorJourney.Stage.Arriving)
        {
            // A ride is arriving: it starts from where rides arrive, with Samus on it.
            Position = new PixelPosition(Position.X, Position.Y.WithWhole(ArrivesAtY));
            Hold(Room.Player);
            journey.SetDownAt(Room.Player.Position);
        }
        else
        {
            // Any other way into its room leaves no ride and no armed door.
            journey.End();
        }

        StepRestLook();
    }

    /// <summary>
    /// Whether a step down stopped over <paramref name="under"/>, the row of pixels beneath Samus's feet, met the
    /// blocks it rests on first: her blocks are tried from the left or from the right, and the first one met is the
    /// one she stands on.
    /// </summary>
    /// <param name="under">In the room, in pixels, as wide as her body.</param>
    /// <param name="fromLeft">Whether her blocks are tried from the left, and not from the right.</param>
    /// <returns>True where it met them first.</returns>
    public virtual bool IsStoodOn(PixelRect under, bool fromLeft)
    {
        if (under.Top < RestsOn.Position.Y || under.Top >= RestsOn.End.Y)
            return false;
        int first = fromLeft ? under.Left : under.Right - 1;
        int block = first - (((first % Block) + Block) % Block);
        return block >= RestsOn.Position.X && block < RestsOn.End.X;
    }

    /// <summary>How wide a block of the room is, in pixels.</summary>
    private const int Block = 16;

    /// <summary>FAST ELEVATORS (#3027), as Super Metroid Redux's are (<see cref="ElevatorPace"/>).</summary>
    [Configuration("Gameplay:FastElevators", Key = "PlaySettings:FastElevators", Order = 60, Group = "menu_group_quality_of_life", ChangesPlay = true)]
    [Configuration("Pace:FastElevators", Layout = "Modern", Order = 20, Group = "menu_group_rooms")]
    protected virtual partial bool FastElevators { get; }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        StepRestLook();
        GameSession session = Room.Session;
        ElevatorJourney journey = _journey;
        Player samus = Room.Player;
        var door = session.Mode as DoorTransitionMode;

        // A stand she made at its door as she last moved reaches it on its next turn of play.
        if (door is null)
            journey.TakeStand();

        // It holds still through a door's passage, and while there is no ride and its door is not armed.
        if (door is { PassageBegun: true } || (journey.Status == ElevatorJourney.Stage.None && !journey.DoorArmed))
            return;
        bool fast = Game.Settings.CartridgePlay.Allows(session, FastElevators);
        switch (journey.Status)
        {
            case ElevatorJourney.Stage.None:
                if (_shaftLeads)
                    WaitForPress(journey, samus);
                else
                    journey.Disarm();
                break;

            case ElevatorJourney.Stage.Leaving:
                MoveBy(ElevatorPace.Leaving(Speed, fast, journey.GoesDown, intoDoor: door is not null));
                Hold(samus);
                CarryDisplay(samus);
                break;

            case ElevatorJourney.Stage.Arriving:
                journey.BeginReturn();
                ReturnToRest(journey, samus, ElevatorPace.Arriving(Speed, fast));
                break;

            case ElevatorJourney.Stage.Returning:
                ReturnToRest(journey, samus, ElevatorPace.Arriving(Speed, fast));
                break;

            default:
                throw new InvalidOperationException($"Undefined stage {journey.Status} of an elevator's ride.");
        }
    }

    /// <summary>Its door armed, it starts the ride on a fresh press of its way; without one the door is disarmed.</summary>
    /// <param name="journey">The session's ride, which is begun or whose door is disarmed.</param>
    /// <param name="samus">Samus, whose press is read, and whose shots, bombs and charge are gone as the ride begins.</param>
    protected virtual void WaitForPress(ElevatorJourney journey, Player samus)
    {
        if (!samus.Input.WasPressed(GoesDown ? GameAction.Down : GameAction.Up))
        {
            journey.Disarm();
            return;
        }

        Sound(DepartureSound, "objects");
        Sound(Sounds.SpinJumpStop, "samus");
        samus.ChangeState(RidingElevatorState.Of(samus));

        // Every shot and bomb of hers is gone, and her charge with them, and the wait her shots and bombs share is over.
        // Each of her shot places keeps the part of a pixel of what held it, as when a room is left.
        var settling = (ISettlesForARide)samus;
        settling.KeepWhatShotPlacesHold();
        foreach (Projectile shot in Room.Projectiles.Where(projectile => projectile.Side == HitSide.Player).ToList())
            Room.Remove(shot);
        settling.ForgetCharge();
        // A shot's glow of her suit ends where it stands, and a full charge's pulse starts over.
        settling.EndShotGlow();
        samus.Weapons.SetWait(0);
        Hold(samus);
        journey.Begin(GoesDown);

        // The display rides with her from here, at the height it shows her at now.
        _shownBelowTop = samus.Position.Y.Whole - Room.Shown.CornerOf(Room.Camera).Y;
        CarryDisplay(samus);
    }

    /// <summary>
    /// How far below the display's standard top Samus is shown on the ride it takes her away on: the display is carried
    /// with her, so that she rides at an even height where the camera, which follows as the cartridge's does, holds
    /// still and then catches up (#5405, #5406). Null but on such a ride.
    /// </summary>
    private int? _shownBelowTop;

    /// <summary>
    /// How far below the camera's top the display's standard top is shown on the ride it receives: it comes evenly, over
    /// what is left of the ride, to where the room puts it, where the room would move it at once as the shaft's screens
    /// open and close (#5405, #5406). Null but on such a ride.
    /// </summary>
    private double? _shownShift;

    /// <summary>Carries the display with Samus on the ride that takes her away, at the height the ride shows her at.</summary>
    /// <param name="samus">Samus, where it holds her now.</param>
    protected virtual void CarryDisplay(Player samus)
    {
        if (_shownBelowTop is { } below)
            Room.Shown.CarryTopAt(samus.Position.Y.Whole - below);
    }

    /// <summary>
    /// Moves back toward where it rests by <paramref name="step"/>. One that takes her up receives her from above and stops once it is no higher
    /// than its rest; one that takes her down receives her from below and stops only once it is above its rest. It
    /// then stands at its rest, and she is let go.
    /// </summary>
    /// <param name="journey">The session's ride, ended as it comes to rest.</param>
    /// <param name="samus">Samus, held above it until then.</param>
    /// <param name="step">In pixels, either way as a positive number.</param>
    protected virtual void ReturnToRest(ElevatorJourney journey, Player samus, double step)
    {
        bool stillReturning;
        if (GoesDown)
        {
            MoveBy(-step);
            stillReturning = Position.Y.Whole >= _restY;
        }
        else
        {
            MoveBy(step);
            stillReturning = Position.Y.Whole < _restY;
        }

        ShownView shown = Room.Shown;
        if (stillReturning)
        {
            Hold(samus);

            // The display comes, evenly over what is left of the ride, to where the room puts it now.
            double left = Math.Max(1, Math.Ceiling(Math.Abs(Position.Y.Whole - _restY) / step));
            double shift = _shownShift ?? shown.Shift.Y;
            _shownShift = shift + (shown.Shift.Y - shift) / left;
            shown.CarryBelowCamera((int)Math.Round(_shownShift.Value));
            return;
        }

        shown.StopCarrying(Room.Camera);
        _shownShift = null;
        journey.End();
        Sound(RestSound, "objects");
        Position = new PixelPosition(Position.X, Position.Y.WithWhole(_restY));
        Hold(samus);

        // She is let go still facing forward, and stays so until she is turned: nothing turns her afresh, so she is
        // not lifted, though the body she rode in was not the front view's.
        samus.ChangeState(StandingForwardState.Of(samus, turns: false));
    }

    /// <summary>Moves it up or down, through whatever is there.</summary>
    /// <param name="pixels">Downward as a positive number, parts of a pixel among them.</param>
    protected virtual void MoveBy(double pixels) => Position = new PixelPosition(Position.X, Position.Y + Pixels.FromNumber(pixels));

    /// <summary>Puts Samus above it: over its middle, keeping what part of a pixel she had across, and at a whole pixel's height.</summary>
    /// <param name="samus">Samus, whose speed up or down is taken from her too.</param>
    protected virtual void Hold(Player samus)
    {
        samus.BeMovedTo(new PixelPosition(
            samus.Position.X.WithWhole(Position.X.Whole), Pixels.FromWhole(Position.Y.Whole - HoldsSamusAbove)));
        samus.BeStoppedUpOrDown();
    }

    /// <summary>Shows its timeline, where its data has one, and moves it on an update.</summary>
    protected virtual void StepRestLook()
    {
        if (!_timelines.Has("rest"))
            return;
        // Its first update is the first of its first picture's.
        if (ShownLook is null)
            ShowLook(_timelines.Get("rest"));
        StepLookWithNoCues();
    }
}
