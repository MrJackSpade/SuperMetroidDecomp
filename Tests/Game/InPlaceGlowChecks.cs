using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Tests;
using Game.Effects;
using Godot;

namespace Game.Tests;

/// <summary>Checks of the glow given a picture drawn in place of an effect in depth (<see cref="InPlaceGlow"/>).</summary>
public sealed class InPlaceGlowChecks
{
    /// <summary>
    /// A visual given its glow every frame has one glow, its own name or one Godot gave it: an enemy's remains', named by
    /// Godot, took another glow and light every frame, until a Skree killed by the Screw Attack lit the air white (#4890).
    /// </summary>
    [Check]
    public void AVisualGivenItsGlowEveryFrameHasOneNamedOrNot()
    {
        foreach (string? name in new[] { "Visual", null })
        {
            var thing = new Node2D();
            try
            {
                var visual = new ActorVisual();
                if (name is not null)
                    visual.Name = name;
                thing.AddChild(visual);
                for (int frame = 0; frame < 5; frame++)
                    InPlaceGlow.Give(visual);
                Expect.Equal(1, thing.GetChildren().OfType<SurfaceEmission>().Count());
            }
            finally
            {
                thing.Free();
            }
        }
    }

    /// <summary>
    /// The flare of her charge lights the room once, less strongly than a shot, from the ball at its middle: with the 3D effects
    /// off, and with them on where a mod's look takes the flare's place. Its rings of sparks each lit it as a shot does, and
    /// turned the air about her white in a dark room.
    /// </summary>
    [Check]
    public void TheChargesFlareShownByItsPicturesLightsTheRoomOnce()
    {
        foreach (bool inDepth in new[] { false, true })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, "return { load_flare_in_depth = function(self, samus) end }"));
            new PlayerChoices(play.Session.Configuration).Effects3D = inDepth;
            Game.Settings.ShownSettings.Apply(play.Session);
            Node flare = BeamShooting.ChargeGlowOf(play).GetParent();
            float StrengthOf(string part) => flare.GetNode<SurfaceEmission>($"{part}InPlaceGlow").Strength;
            Expect.Equal(0f, StrengthOf("SlowSparks"));
            Expect.Equal(0f, StrengthOf("FastSparks"));
            Expect.True(StrengthOf("Glow") > 0 && StrengthOf("Glow") < new SurfaceEmission().Strength, "the ball lights the room, less than a shot does");
        }
    }
}
