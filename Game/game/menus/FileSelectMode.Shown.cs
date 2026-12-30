using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Godot;
using Game.Loading;

namespace Game.Menus;

/// <content>
/// What each page shows: its pictures and words, the saved games' fields, the cursor and the arrow.
/// </content>
public partial class FileSelectMode
{
    /// <summary>Shows the first page, and stays.</summary>
    private GameMode? BackToMain()
    {
        ShowMain();
        return null;
    }

    /// <summary>Shows the first page, with every helmet looking away.</summary>
    private void ShowMain()
    {
        foreach (CinematicSprite helmet in _helmets)
            helmet.Play(Timelines().Get("helmet_away"));
        if (!AnySaved && (_row == CopyRow || _row == ClearRow))
            _row = ExitRow;
        Show(Asking.Main);
    }

    /// <summary>Shows the first page of copying or of clearing, pointing at the first saved game that holds something, and stays.</summary>
    /// <param name="asking">Which it begins: <see cref="Asking.CopyFrom"/> or <see cref="Asking.ClearWhich"/>.</param>
    /// <returns>Null always: the screen stays and fades back in.</returns>
    private GameMode? BeginData(Asking asking)
    {
        _dataRow = Enumerable.Range(0, SavedGames).Cast<int?>().FirstOrDefault(game => Session.Saves.Has(game!.Value + 1)) ?? DataExitRow;
        _from = 0;
        _yes = true;
        Show(asking);
        return null;
    }

    /// <summary>Shows the page of <paramref name="asking"/>: its picture, its heading, what each saved game holds, and the letters it names saved games with.</summary>
    /// <param name="asking">What is asked from now on, which chooses the page.</param>
    private void Show(Asking asking)
    {
        _asking = asking;
        FileSelectData data = ScreenData();
        bool main = asking is Asking.Main or Asking.HelmetTurns;
        (string page, string border) = asking switch
        {
            Asking.Main or Asking.HelmetTurns => (AnySaved ? "main_with_data" : "main_empty", "main"),
            Asking.CopyFrom => ("copy_source", "copy"),
            Asking.CopyTo => ("copy_destination", "copy"),
            Asking.CopyConfirm => ("copy_confirm", "copy"),
            Asking.CopyDone => ("copy_completed", "copy"),
            Asking.ClearWhich => ("clear_selection", "clear"),
            Asking.ClearConfirm => ("clear_confirm", "clear"),
            Asking.ClearDone => ("clear_completed", "clear"),
            _ => throw new InvalidOperationException($"The choice of saved game has no question {asking}."),
        };
        // A question names the saved games it asks about by their letters, written in its sentence's placeholders (#4834).
        var named = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["source"] = Session.Text.Get(data.SlotNames[_from]),
            ["destination"] = Session.Text.Get(data.SlotNames[_to]),
        };
        PlacedWords.Show(_page ?? throw NotShown(), data.Pages[page], Session.Content, Session.Text, named);
        PlacedPictureData heading = data.Borders[border];
        Sprite2D shown = _border ?? throw NotShown();
        shown.Texture = Session.Content.LoadTexture(heading.Picture);
        shown.Position = new Vector2(heading.X, heading.Y);

        Node2D fields = _fields ?? throw NotShown();
        foreach (Node old in fields.GetChildren())
        {
            fields.RemoveChild(old);
            old.QueueFree();
        }

        List<FileSlotData> slots = main ? data.MainSlots : data.DataSlots;
        for (int game = 0; game < SavedGames; game++)
            ShowSavedGame(fields, slots[game], game + 1);
        foreach (CinematicSprite helmet in _helmets)
            helmet.Visible = main;
        ActorVisual arrow = _arrow ?? throw NotShown();
        arrow.Visible = asking == Asking.CopyConfirm;
        if (arrow.Visible)
        {
            // Each copy asked has its own arrow, whose colours carry on from where the last one's stopped. Its pictures
            // point up, and it is flipped about its place for a copy to a saved game further down.
            string route = $"{_from + 1}_{_to + 1}";
            FrameTimeline timeline = Timelines().Get(data.Arrows[route]);
            _arrowColours = _arrowColours is { } kept ? TimelinePlayer.Resuming(timeline, kept.StepIndex, 0) : new TimelinePlayer(timeline);
            arrow.Position = Place("arrow_" + route).ToDisplay();
            arrow.Scale = new Vector2(1, _to > _from ? -1 : 1);
            StepArrow();
        }

        (_cursor ?? throw NotShown()).Visible = asking is not (Asking.CopyDone or Asking.ClearDone);
        PlaceCursor();
    }

    /// <summary>
    /// Lays over the page what the saved game numbered <paramref name="slot"/> holds: its energy, its tanks, its play time
    /// and whether it is on Hard, or that it holds nothing.
    /// </summary>
    /// <param name="fields">What the pictures and figures are added to.</param>
    /// <param name="layout">Where on the page this saved game's are laid.</param>
    /// <param name="slot">Which saved game is read, the first being 1.</param>
    private void ShowSavedGame(Node2D fields, FileSlotData layout, int slot)
    {
        FileSelectData data = ScreenData();
        PixelText Words(string name, string field, PixelPosition at)
        {
            PixelText words = PlacedWords.Of(data.FieldWords[field], at.ToDisplay(), Session.Content, Session.Text);
            words.Name = name;
            return words;
        }

        if (!Session.Saves.Has(slot))
        {
            fields.AddChild(Words($"NoData{slot}", "no_data", At(layout.NoData)));
            return;
        }

        SaveData save = Session.Saves.Read(slot);
        LetterFont lettering = Lettering();
        int glyph = data.GlyphWidth;
        void Written(string name, string written, PixelPosition at) =>
            fields.AddChild(new PixelText { Name = name, Font = lettering, Text = written, Position = at.ToDisplay() });
        void Digits(string name, int number, PixelPosition at)
        {
            Written($"{name}Tens{slot}", (number / 10).ToString(System.Globalization.CultureInfo.InvariantCulture), at);
            Written($"{name}Ones{slot}", (number % 10).ToString(System.Globalization.CultureInfo.InvariantCulture), at + PixelOffset.FromWhole(glyph, 0));
        }

        PixelPosition energyAt = At(layout.Energy);
        fields.AddChild(Words($"Energy{slot}", "energy", energyAt));
        int perTank = Data.Tank.Energy;
        int energy = save.Amounts.GetValueOrDefault(Data.Amounts.Energy);
        Digits("Energy", energy % perTank, At(layout.Health));

        // Tanks fill rows from the left: the first row under the word, each later row a tank above the last.
        int tanks = save.Capacities.GetValueOrDefault(Data.Amounts.Energy) / perTank;
        int size = data.TankSize, perRow = data.TanksPerRow;
        for (int tank = 0; tank < tanks; tank++)
        {
            int column = data.TankColumn + tank % perRow, row = data.TankRow - tank / perRow;
            fields.AddChild(Picture(
                $"Tank{slot}_{tank}", tank < energy / perTank ? data.TankFilled : data.TankEmpty, energyAt + PixelOffset.FromWhole(column * size, row * size)));
        }

        long minutes = save.PlayUpdates / 3600;
        int most = data.LargestTimePart, colon = data.ColonColumn;
        PixelPosition timeAt = At(layout.Time);
        Digits("Hours", (int)Math.Min(minutes / 60, most), timeAt);
        Written($"Colon{slot}", ":", timeAt + PixelOffset.FromWhole(colon * glyph, 0));
        Digits("Minutes", (int)(minutes % 60), timeAt + PixelOffset.FromWhole((colon + 1) * glyph, 0));

        // A game on Hard is marked so, a row below its time, in the menus' lettering (#3038).
        if (Game.Settings.HardModeRules.IsOn(save))
        {
            PixelText hard = HardMark(data, timeAt, Session.Content, Session.Text);
            hard.Name = $"Hard{slot}";
            fields.AddChild(hard);
        }
    }

    /// <summary>
    /// The mark of a saved game on Hard, a row below its time: it begins where the time does, and a word that would reach
    /// past the time's end ends there instead, so that a longer one than the English stays on the screen (#5395).
    /// </summary>
    /// <param name="data">The screen's data, which gives the word's place and lettering and how wide a time is.</param>
    /// <param name="timeAt">Where the saved game's time begins.</param>
    /// <param name="content">The library the lettering is read from, and how far below the time the mark stands (<see cref="FileSelectMarksData"/>).</param>
    /// <param name="text">The game's words, in the player's language.</param>
    internal static PixelText HardMark(FileSelectData data, PixelPosition timeAt, ContentLibrary content, GameText text)
    {
        PixelText mark = PlacedWords.Of(data.FieldWords["hard"], (timeAt + PixelOffset.FromWhole(0, content.Data<MenuRowsData>(OptionsPieces.DataFile).FileSelect.HardBelowTime)).ToDisplay(), content, text);
        // A time is its hours, as many digits as stand before the colon, the colon, and two digits of minutes.
        float timeEnd = timeAt.X.Whole + (data.ColonColumn + 3) * data.GlyphWidth;
        float past = mark.Position.X + mark.GetMinimumSize().X - timeEnd;
        if (past > 0)
            mark.Position -= new Vector2(past, 0);
        return mark;
    }

    /// <summary>What <see cref="Lettering"/> gives, kept once read; null until it is first wanted.</summary>
    private LetterFont? _lettering;

    /// <summary>The lettering a saved game's figures and the stop of its time are written in.</summary>
    private LetterFont Lettering() => _lettering ??= LetterFont.Read(Session.Content, ScreenData().Lettering);

    /// <summary>Puts the cursor beside the row it points at.</summary>
    private void PlaceCursor()
    {
        FileSelectData data = ScreenData();
        CinematicSprite cursor = _cursor ?? throw NotShown();
        cursor.Place = _asking switch
        {
            Asking.Main or Asking.HelmetTurns =>
                _row < SavedGames ? At(data.MainSlots[_row].Cursor)
                : _row == CopyRow ? Place("cursor_copy")
                : _row == ClearRow ? Place("cursor_clear")
                : _row == ImportRow ? Place("cursor_import")
                : Place("cursor_exit"),
            Asking.CopyConfirm or Asking.ClearConfirm => Place(_yes ? "cursor_yes" : "cursor_no"),
            _ => _dataRow < SavedGames ? At(data.DataSlots[_dataRow].Cursor) : Place("cursor_data_exit"),
        };
        cursor.ShowPlace();
    }

    /// <summary>Plays one update of the copy arrow's colours and shows it; the update it is shown on is its first.</summary>
    private void StepArrow()
    {
        TimelinePlayer colours = _arrowColours ?? throw NotShown();
        colours.Step();
        (_arrow ?? throw NotShown()).Show(colours.Shown);
    }

    /// <summary>A picture drawn from its corner at <paramref name="at"/>.</summary>
    /// <param name="name">What its node is called.</param>
    /// <param name="file">Where the picture lies in the assets tree.</param>
    /// <param name="at">Where its top left corner is, in the standard screen's pixels.</param>
    private Sprite2D Picture(string name, string file, PixelPosition at) => new()
    {
        Name = name,
        Centered = false,
        Texture = Session.Content.LoadTexture(file),
        TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
        Position = new Vector2(at.X.Whole, at.Y.Whole),
    };
}
