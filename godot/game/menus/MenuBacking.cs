using Godot;

namespace Game.Menus;

/// <summary>
/// What the menus' backdrop and background are drawn within: the whole display, or only what lies left of a line
/// across the standard screen (<see cref="LeftOf"/>), so that right of it what is beneath the menu shows, as the
/// Graphics page's picture of the game does (#4293). It draws nothing of its own.
/// </summary>
public partial class MenuBacking : Node2D
{
    /// <summary>Far enough beyond any display that a line there leaves the whole display in.</summary>
    private const float Far = 1 << 14;

    private int? _leftOf;

    /// <summary>The backing, clipping what is drawn in it to where it reaches.</summary>
    public MenuBacking() => ClipChildren = ClipChildrenMode.Only;

    /// <summary>The line across the standard screen left of which the backing reaches, or none for the whole display.</summary>
    public int? LeftOf
    {
        get => _leftOf;
        set
        {
            if (_leftOf == value)
                return;
            _leftOf = value;
            QueueRedraw();
        }
    }

    /// <inheritdoc/>
    public override void _Draw() => DrawRect(new Rect2(-Far, -Far, (_leftOf ?? Far) + Far, 2 * Far), Colors.White);
}
