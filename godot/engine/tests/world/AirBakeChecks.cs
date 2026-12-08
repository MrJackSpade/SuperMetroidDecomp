using Engine.Collision;
using Engine.Shared;
using Engine.Tests.Collision;
using Engine.World;
using Godot;

namespace Engine.Tests.World;

/// <summary>
/// The light that stands still, baked for the room's air (#4715): made again on the update anything it is made from
/// changes and on no other, cut into pieces no more lights meet than Godot lights an item with, and its lights no longer
/// shown in the air by Godot's loop. Checks run headless, where nothing is drawn, so they check what is decided.
/// </summary>
public sealed class AirBakeChecks
{
    private static readonly Hit Shot = new(1, HitSide.Player, new HitKind("shot"));

    [Check]
    public void TheSameInputsAskForNoBakeAndEachThingABakeIsMadeFromAsksForOneWhenItChanges()
    {
        var bake = new AirBake();
        var outline = new OccluderPolygon2D();
        var reshaped = new OccluderPolygon2D();
        try
        {
            StillLight lamp = Lamp(100);
            var cap = new AirBake.Blocker(outline, Transform2D.Identity.Translated(new Vector2(16, 32)), 1 | 8);
            AirBake.Inputs first = Made(4, Transform2D.Identity, 1, [lamp, Lamp(228)], [cap]);
            Expect.True(bake.Wants(first));
            Expect.False(bake.Wants(Made(4, Transform2D.Identity, 1, [lamp, Lamp(228)], [cap])));

            // Each change asks for a bake once, and the same again asks for none.
            AirBake.Inputs[] changes =
            [
                // The display's scale.
                Made(5, Transform2D.Identity, 1, [lamp, Lamp(228)], [cap]),
                // The room shown turned.
                Made(5, new Transform2D(Mathf.Pi, new Vector2(64, 32)), 1, [lamp, Lamp(228)], [cap]),
                // The rock's shadows cast again: a block broken or grown back.
                Made(5, new Transform2D(Mathf.Pi, new Vector2(64, 32)), 2, [lamp, Lamp(228)], [cap]),
                // The liquid's surface moves its lamp.
                Made(5, new Transform2D(Mathf.Pi, new Vector2(64, 32)), 2, [lamp with { At = lamp.At + Vector2.Up }, Lamp(228)], [cap]),
                // A heat glow's softening finished, its picture drawn again in place.
                Made(5, new Transform2D(Mathf.Pi, new Vector2(64, 32)), 2, [lamp with { At = lamp.At + Vector2.Up, PictureMade = 1 }, Lamp(228)], [cap]),
                // A glow's effect ends, and its light with it.
                Made(5, new Transform2D(Mathf.Pi, new Vector2(64, 32)), 2, [lamp with { At = lamp.At + Vector2.Up, PictureMade = 1 }], [cap]),
                // A door's cap opens: what stopped light is off.
                Made(5, new Transform2D(Mathf.Pi, new Vector2(64, 32)), 2, [lamp with { At = lamp.At + Vector2.Up, PictureMade = 1 }], []),
                // It closes, somewhere else.
                Made(5, new Transform2D(Mathf.Pi, new Vector2(64, 32)), 2, [lamp with { At = lamp.At + Vector2.Up, PictureMade = 1 }], [cap with { At = Transform2D.Identity }]),
                // Its shape changes.
                Made(5, new Transform2D(Mathf.Pi, new Vector2(64, 32)), 2, [lamp with { At = lamp.At + Vector2.Up, PictureMade = 1 }], [cap with { At = Transform2D.Identity, Polygon = reshaped }]),
            ];
            foreach (AirBake.Inputs change in changes)
            {
                Expect.True(bake.Wants(change));
                Expect.False(bake.Wants(change with { Lights = [.. change.Lights], Blockers = [.. change.Blockers] }));
            }
        }
        finally
        {
            bake.Free();
        }
    }

    [Check]
    public void APlaceMoreThanFifteenStillLightsMeetIsCutIntoPiecesOfFifteenOrFewerThatCoverTheRoom()
    {
        // The Main Hall's length, with a lamp every 128 pixels each lighting some 435 about it.
        var room = new Rect2(0, 0, 2048, 768);
        Rect2[] lights = [.. Enumerable.Range(0, 16).Select(at => new Rect2(at * 128 - 217, 400, 435, 435))];
        // Lamps along the length overlap up to four deep; eleven more stacked over one place make 27 in the room and at
        // most 15 over any pixel, so the room must be cut.
        Rect2[] stacked = [.. lights, .. Enumerable.Range(0, 11).Select(at => new Rect2(900 + at, 100, 435, 435))];
        List<Rect2> pieces = AirBake.Pieces(room, stacked);
        Expect.True(pieces.Count > 1);
        foreach (Rect2 piece in pieces)
            Expect.True(stacked.Count(light => light.Intersects(piece)) <= AirBake.MostLights, $"{piece}");
        Expect.Equal(room.Area, pieces.Sum(piece => piece.Area));
        for (int one = 0; one < pieces.Count; one++)
        {
            for (int other = one + 1; other < pieces.Count; other++)
                Expect.False(pieces[one].Intersects(pieces[other]), $"{pieces[one]} {pieces[other]}");
        }
    }

    [Check]
    public void APieceSixteenStillLightsMeetThatCannotBeCutThrows()
    {
        Rect2[] lights = [.. Enumerable.Range(0, 16).Select(_ => new Rect2(0, 0, 64, 64))];
        Expect.Throws<InvalidOperationException>(() => AirBake.Pieces(new Rect2(0, 0, 64, 64), lights));
    }

    [Check]
    public void AStillLightCarriesNoneOfTheAirsBitsAndEveryOtherItHad()
    {
        var light = new PointLight2D { RangeItemCullMask = 1 | 2 | AirLight.Mask | AirLight.FrontMask | 128 };
        try
        {
            StillLight lamp = Lamp(100);
            lamp.Cast(light, new Vector2(3, 4));
            Expect.Equal(1 | 2 | 128, light.RangeItemCullMask);
            Expect.Equal(1 | 8, light.ShadowItemCullMask);
            Expect.Equal(new Vector2(3, 4), light.Position);
            Expect.True(light.Texture == lamp.Picture);
            Expect.Equal(lamp.Scale, light.TextureScale);
            Expect.Equal(lamp.Colour, light.Color);
            Expect.Equal(lamp.Height, light.Height);
            Expect.Equal(lamp.Shadows, light.ShadowEnabled);
            Expect.Equal(lamp.Filter, light.ShadowFilter);
        }
        finally
        {
            light.Free();
        }
    }

    [Check]
    public void AStillLightWhoseShadowsWouldFallOnTheAirThrows()
    {
        var light = new PointLight2D();
        try
        {
            Expect.Throws<InvalidOperationException>(() => (Lamp(100) with { ShadowMask = 1 | AirLight.Mask }).Cast(light, Vector2.Zero));
        }
        finally
        {
            light.Free();
        }
    }

    [Check]
    public void ABlockBrokenHasTheRocksShadowsCastAgain()
    {
        using var room = new StandInRoom("S.", "##");
        var shadows = new TerrainShadows { Of = room.Terrain };
        try
        {
            shadows.Follow();
            int cast = shadows.Casts;
            room.Terrain.TakeHit(Shot, new PixelRect(0, 0, 16, 16));
            room.Terrain.Step();
            shadows.Follow([(0, 0)]);
            Expect.True(shadows.Casts > cast);
        }
        finally
        {
            shadows.Free();
        }
    }

    [Check]
    public void TheBakeHoldsOneTexelAGamePixelWhateverTheDisplayShowsItAt()
    {
        Expect.Equal(1, AirBake.TexelsAPixel(4));
        Expect.Equal(1, AirBake.TexelsAPixel(1));
        Expect.Equal(1, AirBake.TexelsAPixel(4.5f));
    }

    private static StillLight Lamp(float x) => new(
        new Vector2(x, 200), LightPictures.Round, 0, 1.7f, Vector2.Zero, new Color(1, 0.5f, 0.2f), 40, true,
        Light2D.ShadowFilterEnum.Pcf5, 1 | 8);

    private static AirBake.Inputs Made(int texels, Transform2D turn, int casts, StillLight[] lights, AirBake.Blocker[] blockers) =>
        new(texels, new Vector2I(768, 256), turn, casts, lights, blockers);
}
