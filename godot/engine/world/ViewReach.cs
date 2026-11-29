using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// How far across the camera could ever show of a room from where the player can now get: what a display wider than
/// the standard screen may show without showing what lies behind a wall the player cannot yet pass. Presentation alone.
/// The room has one and brings it up to date each time it shows itself.
/// </summary>
/// <remarks>
/// Where the player can get is the room's tiles a body could pass through, reached from the tile the player is in:
/// open space, slopes, and blocks that are not solid or that give way when stood on. A block a weapon breaks is a wall
/// until it is broken. The camera keeps the player at a place in its view (<see cref="Room.PlayerInView"/>, the height
/// <see cref="Room.ViewAboveWhileRising"/> and <see cref="Room.ViewAboveOtherwise"/> above them), so from each such
/// tile it could show so much either way; at the camera's height, the reach is the widest of that over the tiles it
/// could be showing from. Should the camera ever show more than the reach allows, the reach was wrong for the room: it
/// says so, in full, once, and allows everything until the room is left, so a wrong reach can never hold the display
/// against the camera.
/// </remarks>
public sealed class ViewReach
{
    private readonly Terrain _terrain;
    private readonly string _room;
    private bool[] _reached = [];
    private readonly Queue<int> _waiting = new();
    private int _columns;
    private int _rows;
    private int _size;
    private (int Right, int Left) _places;
    private (int Rising, int Otherwise) _above;
    private PixelPosition _player;

    /// <summary>Whether the reach has been found wrong for the room, and allows everything.</summary>
    private bool _wrong;

    /// <summary>A reach over <paramref name="terrain"/>, the terrain of the room named <paramref name="room"/>.</summary>
    public ViewReach(Terrain terrain, string room)
    {
        ArgumentNullException.ThrowIfNull(terrain);
        (_terrain, _room) = (terrain, room);
    }

    /// <summary>
    /// Finds where the player at <paramref name="player"/> can now get, the camera keeping them at
    /// <paramref name="placeFacingRight"/> or <paramref name="placeFacingLeft"/> across its view and
    /// <paramref name="aboveRising"/> or <paramref name="aboveOtherwise"/> below its top.
    /// </summary>
    public void Update(PixelPosition player, int placeFacingRight, int placeFacingLeft, int aboveRising, int aboveOtherwise)
    {
        (_player, _places, _above) = (player, (placeFacingRight, placeFacingLeft), (aboveRising, aboveOtherwise));
        if (_wrong)
            return;
        _size = _terrain.TileSize;
        (_columns, _rows) = (_terrain.WidthInPixels / _size, _terrain.HeightInPixels / _size);
        if (_reached.Length != _columns * _rows)
            _reached = new bool[_columns * _rows];
        Array.Clear(_reached);
        int startColumn = Math.Clamp(player.X.Whole / _size, 0, _columns - 1), startRow = Math.Clamp(player.Y.Whole / _size, 0, _rows - 1);
        Reach(startColumn, startRow);
        while (_waiting.Count > 0)
        {
            int cell = _waiting.Dequeue();
            int column = cell % _columns, row = cell / _columns;
            if (column > 0 && _terrain.IsPassable(column - 1, row))
                Reach(column - 1, row);
            if (column < _columns - 1 && _terrain.IsPassable(column + 1, row))
                Reach(column + 1, row);
            if (row > 0 && _terrain.IsPassable(column, row - 1))
                Reach(column, row - 1);
            if (row < _rows - 1 && _terrain.IsPassable(column, row + 1))
                Reach(column, row + 1);
        }
    }

    /// <summary>
    /// How far across the camera could show, at the height of a camera's view at <paramref name="view"/>, from where
    /// the player can get: from one pixel to just short of another. Null where the reach has been found wrong.
    /// </summary>
    public (int Start, int End)? Across(PixelRect view)
    {
        if (_wrong)
            return null;
        int most = Math.Max(_places.Right, _places.Left), least = Math.Min(_places.Right, _places.Left);
        int aboveMost = Math.Max(_above.Rising, _above.Otherwise), aboveLeast = Math.Min(_above.Rising, _above.Otherwise);
        int start = int.MaxValue, end = int.MinValue;
        for (int row = 0; row < _rows; row++)
        {
            // A camera showing the player in this row has its top from this far above them to this far.
            int top = row * _size, bottom = top + _size;
            if (top - aboveMost >= view.Top + view.Height || bottom - aboveLeast + view.Height <= view.Top)
                continue;
            for (int column = 0; column < _columns; column++)
            {
                if (!_reached[row * _columns + column])
                    continue;
                start = Math.Min(start, column * _size - most);
                end = Math.Max(end, (column + 1) * _size - least + view.Width);
            }
        }

        return start <= end ? (start, end) : null;
    }

    /// <summary>
    /// Checks the camera's view at <paramref name="view"/> against the reach: one that shows more of the room than the
    /// reach allows means the reach is wrong for the room, which is said in full, and the reach allows everything until the room is left.
    /// </summary>
    public void Check(PixelRect view)
    {
        // Only what the camera shows of the room itself can be past the reach: past the room's edges is no part of it.
        int left = Math.Max(view.Left, 0), right = Math.Min(view.Right, _terrain.WidthInPixels);
        if (Across(view) is not { } across || (left >= across.Start && right <= across.End))
            return;
        _wrong = true;
        GD.PrintErr(
            $"[widescreen reach] In the room \"{_room}\" the camera shows across {view.Left} to {view.Right} (top {view.Top}), " +
            $"past the reach {across.Start} to {across.End}, with the player at ({_player.X.Whole}, {_player.Y.Whole}). " +
            "The display no longer keeps to the reach in this room until it is left.");
    }

    private void Reach(int column, int row)
    {
        int cell = row * _columns + column;
        if (_reached[cell])
            return;
        _reached[cell] = true;
        _waiting.Enqueue(cell);
    }
}
