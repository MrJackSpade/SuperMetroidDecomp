using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Engine.Values;
using Godot;

namespace Game;

/// <summary>
/// The strip across the top of the screen during play: Samus's energy tanks and energy, her missiles, super missiles
/// and power bombs, which of her selectable things is selected, whether her reserves refill by themselves, the map
/// around where she is, and, during an escape, the countdown. It shows; it changes none of them. In the other styles
/// than CLASSIC (<see cref="PlayerSettings.HudStyle"/>) there is no strip: it is drawn over the room, or as the look of a
/// mod's style shows it (<see cref="HudStage"/>), her energy in the weapon readout's figures and what she carries in the weapon
/// readout at the bottom right (<see cref="WeaponReadout"/>), in place of the strip's icons and counts, unless WEAPON SELECT
/// is CLASSIC (<see cref="PlayerSettings.ShowsReadout"/>). In every style but CLASSIC it answers play (<see cref="HudAnswers"/>).
/// </summary>
/// <remarks>
/// Its data names its pictures and places. "template" is its background. Every figure and word of the strip is text
/// (#5395), in letterings of the strip's own (<see cref="StripWords"/>): CLASSIC writes them in text nodes over the strip, and the
/// other styles in the HUD's drawing, each with its dark edge and its glow map, as their data gives them (<see cref="HudStylesData.Darks"/>,
/// <see cref="HudStylesData.Glows"/>). "tank_full" and "tank_empty" are an energy tank, and "tank_places" where each of the fourteen goes.
/// "energy_at" is where the two digits of her energy go. "counters" gives, for "missiles",
/// "super_missiles" and "power_bombs", where its digits go ("x", "y"), how many "digits", and the "most_digits" it
/// widens to, a digit to the left, for a count that needs them. "max_counters" gives the same for the most she can
/// carry of each, VARIA's max ammo display (#3031), lit while it is what she has selected.
/// "icons" gives, for each of those three, "grapple_beam" and
/// "xray_scope", where it goes and its "picture" and "selected_picture".
/// "auto_reserve" gives where the reserves' sign goes and its "full" and "empty" pictures, whose AUTO is written between their arrows, and "cleared", shown when
/// she has reserves that do not refill by themselves; with the weapon readout shown the energy readout shows them. "minimap_at" is the top-left of the map, whose areas'
/// files are in "area_folder"; "minimap_backing" is the picture of a cell of it that shows nothing, which lies under
/// every cell, and is all that shows of the map in a room whose map is hidden. "timer" gives the countdown: its "label", the words written over it ("label_words"), the lettering of
/// its "figures", and where each lies from the countdown's place ("label_at", "minutes_at", "seconds_at",
/// "hundredths_at": the first of each pair of figures). Its child "Canvas" draws the pictures and, off the strip, the figures and words, its child "Timer" the
/// countdown's words and figures (#4829); its child "Minimap" is the map.
/// What the other styles draw is in a data file of their own (<see cref="StylesFile"/>, <see cref="HudStylesData"/>), and the
/// readouts' in another (<see cref="ReadoutLook"/>).
/// Its controls, which the pointer presses (#4627), are its parts: her energy's part of the strip pauses on the equipment
/// page, the map's part pauses as the pause button does, and each of her items' icons chooses that item.
/// </remarks>
public partial class Hud : GameHud
{
    /// <summary>What its data file gave it, read as it is presented; null until then.</summary>
    private HudValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public HudValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    /// <summary>A count on the strip: of what she carries of one of her items, or of the most she can carry.</summary>
    /// <param name="Amount">What is counted, by its name in her inventory, as "missiles".</param>
    /// <param name="At">Where its first digit goes on the strip while it has no more than <paramref name="Digits"/>.</param>
    /// <param name="Digits">How many digits it is always shown in, noughts leading.</param>
    /// <param name="MostDigits">How many it may widen to, each one more a digit to the left.</param>
    private sealed record Counter(string Amount, Vector2I At, int Digits, int MostDigits);

    /// <summary>The icon on the strip of one of the things she can select, shown once she has it.</summary>
    /// <param name="Selects">The thing, by its name in her inventory.</param>
    /// <param name="At">Where on the strip its top left goes.</param>
    /// <param name="Picture">What it looks like while something else is selected, or nothing.</param>
    /// <param name="SelectedPicture">What it looks like, lit, while it is what she has selected.</param>
    private sealed record Icon(string Selects, Vector2I At, string Picture, string SelectedPicture);

    /// <summary>How much energy a tank holds, and how many tanks are shown.</summary>
    internal const int EnergyPerTank = 100, MostTanks = 14;

    /// <summary>How wide a digit is, and a cell of the map each way.</summary>
    private const int DigitWidth = 8;

    /// <summary>How many cells of the map are shown, across and down, and how many updates its mark of where Samus is shows and hides for.</summary>
    private static readonly Vector2I MinimapCells = new(5, 3);

    /// <summary>How many updates the map's mark of where Samus is shows for, and then hides for.</summary>
    private const int BlinkUpdates = 8;

    /// <summary>The letterings of what is written off the strip and of their dark edges, read so far, by their data files; none once the data is read again.</summary>
    private readonly Dictionary<string, LetterFont> _letterings = new(StringComparer.Ordinal);

    /// <summary>Where on the strip each of her fourteen energy tanks goes, the first to fill first.</summary>
    private readonly List<Vector2I> _tankPlaces = [];

    /// <summary>The counts of what she carries, one for each kind of ammunition.</summary>
    private readonly List<Counter> _counters = [];

    /// <summary>The counts of the most she can carry, over the icons; none where the data gives none.</summary>
    private readonly List<Counter> _maxCounters = [];

    /// <summary>The icons of what she can select, one for each thing.</summary>
    private readonly List<Icon> _icons = [];

    /// <summary>The strip's figures and words, in the CLASSIC style; null in the others, until it is next shown, and once the data is read again.</summary>
    private StripWords? _stripWords;

    /// <summary>The words written over the countdown's label, each where it goes on it.</summary>
    private List<Engine.Values.PlacedWordsData> _timerLabelWords = [];

    /// <summary>The file of the lettering the countdown's figures are written in.</summary>
    private string _timerFigures = "";

    /// <summary>What holds the countdown's words and figures and is moved as one; null until it is first shown, and once the data is read again.</summary>
    private Node2D? _timer;

    /// <summary>The countdown's three pairs of figures, written anew each time the HUD is shown; null until it is made.</summary>
    private Engine.Ui.PixelText? _minutes, _seconds, _hundredths;

    /// <summary>The file of the strip's background; empty until its data is read.</summary>
    private string _template = "";

    /// <summary>How tall the HUD's strip at the top of the screen is, in pixels: its background's height.</summary>
    public override int StripHeight => _template.Length == 0 ? 0 : _content?.LoadTexture(_template).GetHeight() ?? 0;

    /// <summary>How many rows at the top of the screen the strip covers: all of it in the CLASSIC style, none in the others, where the room shows there.</summary>
    public int CoveredRows => _style == HudStyles.Classic ? StripHeight : 0;

    /// <summary>The picture of an energy tank that is full.</summary>
    private string _tankFull = "";

    /// <summary>The picture of an energy tank that is empty.</summary>
    private string _tankEmpty = "";

    /// <summary>Where on the strip the first of her energy's two figures goes.</summary>
    private Vector2I _energyAt;

    /// <summary>Where on the strip the sign of her reserves goes.</summary>
    private Vector2I _reserveAt;

    /// <summary>The reserves' sign while they refill by themselves and hold energy.</summary>
    private string _reserveFull = "";

    /// <summary>The reserves' sign while they refill by themselves and hold none.</summary>
    private string _reserveEmpty = "";

    /// <summary>What lies in the sign's place while she has reserves that do not refill by themselves.</summary>
    private string _reserveCleared = "";

    /// <summary>Where on the strip the map's top left goes, which is also where the strip's last part begins.</summary>
    private Vector2I _minimapAt;

    /// <summary>The picture of a cell of the map that shows nothing, laid under every cell.</summary>
    private string _minimapBacking = "";

    /// <summary>The picture of the countdown's label, which its words are written over.</summary>
    private string _timerLabel = "";

    /// <summary>Where the countdown's label and each pair of its figures lie, from the countdown's own place.</summary>
    private Vector2I _timerLabelAt, _minutesAt, _secondsAt, _hundredthsAt;

    /// <summary>The game's content its pictures are loaded from, any mods laid over it; null until it is presented.</summary>
    private ContentLibrary? _content;

    /// <summary>The strip's picture cut where its three parts begin, made the first time it is drawn.</summary>
    private (Texture2D Picture, int From)[]? _templateParts;

    /// <summary>The strip's controls (#4627): her energy's part of the strip, the map's, and each item's icon by the item.</summary>
    private readonly AreaControl _energyControl = new() { Name = "EnergyControl", Presses = new HashSet<GameAction> { GameAction.Pause, Actions.PauseOnEquipment } };

    /// <summary>The map's part of the strip, which pauses as the pause button does.</summary>
    private readonly AreaControl _mapControl = new() { Name = "MapControl", Presses = new HashSet<GameAction> { GameAction.Pause } };

    /// <summary>The control over each item's icon, by the item's name, which chooses the item; there only while the icon shows.</summary>
    private readonly Dictionary<string, AreaControl> _iconControls = new(StringComparer.Ordinal);

    /// <summary>The data file of what the styles other than CLASSIC draw.</summary>
    public const string StylesFile = "hud/styles.json";

    /// <summary>What the styles other than CLASSIC draw, read as it is first shown and again once its own data is; null in between.</summary>
    private HudStylesData? _styles;

    /// <summary>The session's HUD styles, which say which of them is shown; null until it is first shown.</summary>
    private HudStyles? _hudStyles;

    /// <summary>What the readouts are drawn with, read when <see cref="_styles"/> is; null until then.</summary>
    private ReadoutLook? _look;

    /// <summary>What the styles other than CLASSIC draw, as <paramref name="content"/> holds it.</summary>
    /// <param name="content">The game's content <see cref="StylesFile"/> is read from, any mods laid over it.</param>
    public static HudStylesData StylesOf(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        HudStylesData styles = content.Data<HudStylesData>(StylesFile);
        return styles;
    }

    /// <summary>The controls laid over play on a touch screen (#4814).</summary>
    private TouchOverlay? _overlay;

    /// <inheritdoc/>
    protected override IEnumerable<ScreenControl> Controls =>
        [_energyControl, _mapControl, _readoutControl, .. _iconControls.Values];

    /// <inheritdoc/>
    protected override GameInput WithTouchControls(GameInput input) => _overlay?.WithFingers(input) ?? input;

    /// <summary>
    /// How many digits a count of <paramref name="value"/> is shown in, where it has <paramref name="digits"/> and
    /// widens, for a count that needs them, as far as <paramref name="mostDigits"/>: VARIA's max ammo display (#3031)
    /// shows a Super Missile or Power Bomb count in two digits and a third from a hundred.
    /// </summary>
    /// <param name="value">The count, by whose size alone it widens.</param>
    /// <param name="digits">The fewest digits it is shown in.</param>
    /// <param name="mostDigits">The most, where a count too large for them loses its highest digits.</param>
    public static int DigitsShown(int value, int digits, int mostDigits)
    {
        int shown = digits;
        for (int reach = (int)Math.Pow(10, digits); shown < mostDigits && value >= reach; reach *= 10)
            shown++;
        return shown;
    }

    /// <summary>
    /// The countdown's words and figures, written in text nodes over the HUD (#4829): TIME and the marks of its minutes
    /// and seconds over its label, and its figures in their lettering. Made when first shown.
    /// </summary>
    /// <param name="session">The game, whose content gives the lettering and whose text gives the words in the player's language.</param>
    private Node2D Timer(GameSession session)
    {
        if (_timer is not null)
            return _timer;
        _timer = new Node2D { Name = "Timer" };
        var label = new Node2D { Name = "Label", Position = _timerLabelAt };
        Engine.Ui.PlacedWords.Lay(label, _timerLabelWords, session.Content, session.Text);
        _timer.AddChild(label);
        Engine.Ui.LetterFont figures = Engine.Ui.LetterFont.Read(session.Content, _timerFigures);
        Engine.Ui.PixelText Figures(string name, Vector2I at)
        {
            var written = new Engine.Ui.PixelText { Name = name, Font = figures, Position = at };
            _timer!.AddChild(written);
            return written;
        }

        (_minutes, _seconds, _hundredths) = (Figures("Minutes", _minutesAt), Figures("Seconds", _secondsAt), Figures("Hundredths", _hundredthsAt));
        // The countdown lies with the pictures, wherever they are laid, so its words and its label move together.
        LaidIn.AddChild(_timer);
        return _timer;
    }

    /// <summary>The strip's figures and words, made where there are none.</summary>
    /// <param name="content">The game's content their letterings are read from.</param>
    private StripWords StripWordsIn(ContentLibrary content)
    {
        if (_stripWords is null)
        {
            _stripWords = new StripWords(content) { Name = "StripWords" };
            AddChild(_stripWords);
        }

        return _stripWords;
    }

    /// <summary>Lets the strip's figures and words go, if there are any: another style has none, and other data may have other letterings.</summary>
    private void LetStripWordsGo()
    {
        if (_stripWords is null)
            return;
        RemoveChild(_stripWords);
        _stripWords.QueueFree();
        _stripWords = null;
    }

    /// <summary>Takes what it shows from its values, once they are read.</summary>
    private void ReadValues()
    {
        HudValues data = Values;
        _template = data.Template;
        // The strip's parts are cut from its picture again, which may now be another.
        (_templateParts, _styles, _look) = (null, null, null);
        _letterings.Clear();
        _tankFull = data.TankFull;
        _tankEmpty = data.TankEmpty;
        _tankPlaces.Clear();
        _tankPlaces.AddRange(data.TankPlaces.Select(Place));
        if (_tankPlaces.Count != MostTanks)
            throw new InvalidDataException($"The HUD must place {MostTanks} energy tanks.");
        _energyAt = Place(data.EnergyAt);
        _counters.Clear();
        foreach ((string amount, HudCounterData counter) in data.Counters)
            _counters.Add(new Counter(amount, new Vector2I(counter.X, counter.Y), counter.Digits, counter.MostDigits));
        _maxCounters.Clear();
        foreach ((string amount, HudCounterData counter) in data.MaxCounters)
            _maxCounters.Add(new Counter(amount, new Vector2I(counter.X, counter.Y), counter.Digits, counter.MostDigits));
        _icons.Clear();
        foreach ((string selects, HudIconData icon) in data.Icons)
            _icons.Add(new Icon(selects, new Vector2I(icon.X, icon.Y), icon.Picture, icon.SelectedPicture));
        HudReserveData reserve = data.AutoReserve;
        (_reserveAt, _reserveFull, _reserveEmpty, _reserveCleared) = (new Vector2I(reserve.X, reserve.Y), reserve.Full, reserve.Empty, reserve.Cleared);
        (_minimapAt, _minimapBacking) = (Place(data.MinimapAt), data.MinimapBacking);
        HudTimerData timer = data.Timer;
        (_timerLabel, _timerLabelWords, _timerFigures, _timerLabelAt) = (timer.Label, timer.LabelWords, timer.Figures, Place(timer.LabelAt));
        if (_timer is not null)
        {
            _timer.GetParent()?.RemoveChild(_timer);
            _timer.QueueFree();
            _timer = null;
        }

        LetStripWordsGo();
        (_minutesAt, _secondsAt, _hundredthsAt) = (Place(timer.MinutesAt), Place(timer.SecondsAt), Place(timer.HundredthsAt));

        static Vector2I Place(Point at) => new(at.X, at.Y);
    }

    /// <inheritdoc/>
    public override void Present(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _content = session.Content;
        LoadValues(session.Content);
        if (MinimapNode is { } minimap)
            minimap.Window = MinimapCells;

        // The strip is black all the way across a display wider than it, as nothing of the room shows beside it.
        _band = new ScreenCover { Name = "StripBand", Color = Colors.Black, RowsOnly = true, Size = new Vector2(0, StripHeight) };
        AddChild(_band);
        MoveChild(_band, 0);
        VisibilityChanged += () => _stage?.ShowUnder(Visible);

        AddChild(_energyControl);
        AddChild(_mapControl);
        AddChild(_readoutControl);
        foreach (Icon icon in _icons)
        {
            GameAction chooses = Actions.ItemChoices.Single(choice => choice.Item == icon.Selects).Action;
            var control = new AreaControl
            {
                Name = $"{icon.Selects}Control", Presses = new HashSet<GameAction> { chooses },
                Size = session.Content.LoadTexture(icon.Picture).GetSize(), Position = icon.At,
            };
            _iconControls[icon.Selects] = control;
            AddChild(control);
        }

        // The controls over play on a touch screen lie under the screens laid over play, as play does: on the HUD's own
        // layer, which they keep when the pause raises the strip over its screen.
        _overlay = new TouchOverlay(session, MenuTouchLook.Instance) { Name = "TouchOverlay", Layer = Layer };
        AddChild(_overlay);
    }

    /// <inheritdoc/>
    public override void Refresh(GameSession session, Room room)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(room);
        ContentLibrary content = _content ?? throw new InvalidOperationException("The HUD has not been presented.");

        // The strip keeps to the display's top, above the rows a taller display shows more of the room in.
        Offset = new Vector2(0, -session.Shown.Margin.Y);
        Player samus = room.Player;
        Inventory inventory = samus.Inventory;
        var shown = new PlayerSettings(session.Configuration);
        (string style, LookHudData? ofMod) = (_hudStyles ??= HudStyles.Of(session)).ShownBy(session, shown.HudStyle);
        ReadoutSize weapon = shown.WeaponReadout;
        bool classic = style == HudStyles.Classic, readout = !classic && shown.ShowsReadout;
        HudStylesData styles = _styles ??= StylesOf(content);
        ReadoutLook look = _look ??= ReadoutLook.Read(content);
        var drawing = new HudDrawing { Edge = new Color(styles.Edge) };

        // On a display wider than the standard screen her energy keeps to its left edge and the map to its right;
        // what she carries stays in the middle. Each part of the strip moves with what lies on it.
        ShownView display = session.Shown;
        // A mod's style may keep the HUD further in from the edges. Where the weapon readout leaves nothing
        // in the middle, the parts move in and down. Else the strip's three parts are cut flush with each other: her energy and
        // the map stay in the items' row, and move in only as far as the display's room beside the standard screen lets them
        // without reaching the items.
        int styleInset = ofMod?.Inset ?? 0;
        Vector2I inset = readout ? new Vector2I(styleInset, styleInset) : new Vector2I(Math.Clamp(display.Margin.X, 0, styleInset), 0);
        var left = new Vector2I(-display.Margin.X + inset.X, inset.Y);
        var right = new Vector2I(display.Size.X - display.Standard.X - display.Margin.X - inset.X, inset.Y);
        Vector2I[] sides = [left, Vector2I.Zero, right];
        (Texture2D Picture, int From)[] parts = _templateParts ??= CutTemplate(content);
        Rect2I PartArea(int part) => new(new Vector2I(parts[part].From, 0) + sides[part], (Vector2I)parts[part].Picture.GetSize());
        ShowStyle(session, room, style, ofMod is not null);
        // While a pause is over play, or a countdown has the top, a name neither moves on nor shows; with WEAPON SELECT CLASSIC
        // the countdown stands under the map, and the names go on.
        Escape escape = session.Service<Escape>();
        bool mayName = PauseSeen(session) is null && !(readout && escape.IsShown);
        _answers?.Step(session, room, mayName);
        // Where the HUD draws itself, in FLOATING, each part lies as far from its place as it has moved with her, and its controls
        // stay where they are; the look of a mod's style is told of it, and draws it. Her energy rolls in both.
        HudAnswers? drawnBy = ofMod is null ? _answers : null;
        (Vector2I energyMoved, Vector2I middleMoved, Vector2I mapMoved) = drawnBy?.Moved ?? default;
        Vector2I energyLeft = left + energyMoved, mapRight = right + mapMoved;
        // In a mod's style that asks for it her energy and what she carries bring their own glow, their pictures' and their
        // rectangles' (#5157); the map and what is at the top are drawn as they come.
        drawing.Glows = ofMod?.Glows == true;
        // The strip's figures and words are text nodes over its pictures; off it they are the drawing's own words, with an edge and a glow.
        StripWords? words = classic ? StripWordsIn(content) : null;
        words?.Begin();
        if (classic)
        {
            for (int part = 0; part < parts.Length; part++)
                drawing.Picture(parts[part].Picture, PartArea(part).Position);
        }

        // Her energy's part of the strip and the map's are controls, where they lie on the display.
        (_energyControl.Position, _energyControl.Size) = (PartArea(0).Position, PartArea(0).Size);
        (_mapControl.Position, _mapControl.Size) = (PartArea(2).Position, PartArea(2).Size);

        // Her selectable things: each she has shows, and the one selected shows lit. In the other styles than CLASSIC
        // the weapon readout at the bottom right shows them instead, unless WEAPON is OFF, and her energy is drawn in its
        // figures.
        Schemes.Armament armed = session.Service<Schemes.SamusSchemes>().Armed(session);
        string selected = armed.Shown;
        SoundArmed(session, room, armed);
        foreach (Icon icon in _icons)
        {
            bool has = Carries(inventory, icon);
            if (has && !readout)
                Draw(icon.Selects == selected ? icon.SelectedPicture : icon.Picture, icon.At + middleMoved);

            // An icon is a control while it shows.
            _iconControls[icon.Selects].Visible = has && !readout;
        }

        // The readouts start afresh when WEAPON or the style changes, so what changed while they were not shown is not
        // played over as they are shown. They step once an update, however often the HUD is shown in it.
        if ((style, weapon) != _readoutsFor)
            (_readoutsFor, _readout, _energyReadout, _readoutFrame) = ((style, weapon), new WeaponReadout(), new EnergyReadout(), long.MinValue);
        bool steps = session.Clock.Updates != _readoutFrame;
        _readoutFrame = session.Clock.Updates;

        // Her energy: a tank for each hundred she can hold beyond the first, and what is left over as two digits; where it is
        // rolling to a new value, the tanks and the digits both of the value it has got to.
        int energy = inventory.Amount(Inventory.Energy);
        double energyShown = _answers?.Energy ?? energy;
        int tanks = Math.Min(inventory.Capacity(Inventory.Energy) / EnergyPerTank, MostTanks);
        Rect2I itemsArea = PartArea(1);
        _readoutControl.Visible = readout;
        if (readout)
        {
            itemsArea = DrawReadouts(session, samus, drawing, look, energyLeft, middleMoved, styleInset, (energyShown, tanks), armed, weapon, steps);
        }
        else
        {
            string energyWord = session.Text.Get("hud_energy");
            if (words is not null)
                words.Write("EnergyWord", StripWords.EnergyLetters, energyWord, StripWords.EnergyAt + energyLeft);
            else
                WriteOff(StripWords.EnergyLetters, energyWord, StripWords.EnergyAt + energyLeft, GlowsOf(StripWords.EnergyLetters)[0]);
            int from = drawing.All.Count, whole = (int)Math.Floor(energyShown);
            for (int tank = 0; tank < tanks; tank++)
                Draw(tank < whole / EnergyPerTank ? _tankFull : _tankEmpty, _tankPlaces[tank] + energyLeft);
            if (_stage is not null)
                _energyDrawn = new EnergyDrawn(energy, energyShown, tanks, left, drawing, from, drawing.All.Count, 0, null, null);
            if (energyShown == whole)
                DrawNumber("Energy", whole % EnergyPerTank, _energyAt + energyLeft, 2, StripWords.Figures);
            else
                DrawTurning(whole, energyShown - whole, _energyAt + energyLeft);

            foreach (Counter counter in _counters)
            {
                if (inventory.Capacity(counter.Amount) > 0)
                    DrawCount($"Count_{counter.Amount}", inventory.Amount(counter.Amount), counter, StripWords.Figures);
            }

            // The most she can carry of each, over its icon, lit with it while it is selected.
            foreach (Counter counter in _maxCounters)
            {
                if (inventory.Capacity(counter.Amount) <= 0)
                    continue;
                bool isSelected = counter.Amount == selected;
                DrawCount($"Most_{counter.Amount}", inventory.Capacity(counter.Amount), counter, isSelected ? StripWords.MostFiguresSelected : StripWords.MostFigures);
            }

            // Reserves that refill by themselves show their sign, full or empty; on the strip, those that do not show its
            // place cleared.
            if (inventory.Can(Abilities.AutoReserves))
            {
                bool holds = inventory.Amount(Amounts.ReserveEnergy) > 0;
                Draw(holds ? _reserveFull : _reserveEmpty, _reserveAt + energyLeft);
                if (_energyDrawn is { } drawn)
                    _energyDrawn = drawn with { Auto = drawing.All.Count - 1 };
                // AUTO's light is in the glow map of the sign it is written on.
                string autoWord = session.Text.Get("hud_auto"), autoLetters = holds ? StripWords.AutoFullLetters : StripWords.AutoEmptyLetters;
                if (words is not null)
                    words.Write("Auto", autoLetters, autoWord, _reserveAt + StripWords.AutoAt + energyLeft);
                else
                    WriteOff(autoLetters, autoWord, _reserveAt + StripWords.AutoAt + energyLeft, glow: null);
            }
            else if (classic && inventory.Capacity(Amounts.ReserveEnergy) > 0)
                Draw(_reserveCleared, _reserveAt + left);
        }

        words?.End();

        // Under the map lies a cell that shows nothing, in every place of it; off the strip, the edges of the map the strip
        // draws, its top and its right, lie about them.
        drawing.Glows = false;
        Texture2D backing = content.LoadTexture(_minimapBacking);
        if (!classic)
        {
            Texture2D border = content.LoadTexture(styles.MapBorder.Picture);
            Vector2I at = new Vector2I(styles.MapBorder.X, styles.MapBorder.Y) + mapRight;
            drawing.Fill(new Rect2I(at, (Vector2I)border.GetSize()), Colors.Black, edge: 1);
            drawing.Picture(border, at);
        }

        for (int row = 0; row < MinimapCells.Y; row++)
        {
            for (int column = 0; column < MinimapCells.X; column++)
                drawing.Picture(backing, _minimapAt + mapRight + new Vector2I(column * backing.GetWidth(), row * backing.GetHeight()));
        }

        ShowMinimap(session, room, _minimapAt + mapRight);

        // What a mod's style shows at the top of the display lies in its middle, where the weapon readout leaves the strip's
        // items' place free, and else under the map, which the cartridge's countdown settles under: the escape's countdown,
        // where the style says it stands there, and what the style has of its own.
        var top = new Vector2I(readout ? display.Size.X / 2 - display.Margin.X : Escape.SettledX + right.X, right.Y);
        bool countdownShows = escape.IsShown && _countdown?.Rests != true;
        Rect2I countdownArea = default;
        if (countdownShows)
        {
            Vector2I at;
            if (ofMod?.Countdown is { } stands)
            {
                at = top + new Vector2I(0, readout ? stands.Top : stands.UnderMap);
            }
            else
            {
                // On a display larger than the standard screen it waits in the display's middle and settles under the map,
                // which keeps to the display's right edge: each way, it moves as far on the display as it moves between the
                // two on the standard screen.
                (int x, int y) = escape.ScreenPlace;
                at = new Vector2I(
                    x + right.X * (x - Escape.CentreX) / (Escape.SettledX - Escape.CentreX),
                    y + display.Margin.Y * (y - Escape.SettledY) / (Escape.CentreY - Escape.SettledY)) + middleMoved;
            }

            _countdownFrom ??= session.Clock.Updates;
            float bright = drawnBy?.CountdownBright ?? 1;
            drawing.Picture(content.LoadTexture(_timerLabel), at + _timerLabelAt, bright: bright);
            Node2D timer = Timer(session);
            (timer.Position, timer.Modulate) = (at, new Color(bright, bright, bright));
            int hundredths = escape.Remaining;
            Write(_minutes, hundredths / 6000);
            Write(_seconds, hundredths / 100 % 60);
            Write(_hundredths, hundredths % 100);
            countdownArea = new Rect2I(at + new Vector2I(styles.Countdown.Corner.X, styles.Countdown.Corner.Y), new Vector2I(styles.Countdown.Width, styles.Countdown.Height));
        }
        else
        {
            _countdownFrom = null;
        }

        if (_timer is not null)
            _timer.Visible = countdownShows;

        HudNaming? named = null;
        if (_answers is { } answers)
        {
            int energyEnd = readout
                ? left.X + EnergyReadout.EndOf(look, tanks, inventory.Capacity(Amounts.ReserveEnergy) / EnergyPerTank, AutoOf(session, inventory)) : PartArea(0).End.X;
            var around = new HudNames.Around(
                -display.Margin.X, display.Size.X - display.Margin.X, right.Y, energyEnd, PartArea(2).Position.X,
                Strip: !readout, Carries: _icons.Exists(icon => Carries(inventory, icon)), countdownShows ? countdownArea.Position.X - middleMoved.X : null);
            HudNames.Showing? now = mayName ? answers.Names.Now(room, around, VisorOptics.Moves(session.Configuration)) : null;
            if (_name is { } name)
            {
                (name.Position, name.Visible) = (middleMoved, now is not null);
                if (now is not null)
                {
                    name.Show(now.Lines, now.Rules);
                    answers.Names.Sound(session, now);
                }
            }
            else if (now is not null)
            {
                named = answers.Names.Told(now);
            }
        }

        if (_stage is not null)
        {
            HudCountdown? countdown = countdownShows
                ? new HudCountdown(countdownArea.Position.X, countdownArea.Position.Y, countdownArea.Size.X, countdownArea.Size.Y, session.Clock.Updates - _countdownFrom!.Value, escape.Remaining, _answers!.CountdownBright) : null;
            // She begins to die on an update of play, after which play is her death's; one cut short leaves her living.
            _diedAt = room.EnergySettled == EmptyEnergy.Dying ? session.UpdateNumber : IsHerDeath(session) ? _diedAt : null;
            _facts = FactsOf(session, room, ofMod!, [PartArea(0), itemsArea, PartArea(2)], new HudTop(top.X, top.Y, !readout), countdown, named, readout ? null : selected);
        }

        HudCanvasNode.Show(drawing);
        (_overlay ?? throw new InvalidOperationException("The HUD has not been presented.")).Refresh(session, ShowsControls);
        ShowWhiteOut(escape.Whitened);

        // A picture of the strip's: on the strip as it is, and off it the copy of it made for that.
        void Draw(string picture, Vector2I at)
        {
            if (classic)
                drawing.Picture(content.LoadTexture(picture), at);
            else
            {
                DrawOff(styles.Pictures.TryGetValue(picture, out string? copied) ? copied
                    : throw new ContentException(StylesFile, $"has no copy of the strip's picture {picture}."), at);
            }
        }

        // A picture made to be drawn off the strip, with its edge and its glow.
        void DrawOff(string picture, Vector2I at) =>
            drawing.EdgedPicture(content.LoadTexture(picture), at, Colors.White, glow: content.LoadMapOf(picture, "glow"));

        // Words or figures in a lettering of the strip's written off it, with their dark edge and their glow map, where they have one.
        void WriteOff(string lettering, string said, Vector2I at, string? glow) =>
            drawing.Words(said, LetteringOf(content, lettering), at, Colors.White, dark: LetteringOf(content, DarkOf(lettering)), glow: glow is null ? null : content.LoadTexture(glow));

        // The lettering of the dark edge under one of the strip's, and the glow maps of what is written in one.
        string DarkOf(string lettering) => styles.Darks.TryGetValue(lettering, out string? dark) ? dark : throw new ContentException(StylesFile, $"has no dark edge of the lettering {lettering}.");
        List<string> GlowsOf(string lettering) => styles.Glows.TryGetValue(lettering, out List<string>? glows) ? glows : throw new ContentException(StylesFile, $"has no glow maps of the lettering {lettering}.");

        // The two digits of her energy as each turns from the one value to the next, each with its own glow.
        void DrawTurning(int whole, double share, Vector2I at)
        {
            string going = TwoDigits(whole), coming = TwoDigits(whole + 1);
            LetterFont figures = LetteringOf(content, StripWords.Figures), dark = LetteringOf(content, DarkOf(StripWords.Figures));
            List<string> glows = GlowsOf(StripWords.Figures);
            for (int digit = 0; digit < 2; digit++)
            {
                drawing.TurningWords(
                    going[digit..(digit + 1)], coming[digit..(digit + 1)], share, figures, at + new Vector2I(digit * DigitWidth, 0), Colors.White, dark: dark,
                    goingGlow: content.LoadTexture(glows[going[digit] - '0']), comingGlow: content.LoadTexture(glows[coming[digit] - '0']));
            }

            static string TwoDigits(int value) => (Math.Max(0, value) % EnergyPerTank).ToString("00", System.Globalization.CultureInfo.InvariantCulture);
        }

        static void Write(Engine.Ui.PixelText? figures, int value) =>
            (figures ?? throw new InvalidOperationException("The countdown has not been made.")).Text = value.ToString("00", System.Globalization.CultureInfo.InvariantCulture);

        // A count is drawn in its digits, or in more, as far as its most, a digit further left for each it needs.
        void DrawCount(string part, int value, Counter counter, string lettering)
        {
            int digits = DigitsShown(value, counter.Digits, counter.MostDigits);
            DrawNumber(part, value, counter.At + middleMoved - new Vector2I((digits - counter.Digits) * DigitWidth, 0), digits, lettering);
        }

        // The lowest digits of a number, noughts leading, in the lettering: as one on the strip, and off it each with its own glow.
        void DrawNumber(string part, int value, Vector2I at, int digits, string lettering)
        {
            int reach = 1;
            for (int place = 0; place < digits; place++)
                reach *= 10;
            // A count drained below nought shows the digits of the word it stands for, as on the cartridge.
            string figures = ((value < 0 ? value + 65536 : value) % reach).ToString($"D{digits}", System.Globalization.CultureInfo.InvariantCulture);
            if (words is not null)
            {
                words.Write(part, lettering, figures, at);
                return;
            }

            List<string> glows = GlowsOf(lettering);
            for (int digit = 0; digit < digits; digit++)
                WriteOff(lettering, figures[digit..(digit + 1)], at + new Vector2I(digit * DigitWidth, 0), glows[figures[digit] - '0']);
        }
    }

    /// <summary>The lettering whose data file is <paramref name="file"/>, read the first time it is written in off the strip.</summary>
    /// <param name="content">The game's content it is read from.</param>
    /// <param name="file">The data file, a path within the assets tree.</param>
    private LetterFont LetteringOf(ContentLibrary content, string file)
    {
        if (!_letterings.TryGetValue(file, out LetterFont? lettering))
            _letterings[file] = lettering = LetterFont.Read(content, file);
        return lettering;
    }

    /// <summary>AUTO in the player's language, where her reserves refill her by themselves; null where they do not.</summary>
    /// <param name="session">The game, whose text gives the word.</param>
    /// <param name="inventory">What she has.</param>
    private static string? AutoOf(GameSession session, Inventory inventory) => inventory.Can(Abilities.AutoReserves) ? session.Text.Get("hud_auto") : null;

    /// <summary>
    /// Shows itself for an update of her death that plays nothing of play, while her energy still rolls to what she has: with
    /// CLASSIC, and once it has, nothing.
    /// </summary>
    public void RollOn(GameSession session, Room room)
    {
        if (_answers is { Rolls: true })
            Refresh(session, room);
    }

    /// <summary>Whether what <paramref name="icon"/> stands for is carried.</summary>
    private static bool Carries(Inventory inventory, Icon icon) => inventory.Capacity(icon.Selects) > 0 || inventory.Owns(icon.Selects);

    /// <summary>
    /// What the HUD shows as the look <paramref name="style"/> of a mod's style sees it: its energy, what is carried and the map at
    /// <paramref name="areas"/>, and the icon of <paramref name="selected"/> marked, none for none.
    /// </summary>
    /// <param name="session">The game, whose display, clock and pause the look is told of.</param>
    /// <param name="room">The room play is in, whose machines at work and whose player's energy and last hurt the look is told of.</param>
    /// <param name="style">The mod's style, which says whether its energy and what is carried bring their own glow.</param>
    /// <param name="areas">Where the HUD's three parts lie on the display: her energy, what she carries, and the map.</param>
    /// <param name="top">Where at the display's top the look may show things of its own.</param>
    /// <param name="countdown">The escape's countdown as it is shown now; null while it is not.</param>
    /// <param name="named">The name of where she is as it shows now; null while none shows.</param>
    /// <param name="selected">What she has selected, by name; null where the weapon readout shows it in place of the icons.</param>
    private HudFacts FactsOf(GameSession session, Room room, LookHudData style, Rect2I[] areas, HudTop top, HudCountdown? countdown, HudNaming? named, string? selected)
    {
        ShownView display = session.Shown;
        bool glows = style.Glows == true;
        HudPart Part(int at) => new(areas[at].Position.X, areas[at].Position.Y, areas[at].Size.X, areas[at].Size.Y, glows && at < 2);
        HudItem? marked = null;
        if (_icons.Find(icon => icon.Selects == selected) is { } icon)
        {
            Vector2 size = session.Content.LoadTexture(icon.Picture).GetSize();
            marked = new HudItem(icon.At.X, icon.At.Y, size.X, size.Y, _counters.Exists(counter => counter.Amount == icon.Selects));
        }

        return new HudFacts(
            new LookRect(-display.Margin.X, 0, display.Size.X, display.Size.Y), [Part(0), Part(1), Part(2)], top, countdown, marked, Carried: [],
            [.. room.Objects.OfType<Engine.World.Objects.IShowsWork>().Where(thing => thing.WorkDone is not null)
                .Select(thing => new HudWork(thing.DoneMessage, thing.WorkDone!.Value, Menus.StationMessages.HudTells(session, thing.DoneMessage)))],
            room.Player is Samus she && she.Inventory.Amount(Inventory.Energy) <= she.Values.LowEnergy, session.Clock.Updates, room.Player.HurtAt, session.PauseIsAsked, Death: null, Pause: null, Stations: [], Raining: false, EnergySeen, Map: null, MovedSeen, named);
    }

    /// <summary>
    /// The strip's picture cut into its three parts: under her energy, up to the first of what she carries; under what
    /// she carries, up to the map; and under the map.
    /// </summary>
    /// <param name="content">The game's content, which the strip's background is loaded from.</param>
    /// <returns>Each part's picture, and how far across the strip it begins.</returns>
    private (Texture2D Picture, int From)[] CutTemplate(ContentLibrary content)
    {
        Texture2D template = content.LoadTexture(_template);
        int carried = Math.Min(_icons.Min(icon => icon.At.X), _counters.Min(counter => counter.At.X));
        int[] from = [0, carried, _minimapAt.X, template.GetWidth()];
        if (from[1] <= from[0] || from[2] <= from[1] || from[3] <= from[2])
            throw new InvalidOperationException($"The HUD's strip cannot be cut at {from[1]} and {from[2]}: its parts must lie left to right within its {from[3]} pixels.");
        return [.. Enumerable.Range(0, 3).Select(part => ((Texture2D)new AtlasTexture
        {
            Atlas = template,
            Region = new Rect2(from[part], 0, from[part + 1] - from[part], template.GetHeight()),
        }, from[part]))];
    }

    /// <summary>The white laid over the screen once time has run out, over the HUD too; null until it first shows.</summary>
    private ScreenFade? _whiteOut;

    /// <summary>
    /// Shows how far time running out has whitened the screen, in parts of <see cref="Escape.WhiteOutParts"/>: all of
    /// it, this included. It is shown here, over play, and not by the time up, because it stays as it stood when
    /// something takes play from beneath the time up.
    /// </summary>
    /// <param name="parts">How many of those parts are white, 0 for a screen as it is.</param>
    private void ShowWhiteOut(int parts)
    {
        if (_whiteOut is null)
        {
            if (parts == 0)
                return;
            _whiteOut = new ScreenFade { Name = "WhiteOut", Colour = Colors.White, Layer = Layer + 1 };
            AddChild(_whiteOut);
        }

        _whiteOut.Cover(parts, Escape.WhiteOutParts);
    }

    /// <summary>What draws its pictures and rectangles, wherever it is laid now.</summary>
    private HudCanvas HudCanvasNode => LaidIn.GetNode<HudCanvas>("Canvas");

    /// <summary>The map around where Samus is, wherever it is laid now; none in a scene without one.</summary>
    private MapView? MinimapNode => LaidIn.GetNodeOrNull<MapView>("Minimap");

    /// <summary>What its pictures, its map and its countdown are laid in: itself, or the picture of a mod's style that reads the HUD as one.</summary>
    private Node LaidIn => _stage?.Drawn ?? this;

    /// <summary>Where the look of a mod's style is shown while one is the style, and the laying of the assets it was made at; none with the game's own styles, for which nothing is made or worked out.</summary>
    private HudStage? _stage;

    /// <summary>Which laying of the assets the stage was made at; once they are laid again, as mods change, another stage is made.</summary>
    private int _stageAt;

    /// <summary>What the look of a mod's style is told of the HUD, as it was last brought up to date; null until it is with such a style.</summary>
    private HudFacts? _facts;

    /// <summary>The escape's countdown, for the look of a mod's style to draw in its place; none with the game's own styles.</summary>
    private Countdown? _countdown;

    /// <summary>What a look draws the countdown in its place by, after <c>draw_</c>.</summary>
    private const string CountdownName = "countdown";

    /// <summary>
    /// The escape's countdown as the look of a mod's style may draw it in its place (<c>draw_countdown</c>): where that does not
    /// have the game's own drawn, the HUD shows none of it, from the next update, and it comes up again as it is drawn again.
    /// </summary>
    /// <param name="hud">The HUD it is shown on, which goes on showing it while no look draws it.</param>
    /// <param name="escape">The countdown itself, whose time left the look is told.</param>
    private sealed class Countdown(Hud hud, Escape escape) : IDrawnByLook
    {
        /// <summary>Whether a look draws it now, so that the HUD leaves its own out.</summary>
        public bool Rests { get; private set; }

        /// <inheritdoc/>
        public string LookName => CountdownName;

        /// <inheritdoc/>
        public object Seen { get; } = new SeenCountdown(hud, escape);

        /// <inheritdoc/>
        public void ShowOwn(bool shown) => Rests = !shown;
    }

    /// <summary>What a look draws her energy's tanks in their place by, after <c>draw_</c>.</summary>
    private const string EnergyName = "energy";

    /// <summary>
    /// Her energy's tanks as the look of a mod's style may draw them in their place (<c>draw_energy</c>), made only where it does: where
    /// that does not have the game's own drawn, the HUD shows the rest of itself, her energy's figures among it, without them, from the same frame.
    /// </summary>
    /// <param name="hud">The HUD they are part of, whose drawing leaves them out while a look draws them.</param>
    private sealed class DrawnTanks(Hud hud) : IDrawnByLook
    {
        /// <inheritdoc/>
        public string LookName => EnergyName;

        /// <inheritdoc/>
        public object Seen { get; } = new SeenEnergy(hud);

        /// <inheritdoc/>
        public void ShowOwn(bool shown) => hud.HudCanvasNode.Rest(shown || hud._energyDrawn is not { } drawn ? null : (drawn.From, drawn.Figures));
    }

    /// <summary>
    /// Her energy as it was last drawn: how much she has, the value it shows as, how many tanks are shown, and from which place; where its tanks and then
    /// its two figures begin among what was drawn, one after the other; how many reserve tanks are drawn, and where the mark that they
    /// refill it by themselves is among what was drawn, if it is; and the readout's look where it is in its figures.
    /// </summary>
    /// <param name="Amount">How much energy she had, tanks and all.</param>
    /// <param name="Shown">The value its tanks and figures were drawn at: what she had, or, while it rolls there, where it had got to, between two whole values.</param>
    /// <param name="Tanks">How many tanks were shown, full or empty.</param>
    /// <param name="Left">What was added to each tank's place, the display's left edge and the style's inset.</param>
    /// <param name="On">The drawing they are in.</param>
    /// <param name="From">Which of the things on it is the first tank, or the first figure where there are none.</param>
    /// <param name="Figures">Which of them is the first of the two figures.</param>
    /// <param name="Reserves">How many reserve tanks are drawn beside them.</param>
    /// <param name="Auto">Which of the things drawn is the mark that they refill it by themselves; null where it is not drawn.</param>
    /// <param name="Readout">What the readout is drawn with, where the figures are its; null where they are the strip's.</param>
    internal sealed record EnergyDrawn(int Amount, double Shown, int Tanks, Vector2I Left, HudDrawing On, int From, int Figures, int Reserves, int? Auto, ReadoutLook? Readout)
    {
        /// <summary>The whole value its tanks are full or empty by, and its figures show or are turning from.</summary>
        public int Whole => (int)Math.Floor(Shown);
    }

    /// <summary>Her energy as it was last drawn with the look of a mod's style; null with the game's own styles.</summary>
    private EnergyDrawn? _energyDrawn;

    /// <summary>Her energy's tanks, for a look to draw in their place; null until a look of the room gives the function that does.</summary>
    private DrawnTanks? _drawnTanks;

    /// <summary>Her energy as it was last drawn, with the look of a mod's style.</summary>
    internal EnergyDrawn EnergyShown => _energyDrawn ?? throw new InvalidOperationException("The HUD has not shown itself with a look yet.");

    /// <summary>The tanks her energy is shown in, with the look of a mod's style: each where it was last drawn, and whether full.</summary>
    internal IReadOnlyList<HudTank> EnergyTanks
    {
        get
        {
            EnergyDrawn drawn = EnergyShown;
            return [.. Enumerable.Range(0, drawn.Tanks).Select(tank =>
            {
                Vector2I at = drawn.Left + (drawn.Readout is { } look ? EnergyReadout.TankAt(look.Data.Energy, tank) : _tankPlaces[tank]);
                return new HudTank(tank < drawn.Whole / EnergyPerTank, at.X, at.Y);
            })];
        }
    }

    /// <summary>Her energy as it was last drawn, as the look of a mod's style is told of it: with the rest of what the HUD shows.</summary>
    private HudEnergy EnergySeen
    {
        get
        {
            EnergyDrawn drawn = EnergyShown;
            HudTankLook tank = EnergyTank(full: true);
            return new HudEnergy(
                [.. EnergyTanks.Select(each => new LookRect(each.X, each.Y, tank.Width, tank.Height))],
                [Within(drawn.Figures), Within(drawn.Figures + 1)],
                drawn.Readout is { } look ? [.. Enumerable.Range(0, drawn.Reserves).Select(reserve => ReserveIn(look.Data.Energy, reserve))] : [],
                drawn.Auto is { } auto ? Within(auto) : null, drawn.Amount, drawn.Shown);

            // What is drawn there, within its edge.
            LookRect Within(int at)
            {
                Rect2I area = EnergyReadout.InsideOf(drawn.On.All[at]);
                return new LookRect(area.Position.X, area.Position.Y, area.Size.X, area.Size.Y);
            }

            LookRect ReserveIn(ReadoutEnergyData data, int reserve)
            {
                Vector2I at = drawn.Left + EnergyReadout.ReserveAt(data, reserve);
                return new LookRect(at.X, at.Y, data.Square, data.Square);
            }
        }
    }

    /// <summary>How far each part of the HUD lies from its place as it moves with her, as the look of a mod's style is told of it, for it to draw.</summary>
    private HudMoved MovedSeen
    {
        get
        {
            (Vector2I energy, Vector2I middle, Vector2I map) = _answers!.Moved;
            return new HudMoved(new HudShift(energy.X, energy.Y), new HudShift(middle.X, middle.Y), new HudShift(map.X, map.Y));
        }
    }

    /// <summary>What a <paramref name="full"/> tank of her energy is drawn with, or an empty one, with the look of a mod's style: the readout's square, or the strip's picture.</summary>
    /// <param name="full">True for a tank that holds its hundred, false for one that holds none.</param>
    internal HudTankLook EnergyTank(bool full)
    {
        EnergyDrawn drawn = EnergyShown;
        if (drawn.Readout is { } look)
            return new HudTankLook(null, look.Data.Energy.Square, look.Data.Energy.Square, LookColour.Of(WeaponReadoutRules.Snap(new Color(full ? look.Data.Tank : look.Data.EmptyTank))), null);
        ContentLibrary content = _content!;
        string picture = _styles!.Pictures[full ? _tankFull : _tankEmpty];
        Vector2 size = content.LoadTexture(picture).GetSize();
        return new HudTankLook(picture, size.X - 2, size.Y - 2, LookColour.Of(Colors.White), drawn.On.All[drawn.Figures].Glows ? content.MapOf(picture, "glow") : null);
    }

    /// <summary>The look of a mod's style is of <paramref name="room"/> from now, and the parts of the HUD it may draw in their place are among the things its looks draw.</summary>
    /// <param name="room">The room play has come into; the one the look is of already changes nothing.</param>
    private void GoTo(Room room)
    {
        if (_stage?.GoTo(room) == true)
            JoinDrawn(room);
    }

    /// <summary>The countdown is one of the things the looks of <paramref name="room"/> draw, and so are her energy's tanks where one gives their function.</summary>
    /// <param name="room">The room whose looks are to be asked to draw them.</param>
    private void JoinDrawn(Room room)
    {
        room.JoinDrawn(_countdown!, CountdownName);
        room.JoinDrawn(EnergyName, this, static hud => hud._drawnTanks ??= new DrawnTanks(hud));
    }

    /// <summary>The update she began to die on, as the look of a mod's style is told of her death by; none while she lives, or with the game's own styles.</summary>
    private long? _diedAt;

    /// <inheritdoc/>
    /// <remarks>What goes on while the HUD is not brought up to date, as her death does, is as it is when asked, worked out only then.</remarks>
    internal override HudFacts Facts => (_facts ?? throw new InvalidOperationException("The HUD has not shown itself with a look yet.")) with
    {
        Death = _diedAt is { } died ? new HudDeath(_session!.UpdateNumber - died, SuitBreaksFor(_session)) : null,
        Pause = PauseSeen(_session!),
        Stations = [.. _session!.Player.Room.Objects.OfType<Engine.World.Objects.Station>().Select(station => new HudStation(
            station.Kind, station.Kind == Engine.World.Objects.Station.Does.Refills ? station.Values.Refills : [],
            station.Position.X.Whole, station.Position.Y.Whole, station.Size.X, station.Size.Y))],
        Raining = _session.Player.Room.OnlyLooks.Any(static place => place.LookName == Engine.World.Effects.ParticleRain.Named && place.Seen is Engine.World.Effects.SeenRain { Falls: true }),
        Map = MapSeen(_session, _session.Player.Room),
        Carried = [.. _icons.Where(icon => Carries(_session.Player.Inventory, icon)).Select(icon => icon.Selects)],
    };

    /// <summary>The look's folder of the area maps a look is shown: the pause screen's, whose cells hold nothing but themselves.</summary>
    private const string MapFolder = "areas";

    /// <summary>The map as the look of a mod's style sees it, and the room it was last asked for in: the same one for as long as she is in the room; none before it is asked for, or with the game's own styles.</summary>
    private (Room Room, SeenMap Map)? _map;

    /// <summary>The map of the area of <paramref name="room"/> as a look sees it; none where the room is on no map.</summary>
    private SeenMap? MapSeen(GameSession session, Room room)
    {
        if (room.Place.Area.Length == 0)
            return null;
        if (_map?.Room != room)
            _map = (room, new SeenMap(room, () => AreaMaps.Of(session, MapFolder, room.Place.Area)));
        return _map?.Map;
    }

    /// <summary>Whether her death is what <paramref name="session"/> plays now, which each build answers.</summary>
    /// <param name="session">The game, whose mode is asked of.</param>
    internal static partial bool IsHerDeath(GameSession session);

    /// <summary>The updates her suit has been breaking up for in her death, which each build answers; none until it begins, or while she lives.</summary>
    /// <param name="session">The game, whose mode is asked of.</param>
    private static partial int? SuitBreaksFor(GameSession session);

    /// <summary>The pause laid over play now, what may lie over it aside, as a look sees it, which each build answers; none while there is none.</summary>
    /// <param name="session">The game, whose mode and each mode that one keeps beneath it are gone through until one is a pause.</param>
    private static partial HudPause? PauseSeen(GameSession session);

    /// <summary>The session whose play the look of a mod's style is shown with, kept as the style goes, since its look is let go of at the frame's end and may ask till then; none before one is shown.</summary>
    private GameSession? _session;

    /// <summary>The strip's black, shown in the CLASSIC style alone; and the style shown.</summary>
    private ScreenCover? _band;

    /// <summary>The style it is shown in now, by name.</summary>
    private string _style = HudStyles.Classic;

    /// <summary>What of the HUD answers play; none with CLASSIC, which is as the cartridge's is.</summary>
    private HudAnswers? _answers;

    /// <summary>What the name of where she is is drawn in, in FLOATING; none with CLASSIC, and with a mod's style, whose look draws it.</summary>
    private HudName? _name;

    /// <summary>The update the escape's countdown was first shown on, since it last was not; none while it is not.</summary>
    private long? _countdownFrom;

    /// <summary>
    /// Shows <paramref name="style"/>: the strip's black with CLASSIC alone, and with a mod's the stage of its look, made for it,
    /// the pictures, the map and the countdown laid in its picture or taken out as it comes and goes.
    /// </summary>
    /// <param name="session">The game, whose assets having been laid again has the same style's stage made afresh.</param>
    /// <param name="room">The room play is in, whose looks the parts a look may draw are joined to and taken from.</param>
    /// <param name="style">The style chosen, by name.</param>
    /// <param name="ofMod">Whether a mod gives that style, so that it has a look to stage.</param>
    private void ShowStyle(GameSession session, Room room, string style, bool ofMod)
    {
        if (style == _style && (_stage is null || _stageAt == session.Content.Layings))
        {
            GoTo(room);
            return;
        }

        _style = style;
        LetStripWordsGo();
        if (_name is not null)
        {
            RemoveChild(_name);
            _name.QueueFree();
        }

        (_answers, _name) = (null, null);
        if (style != HudStyles.Classic)
        {
            HudStylesData styles = _styles ??= StylesOf(session.Content);
            _answers = new HudAnswers(new HudNames(styles.Names, session.Content));
            if (!ofMod)
            {
                _name = _answers.Names.MakeNode(new Color(styles.Edge));
                AddChild(_name);
            }
        }

        ScreenCover band = _band ?? throw new InvalidOperationException("The HUD has not been presented.");
        band.Visible = style == HudStyles.Classic;
        DrawOwnPicture(style != HudStyles.Classic);
        if (!ofMod && _stage is null)
            return;
        Node?[] laid = [HudCanvasNode, MinimapNode, _timer];
        HudStage? gone = _stage;
        _stage = null;
        if (_countdown is not null)
            room.LeaveDrawn(_countdown);
        if (_drawnTanks is not null)
            room.LeaveDrawn(_drawnTanks);
        if (_energyDrawn is not null)
            ((HudCanvas)laid[0]!).Rest(null);
        (_countdown, _drawnTanks, _energyDrawn, _diedAt, _map) = (null, null, null, null, null);
        if (ofMod)
        {
            _session = session;
            _stage = new HudStage(this, room, style);
            _countdown = new Countdown(this, session.Service<Escape>());
            _stageAt = session.Content.Layings;
            AddChild(_stage);
            _stage.ShowUnder(Visible);
            MoveChild(_stage, band.GetIndex() + 1);
            _stage.GoTo(room);
            JoinDrawn(room);
        }
        // Out of a look's picture they lie where the scene has them: the pictures and the map under the controls and the countdown.
        int at = band.GetIndex() + 1;
        foreach (Node child in laid.OfType<Node>())
        {
            // What is laid in a look's picture is no longer the scene's own.
            child.Owner = null;
            child.Reparent(LaidIn, keepGlobalTransform: false);
            if (LaidIn == this && child != _timer)
                MoveChild(child, at++);
        }

        gone?.QueueFree();
    }

    /// <summary>What a look draws under the HUD is drawn in the picture the HUD is drawn in: its own, or none for the game's.</summary>
    /// <inheritdoc/>
    protected override void OnOwnPictureChanged(SubViewport? own) => _stage?.DrawUnderIn(own);

    // The weapon readout and her energy in its figures, for the other styles than CLASSIC; the style and the WEAPON they were
    // begun for; and the update they were last stepped on.
    /// <summary>What was shown as selected as it was last listened for, and what was then selected; null before the first time.</summary>
    private (string Shown, string Selected)? _heard;

    /// <summary>
    /// Sounds a change of what is shown as selected, however it came about, once an update <paramref name="room"/> was played on, as
    /// the cartridge's HUD does: silently in a spin or a wall jump, with the grapple's line out, or while the X-ray holds time still.
    /// Under a scheme that readies ammunition what is taken is sounded, though it was shown already, as Zero Mission sounds it, and
    /// what is put away again is not.
    /// </summary>
    /// <param name="session">The game, which the sound is asked of.</param>
    /// <param name="room">The room shown, with Samus in it. As it is only being entered nothing is listened for.</param>
    /// <param name="armed">What is armed.</param>
    private void SoundArmed(GameSession session, Room room, Schemes.Armament armed)
    {
        if (_heard is not null && !room.WasPlayedOn(session.UpdateNumber))
            return;
        (string Shown, string Selected) now = (armed.Shown, armed.Selected);
        bool changed = _heard is { } last && (armed.Readies && now.Selected != last.Selected ? now.Selected.Length > 0 : now.Shown != last.Shown);
        _heard = now;
        if (changed && room.Player is Samus { State: not (SpinJumpingState or Engine.Actors.WallJumpingState or XrayState), Grapple: not { IsOut: true } })
            session.Sounds.Request(Sounds.ItemSelect, channel: "hud");
    }

    /// <summary>What she has selected, as the readout at the bottom right shows it and plays out its changes.</summary>
    private WeaponReadout _readout = new();

    /// <summary>Her energy in the readout's figures, which flash as she is hit.</summary>
    private EnergyReadout _energyReadout = new();

    /// <summary>The style and the WEAPON the two readouts were begun for; when either changes they begin afresh.</summary>
    private (string Style, ReadoutSize Weapon) _readoutsFor;

    /// <summary>The update the readouts last stepped on, so that they step once in it, and the update of the hit they last showed.</summary>
    private long _readoutFrame = long.MinValue, _readoutHurt = long.MinValue / 2;

    /// <summary>The control over the weapon readout, which steps what she has selected; there only while the readout is shown.</summary>
    private readonly AreaControl _readoutControl = new() { Name = "ReadoutControl", Presses = new HashSet<GameAction> { Actions.ItemSelect }, Visible = false };

    /// <summary>
    /// Has the readouts read play, where it <paramref name="steps"/>, and draws them: her energy at the top left, and what
    /// she has selected at the bottom right, at the size <paramref name="weapon"/> sets, <paramref name="styleInset"/> further in as the style has it, clear of the touch controls,
    /// and <paramref name="moved"/> from there as the HUD moves with her. Gives the column's place.
    /// </summary>
    /// <param name="session">The game, whose display says where the bottom right is and whose clock when she was last hurt.</param>
    /// <param name="samus">The player, whose inventory, weapons and hurt are read.</param>
    /// <param name="drawing">What the readouts are added to.</param>
    /// <param name="look">The pictures, places and colours they are drawn with.</param>
    /// <param name="left">What her energy's places are moved by, to the display's left edge and in from it.</param>
    /// <param name="moved">How far from its place the column is drawn, as the HUD moves with her.</param>
    /// <param name="styleInset">How much further in from the edges the style keeps the column, in pixels.</param>
    /// <param name="energy">Her energy, tanks and all, and how many tanks are shown.</param>
    /// <param name="armed">What is armed, and what can be.</param>
    /// <param name="weapon">The size the player has the weapon readout at.</param>
    /// <param name="steps">Whether this is the first showing of an update, on which the readouts move on.</param>
    private Rect2I DrawReadouts(
        GameSession session, Player samus, HudDrawing drawing, ReadoutLook look, Vector2I left, Vector2I moved, int styleInset, (double Energy, int Tanks) energy, Schemes.Armament armed, ReadoutSize weapon, bool steps)
    {
        Inventory inventory = samus.Inventory;
        int scale = weapon == ReadoutSize.Large ? 2 : 1;
        Vector2I size = new Vector2I(WeaponReadoutRules.Column, WeaponReadoutRules.Height) * scale;
        int inset = look.Data.Inset + styleInset;
        Rect2I place = new(new Vector2I(session.Shown.Size.X - session.Shown.Margin.X - inset, session.Shown.Size.Y - inset) - size, size);
        place = _overlay?.Clear(place) ?? place;
        // The readout is a control too: pressing it steps what she has selected, as Select does.
        (_readoutControl.Position, _readoutControl.Size) = (place.Position, place.Size);
        if (steps)
        {
            // A hit flashes her figures, once; energy lost any other way does not.
            _energyReadout.Step(samus.HurtAt != _readoutHurt && session.Clock.Updates - samus.HurtAt <= 1);
            _readoutHurt = samus.HurtAt;
            _readout.Step(ReadingOf(samus, armed));
        }

        _readout.Draw(drawing, look, place.Position + moved, scale, inventory.Can, VisorOptics.Moves(session.Configuration));
        int reserves = inventory.Capacity(Amounts.ReserveEnergy) / EnergyPerTank;
        string? auto = AutoOf(session, inventory);
        int from = drawing.All.Count, figures = _energyReadout.Draw(drawing, look, left, energy.Energy, energy.Tanks, inventory.Amount(Amounts.ReserveEnergy), reserves, auto);
        if (_stage is not null)
            _energyDrawn = new EnergyDrawn(inventory.Amount(Inventory.Energy), energy.Energy, energy.Tanks, left, drawing, from, figures, reserves, reserves > 0 && auto is not null ? drawing.All.Count - 1 : null, look);
        return place;
    }

    /// <summary>What the weapon readout reads of <paramref name="samus"/>: the things Select steps through are the game's own list of them, in its order.</summary>
    /// <param name="samus">The player, whose items, ammunition, shots, charge, grapple's line and X-ray scope it reads.</param>
    /// <param name="armed">What is armed, and what can be.</param>
    private static ReadoutInput ReadingOf(Player samus, Schemes.Armament armed)
    {
        Inventory inventory = samus.Inventory;
        IReadOnlyDictionary<string, HandItemData> items = armed.Items;
        Dictionary<string, (int, int)> ammo = items.Keys.Where(item => inventory.Capacity(item) > 0)
            .ToDictionary(item => item, item => (inventory.Amount(item), inventory.Capacity(item)), StringComparer.Ordinal);
        Dictionary<string, string> fires = items.Where(item => (item.Value.FiresInBall ?? item.Value.Fires) is { Length: > 0 })
            .ToDictionary(item => item.Key, item => item.Value.FiresInBall ?? item.Value.Fires!, StringComparer.Ordinal);
        int chargeUpdates = samus.Weapons.All.FirstOrDefault(weapon => weapon.Name == Arsenal.Beam)?.ChargeUpdates ?? 0;
        float charge = chargeUpdates > 0 && samus.Weapons.ChargedFor > 0 ? Math.Min(1f, samus.Weapons.ChargedFor / (float)chargeUpdates) : -1;
        return new ReadoutInput(
            armed.Shown, ["", .. items.Keys.Where(item => ammo.ContainsKey(item) || inventory.Owns(item))], ammo, fires, samus.Weapons.Firings, charge,
            samus is IGrapples { LineIsOut: true } || samus is ILooksByXray { XrayIsOpen: true });
    }

    /// <summary>Where the map's cells lie on the standard screen, as the HUD was last shown; none while it shows none.</summary>
    public Rect2I? MapWindow => MinimapNode is { Visible: true } minimap
        ? new Rect2I((Vector2I)(minimap.Position + Offset), MinimapCells * DigitWidth) : null;

    /// <summary>The HUD's map as it is now, but as many as <paramref name="cells"/> about the same cell, for the map of a saved game to close onto it as (<see cref="HudPages.SaveMap"/>); none while it shows none.</summary>
    /// <param name="session">The game, whose progress says what of the map is explored.</param>
    /// <param name="room">The room she is in, whose area's map it is.</param>
    /// <param name="cells">How many cells of it are made, across and down, both odd so that hers is in the middle.</param>
    public HudMapPictures? MapOf(GameSession session, Room room, Vector2I cells)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(room);
        if (MinimapNode is not { Visible: true } minimap)
            return null;
        var map = new MapView { Name = "HudCells", Window = cells, Centre = minimap.Centre, Reveals = minimap.Reveals };
        map.Present(AreaMaps.Shown(session, Values.AreaFolder, room.Place.Area), session.Progress, session.Content, session.Text);
        HudStylesData styles = StylesOf(session.Content);
        Texture2D border = session.Content.LoadTexture(styles.MapBorder.Picture);
        return new HudMapPictures(map, MinimapCells * DigitWidth, session.Content.LoadTexture(_minimapBacking), border,
            new Rect2I(new Vector2I(styles.MapBorder.X, styles.MapBorder.Y) - _minimapAt, (Vector2I)border.GetSize()), new Color(styles.Edge));
    }

    /// <summary>Whether the map marks the cell Samus is in at this update of its blink, which goes by the short count.</summary>
    /// <param name="session">The game, by whose clock it blinks.</param>
    public static bool MarksHere(GameSession session) => session.Clock.ShortUpdates / BlinkUpdates % 2 == 0;

    /// <summary>Shows the map around the cell Samus is in, that cell shown as hers every other while.</summary>
    /// <param name="session">The game, whose progress says what of the map is explored.</param>
    /// <param name="room">The room she is in, whose place on its area's map, and hers in it, say which cell is hers.</param>
    /// <param name="at">Where the map's top left goes, the display's right edge reckoned in.</param>
    private void ShowMinimap(GameSession session, Room room, Vector2I at)
    {
        if (MinimapNode is not { } minimap)
            return;
        minimap.Position = at;
        // A room whose map is hidden, as a boss's may be, explores none of it, and its every cell shows blank: the
        // backing beneath, which is the cartridge's own picture of a hidden cell.
        RoomPlace place = room.Place;
        minimap.Visible = room.MapShown && place.Area.Length > 0;
        if (!minimap.Visible)
            return;
        minimap.Reveals = session.Service<Assists.TesterAssists>().Now(session).MapReveal;
        // The map shown is the whole world's where it lies on one map (#4928), Samus's cell where her area lies on it.
        Area area = AreaMaps.Shown(session, Values.AreaFolder, place.Area);
        Player samus = room.Player;
        var within = new Vector2I(samus.Position.X.Whole / room.MapCellSize.X, samus.Position.Y.Whole / room.MapCellSize.Y);
        minimap.Centre = AreaMaps.ShownCell(session, place) + within;

        // The mark blinks by the short count, which a door's scroll starts over.
        minimap.Here = MarksHere(session) ? minimap.Centre : null;
        minimap.Present(area, session.Progress, session.Content, session.Text);
    }

    /// <summary>Reads its values from its data file.</summary>
    /// <param name="content">The game's content its data file is read from, any mods laid over it.</param>
    private void LoadValues(ContentLibrary content)
    {
        HudValues values = content.Data<HudValues>(DataFile);
        _values = values;
        ContentLibrary.Made(DataFile, ReadValues);
    }
}

/// <summary>
/// What the HUD's map is drawn of, off the strip: its cells, of which the HUD shows <paramref name="Size"/> pixels, what lies under each of them, and the border about them, on black
/// of the border's size with an edge a pixel wide of <paramref name="Edge"/>, which lies at <paramref name="Border"/> from the
/// cells' corner.
/// </summary>
/// <param name="Cells">The map's cells, in no tree yet, hers in their middle.</param>
/// <param name="Size">How much of them the HUD shows, in pixels.</param>
/// <param name="Backing">What lies under each cell.</param>
/// <param name="BorderPicture">The edges of the map, its top and its right.</param>
/// <param name="Border">Where that picture lies, from the corner of the cells the HUD shows.</param>
/// <param name="Edge">The colour of the dark edge about it all.</param>
public sealed record HudMapPictures(MapView Cells, Vector2I Size, Texture2D Backing, Texture2D BorderPicture, Rect2I Border, Color Edge);
