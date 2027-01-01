using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Data;
using Game.Menus;
using Godot;

namespace Game;

/// <summary>
/// The pause screen's page of the scan log: every creature the scanner reads, in a list, the one chosen shown beside it with what is known of
/// it, and, opened, its entry. One not scanned is a row with no name and a shape with nothing told. Left and right turn to the power-ups she has
/// found, listed the same way, and back. The page is there for a Samus who has the
/// scanner, and not while play is held to the cartridge's, which has none.
/// </summary>
/// <param name="session">The game played, whose progress says what is scanned.</param>
/// <param name="dress">What the page is drawn with: the pause screen's own pieces, as its settings page is.</param>
/// <param name="sound">Asks for one of the screen's sounds.</param>
internal sealed partial class PauseLog(GameSession session, OptionsDress dress, Action<Func<PauseSoundsData, string>> sound)
{
    /// <summary>The size of a tile of the pause screen's grid, and how tall a row of the list and a line of an entry are.</summary>
    private const int Cell = 8, LineStep = 10;

    /// <summary>How wide the list and the boxes beside the creature are, how far each stands in from the page's side, and how far down and how tall they all are.</summary>
    private const int ListWidth = 136, FactsWidth = 120, Inset = 4, Top = 54, Tall = 136;

    /// <summary>How many rows the list shows at once, and how many lines an entry's page has.</summary>
    private const int Rows = 13, Lines = 11;

    /// <summary>The narrowest page that has room for the boxes beside the creature, and for the creature beside its entry.</summary>
    private const int WideEnough = 400;

    /// <summary>A creature no larger than this either way is shown twice as large.</summary>
    private const int Small = 52;

    /// <summary>How many updates up or down is held before the list goes on by itself, and how many lie between two rows then.</summary>
    private const int HeldFor = 20, HeldEvery = 4;

    /// <summary>What stands for a name or a number not known.</summary>
    private const string Unknown = "-----";

    /// <summary>The weapons an entry tells of, with each one's picture: the item that gives it.</summary>
    private static readonly (string Weapon, string Picture)[] Weapons =
    [
        ("charged_beams", "charge_beam_primary"), ("ice_beam", "ice_beam_primary"), ("wave_beam", "wave_beam_primary"), ("spazer", "spazer_beam_primary"),
        ("plasma_beam", "plasma_beam_primary"), ("missile", "missile_tank_bright"), ("super_missile", "super_missile_tank_bright"), ("bomb", "bombs_primary"),
        ("power_bomb", "power_bomb_tank_bright"), ("speed_booster", "speed_booster_primary"), ("screw_attack", "screw_attack_primary"),
    ];

    /// <summary>The folder of the items' pictures those are taken from.</summary>
    private const string ItemPictures = "items/upper_crateria/";

    private readonly OptionsPieces _pieces = new(session, dress);

    /// <summary>The colour of what is not told, and of what is told of apart.</summary>
    private static readonly Color Shape = new("4a00a5"), Marked = new("ffb500"), Spent = new(0.2f, 0.2f, 0.24f);

    private ScannedCreaturesData Data => session.Content.Data<ScannedCreaturesData>(CreatureScan.DataFile);

    /// <summary>The entries in the order listed, by their names as the player reads them; read as the page is shown, as the language may change.</summary>
    private List<string> _entries = [];

    /// <summary>Whether the power-ups are listed, in place of the creatures.</summary>
    private bool _items;

    /// <summary>The entry chosen, by its name, which stays chosen from one showing of the page to the next; and the first of the list's rows that shows.</summary>
    private string _chosen = "";
    private int _first;

    /// <summary>The entry last chosen of the list that is not shown.</summary>
    private string _chosenOfOther = "";

    /// <summary>What is known of everything the list may have.</summary>
    private Dictionary<string, ScanEntryData> Listed => _items ? Data.Items : Data.Entries;

    /// <summary>Whether she has found any of the power-ups the log tells of.</summary>
    private bool HasItems => Data.Items.Values.Any(Has);

    /// <summary>The page of the entry that is open; null while the list shows.</summary>
    private int? _open;

    /// <summary>The words of an entry just opened as they decode from the Chozo's script, as an item's do on the visor's band; what shows them once they are read; and for how many updates they have. Null while none decode.</summary>
    private (ChozoScript Script, Control Words, int Updates)? _decoding;

    /// <summary>For how many updates up or down has been held.</summary>
    private int _held;

    /// <summary>What the page is drawn in, where it begins across and how wide it is.</summary>
    private Node2D? _page;
    private int _left, _wide;

    /// <summary>The list's rows as they show, for the pointer, each with its entry's place in the list.</summary>
    private readonly List<(Control Row, int At)> _rows = [];

    /// <summary>Whether the ring has the page.</summary>
    internal bool Any => session.Player.Inventory.Owns(Equipment.Scanner) && !Settings.CartridgePlay.Holds(session);

    /// <summary>Shows the page, its list with what was last chosen.</summary>
    /// <param name="page">What it is drawn in, emptied of the page shown before.</param>
    /// <param name="nameGap">The gap of the frame's name, which the page's own is written in.</param>
    /// <param name="within">The opening of the frame, as wide as it is shown.</param>
    /// <param name="backdrop">The colour behind the pages.</param>
    internal void Show(Node2D page, Rect2I nameGap, Rect2I within, Color backdrop)
    {
        page.AddChild(OptionsPieces.Rect("Cleared", nameGap, backdrop));
        string heading = session.Text.Get("scan_log");
        page.AddChild(OptionsMenuLook.Words(session.Content, "Heading", heading, OptionsMenuLook.Lettering.Small,
            (OptionsMenuLook.ScreenWidth - heading.Length * OptionsMenuLook.CellWidth) / 2, nameGap.Position.Y));
        (_left, _wide, _open) = (within.Position.X, within.Size.X, null);
        if (_items && !HasItems)
            TurnList();
        else
            ReadList();
        _page = new Node2D { Name = "Log" };
        page.AddChild(_page);
        Draw();
    }

    /// <summary>Moves through the list and opens an entry, or turns an entry's pages and closes it.</summary>
    /// <param name="input">What the player holds, presses and points at on this update.</param>
    internal void Step(GameInput input)
    {
        StepDecoding();
        int step = Direction(input);
        if (_open is { } open)
        {
            int turned = Math.Clamp(open + step, 0, Pages().Count - 1);
            if (input.AsksBack)
            {
                sound(sounds => sounds.Switch);
                (_open, _held) = (null, 0);
                Draw();
            }
            else if (turned != open)
            {
                sound(sounds => sounds.Move);
                _open = turned;
                Draw();
            }

            return;
        }

        if ((input.WasAsked(GameAction.MenuLeft) || input.WasAsked(GameAction.MenuRight) || TurnsList(input.Pointer)) && HasItems)
        {
            sound(sounds => sounds.Switch);
            TurnList();
            Draw();
            return;
        }

        int at = _entries.IndexOf(_chosen);
        (int? pointed, bool taken) = input.Pointer.Asks(RowAt(input.Pointer));
        int to = pointed ?? Math.Clamp(at + step, 0, _entries.Count - 1);
        if (to != at)
        {
            sound(sounds => sounds.Move);
            _chosen = _entries[to];
            Draw();
        }

        if ((!input.WasPressed(GameAction.Confirm) && !taken) || !IsKnown(_chosen))
            return;
        sound(sounds => sounds.Switch);
        (_open, _held) = (0, 0);
        Draw(decodes: true);
    }

    /// <summary>Reads on an entry that decodes; all of it at once with REDUCED MOTION.</summary>
    private void StepDecoding()
    {
        if (_decoding is not { } now)
            return;
        now.Script.Step(now.Updates + 1, VisorOptics.Moves(session.Configuration));
        now.Script.Show(true);
        now.Words.Visible = now.Script.IsRead;
        _decoding = now.Script.IsRead ? null : now with { Updates = now.Updates + 1 };
    }

    /// <summary>Lists the creatures, or the power-ups she has found, by their names; the one last chosen stays so.</summary>
    private void ReadList()
    {
        _entries = [.. Listed.Where(entry => !_items || Has(entry.Value)).Select(entry => entry.Key).OrderBy(NameOf, StringComparer.CurrentCultureIgnoreCase)];
        if (!_entries.Contains(_chosen))
            _chosen = _entries.Find(IsKnown) ?? _entries[0];
    }

    /// <summary>Turns from the one list to the other.</summary>
    private void TurnList()
    {
        (_items, _chosen, _chosenOfOther, _first, _held) = (!_items, _chosenOfOther, _chosen, 0, 0);
        ReadList();
    }

    /// <summary>Whether the pointer is pressed on the list's heading, which turns to the other.</summary>
    private bool TurnsList(Pointer pointer) => pointer.Pressed && _heading is { } heading && pointer.IsOver(heading, new Rect2(Vector2.Zero, heading.Size));

    /// <summary>The list's heading, for the pointer; null while there is but one list, or an entry is open.</summary>
    private Control? _heading;

    /// <summary>Whether she has found a power-up. Of what she begins with some of, she has once she can carry more.</summary>
    private bool Has(ScanEntryData item)
    {
        string had = item.HadWith ?? throw new Engine.Content.ContentException(CreatureScan.DataFile, "gives a power-up that does not say what she has with it (\"had_with\").");
        Inventory inventory = session.Player.Inventory;
        return inventory.Owns(had) || inventory.Capacity(had) > (had == Inventory.Energy ? session.Player.Values.StartingEnergy : 0);
    }

    /// <summary>Which way up and down ask to go on this update: -1 for up, 1 for down; one held goes on by itself after a while.</summary>
    private int Direction(GameInput input)
    {
        int asked = input.WasAsked(GameAction.MenuUp) ? -1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        int held = input.IsHeld(GameAction.MenuUp) ? -1 : input.IsHeld(GameAction.MenuDown) ? 1 : 0;
        _held = held == 0 || asked != 0 ? 0 : _held + 1;
        return asked != 0 ? asked : _held >= HeldFor && (_held - HeldFor) % HeldEvery == 0 ? held : 0;
    }

    /// <summary>The place in the list of the row the pointer is over; null for none.</summary>
    private int? RowAt(Pointer pointer)
    {
        foreach ((Control row, int at) in _rows)
        {
            if (pointer.IsOver(row, new Rect2(Vector2.Zero, row.Size)))
                return at;
        }

        return null;
    }

    private string NameOf(string entry) => session.Text.Get(Listed[entry].Name ?? CreatureScan.MessagePrefix + entry);

    /// <summary>Whether an entry is told of: a creature once it is scanned, and a power-up as it is listed.</summary>
    private bool IsKnown(string entry) => _items || session.Progress.Has(CreatureScan.FactOf(entry));

    /// <summary>Draws the page as it now stands.</summary>
    /// <param name="decodes">Whether an entry has just been opened, whose words are first in the Chozo's script.</param>
    private void Draw(bool decodes = false)
    {
        _decoding = null;
        Node2D page = _page ?? throw new InvalidOperationException("The scan log is not shown.");
        foreach (Node child in page.GetChildren())
        {
            page.RemoveChild(child);
            child.QueueFree();
        }

        _rows.Clear();
        _heading = null;
        bool roomy = _wide >= WideEnough;
        int left = _left + Inset, right = _left + _wide - Inset;
        if (_open is { } open)
        {
            int text = roomy ? left + ListWidth + 2 * Cell : left;
            if (roomy)
                DrawCreature(page, new Rect2I(left, Top, ListWidth + Cell, Tall), scanned: true, from: null);
            DrawEntry(page, new Rect2I(text, Top, right - text, Tall), open, named: !roomy, decodes);
            return;
        }

        int chosenY = DrawList(page, new Rect2I(left, Top, ListWidth, Tall));
        int facts = roomy ? right - FactsWidth : right;
        bool scanned = IsKnown(_chosen);
        DrawCreature(page, new Rect2I(left + ListWidth, Top, facts - left - ListWidth, Tall), scanned, from: roomy ? new Vector2I(left + ListWidth, chosenY) : null);
        if (roomy)
            DrawFacts(page, facts, scanned ? Listed[_chosen] : null);
    }

    /// <summary>A box with its heading in the gap of its top edge.</summary>
    private void DrawBox(Node2D page, Rect2I place, string heading)
    {
        page.AddChild(OptionsPieces.Rect("Ground", place.Grow(-2), Colors.Black));
        page.AddChild(new NinePatchRect
        {
            Name = "Box", Texture = _pieces.Picture(_pieces.Pictures.Box), Position = place.Position, Size = place.Size,
            PatchMarginLeft = Cell, PatchMarginTop = Cell, PatchMarginRight = Cell, PatchMarginBottom = Cell,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
        });
        int wide = OptionsPieces.WidthOf(_pieces.Headings, heading), x = place.Position.X + (place.Size.X - wide) / 2;
        page.AddChild(OptionsPieces.Rect("Gap", new Rect2I(x - 5, place.Position.Y, wide + 10, Cell), Colors.Black));
        page.AddChild(_pieces.Written("BoxHeading", heading, _pieces.Headings, _pieces.White, x, place.Position.Y));
    }

    /// <summary>Draws the list, the entry chosen within it, and says how far down that one's row is.</summary>
    private int DrawList(Node2D page, Rect2I place)
    {
        string heading = session.Text.Get(_items ? "scan_log_items" : "scan_log_creatures");
        DrawBox(page, place, heading);
        if (HasItems)
        {
            // An arrow at each side of the heading: there is another list.
            int wideHeading = OptionsPieces.WidthOf(_pieces.Headings, heading), headingAt = place.Position.X + (place.Size.X - wideHeading) / 2;
            _heading = OptionsPieces.Rect("Heading", new Rect2I(headingAt - 16, place.Position.Y - 3, wideHeading + 32, 14), Colors.Transparent);
            page.AddChild(OptionsPieces.Rect("HeadingGap", new Rect2I(headingAt - 14, place.Position.Y, wideHeading + 28, Cell), Colors.Black));
            page.AddChild(_pieces.Written("ListHeading", heading, _pieces.Headings, _pieces.White, headingAt, place.Position.Y));
            page.AddChild(_heading);
            DrawSideArrow(page, headingAt - 9, place.Position.Y + 4, right: false);
            DrawSideArrow(page, headingAt + wideHeading + 9, place.Position.Y + 4, right: true);
        }

        int at = _entries.IndexOf(_chosen);
        _first = Math.Clamp(Math.Clamp(_first, at - Rows + 1, at), 0, Math.Max(0, _entries.Count - Rows));
        int x = place.Position.X + Cell + 2, y = place.Position.Y + 20, wide = place.Size.X - 2 * (Cell + 2);
        for (int row = 0; row < Rows && _first + row < _entries.Count; row++)
        {
            string entry = _entries[_first + row];
            bool scanned = IsKnown(entry);
            OptionsLabelData label = scanned ? _pieces.Pictures.Label.Lit : _pieces.Pictures.Label.Dim;
            ColorRect field = OptionsPieces.Rect("Row", new Rect2I(x, y + row * Cell, wide, Cell), new Color(label.Field));
            page.AddChild(field);
            _rows.Add((field, _first + row));
            field.AddChild(new Sprite2D { Name = "Bullet", Texture = _pieces.Picture(label.Bullet), Centered = false, TextureFilter = CanvasItem.TextureFilterEnum.Nearest });
            field.AddChild(_pieces.Written("Name", OptionsPieces.Squeezed(_pieces.Rows, scanned ? NameOf(entry) : Unknown, wide - Cell - 2), _pieces.Rows, new Color(label.Letters), Cell + 1, 0));
        }

        int chosen = y + (at - _first) * Cell;
        DrawBrackets(page, new Rect2I(x - 2, chosen - 1, wide + 4, Cell + 2));
        int middle = place.Position.X + place.Size.X / 2;
        if (_first > 0)
            DrawArrow(page, middle, place.Position.Y + 10, down: false);
        if (_first + Rows < _entries.Count)
            DrawArrow(page, middle, place.End.Y - 10, down: true);
        return chosen + Cell / 2;
    }

    /// <summary>The line round the row chosen.</summary>
    private void DrawBrackets(Node2D page, Rect2I round)
    {
        foreach (Rect2I side in new[]
        {
            new Rect2I(round.Position, new Vector2I(round.Size.X, 1)), new Rect2I(round.Position.X, round.End.Y - 1, round.Size.X, 1),
            new Rect2I(round.Position, new Vector2I(1, round.Size.Y)), new Rect2I(round.End.X - 1, round.Position.Y, 1, round.Size.Y),
        })
            page.AddChild(OptionsPieces.Rect("Chosen", side, _pieces.White));
    }

    /// <summary>One of the map's arrows: there is more that way.</summary>
    private void DrawArrow(Node2D page, int middle, int y, bool down)
    {
        Texture2D arrow = _pieces.Picture("pause/map_arrow_7.png");
        page.AddChild(new Sprite2D
        {
            Name = "Arrow", Texture = arrow, Centered = false, FlipV = down, Position = new Vector2(middle - (int)arrow.GetWidth() / 2, y), TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
        });
    }

    /// <summary>One of the map's arrows laid on its side, its middle at a place.</summary>
    private void DrawSideArrow(Node2D page, int x, int y, bool right) => page.AddChild(new Sprite2D
    {
        Name = "SideArrow", Texture = _pieces.Picture("pause/map_arrow_7.png"), Position = new Vector2(x, y + 0.5f), RotationDegrees = right ? 90 : -90, TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
    });

    /// <summary>Draws the creature chosen in the middle of <paramref name="place"/>, within the marker's corners, its name beneath, and a line to it from its row.</summary>
    private void DrawCreature(Node2D page, Rect2I place, bool scanned, Vector2I? from)
    {
        ScanEntryData entry = Listed[_chosen];
        int times = Math.Max(entry.Width, entry.Height) <= Small ? 2 : 1;
        // One wider than there is room for is cut short at both its sides.
        var size = new Vector2I(Math.Min(entry.Width * times, place.Size.X - 2 * Cell), entry.Height * times);
        var middle = new Vector2I(place.Position.X + place.Size.X / 2, place.Position.Y + (place.Size.Y - 16) / 2);
        var shown = new Control { Name = "Creature", Position = middle - size / 2, Size = size, ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore };
        page.AddChild(shown);
        ColourSwap[]? shade = entry.ShadedBy is { } file && session.Content.Data<TorizoValues>(file).HealthColourings is [var full, ..]
            ? [.. full.Colours.Values.SelectMany(ColourChange.SwapsFrom)] : null;
        foreach (ScanPieceData piece in entry.Pieces)
        {
            var sprite = new Sprite2D
            {
                Name = "Piece", Texture = _pieces.Picture(piece.Picture), Centered = false, Scale = new Vector2(times, times),
                Position = new Vector2((piece.X ?? 0) * times - (entry.Width * times - size.X) / 2, (piece.Y ?? 0) * times), TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            };
            shown.AddChild(sprite);
            if (!scanned)
                sprite.Material = Silhouette();
            else if (shade is not null)
                new Recolouring(sprite).Recolour("shade", shade);
        }

        var about = new Rect2I(middle - size / 2, size).Grow(6);
        about = about.Intersection(new Rect2I(place.Position.X + 2, place.Position.Y, place.Size.X - 4, place.Size.Y - 14));
        page.AddChild(new LogMarks(about, from));
        string name = OptionsPieces.Squeezed(_pieces.Headings, scanned ? NameOf(_chosen) : Unknown, place.Size.X - Cell);
        int wide = OptionsPieces.WidthOf(_pieces.Headings, name), x = middle.X - wide / 2, y = place.End.Y - 10;
        page.AddChild(OptionsPieces.Rect("NameGround", new Rect2I(x - 3, y - 1, wide + 6, Cell + 2), Colors.Black));
        page.AddChild(_pieces.Written("CreatureName", name, _pieces.Headings, _pieces.White, x, y));
    }

    /// <summary>What shows a picture as its shape alone.</summary>
    private static ShaderMaterial Silhouette()
    {
        var material = new ShaderMaterial { Shader = GD.Load<Shader>("res://game/pause/silhouette.gdshader") };
        material.SetShaderParameter("shape", Shape);
        return material;
    }

    /// <summary>Draws the boxes of what is known: its health and what it does, and what each weapon does it; of <paramref name="entry"/>, or null for one not scanned.</summary>
    private void DrawFacts(Node2D page, int x, ScanEntryData? entry)
    {
        const int statusTall = 56, inset = 12;
        if (_items)
        {
            if (entry?.Figures is not { Count: > 0 } figures)
                return;
            DrawBox(page, new Rect2I(x, Top, FactsWidth, statusTall), session.Text.Get("scan_log_status"));
            int row = Top + 13;
            foreach ((string figure, string written) in figures)
            {
                Row(session.Text.Get($"scan_figure_{figure}"), written, row);
                row += 9;
            }

            return;
        }

        // Of one long dead there is nothing to tell: it neither harms nor is harmed.
        if (entry is { Health: null, Contact: null, Attacks: null, Takes: null })
            return;
        DrawBox(page, new Rect2I(x, Top, FactsWidth, statusTall), session.Text.Get("scan_log_status"));
        int y = Top + 13;
        Fact(session.Text.Get("scan_log_energy"), entry?.Health);
        Fact(session.Text.Get("scan_log_contact"), entry?.Contact);
        foreach ((string attack, int harm) in entry?.Attacks ?? [])
            Fact(session.Text.Get($"scan_attack_{attack}"), harm);

        int top = Top + statusTall + Cell;
        DrawBox(page, new Rect2I(x, top, FactsWidth, Tall - statusTall - Cell), session.Text.Get("scan_log_damage"));
        for (int index = 0; index < Weapons.Length; index++)
        {
            (string weapon, string picture) = Weapons[index];
            double takes = entry?.Takes?.GetValueOrDefault(weapon) ?? 0;
            var at = new Vector2I(x + 9 + index % 4 * 26, top + 10 + index / 4 * 18);
            page.AddChild(new Sprite2D
            {
                Name = weapon, Texture = _pieces.Picture($"{ItemPictures}{picture}.png"), Centered = false, Position = at,
                Modulate = takes > 0 ? Colors.White : Spent, TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            });
            if (takes is not (0 or 1))
                page.AddChild(_pieces.Written("Times", takes > 1 ? $"X{takes:0}" : $"/{1 / takes:0}", _pieces.Rows, Marked, at.X + 16, at.Y + 5));
        }

        void Fact(string words, int? number)
        {
            Row(words, number?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? Unknown, y);
            y += 9;
        }

        void Row(string words, string figures, int down)
        {
            int wide = OptionsPieces.WidthOf(_pieces.Rows, figures);
            page.AddChild(_pieces.Written("Fact", OptionsPieces.Squeezed(_pieces.Rows, words, FactsWidth - 2 * inset - wide - 4), _pieces.Rows, _pieces.White, x + inset, down));
            page.AddChild(_pieces.Written("Figures", figures, _pieces.Rows, _pieces.White, x + FactsWidth - inset - wide, down));
        }
    }

    /// <summary>How wide an entry's lines are.</summary>
    private int LineWidth => _wide - 2 * Inset - (_wide >= WideEnough ? ListWidth + 2 * Cell : 0) - 28;

    /// <summary>The chosen entry's text, a page of lines at a time; a page never begins with the space between two paragraphs.</summary>
    private List<List<string>> Pages()
    {
        var pages = new List<List<string>> { new() };
        foreach (string paragraph in session.Text.Get($"scan_text_{_chosen}").Split("\n\n"))
        {
            if (pages[^1].Count > 0 && pages[^1].Count < Lines)
                pages[^1].Add("");
            foreach (string line in OptionsPieces.Wrapped(_pieces.Rows, paragraph, LineWidth))
            {
                if (pages[^1].Count == Lines)
                    pages.Add([]);
                pages[^1].Add(line);
            }
        }

        return pages;
    }

    /// <summary>Draws the entry's page <paramref name="shown"/>, with the creature's name for its heading where the creature itself has no room beside it.</summary>
    /// <param name="page">What it is drawn in.</param>
    /// <param name="place">Where the box is.</param>
    /// <param name="shown">Which of its pages.</param>
    /// <param name="named">Whether the box is headed by the creature's name.</param>
    /// <param name="decodes">Whether its words are first in the Chozo's script.</param>
    private void DrawEntry(Node2D page, Rect2I place, int shown, bool named, bool decodes)
    {
        DrawBox(page, place, named ? NameOf(_chosen) : session.Text.Get("scan_log_entry"));
        List<List<string>> pages = Pages();
        int x = place.Position.X + 14, y = place.Position.Y + 13;
        if (decodes)
        {
            DrawDecoding(page, place, pages[shown], x, y);
        }
        else
        {
            foreach (string line in pages[shown])
            {
                page.AddChild(_pieces.Written("Line", line, _pieces.Rows, _pieces.White, x, y));
                y += LineStep;
            }
        }

        if (pages.Count == 1)
            return;
        string count = $"{shown + 1}/{pages.Count}";
        page.AddChild(_pieces.Written("Count", count, _pieces.Rows, Marked, place.End.X - 14 - OptionsPieces.WidthOf(_pieces.Rows, count), place.End.Y - 13));
        int middle = place.Position.X + place.Size.X / 2;
        if (shown > 0)
            DrawArrow(page, middle - 12, place.End.Y - 10, down: false);
        if (shown < pages.Count - 1)
            DrawArrow(page, middle + 12, place.End.Y - 10, down: true);
    }

    /// <summary>Lays an entry's lines, and over them the same in the Chozo's script, which decodes into them (<see cref="ChozoScript"/>) as an item's words do on the visor's band.</summary>
    private void DrawDecoding(Node2D page, Rect2I place, IReadOnlyList<string> lines, int x, int y)
    {
        VisorScriptData band = VisorBand.DataOf(session.Content).Script;
        var letters = new BandLetters(_pieces.RowsLetters, null, _pieces.RowsLetters.Advance(' '), 0);
        var words = new Control { Name = "Words", MouseFilter = Control.MouseFilterEnum.Ignore, Visible = false };
        page.AddChild(words);
        var laid = new List<LaidLine>();
        for (int row = 0; row < lines.Count; row++)
        {
            if (lines[row].Length == 0)
                continue;
            var pieces = new List<List<LaidPiece>>();
            List<Rect2I> places = letters.Lay(words, [[new BandPiece(lines[row].ToUpperInvariant())]], new Vector2I(x, y + row * LineStep + letters.InkTop), int.MaxValue, 0, _pieces.White, pieces);
            LaidLine.Keep(laid, Engine.Looks.MessagePart.Description, row, places, letters, pieces);
        }

        // No title is read first, so the wave begins at once.
        var script = new ChozoScript(session.Content, laid, new VisorScriptData { RestUpdates = band.RestUpdates, LagPerLine = band.LagPerLine, LagMost = band.LagMost, RimAcross = band.RimAcross, RimDown = band.RimDown });
        // A line is wider in the script than in letters: what of it reaches the box's edge is not shown.
        var inside = new Control
        {
            Name = "Script", Position = place.Position + new Vector2(Cell, 0), Size = place.Size - new Vector2(2 * Cell, 0), ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        script.Position = -inside.Position;
        inside.AddChild(script);
        page.AddChild(inside);
        script.Begin(int.MaxValue);
        script.Show(true);
        _decoding = (script, words, 0);
    }

    /// <summary>The corners about the creature, and the line to them from its row in the list, bent as those of the equipment page are.</summary>
    /// <param name="about">What the corners stand about.</param>
    /// <param name="from">Where the line begins; null for no line.</param>
    private sealed partial class LogMarks(Rect2I about, Vector2I? from) : Node2D
    {
        /// <summary>How long each arm of a corner is.</summary>
        private const int Arm = 8;

        /// <inheritdoc/>
        public LogMarks() : this(default, null) { }

        /// <inheritdoc/>
        public override void _Draw()
        {
            foreach ((bool right, bool low) in new[] { (false, false), (true, false), (false, true), (true, true) })
            {
                int x = right ? about.End.X - 1 : about.Position.X, y = low ? about.End.Y - 1 : about.Position.Y;
                DrawRect(new Rect2(right ? x - Arm + 1 : x, y, Arm, 1), Colors.White);
                DrawRect(new Rect2(x, low ? y - Arm + 1 : y, 1, Arm), Colors.White);
            }

            if (from is not { } start)
                return;
            int end = about.Position.X, middle = about.Position.Y + about.Size.Y / 2, at = start.Y;
            for (int x = start.X; x <= end; x++)
            {
                if (x >= start.X + 4 && at != middle)
                    at += Math.Sign(middle - at);
                DrawRect(new Rect2(x, at, 1, 1), Colors.White);
            }

            DrawRect(new Rect2(end - 1, at - 1, 3, 3), Colors.White);
        }
    }
}
