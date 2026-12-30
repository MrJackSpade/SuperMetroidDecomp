using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// IMPORT (<see cref="ImportSaveMode"/>) in the choice of saved game's own look (<see cref="SavedGameRows"/>), over its
/// planet: IMPORT INTO and the saved game, the file's three saved games as rows, SAVE 1 to SAVE 3, each with its energy
/// and time or NO DATA, the cursor only on those it holds, and under a rule which file they are in; REPLACE asks with the
/// saved game replaced over the one replacing it; a refused file's words stand alone on the page.
/// </summary>
public partial class PlainImportSaveMode : ImportSaveMode, IRowsLook
{
    /// <summary>Where the words of a refused file stand: down between the heading's rule and the corner, and how much of the screen's width they leave at its sides.</summary>
    private const int RefusedTop = 36, RefusedFoot = OptionsMenuLook.ScreenHeight - CornerButtons.Inset - 8, RefusedMargin = 16;

    /// <summary>How far apart lines of words in the rows' lettering stand.</summary>
    private const int LineStep = 9;

    /// <summary>How far below the rule under the rows the line under it stands.</summary>
    private const int UnderBelowRule = 4;

    private readonly List<CinematicSprite> _helmets = [];
    private readonly List<(int Row, CanvasItem Letters)> _named = [];
    private SavedGameRows? _rows;
    private Node2D? _fields;
    private CinematicSprite? _cursor;
    private CornerButtons? _corner;
    private ScreenFade? _fade;

    /// <summary>The page for the game's saved game <paramref name="to"/>, from nought: of <paramref name="reading"/>, the file chosen, or with none.</summary>
    internal PlainImportSaveMode(int to, Reading? reading) : base(to, reading, answersSideBySide: false) { }

    /// <inheritdoc/>
    protected override CornerButtons Corner => _corner ?? throw NotShown();

    /// <inheritdoc/>
    protected override CornerButtons.Button[] RefusedButtons => [new(Data.Controls.B, "menu_back"), new(Data.Controls.A, "import_other_file")];

    /// <inheritdoc/>
    protected override bool RefusedAsks => false;

    /// <inheritdoc/>
    protected override string BackSound => Screen().MoveSound;

    /// <summary>How many updates a fade lasts: the choice of saved game's levels of brightness, each so many updates.</summary>
    private int FadeLength => Screen().FadeLevels * Screen().FadeUpdatesPerLevel;

    /// <inheritdoc/>
    protected override void Lay()
    {
        FileSelectData data = Screen();
        TimelineSet timelines = ContentLibrary.Made(DataFile, () => TimelineSet.From(DataFile, data.Timelines));
        _rows = new SavedGameRows(Session, data, new OptionsPieces(Session, PauseScreen.OptionsDressOf(Session.Content)));
        var layer = new ScreenLayer { Name = "Screen" };
        AddChild(layer);
        layer.AddChild(new ScreenCover { Name = "Backdrop", Color = new Color(data.Backdrop) });
        layer.AddChild(StarsBackdrop.Of(Session.Content, data.Background, data.BackgroundStarsWidth));
        _fields = new Node2D { Name = "Fields" };
        layer.AddChild(_fields);
        for (int helmet = 0; helmet < CartridgeSlots; helmet++)
        {
            CinematicSprite shown = CinematicSprite.Of(Session.Content, timelines.Get("helmet_away"), PixelPosition.Origin);
            shown.Name = $"Helmet{helmet + 1}";
            _helmets.Add(shown);
            layer.AddChild(shown);
        }

        _cursor = CinematicSprite.Of(Session.Content, timelines.Get("cursor"), PixelPosition.Origin);
        _cursor.Name = "Cursor";
        layer.AddChild(_cursor);
        _corner = new CornerButtons(Session, goesBack: true);
        layer.AddChild(_corner);
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = data.FadeLevels };
        AddChild(_fade);
        _fade.FadeIn(FadeLength);
    }

    /// <inheritdoc/>
    protected override bool? StepLook()
    {
        (_cursor ?? throw NotShown()).Step();
        foreach (CinematicSprite helmet in _helmets)
            helmet.Step();
        ScreenFade fade = _fade ?? throw NotShown();
        if (fade.IsDone)
            return null;
        fade.Step();
        return fade.IsDone;
    }

    /// <inheritdoc/>
    protected override void BeginLeaving() => (_fade ?? throw NotShown()).FadeOut(FadeLength);

    /// <summary>Its heading centred over a short lilac rule, and its rows, question or words.</summary>
    /// <inheritdoc/>
    protected override void ShowPage()
    {
        Node2D fields = _fields ?? throw NotShown();
        foreach (Node old in fields.GetChildren())
        {
            fields.RemoveChild(old);
            old.QueueFree();
        }

        _named.Clear();
        foreach (CinematicSprite helmet in _helmets)
            helmet.Visible = false;
        SavedGameRows rows = _rows ?? throw NotShown();
        string heading = Shown switch
        {
            Page.Choosing or Page.Pick => Session.Text.Get("import_into", ("slot", SlotName(To))),
            Page.Confirm => Session.Text.Get("import_confirm", ("slot", SlotName(To))),
            _ => Session.Text.Get("import_heading"),
        };
        rows.Pieces.AddPageHeading(fields, heading);
        switch (Shown)
        {
            case Page.Choosing:
                break;
            case Page.Pick:
                for (int row = 0; row < CartridgeSlots; row++)
                {
                    (_, CanvasItem name) = rows.Lay(fields, $"Row{row + 1}", SaveName(row), Chosen.Offered.GetValueOrDefault(row)?.Data, _helmets[row], rows.RowY(row));
                    _named.Add((row, name));
                }

                rows.Rule(fields, "Rule", rows.UnderY - rows.RuleGap);
                // A long file's name takes the line on to another.
                // A saved game passed over is told of under it.
                List<string> under = [.. OptionsPieces.Wrapped(rows.Pieces.Rows, Session.Text.Get("import_choose_one", ("file", Chosen.File.ToUpperInvariant())),
                    rows.NameWidth + rows.RowRest)];
                if (Chosen.PassedOver.Count > 0)
                    under.AddRange(OptionsPieces.Wrapped(rows.Pieces.Rows, Session.Text.Get("import_failed"), rows.NameWidth + rows.RowRest));
                for (int line = 0; line < under.Count; line++)
                    rows.Said(fields, $"Said{line}", under[line], rows.UnderY + UnderBelowRule + line * LineStep);
                break;
            case Page.Confirm:
            {
                rows.Lay(fields, "Replaced", Session.Text.Get(SavedGameRows.NameWords[To]), Session.Saves.Has(To + 1) ? Session.Saves.Read(To + 1) : null,
                    _helmets[0], rows.RowsY);
                rows.Said(fields, "Said", Session.Text.Get("file_replaced_with"), rows.RowsY + rows.SaidBelow);
                rows.Lay(fields, "Incoming", SaveName(Row), Chosen.Offered[Row].Data, _helmets[1], rows.RowsY + rows.IncomingBelow);
                CanvasItem[] answers = rows.Answers(fields, incoming: true);
                for (int answer = 0; answer < answers.Length; answer++)
                    _named.Add((answer, answers[answer]));
                break;
            }

            default:
                ShowRefused(fields);
                break;
        }

        (_cursor ?? throw NotShown()).Visible = Shown is Page.Pick or Page.Confirm;
    }

    /// <summary>Writes why the file is refused, centred, in lines as wide as the screen leaves, midway between the heading and the corner.</summary>
    private void ShowRefused(Node2D fields)
    {
        OptionsPieces pieces = (_rows ?? throw NotShown()).Pieces;
        string words = RefusedWords();
        IReadOnlyList<string> lines = OptionsPieces.Wrapped(pieces.Rows, words, OptionsMenuLook.ScreenWidth - 2 * RefusedMargin);
        int y = (RefusedTop + RefusedFoot) / 2 - lines.Count * LineStep / 2;
        for (int at = 0; at < lines.Count; at++)
        {
            int x = (OptionsMenuLook.ScreenWidth - OptionsPieces.WidthOf(pieces.Rows, lines[at])) / 2;
            SavedGameRows.Outlined(fields, $"Refused{at}", pieces.Written($"Refused{at}", lines[at], pieces.Rows, pieces.White, x, y + at * LineStep));
        }
    }

    /// <summary>Puts the cursor beside the row or answer chosen, its name lit.</summary>
    /// <inheritdoc/>
    protected override void ShowChoice()
    {
        int chosen = Shown == Page.Confirm ? (Yes ? 0 : 1) : Row;
        CinematicSprite cursor = _cursor ?? throw NotShown();
        SavedGameRows rows = _rows ?? throw NotShown();
        cursor.Place = rows.CursorAt(Shown == Page.Confirm ? rows.AnswerY(chosen, incoming: true) : rows.RowY(chosen));
        cursor.ShowPlace();
        Color lit = rows.Pieces.Lit;
        foreach ((int row, CanvasItem letters) in _named)
            letters.Modulate = row == chosen ? lit : Colors.White;
    }

    /// <inheritdoc/>
    private protected override IRowsLook RowsLook => this;

    /// <inheritdoc/>
    CornerButtons IRowsLook.Corner => Corner;

    /// <summary>The pointer is over the row whose top it stands under: the file's saved games', or the two answers'.</summary>
    /// <inheritdoc/>
    int? IRowsLook.RowAt(Pointer pointer)
    {
        if (CursorRows.At(pointer.Beside(_cursor ?? throw NotShown()), RowsDown(), OptionsMenuLook.ScreenWidth) is not { } over)
            return null;
        int at = Array.IndexOf(RowsShown, over);
        return at < 0 ? null : at;
    }

    /// <inheritdoc/>
    void IRowsLook.Flash(int row) => CursorRows.Flash((_cursor ?? throw NotShown()).GetParent(), RowsDown(), RowsShown[row], OptionsMenuLook.ScreenWidth);

    /// <summary>How far down the page the cursor stands beside each row laid: the file's three saved games, or the two answers.</summary>
    private int[] RowsDown()
    {
        SavedGameRows laid = _rows ?? throw NotShown();
        int[] tops = Shown == Page.Confirm ? [laid.AnswerY(0, incoming: true), laid.AnswerY(1, incoming: true)]
            : [.. Enumerable.Range(0, CartridgeSlots).Select(row => laid.RowY(row))];
        return [.. tops.Select(top => top + laid.CursorDown)];
    }

    /// <summary>The name of the file's saved game <paramref name="slot"/>, from nought: SAVE and its number.</summary>
    private string SaveName(int slot) => Session.Text.Get("import_save", ("slot", $"{slot + 1}"));

    /// <summary>The letter the game's saved game <paramref name="slot"/> (from nought) is named by.</summary>
    private string SlotName(int slot) => Session.Text.Get(Screen().SlotNames[slot]);
}
