using Engine.Mods;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The stages of its long end, from the bridge's fall to its skeleton lying dead.
/// </content>
public partial class Crocomire
{
    /// <summary>Whether its timeline has given the cue that its skeleton has fallen apart.</summary>
    private bool _skeletonCollapsed;

    /// <summary>Moves its long death on by one update.</summary>
    protected virtual void StepDeath()
    {
        _dying.Step();
    }

    /// <summary>The bridge holds, and it fights.</summary>
    private sealed class Fighting : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            return this;
        }
    }

    /// <summary>It thrashes and melts in the acid.</summary>
    private sealed class InAcid : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            crocomire.StepInAcid();
            return crocomire._dying.Current;
        }
    }

    /// <summary>Its skeleton drifts back along the river, out of sight.</summary>
    private sealed class FlowingDownRiver : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            // Its skeleton drifts back along the river to behind the wall where the fight began.
            crocomire.Position = PixelPosition.FromWhole(crocomire.Position.X.Whole - crocomire.Values.RiverSpeed, crocomire.Values.RiverY);
            if (crocomire.Position.X.Whole >= crocomire.Values.BehindWallPlace.X)
                return crocomire._dying.Current;
            crocomire.Position = PixelPosition.FromWhole(crocomire.Values.BehindWallPlace.X, crocomire.Values.BehindWallPlace.Y);
            crocomire._dying.ChangeTo(new WaitingBehindWall());
            return crocomire._dying.Current;
        }
    }

    /// <summary>Its skeleton waits behind the wall for Samus to come back there.</summary>
    private sealed class WaitingBehindWall : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire.Target.X.Whole >= crocomire.Values.WallApproachX)
                return crocomire._dying.Current;
            crocomire.AskFightMusic();
            crocomire.Tell(crocomire.HiddenWallScreens, "close");
            crocomire.Tell(crocomire.BridgeLeftScreens, "open_to_top");
            // Samus is walled in before the hidden wall until its skeleton lies dead.
            crocomire.Tell(crocomire.ToldOfArena, "reached_the_wall");
            // Until the fight is won Samus is kept toward the view's right edge, whichever way she faces.
            crocomire.Tell(crocomire.ToldOfView, "reached_the_wall");
            (crocomire._rumble, crocomire._rumbleOffset, crocomire._rumbleToExtreme, crocomire._rumbleRepeats) = (0, 0, false, crocomire._rumbles.Count > 0 ? crocomire._rumbles[0].Repeats : 0);
            crocomire._hitPending = false;
            crocomire._dying.ChangeTo(new Rumbling());
            return crocomire._dying.Current;
        }
    }

    /// <summary>The wall it hides behind rattles.</summary>
    private sealed class Rumbling : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            crocomire.Rumble();
            return crocomire._dying.Current;
        }
    }

    /// <summary>The wall shows its spikes, for a while before the skeleton breaks through.</summary>
    private sealed class BaringSkeleton : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (--crocomire._wait > 0)
                return crocomire._dying.Current;
            crocomire.Position = PixelPosition.FromWhole(crocomire.Values.BehindWallPlace.X, crocomire.Values.BehindWallPlace.Y);
            crocomire._wait = crocomire.Values.FallDelay;
            crocomire.Velocity = PixelVelocity.Zero;
            crocomire.Tell(crocomire.ToldOfArena, "broke_through");
            crocomire.Sound(crocomire.Values.CrumbleSound);
            crocomire.Play("skeleton_falls_apart", restart: true);
            if (crocomire.Room.TellsLooks)
                crocomire.Room.Shows("crocomire_skeleton_falls_apart", crocomire.Position, crocomire.LookFacts);
            // Everything that holds one of the room's places goes first, the enemies' shots and what is dropped or
            // left alike, as the cartridge clears all its enemy projectiles: so every piece of the wall is made.
            foreach (IRoomEntity held in crocomire.Room.PlaceHolders.ToList())
                crocomire.Room.Remove(held);
            // The spike wall flies apart, its lowest piece first.
            foreach (SpikePiece piece in crocomire._spikePieces.AsEnumerable().Reverse())
            {
                Projectile fired = crocomire.Fire("spike_piece", crocomire._spikeWallTop + PixelOffset.FromWhole(0, piece.Depth), PixelVelocity.Zero);
                (fired as CrocomireSpikePiece ?? throw new InvalidOperationException("Crocomire's shot \"spike_piece\" is not a piece of its spike wall."))
                    .Begin(piece.Growth, piece.Most, piece.Fastest, crocomire._pieceLaunchSpeed, crocomire._pieceGravity, crocomire._pieceLandingY, crocomire.Values.DustEffect, piece.Sound, crocomire.Values.ExplosionSound);
            }

            crocomire.Sound(crocomire.Values.WallBreakSound);
            crocomire._dying.ChangeTo(new WaitingToFall());
            return crocomire._dying.Current;
        }
    }

    /// <summary>The wall has burst, and the skeleton stands for a while before it falls.</summary>
    private sealed class WaitingToFall : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (--crocomire._wait > 0)
                return crocomire._dying.Current;
            crocomire.Velocity = crocomire.Velocity.WithX(Pixels.FromWhole(crocomire.Velocity.X.Whole));
            crocomire.Play("skeleton_falling", restart: true);
            crocomire._dying.ChangeTo(new Arcing());
            return crocomire._dying.Current;
        }
    }

    /// <summary>The skeleton falls forward, right and down.</summary>
    private sealed class Arcing : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            Pixels faster = crocomire.Velocity.X + crocomire.Values.SkeletonQuickening;
            crocomire.Velocity = crocomire.Velocity.WithX(faster.Whole > crocomire.Values.SkeletonFastestAcross ? faster.WithWhole(crocomire.Values.SkeletonFastestAcross) : faster);
            crocomire.Position += new PixelOffset(crocomire.Velocity.X, crocomire.Values.SkeletonFallSpeed);
            if (crocomire.Position.X.Whole < crocomire.Values.SkeletonLandsX)
                return crocomire._dying.Current;
            crocomire.Sound(crocomire.Values.ExplosionSound);
            crocomire.Play("skeleton_falls_apart", restart: true);
            if (crocomire.Room.TellsLooks)
                crocomire.Room.Shows("crocomire_skeleton_falls_apart", crocomire.Position, crocomire.LookFacts);
            crocomire._dying.ChangeTo(new Collapsing());
            return crocomire._dying.Current;
        }
    }

    /// <summary>The skeleton falls apart where it landed.</summary>
    private sealed class Collapsing : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (!crocomire._skeletonCollapsed)
                return crocomire._dying.Current;
            crocomire.Play("dead", restart: true);
            crocomire.Position += PixelOffset.FromWhole(crocomire.Values.DeadShift.X, crocomire.Values.DeadShift.Y);
            crocomire.Tell(crocomire.ToldOfArena, "skeleton_fell");
            crocomire.DropScattered(crocomire.Drops, crocomire.Values.DeathDrops, Engine.Shared.Scatter.From(crocomire.Values.DropScatter), PixelPosition.Origin);

            // The way on opens on the next update, and its defeat is settled three updates after that.
            crocomire._wait = crocomire.Values.SettlingUpdates;
            crocomire._dying.ChangeTo(new Settling());
            return crocomire._dying.Current;
        }
    }

    /// <summary>It lies dead: the way on opens, and a few updates later the fight counts as won.</summary>
    private sealed class Settling : State<Crocomire>
    {
        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            if (crocomire._wait == crocomire.Values.SettlingUpdates)
            {
                // The screens from the left to the one before the bridge open with the way on.
                crocomire.Tell(crocomire.ArenaScreens, "open_to_top");
                crocomire.Tell(crocomire.ToldOfArena, "way_on_opened");
            }

            if (--crocomire._wait > 0)
                return crocomire._dying.Current;
            if (crocomire.TensionMusic.Length > 0)
                crocomire.Room.Sounds.RequestMusic(crocomire.TensionMusic);
            crocomire.ReleaseSamusInView();
            crocomire.RaiseDust(-crocomire.Values.FinalDustAcross);
            crocomire.RaiseDust(crocomire.Values.FinalDustAcross);
            // The fight is won; what is left of it lies where it fell.
            crocomire.RecordWon();
            crocomire._dying.ChangeTo(new CorpseStage());
            return crocomire._dying.Current;
        }
    }

    /// <summary>It is a dead skeleton and does nothing more, as it is from the start in a room where it was beaten before.</summary>
    private sealed class CorpseStage : State<Crocomire>
    {
        /// <inheritdoc/>
        public override string Name => "Corpse";

        /// <inheritdoc/>
        public override State<Crocomire> Step(Crocomire crocomire)
        {
            return this;
        }
    }
}
