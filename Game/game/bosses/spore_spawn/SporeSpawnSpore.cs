using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of Spore Spawn's spores: it drifts down from the ceiling along a set, wavering path, to one side or the other,
/// and is gone when it reaches the floor. Shot, it bursts where it is and drifts no further: harmless from the burst's second update,
/// and leaving what its settings say it may drop as the burst ends.
/// </summary>
/// <remarks>
/// Its data lists its path under "drift": the step it takes each update, drifting right, round and round. The
/// timeline of its burst gives the cues "harmless", from which it no longer hurts; "drop", on which it leaves its
/// drop; and "sound:" and a sound's name.
/// </remarks>
[ModOverridable]
public partial class SporeSpawnSpore : ValuedProjectile<SporeSpawnSporeValues>
{
    /// <summary>How far it drifts on each update of its fall, over and over.</summary>
    private readonly List<PixelOffset> _drift = [];

    /// <summary>Whether it takes its path the other way across.</summary>
    private bool _driftsLeft;

    /// <summary>The number in <see cref="_drift"/> of the step it takes next.</summary>
    private int _step;

    /// <summary>The height in the room it was let out at, in pixels, from which its fall is measured.</summary>
    private int _startY;

    /// <summary>Whether it has been shot and bursts where it is.</summary>
    private bool _bursting;

    /// <summary>Whether its burst has made it harmless.</summary>
    private bool _harmless;

    /// <summary>Takes its drift from its values, once they are read.</summary>
    protected virtual void ReadValues()
    {
        _drift.Clear();
        _drift.AddRange(Values.Drift.Select(step => PixelOffset.FromWhole(step.X, step.Y)));
        if (_drift.Count == 0)
            throw new InvalidDataException("A spore must be given at least one drift step.");
    }

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => !_bursting && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override bool DeliversHitNow => !_harmless && base.DeliversHitNow;

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // A shot stops on it and sets off its burst, which plays where it was shot: a shot spore drifts no further.
        _bursting = true;
        PlayTimeline(Values.BurstTimeline);
        return HitResult.Destroyed;
    }

    /// <inheritdoc/>
    protected override void OnLaunched(Room room)
    {
        // The speed it is launched with only says which way it drifts; its path does the moving.
        _driftsLeft = Velocity.X.IsNegative;
        Velocity = PixelVelocity.Zero;
        _startY = Position.Y.Whole;
    }

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "harmless")
            _harmless = true;
        else if (cue == "drop")
        {
            if (Settings.Drops is { } drops)
                Pickups.Dropped(room, drops, Position);

            // It is gone as it drops, and the place it held is free at once: of two spores whose bursts end on one
            // update with every place taken, the first finds no place for its drop and the second drops into the
            // first's, as the cartridge deletes a spore straight after its drop.
            Leave(room);
        }
        else if (cue.StartsWith("sound:", StringComparison.Ordinal))
            room.Session.Sounds.Request(cue["sound:".Length..], channel: "enemies", from: this);
        else
            throw new InvalidOperationException($"A spore's timeline gives the cue \"{cue}\", which it does not know.");
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        if (_bursting)
        {
            if (_harmless)
                MeetWhileHarmless(room);
            return;
        }

        PixelOffset step = _drift[_step];
        Position += _driftsLeft ? new PixelOffset(-step.X, step.Y) : step;
        _step = (_step + 1) % _drift.Count;
        if (Position.Y.Whole >= _startY + Values.FallDistance)
        {
            Leave(room);
            return;
        }

        if (_harmless)
            MeetWhileHarmless(room);
    }

    /// <summary>
    /// A bursting spore that has turned harmless still meets Samus: it knocks her back for no damage and is gone, as the
    /// old game's spore did.
    /// </summary>
    /// <param name="room">The room it is in, whose player it may meet.</param>
    protected virtual void MeetWhileHarmless(Room room)
    {
        var away = PixelOffset.FromWhole(room.Player.Position.X >= Position.X ? 1 : -1, 0);
        Hit touch = Hit with { Damage = 0, Direction = away };
        if (room.DeliverHit(touch, Area, from: Launcher).Any(met => met.Target == room.Player && met.Result != HitResult.Ignored))
            Leave(room);
    }

    /// <inheritdoc/>
    protected override void OnValuesRead() => ContentLibrary.Made(DataFile, ReadValues);
}
