using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Game.Data;
using Godot;

namespace Game.Objects;

/// <content>
/// The stages of its landing with her aboard, until she stands on its hull.
/// </content>
public partial class Gunship
{
    /// <summary>Which update of its settling comes next, of <see cref="GunshipValues.LandingBrakes"/>.</summary>
    private int _brake;

    /// <summary>Coming down out of the sky with her aboard.</summary>
    private sealed class DescendToLand : State<Gunship>
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            ship.MoveWithSamus(samus, Pixels.FromNumber(ship.Position.Y.Whole < ship._restY - ship.Values.DescentSlowsAbove ? 4.5 : 2.5));
            if (ship.Position.Y.Whole < ship._restY)
                return ship._phase.Current;

            // The ship alone is set at its landing height, keeping its part of a pixel; Samus stays as far down
            // as the last of the descent took her.
            ship.Position = new PixelPosition(ship.Position.X, ship.Position.Y.WithWhole(ship._restY));
            ship._brake = 0;
            ship._phase.ChangeTo(new LandingBrakesStage());
            return ship._phase.Current;
        }
    }

    /// <summary>Settling at its landing height, sinking a little and rising again.</summary>
    private sealed class LandingBrakesStage : State<Gunship>
    {
        /// <inheritdoc/>
        public override string Name => "LandingBrakes";

        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            ship.MoveWithSamus(samus, Pixels.FromWhole(ship.Values.LandingBrakes[ship._brake]));
            if (++ship._brake < ship.Values.LandingBrakes.Length)
                return ship._phase.Current;
            (ship._bob, ship._bobWait) = (0, 1);

            // She is put a pixel right of the ship's middle, which the view does not follow as a move of hers.
            samus.BeMovedAcrossUnfollowed(new PixelPosition(samus.Position.X.WithWhole(ship.Position.X.Whole + 1), samus.Position.Y));
            ship.OpenHatch();
            ship._phase.ChangeTo(new WaitForLandingHatch());
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch opening for her to arrive by.</summary>
    private sealed class WaitForLandingHatch : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (--ship._timer <= 0)
                ship._phase.ChangeTo(new RaiseArrival());
            return ship._phase.Current;
        }
    }

    /// <summary>Raising her out onto the hull.</summary>
    private sealed class RaiseArrival : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            samus.BeMovedBy(PixelOffset.FromWhole(0, -1));
            if (samus.Position.Y.Whole >= ship._restY - 30)
                return ship._phase.Current;
            ship.CloseHatch();
            ship._phase.ChangeTo(new FinishLanding());
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch closing behind her, after which she is let go and the game is saved.</summary>
    private sealed class FinishLanding : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            if (--ship._timer > 0)
                return ship._phase.Current;
            ship._phase.ChangeTo(new Idle());

            // She is let go still in the front view.
            samus.ChangeState(StandingForwardState.Of(samus));
            // Having landed, the game is saved.
            ship.Save();
            return ship._phase.Current;
        }
    }
}
