using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Her death: her bursting, her body's fading, her brain's fall and greying, and her corpse's crumbling.
/// </content>
public partial class MotherBrain
{
    /// <summary>Where she bursts as she dies, from her body, in groups of four taken in turn.</summary>
    private readonly List<PixelOffset[]> _deathExplosions = [];

    /// <summary>The bursts of her death still playing, each with where it stays from her body.</summary>
    private readonly List<(Effect Blast, PixelOffset From)> _bodyBlasts = [];

    /// <summary>The number in <see cref="_deathExplosions"/> of the group she next bursts at.</summary>
    private int _nextBurst;

    /// <summary>The step of her body's fading, or of her brain's greying, that comes next.</summary>
    private int _fadeStep;

    /// <summary>How many more updates until that step.</summary>
    private int _fadeWait;

    /// <summary>How fast her brain falls to the floor, its whole pixels alone moving it.</summary>
    private Pixels _brainFall;

    /// <summary>Whether her brain has come away from her body; nothing asks it.</summary>
    private bool _brainDetached;

    /// <summary>The crumbling of her corpse's rows; null until it begins.</summary>
    private RowCrumble? _rot;

    // ---- Her death ----

    /// <summary>Plays one step of her death and of the escape's beginning.</summary>
    /// <param name="samus">The player, let go of as the escape begins if she is still on her knees.</param>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepDeath(Player samus)
    {
        _death.Step();
        return _again;
    }

    /// <summary>She backs to the end of the room; nothing of her can be met any more.</summary>
    private sealed class DeathMoveToBackOfRoom : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override string Name => "MoveToBackOfRoom";

        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            (motherBrain.BodyTouches, motherBrain.BrainTouches, motherBrain.NeckTouches) = (false, false, false);
            foreach (Collider part in motherBrain.GetChildren().OfType<Collider>())
                part.Enabled = false;
            if (!motherBrain.WalkBackward(motherBrain.Values.BackOfRoomX, "medium"))
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.PhaseTimer = motherBrain.Values.DeathBurstingUpdates;
            motherBrain._death.ChangeTo(new IdleWhilstExploding());
            motherBrain._again = true;
            return motherBrain._death.Current;
        }
    }

    /// <summary>She stands there bursting.</summary>
    private sealed class IdleWhilstExploding : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.Burst(mixed: false);
            if (--motherBrain.PhaseTimer <= 0)
                motherBrain._death.ChangeTo(new StumbleToMiddleOfRoom());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>She stumbles forward, bursting.</summary>
    private sealed class StumbleToMiddleOfRoom : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.Burst(mixed: false);
            if (!motherBrain.WalkForward(motherBrain.Values.DeathStumbleX, "really_fast"))
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.PlayHead("dying_drool");
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn) = (NeckMove.Lower, NeckMove.Lower, motherBrain.Values.NeckFast);
            motherBrain.PhaseTimer = motherBrain.Values.HeadHangsUpdates;
            motherBrain._death.ChangeTo(new BrainComesAway());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>Her head hangs, and at the end of it her brain is no longer her body's.</summary>
    private sealed class BrainComesAway : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.Burst(mixed: false);
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (NeckMove.None, NeckMove.None);
            (motherBrain.Drools, motherBrain.Breathes, motherBrain._showsHealth) = (false, false, false);
            motherBrain._brainDetached = true;
            motherBrain.Colours.KeepOnBrain();
            motherBrain._burstWait = 1;
            motherBrain._death.ChangeTo(new ExplodesBeforeBodyFades());
            motherBrain._again = true;
            return motherBrain._death.Current;
        }
    }

    /// <summary>The bursts grow, and her body is about to fade.</summary>
    private sealed class ExplodesBeforeBodyFades : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.Burst(mixed: true);
            (motherBrain._fadeStep, motherBrain._fadeWait) = (0, 1);
            motherBrain._death.ChangeTo(new FadeOutBody());
            motherBrain._again = true;
            return motherBrain._death.Current;
        }
    }

    /// <summary>Her body flickers and fades a step at a time.</summary>
    private sealed class FadeOutBody : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.Burst(mixed: true);
            // Her body flickers as it fades.
            motherBrain.Visual?.SetShown(motherBrain.Updates % 2 != 0);
            if (--motherBrain._fadeWait > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain._fadeWait = motherBrain.Values.DeathFadeStepUpdates;
            // The update after its last step has had its updates it is gone.
            if (motherBrain._fadeStep < motherBrain.Colours.DeathSteps)
                motherBrain.Colours.ShowDeath(motherBrain._fadeStep);
            if (++motherBrain._fadeStep <= motherBrain.Colours.DeathSteps)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.Visual?.SetShown(false);
            motherBrain.PhaseTimer = motherBrain.Values.LastBurstsUpdates;
            motherBrain._death.ChangeTo(new FinalFewExplosions());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>Her body is gone, and the last bursts go off.</summary>
    private sealed class FinalFewExplosions : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.Burst(mixed: true);
            if (--motherBrain.PhaseTimer <= 0)
                motherBrain._death.ChangeTo(new RealizeDecapitation());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>Her brain finds nothing under it.</summary>
    private sealed class RealizeDecapitation : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.PlayHead("decapitated");
            motherBrain.BrainOnNeck = false;
            motherBrain._brainFall = Pixels.Zero;
            motherBrain._death.ChangeTo(new BrainFallsToGround());
            motherBrain._again = true;
            return motherBrain._death.Current;
        }
    }

    /// <summary>Her brain drops to the floor.</summary>
    private sealed class BrainFallsToGround : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain._brainFall += motherBrain.Values.BrainFallGravity;
            int fallen = motherBrain.HeadPosition.Y.Whole + motherBrain._brainFall.Whole;
            if (fallen < motherBrain.Values.BrainFloor)
            {
                motherBrain.HeadPosition = new PixelPosition(motherBrain.HeadPosition.X, Pixels.FromWhole(fallen));
                motherBrain._again = false;
                return motherBrain._death.Current;
            }

            motherBrain.Room.Shake(motherBrain.Values.BrainDropsShakeStrength, motherBrain.Values.BrainDropsShakeUpdates, ShakeWay.Both, ShakeReach.Tiles);
            motherBrain.HeadPosition = new PixelPosition(motherBrain.HeadPosition.X, Pixels.FromWhole(motherBrain.Values.BrainFloor));
            motherBrain.PhaseTimer = motherBrain.Values.BrainSettlesUpdates;
            motherBrain._death.ChangeTo(new BrainSettles());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>A few updates pass as it comes to rest.</summary>
    private sealed class BrainSettles : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer <= 0)
            {
                motherBrain.PhaseTimer = motherBrain.Values.BrainLiesUpdates;
                motherBrain._death.ChangeTo(new LiesStillBeforeGreying());
            }
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>It lies still in its own colours.</summary>
    private sealed class LiesStillBeforeGreying : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            (motherBrain._fadeStep, motherBrain._fadeWait) = (0, 1);
            motherBrain._death.ChangeTo(new FadeToGrey());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>It greys a step at a time.</summary>
    private sealed class FadeToGrey : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain._fadeWait > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain._fadeWait = motherBrain.Values.DrainedGreyStepUpdates;
            if (motherBrain._fadeStep < motherBrain.Colours.CorpseSteps)
                motherBrain.Colours.ShowCorpse(motherBrain._fadeStep);
            if (++motherBrain._fadeStep <= motherBrain.Colours.CorpseSteps)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.PlayHead("corpse");
            motherBrain.PhaseTimer = motherBrain.Values.CorpseTipsUpdates;
            motherBrain._death.ChangeTo(new CorpseTipsOver());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>It tips over, a corpse.</summary>
    private sealed class CorpseTipsOver : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain._rot = null;
            motherBrain._death.ChangeTo(new CorpseRotsAway());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>It crumbles to dust.</summary>
    private sealed class CorpseRotsAway : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.RotCorpse())
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain._headShown = false;
            motherBrain.Room.Sounds.RequestMusic("");
            Compatibility.CartridgeSounds.Of(motherBrain.Room.Session).AskMusicSet(Game.Data.MusicSets.RidleyAndDraygonBattles);
            motherBrain.PhaseTimer = motherBrain.Values.EscapeMusicPauseUpdates;
            motherBrain._death.ChangeTo(new PauseBeforeEscape());
            motherBrain._again = true;
            return motherBrain._death.Current;
        }
    }

    /// <summary>
    /// She bursts every so often at the next group of places in turn: smoke at two of them early on; later, at all
    /// four, smoke mostly, a small blast sometimes and now and then a big one.
    /// </summary>
    /// <param name="mixed">Whether it is the later kind, at all four places of a group and nearly twice as often.</param>
    protected virtual void Burst(bool mixed)
    {
        if (--_burstWait > 0 || _deathExplosions.Count == 0)
            return;
        _burstWait = mixed ? Values.MixedBurstEvery : Values.BurstEvery;
        PixelOffset[] group = _deathExplosions[_nextBurst];
        _nextBurst = (_nextBurst + 1) % _deathExplosions.Count;
        for (int place = 0; place < (mixed ? 4 : Values.EarlyBurstPlaces); place++)
        {
            // Each place draws a number, smoke's as much as a mixed burst's, as the cartridge draws one for every blast
            // whether or not it chooses by it.
            int roll = Random.Draw().Part(13, 3);
            string effect = !mixed ? Values.SmokeEffect : roll < Values.BurstBlastChance ? Values.ExplosionEffect : roll < Values.BurstSmokeChance ? Values.SmokeEffect : Values.BigExplosionEffect;

            // The blasts of her death lie behind everything that stands in the room, as the cartridge draws them.
            if (effect.Length > 0 && LeaveHoldingPlace(effect, Position + group[place], Standing.Hindmost) is { } blast)
            {
                Compatibility.CartridgeEnemySlots.Of(Room).LeaveSpeed(blast, SpeedLeftByFollowing(group[place]));
                _bodyBlasts.Add((blast, group[place]));
            }
            Sound(Values.ExplosionSound, SoundPriority.Low);
        }
    }

    /// <summary>Her bursts stay on her body as it moves.</summary>
    protected virtual void StepBodyBlasts()
    {
        _bodyBlasts.RemoveAll(blast => !IsInstanceValid(blast.Blast) || Room.IsLeaving(blast.Blast));
        foreach ((Effect blast, PixelOffset from) in _bodyBlasts)
            blast.Position = Position + from;
    }

    /// <summary>
    /// Her corpse crumbles from the bottom up, a row at a time, each leaving a puff of dust beside it. Returns whether
    /// any of it is left.
    /// </summary>
    /// <returns>True while any of it is left.</returns>
    protected virtual bool RotCorpse()
    {
        _rot ??= new RowCrumble(Values.CorpseRows);
        _rot.Step(() =>
        {
            Leave(Values.CorpseDustEffect, HeadPosition + PixelOffset.FromWhole(Values.CorpseDustFromHead.X + Random.Last.Part(0, 5), Values.CorpseDustFromHead.Y));
            if (Room.EnemyPasses % Values.CorpseDustSoundEvery == 0)
                Sound(Values.CorpseDustSound);
        });
        GetNodeOrNull<ActorVisual>("Head")?.ShowRows(_rot.Rows);
        return !_rot.IsOver;
    }
}
