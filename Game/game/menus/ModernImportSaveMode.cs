using Engine.Input;
using Engine.Ui;

namespace Game.Menus;

/// <summary>
/// IMPORT (<see cref="ImportSaveMode"/>) in the menus' modern look: the file's saved games as the game's own are, each
/// with its area on the map; and what it asks, or why the file is refused, as every question is, its answers side by side.
/// </summary>
public partial class ModernImportSaveMode : ImportSaveMode, IRowsLook
{
    /// <summary>The page; null until it is shown.</summary>
    private ModernScreen? _modern;

    /// <summary>The page for the game's saved game <paramref name="to"/>, from nought: of <paramref name="reading"/>, the file chosen, or with none.</summary>
    internal ModernImportSaveMode(int to, Reading? reading) : base(to, reading, answersSideBySide: true) { }

    private ModernScreen Modern => _modern ?? throw NotShown();

    /// <inheritdoc/>
    protected override CornerButtons Corner => Modern.Corner;

    /// <inheritdoc/>
    protected override CornerButtons.Button[] RefusedButtons => [new(Data.Controls.B, "menu_back"), new(Data.Controls.A, "mods_confirm")];

    /// <inheritdoc/>
    protected override bool RefusedAsks => true;

    /// <inheritdoc/>
    protected override string BackSound => Data.Sounds.MenuBack;

    /// <inheritdoc/>
    protected override void Lay()
    {
        _modern = new ModernScreen(this, Session, depth: 10);
        // Whatever comes of it, the choice of saved game is come back to on the one it was for.
        Session.Slot = To + 1;
    }

    /// <inheritdoc/>
    protected override bool? StepLook()
    {
        ModernScreen modern = Modern;
        modern.Step();
        return modern.Leaving ? modern.Gone : null;
    }

    /// <inheritdoc/>
    protected override void BeginLeaving() => Modern.Leave();

    /// <inheritdoc/>
    protected override void ShowPage()
    {
    }

    /// <inheritdoc/>
    protected override void ShowChoice()
    {
        if (Shown == Page.Choosing)
            return;
        SavedGame In(int slot) => SavedGame.Of(Session, Chosen.Offered[slot].Data, Chosen.File);
        ModernRow Offered(int slot) => new(In(slot).Named) { Save = In(slot).Card };
        Modern.Page.Show(Shown switch
        {
            Page.Pick => new ModernSheet(Session.Text.Get("menus_import_which"), [.. Chosen.Offered.Keys.Select(Offered)], Chosen.Offered.Keys.ToList().IndexOf(Row))
            {
                Cards = true, Notice = Chosen.PassedOver.Count > 0 ? ModernWords.Cased(Session.Text, Session.Text.Get("import_failed")) : "",
            },
            Page.Confirm => new ModernSheet(Session.Text.Get("menus_replace_ask"), MenuQuestion.Answers(Session.Text, "menus_replace"), Yes ? 0 : 1)
            {
                Asks = true, Notice = Session.Text.Get("menus_import_costs", ("from", In(Row).Named), ("to", SavedGame.In(Session, To + 1).Named)),
            },
            _ => new ModernSheet(Session.Text.Get(Chosen.Refused == Refusal.Empty ? "menus_import_nothing" : "menus_import_refused"), [new ModernRow(Session.Text.Get("menus_import_another")), new ModernRow(ModernWords.Cased(Session.Text, Session.Text.Get("menu_back")))], Yes ? 0 : 1)
            {
                Asks = true, Seen = ModernScene.Asking, Notice = ModernWords.Cased(Session.Text, RefusedWords()),
            },
        });
    }

    /// <inheritdoc/>
    private protected override IRowsLook RowsLook => this;

    /// <inheritdoc/>
    CornerButtons IRowsLook.Corner => Corner;

    /// <summary>The page's row the pointer stands on, where the cursor can be on it.</summary>
    /// <inheritdoc/>
    int? IRowsLook.RowAt(Pointer pointer) => Modern.Page.RowAt(pointer) is { } at && at < RowsShown.Length ? at : null;

    /// <inheritdoc/>
    void IRowsLook.Flash(int row) => Modern.Page.Flash(row);
}
