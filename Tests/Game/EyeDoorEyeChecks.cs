using Engine.Actors.Components;
using Engine.Content;
using Engine.Tests;
using Engine.World;
using Game.Enemies;
using Godot;

namespace Game.Tests;

/// <summary>Checks of the eye that guards an eye door.</summary>
public sealed class EyeDoorEyeChecks
{
    /// <summary>
    /// An eye that faces right shows the pictures of one that faces left, mirrored about the middle of its door, its eye
    /// and the growth round it each one sprite (#5573).
    /// </summary>
    [Check]
    public void AnEyeThatFacesRightIsOneThatFacesLeftMirrored()
    {
        foreach ((string room, string entry, bool right) in new[]
        {
            ("rooms/brinstar/kraid_eye_door.room", "ToMiniKraid", false), ("rooms/maridia/the_precious.room", "ToColosseum", true),
        })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            EyeDoorEye eye = play.Enter(room, entry).GetNode<EyeDoorEye>("EyeDoorEye");
            play.Run(1);
            ActorVisual lid = eye.GetNode<ActorVisual>("Visual"), growth = eye.GetNode<ActorVisual>("Growth");
            Expect.Equal("enemies/eye_door_eye/{graphics}/eye_closed.png, enemies/eye_door_eye/{graphics}/growth_resting.png", $"{lid.Picture}, {growth.Picture}", room);
            Expect.Equal($"{right}, {right}", $"{lid.ShownMirrored}, {growth.ShownMirrored}", room);

            // The eye covers its two blocks and the growth its door's four, whichever way it faces.
            Expect.Equal(new Vector2(8, 16), lid.Position + lid.ShownMiddle, room);
            Expect.Equal(new Vector2(8, 16), growth.Position + growth.ShownMiddle, room);
        }
    }

    /// <summary>
    /// As it is destroyed it flashes to its door cleared, one drawing that lies the same way whichever way the eye faces:
    /// it is turned over beforehand for the eye that is mirrored.
    /// </summary>
    [Check]
    public void TheDoorClearedLiesTheSameWayOnBothSides()
    {
        const string cleared = "enemies/eye_door_eye/{graphics}/eye_clear.png";
        var steps = ContentLibrary.ForProject().Data<Rebirth.Values.Game.EyeDoorEyeValues>("enemies/eye_door_eye.json").Timelines!;
        Expect.Equal(string.Join(", ", steps["destroyed_left"].Steps.Select(step => $"{step.Picture} {step.Updates}")),
            string.Join(", ", steps["destroyed_right"].Steps.Select(step => $"{step.Picture} {step.Updates}")));
        Expect.True(steps["destroyed_left"].Steps.All(step => step.Turn is null), "the eye that faces left turns nothing");
        Expect.True(steps["destroyed_right"].Steps.All(step => step.Turn == (step.Picture == cleared ? (int?)PictureTurn.FlipX : null)),
            "the eye that faces right turns its door cleared over, and nothing else");
        Expect.True(steps["destroyed_right"].Steps.Any(step => step.Picture == cleared), "it shows its door cleared");
    }
}
