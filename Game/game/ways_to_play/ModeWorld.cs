using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>
/// The world as its rooms' scenes give it, as a way to play's code reads it (#5242, <c>mode:world()</c>): its rooms, its
/// exits, the places items lie and what each item type gives. Read-only: code that lays the world out anew gives the
/// game a layout (<see cref="ModeLayout"/>).
/// </summary>
/// <param name="Rooms">Every room.</param>
/// <param name="Exits">Every exit.</param>
/// <param name="ItemPlaces">Every place an item lies, with the item type that lies there.</param>
/// <param name="ItemTypes">Every item type that lies anywhere, with what it gives.</param>
[ModRecord("world")]
public sealed record ModeWorld(IReadOnlyList<ModeRoom> Rooms, IReadOnlyList<ModeExit> Exits, IReadOnlyList<ModeItemPlace> ItemPlaces, IReadOnlyList<ModeItemType> ItemTypes)
{
    /// <summary>The world of <paramref name="index"/>, its item types read from <paramref name="content"/>.</summary>
    /// <param name="index">The authored world, whose rooms, exits and items are listed in the order of their names.</param>
    /// <param name="content">The game's content, any mods laid over it.</param>
    /// <exception cref="ContentException">An item type cannot be read.</exception>
    public static ModeWorld Of(WorldIndex index, ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(index);
        ArgumentNullException.ThrowIfNull(content);
        ModeRoom[] rooms = [.. index.Rooms.Order(StringComparer.Ordinal).Select(room =>
        {
            RoomPlace place = index.PlaceOf(room);
            Vector2I size = index.CellSizeOf(room);
            return new ModeRoom(room, place.Area, place.MapCell.X, place.MapCell.Y, size.X, size.Y, [.. index.ShapeOf(room).Select(ModeCell.Of)]);
        })];
        ModeExit[] exits = [.. index.Exits.OrderBy(exit => exit.Ref.Room, StringComparer.Ordinal).ThenBy(exit => exit.Ref.Exit, StringComparer.Ordinal).Select(exit =>
        {
            if (exit is not AuthoredDoor door)
                return new ModeExit(exit.Ref.Room, exit.Ref.Exit, exit.LeadsTo?.Room, exit.LeadsTo?.Exit, null, 0, [], null, null);
            Vector2I size = index.CellSizeOf(door.Ref.Room);
            return new ModeExit(door.Ref.Room, door.Ref.Exit, door.LeadsTo?.Room, door.LeadsTo?.Exit, door.Travel, door.SamusStep, door.Caps,
                ModeCell.Of(door.CellAt(size)), ModeCell.Of(door.LeftFrom(size)));
        })];
        ModeItemPlace[] places = [.. index.ItemTypes.OrderBy(item => item.Key, StringComparer.Ordinal).Select(item => new ModeItemPlace(item.Key, item.Value))];
        ModeItemType[] types = [.. index.ItemTypes.Values.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).Select(file =>
        {
            ItemType type = ItemType.Read(content, file);
            return new ModeItemType(file, type.GrantsEquipment, type.Expands, type.ExpandsBy);
        })];
        return new ModeWorld(rooms, exits, places, types);
    }
}
