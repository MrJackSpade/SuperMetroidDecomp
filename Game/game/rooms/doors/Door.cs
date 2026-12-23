using Engine.World;
using Engine.Shared;
using Godot;

namespace Game;

/// <summary>
/// A door of this game: a way out of a room that knows what the cartridge's door knows of the passage through it,
/// each fact of its own side alone. Samus is carried through by <see cref="DoorTransitionMode"/>, which reads the
/// door she leaves by as it stands and the door she arrives at as the world's index gives it (<see cref="AuthoredDoor"/>),
/// so that a door may lead to any other the world's layout joins it to. One with no region and leading nowhere is a
/// way in alone, as the foot of a sand fall is.
/// </summary>
[Tool]
public partial class Door : RoomExit
{
    /// <summary>The way Samus travels through a door.</summary>
    public enum Way
    {
        /// <summary>To the right.</summary>
        Right,

        /// <summary>To the left.</summary>
        Left,

        /// <summary>Downward.</summary>
        Down,

        /// <summary>Upward.</summary>
        Up,
    }

    /// <summary>The way Samus travels through it, leaving by it.</summary>
    [Export]
    public Way Travel { get; set; }

    /// <summary>How far Samus is moved along the way of travel on each update of the scroll as she arrives through it, in pixels.</summary>
    [Export]
    public double SamusStep { get; set; }

    /// <summary>
    /// Whether its room's tiles are shown through the scroll of a passage through it, in the colours the passage leaves
    /// lit: so for every door but those of a room that shows only what stands in it through its doors. A passage shows
    /// tiles only when both its doors do.
    /// </summary>
    [Export]
    public bool ShowsTilesThrough { get; set; } = ShowsTilesUnlessTold;

    /// <summary>Whether a door whose scene says nothing of it shows its room's tiles through a passage's scroll.</summary>
    private const bool ShowsTilesUnlessTold = true;

    /// <summary>
    /// Whether leaving by it into another area exchanges the explored maps the cartridge keeps
    /// (<see cref="Compatibility.KeptExploredMaps"/>): so for every door but the escape's from the Climb down into
    /// Tourian, which leaves the live map as it is.
    /// </summary>
    [Export]
    public bool ExchangesExploredMaps { get; set; } = true;

    /// <summary>The width and height of a tile of this game's rooms, in pixels.</summary>
    private const int TileSize = 16;

    /// <summary>The door <paramref name="door"/> as authored, apart from its room, whose file gives it <paramref name="values"/> and which has <paramref name="barriers"/>.</summary>
    /// <exception cref="Rebirth.Json.JsonReadException">It names a room to lead to and no exit there, or an exit and no room.</exception>
    /// <param name="door">The room's file and the door's name in it.</param>
    /// <param name="values">What the room's file sets on the door's node, its place among them.</param>
    /// <param name="barriers">Every barrier the room's file places, of which the caps that stand at the door are picked out.</param>
    public static AuthoredDoor Authored(ExitRef door, PlacedValues values, IReadOnlyList<PlacedBarrier> barriers)
    {
        AuthoredExit exit = Authored(door, values);
        PixelRect doorway = AreaOf(values);
        Vector2 at = values.Place;
        return new AuthoredDoor(exit.Ref, exit.LeadsTo, exit.ArrivalPoint, values.Choice<Way>("travel"), values.Number("samus_step"),
            values.Flag("shows_tiles_through", missing: ShowsTilesUnlessTold), PixelPosition.FromWhole(Mathf.RoundToInt(at.X), Mathf.RoundToInt(at.Y)),
            new Vector2I(doorway.Width, doorway.Height),
            [.. HeadsOf(door.Exit, doorway, barriers, static barrier => barrier, TileSize).Select(cap => cap.DataFile)]);
    }

    /// <summary>The door as authored, apart from its room, where it is not the room's file that places it but a thing of the room that lays it (<see cref="Rooms.ILaysThings"/>).</summary>
    /// <param name="room">The room's file, by its path in the assets tree.</param>
    /// <returns>The door as <see cref="Authored(ExitRef, PlacedValues, IReadOnlyList{PlacedBarrier})"/> gives one placed, with no caps, which <see cref="CapsAt"/> tells.</returns>
    public AuthoredDoor AuthoredIn(string room)
    {
        PixelRect doorway = Area;
        return new AuthoredDoor(new ExitRef(room, Name), LeadsToRoom.Length == 0 ? null : new ExitRef(LeadsToRoom, LeadsToExit), ArrivalPoint,
            Travel, SamusStep, ShowsTilesThrough, PixelPosition.FromWhole(doorway.Left, doorway.Top), Size, []);
    }

    /// <summary>The data files of the caps of <paramref name="barriers"/> that stand at <paramref name="door"/>, in their order.</summary>
    /// <param name="door">The door as authored, whose own caps are not looked at.</param>
    /// <param name="barriers">Every barrier of its room.</param>
    public static IReadOnlyList<string> CapsAt(AuthoredDoor door, IReadOnlyList<PlacedBarrier> barriers)
    {
        ArgumentNullException.ThrowIfNull(door);
        var doorway = new PixelRect(door.At.X.Whole, door.At.Y.Whole, door.Size.X, door.Size.Y);
        return [.. HeadsOf(door.Ref.Exit, doorway, barriers, static barrier => barrier, TileSize).Select(cap => cap.DataFile)];
    }
}
