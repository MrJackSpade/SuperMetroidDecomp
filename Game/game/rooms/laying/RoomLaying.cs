using Engine.Content;
using Engine.Core;
using Engine.World;
using Engine.World.Effects;
using Engine.World.Objects;
using Godot;
using Rebirth.Json;

namespace Game.Rooms;

/// <summary>
/// Lays in a room what the things its file places lay beside themselves (<see cref="ILaysThings"/>), and tells the world's
/// index of it, so that a room's file names one thing where the room has several.
/// </summary>
/// <remarks>
/// <para>
/// The room is laid once it is built from its file and before it is set up (<see cref="LayIn"/>): a laid thing is a child of
/// the room like any other from then on, and its condition, its turn, its colliders and its place for the player are the room's
/// to see to as for any. Godot's editor builds a room without this, and so shows and saves what its file places.
/// </para>
/// <para>
/// A thing only looked at (<see cref="Engine.Looks.IOnlyLook"/>) is not made: the room is given its place, as it is given one's
/// its file places, so that a mod's look may take it. A look that does is handed the place's name.
/// </para>
/// <para>
/// The outline of a room is read from its file with nothing of the room made (<see cref="RoomOutline"/>). What lays exits,
/// entry points or barriers is made for it alone, by its settings there, asked the same question as in the room, and let go
/// of (<see cref="Outlined"/>): so the outline and the room are told by the same code. A scene whose root lays any of these is
/// listed in <see cref="RoomKinds.LayingScenes"/>, and a kind that does in <see cref="RoomKinds.LayingKinds"/>.
/// </para>
/// </remarks>
public static class RoomLaying
{
    /// <summary>Lays in <paramref name="room"/> what each of its things lays, in the order of its file.</summary>
    /// <param name="room">The room as it was built from its file, not set up.</param>
    /// <param name="content">What the room was built by.</param>
    /// <returns>The same room.</returns>
    /// <exception cref="ContentException">The room has a thing of a laid thing's name already, or none of the name one is to come after, or what the file says of one that lays others does not fit together.</exception>
    public static Room LayIn(Room room, ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(room);

        // The last of what was laid straight after each thing, by that thing's name.
        var lastAfter = new Dictionary<string, Node>(StringComparer.Ordinal);
        foreach (Node placed in room.GetChildren())
        {
            if (placed is not ILaysThings layer)
                continue;
            Node last = placed;
            var looks = new List<(LaidThing Laid, Node After)>();
            foreach (LaidThing laid in LaidBy(layer, what => new ContentException(room.SceneFilePath, $"places \"{placed.Name}\", which {what}."), content))
            {
                if (room.HasNode(laid.Name) || room.OnlyLooks.Any(known => known.Name == laid.Name))
                    throw new ContentException(room.SceneFilePath, $"places \"{laid.Name}\", which \"{placed.Name}\" lays itself.");
                Node behind = laid.After is not { } after ? last
                    : lastAfter.GetValueOrDefault(after) ?? room.GetNodeOrNull(after) ?? throw new ContentException(room.SceneFilePath, $"places \"{placed.Name}\", which {NothingToComeAfter(laid.Name, after)}.");
                Node thing = laid.Made();
                if (thing is Engine.Looks.IOnlyLook)
                {
                    looks.Add((laid, behind));
                    thing.Free();
                    continue;
                }

                int stands = PlaceOf(laid, thing, room, placed, behind);
                room.AddChild(thing);
                room.MoveChild(thing, stands);
                if (laid.Place != LaidPlace.Beside)
                    continue;
                if (laid.After is null)
                    last = thing;
                string beside = laid.After ?? placed.Name;
                if (!lastAfter.TryGetValue(beside, out Node? end) || end.GetIndex() < thing.GetIndex())
                    lastAfter[beside] = thing;
            }

            // Each is given its place once the rest is laid, as its place is told by what comes after it: those only looked at that
            // are laid after it at the same place, and then the room's things from there on.
            for (int at = 0; at < looks.Count; at++)
            {
                (LaidThing laid, Node after) = looks[at];
                Node thing = laid.Made();
                room.PlaceOnlyLook(laid.Name, ((Engine.Looks.IOnlyLook)thing).LookName, laid.Made, (thing as IPlaced)?.PresentWhen,
                    [.. looks.Skip(at + 1).Where(next => next.After == after).Select(next => next.Laid.Name),
                        .. room.GetChildren().Skip(after.GetIndex() + 1).Select(next => next.Name.ToString())]);
                thing.Free();
            }
        }

        return room;
    }

    /// <summary>Where <paramref name="laid"/> comes among the children <paramref name="room"/> has: the place of the one it comes before, or past the last.</summary>
    /// <param name="laid">What is laid.</param>
    /// <param name="thing">The thing itself, not yet in the room.</param>
    /// <param name="room">The room, with all that was laid in it before.</param>
    /// <param name="layer">What lays it.</param>
    /// <param name="last">What one laid beside comes straight after: what the layer laid beside itself last, or itself before it laid anything there; or so of the thing the laid one names.</param>
    private static int PlaceOf(LaidThing laid, Node thing, Room room, Node layer, Node last)
    {
        Node[] things = [.. room.GetChildren()];
        switch (laid.Place)
        {
            case LaidPlace.Beside:
                return last.GetIndex() + 1;
            case LaidPlace.AmongWaysOut:
                RoomExit[] ways = [.. things.OfType<RoomExit>()];
                int before = Among([.. ways.Select(way => way.Name.ToString())], laid.Name);
                return ways.Length == 0 ? things.Length : before < ways.Length ? ways[before].GetIndex() : ways[^1].GetIndex() + 1;
            case LaidPlace.AfterSurroundings:
                int end = layer.GetIndex() + 1;
                while (end < things.Length && (things[end] is Liquid or RoomEffect or HeatGlow or RoomHeat || (thing is RoomSequence && things[end] is RoomSequence)))
                    end++;
                return end;
            case LaidPlace.Last:
                return things.Length;
            default:
                throw new InvalidOperationException($"\"{laid.Name}\" is laid at {laid.Place}, which is no place among a room's things.");
        }
    }

    /// <summary>What <paramref name="layer"/> lays, all of it.</summary>
    /// <param name="layer">A thing that lays others.</param>
    /// <param name="wrong">The failure to throw where its settings do not fit together, by what is wrong, which tells of the room's file.</param>
    /// <param name="content">What a thing made from a definition is made by.</param>
    private static LaidThing[] LaidBy(ILaysThings layer, Func<string, Exception> wrong, ContentLibrary content)
    {
        try
        {
            return [.. layer.Lays(content)];
        }
        catch (LayingException told)
        {
            throw wrong(told.Message);
        }
    }

    /// <summary>What is wrong with a thing that lays another after one the room has not, read on after its name.</summary>
    /// <param name="laid">What the laid thing is called.</param>
    /// <param name="after">The name it is to come after.</param>
    private static string NothingToComeAfter(string laid, string after) => $"lays \"{laid}\" straight after \"{after}\", and the room has no thing of that name";

    /// <summary>
    /// The name of a thing <paramref name="layer"/> lays that every one of its kind calls <paramref name="name"/>, with the number
    /// the layer's own name ends in, if any: a room gives its second thing of a kind the number 2, and what that lays has it too.
    /// </summary>
    /// <param name="name">The name without a number, as "ItemShell".</param>
    /// <param name="layer">What lays it, by the name the room gives it, as "MissileTank2".</param>
    public static string Numbered(string name, Node layer)
    {
        ArgumentNullException.ThrowIfNull(layer);
        string whole = layer.Name.ToString();
        return name + whole[whole.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9').Length..];
    }

    /// <summary>Where a way out named <paramref name="name"/> comes among those named <paramref name="ways"/>: the place of the first whose name comes after its own, or past the last.</summary>
    /// <param name="ways">The ways out of the room so far, in order.</param>
    /// <param name="name">The name of the one laid.</param>
    private static int Among(IReadOnlyList<string> ways, string name)
    {
        for (int at = 0; at < ways.Count; at++)
        {
            if (string.CompareOrdinal(ways[at], name) > 0)
                return at;
        }

        return ways.Count;
    }

    /// <summary>What a room has, with what its file has laid in it, that its outline tells.</summary>
    /// <param name="Doors">Every way out of the room, those its file places and those laid, in the room's order; those laid with no caps told yet.</param>
    /// <param name="EntryPoints">The names of the entry points laid.</param>
    /// <param name="Barriers">Every barrier of the room, those its file places and those laid, in the room's order: among which a door's caps are.</param>
    private sealed record LaidInFile(IReadOnlyList<AuthoredDoor> Doors, IReadOnlyList<string> EntryPoints, IReadOnlyList<PlacedBarrier> Barriers);

    /// <summary><paramref name="outline"/>, which was read from a room's file, with what the file's things lay in the room.</summary>
    /// <param name="outline">What the file itself gives.</param>
    /// <param name="content">The library the file is read from.</param>
    /// <param name="definition">The game, which says which scenes are barriers.</param>
    /// <exception cref="ContentException">What the file says of a thing that lays others cannot be read.</exception>
    public static RoomOutline Outlined(RoomOutline outline, ContentLibrary content, GameDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(outline);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(definition);
        LaidInFile laid = content.Read(outline.Scene, text => Read(outline, text, content, definition));
        return outline with
        {
            Exits = [.. laid.Doors.Select(door => door with { Caps = Door.CapsAt(door, laid.Barriers) })],
            EntryPoints = [.. outline.EntryPoints, .. laid.EntryPoints],
        };
    }

    /// <summary>Reads what the things of the room's file <paramref name="text"/> lay in the room.</summary>
    /// <param name="outline">What the file itself gives, by whose path the world knows the room.</param>
    /// <param name="text">The file's JSON, with the mods laid over it.</param>
    /// <param name="content">What a thing is made from its definition by.</param>
    /// <param name="definition">The game, which says which scenes are barriers.</param>
    private static LaidInFile Read(RoomOutline outline, string text, ContentLibrary content, GameDefinition definition)
    {
        var entryPoints = new List<string>();
        // The outline read of the same file found it an object, and what it calls its things another.
        var file = (JsonObject)JsonValue.Parse(text);
        var things = new List<(string Name, JsonObject Thing)>();
        foreach ((string name, JsonValue value) in file[RoomBuilder.Things] is JsonObject given ? given.Members : [])
        {
            if (value is JsonObject thing)
                things.Add((name, thing));
        }

        // The things as they stand in the room, each with the way out or the barrier it is, if it is one: those laid go in among them as in the room.
        Dictionary<string, AuthoredDoor> placedDoors = outline.Exits.Cast<AuthoredDoor>().ToDictionary(door => door.Ref.Exit, StringComparer.Ordinal);
        List<OutlinedThing> standing = [.. things.Select(each => new OutlinedThing(each.Name, placedDoors.GetValueOrDefault(each.Name), PlacedBarrierOf(each.Name, each.Thing)))];
        var lastAfter = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach ((string name, JsonObject thing) in things)
        {
            string at = $"{RoomBuilder.Things}.{name}";
            var values = new PlacedValues(thing, at);
            string defined = values.Text(RoomBuilder.Definition);
            if (!(defined.Length > 0 ? RoomKinds.LayingScenes.Contains(content.SceneOf(defined)) : RoomKinds.LayingKinds.Contains(values.Text(RoomBuilder.Kind))))
                continue;
            Node placed = Made(thing, name, at, content, definition);
            string last = name;
            foreach (LaidThing each in LaidBy((ILaysThings)placed, values.Wrong, content))
            {
                Node laid = each.Made();
                if (laid is EntryPoint)
                    entryPoints.Add(laid.Name);
                string behind = each.After is not { } after ? last : lastAfter.GetValueOrDefault(after) ?? after;
                if (IndexOf(behind) < 0)
                    throw values.Wrong(NothingToComeAfter(each.Name, behind));
                standing.Insert(PlaceOf(each, standing, behind),
                    new OutlinedThing(each.Name, laid is Door door ? door.AuthoredIn(outline.Scene) with { WrittenAt = at } : null, laid is Barrier barrier ? PlacedBarrier.Of(barrier) : null));
                laid.Free();
                if (each.Place != LaidPlace.Beside)
                    continue;
                if (each.After is null)
                    last = each.Name;
                string beside = each.After ?? name;
                if (!lastAfter.TryGetValue(beside, out string? end) || IndexOf(end) < IndexOf(each.Name))
                    lastAfter[beside] = each.Name;
            }

            placed.Free();
        }

        return new LaidInFile([.. standing.Select(each => each.Door).OfType<AuthoredDoor>()], entryPoints, [.. standing.Select(each => each.Barrier).OfType<PlacedBarrier>()]);

        int IndexOf(string name) => standing.FindIndex(each => each.Name == name);

        PlacedBarrier? PlacedBarrierOf(string name, JsonObject thing)
        {
            var values = new PlacedValues(thing, $"{RoomBuilder.Things}.{name}");
            string defined = values.Text(RoomBuilder.Definition);
            return defined.Length > 0 && definition.BarrierScenes.Contains(content.SceneOf(defined))
                ? new PlacedBarrier(defined, values.Place, ClosesBehindEntry: "") : null;
        }
    }

    /// <summary>A thing of a room as its outline is read from its file.</summary>
    /// <param name="Name">What the room calls it.</param>
    /// <param name="Door">The way out it is; null for any other thing.</param>
    /// <param name="Barrier">The barrier it is; null for any other thing.</param>
    private sealed record OutlinedThing(string Name, AuthoredDoor? Door, PlacedBarrier? Barrier);

    /// <summary>Where <paramref name="laid"/> goes in among the things of a room's file, as <see cref="PlaceOf(LaidThing, Node, Room, Node, Node)"/> puts it in the room.</summary>
    /// <param name="laid">What is laid.</param>
    /// <param name="standing">The things in order, and what was laid among them before.</param>
    /// <param name="last">What one laid beside comes straight after, by its name.</param>
    private static int PlaceOf(LaidThing laid, List<OutlinedThing> standing, string last)
    {
        switch (laid.Place)
        {
            case LaidPlace.Beside:
                return standing.FindIndex(each => each.Name == last) + 1;
            case LaidPlace.AmongWaysOut:
                string[] ways = [.. standing.Where(each => each.Door is not null).Select(each => each.Name)];
                int before = Among(ways, laid.Name);
                return ways.Length == 0 ? standing.Count : before < ways.Length ? standing.FindIndex(each => each.Name == ways[before]) : standing.FindIndex(each => each.Name == ways[^1]) + 1;
            case LaidPlace.Last:
                return standing.Count;
            default:
                throw new InvalidOperationException($"\"{laid.Name}\" is laid at {laid.Place}, which nothing a room's outline is told by is.");
        }
    }

    /// <summary>
    /// The thing <paramref name="name"/> as its room's file says, in no room: to be asked what it lays, and let go of. What stands
    /// on one of a kind is made too, as a door's caps are, which it lays; what stands on one made from a definition is not asked for.
    /// </summary>
    /// <param name="thing">What the file says of it.</param>
    /// <param name="name">What the room calls it.</param>
    /// <param name="at">Where it is written, which an error names.</param>
    /// <param name="content">What one made from a definition is made by.</param>
    /// <param name="definition">The game, which says what kinds of thing there are.</param>
    /// <exception cref="JsonReadException">It is of no kind there is.</exception>
    private static Node Made(JsonObject thing, string name, string at, ContentLibrary content, GameDefinition definition)
    {
        var values = new PlacedValues(thing, at);
        string defined = values.Text(RoomBuilder.Definition), kind = values.Text(RoomBuilder.Kind);
        Node made = defined.Length > 0 ? content.MakeFrom(defined)
            : (definition.AllPlacedKinds.FirstOrDefault(each => each.Name == kind) ?? throw values.Wrong($"is a \"{kind}\", which is no kind of thing a room is made of")).Make();
        made.Name = name;
        foreach ((string setting, JsonValue value) in thing.Members)
        {
            switch (setting)
            {
                case RoomBuilder.Kind or RoomBuilder.Definition:
                    break;
                case RoomBuilder.Parts:
                    foreach ((string part, JsonValue of) in defined.Length == 0 && value is JsonObject parts ? parts.Members : [])
                    {
                        if (of is JsonObject one)
                            made.AddChild(Made(one, part, $"{at}.{RoomBuilder.Parts}.{part}", content, definition));
                    }

                    break;
                case RoomBuilder.At:
                    ((Node2D)made).Position = values.Place;
                    break;
                default:
                    (StringName property, Variant given) = PlacedSettings.Read(made, setting, value, $"{at}.{setting}");
                    made.Set(property, given);
                    break;
            }
        }

        return made;
    }
}
