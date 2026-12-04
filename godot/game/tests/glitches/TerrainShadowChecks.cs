using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>Checks of a room's shadows as its rock changes (#4443).</summary>
public sealed class TerrainShadowChecks
{
    /// <summary>
    /// The shadows a change of the rock replaces are freed on the update they are replaced, not at the end of a frame: the
    /// movie runner plays a whole movie in one, and every occluder Worst Room in the Game's tiles replaced stayed held
    /// until Godot had none left to give (#4443).
    /// </summary>
    [Check]
    public void ShadowsReplacedAsTheRockChangesAreFreedOnTheUpdateTheyAreReplaced()
    {
        const string Opened = "hole";
        // Rock drawn as a real room's rock is: a glitch room's own solid tiles show nothing, and cast no shadows.
        var room = new GlitchRoom("shadow_hole", [.. Enumerable.Range(0, 16).Select(row => new string(row >= 12 ? 'r' : '.', 32))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>> { ['r'] = new() { ["kind"] = "solid", ["picture"] = "tiles/lower_crateria/128.png" } },
            Patches = new Dictionary<string, (int Column, int Row, IReadOnlyList<string> Rows)> { [Opened] = (8, 12, ["....", "...."]) },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        play.Step();
        TerrainShadows shadows = play.Room.Terrain.GetChildren(includeInternal: true).OfType<TerrainShadows>().Single();
        LightOccluder2D[] before = [.. shadows.GetChildren().OfType<LightOccluder2D>()];
        Expect.True(before.Length > 0, "the room's rock casts no shadows to replace");

        play.Room.Terrain.ApplyPatch(Opened);
        play.Step();

        int freed = 0;
        foreach (LightOccluder2D occluder in before)
        {
            if (!GodotObject.IsInstanceValid(occluder))
                freed++;
            else
                Expect.True(occluder.GetParent() == shadows, "an occluder let go of is still held");
        }

        Expect.True(freed > 0, "the hole replaced none of the shadows");
    }

    /// <summary>
    /// Shadows followed as a block breaks, only its tiles and those beside them worked out again on each step that changes
    /// them, are the shadows built whole from the rock as it is then: the same rock stops light, and the same outlines
    /// cast (#4439).
    /// </summary>
    [Check]
    public void ShadowsFollowedAsABlockBreaksAreTheShadowsBuiltWhole()
    {
        var room = new GlitchRoom("shadow_block", [.. Enumerable.Range(0, 16).Select(row => row switch
        {
            < 12 => new string('.', 32),
            12 => new string('r', 10) + "SSS" + new string('r', 19),
            _ => new string('r', 32),
        })])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['r'] = new() { ["kind"] = "solid", ["picture"] = Rock },
                ['S'] = new() { ["kind"] = "block", ["block"] = "blocks/shot_block_permanent_break1x1.json" },
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        play.Step();
        Terrain terrain = play.Room.Terrain;
        Expect.True(terrain.CastsShadow(12, 11), "the block casts no shadow before it is broken");
        terrain.TakeHit(new Hit(1, HitSide.Player, new HitKind("beam")), new PixelRect(10 * 16, 12 * 16, 48, 16));
        for (int update = 0; update < 30; update++)
            play.Step();
        Expect.True(!terrain.CastsShadow(12, 11), "the block shot casts a shadow still");

        TerrainShadows followed = terrain.GetChildren(includeInternal: true).OfType<TerrainShadows>().Single();
        var whole = new TerrainShadows { Of = terrain };
        try
        {
            whole.Follow();
            bool[] solid = terrain.SolidPixels();
            for (int y = 0; y < terrain.HeightInPixels; y++)
            {
                for (int x = 0; x < terrain.WidthInPixels; x++)
                    Expect.Equal(solid[y * terrain.WidthInPixels + x], followed.StopsLightAt(followed.ToGlobal(new Vector2(x + 0.5f, y + 0.5f))), $"whether light is stopped at ({x}, {y})");
            }

            Expect.Equal(Outlines(whole), Outlines(followed));
        }
        finally
        {
            whole.Free();
        }
    }

    /// <summary>Every outline the shadows cast, its corners and the side it casts on, in a fixed order.</summary>
    private static string Outlines(TerrainShadows shadows) =>
        string.Join('\n', shadows.GetChildren().OfType<LightOccluder2D>()
            .Select(occluder => $"{occluder.Occluder.CullMode}: {string.Join(" ", occluder.Occluder.Polygon)}")
            .Order(StringComparer.Ordinal));

    /// <summary>A picture of Crateria's rock, drawn on 147 of its 256 pixels.</summary>
    private const string Rock = "tiles/lower_crateria/100_h.png";

    /// <summary>
    /// Rock whose picture no open tile shows stops light on exactly the pixels Godot reads as drawn in its picture, at
    /// least half opaque, tile by tile, row by row: read from the picture's bytes (#4439), as they were read a pixel at a time.
    /// </summary>
    [Check]
    public void RockStopsLightWhereItsPictureIsDrawn()
    {
        var room = new GlitchRoom("rock_pixels", [.. Enumerable.Range(0, 16).Select(row => new string(row >= 12 ? 'r' : '.', 32))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>> { ['r'] = new() { ["kind"] = "solid", ["picture"] = Rock } },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        Terrain terrain = play.Room.Terrain;
        Image picture = play.Room.Content.ReadPicture(Rock);
        int size = terrain.TileSize, width = terrain.WidthInPixels;
        bool[] solid = terrain.SolidPixels();
        int drawn = 0;
        for (int y = 0; y < terrain.HeightInPixels; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool expected = y >= 12 * size && picture.GetPixel(x % size, y % size).A >= 0.5f;
                drawn += expected ? 1 : 0;
                Expect.Equal(expected, solid[y * width + x], $"whether light is stopped at ({x}, {y})");
            }
        }

        Expect.True(drawn > 0 && drawn < 4 * 32 * size * size, "the rock's picture is drawn all over or nowhere, which tells nothing");
    }

    /// <summary>
    /// A picture shown on more open tiles than solid ones is the room's wall, every piece of it: where a solid tile shows
    /// it, light is stopped nowhere (#4334), its pieces read from the picture's bytes, turned each way (#4439).
    /// </summary>
    [Check]
    public void APictureShownMostlyOnOpenTilesStopsNoLightOnRock()
    {
        string[] rows = [.. Enumerable.Range(0, 16).Select(row => row switch
        {
            >= 14 => new string('.', 32),
            13 => "rr" + new string('.', 30),
            _ => new string(row == 4 ? 'w' : '.', 5) + new string('.', 27),
        })];
        var room = new GlitchRoom("wall_pieces", rows)
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['r'] = new() { ["kind"] = "solid", ["picture"] = Rock },
                ['w'] = new() { ["kind"] = "empty", ["picture"] = Rock },
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(400, 150), Facing.Right);
        bool[] solid = play.Room.Terrain.SolidPixels();
        Expect.Equal(0, solid.Count(stops => stops), "pixels of the wall's picture that stop light");
    }
}
