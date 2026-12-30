using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The game over screen of the menus' modern look: the larva and its egg are the cartridge's, and its words and answers a
/// page of the menus' (<see cref="ModernPage"/>) under them, the answers side by side as every question's are. Everything
/// keeps the time the cartridge's screen takes (<see cref="GameOverMode"/>).
/// </summary>
public partial class ModernGameOverMode : GameOverMode, Settings.IShownUnfiltered
{
    private ModernPage? _modern;

    private ModernPage Modern => _modern ?? throw new InvalidOperationException("The game over screen has not been shown.");

    /// <inheritdoc/>
    protected override void OnLaid(ScreenLayer layer)
    {
        ArgumentNullException.ThrowIfNull(layer);
        HideWords();
        _modern = new ModernPage(Session, ModernTheme.Of(Session.Content));
        layer.AddChild(_modern);
        OnChosen();
    }

    /// <inheritdoc/>
    protected override void StepSprites()
    {
        base.StepSprites();
        PlaceUnderLarva();
        Modern.Step();
    }

    /// <inheritdoc/>
    protected override int? AnswerAt(Pointer pointer) => Modern.RowAt(pointer);

    /// <inheritdoc/>
    protected override void Flash(int answer) => Modern.Flash(answer);

    /// <summary>Left and right go to the answer on that side, beside what the cartridge's screen takes.</summary>
    /// <inheritdoc/>
    protected override bool? AnswerAsked(GameInput input) => MenuQuestion.Turned(input) ?? base.AnswerAsked(input);

    /// <summary>Shows the page with the cursor on the answer chosen, saying under its heading what the cartridge's page does.</summary>
    protected override void OnChosen()
    {
        PlaceUnderLarva();
        PlacedWordsData? beneath = Data().Page.Words.OrderBy(static words => words.Y).ElementAtOrDefault(1);
        Modern.Show(new ModernSheet(Session.Text.Get("menus_game_over"), [new ModernRow(Session.Text.Get("menus_continue")), new ModernRow(Session.Text.Get("menus_quit_to_title"))], IsOnYes ? 0 : 1)
        {
            Asks = true, Notice = beneath is null ? null : ModernWords.Cased(Session.Text, Session.Text.Get(beneath.Words)),
        });
    }

    /// <summary>Keeps the page's middle under the larva, whatever the display's shape.</summary>
    private void PlaceUnderLarva()
    {
        ModernPage modern = Modern;
        if (!modern.IsInsideTree())
            return;
        Rect2 display = ScreenLayer.WholeDisplayAround(modern);
        float down = Place("baby").Y.Whole;
        modern.Within = display with { Position = new Vector2(display.Position.X, down), Size = new Vector2(display.Size.X, display.End.Y - down) };
    }
}
