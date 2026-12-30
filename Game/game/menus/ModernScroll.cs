using Godot;

namespace Game.Menus;

/// <summary>
/// How far up the rows of a modern page are scrolled: where they are now and where they glide to, a finger's drag of
/// them, and from where to where they are shown once there. The page says what rows there are and how much room they
/// have, and places them by what this says; it moves no node itself.
/// </summary>
internal sealed class ModernScroll
{
    /// <summary>How far up the rows glide to.</summary>
    private float _to;

    /// <summary>How far down the view a finger came onto the rows; null while none is held on them.</summary>
    private float? _dragFrom;

    /// <summary>How far up the rows were scrolled as the finger came onto them.</summary>
    private float _dragAt;

    /// <summary>How far up the rows are scrolled now.</summary>
    public float At { get; private set; }

    /// <summary>Whether a finger held on the rows has moved far enough to scroll them.</summary>
    public bool Dragging { get; private set; }

    /// <summary>Whether a mouse's pointer moves: the rows then glide to the one chosen, not to run away under it.</summary>
    public bool Pointed { get; set; }

    /// <summary>Scrolls the rows to their top, at once.</summary>
    public void Top() => At = _to = 0;

    /// <summary>Lets go of a finger's hold on the rows.</summary>
    public void LetGo() => (_dragFrom, Dragging) = (null, false);

    /// <summary>Keeps where the rows glide to within how far they can be scrolled, <paramref name="most"/>.</summary>
    public void Keep(float most) => _to = Math.Clamp(_to, 0, most);

    /// <summary>Scrolls the rows by <paramref name="by"/>, no further than <paramref name="most"/>, on a page with none to choose.</summary>
    public void Nudge(float by, float most) => _to = Math.Clamp(_to + by, 0, most);

    /// <summary>Moves the rows <paramref name="share"/> of the way to where they glide to, or all of it where nothing is to move, <paramref name="still"/>.</summary>
    public void Glide(float share, bool still)
    {
        if (still)
            share = 1;
        At = Math.Abs(_to - At) < 0.15f ? _to : Mathf.Lerp(At, _to, share);
    }

    /// <summary>Has the rows glide to where the row chosen on <paramref name="sheet"/> is seen, in a view <paramref name="room"/> tall.</summary>
    /// <param name="sheet">The page shown, whose row chosen is scrolled to; nothing where the cursor is on its tabs or on no row.</param>
    /// <param name="rows">Where each row stands, down the rows.</param>
    /// <param name="room">How tall the view of the rows is.</param>
    /// <param name="most">How far the rows can be scrolled.</param>
    public void ToRow(ModernSheet sheet, IReadOnlyList<Rect2> rows, float room, float most)
    {
        if (sheet.OnTabs || sheet.Row < 0 || sheet.Row >= rows.Count)
            return;
        Rect2 place = rows[sheet.Row];
        // A little of the rows either side, so that there is seen to be more; the group's name with its first row.
        float before = sheet.Row == 0 || sheet.Rows[sheet.Row - 1].Group != sheet.Rows[sheet.Row].Group ? ModernPage.GroupGap + ModernPage.GroupTall : place.Size.Y + 1;
        float after = sheet.Row == rows.Count - 1 ? 0 : place.Size.Y + 1;
        _to = Math.Clamp(Math.Clamp(_to, place.End.Y + after - room, Math.Max(place.End.Y + after - room, place.Position.Y - before)), 0, most);
        // The bar jumps from row to row, and is not carried along by them.
        if (!Pointed)
            At = _to;
    }

    /// <summary>
    /// A finger held on the view at <paramref name="y"/> down it scrolls the rows once it has moved. Says whether the
    /// update is the finger's alone, and whether the rows were scrolled by it.
    /// </summary>
    /// <param name="y">How far down the view the finger is.</param>
    /// <param name="within">Whether the finger is on the view, where alone it takes hold.</param>
    /// <param name="most">How far the rows can be scrolled.</param>
    public (bool Taken, bool Moved) Drag(float y, bool within, float most)
    {
        if (_dragFrom is not { } from)
        {
            if (!within)
                return (false, false);
            (_dragFrom, _dragAt) = (y, At);
            return (true, false);
        }

        if (!Dragging && Math.Abs(y - from) < 4)
            return (true, false);
        Dragging = true;
        At = _to = Math.Clamp(_dragAt - (y - from), 0, most);
        return (true, true);
    }

    /// <summary>
    /// From where to where the rows are shown once scrolled to: from the first that is whole in the view, or its group's name,
    /// to the last, never across one. A finger's drag shows them as they pass.
    /// </summary>
    /// <param name="sheet">The page shown; one of saved games or of words alone is shown whole.</param>
    /// <param name="rows">Where each row stands, down the rows.</param>
    /// <param name="groups">The names of the groups of rows, each with how far down the rows it stands.</param>
    /// <param name="room">How tall the view of the rows is.</param>
    /// <param name="most">How far the rows can be scrolled.</param>
    public (float From, float To) Whole(ModernSheet? sheet, IReadOnlyList<Rect2> rows, IReadOnlyList<(string Words, float Y)> groups, float room, float most)
    {
        float top = _to, end = top + room;
        if (Dragging || most <= 0 || sheet is not { Cards: false, Words: null })
            return (0, float.MaxValue);
        const float Near = 0.01f;
        float from = rows.Select(place => place.Position.Y).Concat(groups.Select(group => group.Y - ModernPage.GroupNameY)).Where(y => y >= top - Near).DefaultIfEmpty(top).Min();
        float to = rows.Select(place => place.End.Y).Where(y => y <= end + Near).DefaultIfEmpty(end).Max();
        return (from, Math.Max(from, to));
    }
}
