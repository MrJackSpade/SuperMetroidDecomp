using Godot;

namespace Game.Menus;

/// <summary>
/// The turn from one tab of a modern page to another: the rows of the tab turned from go the way it is turned, and those
/// of the one turned to come after them. The page says which rows are which and steps it; this counts the turn and
/// moves and fades them by it. How long it takes and how far the rows move are data (<see cref="ModernTurnData"/>).
/// </summary>
internal sealed class ModernTurn
{
    /// <summary>How long a turn takes and how far its rows move, as the data has them.</summary>
    private readonly ModernTurnData _data;

    /// <summary>How many updates ago a tab was turned to, and which way: 1 on, -1 back.</summary>
    private int _turned, _way = 1;

    /// <summary>A turn long over, by <paramref name="data"/>'s times.</summary>
    /// <param name="data">How long a turn takes and how far its rows move.</param>
    public ModernTurn(ModernTurnData data) => (_data, _turned) = (data, data.Updates);

    /// <summary>How many updates after a turn began the rows turned to are there.</summary>
    public int Updates => _data.Updates;

    /// <summary>The way the next tab is turned to, where it is not told by where the two stand: round past an end.</summary>
    private int? _wayNext;

    /// <summary>Whether a turn is still shown: its rows are not yet there.</summary>
    public bool Turning => _turned < Updates;

    /// <summary>How many updates ago the tab shown was turned to, no more than <see cref="Updates"/>.</summary>
    public int Since => _turned;

    /// <summary>Tells which way the tab shown next is turned to: <paramref name="way"/> 1 on, -1 back.</summary>
    public void Tell(int way) => _wayNext = way;

    /// <summary>The way told for the next turn, which is told no longer; null where none was.</summary>
    public int? TakeTold()
    {
        int? way = _wayNext;
        _wayNext = null;
        return way;
    }

    /// <summary>A turn begins, <paramref name="way"/> 1 on, -1 back.</summary>
    public void Begin(int way) => _way = way;

    /// <summary>Shows the turn from one tab to another <paramref name="updates"/> after it began; with motion reduced the rows only fade.</summary>
    /// <param name="updates">How many updates after it began.</param>
    /// <param name="page">The page, by whose place on the display the rows are kept to its own pixels.</param>
    /// <param name="plane">The rows of the tab turned to.</param>
    /// <param name="said">What the row chosen of that tab is for.</param>
    /// <param name="planeGone">The rows of the tab turned from, hidden once they have gone.</param>
    /// <param name="saidGone">What the row chosen of that tab was for, hidden with them.</param>
    /// <param name="bar">The bar beside the rows, which comes with those turned to.</param>
    /// <param name="still">Whether motion is reduced, so that nothing moves.</param>
    public void Show(int updates, Control page, Control plane, Control said, Control planeGone, Control saidGone, Control bar, bool still)
    {
        _turned = Math.Min(Updates, updates);
        float gone = Math.Min(1, _turned / (float)_data.GoUpdates), left = 1 - Math.Clamp((_turned - _data.ComeAfter) / (float)(Updates - _data.ComeAfter), 0, 1);
        float pixel = Math.Max(1, ModernMap.ToPixels(page).X.Length());
        // They come fast and slow into place.
        void Put(Control rows, float along, float shown)
        {
            rows.Position = new Vector2(still ? 0 : MathF.Round(_way * along * pixel) / pixel, rows.Position.Y);
            rows.Modulate = new Color(1, 1, 1, shown);
        }

        Put(plane, _data.ComeFar * left * left * left, 1 - left);
        Put(said, _data.ComeFar * left * left * left, 1 - left);
        Put(planeGone, -_data.GoFar * gone, 1 - gone);
        Put(saidGone, -_data.GoFar * gone, 1 - gone);
        bar.SelfModulate = new Color(1, 1, 1, 1 - left);
        if (gone >= 1)
            planeGone.Visible = saidGone.Visible = false;
    }
}
