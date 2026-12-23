using Engine.Ui;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The rules of the weapon readout (<see cref="WeaponReadout"/>): where its parts lie in its column, how a count is
/// coloured and laid out, how its meter is cut into sections, and how its colours keep to what the console could show.
/// </summary>
public static class WeaponReadoutRules
{
    /// <summary>How wide the column is: odd, as every part in it is, so each part centres on the same pixel.</summary>
    public const int Column = 17;

    /// <summary>How tall the column is, from the top of the item's picture to the dots' bottom.</summary>
    public const int Height = 30;

    /// <summary>How far the figures' pitch is: five pixels and a gap.</summary>
    public const int FigurePitch = 6;

    /// <summary>How much an expansion holds, the smallest section the meter has.</summary>
    public const int Expansion = 5;

    /// <summary>The most sections the meter has.</summary>
    public const int MostSections = 8;

    /// <summary>How full a count is: full, low (a quarter of what she can carry or less), or empty.</summary>
    public enum Level
    {
        /// <summary>More than a quarter of what she can carry.</summary>
        Full,

        /// <summary>A quarter of what she can carry or less, but some.</summary>
        Low,

        /// <summary>None left.</summary>
        Empty,
    }

    /// <summary>How full <paramref name="amount"/> of <paramref name="capacity"/> is.</summary>
    /// <param name="amount">What she has, which may read below nought.</param>
    /// <param name="capacity">The most she can carry.</param>
    public static Level LevelOf(int amount, int capacity) =>
        amount <= 0 ? Level.Empty : amount * 4 <= capacity ? Level.Low : Level.Full;

    /// <summary>How much each of the meter's sections holds: an expansion, or ten, twenty-five or fifty where there would be more than eight.</summary>
    /// <param name="capacity">The most she can carry, which the sections together hold.</param>
    public static int PerSection(int capacity)
    {
        foreach (int per in new[] { Expansion, 10, 25, 50, 100 })
        {
            if (capacity <= per * MostSections)
                return per;
        }
        return (capacity + MostSections - 1) / MostSections;
    }

    /// <summary>
    /// The meter's sections, from the left of the column: each its left edge and width, a pixel apart, the last running
    /// to the column's right edge.
    /// </summary>
    /// <param name="capacity">The most she can carry, which says how many sections there are; one at least.</param>
    public static (int From, int Width)[] Sections(int capacity)
    {
        int per = PerSection(capacity);
        int count = Math.Max(1, (capacity + per - 1) / per);
        double pitch = (double)Column / count;
        var sections = new (int, int)[count];
        for (int index = 0; index < count; index++)
        {
            int from = Round(index * pitch), to = Round((index + 1) * pitch);
            sections[index] = (from, to - from - (index < count - 1 ? 1 : 0));
        }
        return sections;
    }

    /// <summary>The most a count shows: three figures fill the column.</summary>
    public const int MostShown = 999;

    /// <summary>How many figures a count is shown in: as many as what she can carry needs, or as the count needs where that is more, three at most.</summary>
    /// <param name="amount">The count shown, which widens the row where it needs more figures than the most she can carry.</param>
    /// <param name="capacity">The most she can carry, by which a small count has noughts before it.</param>
    public static int Slots(int amount, int capacity) => Math.Max(Figures(Math.Min(amount, MostShown)), Figures(Math.Min(capacity, MostShown)));

    /// <summary>Where, from the column's left, a row of <paramref name="slots"/> figures starts so it centres.</summary>
    /// <param name="slots">How many figures the row has, leading noughts among them, 1 to 3.</param>
    public static int FiguresFrom(int slots) => (Column - (slots * FigurePitch - 1)) / 2;

    /// <summary>Where, from the column's left, a row of <paramref name="count"/> two-pixel dots a pixel apart starts.</summary>
    /// <param name="count">How many things Select steps through, a dot for each; more than six reach past the column.</param>
    public static int DotsFrom(int count) => (Column - (count * 3 - 1)) / 2;

    /// <summary>
    /// The count shown <paramref name="elapsed"/> updates into a climb from <paramref name="from"/> to
    /// <paramref name="to"/>, as a station counts it: one step every two updates, the climb taking 12 to 90 updates.
    /// </summary>
    /// <param name="from">The count shown as the climb began.</param>
    /// <param name="to">What she has now, shown once the climb is over.</param>
    /// <param name="elapsed">How many updates have passed since it began.</param>
    public static int Climbing(int from, int to, int elapsed)
    {
        int lasts = ClimbUpdates(from, to);
        return elapsed >= lasts ? to : from + Round((double)(to - from) * elapsed / lasts);
    }

    /// <summary>How many updates a climb from <paramref name="from"/> to <paramref name="to"/> takes.</summary>
    /// <param name="from">The count shown as it begins.</param>
    /// <param name="to">The count it ends at, whose distance from there sets how long it takes.</param>
    public static int ClimbUpdates(int from, int to) => Math.Clamp((to - from) * 2, 12, 90);

    /// <summary>A colour as the console shows it: five bits a channel, the top bits repeated below.</summary>
    /// <param name="colour">Any colour; how clear it is is dropped, and what is given back is solid.</param>
    public static Color Snap(Color colour)
    {
        static float Channel(float value)
        {
            int n = Math.Clamp((int)Math.Round(value * 255), 0, 255);
            return ((n >> 3) << 3 | n >> 5) / 255f;
        }
        return new Color(Channel(colour.R), Channel(colour.G), Channel(colour.B));
    }

    /// <summary><paramref name="from"/> taken <paramref name="share"/> of the way to <paramref name="to"/>, each channel rounded to a whole step.</summary>
    /// <param name="from">What a share of 0 gives.</param>
    /// <param name="to">What a share of 1 gives.</param>
    /// <param name="share">How far between them, from 0 to 1.</param>
    public static Color Mix(Color from, Color to, float share)
    {
        static float Channel(float a, float b, float t) => (float)Math.Round((a + (b - a) * t) * 255) / 255f;
        return new Color(Channel(from.R, to.R, share), Channel(from.G, to.G, share), Channel(from.B, to.B, share));
    }

    /// <summary>A fade's share in thirds, as the console fades by a few colours and not by transparency.</summary>
    /// <param name="share">How far a smooth fade would have come, from 0 to 1, taken to the nearest third.</param>
    public static float Thirds(float share) => (float)Math.Round(share * 3) / 3;

    /// <summary>How many figures a number is written in, one at least.</summary>
    /// <param name="value">A count or a capacity, already held to the most that is shown.</param>
    private static int Figures(int value) => Math.Max(1, value.ToString(System.Globalization.CultureInfo.InvariantCulture).Length);

    /// <summary>The nearest whole number, a half always going up.</summary>
    /// <param name="value">A place in the column in parts of a pixel, or a count part of the way through a climb.</param>
    private static int Round(double value) => (int)Math.Floor(value + 0.5);
}

/// <summary>What the weapon readout and the energy display are drawn with, as their data file gives it (<see cref="WeaponReadoutData"/>).</summary>
public sealed class ReadoutLook
{
    /// <summary>Their data file.</summary>
    public const string DataFile = "hud/readout.json";

    /// <summary>The game's content the pictures the data names are loaded from.</summary>
    private readonly ContentLibrary _content;

    /// <summary>A look of data already read and found to hold the glow maps of its ten figures.</summary>
    /// <param name="data">The pictures, letterings, places and colours it names.</param>
    /// <param name="content">The game's content those pictures and letterings are loaded from, any mods laid over it.</param>
    private ReadoutLook(WeaponReadoutData data, ContentLibrary content)
    {
        (Data, _content) = (data, content);
        (Figures, FiguresDark) = (LetterFont.Read(content, data.FigureLetters), LetterFont.Read(content, data.FigureLettersDark));
        (Auto, AutoDark) = (LetterFont.Read(content, data.Auto), LetterFont.Read(content, data.AutoDark));
    }

    /// <summary>The values of the data file.</summary>
    public WeaponReadoutData Data { get; }

    /// <summary>The lettering of the figures, each as wide as its cell.</summary>
    public LetterFont Figures { get; }

    /// <summary>The lettering of the dark edge under the figures.</summary>
    public LetterFont FiguresDark { get; }

    /// <summary>The lettering of AUTO.</summary>
    public LetterFont Auto { get; }

    /// <summary>The lettering of the dark edge under AUTO.</summary>
    public LetterFont AutoDark { get; }

    /// <summary>Reads the look <paramref name="content"/> holds.</summary>
    /// <param name="content">The game's content <see cref="DataFile"/> is read from, any mods laid over it; one whose file lists the glow maps of other than ten figures is an error.</param>
    public static ReadoutLook Read(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        WeaponReadoutData data = content.Data<WeaponReadoutData>(DataFile);
        foreach (List<string> glows in new[] { data.FigureGlows, data.FigureGlowsLarge })
        {
            if (glows.Count != 10)
                throw new ContentException(DataFile, $"lists the glow maps of {glows.Count} figures, where there are ten.");
        }

        return new ReadoutLook(data, content);
    }

    /// <summary>A picture of it, by its path.</summary>
    /// <param name="path">Where the picture lies in the assets tree, as the data names it.</param>
    public Texture2D Picture(string path) => _content.LoadTexture(path);

    /// <summary>The glow map of a picture of it, by the picture's path, for the picture drawn <paramref name="scale"/> times its size; none for a picture with none (#5157).</summary>
    /// <param name="path">Where the picture itself lies in the assets tree, beside which its glow maps do.</param>
    /// <param name="scale">How many times its size it is drawn, each size having a map of its own.</param>
    public Texture2D? GlowOf(string path, int scale) => _content.LoadMapOf(path, scale == 1 ? "glow" : $"glow_{scale}");

    /// <summary>The glow map of one of its figures, for the figure written <paramref name="scale"/> times its size.</summary>
    /// <param name="figure">The number it shows, 0 to 9.</param>
    /// <param name="scale">1, or 2 with WEAPON LARGE.</param>
    public Texture2D FigureGlow(int figure, int scale) => Picture((scale == 1 ? Data.FigureGlows : Data.FigureGlowsLarge)[figure]);

    /// <summary>The colour of the bar and the dot of <paramref name="item"/>; empty for her beam, whose colour is that of the first beam whose ability she has, as <paramref name="can"/> says.</summary>
    /// <param name="item">What it is of, by its name in her inventory; one the data does not know is an error.</param>
    /// <param name="can">Asked whether she has an ability, by its name; only her beam asks.</param>
    public Color ColourOf(string item, Func<string, bool> can) => new(item.Length == 0 ? BeamOf(can).Colour : Of(item).Colour);

    /// <summary>The picture of <paramref name="item"/>, lit or not; empty for her beam, which shows the first of its pictures whose ability she has, as <paramref name="can"/> says.</summary>
    /// <param name="item">What it is of, by its name in her inventory; one the data does not know is an error.</param>
    /// <param name="lit">Whether it is the brighter picture, shown as it is chosen and while it is in use.</param>
    /// <param name="can">Asked whether she has an ability, by its name; only her beam asks.</param>
    public Texture2D PictureOf(string item, bool lit, Func<string, bool> can) => Picture(PathOf(item, lit, can));

    /// <summary>The path of the picture of <paramref name="item"/> (<see cref="PictureOf"/>).</summary>
    /// <param name="item">What it is of, by its name in her inventory; empty for her beam.</param>
    /// <param name="lit">Whether it is the brighter picture, shown as it is chosen and while it is in use.</param>
    /// <param name="can">Asked whether she has an ability, by its name; only her beam asks.</param>
    public string PathOf(string item, bool lit, Func<string, bool> can)
    {
        if (item.Length > 0)
            return lit ? Of(item).LitPicture : Of(item).Picture;
        ReadoutBeamData beam = BeamOf(can);
        return lit ? beam.LitPicture : beam.Picture;
    }

    /// <summary>How the meter of <paramref name="item"/> shows it in use; none for an item whose meter shows nothing of its use.</summary>
    /// <param name="item">What is in use, by its name in her inventory; not her beam, whose meter is its charge.</param>
    public ReadoutMeterData? MeterOf(string item) => Of(item).Meter;

    /// <summary>How her beam is shown: as the first of the data's beams that asks for no ability or for one she has.</summary>
    /// <param name="can">Asked whether she has an ability, by its name, for each beam in the data's order.</param>
    private ReadoutBeamData BeamOf(Func<string, bool> can)
    {
        ArgumentNullException.ThrowIfNull(can);
        return Data.Beams.Find(beam => beam.Ability.Length == 0 || can(beam.Ability))
            ?? throw new ContentException(DataFile, "has no beam for one with none of its abilities.");
    }

    /// <summary>How the data shows an item: its pictures, its colour and its meter.</summary>
    /// <param name="item">Which, by its name in her inventory; one the data says nothing of is an error.</param>
    private ReadoutItemData Of(string item) =>
        Data.Items.TryGetValue(item, out ReadoutItemData? shown) ? shown : throw new ContentException(DataFile, $"does not say how \"{item}\" is shown.");
}

/// <summary>What the weapon readout reads from play each update.</summary>
/// <param name="Selected">What she has selected: an item, or "" for her beam.</param>
/// <param name="Ring">What Select steps through: "" for her beam, then each item she has, in the game's order.</param>
/// <param name="Ammo">For each item with a count she has, its count and how many she can carry.</param>
/// <param name="Fires">The weapon each item fires, for those that fire one.</param>
/// <param name="Firings">How many times a weapon has fired, and the last that did.</param>
/// <param name="Charge">How far her beam is charged, nought to one; below nought while it is not charging.</param>
/// <param name="InUse">Whether what she has selected is in use, as her grapple beam is while it is out and her X-ray scope while it is open.</param>
public readonly record struct ReadoutInput(
    string Selected, IReadOnlyList<string> Ring, IReadOnlyDictionary<string, (int Amount, int Capacity)> Ammo, IReadOnlyDictionary<string, string> Fires,
    (int Count, string Last) Firings, float Charge, bool InUse);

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

/// <summary>Draws a readout on the HUD: what it draws is placed from <paramref name="Corner"/> in its own pixels, each <paramref name="Scale"/> of the HUD's, every colour one the console could show.</summary>
/// <param name="On">The HUD's drawing, which everything is added to.</param>
/// <param name="Corner">Where on the HUD its own top left pixel is.</param>
/// <param name="Scale">How many of the HUD's pixels each of its own is across, and so how wide its edges are.</param>
internal readonly record struct ReadoutPen(HudDrawing On, Vector2I Corner, int Scale)
{
    /// <summary>Fills a rectangle, an edge about it.</summary>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="width">How wide it is, its edge not counted.</param>
    /// <param name="height">How tall it is, its edge not counted.</param>
    /// <param name="colour">What it is filled with, taken to the nearest the console could show.</param>
    public void Fill(int x, int y, int width, int height, Color colour) => On.Fill(At(x, y, width, height), WeaponReadoutRules.Snap(colour), Scale);

    /// <summary>Fills a rectangle that lies within one filled before it, if it is of any size.</summary>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="width">How wide it is; with none or less nothing is drawn.</param>
    /// <param name="height">How tall it is.</param>
    /// <param name="colour">What it is filled with, taken to the nearest the console could show.</param>
    public void FillWithin(int x, int y, int width, int height, Color colour)
    {
        if (width > 0)
            On.Fill(At(x, y, width, height), WeaponReadoutRules.Snap(colour));
    }

    /// <summary>The sides alone of a square <paramref name="side"/> pixels across, an edge about it and dark within.</summary>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="side">How wide and tall it is, its sides counted and the edge about it not.</param>
    /// <param name="colour">What its sides are drawn in; within them is the edge's colour.</param>
    public void Hollow(int x, int y, int side, Color colour)
    {
        On.Fill(At(x, y, side, side), On.Edge, Scale);
        FillWithin(x, y, side, 1, colour);
        FillWithin(x, y + side - 1, side, 1, colour);
        FillWithin(x, y + 1, 1, side - 2, colour);
        FillWithin(x + side - 1, y + 1, 1, side - 2, colour);
    }

    /// <summary>Where on the HUD a rectangle given in the readout's own pixels lies.</summary>
    /// <param name="x">How far right of the corner it begins.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="width">How wide it is, before it is scaled.</param>
    /// <param name="height">How tall it is, before it is scaled.</param>
    private Rect2I At(int x, int y, int width, int height) => new(Corner + new Vector2I(x, y) * Scale, new Vector2I(width, height) * Scale);

    /// <summary>Draws a picture of <paramref name="look"/>'s that has its own edge, by its path, what lies within the edge from that corner, in a tint, with its glow map.</summary>
    /// <param name="look">Where the picture and its glow map are loaded from.</param>
    /// <param name="path">Where the picture lies in the assets tree.</param>
    /// <param name="x">How far right of the corner what lies within its edge begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner that begins.</param>
    /// <param name="tint">What it is coloured by, white for as it is, taken to the nearest the console could show.</param>
    public void Picture(ReadoutLook look, string path, int x, int y, Color tint) =>
        On.EdgedPicture(look.Picture(path), Corner + new Vector2I(x, y) * Scale, WeaponReadoutRules.Snap(tint), Scale, look.GlowOf(path, Scale));

    /// <summary>Writes a figure of <paramref name="look"/>'s with its dark edge and its glow map, its corner there, in a tint.</summary>
    /// <param name="look">Whose figures it is one of.</param>
    /// <param name="figure">The number it shows, 0 to 9.</param>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="tint">What it is coloured by, white for as it is, taken to the nearest the console could show.</param>
    public void Figure(ReadoutLook look, int figure, int x, int y, Color tint) =>
        Words(Written(figure), look.Figures, look.FiguresDark, look.FigureGlow(figure, Scale), x, y, tint);

    /// <summary>Writes a figure of <paramref name="look"/>'s turning into another, <paramref name="share"/> of the way (<see cref="HudDrawing.TurningWords"/>), each with its glow map, its corner there, in a tint.</summary>
    /// <param name="look">Whose figures they are.</param>
    /// <param name="going">The number going, 0 to 9.</param>
    /// <param name="coming">The number coming.</param>
    /// <param name="share">How far it has turned, from 0 to 1.</param>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="tint">What it is coloured by, taken to the nearest the console could show.</param>
    public void Turning(ReadoutLook look, int going, int coming, double share, int x, int y, Color tint) =>
        On.TurningWords(
            Written(going), Written(coming), share, look.Figures, Corner + new Vector2I(x, y) * Scale, WeaponReadoutRules.Snap(tint), Scale, look.FiguresDark,
            look.FigureGlow(going, Scale), look.FigureGlow(coming, Scale));

    /// <summary>Writes words, their first letter's cell from that corner, in a tint, with their dark edge and their glow map.</summary>
    /// <param name="words">What is written.</param>
    /// <param name="lettering">The lettering it is written in.</param>
    /// <param name="dark">The lettering of its dark edge.</param>
    /// <param name="glow">Its glow map, made for the size it is written at; null for none.</param>
    /// <param name="x">How far right of the corner it begins, in the readout's pixels.</param>
    /// <param name="y">How far below the corner it begins.</param>
    /// <param name="tint">What it is coloured by, taken to the nearest the console could show.</param>
    public void Words(string words, LetterFont lettering, LetterFont dark, Texture2D? glow, int x, int y, Color tint) =>
        On.Words(words, lettering, Corner + new Vector2I(x, y) * Scale, WeaponReadoutRules.Snap(tint), Scale, dark, glow);

    /// <summary>A figure as it is written.</summary>
    /// <param name="figure">The number it shows, 0 to 9.</param>
    private static string Written(int figure) => figure.ToString(System.Globalization.CultureInfo.InvariantCulture);
}

/// <summary>
/// Her energy at the top left, in the readout's figures: a square for each tank, full or hollow, and what is left over
/// in two figures, a leading nought dimmed, flashing white to red as she is hit. Her reserves stand beside the figures
/// in amber, a square for each reserve tank filling from its bottom with what it holds, and AUTO after them while they
/// refill her energy by themselves, dimmed while they hold nothing, as the cartridge's sign is.
/// </summary>
public sealed class EnergyReadout
{
    /// <summary>How many updates the figures take to come back to white after a hit, and how much energy a tank holds.</summary>
    private const int HitFlash = 20, PerTank = 100;

    /// <summary>Where the square of tank <paramref name="tank"/>, from nought, begins, from the HUD's left edge, as <paramref name="at"/> has it.</summary>
    /// <param name="at">The places the data gives: the first row's and the second's, how far apart tanks are and how many a row has.</param>
    /// <param name="tank">Which tank, the first to fill being 0; one past the first row goes in the second, over the same columns.</param>
    internal static Vector2I TankAt(ReadoutEnergyData at, int tank) => new(at.Left + at.Pitch * (tank % at.TanksInARow), tank < at.TanksInARow ? at.TanksY : at.MoreTanksY);

    /// <summary>Where the square of reserve tank <paramref name="tank"/>, from nought, begins, from the HUD's left edge, as <paramref name="at"/> has it.</summary>
    internal static Vector2I ReserveAt(ReadoutEnergyData at, int tank) => new(at.ReservesX + at.Pitch * tank, at.ReservesY);

    /// <summary>How far across, from the HUD's left edge, her energy is drawn, as <paramref name="look"/> has it: as far as its figures, its tanks, its reserves and AUTO reach.</summary>
    /// <param name="look">The letterings and places it is drawn with.</param>
    /// <param name="tanks">How many tanks she has, full or empty.</param>
    /// <param name="reserveTanks">How many reserve tanks she has.</param>
    /// <param name="auto">AUTO, in the player's language, where her reserves refill her by themselves; null where they do not.</param>
    internal static int EndOf(ReadoutLook look, int tanks, int reserveTanks, string? auto)
    {
        ReadoutEnergyData at = look.Data.Energy;
        int figures = at.Left + at.Pitch + look.Figures.Cell.X;
        int full = tanks > 0 ? TankAt(at, Math.Min(tanks, at.TanksInARow) - 1).X + at.Square : 0;
        int reserves = reserveTanks > 0 ? ReserveAt(at, reserveTanks - 1).X + at.Square : 0;
        int refills = reserveTanks > 0 && auto is not null ? AutoX(at, reserveTanks) + WidthOf(look.Auto, auto) : 0;
        return Math.Max(Math.Max(figures, full), Math.Max(reserves, refills));
    }

    /// <summary>How wide <paramref name="words"/> are drawn: a cell each, or, where each letter is as wide as it is, as far as the last is drawn, without the gap after it.</summary>
    /// <param name="lettering">The lettering they are written in.</param>
    /// <param name="words">The words, one letter at least.</param>
    private static int WidthOf(LetterFont lettering, string words) =>
        lettering.IsMonospaced || lettering.InkOf(words[^1]) is not { } last ? lettering.WidthOf(words) : lettering.WidthOf(words) - lettering.Advance(words[^1]) + last.End.X;

    /// <summary>Where on the HUD what is drawn lies within its edge: a picture within its own, words as wide as they are drawn, and a rectangle as it is.</summary>
    /// <param name="drawn">One of the things a HUD's drawing holds.</param>
    internal static Rect2I InsideOf(HudDrawing.Drawn drawn) =>
        drawn.Text is { } text ? new Rect2I(drawn.Area.Position, new Vector2I(WidthOf(text.Lettering, text.Words) * drawn.Scale, drawn.Area.Size.Y))
        : drawn.Picture is not null && drawn.Edged ? drawn.Area.Grow(-drawn.Scale) : drawn.Area;

    private static int AutoX(ReadoutEnergyData at, int reserveTanks) => at.ReservesX + at.Pitch * reserveTanks + 1;

    /// <summary>How many updates it has been shown for, and the one she was last hit on; long past until she is.</summary>
    private int _updates, _hitAt = -99;

    /// <summary>An update has passed, in which she was hit or not: energy lost any other way (the room's heat, a drain, a shinespark) flashes nothing.</summary>
    /// <param name="hit">Whether a hit landed since the last update, which starts the flash over.</param>
    public void Step(bool hit)
    {
        _updates++;
        if (hit)
            _hitAt = _updates;
    }

    /// <summary>The colour of her figures now: white, or on its way from the colour of a hit back to it.</summary>
    /// <param name="look">Whose data gives the colour of a hit.</param>
    public Color FiguresColour(ReadoutLook look)
    {
        ArgumentNullException.ThrowIfNull(look);
        int since = _updates - _hitAt;
        return since < HitFlash ? WeaponReadoutRules.Mix(Colors.White, new Color(look.Data.Hurt), WeaponReadoutRules.Thirds(Math.Max(0, 1 - since / (float)HitFlash))) : Colors.White;
    }

    /// <summary>
    /// Draws <paramref name="energy"/> of <paramref name="tanks"/> tanks' worth, its figures turning from the one value to the
    /// other where it lies between two (<see cref="EnergyRoll"/>), and beside it <paramref name="reserve"/> of
    /// <paramref name="reserveTanks"/> reserve tanks' worth, <paramref name="auto"/> after them where it is given, the HUD's left edge
    /// at <paramref name="left"/>. Gives where among what is drawn on it the first of its two figures is, the second after it.
    /// </summary>
    /// <param name="on">The HUD's drawing, which it is added to: the tanks, then the two figures, then the reserves.</param>
    /// <param name="look">The pictures, places and colours it is drawn with.</param>
    /// <param name="left">What its places are moved by, to the display's left edge and in from it.</param>
    /// <param name="energy">All she has, a hundred of it to each full tank and the rest in the figures.</param>
    /// <param name="tanks">How many tanks she has, full or empty.</param>
    /// <param name="reserve">How much energy her reserves hold.</param>
    /// <param name="reserveTanks">How many reserve tanks she has; with none nothing of them is drawn.</param>
    /// <param name="auto">AUTO, in the player's language, where her reserves refill her by themselves; null where they do not.</param>
    public int Draw(HudDrawing on, ReadoutLook look, Vector2I left, double energy, int tanks, int reserve, int reserveTanks, string? auto)
    {
        ArgumentNullException.ThrowIfNull(on);
        ArgumentNullException.ThrowIfNull(look);
        var pen = new ReadoutPen(on, left, 1);
        ReadoutEnergyData at = look.Data.Energy;
        int whole = (int)Math.Floor(energy);
        double share = energy - whole;
        for (int tank = 0; tank < tanks; tank++)
        {
            (int x, int y) = TankAt(at, tank);
            if (tank < whole / PerTank)
                pen.Fill(x, y, at.Square, at.Square, new Color(look.Data.Tank));
            else
                pen.Hollow(x, y, at.Square, new Color(look.Data.EmptyTank));
        }

        int over = Math.Max(0, whole) % PerTank, next = Math.Max(0, whole + 1) % PerTank;
        Color figures = FiguresColour(look);
        // A leading nought is dimmed, as a count's is; at nought both noughts are the figure, so neither is.
        int first = on.All.Count;
        Figure(over / 10, next / 10, at.Left, over is > 0 and < 10 ? Dimmed(figures) : figures);
        Figure(over % 10, next % 10, at.Left + at.Pitch, figures);

        // Each reserve square fills from its bottom, a row for each fifth it holds; what it does not hold is hollow, as an
        // empty tank is: its edge alone.
        Color full = new(look.Data.Reserve), hollow = new(look.Data.EmptyReserve);
        for (int square = 0; square < reserveTanks; square++)
        {
            (int x, int y) = ReserveAt(at, square);
            int rows = (int)Math.Ceiling(Math.Clamp(reserve - PerTank * square, 0, PerTank) / (PerTank / (float)at.Square));
            pen.Hollow(x, y, at.Square, hollow);
            if (rows > 0)
                pen.FillWithin(x, y + at.Square - rows, at.Square, rows, full);
        }

        if (reserveTanks > 0 && auto is not null)
            pen.Words(auto, look.Auto, look.AutoDark, look.Picture(look.Data.AutoGlow), AutoX(at, reserveTanks), at.ReservesY, reserve > 0 ? full : hollow);
        return first;

        void Figure(int going, int coming, int x, Color tint)
        {
            if (share == 0 || going == coming)
                pen.Figure(look, going, x, at.FiguresY, tint);
            else
                pen.Turning(look, going, coming, share, x, at.FiguresY, tint);
        }
    }

    /// <summary>The colour a leading nought is drawn in beside a figure of <paramref name="figures"/>.</summary>
    /// <param name="figures">What the other figure is drawn in, which this darkens, flash and all.</param>
    internal static Color Dimmed(Color figures) => WeaponReadoutRules.Mix(figures, Colors.Black, 0.68f);
}
