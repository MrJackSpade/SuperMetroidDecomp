using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;
using static Game.Menus.ModernFit;

namespace Game.Menus;

/// <content>
/// The drawing of the page's face, its links, its tabs, its rows and its bar.
/// </content>
internal sealed partial class ModernPage
{
    // The drawing.

    private void DrawFace()
    {
        if (_sheet is not { } sheet)
            return;
        if (sheet.Asks)
        {
            (string asked, int size) = Sized(_theme.Light, sheet.Heading, QuestionSize, _display.Size.X - 32);
            Say(_face, _theme.Light, asked, size, _theme.Ink, _display.GetCenter().X - Wide(_theme.Light, asked, size) / 2, _headingY);
            float down = _noticeY;
            foreach (string warning in Lines(_theme.Regular, sheet.Notice ?? "", RowSize, QuestionWide, int.MaxValue))
            {
                Say(_face, _theme.Regular, warning, RowSize, _theme.Muted, _display.GetCenter().X - Wide(_theme.Regular, warning, RowSize) / 2, down);
                down += 10;
            }

            return;
        }

        if (sheet.Links.Count == 0)
        {
            (string heading, int size) = Sized(_theme.Light, sheet.Heading, HeadingSize, _display.End.X - Edge - _left);
            Say(_face, _theme.Light, heading, size, _theme.Ink, _left, _headingY);
        }

        DrawTabs(sheet);
        if (sheet.Told is { } told)
            Say(_face, _theme.Regular, Fit(_theme.Regular, told, RowSize, _display.End.X - Edge - _left), RowSize, _theme.Ink, _left, _display.End.Y - ToldFoot);
        if (sheet.Notice is { } notice)
            SayLines(_face, _theme.Regular, notice, SmallSize, _theme.Muted, new Rect2(_left, _noticeY, _view.Size.X - _inset - 2 * Pad, 0), int.MaxValue);
    }

    /// <summary>How far over the display's foot what was just done is said: clear of the corner's buttons.</summary>
    private const float ToldFoot = 27;

    /// <summary>The menus along the top, this page's own lit, and the buttons that go from one to the next where there are any.</summary>
    private void DrawLinks()
    {
        if (_sheet is not { } sheet || _linkPlaces.Count != sheet.Links.Count + sheet.Side.Count)
            return;
        int links = sheet.Links.Count;
        for (int index = 0; index < links; index++)
        {
            Rect2 place = _linkPlaces[index];
            bool stood = _topAt == index;
            if (stood)
                Stand(_links, place.Position.X + _linkGap / 2, _headingY, Wide(_theme.Light, sheet.Links[index], _linkSize), LargeBar);
            Say(_links, _theme.Light, sheet.Links[index], _linkSize, stood ? _theme.Key : index == sheet.LinkAt ? _theme.Ink : _hoveredLink == index ? _theme.Muted : _theme.Dim, place.Position.X + _linkGap / 2, _headingY);
        }

        for (int index = 0; index < sheet.Side.Count; index++)
        {
            Rect2 place = _linkPlaces[links + index];
            bool stood = _topAt == links + index;
            if (stood)
                Stand(_links, place.Position.X + 6, _headingY, place.Size.X - 12, RowBar);
            Color colour = stood ? _theme.Key : sheet.Side[index].Lit ? _theme.Accent : _hoveredLink == links + index ? _theme.Ink : _theme.Muted;
            if (sheet.Side[index].Leaves)
                WayOut(_links, new Vector2(place.Position.X + 6, _headingY), colour);
            Say(_links, _theme.Regular, _sideWords[index], RowSize, colour, place.Position.X + 6 + IconRoom(sheet.Side[index]), _headingY);
        }

        if (_touch || links == 0)
            return;
        // The triggers go from any of the menus to the next, but are on a controller alone: with none held, L and R's keys do where they turn no tabs.
        float end = _linkPlaces[links - 1].End.X - _linkGap / 2;
        if (_controllerHeld)
            DrawMarks(_links, ModernCorner.LeftTrigger, ModernCorner.RightTrigger, _left, end, _headingY);
        else if (!sheet.TabsTurned)
            DrawShoulders(_links, _left, end, _headingY);
    }

    /// <summary>L and R either side of the names from <paramref name="start"/> to <paramref name="end"/>.</summary>
    private void DrawShoulders(Control on, float start, float end, float y) =>
        DrawMarks(on, ModernCorner.Letter(_session, Data.Controls.L), ModernCorner.Letter(_session, Data.Controls.R), start, end, y);

    /// <summary><paramref name="left"/> hung before the first of the names that start at <paramref name="start"/>, and <paramref name="right"/> after the last, which ends at <paramref name="end"/>.</summary>
    private void DrawMarks(Control on, string left, string right, float start, float end, float y)
    {
        ModernCorner.DrawRing(on, _theme, left, start - (_display.Size.X >= 360 ? ModernCorner.RingWidth(_theme, left) + MarkGap : 0), y, quiet: true);
        ModernCorner.DrawRing(on, _theme, right, end + MarkGap, y, quiet: true);
    }

    private void DrawTabs(ModernSheet sheet)
    {
        if (sheet.From is { } from && _tabPlaces.Count > 0)
        {
            Color colour = _hoveredTab is not null ? _theme.Ink : _theme.Muted;
            Chevron(_face, new Vector2(_left + 2, _tabsY), right: false, colour);
            Say(_face, _theme.Regular, from, RowSize, colour, _left + 9, _tabsY);
        }
        else
        {
            if (_tabPlaces.Count == 0)
                return;
            (int first, int last) = _tabsShown;
            float end = _tabPlaces[last].GetCenter().X + Wide(_theme.Strong, sheet.Tabs[last], _tabSize) / 2;
            if (first > 0)
                Chevron(_face, new Vector2(_tabPlaces[first].GetCenter().X - Wide(_theme.Strong, sheet.Tabs[first], _tabSize) / 2 - MoreTabs, _tabsY), right: false, _theme.Muted);
            if (last < _tabPlaces.Count - 1)
            {
                end += MoreTabs;
                Chevron(_face, new Vector2(end, _tabsY), right: true, _theme.Muted);
            }

            for (int tab = first; tab <= last; tab++)
            {
                Rect2 place = _tabPlaces[tab];
                bool shown = tab == sheet.Tab;
                Font font = shown ? _theme.Strong : _theme.Regular;
                float x = place.GetCenter().X - Wide(_theme.Strong, sheet.Tabs[tab], _tabSize) / 2;
                Say(_face, font, sheet.Tabs[tab], _tabSize, shown && sheet.OnTabs && _topAt is null ? _theme.Key : shown || _hoveredTab == tab ? _theme.Ink : _theme.Dim, x, _tabsY);
            }

            if (sheet.TabsTurned && !_touch)
                DrawShoulders(_face, _left, _tabsEnd ?? end, _tabsY);
        }
    }

    private void DrawRows()
    {
        if (_sheet is not { } sheet || sheet.Rows.Count != _rowPlaces.Count)
            return;
        if (sheet.Asks)
        {
            float wide = AnswerWide(sheet.Rows[sheet.Row]);
            Stand(_plane, AnswerAt(sheet.Row) - wide / 2, _rowPlaces[sheet.Row].GetCenter().Y, wide, LargeBar, PressedOf(sheet.Row));
            for (int index = 0; index < _rowPlaces.Count; index++)
            {
                (string answer, Font font) = (sheet.Rows[index].Name, index == sheet.Row ? _theme.Strong : _theme.Regular);
                Say(_plane, font, answer, AnswerSize, index == sheet.Row ? _theme.Key : _theme.Dim, AnswerAt(index) - Wide(font, answer, AnswerSize) / 2, _rowPlaces[index].GetCenter().Y);
            }

            return;
        }

        bool onRows = !sheet.OnTabs && _topAt is null;
        if (sheet.Cards)
        {
            for (int index = 0; index < _rowPlaces.Count; index++)
                DrawSaid(sheet.Rows[index], ShownAt(index), TallOf(index, _opened[index]));
            for (int index = 0; index < _rowPlaces.Count; index++)
                DrawListed(sheet.Rows[index], ShownAt(index), _opened[index], index == sheet.Row, onRows && index == sheet.Row);
            return;
        }

        if (sheet.Words is { } said)
            SayLines(_plane, _theme.Regular, said, SmallSize, _theme.Muted, new Rect2(_inset + Pad, _wordsY, _view.Size.X - _inset - 2 * Pad - 6, 0), int.MaxValue, 9.5f);
        float pixel = Math.Max(1, ModernMap.ToPixels(this).Y.Length());
        foreach ((string words, float y) in _groups)
        {
            // Brighter than the rows it heads, with a line on to where they end.
            Say(_plane, _theme.Strong, words, RowSize, _theme.Ink, _inset + Pad, y);
            float from = _inset + Pad + Wide(_theme.Strong, words, RowSize) + 7, end = _rowPlaces[0].End.X - Pad;
            _plane.DrawRect(new Rect2(from, MathF.Round(y * pixel) / pixel, Math.Max(0, end - from), 1 / pixel), _theme.Track);
        }

        for (int index = 0; index < sheet.Rows.Count; index++)
            DrawRow(sheet, index, onRows && index == sheet.Row);
    }

    /// <summary>How much of a wide page's foot the corner's buttons take.</summary>
    private const float ButtonsTall = 14;

    /// <summary>The bar beside rows that overrun their room, saying how far down them it is.</summary>
    private void DrawBar()
    {
        if (!Scrolls)
            return;
        float room = _bar.Size.Y, tall = room * _view.Size.Y / _planeHeight, x = _bar.Size.X - 1.6f;
        Round(_bar, new Rect2(x, 0, 1.2f, room), _theme.Track with { A = _theme.Track.A * 0.5f }, 0.6f);
        Round(_bar, new Rect2(x, (room - tall) * (MostScroll > 0 ? _scroll.At / MostScroll : 0), 1.2f, tall), _theme.Muted, 0.6f);
    }

    private void DrawRow(ModernSheet sheet, int index, bool chosen)
    {
        (ModernRow row, Rect2 place) = (sheet.Rows[index], _rowPlaces[index]);
        float y = MiddleOf(sheet, index), right = place.End.X - Pad, x = _inset + Pad + (row.Sub ? 9 : 0);
        // On the bar everything is dark, a warning too.
        Color dim = chosen ? _theme.Key : _theme.Muted, ink = !chosen && row.Warns ? _theme.Warning : !chosen && row.Acts ? _theme.Ink : dim, track = chosen ? _theme.Key with { A = 0.28f } : _theme.Track, accent = dim;
        Font font = chosen || row.Acts ? _theme.Strong : _theme.Regular;
        if (chosen)
            Stand(_plane, x, y, sheet.Large ? Math.Min(right - x, Math.Max(ChoiceBar, Wide(font, row.Name, NameSize(sheet)))) : right - x, sheet.Large ? LargeBar : RowBar, PressedOf(index));
        // A line that only tells something is held too, and is read as any other.
        if (row.Held && row.Mark != ModernMark.None)
        {
            float shown = chosen ? 0.7f : 0.5f;
            (ink, dim, track, accent) = (ink with { A = shown }, dim with { A = shown }, track with { A = track.A * 0.6f }, accent with { A = shown });
        }

        if (row.Mark == ModernMark.Back)
        {
            Chevron(_plane, new Vector2(x + 2, y), right: false, dim);
            Say(_plane, _theme.Regular, row.Name, RowSize, dim, x + 9, y);
            return;
        }

        float taken = 0;
        switch (row.Mark)
        {
            case ModernMark.Switch:
            {
                taken = Switch(_plane, font, row.On && (!row.Held || row.HeldAsSet), ink, dim, track, accent, right, y);
                if (row.Value.Length > 0)
                    taken += 7 + Value(row, font, dim, right - taken - 7, y, place.Size.X * 0.4f);
                break;
            }

            case ModernMark.Slider:
            {
                float figure = Figure;
                Say(_plane, font, row.Value, RowSize, ink, right - Wide(font, row.Value, RowSize), y);
                Tanks(_plane, right - figure - 6 - SliderWidth, y, SliderWidth / 10, 10, Math.Clamp(row.Level, 0, 1) * 10, track, accent);
                taken = figure + 6 + SliderWidth;
                break;
            }

            case ModernMark.Key when row.Unset is { } unset:
                taken = Wide(font, unset, RowSize);
                Say(_plane, font, unset, RowSize, chosen ? dim : _theme.Dim, right - taken, y);
                break;
            case ModernMark.Key:
            {
                string key = row.Value;
                float wide = Wide(_theme.Regular, key, SmallSize) + 9;
                Round(_plane, new Rect2(right - wide, y - 5.5f, wide, 11), track, 1);
                Say(_plane, _theme.Regular, key, SmallSize, ink, right - wide + 4.5f, y);
                taken = wide;
                break;
            }

            case ModernMark.Opens:
                Chevron(_plane, new Vector2(right - 1.5f, y), right: true, dim);
                taken = 8;
                if (row.Value.Length > 0)
                    taken += Value(row, font, dim, right - 8, y, place.Size.X * 0.55f);
                break;
            case ModernMark.Choice:
                // The marks either side show where it can be stepped: on the row chosen, and on every row where a finger steps it. A held one can't be.
                bool steps = !row.Held && (chosen || _touch);
                taken = 7 + Value(row, font, chosen ? ink : dim, right - (steps ? 7 : 0), y, place.Size.X * 0.55f);
                if (steps)
                {
                    Chevron(_plane, new Vector2(right - 1.5f, y), right: true, dim);
                    Chevron(_plane, new Vector2(right - taken - 4.5f, y), right: false, dim);
                    taken += 7;
                }

                break;
            default:
                if (row.Value.Length > 0)
                    taken = Value(row, font, dim, right, y, place.Size.X * 0.62f);
                break;
        }

        if (row.Under is not { } under)
        {
            string name = Fit(font, row.Name, RowSize, right - taken - (row.Changed ? 14 : 6) - x);
            Say(_plane, font, name, RowSize, ink, x, y);
            if (row.Changed)
                _plane.DrawCircle(new Vector2(x + Wide(font, name, RowSize) + 5.5f, y), 1.5f, chosen ? _theme.Key : _theme.Accent, antialiased: true);
            return;
        }

        int size = NameSize(sheet);
        Say(_plane, font, Fit(font, row.Name, size, right - taken - 6 - x), size, ink, x, y);
        SayLines(_plane, _theme.Regular, under, UnderSize(sheet), chosen ? _theme.Muted : _theme.Dim, new Rect2(x, place.Position.Y + NameTall(sheet) + 1, right - x, 0), int.MaxValue, UnderStep(sheet));
    }

    private float Value(ModernRow row, Font font, Color colour, float right, float y, float most)
    {
        string shown = Fit(font, row.Value, RowSize, most);
        float wide = Wide(font, shown, RowSize);
        Say(_plane, font, shown, RowSize, colour, right - wide, y);
        return wide;
    }
}
