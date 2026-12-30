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
/// The view and the scroll: squaring the view, where it is set up and comes to rest, and each update's move of it and of Samus.
/// </content>
public partial class DoorTransitionMode
{
    /// <summary>
    /// Brings the view a pixel nearer a screen's boundary across the door's way of travel: a view past the middle of
    /// its screen moves on to the next, one before it back to its own. True when it already stood on one.
    /// </summary>
    private bool ViewIsSquare()
    {
        bool alignsAcross = _way is Door.Way.Down or Door.Way.Up;
        Camera camera = Session.Camera;
        int coordinate = alignsAcross ? camera.Left : camera.Top;
        int within = ((coordinate % SuperMetroid.RoomScreen) + SuperMetroid.RoomScreen) % SuperMetroid.RoomScreen;
        if (within == 0)
            return true;

        // A pixel an update, or two with VARIA's fast doors (#3025), never past the screen's edge.
        bool onward = within >= SuperMetroid.RoomScreen / 2;
        int step = Math.Min(FastDoors ? 2 : 1, onward ? SuperMetroid.RoomScreen - within : within);
        int moved = coordinate + (onward ? step : -step);
        camera.MoveTo(alignsAcross ? moved : camera.Left, alignsAcross ? camera.Top : moved);
        _playing.Room.ShowNow();
        return false;
    }

    /// <summary>Where the view comes to rest in the next room: on the screen Samus arrives in, a little lower for a door going up.</summary>
    private Vector2I RestingView => new(_toScreen.X * SuperMetroid.RoomScreen, _toScreen.Y * SuperMetroid.RoomScreen + (_way == Door.Way.Up ? _pace.UpwardViewSnap : 0));

    /// <summary>Where the view stands as the next room's scroll is set up, from the screen the door leads to.</summary>
    /// <remarks>
    /// The cartridge sets the scroll up a screen back across, the play area's height back down, and a screen and a pixel
    /// less back up, and takes the first step there across and up ($80:AD4A to $80:ADC8).
    /// </remarks>
    private Vector2I SetupView => new Vector2I(_toScreen.X * SuperMetroid.RoomScreen, _toScreen.Y * SuperMetroid.RoomScreen) + _way switch
    {
        Door.Way.Right => new Vector2I(-(SuperMetroid.RoomScreen - _viewStep), 0),
        Door.Way.Left => new Vector2I(SuperMetroid.RoomScreen - _viewStep, 0),
        Door.Way.Down => new Vector2I(0, -_pace.ScrollDown),
        Door.Way.Up => new Vector2I(0, SuperMetroid.RoomScreen - 1 - _viewStep),
        _ => throw new InvalidOperationException($"Undefined way {_way} through a door."),
    };

    /// <summary>
    /// How many steps the scroll takes, the two of the update that loads the room among them: as many as cover a screen
    /// across or the play area down, but the one taken as the scroll is set up across and up. At the cartridge's four
    /// pixels, 63, 56 and 55 ($80:AEB6, $80:AF7D, $80:B02A).
    /// </summary>
    private int MovingUpdates => _way switch
    {
        Door.Way.Right or Door.Way.Left => SuperMetroid.RoomScreen / _viewStep - 1,
        Door.Way.Down => _pace.ScrollDown / _viewStep,
        Door.Way.Up => _pace.ScrollDown / _viewStep - 1,
        _ => throw new InvalidOperationException($"Undefined way {_way} through a door."),
    };

    /// <summary>One update's move of the view along the door's way.</summary>
    private Vector2I ViewStepAlong => _way switch
    {
        Door.Way.Right => new Vector2I(_viewStep, 0),
        Door.Way.Left => new Vector2I(-_viewStep, 0),
        Door.Way.Down => new Vector2I(0, _viewStep),
        Door.Way.Up => new Vector2I(0, -_viewStep),
        _ => throw new InvalidOperationException($"Undefined way {_way} through a door."),
    };

    /// <summary>Samus moved by one update of the scroll, along the door's way at the door's speed.</summary>
    /// <param name="from">Where she is before it.</param>
    private PixelPosition Stepped(PixelPosition from) => _way switch
    {
        Door.Way.Right => new PixelPosition(from.X + _samusStep, from.Y),
        Door.Way.Left => new PixelPosition(from.X - _samusStep, from.Y),
        Door.Way.Down => new PixelPosition(from.X, from.Y + _samusStep),
        Door.Way.Up => new PixelPosition(from.X, from.Y - _samusStep),
        _ => throw new InvalidOperationException($"Undefined way {_way} through a door."),
    };

    /// <summary>One update of the scroll: the view and Samus each move along the door's way.</summary>
    /// <param name="samus">Samus, carried a step of the door's own.</param>
    private void Scroll(Samus samus)
    {
        _view += ViewStepAlong;
        Session.Camera.MoveTo(_view.X, _view.Y);

        // The display goes from where it stood in the room left to where it will stand in the next, step by step
        // with the scroll.
        _scrolled++;
        Session.Shown.Hold(_fromShift + (_toShift - _fromShift) * _scrolled / MovingUpdates);
        samus.Position = Stepped(samus.Position);
        if (_way is Door.Way.Right or Door.Way.Left)
            _stoodAtX = samus.Position.X.Whole;
        else
            _stoodAtY = samus.Position.Y.Whole;
    }

    private static int WithinScreen(int pixel) => ((pixel % SuperMetroid.RoomScreen) + SuperMetroid.RoomScreen) % SuperMetroid.RoomScreen;

    /// <summary>A place in the second block of its screen is moved on past that block's end.</summary>
    /// <param name="pixel">The place across or down the room, in whole pixels; any other is given back as it is.</param>
    private static int OffNearEdge(int pixel) =>
        WithinScreen(pixel) / Block == 1 ? pixel - pixel % Block + Block - 1 + HalfBlock : pixel;

    /// <summary>A place in the fifteenth block of its screen is moved back before that block's start.</summary>
    /// <param name="pixel">The place across the room, in whole pixels; any other is given back as it is.</param>
    private static int OffFarEdge(int pixel) =>
        WithinScreen(pixel) / Block == 14 ? pixel - pixel % Block - HalfBlock : pixel;
}
