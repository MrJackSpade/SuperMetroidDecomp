using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Cinematics;

/// <summary>
/// Mother Brain as Samus remembers her, in the opening's flashback. She pulses in her tank while rings appear and
/// drift down at Samus, one of them striking her. The fourth missile to reach her sets her blowing up, the room
/// shaking; when that has gone on long enough she asks for the next page, and she is gone once it has come.
/// </summary>
/// <remarks>
/// Her data names her timeline "pulsing" and, by the data files of their timelines, the effects "ring" (which shows
/// itself appearing and then loops), "small_explosion" and "big_explosion" (which loop), and how her fight goes
/// ("fight", <see cref="IntroMotherBrainFightData"/>).
/// </remarks>
[ModOverridable]
public partial class IntroMotherBrain : Enemy
{
    /// <inheritdoc/>
    public override IntroMotherBrainValues Values => (IntroMotherBrainValues)base.Values;

    /// <inheritdoc/>
    protected override IntroMotherBrainValues NewValues() => new();

    /// <summary>The parts of the scene she plays, in order.</summary>
    protected internal enum Phase
    {
        /// <summary>She pulses in her tank and missiles can hit her.</summary>
        TakingHits,

        /// <summary>She is blowing up, and the page is not asked for yet.</summary>
        Exploding,

        /// <summary>She has asked for the next page, and goes on blowing up until it has come.</summary>
        AwaitingNextPage,
    }

    /// <summary>How her fight goes, as her data says; nothing until her values are read.</summary>
    private IntroMotherBrainFightData _fight = new();

    /// <summary>The rings in the room: whether each strikes Samus, how far across it drifts each update, and how many updates it has been there.</summary>
    private readonly List<(Effect Ring, bool Strikes, double Drift, int Age)> _rings = [];

    /// <summary>The blasts still to go off: the data file of each one's timeline, where in the room, and in how many updates.</summary>
    private readonly List<(string File, PixelPosition At, int Wait)> _blastsToCome = [];

    /// <summary>The blasts that have gone off, which go on until she leaves.</summary>
    private readonly List<Effect> _blasts = [];

    /// <summary>The part of the scene she is in.</summary>
    private Phase _phase;

    /// <summary>How many missiles have hit her.</summary>
    private int _hits;

    /// <summary>Whether the last missile struck on this update: her blowing up begins on the next.</summary>
    private bool _struckThisUpdate;

    /// <summary>How many updates the room's picture has been shaken.</summary>
    private int _shaken;

    /// <summary>The room's picture, the one backdrop it has; null until she enters the room.</summary>
    private Backdrop? _picture;

    /// <summary>Where the room's picture lies while nothing shakes it, as the room has it.</summary>
    private Vector2I _rest;

    /// <summary>The room's picture, asked for only once she has entered the room.</summary>
    protected virtual Backdrop RoomPicture => _picture ?? throw new InvalidOperationException("Mother Brain, as the opening remembers her, has not entered her room.");

    /// <summary>The number in the data's of the wave of rings to come next; past the last once all have come.</summary>
    private int _wave;

    /// <summary>How many more updates until it comes.</summary>
    private int _waveWait;

    /// <summary>How many more updates she blows up for before she asks for the next page.</summary>
    private int _left;

    /// <summary>Whether she has blown up for long enough that the page should turn.</summary>
    public virtual bool WantsNextPage { get; private set; }

    /// <summary>Whether she has started blowing up.</summary>
    public virtual bool IsExploding => _phase != Phase.TakingHits;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _fight = Values.Fight ?? throw new InvalidDataException("Mother Brain, as the opening remembers her, must be given how her fight goes.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        (_phase, _hits, _wave, _waveWait, WantsNextPage) = (Phase.TakingHits, 0, 0, _fight.Waves[0].Wait, false);
        _rings.Clear();
        _blastsToCome.Clear();
        _blasts.Clear();
        _picture = Room.GetChildren().OfType<Backdrop>().Single();
        _rest = _picture.LiesAt;
        Play("pulsing");
    }

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => side != HitSide.Enemies && _phase == Phase.TakingHits;

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        if (_phase != Phase.TakingHits)
            return HitResult.Ignored;
        if (!hit.Carries(new HitKind(HitKinds.Missile)))
            return HitResult.Absorbed;
        FlashFor(_fight.FlashUpdates);
        if (++_hits < _fight.HitsToExplode)
            return HitResult.Hurt;
        (_phase, _left) = (Phase.Exploding, _fight.ExplodingUpdates);
        _struckThisUpdate = true;
        foreach (TimedBlastData blast in _fight.SmallBlasts)
            _blastsToCome.Add((Values.SmallExplosionEffect, Position + PixelOffset.FromWhole(blast.X, blast.Y), blast.Delay));
        foreach (TimedBlastData blast in _fight.BigBlasts)
            _blastsToCome.Add((Values.BigExplosionEffect, Position + PixelOffset.FromWhole(blast.X, blast.Y), blast.Delay));
        return HitResult.Hurt;
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_struckThisUpdate)
        {
            // The missile struck in her own turn; her blowing up begins on the update after.
            _struckThisUpdate = false;
        }
        else if (_phase != Phase.TakingHits)
        {
            // For as long as she is blowing up the room's picture, and nothing else, jumps up from where the room shows
            // it on every other update and is back on the one between: she, her blasts and Samus stay where they are.
            RoomPicture.LiesAt = _rest + new Vector2I(0, _shaken++ % 2 == 0 ? -_fight.ShakePixels : 0);
            StepBlasts();
            if (_phase == Phase.Exploding && --_left <= 0)
            {
                // Asking for the next page, her pulse starts over.
                _phase = Phase.AwaitingNextPage;
                WantsNextPage = true;
                Play("pulsing", restart: true);
            }
        }

        StepRings();
    }

    /// <summary>Takes her, her blasts and her rings out of the room, as the crossfade back to the page nears its end.</summary>
    public virtual void Leave()
    {
        foreach (Effect blast in _blasts)
            Room.Remove(blast);
        foreach ((Effect ring, _, _, _) in _rings)
            Room.Remove(ring);
        _blasts.Clear();
        _rings.Clear();
        _blastsToCome.Clear();
        RoomPicture.LiesAt = _rest;
        Vanish();
    }

    /// <summary>Counts down the blasts to come, and sets off those whose wait is over.</summary>
    protected virtual void StepBlasts()
    {
        for (int index = _blastsToCome.Count - 1; index >= 0; index--)
        {
            (string file, PixelPosition at, int wait) = _blastsToCome[index];
            if (--wait > 0)
            {
                _blastsToCome[index] = (file, at, wait);
                continue;
            }

            _blastsToCome.RemoveAt(index);
            if (file.Length > 0)
                _blasts.Add(LeaveEffect(file, at));
        }
    }

    /// <summary>Brings in the next wave of rings when it is due, and moves the rings there are until each strikes Samus or is gone.</summary>
    protected virtual void StepRings()
    {
        if (_wave < _fight.Waves.Count && --_waveWait <= 0)
        {
            foreach (IntroRingData appearing in _fight.Waves[_wave].Rings)
            {
                if (Values.RingEffect.Length > 0)
                    _rings.Add((LeaveEffect(Values.RingEffect, PixelPosition.FromWhole(appearing.X, appearing.Y)), appearing.Strikes, appearing.Drift, 0));
            }

            if (++_wave < _fight.Waves.Count)
                _waveWait = _fight.Waves[_wave].Wait;
        }

        Player samus = Room.Player;
        for (int index = _rings.Count - 1; index >= 0; index--)
        {
            (Effect ring, bool strikes, double drift, int age) = _rings[index];
            age++;
            _rings[index] = (ring, strikes, drift, age);
            if (age <= _fight.RingStillUpdates)
                continue;

            // Once it has appeared it drifts down and across, in her turn, and where it has come to is what decides
            // whether it strikes Samus or has gone.
            ring.Position += new PixelOffset(Pixels.FromNumber(drift), Pixels.FromNumber(0.5));
            bool gone;
            if (strikes)
            {
                // It throws her back to the right, away from it, and leaves her safe for as long as the throw
                // lasts, as the cartridge's ring does; it takes no energy.
                bool reached = ring.Position.X.Whole + 8 >= samus.Position.X.Whole - 5;
                if (reached)
                {
                    samus.BeInvincibleFor(_fight.RingKnockbackUpdates);
                    samus.KnockBack(Facing.Left, _fight.RingKnockbackUpdates);
                }

                gone = reached || IsExploding;
            }
            else
            {
                int y = ring.Position.Y.Whole;
                gone = y < 16 || y >= 208 || IsExploding;
            }

            if (!gone)
                continue;
            Room.Remove(ring);
            _rings.RemoveAt(index);
        }
    }
}
