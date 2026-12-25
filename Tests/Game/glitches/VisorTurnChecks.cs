using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>The visor's light as Samus turns around: it goes round with her head, and does not flip from one side to the other.</summary>
public sealed class VisorTurnChecks
{
    /// <summary>
    /// Through a turn, on the ground and in the air, her cone is still thrown the way she turned from in the first of the turn's
    /// pictures, dimmed; is out in the second, which looks out of the screen, where the glow about her glass is all she gives; and is
    /// thrown the new way in the third, dimmed, and in full after.
    /// </summary>
    [Check]
    public void TheLightGoesRoundWithHerHead()
    {
        foreach (bool inAir in new[] { false, true })
        {
            using var play = new GlitchPlay(GlitchRoom.Open("visor_turn", 32, 32, (_, row) => row >= 30), PixelPosition.FromWhole(256, inAir ? 100 : 459), Facing.Right);
            VisorLight visor = play.Samus.GetChildren(includeInternal: true).OfType<VisorLight>().Single();
            PointLight2D beam = visor.GetNode<PointLight2D>("Beam"), front = visor.GetNode<PointLight2D>("Front");
            play.Steps(8);
            var seen = new List<string>();
            for (int update = 0; update < 14; update++)
            {
                play.Step(GameAction.Left);
                visor._Process(0);
                float beamShare = beam.Enabled ? beam.Energy : 0, frontShare = front.Enabled ? front.Energy : 0;
                string shown = $"{(beamShare > 0 ? Mathf.Cos(beam.Rotation) > 0 ? "right" : "left" : "none")} {(frontShare > 0 ? "glow" : "")}".Trim();
                if (seen.Count == 0 || seen[^1] != shown)
                    seen.Add(shown);
            }

            Expect.Equal("right, right glow, none glow, left glow, left", string.Join(", ", seen[0] == "right" ? seen : seen.Prepend("right")), $"in the air: {inAir}");
        }
    }
}
