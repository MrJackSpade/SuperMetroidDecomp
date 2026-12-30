using Engine.Core;
using Engine.Input;
using Game.Data;
using Godot;

namespace Game.Menus;

/// <summary>
/// The title at rest with the menus drawn in a modern look (<see cref="TitleRestLook"/>): it says which button goes on and
/// no more, the menus having the rest, and its prompt breathes where the cartridge-styled one blinks. Going back from it asks
/// whether to quit, on a screen of the menus' own over the title.
/// </summary>
public partial class ModernTitleRestLook : TitleRestLook
{
    /// <summary>The title, over which the question is asked.</summary>
    private readonly Node _owner;

    /// <summary>Whether to quit, asked over the title, and the screen it is asked on until that has gone.</summary>
    private ModernScreen? _quitScreen;
    private MenuQuestion? _quitting;

    /// <summary>The look, hidden until it is shown. The menus' planet is begun with it, so that it is there as the first of them opens.</summary>
    /// <param name="owner">The title.</param>
    /// <param name="session">The game.</param>
    /// <param name="data">The options' data, already read.</param>
    internal ModernTitleRestLook(Node owner, GameSession session, OptionsMenuData data) : base(session, data)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        ZebesMap.Begin();
    }

    /// <inheritdoc/>
    public override bool OffersCorner => false;

    /// <inheritdoc/>
    public override bool AsksOver => _quitScreen is not null;

    /// <summary>Going back from the title asks whether to quit.</summary>
    /// <inheritdoc/>
    public override bool StepOver(GameInput input)
    {
        if (_quitScreen is not { } screen)
        {
            if (!input.AsksBack)
                return false;
            Sound(_data.SelectSound);
            _quitScreen = new ModernScreen(_owner, _session, depth: 10);
            _quitting = new MenuQuestion(_quitScreen, _session.Text, "menus_quit_ask", () => Sound(_data.MoveSound), () => Sound(_data.SelectSound), () => Sound(Sounds.MenuBack));
            // Its scene is the question's from the first it is seen.
            _quitScreen.Step();
            return true;
        }

        screen.Step();
        if (_quitting?.Step(input) is { } yes)
        {
            _quitting = null;
            if (yes)
                GetTree().Quit();
            else
                screen.Leave(sceneToo: true);
        }

        if (screen.Gone)
        {
            _quitScreen = null;
            screen.Layer.QueueFree();
        }

        return true;
    }

    private void Sound(string sound) => _session.Sounds.Request(sound, channel: "menu");

    /// <summary>The prompt breathes.</summary>
    /// <inheritdoc/>
    private protected override void FadeAtRest()
    {
        int since = _age - _rest.PromptWait - _rest.PromptFadeIn;
        _copyright.Modulate = new Color(1, 1, 1, CornerAlpha(_rest, _age));
        _prompt.Modulate = new Color(1, 1, 1, since < 0 ? CornerAlpha(_rest, _age) : 0.8f + 0.2f * Mathf.Cos(since * Mathf.Tau / 180));
    }

    /// <inheritdoc/>
    private protected override void LayLook(TitleMark mark, string? update)
    {
        Control press = ModernCorner.Prompt(_session, ModernTheme.Of(_session.Content), mark);
        press.Position = new Vector2(OptionsMenuLook.ScreenWidth / 2f, _rest.PressY);
        _prompt.AddChild(press);
        Control copyright = ModernCorner.Copyright(_session, ModernTheme.Of(_session.Content));
        copyright.Position = new Vector2(OptionsMenuLook.ScreenWidth / 2f, _display.End.Y - _rest.CopyrightUp);
        _copyright.AddChild(copyright);
    }
}
