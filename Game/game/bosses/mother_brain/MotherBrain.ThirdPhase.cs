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

/// <summary>
/// Mother Brain's last form and her death. Come back to life, she inches forward spitting rings and bombs; each
/// shot of the hyper beam costs her ground, and one she cannot afford throws her head back and drives her off. With
/// her health gone she backs away bursting, stumbles forward, and her body fades from under her brain, which
/// drops, greys, tips over and crumbles to dust. Then the alarm: the room shakes, the way out is blown open, and
/// the countdown begins.
/// </summary>
/// <remarks>
/// Her brain plays "bomb_phase3", "four_onion_rings_phase3", "hyper_beam_recoil", "dying_drool", "decapitated" and
/// "corpse" here. Her data gives "death_explosions", groups of four places from her body where she bursts;
/// "escape_door_dust", the places of the dust at the way out; "escape_door_fragments", the pieces thrown from it,
/// each with how far "down" from the door it starts and its "rise"; and "escape_door_change", the change to the
/// terrain that opens it, which the room plays at the terrain's own turn of the update she blows the door up on. As the alarm starts she tells what listens "escape" and what writes the warning out to "start"; once
/// that has done, or she is told "escape_text_done", she starts the escape's countdown.
/// </remarks>
public partial class MotherBrain : ITriggerTarget, Engine.Core.ITakes<Escape>
{
    /// <summary>The session's escape's countdown, handed as this is made.</summary>
    private Escape _escape = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Escape>.Take(Escape service) => _escape = service;

    /// <summary>The music of the escape, by name.</summary>
    [Export]
    public virtual string EscapeMusic { get; set; } = "";

    /// <summary>Where the way out is, in the room's pixels.</summary>
    [Export]
    public virtual Vector2I EscapeDoorPlace { get; set; } = new(16, 128);

    /// <summary>One of the pieces thrown from the way out as it is blown open.</summary>
    /// <param name="Down">How far below the way out's place it starts, in pixels.</param>
    /// <param name="Rise">The speed down it starts with; up, where less than nothing.</param>
    protected internal sealed record DoorFragment(int Down, Pixels Rise);

    /// <summary>A piece of the way out in flight.</summary>
    /// <param name="sprite">The effect that shows it.</param>
    /// <param name="speed">How fast it sets off, across and down.</param>
    protected internal sealed class FlyingFragment(Effect sprite, PixelVelocity speed)
    {
        /// <summary>The effect that shows it, whose place is where it is.</summary>
        public Effect Sprite { get; } = sprite;

        /// <summary>How fast it flies: slower across and faster down each update.</summary>
        public PixelVelocity Speed { get; set; } = speed;

        /// <summary>How many more updates it flies.</summary>
        public int Left { get; set; } = 33;
    }

    /// <summary>How fast her neck turns as it bobs in her last form.</summary>
    private const int NeckBobbing = 128;

    /// <summary>What a shot of the hyper beam costs her advance.</summary>
    private const int HyperBeamCost = 266;

    /// <summary>How many rows of her corpse crumble away.</summary>
    private const int CorpseRows = 48;

    /// <summary>Where she bursts as she dies, from her body, in groups of four taken in turn.</summary>
    private readonly List<PixelOffset[]> _deathExplosions = [];

    /// <summary>Where the dust and blasts go off at the way out, in the room, taken in turn.</summary>
    private readonly List<PixelPosition> _escapeDoorDust = [];

    /// <summary>The pieces the way out is blown into, all thrown at once.</summary>
    private readonly List<DoorFragment> _doorFragments = [];

    /// <summary>The pieces of the way out in flight now.</summary>
    private readonly List<FlyingFragment> _flyingFragments = [];

    /// <summary>The bursts of her death still playing, each with where it stays from her body.</summary>
    private readonly List<(Effect Blast, PixelOffset From)> _bodyBlasts = [];

    /// <summary>The change to the terrain that opens the way out; null until her values are read.</summary>
    private PatchSequence? _escapeDoorChange;

    /// <summary>What she is doing in her last form, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _third;

    /// <summary>How she walks in her last form, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _thirdWalk;

    /// <summary>The number her last walk was given this update, whose second binary digit says how fast a step forward is.</summary>
    private uint _walkRoll;

    /// <summary>What her neck does in her last form, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _thirdNeck;

    /// <summary>How many more updates her neck is thrown back, or swings down after it.</summary>
    private int _thirdNeckTimer;

    /// <summary>How far across the room her step takes her in her last form, in pixels.</summary>
    private int _thirdTargetX;

    /// <summary>The step of her death she is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _death;

    /// <summary>How many more updates until she next bursts, or the way out does.</summary>
    private int _burstWait = 1;

    /// <summary>The number in <see cref="_deathExplosions"/> of the group she next bursts at.</summary>
    private int _nextBurst;

    /// <summary>The number in <see cref="_escapeDoorDust"/> of the place the way out next bursts at.</summary>
    private int _nextDoorDust;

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

    /// <summary>Whether she has been told that the escape's warning is written out.</summary>
    private bool _escapeTextDone;

    /// <summary>Takes what her values give of her death and of the way out.</summary>
    /// <exception cref="InvalidDataException">A group of the places she bursts at is not four.</exception>
    protected virtual void ReadDeathValues()
    {
        _deathExplosions.Clear();
        _deathExplosions.AddRange(Values.DeathExplosions.Select(group =>
            group.Select(place => PixelOffset.FromWhole(place.X, place.Y)).ToArray()));
        if (_deathExplosions.Any(group => group.Length != 4))
            throw new InvalidDataException("Mother Brain's data gives a group of \"death_explosions\" that is not four places.");
        _escapeDoorDust.Clear();
        _escapeDoorDust.AddRange(Values.EscapeDoorDust.Select(place => PixelPosition.FromWhole(place.X, place.Y)));
        _doorFragments.Clear();
        _doorFragments.AddRange(Values.EscapeDoorFragments.Select(piece => new DoorFragment(piece.Down, piece.Rise)));
        _escapeDoorChange = PatchSequence.From(Values.EscapeDoorChange);
    }

    /// <summary>Told a word by a trigger of the room, a rule or another thing of it.</summary>
    /// <param name="what">The word; one she does not know is an error.</param>
    public virtual void Triggered(string what)
    {
        if (what == "escape_text_done")
            _escapeTextDone = true;
        else
            throw new InvalidOperationException($"Mother Brain was told \"{what}\", which she does not know.");
    }

    // ---- Her last form ----

    /// <summary>Plays one step of her fight in her last form.</summary>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepThirdPhase()
    {
        _third.Step();
        return _again;
    }

    /// <summary>The giant Metroid is dead, and she takes her last form and a step back.</summary>
    private sealed class RecoverMakeSomeDistance : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.CurrentForm = Form.ThirdPhase;
            motherBrain.PhaseTimer = 33;
            motherBrain._third.ChangeTo(new RecoverSetupForFighting());
            motherBrain.WalkBackward(motherBrain.Position.X.Whole - 14, "really_fast");
            motherBrain._again = false;
            return motherBrain._third.Current;
        }
    }

    /// <summary>A short pause before the fight goes on.</summary>
    private sealed class RecoverSetupForFighting : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._third.Current;
            }
            motherBrain._thirdNeck.ChangeTo(new Normal());
            motherBrain._thirdWalk.ChangeTo(new TryToInchForward());
            motherBrain._third.ChangeTo(new FightingMain());
            motherBrain._again = true;
            return motherBrain._third.Current;
        }
    }

    /// <summary>She walks, bobs, and attacks as chance has it, until her health is gone.</summary>
    private sealed class FightingMain : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.HeadHealth == 0)
            {
                motherBrain.LateStage = Late.Dying;
                motherBrain._death.ChangeTo(new DeathMoveToBackOfRoom());
                motherBrain._again = false;
                return motherBrain._third.Current;
            }

            uint roll = motherBrain.Random.Last.Number & 0xFFFF;
            motherBrain.StepThirdNeck();
            motherBrain.StepThirdWalk(roll);
            if (motherBrain.CurrentPose != Pose.Standing || motherBrain._thirdNeck.Current is HyperBeamRecoil || roll < 32768)
            {
                motherBrain._again = false;
                return motherBrain._third.Current;
            }
            motherBrain.PlayHead((roll & 0xFF) < 128 ? "bomb_phase3" : "four_onion_rings_phase3");
            motherBrain.PhaseTimer = 65;
            motherBrain._third.ChangeTo(new FightingAttackCooldown());
            motherBrain._again = false;
            return motherBrain._third.Current;
        }
    }

    /// <summary>She stands where she is after an attack.</summary>
    private sealed class FightingAttackCooldown : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer <= 0)
                motherBrain._third.ChangeTo(new FightingMain());
            motherBrain._again = false;
            return motherBrain._third.Current;
        }
    }

    /// <summary>
    /// Her walking in her last form. Left alone she earns her way to a step forward and then keeps coming; with her
    /// advance spent by Samus's shots she backs off fast, then a little more, and starts again.
    /// </summary>
    /// <param name="roll">The number last drawn, whose second binary digit says how fast a step forward is.</param>
    protected virtual void StepThirdWalk(uint roll)
    {
        if (CurrentPose != Pose.Standing)
            return;
        _walkRoll = roll;
        _thirdWalk.Step();
    }

    /// <summary>She does not walk, as before the fight goes on.</summary>
    private sealed class Inactive : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            return motherBrain._thirdWalk.Current;
        }
    }

    /// <summary>She earns her way to a step forward, unless Samus's shots have spent her advance.</summary>
    private sealed class TryToInchForward : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            uint roll = motherBrain._walkRoll;
            if (motherBrain.WalkCredit == 0)
            {
                motherBrain._thirdTargetX = motherBrain.Position.X.Whole - 14;
                motherBrain._thirdWalk.ChangeTo(new RetreatQuickly());
                return motherBrain._thirdWalk.Current.Step(motherBrain);
            }

            motherBrain.WalkCredit += 32;
            if (motherBrain.WalkCredit < 256)
                return motherBrain._thirdWalk.Current;
            motherBrain._thirdTargetX = motherBrain.Position.X.Whole + 1;
            if (motherBrain.Position.X.Whole >= 128)
            {
                motherBrain.WalkCredit = 128;
                return motherBrain._thirdWalk.Current;
            }

            motherBrain.WalkForward(motherBrain._thirdTargetX, (roll & 2) != 0 ? "medium" : "fast");
            return motherBrain._thirdWalk.Current;
        }
    }

    /// <summary>She backs off at her fastest.</summary>
    private sealed class RetreatQuickly : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.WalkBackward(motherBrain._thirdTargetX, "really_fast"))
                return motherBrain._thirdWalk.Current;
            motherBrain._thirdTargetX = motherBrain.Position.X.Whole - 14;
            motherBrain._thirdWalk.ChangeTo(new RetreatSlowly());
            return motherBrain._thirdWalk.Current;
        }
    }

    /// <summary>She backs off a little more, not quite so fast.</summary>
    private sealed class RetreatSlowly : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.WalkBackward(motherBrain._thirdTargetX, "fast"))
                return motherBrain._thirdWalk.Current;
            (motherBrain.WalkCredit, motherBrain._thirdTargetX) = (64, motherBrain.Position.X.Whole + 1);
            motherBrain._thirdWalk.ChangeTo(new TryToInchForward());
            return motherBrain._thirdWalk.Current;
        }
    }

    /// <summary>Her neck in her last form: it bobs, and after the hyper beam throws her head back, swings down again for a volley.</summary>
    protected virtual void StepThirdNeck()
    {
        _thirdNeck.Step();
    }

    /// <summary>It goes on with what it was last told.</summary>
    private sealed class ThirdNeckInactive : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override string Name => "Inactive";

        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            return motherBrain._thirdNeck.Current;
        }
    }

    /// <summary>It is told to bob.</summary>
    private sealed class Normal : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            (motherBrain.NeckTurn, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (NeckBobbing, NeckMove.BobDown, NeckMove.BobUp);
            motherBrain._thirdNeck.ChangeTo(new ThirdNeckInactive());
            return motherBrain._thirdNeck.Current;
        }
    }

    /// <summary>Her head, thrown back, begins to swing down again.</summary>
    private sealed class StartRecoilRecovery : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            (motherBrain.NeckMoves, motherBrain.NeckTurn, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (true, NeckFast, NeckMove.Lower, NeckMove.Lower);
            motherBrain._thirdNeckTimer = 17;
            motherBrain._thirdNeck.ChangeTo(new RecoilRecovery());
            return motherBrain._thirdNeck.Current.Step(motherBrain);
        }
    }

    /// <summary>Her head swings down, and she fires a volley of rings at the end of it.</summary>
    private sealed class RecoilRecovery : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain._thirdNeckTimer > 0)
                return motherBrain._thirdNeck.Current;
            motherBrain.PlayHead("four_onion_rings_phase3");
            motherBrain._thirdNeck.ChangeTo(new Normal());
            return motherBrain._thirdNeck.Current;
        }
    }

    /// <summary>A shot of the hyper beam throws her head back.</summary>
    private sealed class StartHyperBeamRecoil : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.NeckMoves = true;
            motherBrain.PlayHead("hyper_beam_recoil");
            motherBrain.BrainShake = 50;
            (motherBrain.NeckTurn, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (NeckRecoil, NeckMove.Raise, NeckMove.Raise);
            motherBrain._thirdNeckTimer = 12;
            motherBrain._thirdNeck.ChangeTo(new HyperBeamRecoil());
            return motherBrain._thirdNeck.Current.Step(motherBrain);
        }
    }

    /// <summary>Her head is thrown back, and she begins no attack.</summary>
    private sealed class HyperBeamRecoil : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain._thirdNeckTimer > 0)
                return motherBrain._thirdNeck.Current;
            motherBrain.NeckTurn = NeckBobbing;
            motherBrain._thirdNeck.ChangeTo(new StartRecoilRecovery());
            return motherBrain._thirdNeck.Current;
        }
    }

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
            if (!motherBrain.WalkBackward(40, "medium"))
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.PhaseTimer = 129;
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
            if (!motherBrain.WalkForward(96, "really_fast"))
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.PlayHead("dying_drool");
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn) = (NeckMove.Lower, NeckMove.Lower, NeckFast);
            motherBrain.PhaseTimer = 33;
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
            motherBrain._fadeWait = 17;
            // The update after its last step has had its updates it is gone.
            if (motherBrain._fadeStep < motherBrain.Colours.DeathSteps)
                motherBrain.Colours.ShowDeath(motherBrain._fadeStep);
            if (++motherBrain._fadeStep <= motherBrain.Colours.DeathSteps)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.Visual?.SetShown(false);
            motherBrain.PhaseTimer = 17;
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
            motherBrain._brainFall += Pixels.FromNumber(0.125);
            int fallen = motherBrain.HeadPosition.Y.Whole + motherBrain._brainFall.Whole;
            if (fallen < 196)
            {
                motherBrain.HeadPosition = new PixelPosition(motherBrain.HeadPosition.X, Pixels.FromWhole(fallen));
                motherBrain._again = false;
                return motherBrain._death.Current;
            }

            motherBrain.Room.Shake(1, 20, ShakeWay.Both, ShakeReach.Tiles);
            motherBrain.HeadPosition = new PixelPosition(motherBrain.HeadPosition.X, Pixels.FromWhole(196));
            motherBrain.PhaseTimer = 6;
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
                motherBrain.PhaseTimer = 33;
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
            motherBrain.PhaseTimer = 257;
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
            motherBrain.PhaseTimer = 21;
            motherBrain._death.ChangeTo(new PauseBeforeEscape());
            motherBrain._again = true;
            return motherBrain._death.Current;
        }
    }

    /// <summary>A pause, the escape's music being loaded.</summary>
    private sealed class PauseBeforeEscape : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.HeadPosition = PixelPosition.FromWhole(0, 0);
            motherBrain.PhaseTimer = 7;
            motherBrain._death.ChangeTo(new HoldBeforeEscape());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>Another short pause.</summary>
    private sealed class HoldBeforeEscape : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            motherBrain.PhaseTimer = 2;
            motherBrain._death.ChangeTo(new StartEscape());
            motherBrain._again = true;
            return motherBrain._death.Current;
        }
    }

    /// <summary>The alarm begins: the music plays, the room shakes and what writes the warning out is told to.</summary>
    private sealed class StartEscape : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            if (motherBrain.EscapeMusic.Length > 0)
                motherBrain.Room.Sounds.RequestMusic(motherBrain.EscapeMusic);
            motherBrain.Room.ChangeShake(2, ShakeWay.Both, ShakeReach.Tiles);
            motherBrain.Room.RunShakeOn();
            motherBrain._escapeTextDone = false;
            motherBrain.Tell(motherBrain.ToldWhenEscapeBegins, "start");

            motherBrain._death.ChangeTo(new TypeOutEscapeText());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>The warning is written out.</summary>
    private sealed class TypeOutEscapeText : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.KeepShaking();
            // She waits until she is told the warning has been written out, or until what writes it has done.
            if (!motherBrain._escapeTextDone && motherBrain.ToldWhenEscapeBegins.Any(path => motherBrain.GetNode(path) is RoomSequence { IsRunning: true }))
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            // The door's dust goes on from the wait her last bursts left.
            motherBrain.PhaseTimer = 33;
            motherBrain._death.ChangeTo(new EscapeDoorBursts());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>Dust and blasts go off at the way out, at the end of which the escape begins.</summary>
    private sealed class EscapeDoorBursts : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            Player samus = motherBrain.Room.Player;
            motherBrain.KeepShaking();
            motherBrain.BurstAtEscapeDoor();
            if (--motherBrain.PhaseTimer > 0)
            {
                motherBrain._again = false;
                return motherBrain._death.Current;
            }
            if (((IDrained)samus).IsDrained)
                samus.Release();
            motherBrain.Room.Progress.Record(StoryEvents.EscapeStarted);
            Escape.BeginLaid(motherBrain.Room.Session);
            motherBrain.RecordWon();
            motherBrain._escape.Begin(Escape.ZebesTimeOf(motherBrain.Room.Session));
            motherBrain._death.ChangeTo(new BlowUpEscapeDoor());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>The way out is blown open.</summary>
    private sealed class BlowUpEscapeDoor : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.KeepShaking();
            foreach (DoorFragment piece in motherBrain._doorFragments)
            {
                PixelPosition at = PixelPosition.FromWhole(motherBrain.EscapeDoorPlace.X, motherBrain.EscapeDoorPlace.Y + piece.Down);
                if (motherBrain.Values.DoorFragmentEffect.Length > 0 && motherBrain.LeaveHoldingPlace(motherBrain.Values.DoorFragmentEffect, at) is { } fragment)
                    motherBrain._flyingFragments.Add(new FlyingFragment(fragment, new PixelVelocity(Pixels.FromWhole(5), piece.Rise)));
            }

            // The door opens at the terrain's own turn, after Samus has moved, as the cartridge's escape door is a
            // room object her step asks for.
            motherBrain.Room.Play((motherBrain._escapeDoorChange ?? throw new InvalidOperationException("Mother Brain's data gives no change that opens her escape door.")).FromStart());
            motherBrain._death.ChangeTo(new KeepEarthquakeGoing());
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>All is done but the shaking, which she keeps going while Samus is in the room.</summary>
    private sealed class KeepEarthquakeGoing : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.KeepShaking();
            motherBrain._again = false;
            return motherBrain._death.Current;
        }
    }

    /// <summary>
    /// The room does not stop shaking once the alarm has started: whenever something has given its shake a length
    /// and that has run out, it shakes on again with no length, with whatever look the room's shake has by then.
    /// </summary>
    protected virtual void KeepShaking()
    {
        if (Room.ShakeStrength == 0)
            Room.RunShakeOn();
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
        _burstWait = mixed ? 9 : 17;
        PixelOffset[] group = _deathExplosions[_nextBurst];
        _nextBurst = (_nextBurst + 1) % _deathExplosions.Count;
        for (int place = 0; place < (mixed ? 4 : 2); place++)
        {
            // Each place draws a number, smoke's as much as a mixed burst's, as the cartridge draws one for every blast
            // whether or not it chooses by it.
            int roll = Random.Draw().Part(13, 3);
            string effect = !mixed ? Values.SmokeEffect : roll < 2 ? Values.ExplosionEffect : roll < 7 ? Values.SmokeEffect : Values.BigExplosionEffect;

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
        _rot ??= new RowCrumble(CorpseRows);
        _rot.Step(() =>
        {
            Leave(Values.CorpseDustEffect, HeadPosition + PixelOffset.FromWhole(-16 + Random.Last.Part(0, 5), 16));
            if (Room.EnemyPasses % 8 == 0)
                Sound(Values.CorpseDustSound);
        });
        GetNodeOrNull<ActorVisual>("Head")?.ShowRows(_rot.Rows);
        return !_rot.IsOver;
    }

    /// <summary>Dust and blasts go off at the way out, at its places in turn.</summary>
    protected virtual void BurstAtEscapeDoor()
    {
        if (--_burstWait > 0 || _escapeDoorDust.Count == 0)
            return;
        _burstWait = 5;
        PixelPosition at = _escapeDoorDust[_nextDoorDust];
        _nextDoorDust = (_nextDoorDust + 1) % _escapeDoorDust.Count;
        Leave((Random.Draw().Number & 0xFFFF) < 16384 ? Values.SmokeEffect : Values.ExplosionEffect, at);
        Sound(Values.ExplosionSound, SoundPriority.Low);
    }

    /// <summary>The pieces of the way out fly into the room, slowing and falling, and end in dust.</summary>
    protected virtual void StepFlyingFragments()
    {
        Pixels drag = Pixels.FromNumber(1 / 16.0), gravity = Pixels.FromNumber(0.125);
        foreach (FlyingFragment piece in _flyingFragments.ToList())
        {
            Pixels across = piece.Speed.X.Abs() - drag;
            across = across.IsNegative ? Pixels.Zero : piece.Speed.X.IsNegative ? -across : across;
            piece.Speed = new PixelVelocity(across, piece.Speed.Y + gravity);
            piece.Sprite.Position += piece.Speed.OverOneUpdate;
            if (--piece.Left > 0)
                continue;
            // The piece is gone before its dust is left, which may so take the place it held.
            Room.Remove(piece.Sprite);
            _flyingFragments.Remove(piece);
            Leave(Values.DustEffect, piece.Sprite.Position - PixelOffset.FromWhole(0, 4));
        }
    }
}
