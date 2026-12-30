using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;
using static Game.Menus.ModernFit;

namespace Game.Menus;

/// <content>
/// Where everything stands, from the display's edges: the rows, a question's answers, the links and the tabs.
/// </content>
internal sealed partial class ModernPage
{
    // Where everything stands, from the display's edges.

    private void Lay(bool fresh)
    {
        if (_sheet is not { } sheet)
            return;
        _laidSheet = sheet;
        _display = Room;
        _touch = _touchNow;
        _face.Position = Vector2.Zero;
        _rowPlaces.Clear();
        _opened.Clear();
        _groups.Clear();
        _tabPlaces.Clear();
        _linkPlaces.Clear();
        (float x, float top, float width, float height) = (_display.Position.X, _display.Position.Y, _display.Size.X, _display.Size.Y);
        bool wide = width >= 360;
        float rowHeight = _touch ? FingerRow : 16;

        _left = x + (wide ? Edge + LeftMark : 18);
        float listX = _left - Pad, listWidth = wide ? ListWide : width - 24, listEnd;
        if (sheet.Asks)
        {
            LayQuestion(sheet);
            Reach();
            return;
        }

        _headingY = top + 24;
        _tabsY = top + 50;
        bool crumb = sheet.From is not null || sheet.Tabs.Count > 0;
        float listTop = top + (crumb ? 66 : 46);
        LayLinks(sheet);
        if (crumb)
            LayTabs(sheet, x + width);
        if (sheet.Notice is { } notice)
        {
            _noticeY = listTop + 3;
            listTop += LinesOf(notice, listWidth - 2 * Pad, int.MaxValue) * 9 + (sheet.Large ? 11 : 7);
        }

        // What the row chosen is for: beside the rows where there is room for it, else under them.
        bool about = sheet.AboutLines > 0 || sheet.Rows.Any(row => row.About is not null || row.Help is not null || row.Picture is not null);
        float foot = top + height - 12;
        // As many lines as the longest of the page's take, so that the rows keep their room from one to the next.
        float lines = sheet.AboutLines > 0 ? 9 * sheet.AboutLines : about ? 9 * Math.Max(1, sheet.Rows.Max(row => AboutTall(row, listWidth - 2 * Pad))) : 0;
        if (sheet.Cards)
        {
            _aboutPlace = default;
            listEnd = top + height;
        }
        else if (wide)
        {
            float aboutX = Math.Max(listX + listWidth + 18, x + width - 24 - AboutWide);
            float aboutTop = AboutTop(sheet);
            _aboutPlace = new Rect2(aboutX, aboutTop, x + width - 24 - aboutX, top + height - 36 - aboutTop);
            // Above the corner's buttons, which reach under the rows.
            listEnd = foot - ButtonsTall;
        }
        else
        {
            foot -= 14;
            _aboutPlace = new Rect2(_left, foot - lines, listWidth - 2 * Pad, lines);
            listEnd = about ? _aboutPlace.Position.Y - 7 : foot;
        }

        // The rows can be pressed from the display's own edge on.
        _inset = listX - x;
        float at = 0;
        string? group = null;
        for (int index = 0; index < sheet.Rows.Count; index++)
        {
            ModernRow row = sheet.Rows[index];
            if (row.Group is { Length: > 0 } named && named != group && row.Mark != ModernMark.Back)
            {
                at += at > 0 ? GroupGap : 2;
                _groups.Add((named, at + GroupNameY));
                at += GroupTall;
            }
            else if (row.Group is null && group is not null)
            {
                // What is in no group stands off from the last of one.
                at += GroupGap;
            }

            group = row.Group;
            float tall = row.Under is { } under ? NameTall(sheet) + LinesOf(under, listWidth - 2 * Pad, int.MaxValue, UnderSize(sheet)) * UnderStep(sheet) + (sheet.Large ? 14 : 5) : rowHeight;
            _rowPlaces.Add(new Rect2(0, at, _inset + listWidth, tall));
            at += tall + 1;
        }

        if (sheet.Words is { } words)
        {
            _wordsY = at + (at > 0 ? 8 : 0);
            at = _wordsY + LinesOf(words, listWidth - 2 * Pad, int.MaxValue) * 9.5f + 2;
        }

        _planeHeight = at;
        if (sheet.Cards)
        {
            // Listed from one place, or under what is said over them where that reaches further, the map beside them where there is room.
            float end = wide ? _left - x + 157 : width - 18;
            for (int index = 0; index < _rowPlaces.Count; index++)
                _rowPlaces[index] = new Rect2(0, 0, end, ListedTall);
            _listedY = Math.Max(top + 48 - listTop, 0);
            Unfold();
            float mapX = end + 40, mapWide = width - mapX - 14;
            _mapPlace = wide ? new Rect2(x + mapX, top + 46, mapWide, mapWide * _zebes.Box.Size.Y / _zebes.Box.Size.X) : default;
            _planeHeight = 0;
        }

        float room = listEnd - listTop;
        _bar.Position = _view.Position = new Vector2(x, listTop);
        _view.Size = new Vector2(sheet.Cards ? width : _inset + listWidth + 6, room);
        _scroll.LetGo();
        if (fresh)
            _scroll.Top();
        _scroll.Keep(MostScroll);
        ScrollToRow();
        Glide(1);
        Reach();
    }

    /// <summary>Makes each part as large as what is drawn on it: one is not drawn while its own box, however small, is off the display, as a sheet's is on its way in.</summary>
    private void Reach()
    {
        Size = _map.Size = _face.Size = _links.Size = _display.End;
        _plane.Size = _pictures.Size = new Vector2(_view.Size.X, Math.Max(_view.Size.Y, _planeHeight));
        _bar.Size = _view.Size;
        ShowScroll();
        _planeGone.GetParent<Control>().Position = _goneAt - _view.Position;
    }

    /// <summary>A question a little over the display's middle, and its answers under it, each with room to be pressed.</summary>
    private void LayQuestion(ModernSheet sheet)
    {
        const float Tall = 30;
        Vector2 middle = _display.GetCenter();
        // What it costs is said between the question and its answers.
        float said = sheet.Notice is { } costs ? 7 + (LinesOf(costs, QuestionWide, int.MaxValue, RowSize) - 1) * 5 : 0;
        (_headingY, _noticeY) = (middle.Y - 17 - said, middle.Y + 6 - said);
        float across = 0;
        foreach (ModernRow row in sheet.Rows)
        {
            float each = AnswerWide(row) + AnswerGap;
            _rowPlaces.Add(new Rect2(across, 0, each, Tall));
            across += each;
        }
        _aboutPlace = default;
        _bar.Position = _view.Position = new Vector2(middle.X - across / 2, middle.Y + 1 + said);
        _view.Size = new Vector2(across, Tall);
        _planeHeight = Tall;
        _scroll.Top();
        _scroll.LetGo();
        Glide(1);
    }

    /// <summary>The room between two answers, shared by the places they are pressed on.</summary>
    private const float AnswerGap = 28;

    /// <summary>How wide the words under a question may be.</summary>
    private float QuestionWide => Math.Min(_display.Size.X - 48, 300);

    /// <summary>How wide the bar is on an answer, its ends aside: with room about a long one, and no less than <see cref="AnswerBar"/>.</summary>
    private float AnswerWide(ModernRow row) => Math.Max(AnswerBar, Wide(_theme.Strong, row.Name, AnswerSize) + 12);

    /// <summary>The middle of an answer's word.</summary>
    private float AnswerAt(int index) => _rowPlaces[index].GetCenter().X;

    /// <summary>The room L takes before the first menu's name.</summary>
    private float LeftMark => ModernCorner.RingWidth(_theme, ModernCorner.Letter(_session, Data.Controls.L)) + MarkGap;

    /// <summary>The room the left trigger takes before the first menu's name, kept whether or not a controller is held.</summary>
    private float TriggerMark => ModernCorner.RingWidth(_theme, ModernCorner.LeftTrigger) + MarkGap;

    private void LayLinks(ModernSheet sheet)
    {
        // On a narrow display the margin has no room for the left mark, which then stands in line with the rows, the names after it.
        float x = _left + (_touch || _display.Size.X >= 360 ? 0 : TriggerMark + 2);
        float end = _display.End.X - Edge, mark = _touch ? 0 : TriggerMark;
        (_linkGap, _linkSize) = (_display.Size.X >= 360 ? 20 : 15, LinkSize);
        // The names draw together, and then are smaller, until they clear the shortest words at the far end.
        float room = end - x - mark - sheet.Side.Sum(side => Wide(_theme.Regular, side.Short, RowSize) + IconRoom(side) + 14);
        while (sheet.Links.Sum(link => Wide(_theme.Light, link, _linkSize) + _linkGap) > room && (_linkGap > 9 || _linkSize > RowSize))
        {
            if (_linkGap > 9)
                _linkGap--;
            else
                _linkSize--;
        }

        foreach (string link in sheet.Links)
        {
            float wide = Wide(_theme.Light, link, _linkSize);
            _linkPlaces.Add(new Rect2(x - _linkGap / 2, _headingY - 13, wide + _linkGap, 26));
            x += wide + _linkGap;
        }

        // Apart from the menus, at the display's far edge.
        _sideWords.Clear();
        float from = x + mark;
        float tall = _touch ? 26 : 16;
        foreach (ModernSide side in sheet.Side)
        {
            string words = end - Wide(_theme.Regular, side.Name, RowSize) - IconRoom(side) >= from ? side.Name : side.Short;
            float wide = Wide(_theme.Regular, words, RowSize) + IconRoom(side);
            _sideWords.Add(words);
            _linkPlaces.Add(new Rect2(end - wide - 6, _headingY - tall / 2, wide + 12, tall));
            end -= wide + 14;
        }
    }

    private void LayTabs(ModernSheet sheet, float displayEnd)
    {
        float tall = _touch ? 28 : 16;
        bool narrow = _display.Size.X < 360;
        _tabSize = narrow ? 9 : 10;
        _tabsShown = (0, sheet.Tabs.Count - 1);
        if (sheet.From is { } from)
        {
            _tabPlaces.Add(new Rect2(_left - 4, _tabsY - tall / 2, Wide(_theme.Regular, from, RowSize) + 18, tall));
        }
        else
        {
            // L and R stand either side of the names, which on a narrow display start in from the rows to leave L its room.
            bool marked = sheet.TabsTurned && !_touch;
            float x = _left + (marked && _display.Size.X < 360 ? LeftMark + 2 : 0);
            // The planet lies at the far end, which the names keep off; longer words are smaller. On a narrow display they reach
            // from L to R, which stands at the far edge whichever of them are shown.
            bool across = narrow && marked;
            _tabsEnd = across ? displayEnd - Edge - ModernCorner.RingWidth(_theme, ModernCorner.Letter(_session, Data.Controls.R)) - MarkGap : null;
            float end = _tabsEnd ?? (narrow ? displayEnd - 26 : _display.Position.X + _display.Size.X * PlanetFrom);
            float room = end - x - (marked && !across ? MarkGap + 6 : 0);
            float[] words = Words();
            if (narrow && Across(0, words.Length - 1) > room)
            {
                // Only some of them, as large as ever: the one chosen, and the one after it to be seen.
                int first = 0;
                while (first < sheet.Tab && !Fits(first, Math.Min(sheet.Tab + 1, words.Length - 1)))
                    first++;
                int last = Math.Clamp(sheet.Tab, first, words.Length - 1);
                while (last < words.Length - 1 && Fits(first, last + 1))
                    last++;
                // At the end of them, as many before as there is room for.
                while (first > 0 && Fits(first - 1, last))
                    first--;
                _tabsShown = (first, last);
                x += first > 0 ? MoreTabs : 0;
                room -= Arrows(first, last);
            }

            while (_tabSize > SmallSize && Across(_tabsShown.From, _tabsShown.To) > room)
            {
                _tabSize--;
                words = Words();
            }

            float Arrows(int first, int last) => (first > 0 ? MoreTabs : 0) + (last < words.Length - 1 ? MoreTabs : 0);
            bool Fits(int first, int last) => Across(first, last) + Arrows(first, last) <= room;
            float Across(int first, int last) => words[first..(last + 1)].Sum() + 9 * (last - first);
            float[] Words() => [.. sheet.Tabs.Select(tab => Wide(_theme.Strong, tab, _tabSize))];
            int gaps = _tabsShown.To - _tabsShown.From;
            float gap = sheet.Tabs.Count < 2 ? 0 : Math.Clamp((room - words[_tabsShown.From..(_tabsShown.To + 1)].Sum()) / Math.Max(gaps, 1), 9, across ? room : marked ? 13 : 17);
            for (int tab = 0; tab < words.Length; tab++)
            {
                // One not shown keeps its place in the list, with nothing to press.
                if (tab < _tabsShown.From || tab > _tabsShown.To)
                {
                    _tabPlaces.Add(default);
                    continue;
                }

                float wide = words[tab];
                // Its place reaches round its name into the gaps, though not all through a wide one, nor over L and R.
                float round = Math.Min(gap, 17);
                _tabPlaces.Add(new Rect2(x - round / 2, _tabsY - tall / 2, wide + round, tall));
                x += wide + gap;
            }
        }
    }

    /// <summary>Has the rows glide to where the row chosen is seen.</summary>
    private void ScrollToRow()
    {
        if (_sheet is { } sheet)
            _scroll.ToRow(sheet, _rowPlaces, _view.Size.Y, MostScroll);
    }

    /// <summary>Moves the rows <paramref name="share"/> of the way to where they glide to.</summary>
    private void Glide(float share) => _scroll.Glide(share, Still);

    // A row with words under its name: how large each is, and how far down it the name stands.

    private static int NameSize(ModernSheet sheet) => sheet.Large ? AnswerSize : 10;

    private static int UnderSize(ModernSheet sheet) => sheet.Large ? RowSize : SmallSize;

    private static float UnderStep(ModernSheet sheet) => sheet.Large ? 10.5f : 9;

    private static float NameTall(ModernSheet sheet) => sheet.Large ? 25 : 17;

    /// <summary>Where the middle of a row's name is, down the rows.</summary>
    private float MiddleOf(ModernSheet sheet, int row) => sheet.Rows[row].Under is null ? _rowPlaces[row].GetCenter().Y : _rowPlaces[row].Position.Y + NameTall(sheet) / 2 + 1;
}
