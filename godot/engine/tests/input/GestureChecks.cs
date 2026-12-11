using Engine.Input;
using Godot;

namespace Engine.Tests.Input;

/// <summary>
/// A finger let go on a touch screen is the pointer's too (#4836, #4837, #4838): soon and hardly moved, a tap that presses
/// where it let go; moved far, a swipe the way it moved most; held long, neither. A swipe asks for the menus' direction
/// that way.
/// </summary>
public sealed class GestureChecks
{
    [Check]
    public void AShortTouchHardlyMovedIsATapWhereItLetGo()
    {
        var devices = new DeviceInputSource();
        try
        {
            Touch(devices, 0, new Vector2(100, 100), down: true);
            devices.TakePointer();
            Drag(devices, 0, new Vector2(103, 101));
            Touch(devices, 0, new Vector2(103, 101), down: false);
            Pointer pointer = devices.TakePointer();
            Expect.True(pointer.Pressed, "the tap presses");
            Expect.True(pointer.Tapped, "the press is a tap");
            Expect.Equal(new Vector2I(103, 101), pointer.At, "where it let go");
            Expect.Equal(Swipe.None, pointer.Swiped, "it is no swipe");
        }
        finally
        {
            devices.Free();
        }
    }

    [Check]
    public void AFingerMovedFarIsASwipeTheWayItMovedMost()
    {
        var devices = new DeviceInputSource();
        try
        {
            foreach ((Vector2 to, Swipe way) in new[] { (new Vector2(110, 60), Swipe.Up), (new Vector2(95, 140), Swipe.Down), (new Vector2(60, 110), Swipe.Left), (new Vector2(140, 90), Swipe.Right) })
            {
                Touch(devices, 0, new Vector2(100, 100), down: true);
                devices.TakePointer();
                Drag(devices, 0, (new Vector2(100, 100) + to) / 2);
                Touch(devices, 0, to, down: false);
                Pointer pointer = devices.TakePointer();
                Expect.Equal(way, pointer.Swiped, $"swiped to {to}");
                Expect.False(pointer.Pressed, "a swipe presses nothing");
            }
        }
        finally
        {
            devices.Free();
        }
    }

    [Check]
    public void AFingerHeldLongIsNeitherATapNorASwipe()
    {
        var devices = new DeviceInputSource();
        try
        {
            Touch(devices, 0, new Vector2(100, 100), down: true);
            for (int update = 0; update < 60; update++)
                devices.TakePointer();
            Touch(devices, 0, new Vector2(100, 100), down: false);
            Pointer pointer = devices.TakePointer();
            Expect.False(pointer.Pressed, "a long press presses nothing as it lets go");
            Expect.Equal(Swipe.None, pointer.Swiped, "nor swipes");
        }
        finally
        {
            devices.Free();
        }
    }

    [Check]
    public void ASwipeAsksForTheMenusDirectionThatWay()
    {
        var swiped = new GameInput([], [], pointer: Pointer.None with { Swiped = Swipe.Up });
        Expect.True(swiped.WasAsked(GameAction.MenuUp), "swiped up asks for up");
        Expect.False(swiped.WasAsked(GameAction.MenuDown), "and not down");
        Expect.True(new GameInput([GameAction.MenuLeft], [GameAction.MenuLeft]).WasAsked(GameAction.MenuLeft), "a press asks as ever");
    }

    private static void Touch(DeviceInputSource devices, int finger, Vector2 at, bool down) =>
        devices._Input(new InputEventScreenTouch { Index = finger, Position = at, Pressed = down });

    private static void Drag(DeviceInputSource devices, int finger, Vector2 at) =>
        devices._Input(new InputEventScreenDrag { Index = finger, Position = at });
}
