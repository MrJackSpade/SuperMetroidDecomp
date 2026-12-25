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
public partial class MotherBrain : ITriggerTarget
{
    /// <summary>The music of the escape, by name.</summary>
    [Export]
    public virtual string EscapeMusic { get; set; } = "";

    /// <summary>Where the way out is, in the room's pixels.</summary>
    [Export]
    public virtual Vector2I EscapeDoorPlace { get; set; } = new(16, 128);

    /// <summary>What she is doing in her last form.</summary>
    protected internal enum Third
    {
        /// <summary>The giant Metroid is dead, and she takes her last form and a step back.</summary>
        RecoverMakeSomeDistance,

        /// <summary>A short pause before the fight goes on.</summary>
        RecoverSetupForFighting,

        /// <summary>She walks, bobs, and attacks as chance has it, until her health is gone.</summary>
        FightingMain,

        /// <summary>She stands where she is after an attack.</summary>
        FightingAttackCooldown,
    }

    /// <summary>How she walks in her last form.</summary>
    protected internal enum ThirdWalk
    {
        /// <summary>She does not walk, as before the fight goes on.</summary>
        Inactive,

        /// <summary>She earns her way to a step forward, unless Samus's shots have spent her advance.</summary>
        TryToInchForward,

        /// <summary>She backs off at her fastest.</summary>
        RetreatQuickly,

        /// <summary>She backs off a little more, not quite so fast.</summary>
        RetreatSlowly,
    }

    /// <summary>What her neck does in her last form.</summary>
    protected internal enum ThirdNeck
    {
        /// <summary>It goes on with what it was last told.</summary>
        Inactive,

        /// <summary>It is told to bob.</summary>
        Normal,

        /// <summary>Her head, thrown back, begins to swing down again.</summary>
        StartRecoilRecovery,

        /// <summary>Her head swings down, and she fires a volley of rings at the end of it.</summary>
        RecoilRecovery,

        /// <summary>A shot of the hyper beam throws her head back.</summary>
        StartHyperBeamRecoil,

        /// <summary>Her head is thrown back, and she begins no attack.</summary>
        HyperBeamRecoil,
    }

    /// <summary>The steps of her death and of the escape's beginning, in order.</summary>
    protected internal enum Death
    {
        /// <summary>She backs to the end of the room; nothing of her can be met any more.</summary>
        MoveToBackOfRoom,

        /// <summary>She stands there bursting.</summary>
        IdleWhilstExploding,

        /// <summary>She stumbles forward, bursting.</summary>
        StumbleToMiddleOfRoom,

        /// <summary>Her head hangs, and at the end of it her brain is no longer her body's.</summary>
        BrainComesAway,

        /// <summary>The bursts grow, and her body is about to fade.</summary>
        ExplodesBeforeBodyFades,

        /// <summary>Her body flickers and fades a step at a time.</summary>
        FadeOutBody,

        /// <summary>Her body is gone, and the last bursts go off.</summary>
        FinalFewExplosions,

        /// <summary>Her brain finds nothing under it.</summary>
        RealizeDecapitation,

        /// <summary>Her brain drops to the floor.</summary>
        BrainFallsToGround,

        /// <summary>A few updates pass as it comes to rest.</summary>
        BrainSettles,

        /// <summary>It lies still in its own colours.</summary>
        LiesStillBeforeGreying,

        /// <summary>It greys a step at a time.</summary>
        FadeToGrey,

        /// <summary>It tips over, a corpse.</summary>
        CorpseTipsOver,

        /// <summary>It crumbles to dust.</summary>
        CorpseRotsAway,

        /// <summary>A pause, the escape's music being loaded.</summary>
        PauseBeforeEscape,

        /// <summary>Another short pause.</summary>
        HoldBeforeEscape,

        /// <summary>The alarm begins: the music plays, the room shakes and what writes the warning out is told to.</summary>
        StartEscape,

        /// <summary>The warning is written out.</summary>
        TypeOutEscapeText,

        /// <summary>Dust and blasts go off at the way out, at the end of which the escape begins.</summary>
        EscapeDoorBursts,

        /// <summary>The way out is blown open.</summary>
        BlowUpEscapeDoor,

        /// <summary>All is done but the shaking, which she keeps going while Samus is in the room.</summary>
        KeepEarthquakeGoing,
    }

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

    /// <summary>What she is doing in her last form.</summary>
    private Third _third;

    /// <summary>How she walks in her last form.</summary>
    private ThirdWalk _thirdWalk;

    /// <summary>What her neck does in her last form.</summary>
    private ThirdNeck _thirdNeck;

    /// <summary>How many more updates her neck is thrown back, or swings down after it.</summary>
    private int _thirdNeckTimer;

    /// <summary>How far across the room her step takes her in her last form, in pixels.</summary>
    private int _thirdTargetX;

    /// <summary>The step of her death she is at.</summary>
    private Death _death;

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
        switch (_third)
        {
            case Third.RecoverMakeSomeDistance:
                CurrentForm = Form.ThirdPhase;
                (_third, PhaseTimer) = (Third.RecoverSetupForFighting, 33);
                WalkBackward(Position.X.Whole - 14, "really_fast");
                return false;

            case Third.RecoverSetupForFighting:
                if (--PhaseTimer > 0)
                    return false;
                (_third, _thirdNeck, _thirdWalk) = (Third.FightingMain, ThirdNeck.Normal, ThirdWalk.TryToInchForward);
                return true;

            case Third.FightingMain:
                if (HeadHealth == 0)
                {
                    (LateStage, _death) = (Late.Dying, Death.MoveToBackOfRoom);
                    return false;
                }

                uint roll = Random.Last.Number & 0xFFFF;
                StepThirdNeck();
                StepThirdWalk(roll);
                if (CurrentPose != Pose.Standing || _thirdNeck == ThirdNeck.HyperBeamRecoil || roll < 32768)
                    return false;
                PlayHead((roll & 0xFF) < 128 ? "bomb_phase3" : "four_onion_rings_phase3");
                (_third, PhaseTimer) = (Third.FightingAttackCooldown, 65);
                return false;

            case Third.FightingAttackCooldown:
                if (--PhaseTimer <= 0)
                    _third = Third.FightingMain;
                return false;

            default:
                throw new InvalidOperationException($"Mother Brain's last form has no step {_third}.");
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
        while (true)
        {
            int x = Position.X.Whole;
            switch (_thirdWalk)
            {
                case ThirdWalk.Inactive:
                    return;

                case ThirdWalk.TryToInchForward:
                    if (WalkCredit == 0)
                    {
                        (_thirdTargetX, _thirdWalk) = (x - 14, ThirdWalk.RetreatQuickly);
                        continue;
                    }

                    WalkCredit += 32;
                    if (WalkCredit < 256)
                        return;
                    _thirdTargetX = x + 1;
                    if (x >= 128)
                    {
                        WalkCredit = 128;
                        return;
                    }

                    WalkForward(_thirdTargetX, (roll & 2) != 0 ? "medium" : "fast");
                    return;

                case ThirdWalk.RetreatQuickly:
                    if (!WalkBackward(_thirdTargetX, "really_fast"))
                        return;
                    (_thirdTargetX, _thirdWalk) = (x - 14, ThirdWalk.RetreatSlowly);
                    return;

                case ThirdWalk.RetreatSlowly:
                    if (!WalkBackward(_thirdTargetX, "fast"))
                        return;
                    (WalkCredit, _thirdWalk, _thirdTargetX) = (64, ThirdWalk.TryToInchForward, x + 1);
                    return;

                default:
                    throw new InvalidOperationException($"Mother Brain's last walk has no step {_thirdWalk}.");
            }
        }
    }

    /// <summary>Her neck in her last form: it bobs, and after the hyper beam throws her head back, swings down again for a volley.</summary>
    protected virtual void StepThirdNeck()
    {
        while (true)
        {
            switch (_thirdNeck)
            {
                case ThirdNeck.Inactive:
                    return;

                case ThirdNeck.Normal:
                    (NeckTurn, LowerNeckMove, UpperNeckMove) = (NeckBobbing, NeckMove.BobDown, NeckMove.BobUp);
                    _thirdNeck = ThirdNeck.Inactive;
                    return;

                case ThirdNeck.StartRecoilRecovery:
                    (NeckMoves, NeckTurn, LowerNeckMove, UpperNeckMove) = (true, NeckFast, NeckMove.Lower, NeckMove.Lower);
                    (_thirdNeck, _thirdNeckTimer) = (ThirdNeck.RecoilRecovery, 17);
                    continue;

                case ThirdNeck.RecoilRecovery:
                    if (--_thirdNeckTimer > 0)
                        return;
                    PlayHead("four_onion_rings_phase3");
                    _thirdNeck = ThirdNeck.Normal;
                    return;

                case ThirdNeck.StartHyperBeamRecoil:
                    NeckMoves = true;
                    PlayHead("hyper_beam_recoil");
                    BrainShake = 50;
                    (NeckTurn, LowerNeckMove, UpperNeckMove) = (NeckRecoil, NeckMove.Raise, NeckMove.Raise);
                    (_thirdNeck, _thirdNeckTimer) = (ThirdNeck.HyperBeamRecoil, 12);
                    continue;

                case ThirdNeck.HyperBeamRecoil:
                    if (--_thirdNeckTimer > 0)
                        return;
                    NeckTurn = NeckBobbing;
                    _thirdNeck = ThirdNeck.StartRecoilRecovery;
                    return;

                default:
                    throw new InvalidOperationException($"Mother Brain's neck has no step {_thirdNeck} in her last form.");
            }
        }
    }

    // ---- Her death ----

    /// <summary>Plays one step of her death and of the escape's beginning.</summary>
    /// <param name="samus">The player, let go of as the escape begins if she is still on her knees.</param>
    /// <returns>Whether the next step is played within this update too.</returns>
    protected virtual bool StepDeath(Player samus)
    {
        switch (_death)
        {
            case Death.MoveToBackOfRoom:
                (BodyTouches, BrainTouches, NeckTouches) = (false, false, false);
                foreach (Collider part in GetChildren().OfType<Collider>())
                    part.Enabled = false;
                if (!WalkBackward(40, "medium"))
                    return false;
                (_death, PhaseTimer) = (Death.IdleWhilstExploding, 129);
                return true;

            case Death.IdleWhilstExploding:
                Burst(mixed: false);
                if (--PhaseTimer <= 0)
                    _death = Death.StumbleToMiddleOfRoom;
                return false;

            case Death.StumbleToMiddleOfRoom:
                Burst(mixed: false);
                if (!WalkForward(96, "really_fast"))
                    return false;
                PlayHead("dying_drool");
                (LowerNeckMove, UpperNeckMove, NeckTurn) = (NeckMove.Lower, NeckMove.Lower, NeckFast);
                (_death, PhaseTimer) = (Death.BrainComesAway, 33);
                return false;

            case Death.BrainComesAway:
                Burst(mixed: false);
                if (--PhaseTimer > 0)
                    return false;
                (LowerNeckMove, UpperNeckMove) = (NeckMove.None, NeckMove.None);
                (Drools, Breathes, _showsHealth) = (false, false, false);
                _brainDetached = true;
                Colours.KeepOnBrain();
                _burstWait = 1;
                _death = Death.ExplodesBeforeBodyFades;
                return true;

            case Death.ExplodesBeforeBodyFades:
                Burst(mixed: true);
                (_fadeStep, _fadeWait) = (0, 1);
                _death = Death.FadeOutBody;
                return true;

            case Death.FadeOutBody:
                Burst(mixed: true);
                // Her body flickers as it fades.
                Visual?.SetShown(Updates % 2 != 0);
                if (--_fadeWait > 0)
                    return false;
                _fadeWait = 17;
                // The update after its last step has had its updates it is gone.
                if (_fadeStep < Colours.DeathSteps)
                    Colours.ShowDeath(_fadeStep);
                if (++_fadeStep <= Colours.DeathSteps)
                    return false;
                Visual?.SetShown(false);
                (_death, PhaseTimer) = (Death.FinalFewExplosions, 17);
                return false;

            case Death.FinalFewExplosions:
                Burst(mixed: true);
                if (--PhaseTimer <= 0)
                    _death = Death.RealizeDecapitation;
                return false;

            case Death.RealizeDecapitation:
                PlayHead("decapitated");
                BrainOnNeck = false;
                _brainFall = Pixels.Zero;
                _death = Death.BrainFallsToGround;
                return true;

            case Death.BrainFallsToGround:
                _brainFall += Pixels.FromNumber(0.125);
                int fallen = HeadPosition.Y.Whole + _brainFall.Whole;
                if (fallen < 196)
                {
                    HeadPosition = new PixelPosition(HeadPosition.X, Pixels.FromWhole(fallen));
                    return false;
                }

                Room.Shake(1, 20, ShakeWay.Both, ShakeReach.Tiles);
                HeadPosition = new PixelPosition(HeadPosition.X, Pixels.FromWhole(196));
                (_death, PhaseTimer) = (Death.BrainSettles, 6);
                return false;

            case Death.BrainSettles:
                if (--PhaseTimer <= 0)
                    (_death, PhaseTimer) = (Death.LiesStillBeforeGreying, 33);
                return false;

            case Death.LiesStillBeforeGreying:
                if (--PhaseTimer > 0)
                    return false;
                (_fadeStep, _fadeWait) = (0, 1);
                _death = Death.FadeToGrey;
                return false;

            case Death.FadeToGrey:
                if (--_fadeWait > 0)
                    return false;
                _fadeWait = Values.DrainedGreyStepUpdates;
                if (_fadeStep < Colours.CorpseSteps)
                    Colours.ShowCorpse(_fadeStep);
                if (++_fadeStep <= Colours.CorpseSteps)
                    return false;
                PlayHead("corpse");
                (_death, PhaseTimer) = (Death.CorpseTipsOver, 257);
                return false;

            case Death.CorpseTipsOver:
                if (--PhaseTimer > 0)
                    return false;
                _rot = null;
                _death = Death.CorpseRotsAway;
                return false;

            case Death.CorpseRotsAway:
                if (RotCorpse())
                    return false;
                _headShown = false;
                Room.Session.Sounds.RequestMusic("");
                Compatibility.CartridgeSounds.Of(Room.Session).AskMusicSet("ridley_and_draygon_battles");
                (_death, PhaseTimer) = (Death.PauseBeforeEscape, 21);
                return true;

            case Death.PauseBeforeEscape:
                if (--PhaseTimer > 0)
                    return false;
                HeadPosition = PixelPosition.FromWhole(0, 0);
                (_death, PhaseTimer) = (Death.HoldBeforeEscape, 7);
                return false;

            case Death.HoldBeforeEscape:
                if (--PhaseTimer > 0)
                    return false;
                (_death, PhaseTimer) = (Death.StartEscape, 2);
                return true;

            case Death.StartEscape:
                if (--PhaseTimer > 0)
                    return false;
                if (EscapeMusic.Length > 0)
                    Room.Session.Sounds.RequestMusic(EscapeMusic);
                Room.ChangeShake(2, ShakeWay.Both, ShakeReach.Tiles);
                Room.RunShakeOn();
                _escapeTextDone = false;
                this.Tell(ToldWhenEscapeBegins, "start");

                _death = Death.TypeOutEscapeText;
                return false;

            case Death.TypeOutEscapeText:
                KeepShaking();
                // She waits until she is told the warning has been written out, or until what writes it has done.
                if (!_escapeTextDone && ToldWhenEscapeBegins.Any(path => GetNode(path) is RoomSequence { IsRunning: true }))
                    return false;
                // The door's dust goes on from the wait her last bursts left.
                (_death, PhaseTimer) = (Death.EscapeDoorBursts, 33);
                return false;

            case Death.EscapeDoorBursts:
                KeepShaking();
                BurstAtEscapeDoor();
                if (--PhaseTimer > 0)
                    return false;
                if (samus.State is DrainedState)
                    samus.Release();
                Room.Session.Progress.Record(StoryEvents.EscapeStarted);
                Escape.BeginLaid(Room.Session);
                RecordWon();
                Room.Session.Service<Escape>().Begin(Escape.ZebesTimeOf(Room.Session));
                _death = Death.BlowUpEscapeDoor;
                return false;

            case Death.BlowUpEscapeDoor:
                KeepShaking();
                foreach (DoorFragment piece in _doorFragments)
                {
                    PixelPosition at = PixelPosition.FromWhole(EscapeDoorPlace.X, EscapeDoorPlace.Y + piece.Down);
                    if (Values.DoorFragmentEffect.Length > 0 && LeaveHoldingPlace(Values.DoorFragmentEffect, at) is { } fragment)
                        _flyingFragments.Add(new FlyingFragment(fragment, new PixelVelocity(Pixels.FromWhole(5), piece.Rise)));
                }

                // The door opens at the terrain's own turn, after Samus has moved, as the cartridge's escape door is a
                // room object her step asks for.
                Room.Play((_escapeDoorChange ?? throw new InvalidOperationException("Mother Brain's data gives no change that opens her escape door.")).FromStart());
                _death = Death.KeepEarthquakeGoing;
                return false;

            case Death.KeepEarthquakeGoing:
                KeepShaking();
                return false;

            default:
                throw new InvalidOperationException($"Mother Brain's death has no step {_death}.");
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
            if (Room.Session.EnemyPasses % 8 == 0)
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
