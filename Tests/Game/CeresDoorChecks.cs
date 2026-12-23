using Engine.Actors.Components;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Tests;

/// <summary>Checks of the Ceres station's sliding doors.</summary>
public sealed class CeresDoorChecks
{
    /// <summary>A door that faces left shows the pictures of one that faces right, drawn facing right, mirrored (#5511).</summary>
    [Check]
    public void ADoorThatFacesLeftIsOneThatFacesRightMirrored()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/ceres/ceres_ridley_hallway.room", "ToDeadScientist");
        Barrier right = room.GetNode<Barrier>("CeresDoor"), left = room.GetNode<Barrier>("CeresDoor2");
        Expect.Equal("objects/ceres_door_right.json, objects/ceres_door_left.json", $"{right.DataFile}, {left.DataFile}");
        Expect.Equal(Vector2.One, right.GetNode<ActorVisual>("Visual").Scale);
        Expect.Equal(new Vector2(-1, 1), left.GetNode<ActorVisual>("Visual").Scale);
        foreach (string timeline in new[] { "closed", "opening", "open", "closing" })
            Expect.Equal(Shown(right, timeline), Shown(left, timeline), timeline);
    }

    /// <summary>The door of Ridley's room shows the pictures of the station's other doors that face right, where they show them (#5511).</summary>
    [Check]
    public void TheDoorOfRidleysRoomShowsTheOtherDoorsPictures()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/ceres/ceres_ridley_hallway.room", "ToDeadScientist");
        Barrier other = room.GetNode<Barrier>("CeresDoor");
        Vector2I lies = other.GetNode<ActorVisual>("Visual").PictureOffset;
        string[] timelines = ["closed", "opening", "open", "closing"];
        string[] shown = [.. timelines.Select(timeline => Shown(other, timeline))];
        room = play.Enter("rooms/ceres/ceres_ridley.room", "CeresRidley");
        Barrier ridleys = room.GetNode<Barrier>("RidleyRoomDoor");
        Expect.Equal("objects/ceres_ridley_room_door.json", ridleys.DataFile);
        Expect.Equal(lies, ridleys.GetNode<ActorVisual>("Visual").PictureOffset);
        for (int each = 0; each < timelines.Length; each++)
            Expect.Equal(shown[each], Shown(ridleys, timelines[each]), timelines[each]);
    }

    /// <summary>What a door shows as one of its timelines plays: each step's picture, and for how many updates.</summary>
    /// <param name="door">The door.</param>
    /// <param name="timeline">The timeline's name.</param>
    private static string Shown(Barrier door, string timeline) =>
        string.Join(", ", door.Values.Timelines![timeline].Steps.Select(step => $"{step.Picture} {step.Updates}"));
}
