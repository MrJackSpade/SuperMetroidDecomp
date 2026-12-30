using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;
using static Game.Menus.ModernFit;

namespace Game.Menus;

/// <content>
/// The saved games: the map of Zebes, and what is said of it.
/// </content>
internal sealed partial class ModernPage
{
    // The saved games: the map of Zebes, and what is said of it.

    /// <summary>What a saved game goes by: where it was saved, or that nothing is.</summary>
    private static string NameOf(ModernRow row) => row.Save?.Place ?? row.Value;

    /// <summary>How tall a saved game stands in the list, how much taller the one chosen, and how much one closed for what tells it from the others, said under its name.</summary>
    private const float ListedTall = 28, OpenTall = 34, OpenEmpty = 18, ToldTall = 9;

    /// <summary>
    /// Stands the saved games one under another, the one chosen open to what is said of it. A pointer finds them there at
    /// once, wherever they are shown on the way, so that none runs out from under it. A page newly laid is shown so from the start.
    /// </summary>
    private void Unfold()
    {
        float y = _listedY;
        for (int index = 0; index < _rowPlaces.Count; index++)
        {
            float tall = TallOf(index, index == _sheet?.Row ? 1 : 0);
            _rowPlaces[index] = _rowPlaces[index] with { Position = new Vector2(0, y), Size = new Vector2(_rowPlaces[index].Size.X, tall) };
            y += tall;
            if (_opened.Count == index)
                _opened.Add(index == _sheet?.Row ? 1 : 0);
            // With motion reduced nothing moves: what was said goes at once, and what is said now fades in where it stands.
            else if (Still && index != _sheet?.Row)
                _opened[index] = 0;
        }
    }

    /// <summary>How tall saved game <paramref name="index"/> stands, <paramref name="open"/> so far.</summary>
    private float TallOf(int index, float open)
    {
        ModernSave? save = _sheet?.Rows[index].Save;
        bool kind = save is { Kind.Length: > 0 };
        return ListedTall + Mathf.Lerp(save is null ? 0 : ToldTall, save is null ? OpenEmpty : OpenTall + (kind ? KindStep : 0), open);
    }

    /// <summary>How much of the way left a saved game opens or closes each update: most of it at once, and there in a fifth of a second.</summary>
    private const float OpenShare = 0.26f;

    /// <summary>Opens the saved game chosen and closes the one left, both at one pace, so that those past them stand still.</summary>
    private void OpenRows()
    {
        if (_sheet is not { Cards: true } sheet)
            return;
        for (int index = 0; index < _opened.Count; index++)
        {
            float to = index == sheet.Row ? 1 : 0, now = _opened[index];
            if (now == to)
                continue;
            _opened[index] = Math.Abs(to - now) < 0.01f ? to : Mathf.Lerp(now, to, OpenShare);
            _plane.QueueRedraw();
            _pictures.QueueRedraw();
        }
    }

    /// <summary>Where saved game <paramref name="index"/> is shown, on the display's own pixels, as those over it open and close.</summary>
    private Rect2 ShownAt(int index)
    {
        if (Still)
            return _rowPlaces[index];
        float y = _listedY;
        for (int over = 0; over < index; over++)
            y += TallOf(over, _opened[over]);
        float pixel = Math.Max(1, ModernMap.ToPixels(this).Y.Length());
        return new Rect2(0, MathF.Round(y * pixel) / pixel, _rowPlaces[index].Size.X, TallOf(index, _opened[index]));
    }

    /// <summary>How far through the stretch from <paramref name="from"/> to <paramref name="to"/> <paramref name="open"/> is.</summary>
    private static float Part(float open, float from, float to) => Math.Clamp((open - from) / (to - from), 0, 1);

    /// <summary>Lights the area of the saved game chosen, and dims the one left.</summary>
    private void LightAreas()
    {
        if (_sheet is not { Cards: true } sheet)
        {
            _lights.Clear();
            return;
        }

        if (sheet.Rows[sheet.Row].Save?.Area is { } area)
            _lights.TryAdd(area, 0);
        foreach ((string lit, float light) in _lights.ToArray())
        {
            bool on = lit == sheet.Rows[sheet.Row].Save?.Area;
            float now = Math.Clamp(light + (on ? 1f / 22 : -1f / 10), 0, 1);
            if (now == light)
                continue;
            _lights[lit] = now;
            _map.QueueRedraw();
        }
    }

    private void DrawMap()
    {
        if (_sheet is not { } sheet)
            return;
        if (!sheet.Cards)
        {
            if (sheet.OnTabs && _topAt is null && sheet.Tab >= 0 && sheet.Tab < _tabPlaces.Count)
            {
                float wide = Wide(_theme.Strong, sheet.Tabs[sheet.Tab], _tabSize);
                Stand(_map, _tabPlaces[sheet.Tab].GetCenter().X - wide / 2, _tabsY, wide, RowBar);
            }

            return;
        }

        if (_mapPlace.HasArea())
            _zebes.Draw(_map, _mapPlace, _lights, Still);
    }

    /// <summary>How far down the row a saved game's name stands, and the first line of what is said of it under that; and how far the next is under the kind of game, and under its time.</summary>
    private const float NameY = 14, FirstY = 34, KindStep = 13, LineStep = 14;

    /// <summary>
    /// What is said of a saved game that is open, under its name: how long and when it was played, and its energy. It
    /// comes a line at a time as there is room for it, sinking into its place, and is gone before the room is.
    /// </summary>
    private void DrawSaid(ModernRow row, Rect2 place, float tall)
    {
        float x = _left - _view.Position.X + NameX, y = place.Position.Y;
        // None of it before the row is taller than it stands closed.
        float closed = ListedTall + (row.Save is null ? 0 : ToldTall);
        float ShownOf(float line) => Math.Max(line - y - 1, closed + 1) is var from ? Part(tall, from, from + 12) : 0;
        float At(float line) => line - (Still ? 0 : 4 * (1 - ShownOf(line)));
        Color Faded(Color colour, float line) => colour with { A = colour.A * ShownOf(line) };
        if (ShownOf(y + FirstY) <= 0)
            return;
        if (row.Save is not { } save)
        {
            Say(_plane, _theme.Regular, Fit(_theme.Regular, row.About ?? "", 9, place.End.X - x), 9, Faded(_theme.Muted, y + FirstY), x, At(y + FirstY));
            return;
        }

        float line = y + FirstY, end = place.End.X;
        if (save.Kind.Length > 0)
        {
            line += KindStep;
        }

        Color ink = Faded(_theme.Ink, line);
        Say(_plane, _theme.Regular, save.Played, RowSize, ink, x, At(line));
        Say(_plane, _theme.Regular, Fit(_theme.Regular, save.When, RowSize, end - x), RowSize, Faded(_theme.Muted, line + LineStep), x, At(line + LineStep));

        // Energy as the game shows it, the tanks in two rows filled from the lower, each there is to find in its place, so
        // that it stands as wide in every saved game: one full, one empty, and fainter one not found.
        int across = Math.Max(TanksToFind, save.Tanks + 1) / 2;
        const float box = TankStep - TankGap;
        float from = end - across * TankStep + TankGap;
        for (int tank = 0; tank < 2 * across; tank++)
        {
            Color shade = tank < save.Full ? ink : new Color(ink, ink.A * (tank < save.Tanks ? 0.38f : 0.13f));
            Round(_plane, new Rect2(from + tank % across * TankStep, At(line) + (tank < across ? TankGap / 2 : -TankStep + TankGap / 2), box, box), shade, 0.5f);
        }

        string energy = $"{save.Energy:00}";
        Say(_plane, _theme.Strong, energy, FigureSize, ink, from - 5 - Wide(_theme.Strong, energy, FigureSize), At(line));
    }

    /// <summary>How many energy tanks the game has.</summary>
    private const int TanksToFind = 14;

    /// <summary>How far in a saved game's name stands, after its cell.</summary>
    private const float NameX = 22;

    private const int FigureSize = 9, KindSize = 8;

    /// <summary>How far under a closed saved game's name what tells it from the others stands.</summary>
    private const float ToldY = 15;

    private const float TankStep = 5, TankGap = 1.5f;

    /// <summary>The pictures of the page: each saved game's cell of the map.</summary>
    private void DrawPictures()
    {
        if (_sheet is not { } sheet || sheet.Rows.Count != _rowPlaces.Count)
            return;
        if (!sheet.Cards)
            return;

        for (int index = 0; index < _rowPlaces.Count; index++)
        {
            if (sheet.Rows[index].Save is not { } held)
                continue;
            var place = new Rect2(_left - _view.Position.X, ShownAt(index).Position.Y + NameY - 7, 14, 14);
            if (_opened[index] < 1)
                _zebes.DrawMark(_pictures, place, held.Area, lit: false, 1);
            if (_opened[index] > 0)
                _zebes.DrawMark(_pictures, place, held.Area, lit: true, _opened[index]);
        }
    }

    /// <summary>A saved game in the list: where it was saved, how much has been found and, where it is not open to say so, when it was saved.</summary>
    private void DrawListed(ModernRow row, Rect2 place, float open, bool chosen, bool stood)
    {
        float y = place.Position.Y + NameY, x = _left - _view.Position.X, right = place.End.X;
        // The bar and what stands on it change at once; what it leaves settles back. No word changes size.
        Color ink = chosen ? _theme.Ink : _theme.Muted.Lerp(_theme.Ink, open), named = stood ? _theme.Key : ink;
        Font font = chosen ? _theme.Strong : _theme.Regular;
        bool wide = _display.Size.X >= 360;
        int size = wide ? 11 : 10;
        if (row.Save is { } of)
        {
            // Closed, its kind and when it was saved, or how long it was played where that is not known, are said under its
            // name. The kind goes between its two places, from behind the bar and back; the rest gives way to what is said of it open.
            float gone = Still ? chosen ? 1 : 0 : open, under = x + NameX, line = y + Mathf.Lerp(ToldY, FirstY - NameY, gone), closed = 1 - Part(open, 0, 0.14f);
            if (of.Kind.Length > 0)
            {
                string kind = Fit(font, of.Kind, KindSize, right - under);
                Say(_plane, font, kind, KindSize, _theme.Muted.Lerp(_theme.Ink, open), under, line);
                under += Wide(font, kind, KindSize);
            }

            string told = (of.Kind.Length > 0 ? "  ·  " : "") + (of.When.Length > 0 ? of.When : of.Played);
            // Left off where a long kind needs the room: the saved game says it once open.
            if (!chosen && closed > 0 && under + Wide(font, told, KindSize) <= right)
                Say(_plane, font, told, KindSize, _theme.Muted with { A = _theme.Muted.A * closed }, under, line);
        }

        if (stood)
            Stand(_plane, x + NameX, y, right - x - NameX, LargeBar, _flash);
        if (row.Save is { } save)
        {
            Say(_plane, font, save.Items, 9, named, right - Wide(font, save.Items, 9), y);
            right -= Wide(_theme.Strong, "99%", 9) + 6;
        }

        else
        {
            // A new one is a thing to do, not a place left empty.
            Say(_plane, font, "+", size, ink, x + 7 - Wide(font, "+", size) / 2, y);
        }

        Say(_plane, font, Fit(font, NameOf(row), size, right - x - NameX), size, named, x + NameX, y);
    }

    /// <summary>
    /// Draws <paramref name="picture"/> <paramref name="within"/> its place, at its foot or <paramref name="fromTop"/>: a
    /// pixel of it to a pixel of the display, or to the most whole number of them that fits; of one larger than its
    /// place, its middle. It is never scaled down.
    /// </summary>
    private void Picture(Texture2D picture, Rect2 within, bool fromTop = false)
    {
        Vector2 size = picture.GetSize();
        if (within.Size.X < 20 || within.Size.Y < 20 || size.X <= 0 || size.Y <= 0)
            return;
        // How many of the display's pixels its place has, and how many of them a pixel of the picture takes.
        float perUnit = ModernMap.ToPixels(_said).X.Length();
        Vector2 room = within.Size * perUnit;
        int times = Math.Max(1, (int)Math.Min(room.X / size.X, room.Y / size.Y));
        // What of it is seen, in its own pixels: all of it, or as much about its middle as its place holds.
        var part = new Vector2(Math.Min(size.X, room.X / times), Math.Min(size.Y, room.Y / times));
        Vector2 shown = part * times / perUnit;
        _said.DrawTextureRectRegion(picture, new Rect2(within.Position.X, fromTop ? within.Position.Y : within.End.Y - shown.Y, shown), new Rect2((size - part) / 2, part));
    }
}
