using Godot;

namespace Game;

/// <summary>
/// The arrow that says a map can be moved a way, on the pause screen's map page and the map of a saved game: one arrow,
/// whose pictures point up, turned by whole quarter turns to point each of <see cref="ScrollingMap.Ways"/> (#5552).
/// </summary>
public static class MapArrow
{
    /// <summary>
    /// How what shows the arrow lies for it to point <paramref name="way"/> with its corner at <paramref name="corner"/>. It is
    /// a turn in noughts and ones and a place in whole pixels, so every pixel of the picture lies on one of the screen's;
    /// set the whole of it at once, as a place set alone after it has the turn worked out again as an angle.
    /// </summary>
    /// <param name="way">One of <see cref="ScrollingMap.Ways"/>, by its name; any other throws.</param>
    /// <param name="size">The size of the arrow's picture, which points up, drawn from its corner.</param>
    /// <param name="corner">Where the top left corner of the arrow goes as it points that way, in the pixels of what it is drawn in.</param>
    public static Transform2D Pointing(string way, Vector2 size, Vector2 corner) => way switch
    {
        "up" => new Transform2D(new Vector2(1, 0), new Vector2(0, 1), corner),
        "right" => new Transform2D(new Vector2(0, 1), new Vector2(-1, 0), corner + new Vector2(size.Y, 0)),
        "down" => new Transform2D(new Vector2(-1, 0), new Vector2(0, -1), corner + size),
        "left" => new Transform2D(new Vector2(0, -1), new Vector2(1, 0), corner + new Vector2(0, size.X)),
        _ => throw new ArgumentOutOfRangeException(nameof(way), way, "A map's arrow points left, right, up or down."),
    };
}
