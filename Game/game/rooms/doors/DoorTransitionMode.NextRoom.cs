using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game;

/// <content>
/// The next room: its setting up with Samus in it, and its enemies' setting up.
/// </content>
public partial class DoorTransitionMode
{
    /// <summary>
    /// Sets the next room up with Samus in it, and takes the scroll's first two steps: the one taken while the room
    /// loaded, and this update's own. She arrives where the scroll's setup puts her: the first step of the scroll
    /// taken from where she stood (not for a door going down), her place within her screen kept at the view's setup
    /// place, fractions and all. An elevator that receives a ride puts her above it as the room is set up, and
    /// after the scroll's first step she is put back there, at a whole pixel's height, to be carried on from it.
    /// </summary>
    /// <param name="samus">Samus, who enters the next room with the speed and the facing she has.</param>
    private void Load(Samus samus)
    {
        PixelPosition moved = _way == Door.Way.Down ? _sourceSamus : Stepped(_sourceSamus);
        Vector2I setup = SetupView;
        int across = WithinScreen(moved.X.Whole);
        if (_sandRange is { } sand)
            across = Math.Clamp(across, sand.Least, sand.Most);
        var rebased = new PixelPosition(moved.X.WithWhole(setup.X + across), moved.Y.WithWhole(setup.Y + WithinScreen(moved.Y.Whole)));
        (_stoodAtX, _stoodAtY) = (rebased.X.Whole, rebased.Y.Whole);

        // A ride that was leaving the room arrives in the next.
        ElevatorJourney journey = _journey;
        journey.PassDoor();
        var entry = new RoomEntry(_toExit, samus.Velocity, samus.Facing) { At = rebased, KeepsView = true, EnemiesEnterLater = true };

        // The screen of the room left stays in sight where it was, as the scroll begins.
        string left = _playing.Room.Place.Area;
        if (_showsTilesThrough)
            Lit.KeepScreenOf(_playing.Room, _fromShift);
        _scrollBeganAt = setup + KeptScreenOffset;
        _playing.ChangeRoom(_toRoom, entry);

        // A door into another area that exchanges the explored maps does so with the next room loaded, before it plays.
        string entered = _playing.Room.Place.Area;
        if (_exchangesExploredMaps && entered != left)
            _keptMaps.PassDoor(left, entered);
        Lit.ShowTilesOf(_playing.Room);
        samus.Position = rebased;
        _view = setup;
        _toShift = Session.Shown.ShiftFor(new PixelRect(RestingView.X, RestingView.Y, Session.Camera.Width, Session.Camera.Height), Session.Camera.LowerRest);
        _scrolled = 0;
        _scrollLeft = MovingUpdates;
        _enemiesSetUp = false;
        Scroll(samus);
        if (_turnIn == 0 && _enemiesIn == 0)
            SetUpEnemies(samus);
        Scroll(samus);
        _scrollLeft -= 2;
        _fadeSteps = 0;
        _playing.Room.ShowNow();
    }

    /// <summary>
    /// Sets up the enemies of the room the door led to, which was set up without them: they enter it now. A ride
    /// that was leaving the room left arrives with them: its elevator puts Samus above it, and the scroll carries
    /// her on from that place.
    /// </summary>
    /// <param name="samus">Samus, moved only by an elevator that receives her.</param>
    private void SetUpEnemies(Samus samus)
    {
        _playing.Room.BringInEnemies();
        if (_journey.TakeSetDownPlace() is { } place)
            samus.Position = new PixelPosition(samus.Position.X.WithWhole(place.X.Whole), Pixels.FromWhole(place.Y.Whole));
        _enemiesSetUp = true;
    }
}
