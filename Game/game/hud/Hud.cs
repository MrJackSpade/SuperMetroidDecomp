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
/// countdown's words and figures (#4829); its child "Minimap" is the map. The countdown is shown by a class of its own
/// (<see cref="HudTimer"/>), the map brought up to date by another (<see cref="HudMinimap"/>), the white of time run out laid
/// by another (<see cref="HudWhiteOut"/>), and a change of the item selected sounded by another (<see cref="HudItemSounds"/>).
/// What the other styles draw is in a data file of their own (<see cref="StylesFile"/>, <see cref="HudStylesData"/>), and the
/// readouts' in another (<see cref="ReadoutLook"/>).
/// Its controls, which the pointer presses (#4627), are its parts: her energy's part of the strip pauses on the equipment
/// page, the map's part pauses as the pause button does, and each of her items' icons chooses that item.
/// </remarks>
public partial class Hud : GameHud, Engine.Core.ITakes<HudStyles>, Engine.Core.ITakes<Escape>, Engine.Core.ITakes<Schemes.SamusSchemes>, Engine.Core.ITakes<Assists.TesterAssists>
{
    /// <summary>The session's escape's countdown, handed as this is made.</summary>
    private Escape _escape = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Escape>.Take(Escape service) => _escape = service;

    /// <summary>The session's control schemes, handed as this is made.</summary>
    private Schemes.SamusSchemes _schemes = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Schemes.SamusSchemes>.Take(Schemes.SamusSchemes service) => _schemes = service;

    /// <summary>What brings the map around where she is up to date, made of the session's tester's assists, handed as this is made.</summary>
    private HudMinimap _minimap = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Assists.TesterAssists>.Take(Assists.TesterAssists service) => _minimap = new HudMinimap(service);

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
    internal const int MostTanks = 14;

    /// <summary>How wide a digit is, and a cell of the map each way.</summary>
    private const int DigitWidth = 8;

    /// <summary>How many cells of the map are shown, across and down.</summary>
    private static readonly Vector2I MinimapCells = new(5, 3);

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

    /// <summary>The escape's countdown as it is shown: its label, its words and its figures.</summary>
    private readonly HudTimer _timer = new();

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
    private HudStyles _hudStyles = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<HudStyles>.Take(HudStyles service) => _hudStyles = service;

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
        _timer.Read(data.Timer);
        LetStripWordsGo();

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
        VisibilityChanged += () =>
        {
            _stage?.ShowUnder(Visible);
            foreach (HudStage stage in _screenStages)
                stage.ShowUnder(Visible);
        };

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
        _overlay = new TouchOverlay(session, new MenuTouchLook(session.Content)) { Name = "TouchOverlay", Layer = Layer };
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
        (string style, LookHudData? ofMod) = _hudStyles.ShownBy(session, shown.HudStyle);
        ReadoutSize weapon = shown.WeaponReadout;
        bool classic = style == HudStyles.Classic;
        HudStylesData styles = _styles ??= StylesOf(content);
        ReadoutLook look = _look ??= ReadoutLook.Read(content);
        var drawing = new HudDrawing { Edge = new Color(styles.Edge) };
        // What a mod's style says of the showing, and what shows her energy and what she carries: the HUD asks each from here on,
        // and not again whose the style is or whether the weapon readout is shown.
        StyleShown ofStyle = ofMod is not null ? new ModStyle(ofMod) : classic ? new ClassicStyle() : new OwnStyle();
        Carried carried = !classic && shown.ShowsReadout
            ? new CarriedInReadout(this, drawing, look, session, samus, ofStyle.Inset, weapon)
            : new CarriedOnStrip(this, content, drawing, styles, session, inventory, ofStyle.Inset);

        // On a display wider than the standard screen her energy keeps to its left edge and the map to its right;
        // what she carries stays in the middle. Each part of the strip moves with what lies on it.
        ShownView display = session.Shown;
        // A mod's style may keep the HUD further in from the edges. Where the weapon readout leaves nothing
        // in the middle, the parts move in and down. Else the strip's three parts are cut flush with each other: her energy and
        // the map stay in the items' row, and move in only as far as the display's room beside the standard screen lets them
        // without reaching the items.
        Vector2I inset = carried.Inset(display);
        var left = new Vector2I(-display.Margin.X + inset.X, inset.Y);
        var right = new Vector2I(display.Size.X - display.Standard.X - display.Margin.X - inset.X, inset.Y);
        Vector2I[] sides = [left, Vector2I.Zero, right];
        (Texture2D Picture, int From)[] parts = _templateParts ??= CutTemplate(content);
        Rect2I PartArea(int part) => new(new Vector2I(parts[part].From, 0) + sides[part], (Vector2I)parts[part].Picture.GetSize());
        ShowStyle(session, room, style, ofStyle);
        ShowScreenLooks(session, room);
        // While a pause is over play, or a countdown has the top, a name neither moves on nor shows; with WEAPON SELECT CLASSIC
        // the countdown stands under the map, and the names go on.
        Escape escape = _escape;
        bool mayName = PauseSeen(session) is null && carried.NamesBeside(escape);
        _answers?.Step(session, room, escape, mayName);
        // In a mod's style that asks for it her energy and what she carries bring their own glow, their pictures' and their
        // rectangles' (#5157); the map and what is at the top are drawn as they come.
        drawing.Glows = ofStyle.Glows;
        // The strip's figures and words are text nodes over its pictures; off it they are the drawing's own words, with an edge and a glow.
        StripPen pen = classic ? new OnStrip(this, content, drawing) : new OffStrip(this, content, drawing, styles);
        pen.Begin();
        for (int part = 0; part < parts.Length; part++)
            pen.Backdrop(parts[part].Picture, PartArea(part).Position);

        // Her energy's part of the strip and the map's are controls, where they lie on the display.
        (_energyControl.Position, _energyControl.Size) = (PartArea(0).Position, PartArea(0).Size);
        (_mapControl.Position, _mapControl.Size) = (PartArea(2).Position, PartArea(2).Size);

        // Her selectable things: each she has shows, and the one selected shows lit. In the other styles than CLASSIC
        // the weapon readout at the bottom right shows them instead, unless WEAPON is OFF, and her energy is drawn in its
        // figures.
        Schemes.Armament armed = _schemes.Armed(session);
        string selected = armed.Shown;
        _itemSounds.Sound(session, room, armed);
        carried.Icons(pen, selected);

        // The readouts start afresh when WEAPON or the style changes, so what changed while they were not shown is not
        // played over as they are shown. They step once an update, however often the HUD is shown in it.
        if ((style, weapon) != _readoutsFor)
            (_readoutsFor, _readout, _energyReadout, _readoutFrame) = ((style, weapon), new WeaponReadout(look.Data.Column), new EnergyReadout(), long.MinValue);
        bool steps = session.Clock.Updates != _readoutFrame;
        _readoutFrame = session.Clock.Updates;

        // Her energy: a tank for each hundred she can hold beyond the first, and what is left over as two digits; where it is
        // rolling to a new value, the tanks and the digits both of the value it has got to.
        int energy = inventory.Amount(Inventory.Energy);
        double energyShown = _answers?.Energy ?? energy;
        int tanks = Math.Min(inventory.Capacity(Inventory.Energy) / Tank.Energy, MostTanks);
        Rect2I itemsArea = carried.Energy(pen, left, PartArea(1), energy, energyShown, tanks, armed, steps);

        pen.End();

        // Under the map lies a cell that shows nothing, in every place of it; off the strip, the edges of the map the strip
        // draws, its top and its right, lie about them.
        drawing.Glows = false;
        Texture2D backing = content.LoadTexture(_minimapBacking);
        pen.MapBorder(right);

        for (int row = 0; row < MinimapCells.Y; row++)
        {
            for (int column = 0; column < MinimapCells.X; column++)
                drawing.Picture(backing, _minimapAt + right + new Vector2I(column * backing.GetWidth(), row * backing.GetHeight()));
        }

        _minimap.Show(session, room, MinimapNode, _minimapAt + right, Values.AreaFolder);

        // What a mod's style shows at the top of the display lies in its middle, where the weapon readout leaves the strip's
        // items' place free, and else under the map, which the cartridge's countdown settles under: the escape's countdown,
        // where the style says it stands there, and what the style has of its own.
        Vector2I top = carried.Top(display, right);
        bool countdownShows = escape.IsShown && _countdown?.Rests != true;
        Rect2I countdownArea = default;
        if (countdownShows)
            countdownArea = _timer.Show(session, content, escape, ofStyle.Countdown, top, carried.InReadout, right, ofStyle.CountdownBright(_answers), drawing, styles, LaidIn);
        else
            _timer.Hide();

        HudNaming? named = null;
        if (_answers is { } answers)
        {
            int energyEnd = carried.EnergyEnd(left, tanks, PartArea(0));
            var around = new HudNames.Around(
                -display.Margin.X, display.Size.X - display.Margin.X, right.Y, energyEnd, PartArea(2).Position.X,
                Strip: !carried.InReadout, Carries: _icons.Exists(icon => Carries((Samus)samus, icon)), countdownShows ? countdownArea.Position.X : null);
            HudNames.Showing? now = mayName ? answers.Names.Now(room, around, VisorOptics.Moves(session.Configuration)) : null;
            if (_name is { } name)
            {
                name.Visible = now is not null;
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
                ? new HudCountdown(countdownArea.Position.X, countdownArea.Position.Y, countdownArea.Size.X, countdownArea.Size.Y, _timer.ShownFor(session), escape.Remaining, _answers!.CountdownBright) : null;
            // She begins to die on an update of play, after which play is her death's; one cut short leaves her living.
            _diedAt = room.EnergySettled == EmptyEnergy.Dying ? session.UpdateNumber : IsHerDeath(session) ? _diedAt : null;
            _facts = FactsOf(session, room, ofMod!, [PartArea(0), itemsArea, PartArea(2)], new HudTop(top.X, top.Y, !carried.InReadout), countdown, named, carried.Marked(selected));
        }

        HudCanvasNode.Show(drawing);
        (_overlay ?? throw new InvalidOperationException("The HUD has not been presented.")).Refresh(session, ShowsControls);
        _whiteOut.Show(this, escape.Whitened);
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

    /// <summary>Whether what <paramref name="icon"/> stands for is carried, and can be selected: the scanner's gives way to the X-ray scope's.</summary>
    private static bool Carries(Samus samus, Icon icon) =>
        (samus.Inventory.Capacity(icon.Selects) > 0 || samus.Inventory.Owns(icon.Selects)) && samus.HandItems.ContainsKey(icon.Selects);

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
                .Select(thing => new HudWork(thing.DoneMessage, thing.WorkDone!.Value, Messages.StationMessages.HudTells(session, _hudStyles, thing.DoneMessage)))],
            room.Player.IsLowOnEnergy, session.Clock.Updates, room.Player.HurtAt, session.PauseIsAsked, Death: null, Pause: null, Stations: [], Raining: false, EnergySeen, Map: null, MovedSeen, named);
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

    /// <summary>The white laid over the screen once time has run out, over the HUD too.</summary>
    private readonly HudWhiteOut _whiteOut = new();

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

    /// <summary>How far each part of the HUD lies from its place as it moves with her, as the look of a mod's style is told of it, for it to draw.</summary>
    private HudMoved MovedSeen
    {
        get
        {
            (Vector2I energy, Vector2I middle, Vector2I map) = _answers!.Moved;
            return new HudMoved(new HudShift(energy.X, energy.Y), new HudShift(middle.X, middle.Y), new HudShift(map.X, map.Y));
        }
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
    internal override Engine.Scripting.ModValue FactsFor(Engine.Mods.ModThings mod) => Engine.Mods.ModRecords.ToGameHudFacts(Facts, mod);

    /// <summary>What it shows, as a look of the HUD sees it (#5311), as it last showed itself.</summary>
    /// <remarks>What goes on while the HUD is not brought up to date, as her death does, is as it is when asked, worked out only then.</remarks>
    internal HudFacts Facts => (_facts ?? throw new InvalidOperationException("The HUD has not shown itself with a look yet.")) with
    {
        Death = _diedAt is { } died ? new HudDeath(_session!.UpdateNumber - died, SuitBreaksFor(_session)) : null,
        Pause = PauseSeen(_session!),
        Stations = [.. _session!.Player.Room.Objects.OfType<Engine.World.Objects.Station>().Select(station => new HudStation(
            station.Kind, station.Kind == Engine.World.Objects.Station.Does.Refills ? station.Values.Refills : [],
            station.Position.X.Whole, station.Position.Y.Whole, station.Size.X, station.Size.Y))],
        Raining = _session.Player.Room.OnlyLooks.Any(static place => place.LookName == Engine.World.Effects.ParticleRain.Named && place.Seen is Engine.World.Effects.SeenRain { Falls: true }),
        Map = MapSeen(_session, _session.Player.Room),
        Carried = [.. _icons.Where(icon => Carries((Samus)_session.Player, icon)).Select(icon => icon.Selects)],
    };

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

    /// <summary>
    /// Shows <paramref name="style"/>: the strip's black with CLASSIC alone, and with a mod's the stage of its look, made for it,
    /// the pictures, the map and the countdown laid in its picture or taken out as it comes and goes.
    /// </summary>
    /// <param name="session">The game, whose assets having been laid again has the same style's stage made afresh.</param>
    /// <param name="room">The room play is in, whose looks the parts a look may draw are joined to and taken from.</param>
    /// <param name="style">The style chosen, by name.</param>
    /// <param name="ofStyle">What that style says of the showing: whether it lies on the strip, and whether it has a look to stage.</param>
    private void ShowStyle(GameSession session, Room room, string style, StyleShown ofStyle)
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
        if (!ofStyle.OnStrip)
        {
            HudStylesData styles = _styles ??= StylesOf(session.Content);
            _answers = new HudAnswers(new HudNames(styles.Names, session.Content));
            if (!ofStyle.HasLook)
            {
                _name = _answers.Names.MakeNode(new Color(styles.Edge));
                AddChild(_name);
            }
        }

        ScreenCover band = _band ?? throw new InvalidOperationException("The HUD has not been presented.");
        band.Visible = ofStyle.OnStrip;
        DrawOwnPicture(!ofStyle.OnStrip);
        if (!ofStyle.HasLook && _stage is null)
            return;
        Node?[] laid = [HudCanvasNode, MinimapNode, _timer.Words];
        HudStage? gone = _stage;
        _stage = null;
        if (_countdown is not null)
            room.LeaveDrawn(_countdown);
        if (_drawnTanks is not null)
            room.LeaveDrawn(_drawnTanks);
        if (_energyDrawn is not null)
            ((HudCanvas)laid[0]!).Rest(null);
        (_countdown, _drawnTanks, _energyDrawn, _diedAt, _map) = (null, null, null, null, null);
        if (ofStyle.HasLook)
        {
            _session = session;
            _stage = new HudStage(this, room, style);
            _countdown = new Countdown(this, _escape);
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
            if (LaidIn == this && child != _timer.Words)
                MoveChild(child, at++);
        }

        gone?.QueueFree();
    }

    /// <summary>The stages of the mods' looks of the screen (<see cref="LookOf.Screen"/>, #5930), shown with whatever style is; none while no mod gives one.</summary>
    private List<HudStage> _screenStages = [];

    /// <summary>Which laying of the assets the stages of the looks of the screen were made at; -1 before they first are.</summary>
    private int _screenStagesAt = -1;

    /// <summary>
    /// Shows the mods' looks of the screen over the HUD, whatever its style, as looks of <paramref name="room"/>: made again as the
    /// assets are laid again, and each the look of the room play has come into.
    /// </summary>
    /// <param name="session">The game, with the mods laid over its assets.</param>
    /// <param name="room">The room play is in.</param>
    private void ShowScreenLooks(GameSession session, Room room)
    {
        if (_screenStagesAt != session.Content.Layings)
        {
            foreach (HudStage gone in _screenStages)
                gone.QueueFree();
            _screenStages = [];
            _screenStagesAt = session.Content.Layings;
            foreach (string file in LookFile.In(session.Content).Where(file => session.Content.Data<LookData>(file).Of == LookOf.Screen))
            {
                var stage = new HudStage(this, room, file);
                _screenStages.Add(stage);
                AddChild(stage);
                stage.ShowUnder(Visible);
            }
        }

        foreach (HudStage stage in _screenStages)
            stage.GoTo(room);
    }

    /// <summary>What a look draws under the HUD is drawn in the picture the HUD is drawn in: its own, or none for the game's.</summary>
    /// <inheritdoc/>
    protected override void OnOwnPictureChanged(SubViewport? own) => _stage?.DrawUnderIn(own);

    /// <summary>Reads its values from its data file.</summary>
    /// <param name="content">The game's content its data file is read from, any mods laid over it.</param>
    private void LoadValues(ContentLibrary content)
    {
        HudValues values = content.Data<HudValues>(DataFile);
        _values = values;
        ContentLibrary.Made(DataFile, ReadValues);
    }
}
