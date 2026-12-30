using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Mother Brain's fight on her feet. She stretches, and then thinks: unhurt she mostly paces, now and then attacking;
/// worn down she attacks more, or backs off to fire the beam from her hand. Her attacks are a volley of rings, a
/// laser from her eye, and a bouncing bomb, which she may back off and crouch to throw; which she picks depends on
/// whether Samus is in the air and how nearly level she is. Shots at her head stop her advance.
/// </summary>
/// <remarks>
/// Her shots are "ring", "bomb", "laser", "drool", "dying_drool", "charge_particle", "hand_beam_charge" and
/// "hand_beam"; the glow at her hand lays the beam's pieces down as its timeline says. Her brain plays
/// "stretching_phase2", "neutral_phase2", "four_onion_rings_phase2", "bomb_phase2" and "laser" here.
/// </remarks>
public partial class MotherBrain
{
    /// <summary>Where her mouth is from her head.</summary>
    public virtual PixelOffset MouthOffset => PixelOffset.FromWhole(Values.MouthFromHead.X, Values.MouthFromHead.Y);

    /// <summary>The bombs she has thrown, those gone left in until they are next counted (<see cref="BombCount"/>).</summary>
    private readonly List<Projectile> _bombs = [];

    /// <summary>What she is doing in her second fight, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _fight;

    /// <summary>The step of her attack she is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _attack;

    /// <summary>The step of her hand's beam she is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _handBeam;

    /// <summary>How many more updates she rests after an attack.</summary>
    private int _attackCooldown;

    /// <summary>How far across the room she backs off to before a bomb, in pixels.</summary>
    private int _bodyTargetX;

    /// <summary>The way her rings fly, in 256ths of a turn from straight down toward the right, as she last aimed them.</summary>
    private int _ringAngle;

    /// <summary>The number in <see cref="MotherBrainValues.DroolMouthPoints"/> of the point the next drool hangs from.</summary>
    private int _nextDroolPoint;

    /// <summary>Her last small breath, another of which is not breathed until it has gone; null before the first, or where the room had no place for it.</summary>
    private Effect? _smallBreath;

    /// <summary>Where the last piece of her hand's beam was laid on its line, before it was knocked off it.</summary>
    private PixelPosition _handBeamAt;

    /// <summary>How far along its line each piece of her hand's beam lies from the last, across and down.</summary>
    private PixelVelocity _handBeamSpeed;

    /// <summary>The way her hand's beam runs, in 256ths of a turn from straight down toward the right.</summary>
    private int _handBeamAngle;

    /// <summary>How many of her bombs are still bouncing.</summary>
    protected virtual int BombCount
    {
        get
        {
            _bombs.RemoveAll(bomb => !IsInstanceValid(bomb) || bomb.HasEnded);
            return _bombs.Count;
        }
    }

    /// <summary>Moves her second fight on by one update.</summary>
    /// <param name="samus">The player she fights.</param>
    protected virtual void StepSecondPhase(Player samus)
    {
        _fight.Step();
    }

    /// <summary>Just risen, she waits a little before she stretches.</summary>
    private sealed class StretchingShakeHead : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._fight.Current;
            motherBrain.PlayHead("stretching_phase2");
            (motherBrain.NeckTurn, motherBrain.PhaseTimer) = (motherBrain.Values.NeckSlow, motherBrain.Values.StretchUpdates);
            motherBrain._fight.ChangeTo(new StretchingBringHeadUp());
            return new StretchingBringHeadUp().Step(motherBrain);
        }
    }

    /// <summary>She stretches her neck, for as long as it takes.</summary>
    private sealed class StretchingBringHeadUp : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._fight.Current;
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (NeckMove.BobDown, NeckMove.BobUp);
            motherBrain.PhaseTimer = motherBrain.Values.StretchBobUpdates;
            motherBrain._fight.ChangeTo(new StretchingFinish());
            return new StretchingFinish().Step(motherBrain);
        }
    }

    /// <summary>Her head has begun to bob, and she is about to fight.</summary>
    private sealed class StretchingFinish : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._fight.Current;
            motherBrain.Breathes = true;
            motherBrain._fight.ChangeTo(new Thinking());
            return motherBrain._fight.Current;
        }
    }

    /// <summary>She decides what to do, and paces meanwhile.</summary>
    private sealed class Thinking : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.Think();
            return motherBrain._fight.Current;
        }
    }

    /// <summary>She picks an attack and rests after it (<see cref="Attack"/>).</summary>
    private sealed class TryAttack : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            Player samus = motherBrain.Room.Player;
            motherBrain._attack.Step();
            return motherBrain._fight.Current;
        }
    }

    /// <summary>She is to throw a bomb, and decides whether to back off first.</summary>
    private sealed class BombDecideWalking : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.DecideBombWalk();
            return motherBrain._fight.Current;
        }
    }

    /// <summary>She backs off before a bomb.</summary>
    private sealed class BombWalkingBack : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.WalkBackward(motherBrain._bodyTargetX, "medium"))
                motherBrain.DecideBombCrouch();
            return motherBrain._fight.Current;
        }
    }

    /// <summary>She crouches before a bomb, and throws it once she is down.</summary>
    private sealed class BombCrouch : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.TryCrouch())
                motherBrain.ThrowBomb();
            return motherBrain._fight.Current;
        }
    }

    /// <summary>She has begun to throw a bomb, and waits until it is well away.</summary>
    private sealed class BombFired : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._fight.Current;
            motherBrain._fight.ChangeTo(motherBrain.TryStand() ? new Thinking() : new BombStandUp());
            return motherBrain._fight.Current;
        }
    }

    /// <summary>She gets to her feet after a bomb.</summary>
    private sealed class BombStandUp : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.TryStand())
                motherBrain._fight.ChangeTo(new Thinking());
            return motherBrain._fight.Current;
        }
    }

    /// <summary>She swings her head toward Samus's height.</summary>
    private sealed class LaserAimQuickly : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            Player samus = motherBrain.Room.Player;
            motherBrain.AimLaserQuickly(samus);
            return motherBrain._fight.Current;
        }
    }

    /// <summary>Her head swings on for a few updates, at the end of which she fires the laser.</summary>
    private sealed class LaserAimSlowlyAndFire : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._fight.Current;
            motherBrain.NeckTurn = motherBrain.Values.NeckSteady;
            motherBrain.PlayHead("laser");
            motherBrain.PhaseTimer = motherBrain.Values.LaserFiredUpdates;
            motherBrain._fight.ChangeTo(new LaserFinish());
            return motherBrain._fight.Current;
        }
    }

    /// <summary>She has fired the laser, and is about to bob again.</summary>
    private sealed class LaserFinish : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._fight.Current;
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (NeckMove.BobUp, NeckMove.BobUp);
            motherBrain._fight.ChangeTo(new Thinking());
            motherBrain.Think();
            return motherBrain._fight.Current;
        }
    }

    /// <summary>She fires the beam from her hand (<see cref="MotherBrain.HandBeam"/>).</summary>
    private sealed class FightHandBeam : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override string Name => "HandBeam";

        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.StepHandBeam();
            return motherBrain._fight.Current;
        }
    }

    /// <summary>Decides what to do next: with her health gone, the end of this part of her fight; otherwise to pace, attack, or fire from her hand.</summary>
    protected virtual void Think()
    {
        if (HeadHealth == 0)
        {
            BeginLateFight();
            return;
        }

        if (CurrentPose != Pose.Standing)
            return;
        uint roll = Random.Last.Number & 0xFFFF;
        if (HeadHealth >= Values.FullStrengthHealth)
        {
            if (roll < Values.FullStrengthAttackChance)
                _fight.ChangeTo(new TryAttack());
            else
                Pace();
            return;
        }

        if (roll < Values.WornPaceChance)
            Pace();
        else if (roll >= Values.WornAttackChance)
            _fight.ChangeTo(new TryAttack());
        else
            _fight.ChangeTo(new FightHandBeam());
    }

    /// <summary>
    /// Her pacing. Each turn of thought earns her a little toward a step forward; a shot at her head takes it away, and
    /// with none left she backs off.
    /// </summary>
    protected virtual void Pace()
    {
        if (CurrentPose != Pose.Standing)
            return;
        int x = Position.X.Whole;
        if (WalkCredit == 0)
        {
            WalkCredit = Values.WalkCreditStart;
            if (x >= Values.BackWallX)
            {
                Play("walk_backward_fast", restart: true);
                return;
            }
        }
        else
        {
            WalkCredit += Values.PaceCredit;
            if (WalkCredit >= Values.WalkCreditForStep)
            {
                StepForward();
                return;
            }

            if (x >= Values.BackWallX)
                return;
        }

        if ((Random.Last.Number & 0xFFF) >= Values.PaceStepChance)
            StepForward();
    }

    /// <summary>Takes a step forward, unless she is as far forward as she comes, and leaves her half way to earning the next.</summary>
    protected virtual void StepForward()
    {
        WalkCredit = Values.WalkCreditAfterStep;
        if (Position.X.Whole < Values.FrontWallX)
            Play("walk_forward_medium", restart: true);
    }

    /// <summary>Walks forward toward a place. Returns whether she is there, or can go no further.</summary>
    /// <param name="targetX">How far across the room she is to pass, in pixels.</param>
    /// <param name="speed">How fast she steps, as the walks are named: "really_fast", "fast", "medium", "slow" or "really_slow".</param>
    /// <returns>True once she is there, or can go no further.</returns>
    protected virtual bool WalkForward(int targetX, string speed)
    {
        int x = Position.X.Whole;
        if (x > targetX)
            return true;
        if (CurrentPose != Pose.Standing)
            return false;
        if (x >= Values.FrontWallX)
            return true;
        Play($"walk_forward_{speed}", restart: true);
        return false;
    }

    /// <summary>Walks backward toward a place. Returns whether she is there, or can go no further.</summary>
    /// <param name="targetX">How far across the room she is to come back to, in pixels.</param>
    /// <param name="speed">How fast she steps, as the walks are named: "really_fast", "fast", "medium", "slow" or "really_slow".</param>
    /// <returns>True once she is there, or can go no further.</returns>
    protected virtual bool WalkBackward(int targetX, string speed)
    {
        int x = Position.X.Whole;
        if (x <= targetX)
            return true;
        if (CurrentPose != Pose.Standing)
            return false;
        if (x < Values.BackWallX)
            return true;
        Play($"walk_backward_{speed}", restart: true);
        return false;
    }

    /// <summary>Has her crouch, beginning as she stands still.</summary>
    /// <returns>Whether she is crouched.</returns>
    protected virtual bool TryCrouch()
    {
        if (CurrentPose == Pose.Crouched)
            return true;
        if (CurrentPose == Pose.Standing)
            Play("crouch_slow", restart: true);
        return false;
    }

    /// <summary>Has her get to her feet, from a crouch or from leaning; anything else she is doing is left to end.</summary>
    /// <returns>Whether she stands.</returns>
    protected virtual bool TryStand()
    {
        switch (CurrentPose)
        {
            case Pose.Standing:
                return true;
            case Pose.Crouched:
                Play("stand_after_crouch_fast", restart: true);
                return false;
            case Pose.Leaning:
                Play("stand_after_leaning", restart: true);
                return false;
            default:
                return false;
        }
    }

    /// <summary>Picks an attack by where Samus is and by chance, and then rests a while.</summary>
    /// <param name="samus">The player, asked whether they move as in the air and how high they are.</param>
    protected virtual void ChooseAttack(Player samus)
    {
        _attackCooldown = Values.AttackRestUpdates;
        _attack.ChangeTo(new Cooldown());
        int roll = Random.Last.Part(0, 8);
        if (((IMovesAsAirborne)samus).MovesAsAirborne)
        {
            // Samus moving as one in the air gets rings or the laser: it is what she is doing that is asked, as the
            // cartridge asks it, and not whether anything lies under her.
            if (roll >= Values.AirborneRingsChance)
                PlayHead("four_onion_rings_phase2");
            else
                AimLaserQuickly(samus);
            return;
        }

        if (roll >= Values.BombChance && BombCount < 1)
        {
            _fight.ChangeTo(new BombDecideWalking());
            DecideBombWalk();
            return;
        }

        // Nearly level with her head, Samus mostly gets the laser; otherwise it is an even choice.
        bool near = Math.Abs(HeadPosition.Y.Whole + Values.HeadLevelBelow - samus.Position.Y.Whole) < Values.LevelWithin;
        int choice = near ? (roll < Values.LevelNeutralChance ? 0 : roll < Values.LevelRingsChance ? 1 : roll < Values.LevelLaserChance ? 2 : 3) : roll / Values.EvenChoiceSpan;
        switch (choice)
        {
            case 0:
                PlayHead("neutral_phase2");
                break;
            case 1:
                PlayHead("four_onion_rings_phase2");
                break;
            case 2:
                AimLaserQuickly(samus);
                break;
            default:
                if (BombCount < 1)
                {
                    _fight.ChangeTo(new BombDecideWalking());
                    DecideBombWalk();
                }

                break;
        }
    }

    /// <summary>Before a bomb she nearly always backs off a little way first.</summary>
    protected virtual void DecideBombWalk()
    {
        uint roll = Random.Last.Number & 0xFFFF;
        if (roll < Values.BombBackOffChance)
        {
            int targetX = roll < Values.BombShortBackOffChance ? Values.BombShortBackOffX : Values.BombLongBackOffX;
            if (targetX < Position.X.Whole)
            {
                _bodyTargetX = targetX;
                if (!WalkBackward(targetX, "medium"))
                {
                    _fight.ChangeTo(new BombWalkingBack());
                    return;
                }
            }
        }

        DecideBombCrouch();
    }

    /// <summary>As often as not she throws the bomb standing; otherwise she crouches first.</summary>
    protected virtual void DecideBombCrouch()
    {
        if ((Random.Draw().Number & 0x8000) == 0)
        {
            ThrowBomb();
            return;
        }

        _fight.ChangeTo(new BombCrouch());
        if (TryCrouch())
            ThrowBomb();
    }

    /// <summary>Starts her brain on the throw of a bomb, which its timeline's cue lets go.</summary>
    protected virtual void ThrowBomb()
    {
        PlayHead("bomb_phase2");
        PhaseTimer = Values.BombThrownUpdates;
        _fight.ChangeTo(new BombFired());
    }

    /// <summary>Swings her head toward Samus's height, fast, before the laser.</summary>
    /// <param name="samus">The player she aims at.</param>
    protected virtual void AimLaserQuickly(Player samus)
    {
        NeckMove move = HeadPosition.Y.Whole >= samus.Position.Y.Whole ? NeckMove.Raise : NeckMove.Lower;
        (LowerNeckMove, UpperNeckMove, NeckTurn) = (move, move, Values.NeckQuick);
        PhaseTimer = Values.LaserAimUpdates;
        _fight.ChangeTo(new LaserAimSlowlyAndFire());
    }

    /// <summary>The beam from her hand: she backs right off, waits for her bombs to be gone, and fires.</summary>
    protected virtual void StepHandBeam()
    {
        _handBeam.Step();
    }

    /// <summary>She backs off to the end of the room.</summary>
    private sealed class BackUp : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (!motherBrain.WalkBackward(motherBrain.Values.BackOfRoomX, "slow"))
                return motherBrain._handBeam.Current;
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (NeckMove.Raise, NeckMove.Lower);
            motherBrain._handBeam.ChangeTo(new WaitForBombs());
            return motherBrain._handBeam.Current;
        }
    }

    /// <summary>She waits until none of her bombs is left.</summary>
    private sealed class WaitForBombs : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.BombCount != 0)
                return motherBrain._handBeam.Current;
            motherBrain.Play("hand_beam", restart: true);
            motherBrain._handBeam.ChangeTo(new Firing());
            return motherBrain._handBeam.Current;
        }
    }

    /// <summary>Her body plays the firing, until its timeline says it is done.</summary>
    private sealed class Firing : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            return motherBrain._handBeam.Current;
        }
    }

    /// <summary>It is done, and she goes back to thinking.</summary>
    private sealed class Finish : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.PlayHead("neutral_phase2");
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (NeckMove.BobDown, NeckMove.BobUp);
            motherBrain._handBeam.ChangeTo(new BackUp());
            motherBrain._fight.ChangeTo(new Thinking());
            return motherBrain._handBeam.Current;
        }
    }

    /// <summary>
    /// Gathers the beam at her hand and aims it at Samus. With no place free in the room for its glow there is no beam,
    /// and what a beam still laying itself down goes by is left as it was.
    /// </summary>
    protected virtual void BeginHandBeam()
    {
        if (!Room.HasFreePlace)
            return;
        _handBeamAt = Position + PixelOffset.FromWhole(Values.HandFromBody.X, Values.HandFromBody.Y);
        PixelPosition samus = Room.Player.Position;
        // The angle is kept from straight down toward the right: the cartridge's aim, from whole pixels to whole
        // pixels, a quarter turn on.
        int aim = CartridgeAngles.AimAngle(samus.X.Whole - _handBeamAt.X.Whole, samus.Y.Whole - _handBeamAt.Y.Whole);
        _handBeamAngle = Turns.Wrap(aim + Turns.PerTurn / 4);
        _handBeamSpeed = CartridgeAngles.AlongHeadingFromDown(CartridgeAngles.In256ths(Shot("hand_beam").Speed), _handBeamAngle);
        ((MotherBrainHandBeam)Fire("hand_beam_charge", _handBeamAt, PixelVelocity.Zero)).FiredBy(this);
    }

    /// <summary>
    /// Lays down the next piece of the beam from her hand: a step further along its line and knocked a little off it
    /// by chance. One that lands outside the fighting floor blows up instead. With no place free in the room for it
    /// nothing is laid down, nothing blows up and no number is drawn, and the beam goes on from where it was.
    /// </summary>
    internal virtual void LayHandBeamPiece()
    {
        if (!Room.HasFreePlace)
            return;
        _handBeamAt += _handBeamSpeed.OverOneUpdate;
        int turn = Turns.Wrap(_handBeamAngle + Random.Draw().Part(0, 8));
        int knock = Random.Draw().Part(8, 3);
        PixelPosition at = _handBeamAt + CartridgeAngles.AlongHeadingFromDown(knock * 256, turn).OverOneUpdate;
        if (at.Y.Whole < Values.HandBeamTop || at.Y.Whole >= Values.HandBeamFloor || at.X.Whole < Values.HandBeamLeft || at.X.Whole >= Values.HandBeamRight)
        {
            Leave(Values.BigExplosionEffect, at);
            Sound(Values.ExplosionSound, SoundPriority.Low);
            Room.Shake(Values.HandBeamBurstShakeStrength, Values.HandBeamBurstShakeUpdates, ShakeWay.Both, ShakeReach.Tiles);
            return;
        }

        // Each piece lays down the next in its turn, as the glow at her hand does.
        ((MotherBrainHandBeam)Fire("hand_beam", at, PixelVelocity.Zero)).FiredBy(this);
    }

    /// <summary>Acts on a cue of her brain's timeline.</summary>
    /// <param name="cue">The cue, its parts divided by colons; one not known here is left to the late fight's.</param>
    /// <param name="samus">The player her rings are aimed at.</param>
    protected virtual void OnHeadCue(string cue, Player samus)
    {
        Cue parts = Cue.Of(cue);
        switch (parts[0])
        {
            case "sound":
                Sound(parts[1]);
                break;

            case "shake":
                BrainShake = Values.BrainShakeUpdates;
                break;

            case "drool":
                if (!Drools)
                    break;
                Point mouthPoint = Values.DroolMouthPoints[_nextDroolPoint];
                PixelOffset point = PixelOffset.FromWhole(mouthPoint.X, mouthPoint.Y);
                _nextDroolPoint = (_nextDroolPoint + 1) % Values.DroolMouthPoints.Count;
                ((MotherBrainDrool)Fire(NeckTurn < Values.NeckDyingDrool ? "drool" : "dying_drool", HeadPosition + point, PixelVelocity.Zero)).HangFrom(this, point);
                break;

            case "big_breath":
                if (Values.BigBreathEffect.Length > 0)
                    LeaveHoldingPlace(Values.BigBreathEffect, HeadPosition + PixelOffset.FromWhole(Values.BreathFromHead.X, Values.BreathFromHead.Y));
                break;

            case "neck":
                NeckMoves = parts[1] == "on";
                break;

            case "aim_rings":
                AimRings(samus.Position);
                break;

            case "ring":
                var ring = (MotherBrainRing)Fire("ring", HeadPosition + MouthOffset, CartridgeAngles.AlongHeadingFromDown(CartridgeAngles.In256ths(Shot("ring").Speed), _ringAngle));
                ring.HeldBy(this);
                break;

            case "laser":
                NeckMoves = false;
                // A laser with no place free in the room is not fired, and not heard.
                if (Fire("laser", HeadPosition + PixelOffset.FromWhole(Values.EyeFromHead.X, Values.EyeFromHead.Y), new PixelVelocity(Shot("laser").Speed, Pixels.Zero)).GetParent() == Room)
                    Sound(Values.LaserSound);
                break;

            case "bomb":
                // A bomb with no place free in the room is not thrown, and is not counted among hers.
                var bomb = (MotherBrainBomb)Fire("bomb", PixelPosition.FromWhole(HeadPosition.X.Whole + Values.BombFromHead.X, HeadPosition.Y.Whole + Values.BombFromHead.Y), new PixelVelocity(Values.BombThrowAcross, Values.BombThrowDown));
                if (bomb.GetParent() != Room)
                    break;
                bomb.BurstInto(parts.Whole(1));
                _bombs.Add(bomb);
                break;

            case "charge":
                Breathes = false;
                Sound(Values.ChargeSound);
                break;

            case "charge_particle":
                ((MotherBrainDrool)Fire("charge_particle", HeadPosition, PixelVelocity.Zero)).HangFrom(this, PixelOffset.FromWhole(0, 0));
                break;

            case "maybe_hold":
                // Nearly always she holds her look a while before the next.
                if (Random.Last.Part(12, 4) < Values.HoldLookChance)
                    PlayHead(parts[1]);
                break;

            case "maybe_hold_late":
                // Her damaged head holds its look a little less often.
                if ((Random.Last.Number & 0xFFF) < Values.LateHoldLookChance)
                    PlayHead(parts[1]);
                break;

            case "maybe_drool":
                if ((Random.Last.Number & 0xFFF) >= Values.DroolAgainChance)
                    PlayHead(parts[1]);
                break;

            default:
                OnLateFightHeadCue(parts, samus);
                break;
        }
    }

    /// <summary>
    /// Aims her rings at a place: at it if it lies ahead of and a little below or above her mouth, and otherwise as near
    /// as she can turn them. Angles here are in 256ths of a turn from straight down toward the right.
    /// </summary>
    /// <param name="target">The place in the room, Samus's or the giant Metroid's.</param>
    protected virtual void AimRings(PixelPosition target)
    {
        // The cartridge aims from whole pixels to whole pixels, a quarter turn on so as to count from straight down.
        PixelPosition mouth = HeadPosition + MouthOffset;
        int angle = Turns.Wrap(CartridgeAngles.AimAngle(target.X.Whole - mouth.X.Whole, target.Y.Whole - mouth.Y.Whole) + Turns.PerTurn / 4);
        _ringAngle = angle >= Values.RingAimLowest && angle < Values.RingAimHighest ? angle
            : angle >= Values.RingAimHighest && angle < Values.RingAimBehind ? Values.RingAimHighest : Values.RingAimLowest;
    }

    /// <summary>She picks which attack it is, and makes it.</summary>
    private sealed class Choose : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.ChooseAttack(motherBrain.Room.Player);
            return motherBrain._attack.Current;
        }
    }

    /// <summary>She rests after it.</summary>
    private sealed class Cooldown : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain._attackCooldown <= 0)
                motherBrain._attack.ChangeTo(new End());
            return motherBrain._attack.Current;
        }
    }

    /// <summary>Her rest is over, and she thinks again on the next update.</summary>
    private sealed class End : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain._attack.ChangeTo(new Choose());
            motherBrain._fight.ChangeTo(new Thinking());
            return motherBrain._attack.Current;
        }
    }
}
