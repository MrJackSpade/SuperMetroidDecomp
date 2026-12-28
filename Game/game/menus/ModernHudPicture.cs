using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// A small drawing of the display in each HUD style (<see cref="HudStyles"/>), to
/// tell them apart by: a room, and where energy, ammo and the map stand over it. Plain shapes alone, none of the game's pictures.
/// </summary>
internal static class ModernHudPicture
{
    /// <summary>How large one is drawn: as wide a display as the game's.</summary>
    public static readonly Vector2 Size = new(48, 25);

    private static readonly Color Sky = new("2b3140"), Ground = new("4a5468");

    /// <summary>
    /// Draws the style <paramref name="style"/>th among those there are at <paramref name="at"/>, framed in
    /// <paramref name="frame"/> where it is the one set: CLASSIC, FLOATING, and after them the mods', whose parts stand further
    /// in from the display's edges.
    /// </summary>
    public static void Draw(CanvasItem on, int style, Vector2 at, Color ink, Color? frame)
    {
        if (frame is { } set)
            ModernPage.Round(on, new Rect2(at, Size).Grow(1.2f), set, 2.2f);
        ModernPage.Round(on, new Rect2(at, Size), Sky, 1.4f);

        // The room: its floor, a ledge and a pillar.
        void Block(float x, float y, float wide, float tall, Color colour) => on.DrawRect(new Rect2(at + new Vector2(x, y), new Vector2(wide, tall)), colour);
        Block(1, 20, 46, 4, Ground);
        Block(31, 14.5f, 16, 2.5f, Ground);
        Block(6, 12, 4, 8, Ground);

        if (style == 0)
            ModernPage.Round(on, new Rect2(at, new Vector2(Size.X, 7.5f)), Colors.Black, 1.4f, 0, 0);

        // Energy's tanks over its bar, three kinds of ammo, and the map.
        float inset = style > 1 ? 2 : 0;
        void Mark(float x, float y, float wide, float tall) => Block(x + (x < Size.X / 3 ? inset : x > Size.X * 2 / 3 ? -inset : 0), y + inset, wide, tall, ink);
        for (int tank = 0; tank < 4; tank++)
            Mark(3 + tank * 3, 1.8f, 2, 1.6f);
        Mark(3, 4.4f, 9, 1.4f);
        for (int kind = 0; kind < 3; kind++)
            Mark(18.5f + kind * 3.6f, 2.2f, 2, 3.2f);
        Mark(37, 1.6f, 8, 4.4f);
    }
}
