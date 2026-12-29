using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Rooms.Norfair;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>What the dark of a Fireflea room does to the lights in it.</summary>
public sealed class FirefleaDarknessChecks
{
    /// <summary>
    /// As its dark pulses, the light a placed thing brings in its scene, as a Fireflea's glow, is lit as strongly as the
    /// room is dark, and a light made in play and put out, as a mod's look puts out those it draws no more, stays out;
    /// her visor's cone keeps its strength.
    /// </summary>
    [Check]
    public void TheDarkLightsOnlyWhatIsPlacedInTheRoom()
    {
        PointLight2D? glow = null, made = null;
        GlitchRoom room = GlitchRoom.Open("fireflea_lights", 16, 16, (_, row) => row == 12) with
        {
            Furnishing = () =>
            {
                Node2D fly = ResourceLoader.Load<PackedScene>("res://game/enemies/fireflea/fireflea.tscn").Instantiate<Node2D>();
                glow = fly.GetNode<PointLight2D>("Glow");
                var holder = new Backdrop { Name = "Holder" };
                made = new PointLight2D { Enabled = false, Energy = 3 };
                holder.AddChild(made);
                return [fly, holder, new FirefleaDarkness { Name = "Darkness" }];
            },
        };
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, tasSync: false);

        // Past two steps of the pulse.
        for (int update = 0; update < 14; update++)
            play.Step();

        WorldLight light = play.Session.Light;
        Expect.Equal(MathF.Round((1 - light.Left) * light.Given, 3), MathF.Round(glow!.Energy, 3), "how strongly the Fireflea's glow is lit");
        Expect.True(glow.Enabled, "the Fireflea's glow is on");
        Expect.Equal("False 3", $"{made!.Enabled} {made.Energy}", "a light put out stays out, at its own strength");
        PointLight2D cone = play.Samus.GetChildren(includeInternal: true).OfType<VisorLight>().Single().GetNode<PointLight2D>("BeamInAir");
        Expect.Equal(1f, cone.Energy, "her visor's cone in the air keeps its strength, which nothing gives it back in the next room");
    }
}
