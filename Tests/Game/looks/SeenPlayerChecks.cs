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

    /// <summary>
    /// A look is given the pictures of the player's body in the order they are drawn, each where it is drawn: one behind her, her own
    /// and one in front; and neither one that is hidden nor one that shows nothing.
    /// </summary>
    [Check]
    public void ALookIsGivenThePicturesOfThePlayersBodyInTheOrderDrawnAndNoneHidden()
    {
        using ModPlaying play = Playing("for _, picture in self:room():player():pictures() do self:pen('asked'):picture_seen(picture) end");
        (Room room, Node2D body, ActorVisual own) = Entered(play);
        ActorVisual behind = Add(room, body, own, new Vector2I(-40, 3)), front = Add(room, body, own, new Vector2I(40, -5));
        body.MoveChild(behind, 0);
        Add(room, body, own, new Vector2I(80, 0)).Visible = false;
        body.AddChild(new ActorVisual());
        play.Session.DrawLooks();

        Expect.Equal(string.Join("\n", new[] { behind, own, front }.Select(visual => PlaceOf(visual, room))), string.Join("\n", Drawn(room).Select(drawn => drawn.To)));

        front.Visible = false;
        play.Session.DrawLooks();
        Expect.Equal(string.Join("\n", new[] { behind, own }.Select(visual => PlaceOf(visual, room))), string.Join("\n", Drawn(room).Select(drawn => drawn.To)));
    }

    /// <summary>
    /// A part of a picture is drawn from that part of it, as the game shows it, where the game draws that part, at its own size and
    /// in the tint set.
    /// </summary>
    [Check]
    public void APartOfAPictureSeenIsDrawnWhereTheGameDrawsThatPart()
    {
        using ModPlaying play = Playing("""
            local pen = self:pen('asked')
            pen:tint(0.25, 0.5, 0.75, 0.5)
            pen:picture_seen_part(self:room():player():pictures()[1], 3, 5, 7, 4)
            """);
        (Room room, _, ActorVisual own) = Entered(play);
        play.Session.DrawLooks();

        (Rect2 to, Rect2 from, Texture2D picture, Color tint) = Drawn(room).Single();
        Expect.Equal(new Rect2(3, 5, 7, 4), from);
        Expect.Equal(new Rect2(PlaceOf(own, room).Position + new Vector2(3, 5), new Vector2(7, 4)), to);
        Expect.Equal(SeenPicture.Of(own, room)!.Shown.Texture.GetInstanceId(), picture.GetInstanceId());
        Expect.Equal(new Color(0.25f, 0.5f, 0.75f, 0.5f), tint);
    }

    /// <summary>
    /// A part of a picture drawn mirrored is counted from the left of it as the game shows it, not as its file has it: the pixels
    /// at the part are the mirrored picture's own.
    /// </summary>
    [Check]
    public void APartOfAMirroredPictureIsThatPartOfItAsItIsShown()
    {
        using ModPlaying play = Playing("self:pen('asked'):picture_seen_part(self:room():player():pictures()[1], 3, 5, 7, 4)");
        (Room room, _, ActorVisual own) = Entered(play);
        Image plain = SeenPicture.Of(own, room)!.Shown.Texture.GetImage();
        own.Mirror(!own.ShownMirrored);
        play.Session.DrawLooks();

        (Rect2 to, Rect2 from, Texture2D picture, _) = Drawn(room).Single();
        Expect.Equal(new Rect2(3, 5, 7, 4), from);
        Expect.Equal(new Rect2(PlaceOf(own, room).Position + new Vector2(3, 5), new Vector2(7, 4)), to);
        Image shown = picture.GetImage();
        plain.FlipX();
        Expect.True(shown.GetData().SequenceEqual(plain.GetData()), "the pen's picture is the plain one mirrored");
        plain.FlipX();
        Expect.False(shown.GetData().SequenceEqual(plain.GetData()), "her picture is not the same mirrored, which would show nothing");
    }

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

    /// <summary>Puts one more visual of the picture <paramref name="own"/> shows on her body, last.</summary>
    /// <param name="room">The room, whose library the picture is read from.</param>
    /// <param name="body">What holds the visuals of her body.</param>
    /// <param name="own">The visual of her own picture.</param>
    /// <param name="offset">Where its picture lies from her middle.</param>
    private static ActorVisual Add(Room room, Node2D body, ActorVisual own, Vector2I offset)
    {
        var added = new ActorVisual { PictureOffset = offset };
        body.AddChild(added);
        added.Bind(room.Content);
        added.Show(own.Picture);
        return added;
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

    /// <summary>What the look's pen drew this frame, in order: where, from which part of which picture, and in which tint.</summary>
    /// <param name="room">The room the look is of.</param>
    private static IReadOnlyList<(Rect2 To, Rect2 From, Texture2D Picture, Color Tint)> Drawn(Room room)
    {
        LookPen pen = room.FindChildren("asked", recursive: true, owned: false).OfType<LookPen>().Single();
        var drawn = (System.Collections.IEnumerable)typeof(LookPen).GetField("_drawn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(pen)!;
        static T Of<T>(object each, string name) => (T)each.GetType().GetProperty(name)!.GetValue(each)!;
        return [.. drawn.Cast<object>().Select(each => (Of<Rect2>(each, "To"), Of<Rect2>(each, "From"), Of<Texture2D>(each, "Picture"), Of<Color>(each, "Tint")))];
    }
}
