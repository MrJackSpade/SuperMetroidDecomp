using Engine.Actors.Components;
using Engine.Looks;
using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests.Looks;

/// <summary>
/// What any mod's look is given to draw the player from (#5311): the pictures she shows now (<c>player:pictures</c>), and a part
/// of a picture drawn where the game draws it (<c>pen:picture_seen_part</c>), each asked for by a look's own code.
/// </summary>
public sealed class SeenPlayerChecks
{
    /// <summary>A look with one pen, whose code each check gives.</summary>
    private const string Data = """{ "of": "rooms", "pens": { "asked": { "depth": "overlay" } }, "code": "looks/probe/look.luau" }""";

    /// <summary>The charge at her cannon is among her pictures, all it shows: its glow and both its rings of sparks, over her body.</summary>
    [Check]
    public void ThePicturesOfThePlayerHoldTheWholeOfHerCharge()
    {
        using ModPlaying play = Playing("");
        (Room room, _, ActorVisual own) = Entered(play);
        ActorVisual[] charge = [.. room.Player.GetNode("Flare").GetChildren().OfType<ActorVisual>().Where(part => part.Name != "GrappleGlow")];
        Expect.Equal("FastSparks SlowSparks Glow", string.Join(" ", charge.Select(part => part.Name)));
        foreach (ActorVisual part in charge)
        {
            part.PictureOffset = new Vector2I(20 * (1 + Array.IndexOf(charge, part)), 0);
            part.Bind(room.Content);
            part.Show(own.Picture);
            part.Visible = true;
        }

        Expect.Equal(string.Join("\n", charge.Prepend(own).Select(visual => PlaceOf(visual, room))), string.Join("\n", new SeenPlayer(room).Pictures.Select(picture => picture.Place)));
    }

    /// <summary>A game with a look whose <c>draw</c> does <paramref name="draw"/>.</summary>
    /// <param name="draw">The Luau the look draws with.</param>
    private static ModPlaying Playing(string draw) =>
        new(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, $"return {{ draw = function(self) {draw} end }}", Data));

    /// <summary>A room entered, the node that holds the visuals of Samus's body in it, and the one that shows her own picture, the only one shown.</summary>
    /// <param name="play">The game.</param>
    private static (Room Room, Node2D Body, ActorVisual Own) Entered(ModPlaying play)
    {
        Room room = play.Enter("rooms/brinstar/skree_boost.room", "ToRedTower");
        play.Run(2);
        Node2D body = room.Player.GetNode<Node2D>("Visual");
        ActorVisual own = body.GetNode<ActorVisual>("Picture");
        Expect.True(own.ShownPicture is not null && own.IsVisibleInTree(), "she shows her picture");
        foreach (ActorVisual other in body.GetChildren().OfType<ActorVisual>().Where(visual => visual != own))
            other.Visible = false;
        return (room, body, own);
    }

    /// <summary>Where <paramref name="visual"/> draws its picture in the room, worked out from where it stands and its offset.</summary>
    /// <param name="visual">A visual that shows a picture.</param>
    /// <param name="room">The room.</param>
    private static Rect2 PlaceOf(ActorVisual visual, Room room)
    {
        Vector2 size = visual.ShownPicture!.GetSize(), at = room.ToLocal(visual.GlobalPosition);
        float left = visual.ShownMirrored ? -(visual.ShownOffset.X + size.X) : visual.ShownOffset.X;
        return new Rect2(Mathf.Floor(at.X + left), Mathf.Floor(at.Y + visual.ShownOffset.Y), size);
    }
}
