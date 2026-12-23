using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Rooms.Crateria;
using Godot;
using Rebirth.Values;
using Rebirth.Values.Game;

namespace Game.Tests.Glitches;

/// <summary>What the hall of the golden statue at the way into Tourian shows: each guardian one whole figure, and each spark one drawing.</summary>
public sealed class StatueHallPictureChecks
{
    /// <summary>The hall's data file.</summary>
    private const string HallFile = "rooms/tourian_statue_hall.json";

    /// <summary>
    /// Kraid's and Draygon's figures, which the cartridge draws in the picture behind the room, are each whole in every
    /// look, with every pixel the cartridge's tiles draw in that figure's own palette: 3,414 for Kraid and 3,189 for Draygon,
    /// and nine more of Draygon's while the eyes still glow (#5570).
    /// </summary>
    [Check]
    public void TheGuardiansBehindTheRoomAreWholeFiguresInEveryLook()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        Dictionary<string, StatueData> statues = content.Data<StatueHallData>(HallFile).Statues;
        foreach ((string guardian, int glowing, int letGo) in new[] { ("kraid", 3414, 3414), ("draygon", 3198, 3189) })
        {
            StatueData statue = statues[guardian];
            foreach (string look in new[] { statue.Bright, statue.Dim, statue.Dark })
                Expect.Equal(glowing, Drawn(content, look), look);
            foreach (string look in new[] { statue.Released, statue.Grey })
                Expect.Equal(letGo, Drawn(content, look), look);
            Expect.Equal((statue.Offset.X, statue.Offset.Y), (statue.GreyOffset.X, statue.GreyOffset.Y), $"{guardian}: the grey lies over what it greys");
        }
    }

    /// <summary>A spark is one drawing, which its timeline turns over left for right, then half round, then top for bottom.</summary>
    [Check]
    public void ASparkIsOneDrawingTurned()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        foreach ((string guardian, StatueData statue) in content.Data<StatueHallData>(HallFile).Statues)
        {
            List<TimelineStepData> steps = content.Data<TimelineData>(statue.Particle).Steps;
            Expect.Equal(1, steps.Select(step => step.Picture).Distinct().Count(), $"{guardian}: its sparks' pictures");
            Expect.Equal("0 for 3, 1 for 3, 3 for 3, 2 for 3", string.Join(", ", steps.Select(step => $"{step.Turn ?? 0} for {step.Updates}")), $"{guardian}: its sparks' turns");
        }
    }

    /// <summary>The soul that rises from a guardian is the same for all four: one timeline, of its mouth closed and open for 8 updates each.</summary>
    [Check]
    public void TheFourGuardiansHaveOneSoul()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        foreach ((string guardian, StatueData statue) in content.Data<StatueHallData>(HallFile).Statues)
            Expect.Equal("rooms/tourian_statue_hall/soul.json", statue.Soul, guardian);
        TimelineData soul = content.Data<TimelineData>("rooms/tourian_statue_hall/soul.json");
        const string mouth = "rooms/tourian_statue_hall/soul/projectile_tourian_statue_soul_mouth_";
        Expect.Equal($"{mouth}closed.png for 8, {mouth}open.png for 8", string.Join(", ", soul.Steps.Select(step => $"{step.Picture} for {step.Updates}")));
        Expect.Equal("-8, -8", $"{soul.Offset?.X}, {soul.Offset?.Y}", "where it lies from the eyes it leaves");
    }

    /// <summary>
    /// The statue lies in the layer behind the room, which has no picture of its own: a shake that throws the backdrops
    /// throws the whole statue, and one that throws the tiles alone leaves it still.
    /// </summary>
    [Check]
    public void TheWholeStatueIsThrownAsTheBackdropsAre()
    {
        using var play = new GlitchPlay("rooms/crateria/statues.room", PixelPosition.FromWhole(64, 160), Facing.Right);
        var hall = play.Room.GetNode<TourianStatueHall>("StatueHall");
        Node2D statue = play.Room.GetNode<Node2D>("Statue");
        Expect.Equal("", play.Room.GetNode<Backdrop>("Backdrop").Picture);
        foreach (string figure in new[] { "Kraid", "KraidGrey", "Draygon", "DraygonGrey" })
        {
            ActorVisual visual = statue.GetNode<ActorVisual>(figure);
            Expect.Equal((RoomDepth.BehindRoom, false), (visual.ZIndex, visual.ZAsRelative), figure);
        }

        float ShownAt()
        {
            play.Step();
            hall._Process(0);
            return statue.Position.Y;
        }

        Expect.Equal(0f, ShownAt(), "nothing shakes");
        play.Room.SustainShake(2, 32, ShakeWay.Down, ShakeReach.TilesAndBackdrops);
        Expect.Equal(2f, Math.Abs(ShownAt()), "the tiles and the backdrops shake");
        play.Room.SustainShake(2, 32, ShakeWay.Down, ShakeReach.Tiles);
        Expect.Equal(0f, ShownAt(), "the tiles alone shake");
    }

    /// <summary>How many pixels a picture draws.</summary>
    /// <param name="content">The library it is read from.</param>
    /// <param name="picture">The picture's path in the asset tree.</param>
    private static int Drawn(ContentLibrary content, string picture)
    {
        Image image = ContentLibrary.PixelsOf(content.LoadTexture(picture));
        int drawn = 0;
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                if (image.GetPixel(x, y).A > 0)
                    drawn++;
            }
        }

        return drawn;
    }
}
