using Engine.Actors;
using Engine.Collision;
using Engine.Core;
using Engine.Looks;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Rebirth.Shared;
using Rebirth.Values;

namespace Game;

/// <summary>
/// The names every style of the HUD but CLASSIC has: the area's as Samus enters one, the first she is in included; a station's words with the
/// area's name under them as she enters its room; and a boss's alone, once it has shown itself for a moment. A name is on one line or
/// two, with a rule each side of it. As it comes its rules draw outward and each letter settles from scrambled ones, left to right, a
/// sound landing with the last. It stands at the top between her energy and the map where nothing carried shows there and it fits, and
/// else under it, and goes at once as she leaves the room.
/// </summary>
internal sealed class HudNames
{
    /// <summary>What the HUD shows about a name, which it keeps clear of, in the HUD's pixels, each part in its place.</summary>
    /// <param name="Left">The display's left edge.</param>
    /// <param name="Right">The display's right edge.</param>
    /// <param name="Top">How far down the HUD begins.</param>
    /// <param name="EnergyEnd">How far across her energy is drawn.</param>
    /// <param name="Map">How far across the map begins.</param>
    /// <param name="Strip">Whether what she carries has the strip's place at the top, with WEAPON SELECT CLASSIC.</param>
    /// <param name="Carries">Whether she carries anything that shows there.</param>
    /// <param name="Countdown">How far across an escape's countdown begins; none while there is none.</param>
    internal readonly record struct Around(int Left, int Right, int Top, int EnergyEnd, int Map, bool Strip, bool Carries, int? Countdown);

    /// <summary>Where a name stands across: its middle, how long its rules are, none for nought, and whether it is on two lines.</summary>
    internal readonly record struct Place(int Middle, int Rule, bool TwoLines);

    /// <summary>The words a room's station goes by: one that saves, one that gives the map, one that gives energy, one that gives missiles, or both of those in one room.</summary>
    private const string Saves = "hud_name_save_station", RevealsMap = "hud_name_map_station",
        GivesEnergy = "hud_name_energy_station", GivesMissiles = "hud_name_missile_station", GivesBoth = "hud_name_refill_station";

    /// <summary>
    /// A name as it shows now: its lines and its rules as they are drawn, where it stands and whether that is under the strip, its whole
    /// words and those of the line under it, whether it is a boss's, whether it reads whole, its sound due, how many updates it has shown,
    /// and the rectangle it takes up, its rules wholly drawn and its shadow and the clear space about it with it.
    /// </summary>
    internal sealed record Showing(
        IReadOnlyList<HudName.Line> Lines, IReadOnlyList<Rect2> Rules, Place Stands, bool UnderStrip, string Whole, string Under, bool IsBoss, bool Reads, int Updates, Rect2I Takes);

    /// <summary>The channel a name's sound plays on, so that a new name's takes the place of the last one's.</summary>
    private const string SoundChannel = "hud_name";

    /// <summary>How many updates a name shows for.</summary>
    public const int ShownFor = 180;

    /// <summary>How many updates in, a name's first letter begins to settle, how many after it the next, and how many each is scrambled for; and over how many updates the rules draw outward.</summary>
    private const int LettersFrom = 6, LetterApart = 3, LetterScrambled = 4, RulesDrawnBy = 5;

    /// <summary>
    /// How many updates in all a boss must show itself to be named, so that one dropping in has landed; not in a row, so that one
    /// that keeps darting in and out, as Draygon swooping past, is named too.
    /// </summary>
    private const int BossSeenFor = 45;

    /// <summary>How solid a boss must be shown to be seen.</summary>
    private const double SeenSolid = 0.5;

    private readonly HudNamesData _data;
    private readonly LetterFont _letters, _small;

    /// <summary>The name shown, in the room it was shown in, and how many updates it has been; its sound is due until it has been heard.</summary>
    private sealed record Named(Room Room, string Whole, string[] Split, string Under, bool IsBoss)
    {
        public int Updates { get; set; }

        public bool SoundDue { get; set; } = true;
    }

    private Named? _shown;
    private Room? _room;
    private string? _area;
    private int _bossSeen;
    private bool _bossNamed;

    /// <summary>The names as <paramref name="data"/> has them, in letterings of <paramref name="content"/>.</summary>
    public HudNames(HudNamesData data, Engine.Content.ContentLibrary content) =>
        (_data, _letters, _small) = (data, LetterFont.Read(content, data.Lettering), LetterFont.Read(content, data.UnderLettering));

    /// <summary>A node to draw the names in, their dark in <paramref name="shade"/>.</summary>
    public HudName MakeNode(Color shade) => new(_data, _letters, _small, shade);

    /// <summary>One update of play on in which a name may show, in <paramref name="room"/>: a name that is due shows, and else the one shown moves on.</summary>
    public void Step(GameSession session, Room room)
    {
        bool entered = room != _room;
        if (entered)
            (_room, _bossSeen, _bossNamed) = (room, 0, false);
        if (BossDue(session, room) is { } boss)
        {
            // It stands for the area's name too, which does not follow it.
            _area = room.Area;
            Show(session.Text.Get(boss), "", isBoss: true);
            return;
        }

        string? station = entered ? StationWords(room) : null;
        if (_data.Areas.TryGetValue(room.Area, out string? area) && (station is not null || room.Area != _area))
        {
            _area = room.Area;
            Show(session.Text.Get(station ?? area), station is null ? "" : session.Text.Get(area), isBoss: false);
        }
        else if (_shown is { } shown)
        {
            shown.Updates++;
            if (shown.Room != room || shown.Updates >= ShownFor)
                _shown = null;
        }

        void Show(string name, string under, bool isBoss) => _shown = new Named(room, name, TwoLines(name), under, isBoss);
    }

    /// <summary>
    /// The name as it shows now in <paramref name="room"/>, about it what <paramref name="around"/> says; whole at once unless the HUD
    /// <paramref name="moves"/>. None where none is shown, or it fits nowhere.
    /// </summary>
    public Showing? Now(Room room, Around around, bool moves)
    {
        if (_shown is not { } shown || shown.Room != room)
            return null;
        HudNamesLayoutData at = _data.Layout;
        int under = _small.WidthOf(shown.Under), whole = _letters.WidthOf(shown.Whole), split = shown.Split.Max(_letters.WidthOf);
        int middle = around.Left + (around.Right - around.Left) / 2;
        Place? Fits(int from, int to) => Fit(at, Math.Max(whole, under), Math.Max(split, under), from, to, middle);

        // With WEAPON SELECT CLASSIC the icons of what is carried have the top, where there are any.
        bool items = around.Strip && around.Carries;
        Place? atTop = items ? null : Fits(around.EnergyEnd + at.Apart, around.Map - at.Apart);
        if ((atTop ?? Fits(around.Left, around.Countdown is { } countdown ? countdown - at.Apart : around.Right)) is not { } place)
            return null;
        string[] lines = place.TwoLines ? shown.Split : [shown.Whole];
        int width = place.TwoLines ? split : whole, tall = at.Line * lines.Length + at.LineGap * (lines.Length - 1);
        int top = around.Top + (atTop is null ? items ? at.UnderItems : at.UnderTop : around.Strip ? at.TopInStrip : at.Top);
        // In line with what is beside it, two lines stand about the one's place.
        if (atTop is not null)
            top -= (tall - at.Line) / 2;

        string said = string.Join('\n', lines);
        var written = new List<HudName.Line>();
        string[] now = (moves ? Settling(said, shown.Updates - LettersFrom, _data.Scrambled) : said).Split('\n');
        for (int line = 0; line < now.Length; line++)
            Write(now[line], width, top + line * (at.Line + at.LineGap), under: false);
        if (under > 0)
        {
            string small = moves ? Settling(shown.Under, shown.Updates - LetterApart * said.Length - LettersFrom, _data.UnderScrambled) : shown.Under;
            Write(small, under, top + tall + at.LineGap, under: true);
        }

        var rules = new List<Rect2>();
        float come = moves ? Math.Clamp(shown.Updates / (float)RulesDrawnBy, 0, 1) : 1, drawn = place.Rule * come * come * (3 - 2 * come);
        if (drawn > 0)
        {
            int left = place.Middle - width / 2;
            rules.Add(new Rect2(left - at.RuleGap - drawn, top + 3, drawn, 1));
            rules.Add(new Rect2(left + width + at.RuleGap, top + 3, drawn, 1));
        }

        int reach = (Math.Max(width, under) + 1) / 2 + at.Clear + (place.Rule > 0 ? at.RuleGap + place.Rule : 0);
        // Its letters' edge reaches a pixel over them, and their shadow three under them.
        var takes = new Rect2I(place.Middle - reach, top - 2, 2 * reach, 5 + tall + (under > 0 ? at.LineGap + at.Line : 0));
        return new Showing(
            written, rules, place, UnderStrip: atTop is null, shown.Whole, shown.Under, shown.IsBoss,
            Reads: shown.Updates > 0 && (!moves || shown.Updates >= LettersFrom + SettledBy(said)), shown.Updates, takes);

        // Each line is centred in the width of the words it settles to.
        void Write(string text, int wide, int y, bool under) =>
            written.Add(new HudName.Line(text, new Vector2I(place.Middle - wide / 2 + (wide - (under ? _small : _letters).WidthOf(text)) / 2, y), under));
    }

    /// <summary>Has the sound of the name shown heard, once, as it first reads whole: where the HUD draws the name itself. A look that draws it sounds its own.</summary>
    public void Sound(GameSession session, Showing now)
    {
        if (!now.Reads || _shown is not { SoundDue: true } shown)
            return;
        shown.SoundDue = false;
        // A demonstration and the settings' picture of play turn every sound away.
        if (Compatibility.CartridgeSounds.Of(session).DemoPlaying)
            return;
        (string sound, float gain) = shown.IsBoss ? (_data.BossSound, _data.BossSoundGain) : (_data.Sound, _data.SoundGain);
        session.Sounds.PlayMade(SoundChannel, session.Content.LoadSound($"{session.Definition.SoundFolder}/{sound}.ogg"), gain: gain);
    }

    /// <summary><paramref name="now"/> as the look of a mod's style is told of it.</summary>
    public HudNaming Told(Showing now) => new(
        [.. now.Lines.Select(line => new HudNameLine(
            line.Text, line.At.X, line.At.Y, line.Under ? _data.UnderLettering : _data.Lettering, LookColour.Of(line.Under ? new Color(_data.UnderColour) : Colors.White)))],
        [.. now.Rules.Select(rule => new LookRect(rule.Position.X, rule.Position.Y, rule.Size.X, rule.Size.Y))], LookColour.Of(new Color(_data.RuleColour)),
        now.Whole, now.Under, now.IsBoss, now.Reads, now.Updates, ShownFor, now.Stands.Middle, now.Stands.Rule, now.Stands.TwoLines, now.UnderStrip,
        new LookRect(now.Takes.Position.X, now.Takes.Position.Y, now.Takes.Size.X, now.Takes.Size.Y));

    /// <summary>A name on two lines, broken at the space that leaves its longer line shortest, the later on a tie; a single word stays one line.</summary>
    internal static string[] TwoLines(string name)
    {
        int? best = null;
        int longest = int.MaxValue;
        for (int at = 0; at < name.Length; at++)
        {
            int longer = Math.Max(at, name.Length - at - 1);
            if (name[at] == ' ' && longer <= longest)
                (best, longest) = (at, longer);
        }

        return best is { } broken ? [name[..broken], name[(broken + 1)..]] : [name];
    }

    /// <summary>
    /// Where a name <paramref name="words"/> wide on one line, and <paramref name="split"/> on two, stands between two edges: centred on
    /// <paramref name="middle"/>, its rules as long as fit, or with none where a rule would be too short; failing that moved to the middle
    /// of the room there is; failing that on two lines; and none where even they do not fit.
    /// </summary>
    internal static Place? Fit(HudNamesLayoutData at, int words, int split, int from, int to, int middle)
    {
        int centred = 2 * Math.Min(middle - from, to - middle), clear = 2 * at.Clear;
        int rule = Math.Min(at.RuleMost, (int)Math.Floor((centred - words) / 2.0) - at.RuleGap - at.Clear);
        if (rule >= at.RuleLeast)
            return new Place(middle, rule, TwoLines: false);
        if (words + clear <= centred)
            return new Place(middle, 0, TwoLines: false);
        int between = (int)Math.Floor((from + to) / 2.0);
        if (words + clear <= to - from)
            return new Place(between, 0, TwoLines: false);
        if (split >= words || split + clear > to - from)
            return null;
        return new Place(split + clear <= centred ? middle : between, 0, TwoLines: true);
    }

    /// <summary>
    /// The words as they settle, so many updates in: each letter one of <paramref name="scrambled"/> a moment, then itself, left to right.
    /// A space or a line's end is there from the first.
    /// </summary>
    internal static string Settling(string words, int updates, string scrambled) => string.Create(words.Length, (words, updates, scrambled), static (shown, told) =>
    {
        for (int index = 0; index < shown.Length; index++)
        {
            char letter = told.words[index];
            int at = index * LetterApart;
            shown[index] = letter is ' ' or '\n' || told.updates >= at + LetterScrambled ? letter
                : told.updates < at ? ' '
                : told.scrambled[(int)((index * 374761393L + told.updates / 2 * 668265263L) % (1L << 32) % told.scrambled.Length)];
        }
    });

    /// <summary>How many updates words take to settle: from then each letter is itself.</summary>
    private static int SettledBy(string words) => (words.Length - 1) * LetterApart + LetterScrambled;

    /// <summary>What the stations of a room are called; none without a station.</summary>
    private static string? StationWords(Room room)
    {
        bool saves = false, map = false, energy = false, missiles = false;
        foreach (Station station in room.Objects.OfType<Station>())
        {
            saves |= station.Kind == Station.Does.Saves;
            map |= station.Kind == Station.Does.RevealsMap;
            if (station.Kind != Station.Does.Refills)
                continue;
            if (station.Values.Refills.Contains(Inventory.Energy))
                energy = true;
            else
                missiles = true;
        }

        return saves ? Saves : map ? RevealsMap : energy && missiles ? GivesBoth : energy ? GivesEnergy : missiles ? GivesMissiles : null;
    }

    /// <summary>The words of the boss due to be named, once each time she comes into its room; none while none is.</summary>
    private string? BossDue(GameSession session, Room room)
    {
        if (_bossNamed)
            return null;
        foreach (BossEncounter fight in room.Objects.OfType<BossEncounter>())
        {
            // One that wakes or rises into its fight is named once it has: Kraid as he rises, a Torizo as it stands up from its seat.
            if (!fight.HasStarted || fight.IsFinished || fight.GetNodeOrNull(fight.Boss) is not Enemy { HasRisenToFight: true } boss
                || !_data.Bosses.TryGetValue(Path.GetFileNameWithoutExtension(boss.DataFile), out string? words))
                continue;
            if (ShowsItself(boss, room, session.Shown.RectOf(session.Camera)))
                _bossSeen++;
            _bossNamed = _bossSeen >= BossSeenFor;
            return _bossNamed ? words : null;
        }

        return null;
    }

    /// <summary>
    /// Whether a boss shows itself: half of its pictures shown at least half solid, or a quarter of the view for one too big to show half,
    /// lie in <paramref name="view"/>, and it can be shot there, or has nothing to shoot or touch at all. A picture's edge is no proof:
    /// Draygon's reaches the view before he does. Nor is a picture alone: Kraid's lies in view under the floor before he rises, and
    /// Ridley's in the dark before he comes out of it. Phantoon, fading in, has nothing to shoot or touch.
    /// </summary>
    private static bool ShowsItself(Enemy boss, Room room, PixelRect view)
    {
        Collider[] parts = [.. EntityNode.CollidersOf(boss).Where(part => part.Enabled && part.Role is ColliderRole.Hurtbox or ColliderRole.Hitbox)];
        if (parts.Length > 0 && !(boss.IsHitBy(HitSide.Player) && parts.Any(part => part.Role == ColliderRole.Hurtbox && part.RoomRect.Overlaps(view))))
            return false;
        var shown = new Rect2(view.Left, view.Top, view.Width, view.Height);
        double seen = 0, whole = 0;
        foreach (SeenPicture picture in boss.Visuals.Select(visual => SeenPicture.Of(visual, room)).OfType<SeenPicture>().Where(picture => picture.Solidity >= SeenSolid))
        {
            seen += picture.Place.Intersection(shown).Area;
            whole += picture.Place.Area;
        }

        return seen > 0 && 2 * seen >= Math.Min(whole, shown.Area / 2);
    }
}
