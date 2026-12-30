using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Data;
using Godot;

namespace Game.Menus;

/// <summary>
/// The screen play stops on at a failure of a mod (#4974), in the menus' modern look: a page of the menus'
/// (<see cref="ModernScreen"/>) with what can be done about it, and under that the mod and what is wrong with it. What it
/// does is <see cref="ModFailureWork"/>'s, as the cartridge-lettered one's is (<see cref="ModFailureMode"/>).
/// </summary>
/// <param name="failure">What went wrong, in which mod.</param>
public partial class ModernModFailureMode(ModFailure failure) : GameMode, IModFailureScreen, Settings.IShownUnfiltered
{
    /// <inheritdoc/>
    public ModFailure Failure => failure;

    /// <summary>The mod that failed may be the one the controls go by.</summary>
    public override bool IsOnGameControls => true;

    /// <summary>The page; null until it is shown.</summary>
    private ModernScreen? _modern;

    /// <summary>What the screen does; null until it is shown.</summary>
    private ModFailureWork? _work;

    /// <summary>What the page says of the update under its heading; null while nothing is.</summary>
    private string? _told;

    /// <summary>The row the page is on.</summary>
    private int _row;

    /// <summary>How the player works the page's rows.</summary>
    private readonly RowsAsk _rowsAsk = new();

    /// <summary>How far the update's download has come; hidden while there is none.</summary>
    private readonly ProgressBar _measure = new() { Name = "Measure", MinValue = 0, MaxValue = 1, Step = 0, ShowPercentage = false, Visible = false };

    /// <inheritdoc/>
    protected override void Enter()
    {
        _modern = new ModernScreen(this, Session, depth: 10);
        ModernPage.Dress(_measure);
        _modern.Layer.AddChild(_measure);
        _work = new ModFailureWork(Session, failure, GetTree());
        _work.Ask();
        Show();
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        ModernScreen modern = _modern ?? throw NotShown();
        ModFailureWork work = _work ?? throw NotShown();
        string on = work.Choices[_row];
        switch (work.Step())
        {
            // While the update is fetched the screen waits for it.
            case ModFailureWork.Turn.Waits:
                _measure.Value = work.Done;
                return this;
            case ModFailureWork.Turn.UpdateFailed:
                _measure.Visible = false;
                Say("mod_failure_not_updated");
                return this;
            case ModFailureWork.Turn.Updated:
                return work.LeaveUpdated();
            case ModFailureWork.Turn.AskingFailed:
                Say("mod_failure_unasked");
                break;
            case ModFailureWork.Turn.UpdateOffered:
                // The page stays on the row it was on, which UPDATE has moved down.
                _row = Array.IndexOf(work.Choices, on);
                Show();
                break;
        }

        modern.Step();
        CornerButtons corner = modern.Corner;
        corner.Show([new CornerButtons.Button(Controls.B, "menus_quit_to_title"), new CornerButtons.Button(Controls.A, "menus_select")]);
        modern.Page.Hover(input.Touches.Count == 0 ? input.Pointer : null);
        if (input.AsksBack || corner.Pressed(input, Controls.B))
            return work.Leave(ModFailureWork.Title);

        if (_rowsAsk.Step(modern, input, () => _row, work.Choices.Length, MoveTo) is RowsAsk.Asked.Nothing or RowsAsk.Asked.Moved)
            return this;
        if (work.Choices[_row] != ModFailureWork.Update)
            return work.Leave(work.Choices[_row]);
        work.BeginUpdate();
        (_measure.Visible, _measure.Value) = (true, 0);
        Say("mods_working");
        return this;
    }

    /// <summary>Moves the page to <paramref name="row"/>, with the menus' sound of a move.</summary>
    private void MoveTo(int row)
    {
        _row = row;
        Session.Sounds.Request(Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile).MoveSound, channel: "menu");
        Show();
    }

    /// <summary>Says the words <paramref name="name"/> names under the page's heading, in place of what was said.</summary>
    /// <param name="name">What the game's text has the words under, one short line of them.</param>
    private void Say(string name)
    {
        _told = ModernWords.Cased(Session.Text, Session.Text.Get(name));
        Show();
    }

    /// <summary>Shows the page as it now stands: what can be done about it, and under that the mod and what is wrong with it.</summary>
    private void Show()
    {
        ModernScreen modern = _modern ?? throw NotShown();
        ModFailureWork work = _work ?? throw NotShown();
        modern.Page.Show(new ModernSheet(Session.Text.Get("menus_mod_failed"),
            [.. work.Choices.Select(choice => new ModernRow(Session.Text.Get(choice switch { ModFailureWork.Update => "menus_update", ModFailureWork.Title => "menus_quit_to_title", _ => "menus_mod_page" }), ModernMark.Opens))], _row)
        {
            Notice = _told, Words = string.Join('\n', ModFailureMode.Wrong(Session.Text, failure, static words => words, "menus_mod_failed_line")), Seen = (int)MainMenuItem.Mods,
        });
        if (modern.Layer.IsInsideTree())
        {
            Rect2 display = ScreenLayer.WholeDisplayAround(modern.Page);
            (_measure.Position, _measure.Size) = (new Vector2(display.Position.X + 14, display.End.Y - 24), new Vector2(80, 2));
        }
    }

    /// <summary>The error of using the screen before it has been entered.</summary>
    private static InvalidOperationException NotShown() => new("The screen of a mod's failure has not been shown.");
}
