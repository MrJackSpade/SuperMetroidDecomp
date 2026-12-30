using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>
/// The world laid out anew, as a way to play's code gives it as its game begins (#5242, <c>mode:begin_game</c>): what
/// play reads of it (<see cref="WorldLayout"/>). The game reads only this, and never calls the code during play.
/// </summary>
/// <param name="Leads">Where every exit leads.</param>
/// <param name="Items">The item type that lies at every place an item lies.</param>
/// <param name="Places">Where every room lies on the maps.</param>
/// <param name="JoinedAt">Where each area lies on one map of the world (<see cref="WorldLayout.JoinedAt"/>); none for a world whose areas have maps apart.</param>
/// <param name="Shapes">The cells each room takes that takes others than its own (<see cref="WorldLayout.Shapes"/>); none for every room its own.</param>
/// <param name="Heads">What stands at the exits where it is not what their rooms' scenes put there (<see cref="WorldLayout.Heads"/>); none for nowhere.</param>
/// <param name="Clamps">Where Samus arriving through an exit is held across her screen (<see cref="WorldLayout.ArrivalClamps"/>); none for nowhere.</param>
/// <param name="Objectives">What must be done before the way to Mother Brain opens, in order (<see cref="WorldLayout.Objectives"/>); none for nothing.</param>
/// <param name="Escape">The escape from Zebes, where it is not the game's own (<see cref="LaidEscape"/>).</param>
[ModRecord("layout")]
public sealed record ModeLayout(
    IReadOnlyList<ModeLead> Leads, IReadOnlyList<ModeItemPlace> Items, IReadOnlyList<ModePlace> Places, IReadOnlyList<ModeJoined>? JoinedAt,
    IReadOnlyList<ModeShape>? Shapes, IReadOnlyList<ModeHead>? Heads, IReadOnlyList<ModeClamp>? Clamps, IReadOnlyList<ModeObjective>? Objectives,
    ModeEscape? Escape)
{
    /// <summary>It as play reads it, checked to cover <paramref name="index"/>'s world (<see cref="WorldIndex.Laid"/>).</summary>
    /// <param name="index">The authored world; the layout must cover every exit, item's place and room it has, and no others.</param>
    /// <exception cref="InvalidOperationException">It does not cover the world, or names twice what it says once of.</exception>
    public WorldLayout LaidIn(WorldIndex index)
    {
        ArgumentNullException.ThrowIfNull(index);
        return index.Laid(
            Once(Leads, lead => new ExitRef(lead.Room, lead.Exit), lead => lead.ToRoom is { } room ? new ExitRef(room, lead.ToExit ?? "") : (ExitRef?)null, "leads"),
            Once(Items, item => item.Place, item => item.Type, "items", StringComparer.Ordinal),
            Once(Places, place => place.Room, place => new RoomPlace(place.Area, new Vector2I(place.MapX, place.MapY)), "places", StringComparer.Ordinal),
            Once(JoinedAt ?? [], joined => joined.Area, joined => new Vector2I(joined.X, joined.Y), "joined_at", StringComparer.Ordinal),
            Once(Shapes ?? [], shape => shape.Room, shape => (IReadOnlyList<Vector2I>)[.. shape.Cells.Select(cell => cell.ToCell())], "shapes", StringComparer.Ordinal),
            Once(Heads ?? [], head => new ExitRef(head.Room, head.Exit), head => new ExitHead(head.DataFile, head.RememberedAs, head.PlainOnce, head.SceneHolds), "heads"),
            Once(Clamps ?? [], clamp => new ExitRef(clamp.Room, clamp.Exit), clamp => new ArrivalClamp(clamp.Least, clamp.Most), "clamps"),
            [.. (Objectives ?? []).Select(objective => new LayoutObjective(objective.Done, objective.Words, objective.Kind, objective.Room, [.. objective.Cells.Select(cell => cell.ToCell())]))],
            added: Escape?.Laid().AsAdded());
    }

    /// <summary>One of the layout's lists by what each entry is of, which none may name twice.</summary>
    /// <typeparam name="T">An entry as the code gave it.</typeparam>
    /// <typeparam name="TKey">What an entry is of: an exit, a room, an area or an item's place.</typeparam>
    /// <typeparam name="TValue">What play reads of it.</typeparam>
    /// <param name="each">The list's entries.</param>
    /// <param name="key">Says what an entry is of.</param>
    /// <param name="value">Makes of an entry what play reads.</param>
    /// <param name="what">The list's name in the layout, for the error where two entries are of the same thing.</param>
    /// <param name="comparer">How keys are told apart; null for as they tell themselves apart.</param>
    private static Dictionary<TKey, TValue> Once<T, TKey, TValue>(IEnumerable<T> each, Func<T, TKey> key, Func<T, TValue> value, string what, IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
    {
        var laid = new Dictionary<TKey, TValue>(comparer);
        foreach (T one in each)
        {
            if (!laid.TryAdd(key(one), value(one)))
                throw new InvalidOperationException($"The layout's {what} name {key(one)} twice.");
        }

        return laid;
    }
}
