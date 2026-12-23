using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Engine.World;

namespace Game.Compatibility;

/// <summary>
/// What the last holder of one of the cartridge's places for what the enemies launch and leave left there as it went:
/// where it was, in whole pixels, and the speed it had. The next thing to take the place finds it, in the same room or
/// in the next; one that sets no place or speed of its own as it is made starts from them.
/// </summary>
/// <param name="Place">Where the last holder was; the part of a pixel does not last.</param>
/// <param name="Speed">The speed the last holder had.</param>
public readonly record struct SlotLeftover(PixelPosition Place, PixelVelocity Speed)
{
    /// <summary>This, its place in whole pixels.</summary>
    public SlotLeftover AtWholePixels() => this with { Place = PixelPosition.FromWhole(Place.X.Whole, Place.Y.Whole) };
}

/// <summary>
/// What each of the cartridge's places for what the enemies launch and leave held as the last room was left, for the
/// next room's first holder of each to start from: nothing, as a game begins.
/// </summary>
public sealed class EnemySlotLeftovers : ISessionService
{
    /// <summary>What each place held, by its number; fewer than the places where nothing has been left yet.</summary>
    public IReadOnlyList<SlotLeftover> Left { get; set; } = [];

    /// <inheritdoc/>
    public void BeginAgain() => Left = [];
}

/// <summary>
/// What a room's enemies launch and leave as the cartridge keeps it: in a row of numbered places, each thing holding
/// one for as long as it is in play. A thing takes the highest free place and is not made when every place is held.
/// Turns go from the highest place down, each place asked as its turn comes, so a thing that takes a lower place
/// while the turns are being taken has its turn among them, and one that takes a higher place waits for the next
/// update's; one given the place whose turn is under way has the rest of that turn. A place is free again the moment
/// what held it is taken out of play, and keeps what its holder left (<see cref="SlotLeftover"/>), which the next to
/// take it finds, across rooms too.
/// </summary>
public sealed class CartridgeEnemySlots : LaunchedThings
{
    /// <summary>What holds each place; null where a place is free.</summary>
    private readonly IRoomEntity?[] _held;

    /// <summary>What the last holder of each place left there. A place nothing has held is at rest at the room's corner.</summary>
    private readonly SlotLeftover[] _left;

    /// <summary>What each thing that holds a place found there as it took it.</summary>
    private readonly Dictionary<IRoomEntity, SlotLeftover> _found = [];

    /// <summary>The speed each thing whose leaver said so leaves in its place, in place of the speed it found.</summary>
    private readonly Dictionary<IRoomEntity, PixelVelocity> _speedsToLeave = [];

    /// <summary>Where what the places hold is kept as the room is left.</summary>
    private readonly EnemySlotLeftovers _kept;

    /// <summary>The place whose turn is being taken while the turns are taken; null between them.</summary>
    private int? _turnUnderWay;

    /// <summary>
    /// The places of a room, <paramref name="count"/> of them, each beginning with what <paramref name="kept"/> has for
    /// it, which the room before left there.
    /// </summary>
    public CartridgeEnemySlots(int count, EnemySlotLeftovers kept)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        ArgumentNullException.ThrowIfNull(kept);
        _kept = kept;
        _held = new IRoomEntity?[count];
        _left = new SlotLeftover[count];
        for (int place = 0; place < count && place < kept.Left.Count; place++)
            _left[place] = kept.Left[place];
    }

    /// <summary>The places of <paramref name="room"/>.</summary>
    public static CartridgeEnemySlots Of(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        return (CartridgeEnemySlots)room.Launched;
    }

    /// <summary>What <paramref name="thing"/> found in the place it holds as it took it: what the place's last holder left.</summary>
    /// <exception cref="InvalidOperationException">The thing holds no place.</exception>
    public SlotLeftover FoundBy(IRoomEntity thing) =>
        _found.TryGetValue(thing, out SlotLeftover found) ? found
        : throw new InvalidOperationException("Something that holds none of the room's places was asked what it found in its place.");

    /// <summary>
    /// Has <paramref name="thing"/> leave <paramref name="speed"/> in the place it holds, where it would leave the
    /// speed it found: it never moves by it.
    /// </summary>
    public void LeaveSpeed(IRoomEntity thing, PixelVelocity speed) => _speedsToLeave[thing] = speed;

    /// <summary>
    /// What <paramref name="thing"/> leaves in <paramref name="place"/>: a projectile where it is and the speed it
    /// has; one given a speed to leave, that where it is; any other where it is, with the speed it found there, which
    /// a thing with no speed of its own never changed.
    /// </summary>
    private SlotLeftover LeftBy(IRoomEntity thing, int place)
    {
        PixelVelocity speed = thing is Projectile projectile ? projectile.Velocity
            : _speedsToLeave.TryGetValue(thing, out PixelVelocity said) ? said
            : _found.TryGetValue(thing, out SlotLeftover found) ? found.Speed : _left[place].Speed;
        return new SlotLeftover(thing.Position, speed).AtWholePixels();
    }

    /// <inheritdoc/>
    public override bool HasRoom => Array.IndexOf(_held, null) >= 0;

    /// <inheritdoc/>
    public override bool HasTurnUnderWay(IRoomEntity thing) => _turnUnderWay is { } place && ReferenceEquals(_held[place], thing);

    /// <inheritdoc/>
    public override bool TryAdd(IRoomEntity thing)
    {
        ArgumentNullException.ThrowIfNull(thing);
        int free = Array.LastIndexOf(_held, null);
        if (free < 0)
            return false;
        _held[free] = thing;
        _found[thing] = _left[free];
        return true;
    }

    /// <inheritdoc/>
    public override bool Has(IRoomEntity thing) => PlaceOf(thing) is not null;

    /// <summary>The place <paramref name="thing"/> holds, counted from none; null when it holds none.</summary>
    public int? PlaceOf(IRoomEntity thing)
    {
        int place = Array.IndexOf(_held, thing);
        return place < 0 ? null : place;
    }

    /// <inheritdoc/>
    public override void Replace(IRoomEntity leaving, IRoomEntity taking)
    {
        ArgumentNullException.ThrowIfNull(taking);
        int place = Array.IndexOf(_held, leaving);
        if (place < 0)
            throw new InvalidOperationException("A place was handed over by something that holds none.");
        _left[place] = LeftBy(leaving, place);
        _found[taking] = _left[place];
        Forget(leaving);
        _held[place] = taking;
    }

    /// <inheritdoc/>
    public override void Remove(IRoomEntity thing)
    {
        int place = Array.IndexOf(_held, thing);
        if (place < 0)
            return;
        _left[place] = LeftBy(thing, place);
        _held[place] = null;
        Forget(thing);
    }

    private void Forget(IRoomEntity thing)
    {
        _found.Remove(thing);
        _speedsToLeave.Remove(thing);
    }

    /// <inheritdoc/>
    public override IReadOnlyList<IRoomEntity> InTurn()
    {
        var held = new List<IRoomEntity>();
        for (int place = _held.Length - 1; place >= 0; place--)
        {
            if (_held[place] is { } thing)
                held.Add(thing);
        }

        return held;
    }

    /// <inheritdoc/>
    public override void TakeTurns(Action<IRoomEntity> turn)
    {
        ArgumentNullException.ThrowIfNull(turn);
        for (int place = _held.Length - 1; place >= 0; place--)
        {
            if (_held[place] is not { } thing)
                continue;
            _turnUnderWay = place;
            turn(thing);
        }

        _turnUnderWay = null;
    }

    /// <summary>What each place holds is kept for the room that follows: what its holder would leave now, or what its last holder left.</summary>
    public override void RoomLeft()
    {
        var left = new SlotLeftover[_held.Length];
        for (int place = 0; place < left.Length; place++)
            left[place] = _held[place] is { } holder ? LeftBy(holder, place) : _left[place];
        _kept.Left = left;
    }
}
