using Engine.Tests;
using Engine.World;
using Game.Effects;
using Godot;

namespace Game.Tests;

/// <summary>A hot liquid's lamps, as the room's air bake takes them (#4715): every place along the surface, wherever the view is.</summary>
public sealed class BoilingLiquidChecks
{
    [Check]
    public void EveryPlaceAlongTheSurfaceHasALampInTheBakeWithNoCameraNearIt()
    {
        // Ten screens of surface, a place every 128 pixels, some casting shadows; the terrain thrown 3 by 2 by a shake.
        (float X, bool Shadows)[] places = [.. Enumerable.Range(0, 20).Select(at => (64f + at * 128, at % 3 != 0))];
        var colour = new Color(1, 0.6f, 0.1f);
        Transform2D toTerrain = Transform2D.Identity.Translated(new Vector2(-3, -2));
        var lamps = new List<StillLight>();
        BoilingLiquid.Lamps(places, 500, colour, toTerrain, lamps);
        Expect.Equal(places.Length, lamps.Count);
        for (int at = 0; at < places.Length; at++)
        {
            Expect.Equal(new Vector2(places[at].X - 3, 500 - 5 - 2), lamps[at].At);
            Expect.Equal(places[at].Shadows, lamps[at].Shadows);
            Expect.Equal(colour, lamps[at].Colour);
            Expect.True(lamps[at].Picture == LightPictures.Round);
            Expect.Equal(1.7f, lamps[at].Scale);
            Expect.Equal(40f, lamps[at].Height);
        }
    }
}
