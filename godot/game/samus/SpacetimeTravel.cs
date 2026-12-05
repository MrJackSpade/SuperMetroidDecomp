using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Game.Menus;

namespace Game;

/// <summary>
/// Where the Spacetime Beam sends Samus: a tap sends her to an open place picked at random in a room picked at random,
/// anywhere but Ceres; a charge resets the world, sending her down Ceres's elevator as at the game's beginning with all
/// she carries. This is the owner's design for the glitch beam (#4114, 2026-12-03), not the cartridge's memory
/// corruption: it works in any room, and the reset is not saved until she saves again at a save location.
/// </summary>
public sealed class SpacetimeTravel : ISessionService
{
    /// <summary>What the beam has asked for, if anything, on this update.</summary>
    private enum Asked
    {
        /// <summary>Nothing.</summary>
        Nothing,

        /// <summary>A warp to an open place picked at random.</summary>
        Warp,

        /// <summary>The world reset.</summary>
        Reset,
    }

    /// <summary>The draws that pick where a warp sends her.</summary>
    private readonly Random _random = new();

    private Asked _asked;

    /// <summary>The service of <paramref name="session"/>.</summary>
    public static SpacetimeTravel Of(GameSession session) => session.Service<SpacetimeTravel>();

    /// <summary>
    /// Asks for the beam's travel: the world reset for a charged shot, a warp for a tap. It takes play over as the update
    /// ends: a warp first gathers for a second, everything stopped (<see cref="SpacetimeFold"/>), as a reset has
    /// gathered over the charge.
    /// </summary>
    public void Ask(bool charged) => _asked = charged ? Asked.Reset : Asked.Warp;

    /// <inheritdoc/>
    public void BeginAgain() => _asked = Asked.Nothing;

    /// <inheritdoc/>
    public void Step(GameSession session)
    {
    }

    /// <inheritdoc/>
    public bool WantsToTakeOver => _asked != Asked.Nothing;

    /// <inheritdoc/>
    public GameMode? TakesOver(PlayingMode playing)
    {
        ArgumentNullException.ThrowIfNull(playing);
        Asked asked = _asked;
        _asked = Asked.Nothing;
        GameSession session = playing.Room.Session;
        return asked switch
        {
            Asked.Reset => GameLoad.OfSpacetimeReset(),
            Asked.Warp => new SpacetimeFold(playing, () => GameLoad.OfSpacetimeWarp(RoomOutsideCeres(session), OpenPlace)),
            _ => null,
        };
    }

    /// <summary>A room picked at random from all the game's rooms, any but Ceres's, which is the charge's.</summary>
    private string RoomOutsideCeres(GameSession session)
    {
        string[] rooms = [.. session.Definition.Rooms];
        if (rooms.Length == 0)
            throw new InvalidOperationException("The game names no rooms for the Spacetime Beam to send Samus to.");
        while (true)
        {
            string room = rooms[_random.Next(rooms.Length)];
            Room made = session.Definition.CreateRoom(room, session.Content);
            string area = made.Area;
            made.Free();
            if (area != Data.Areas.Ceres)
                return room;
        }
    }

    /// <summary>
    /// An open place in <paramref name="room"/>, as it is set up, picked at random: one where her body as it is lies
    /// wholly within the room and meets nothing solid, in the air or not, in a liquid or not. The places tried are her
    /// middle at each block's middle across and at each block's middle down; a room with none open fails loudly.
    /// </summary>
    private PixelPosition OpenPlace(Room room)
    {
        Player samus = room.Player;
        var body = new PixelRect(-samus.HalfWidth, -samus.HalfHeight, samus.HalfWidth * 2, samus.HalfHeight * 2);
        Terrain terrain = room.Terrain;
        int size = terrain.TileSize;
        var open = new List<PixelPosition>();
        for (int y = size / 2; y < terrain.HeightInPixels; y += size)
        {
            for (int x = size / 2; x < terrain.WidthInPixels; x += size)
            {
                PixelPosition place = PixelPosition.FromWhole(x, y);
                PixelRect at = body.At(place);
                if (at.Left >= 0 && at.Top >= 0 && at.Left + at.Width <= terrain.WidthInPixels && at.Top + at.Height <= terrain.HeightInPixels &&
                    room.Mover.IsFree(at, samus, samus.BodyMoves))
                {
                    open.Add(place);
                }
            }
        }

        if (open.Count == 0)
            throw new InvalidOperationException($"The room \"{room.Name}\" has no open place for the Spacetime Beam to put Samus.");
        return open[_random.Next(open.Count)];
    }
}
