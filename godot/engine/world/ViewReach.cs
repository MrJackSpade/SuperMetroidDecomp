using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// How far across and down the camera could ever show of a room from where the player can now get: what a display
/// larger than the standard screen may show without showing what lies behind a wall the player cannot yet pass.
/// Presentation alone.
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
    public (int Start, int End)? Across(PixelRect view) => Along(view, across: true);

    /// <summary>The same, down, at where across the camera's view is.</summary>
    public (int Start, int End)? Down(PixelRect view) => Along(view, across: false);

    /// <summary>
    /// How far one way the camera could show from the tiles the player can get to whose camera's view would meet
    /// <paramref name="view"/> the other way: from each, the camera keeps the player at its place in the view.
    /// </summary>
    private (int Start, int End)? Along(PixelRect view, bool across)
    {
        if (_wrong)
            return null;
        (int Most, int Least) acrossPlaces = (Math.Max(_places.Right, _places.Left), Math.Min(_places.Right, _places.Left));
        (int Most, int Least) downPlaces = (Math.Max(_above.Rising, _above.Otherwise), Math.Min(_above.Rising, _above.Otherwise));
        int start = int.MaxValue, end = int.MinValue;
        for (int row = 0; row < _rows; row++)
        {
            for (int column = 0; column < _columns; column++)
            {
                if (!_reached[row * _columns + column])
                    continue;

                // A camera showing the player here has its corner this far before them to this far, each way.
                (int left, int right) = Shows(column, acrossPlaces, view.Width);
                (int top, int bottom) = Shows(row, downPlaces, view.Height);
                bool meets = across
                    ? top < view.Top + view.Height && bottom > view.Top
                    : left < view.Left + view.Width && right > view.Left;
                if (!meets)
                    continue;
                (int from, int to) = across ? (left, right) : (top, bottom);
                (start, end) = (Math.Min(start, from), Math.Max(end, to));
            }
        }

        return start <= end ? (start, end) : null;
    }

    /// <summary>What a camera showing the player in the tile at <paramref name="tile"/> one way could show that way.</summary>
    private (int From, int To) Shows(int tile, (int Most, int Least) places, int length) =>
        (tile * _size - places.Most, (tile + 1) * _size - places.Least + length);

    /// <summary>
    /// Checks the camera's view at <paramref name="view"/> against the reach: one that shows more of the room than the
    /// reach allows means the reach is wrong for the room, which is said in full, and the reach allows everything until the room is left.
    /// </summary>
    public void Check(PixelRect view)
    {
        // Only what the camera shows of the room itself can be past the reach: past the room's edges is no part of it.
        int left = Math.Max(view.Left, 0), right = Math.Min(view.Right, _terrain.WidthInPixels);
        int top = Math.Max(view.Top, 0), bottom = Math.Min(view.Bottom, _terrain.HeightInPixels);
        if (Across(view) is not { } across || Down(view) is not { } down
            || (left >= across.Start && right <= across.End && top >= down.Start && bottom <= down.End))
            return;
        _wrong = true;
        GD.PrintErr(
            $"[widescreen reach] In the room \"{_room}\" the camera shows {view.Left} to {view.Right} across and {view.Top} to " +
            $"{view.Bottom} down, past the reach {across.Start} to {across.End} across and {down.Start} to {down.End} down, " +
            $"with the player at ({_player.X.Whole}, {_player.Y.Whole}). The display no longer keeps to the reach in this " +
            "room until it is left.");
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
