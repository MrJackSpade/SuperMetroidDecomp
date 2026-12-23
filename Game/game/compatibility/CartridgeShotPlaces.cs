using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Compatibility;

/// <summary>
/// Samus's shots as the cartridge keeps them: each pool is a row of numbered places, counted from nought, and what is
/// fired takes the lowest free. The cartridge also keeps a count of the shots out beside the places, and the two can
/// come apart: a special attack puts the count at its own number whatever else is out, a shot launched into a place
/// that was held is counted once more, and a Power Bomb asked for with none left is counted with nothing laid
/// ($90:C0E7 counts it before $90:BF9D finds none), until the room's shots are reset ($90:AD22). What may be fired
/// goes by the count; what reads a shot by its place (Metroids, pirates, the special attacks) goes by the places.
/// </summary>
public sealed class CartridgeShotPlaces : ShotPools
{
    /// <summary>A holding that holds numbered places.</summary>
    private sealed class Numbered(string pool, int count, IReadOnlyList<int> numbers, int? countLeft = null) : ShotHolding(pool, count, countLeft)
    {
        /// <summary>
        /// The places it holds, by their numbers in the pool: all it took while a projectile is out, and after the
        /// lowest of them that what is left holds.
        /// </summary>
        public IReadOnlyList<int> Numbers => ShotsOut ? numbers : [.. numbers.Take(Count)];

        /// <summary>Whether nothing holds them: a firing that could not be paid for, until her shots are reset.</summary>
        public bool ByNothing { get; init; }

        public override bool StillHolds => ByNothing || base.StillHolds;
    }

    /// <summary>
    /// How far the count of each pool's places stands from the places held (<see cref="CountPlacesAs"/>,
    /// <see cref="TakePlace"/>). Nothing for a pool the count agrees with.
    /// </summary>
    private readonly Dictionary<string, int> _countedOver = new(StringComparer.Ordinal);

    /// <summary>What holds numbered places of <paramref name="pool"/> now.</summary>
    private IEnumerable<Numbered> HoldingIn(string pool) => Holdings.OfType<Numbered>().Where(held => held.Pool == pool && held.StillHolds);

    /// <summary>
    /// Those held, and what the count stands over them, never fewer than none, a count that would fall below none
    /// staying at none.
    /// </summary>
    public override int Counted(string pool)
    {
        int held = Held(pool), over = _countedOver.GetValueOrDefault(pool);
        if (held + over >= 0)
            return held + over;
        _countedOver[pool] = -held;
        return 0;
    }

    /// <summary>Puts the count of <paramref name="pool"/>'s places at <paramref name="count"/>, whatever is held: as a volley of that many shots put out at once counts them.</summary>
    public void CountPlacesAs(string pool, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _countedOver[pool] = count - Held(pool);
    }

    /// <summary>The lowest-numbered places of <paramref name="pool"/> that nothing holds, as many as are wanted or as there are.</summary>
    private int[] FreePlaces(string pool, int wanted)
    {
        HashSet<int> taken = [.. HoldingIn(pool).SelectMany(held => held.Numbers)];
        return [.. Enumerable.Range(0, Weapons.PlacesIn(pool)).Where(number => !taken.Contains(number)).Take(wanted)];
    }

    /// <summary>What is fired takes the lowest free places.</summary>
    protected override ShotHolding HoldingOf(string pool, string weapon, int count, int? countLeft) =>
        new Numbered(pool, count, FreePlaces(pool, count), countLeft) { Weapon = weapon };

    /// <summary>
    /// Where what holds a numbered place of <paramref name="pool"/> stands: the first of its shots still flying, or
    /// failing that the first thing they left that is still there. Null for a place nothing holds, and, where only a
    /// shot still flying is asked for, for a place held by what one left.
    /// </summary>
    public PixelPosition? StandsIn(string pool, int place, bool flyingOnly = false)
    {
        Numbered? holder = HoldingIn(pool).FirstOrDefault(held => held.Numbers.Contains(place));
        if (holder is null)
            return null;
        if (holder.Shots.FirstOrDefault(shot => GodotObject.IsInstanceValid(shot) && !shot.HasEnded) is { } flying)
            return flying.Position;
        return flyingOnly ? null : holder.Left.Where(GodotObject.IsInstanceValid).OfType<Engine.Collision.ICollisionOwner>().FirstOrDefault()?.Position;
    }

    /// <summary>
    /// The number of the place <paramref name="shot"/> holds in its pool: the first, where its firing holds several.
    /// Null for a shot that holds none.
    /// </summary>
    public int? PlaceOf(Projectile shot)
    {
        foreach (Numbered held in Holdings.OfType<Numbered>())
        {
            if (held.Shots.Contains(shot))
                return held.Numbers.Count > 0 ? held.Numbers[0] : null;
        }

        return null;
    }

    /// <summary>
    /// Her shots are tried in the order of their places: the pools in the order her weapons first name them, within
    /// each the lower place first, and after all those that hold places any that hold none, in the order given.
    /// </summary>
    public override IEnumerable<Projectile> InOrderTried(IEnumerable<Projectile> shots)
    {
        ArgumentNullException.ThrowIfNull(shots);
        List<string> pools = [.. Weapons.All.Select(weapon => weapon.Pool).Distinct(StringComparer.Ordinal)];
        (int Pool, int Place) KeyOf(Projectile shot)
        {
            Numbered? held = Holdings.OfType<Numbered>().FirstOrDefault(held => held.Shots.Contains(shot));
            if (held is null || held.Numbers.Count == 0)
                return (int.MaxValue, int.MaxValue);
            int pool = pools.IndexOf(held.Pool);
            return (pool < 0 ? int.MaxValue - 1 : pool, held.Numbers[0]);
        }

        return shots.Select((shot, index) => (Shot: shot, Index: index, Key: KeyOf(shot)))
            .OrderBy(entry => entry.Key.Pool).ThenBy(entry => entry.Key.Place).ThenBy(entry => entry.Index)
            .Select(entry => entry.Shot);
    }

    /// <summary>
    /// Has a projectile that no weapon fired take a numbered place of <paramref name="pool"/> over: whatever holds
    /// the place, shots still flying and what shots left alike, is taken out of <paramref name="room"/> with no ending
    /// of its own, and the projectile holds the place until it has ended and what it left is gone.
    /// </summary>
    public void TakePlace(string pool, int place, Projectile projectile, Room room)
    {
        ArgumentNullException.ThrowIfNull(projectile);
        ArgumentNullException.ThrowIfNull(room);
        // A place taken over one held is counted once more, and the one it held is not given up from the count.
        if (HoldingIn(pool).Any(held => held.Numbers.Contains(place)))
            _countedOver[pool] = _countedOver.GetValueOrDefault(pool) + 1;
        ClearPlace(pool, place, room);
        var taken = new Numbered(pool, 1, [place]);
        taken.Shots.Add(projectile);
        KeepWhatIsLeft(taken, projectile);
        Holdings.Add(taken);
    }

    /// <summary>
    /// Has <paramref name="taking"/> hold whatever <paramref name="left"/>, a thing one of her shots left as it ended,
    /// holds, in its stead, with no change to how much is held: for a burst that goes on as another.
    /// </summary>
    public void HandOverLeft(Node left, Node taking)
    {
        foreach (ShotHolding held in Holdings.Where(held => held.Left.Contains(left)))
            held.Left[held.Left.IndexOf(left)] = taking;
    }

    /// <summary>
    /// Empties a numbered place of <paramref name="pool"/>: whatever holds it, shots still flying and what shots left
    /// alike, is taken out of <paramref name="room"/> with no ending of its own. An empty place stays empty.
    /// </summary>
    public void ClearPlace(string pool, int place, Room room)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (place < 0 || place >= Weapons.PlacesIn(pool))
            throw new ArgumentOutOfRangeException(nameof(place), place, $"The pool \"{pool}\" has places 0 through {Weapons.PlacesIn(pool) - 1}.");
        foreach (Numbered before in HoldingIn(pool).Where(held => held.Numbers.Contains(place)).ToList())
        {
            foreach (Projectile shot in before.Shots.Where(shot => GodotObject.IsInstanceValid(shot) && !shot.HasEnded))
                room.Remove(shot);
            foreach (Node left in before.Left.Where(GodotObject.IsInstanceValid))
            {
                if (left is IRoomEntity entity)
                    room.Remove(entity);
                else
                    left.QueueFree();
            }

            Holdings.Remove(before);
        }
    }

    /// <summary>
    /// A Power Bomb asked for with none left takes its place all the same, held by nothing, and the wait is an update
    /// longer: the cartridge counts it among the bombs before its routine finds none to lay.
    /// </summary>
    public override int CouldNotPay(WeaponStats weapon, int count)
    {
        ArgumentNullException.ThrowIfNull(weapon);
        if (weapon.Name != Arsenal.PowerBomb)
            return 0;
        Holdings.Add(new Numbered(weapon.Pool, count, FreePlaces(weapon.Pool, count)) { ByNothing = true });
        return 1;
    }

    /// <summary>As she enters a room her shots are reset: the places held by nothing come free, and each pool's count is its places held again.</summary>
    public override void EnterRoom()
    {
        Holdings.RemoveAll(held => held is Numbered { ByNothing: true });
        _countedOver.Clear();
    }
}
