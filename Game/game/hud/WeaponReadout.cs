using Engine.Ui;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The weapon readout: one column at the bottom right that shows what she has selected and steps as Select steps.
/// From the top: the item's picture, its count (or a sign for one that needs none), a meter, and a dot for each thing Select
/// steps through, the one selected lit. It reads play each update (<see cref="Step"/>) and draws itself
/// (<see cref="Draw"/>); it changes nothing of play.
/// </summary>
/// <remarks>
/// It answers what happens: a count climbs to a new one as a station counts, a shot kicks the count down a pixel, a
/// count reaching nought flashes white to red and shakes, and the last shot's nought shows for a while before the beam
/// does. For a player who asked for less motion nothing kicks or shakes. Her beam's meter is its charge; an item's in use
/// is as its data says (<see cref="ReadoutMeterData"/>): the grapple beam's runs out along its meter, the X-ray's opens
/// from the middle. Every colour is one the console could show, every move a whole pixel, and every fade a step of a third.
/// </remarks>
public sealed class WeaponReadout
{
    /// <summary>How many updates a count that has just reached nought shows before the beam's readout does.</summary>
    public const int PutAwayUpdates = 30;

    /// <summary>
    /// How many updates each thing it plays out lasts: the light of a charge let go fading along the meter; the picture lit as
    /// it is chosen; the count kicked down by a shot; the meter's last section flashing as she can carry more; the count
    /// flashing white to red as it reaches nought; and the sign of an endless thing bright after her beam is fired.
    /// </summary>
    private const int ChargeLight = 10, PictureLit = 3, KickUpdates = 5, PickupFlash = 50, EmptyFlash = 24, ReleaseLight = 8;

    /// <summary>The item's picture, 11 by 10 within its edge, stands this far in from the column's left.</summary>
    private const int PictureIn = 3, PictureTall = 10;

    /// <summary>How far right the column stands from its place on each update after its count reaches nought, in its pixels; still once they run out.</summary>
    private static readonly int[] Shake = [0, 2, -2, 2, -1, 1, -1, 0];

    /// <summary>What its colours are lightened toward, and darkened toward.</summary>
    private static readonly Color White = Colors.White, Black = Colors.Black;

    /// <summary>How many updates it has read play on, which all its times are counted by.</summary>
    private int _updates;

    /// <summary>What it read on the last update; null before its first.</summary>
    private ReadoutInput? _last;

    /// <summary>The item it shows, by name; empty for her beam.</summary>
    private string _shown = "";

    /// <summary>
    /// The updates on which what it shows last changed, last fired, and her beam was last fired; long past until they happen.
    /// And the one on which what is selected came into use, below nothing while it is not.
    /// </summary>
    private int _selectedAt = -99, _firedAt = -99, _releasedAt = -99, _usedAt = -1;

    /// <summary>Whether her beam was fully charged as it was last fired.</summary>
    private bool _releasedCharged;

    /// <summary>The item whose count last reached nought, and the one she could last carry more of, each with the update it happened on.</summary>
    private (string Item, int At) _emptied = ("", -99), _picked = ("", -99);

    /// <summary>The update until which it goes on showing the item that has run out in place of what is selected; below nothing when it does not.</summary>
    private int _awayUntil = -1;

    /// <summary>The counts climbing to what she has, by item: the count each climbs from, and the update it began on.</summary>
    private readonly Dictionary<string, (int From, int At)> _climbs = new(StringComparer.Ordinal);

    /// <summary>What it shows: what she has selected, or, for a while after the last of it went, the item that ran out.</summary>
    public string Shown => _shown;

    /// <summary>The count it shows of <paramref name="item"/>: what she has, or where a climb to it has got to.</summary>
    /// <param name="item">What is counted, by its name in her inventory; one with no count, and any before the first update, reads nought.</param>
    public int ShownCount(string item)
    {
        if (_last is not { } input || !input.Ammo.TryGetValue(item, out var ammo))
            return 0;
        int amount = Math.Max(0, ammo.Amount);
        return _climbs.TryGetValue(item, out var climb) ? WeaponReadoutRules.Climbing(climb.From, amount, _updates - climb.At) : amount;
    }

    /// <summary>Reads play for an update.</summary>
    /// <param name="input">Play as it stands, which is set against the update before to tell what has happened; the first of all plays nothing out.</param>
    public void Step(ReadoutInput input)
    {
        _updates++;
        if (_last is not { } last)
        {
            (_last, _shown) = (input, input.Selected);
            return;
        }

        foreach ((string item, (int amount, int capacity)) in input.Ammo)
        {
            if (!last.Ammo.TryGetValue(item, out var before))
                continue;
            if (amount > before.Amount)
                _climbs[item] = (ShownCountBefore(item, before.Amount), _updates);
            if (capacity > before.Capacity)
                _picked = (item, _updates);
            if (amount <= 0 && before.Amount > 0)
            {
                _emptied = (item, _updates);
                // The last of what she had selected puts it away: its nought shows a while before the beam does.
                if (last.Selected == item && input.Selected != item)
                    _awayUntil = _updates + PutAwayUpdates;
            }
        }

        foreach (string item in _climbs.Keys.ToList())
        {
            var climb = _climbs[item];
            int to = Math.Max(0, input.Ammo.TryGetValue(item, out var ammo) ? ammo.Amount : 0);
            if (_updates - climb.At >= WeaponReadoutRules.ClimbUpdates(climb.From, to))
                _climbs.Remove(item);
        }
        // A choice made while the nought shows ends it at once.
        if (input.Selected != last.Selected && last.Firings.Count == input.Firings.Count)
            _awayUntil = -1;
        string shownBefore = _shown;
        _shown = _awayUntil > _updates && input.Ring.Contains(_emptied.Item) ? _emptied.Item : input.Selected;
        if (_awayUntil <= _updates)
            _awayUntil = -1;
        if (_shown != shownBefore)
            _selectedAt = _updates;

        if (input.Firings.Count != last.Firings.Count)
        {
            if (input.Firings.Last == (_shown.Length == 0 ? Arsenal.Beam : input.Fires.GetValueOrDefault(_shown)))
                _firedAt = _updates;
            if (input.Firings.Last == Arsenal.Beam)
                (_releasedAt, _releasedCharged) = (_updates, last.Charge >= 1);
        }
        _usedAt = input.InUse ? _usedAt < 0 ? _updates : _usedAt : -1;
        _last = input;

        int ShownCountBefore(string item, int amount) =>
            _climbs.TryGetValue(item, out var climb) ? WeaponReadoutRules.Climbing(climb.From, Math.Max(0, amount), _updates - 1 - climb.At) : Math.Max(0, amount);
    }

    /// <summary>
    /// Draws the column as it stands after the last update read: its top left corner at <paramref name="corner"/>, each pixel of
    /// it <paramref name="scale"/> of the HUD's, its beam's picture and colour by what she <paramref name="can"/> do; kicked and
    /// shaken where the HUD <paramref name="moves"/>.
    /// </summary>
    /// <param name="on">The HUD's drawing, which the column is added to.</param>
    /// <param name="look">The pictures and colours it is drawn with.</param>
    /// <param name="corner">Where on the HUD the column stands when nothing shakes it.</param>
    /// <param name="scale">1 for the smaller size of it, 2 for the larger.</param>
    /// <param name="can">Asked whether she has an ability, by its name, to tell which beam she fires.</param>
    /// <param name="moves">False for a player who asked for less motion: the count is then neither kicked nor shaken.</param>
    public void Draw(HudDrawing on, ReadoutLook look, Vector2I corner, int scale, Func<string, bool> can, bool moves)
    {
        ArgumentNullException.ThrowIfNull(on);
        ArgumentNullException.ThrowIfNull(look);
        if (_last is not { } input)
            return;
        var pen = new ReadoutPen(on, corner, scale);
        int left = 0, bottom = WeaponReadoutRules.Height;
        string item = _shown;
        Color colour = look.ColourOf(item, can), low = new(look.Data.Low), empty = new(look.Data.Empty);
        bool counted = input.Ammo.TryGetValue(item, out var ammo);

        // The dots: one for each thing Select steps through, the shown one lit, an item with none left hollow.
        int dotsFrom = left + WeaponReadoutRules.DotsFrom(input.Ring.Count);
        for (int index = 0; index < input.Ring.Count; index++)
        {
            string each = input.Ring[index];
            int x = dotsFrom + index * 3;
            if (each == item)
                pen.Fill(x, bottom - 2, 2, 2, look.ColourOf(each, can));
            else if (input.Ammo.TryGetValue(each, out var other) && other.Amount <= 0)
            {
                pen.Fill(x, bottom - 2, 2, 1, new Color(look.Data.EmptyDot));
                pen.Fill(x, bottom - 1, 1, 1, new Color(look.Data.EmptyDot));
            }
            else
                pen.Fill(x, bottom - 2, 2, 2, new Color(look.Data.Dot));
        }

        // A count reaching nought flashes white to red and, where the HUD moves, shakes; the dots keep still.
        int sinceEmptied = _emptied.Item == item ? _updates - _emptied.At : 99;
        int shake = moves && sinceEmptied < Shake.Length ? Shake[sinceEmptied] : 0;
        int kick = moves && _updates - _firedAt < KickUpdates ? 1 : 0;
        left += shake;
        int meterTop = bottom - 8, valueTop = bottom - 17, pictureBottom = valueTop - 3;
        ReadoutMeterData? use = item.Length == 0 ? null : look.MeterOf(item);
        int held = item.Length == 0 ? input.Charge >= 0 ? (int)Math.Round(input.Charge * 60) : -1
            : use is not null && _usedAt >= 0 ? _updates - _usedAt : -1;

        if (counted)
        {
            int amount = Math.Max(0, ammo.Amount), shown = ShownCount(item);
            WeaponReadoutRules.Level level = WeaponReadoutRules.LevelOf(amount, ammo.Capacity);
            Color figures = level switch { WeaponReadoutRules.Level.Low => low, WeaponReadoutRules.Level.Empty => empty, _ => White };
            Color meter = level switch { WeaponReadoutRules.Level.Low => low, WeaponReadoutRules.Level.Empty => empty, _ => colour };
            if (sinceEmptied < EmptyFlash)
                figures = WeaponReadoutRules.Mix(White, empty, WeaponReadoutRules.Thirds(Math.Clamp((sinceEmptied - 3) / 18f, 0, 1)));
            DrawCount(pen, look, shown, ammo.Capacity, left, valueTop + kick, figures);
            DrawMeter(pen, item, shown, ammo.Capacity, left, meterTop, meter);
        }
        else
        {
            bool bright = held >= 0 || _updates - _releasedAt < ReleaseLight;
            pen.Picture(look, look.Data.Unlimited, left + PictureIn, valueTop + 2 + kick, WeaponReadoutRules.Mix(colour, White, bright ? 0.7f : 0.35f));
            DrawUse(pen, item, use, held, left, meterTop, colour);
        }

        bool lit = _updates - _selectedAt < PictureLit || (held >= 0 && (item.Length > 0 || input.Charge >= 1));
        pen.Picture(look, look.PathOf(item, lit, can), left + PictureIn, pictureBottom - PictureTall, White);
    }

    /// <summary>Draws a count in the middle of the column, with as many figures as the most she can carry has, the leading noughts dimmed.</summary>
    /// <param name="pen">What draws in the column's own pixels.</param>
    /// <param name="look">Whose figures they are.</param>
    /// <param name="shown">The count, a climb's on its way; no more than <see cref="WeaponReadoutRules.MostShown"/> of it shows.</param>
    /// <param name="capacity">The most she can carry, which says how many figures there are.</param>
    /// <param name="left">Where the column's left edge is now, shaken or not.</param>
    /// <param name="top">Where the figures' top is now, kicked or not.</param>
    /// <param name="colour">What the figures are drawn in, all of them where the count is nought.</param>
    private static void DrawCount(ReadoutPen pen, ReadoutLook look, int shown, int capacity, int left, int top, Color colour)
    {
        shown = Math.Min(shown, WeaponReadoutRules.MostShown);
        string figures = shown.ToString(System.Globalization.CultureInfo.InvariantCulture);
        int slots = WeaponReadoutRules.Slots(shown, capacity), from = left + WeaponReadoutRules.FiguresFrom(slots);
        Color dim = shown == 0 ? colour : WeaponReadoutRules.Mix(colour, Black, 0.68f);
        for (int slot = 0; slot < slots; slot++)
        {
            int pad = slots - figures.Length;
            int figure = slot < pad ? 0 : figures[slot - pad] - '0';
            pen.Figure(look, figure, from + slot * WeaponReadoutRules.FigurePitch, top, slot < pad ? dim : colour);
        }
    }

    /// <summary>Draws a counted item's meter: its sections, each filled as far as the count reaches into it, the last flashing as she can carry more.</summary>
    /// <param name="pen">What draws in the column's own pixels.</param>
    /// <param name="item">What is counted, by which it is told whether she has just come to carry more of it.</param>
    /// <param name="shown">The count, a climb's on its way.</param>
    /// <param name="capacity">The most she can carry, which the sections are cut for.</param>
    /// <param name="left">Where the column's left edge is now, shaken or not.</param>
    /// <param name="top">Where the meter's top is.</param>
    /// <param name="colour">What the filled part is drawn in; the rest is the same, darkened.</param>
    private void DrawMeter(ReadoutPen pen, string item, int shown, int capacity, int left, int top, Color colour)
    {
        Color track = WeaponReadoutRules.Mix(colour, Black, 0.72f);
        int per = WeaponReadoutRules.PerSection(capacity);
        (int From, int Width)[] sections = WeaponReadoutRules.Sections(capacity);
        float flash = _picked.Item == item ? Math.Max(0, 1 - (_updates - _picked.At) / (float)PickupFlash) : 0;
        for (int index = 0; index < sections.Length; index++)
        {
            (int from, int width) = sections[index];
            float full = Math.Clamp((shown - index * per) / (float)per, 0, 1);
            pen.Fill(left + from, top, width, 3, track);
            if (full > 0)
                pen.FillWithin(left + from, top, Math.Max(1, (int)Math.Floor(width * full + 0.5f)), 3, colour);
            if (index == sections.Length - 1 && WeaponReadoutRules.Thirds(flash) > 0)
                pen.FillWithin(left + from, top, width, 3, WeaponReadoutRules.Mix(colour, White, WeaponReadoutRules.Thirds(flash)));
        }
    }

    // An item that needs no count shows its use along its meter: her beam its charge, an item as its data says, as the
    // grapple beam its line running out and the X-ray its cone opening from the middle; at rest a full bar.
    /// <summary>Draws the meter of a thing that needs no count: how far it is in use, or a full bar at rest.</summary>
    /// <param name="pen">What draws in the column's own pixels.</param>
    /// <param name="item">What it is, by name; empty for her beam, whose meter is its charge.</param>
    /// <param name="use">How the item's meter fills as it is used; null for one that shows nothing of it, and for her beam.</param>
    /// <param name="held">How many updates it has been in use, or for her beam how far it is charged, in sixtieths; below nothing while neither.</param>
    /// <param name="left">Where the column's left edge is now, shaken or not.</param>
    /// <param name="top">Where the meter's top is.</param>
    /// <param name="colour">The item's own, which the bar at rest darkens and the filled part lightens.</param>
    private void DrawUse(ReadoutPen pen, string item, ReadoutMeterData? use, int held, int left, int top, Color colour)
    {
        const int width = WeaponReadoutRules.Column;
        Color rest = WeaponReadoutRules.Mix(colour, Black, 0.25f), lit = WeaponReadoutRules.Mix(colour, White, 0.45f), hot = WeaponReadoutRules.Mix(colour, White, 0.8f);
        if (item.Length == 0 && held >= 0)
        {
            float charge = Math.Min(1, held / 60f);
            pen.Fill(left, top, width, 3, WeaponReadoutRules.Mix(colour, Black, 0.62f));
            pen.FillWithin(left, top, (int)Math.Round(width * charge), 3, charge >= 1 ? hot : lit);
            return;
        }
        pen.Fill(left, top, width, 3, rest);
        int released = _updates - _releasedAt;
        if (item.Length == 0 && released < ChargeLight)
            pen.FillWithin(left, top, width, 3, WeaponReadoutRules.Mix(_releasedCharged ? hot : lit, rest, WeaponReadoutRules.Thirds(released / (float)ChargeLight)));
        else if (use is { } meter && held >= 0)
        {
            float share = Math.Min(1, held / (float)meter.Updates);
            if (meter.From == ReadoutMeterData.Middle)
            {
                int half = (int)Math.Round((width - 1) / 2 * share);
                pen.FillWithin(left + (width - 1) / 2 - half, top, 2 * half + 1, 3, lit);
            }
            else if (meter.From == ReadoutMeterData.Left)
            {
                pen.FillWithin(left, top, (int)Math.Round(width * share), 3, lit);
            }
            else
            {
                throw new ContentException(ReadoutLook.DataFile, $"says the meter of \"{item}\" fills from \"{meter.From}\", which is neither \"{ReadoutMeterData.Left}\" nor \"{ReadoutMeterData.Middle}\".");
            }
        }
    }
}
