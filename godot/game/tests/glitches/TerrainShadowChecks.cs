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
}
