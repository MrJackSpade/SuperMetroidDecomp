using Engine.Actors;
using Engine.World;
using Game.Data;
using static Game.Achievements.AchievementEvents;

namespace Game.Achievements;

/// <summary>
/// What Samus does for a moment, read on the updates she does it: her wall jumps and grapple swings in a row, her shinesparks,
/// a climb by bombs, a mockball, a crystal flash, a short charge, a reserve's rescue, and her body's blows.
/// </summary>
public sealed partial class AchievementTracker
{
    /// <summary>How high she must climb by bombs alone for Bomb Ladder: more than twenty tiles.</summary>
    private const int BombClimbPixels = 20 * 16;

    /// <summary>How far across a shinespark must carry her for Flying Ace: three screens.</summary>
    private const int LongSparkPixels = 3 * 256;

    /// <summary>How short a run may build the stored shine of Short Fuse: less than a screen.</summary>
    private const int ShortChargePixels = 256;

    /// <summary>The last wall jump counted, and how many she has made in a row without standing on the ground.</summary>
    private (PlayerState? Seen, int Count) _wallJumps;

    /// <summary>The last grapple swing counted, and how many she has swung in a row without standing on the ground.</summary>
    private (PlayerState? Seen, int Count) _swings;

    /// <summary>The shinespark she flies, where its flight began and which way it goes; none while she flies none.</summary>
    private (ShinesparkState Spark, int FromX, int Across)? _spark;

    /// <summary>The last shinespark seen, so that one is flown only once.</summary>
    private ShinesparkState? _sparkSeen;

    /// <summary>The lowest she has been, in the ball and off the ground, since she last stood on it; none while she is not so.</summary>
    private int? _ballLowest;

    /// <summary>Where her momentum last began, across the room; none until it has.</summary>
    private int? _momentumFrom;

    /// <summary>Whether she had momentum, and held a shine, as the last update was read.</summary>
    private (bool Momentum, bool Shine) _had;

    /// <summary>Whether her energy was empty as the last update was read, with reserves to pour.</summary>
    private bool _emptyWithReserves;

    /// <summary>The refill from reserves last seen.</summary>
    private PlayerState? _refillSeen;

    /// <summary>The enemies her screw attack has destroyed since she last stood on the ground, and her speed booster's dash since it began.</summary>
    private (int Screw, int Dash) _bodyKills;

    /// <summary>Her energy as the last update was read, for the harm she took since; none before the first.</summary>
    private int? _lastEnergy;

    /// <summary>Whether she lost energy to harm on the update just read: not the cost of a shinespark's flight.</summary>
    private bool _hurtThisUpdate;

    /// <summary>Reads what she does on the update just played.</summary>
    /// <param name="view">The game as it is.</param>
    /// <param name="asLoaded">Whether the game is read as it was loaded: what she does begins to be counted from here.</param>
    private void StepMoves(AchievementView view, bool asLoaded)
    {
        Samus samus = view.Samus;
        PlayerState state = samus.State;
        bool onGround = samus.IsOnGround;
        int x = samus.Position.X.Whole, y = samus.Position.Y.Whole;
        int energy = samus.Inventory.Amount(Amounts.Energy);
        _hurtThisUpdate = _lastEnergy is { } last && energy < last && state is not ShinesparkState;
        _lastEnergy = energy;
        if (asLoaded)
        {
            ForgetMoves();
            _lastEnergy = energy;
            return;
        }

        CountInARow(ref _wallJumps, state is WallJumpingState ? state : null, onGround, 10, WallJumps10);
        CountInARow(ref _swings, state is GrapplingState ? state : null, onGround, 3, GrappleChain);
        StepSpark(state, x);
        StepBombClimb(samus, onGround, y);
        if (state is CrawlingState && onGround && samus.HasMomentum && samus.DashIsFull)
            Fire(Mockball);
        if (state is CrystalFlashState)
            Fire(CrystalFlash);
        StepShortCharge(samus, x);
        if (state is RefillingFromReservesState && !ReferenceEquals(state, _refillSeen))
        {
            _refillSeen = state;
            if (_emptyWithReserves)
                Fire(ReserveSaved);
        }

        _emptyWithReserves = energy == 0 && samus.Inventory.Amount(Amounts.ReserveEnergy) > 0;
        if (onGround)
            _bodyKills.Screw = 0;
        if (!samus.IsBoosting)
            _bodyKills.Dash = 0;
    }

    /// <summary>Counts a move made anew in a row, the count ending as she stands on the ground, and fires <paramref name="name"/> at <paramref name="enough"/>.</summary>
    /// <param name="row">The move last counted and the count so far.</param>
    /// <param name="move">The state of the move she is in; null for none.</param>
    /// <param name="onGround">Whether she stands on the ground.</param>
    /// <param name="enough">How many in a row earn it.</param>
    /// <param name="name">The event earned.</param>
    private void CountInARow(ref (PlayerState? Seen, int Count) row, PlayerState? move, bool onGround, int enough, string name)
    {
        if (move is not null && !ReferenceEquals(move, row.Seen))
        {
            row = (move, row.Count + 1);
            if (row.Count >= enough)
                Fire(name);
        }

        if (onGround)
            row.Count = 0;
    }

    /// <summary>Follows a shinespark from where its flight begins to where it ends.</summary>
    /// <param name="state">Her state.</param>
    /// <param name="x">Where she is across the room.</param>
    private void StepSpark(PlayerState state, int x)
    {
        if (_spark is { } flown && (!ReferenceEquals(state, flown.Spark) || flown.Spark.IsCrashing))
        {
            if (flown.Across != 0 && Math.Abs(x - flown.FromX) >= LongSparkPixels)
                Fire(LongShinespark);
            _spark = null;
        }

        if (state is ShinesparkState { IsWindingUp: false, IsCrashing: false } spark && !ReferenceEquals(spark, _sparkSeen))
        {
            _sparkSeen = spark;
            _spark = (spark, x, spark.Way.Across);
            Fire(Shinespark);
        }
    }

    /// <summary>Measures a climb in the ball, off the ground all the while, from the lowest point of it.</summary>
    /// <param name="samus">Samus.</param>
    /// <param name="onGround">Whether she stands on the ground.</param>
    /// <param name="y">Where she is down the room.</param>
    private void StepBombClimb(Samus samus, bool onGround, int y)
    {
        if (onGround || samus.Form != Player.Crawling)
        {
            _ballLowest = null;
            return;
        }

        _ballLowest = Math.Max(_ballLowest ?? y, y);
        if (_ballLowest.Value - y > BombClimbPixels)
            Fire(BombClimb);
    }

    /// <summary>Measures the run that built a shine she has just stored.</summary>
    /// <param name="samus">Samus.</param>
    /// <param name="x">Where she is across the room.</param>
    private void StepShortCharge(Samus samus, int x)
    {
        bool momentum = samus.HasMomentum, shine = samus.HasStoredShine;
        if (momentum && !_had.Momentum)
            _momentumFrom = x;
        if (shine && !_had.Shine && _momentumFrom is { } from && Math.Abs(x - from) < ShortChargePixels)
            Fire(ShortCharge);
        _had = (momentum, shine);
    }

    /// <summary>Forgets whatever of her moves was under way.</summary>
    private void ForgetMoves()
    {
        (_wallJumps, _swings, _spark, _sparkSeen, _ballLowest, _momentumFrom) = ((null, 0), (null, 0), null, null, null, null);
        (_had, _emptyWithReserves, _refillSeen, _bodyKills, _lastEnergy, _hurtThisUpdate) = ((false, false), false, null, (0, 0), null, false);
    }

    /// <inheritdoc/>
    void ISamusFollower.StruckWithBody(string power, Enemy enemy, HitResult result)
    {
        if (!_counts)
            return;
        bool emptied = enemy.Health.IsEmpty;
        if (power == HitKinds.Shinespark && enemy is Boss && emptied)
            Fire(BossShinesparked);
        if (result != HitResult.Destroyed && !emptied)
            return;
        if (power == HitKinds.ScrewAttack && ++_bodyKills.Screw >= 5)
            Fire(ScrewAttack5Kills);
        if (power == HitKinds.SpeedBoost && ++_bodyKills.Dash >= 5)
            Fire(SpeedDash5Kills);
    }

    /// <inheritdoc/>
    void ISamusFollower.Fired(string weapon)
    {
        if (_counts && _fight is { } fight)
            fight.Fired(weapon, _samus?.Inventory.IsOn(Equipment.PlasmaBeam) == true);
    }
}
