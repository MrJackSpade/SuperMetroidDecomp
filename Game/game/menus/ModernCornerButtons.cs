using Engine.Core;
using Godot;

namespace Game.Menus;

/// <summary>
/// The corner's buttons (<see cref="CornerButtons"/>) in the menus' modern look: circled letters and its own lettering
/// (<see cref="ModernCorner"/>), standing further apart, so a tap takes one from further round it.
/// </summary>
public partial class ModernCornerButtons : CornerButtons
{
    /// <summary>The look they are drawn in.</summary>
    private readonly ModernTheme _theme;

    /// <summary>The corner of <paramref name="session"/>'s menus in <paramref name="theme"/>; see <see cref="CornerButtons(GameSession, bool)"/> for <paramref name="goesBack"/>.</summary>
    internal ModernCornerButtons(GameSession session, ModernTheme theme, bool goesBack = false) : base(session, goesBack) => _theme = theme;

    /// <inheritdoc/>
    private protected override int TapReach => 2 * Reach;

    /// <inheritdoc/>
    private protected override void Lay(Rect2 display, TitleMark mark, IReadOnlyList<Button> buttons, Notice? notice) =>
        AddChild(new ModernCorner(_session, _theme, display, mark, buttons, notice, _areas, _marks));
}
