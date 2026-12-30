using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;
using static Game.Menus.ModernFit;

namespace Game.Menus;

/// <content>
/// What stands where the pointer does: the row, the tab, the link, a slider's level and a switch, and a finger's drag of the rows.
/// </content>
internal sealed partial class ModernPage
{
    /// <summary>The row the pointer stands on.</summary>
    public int? RowAt(Pointer pointer)
    {
        if (!IsVisibleInTree() || pointer.On(_view) is not { } at || !new Rect2(Vector2.Zero, _view.Size).HasPoint(at))
            return null;
        int found = _rowPlaces.FindIndex(place => place.HasPoint(at + new Vector2(0, _scroll.At)));
        return found >= 0 ? found : null;
    }

    /// <summary>The tab the pointer stands on.</summary>
    public int? TabAt(Pointer pointer)
    {
        if (!IsVisibleInTree() || _sheet is not { } sheet || pointer.On(this) is not { } at)
            return null;
        int found = _tabPlaces.FindIndex(place => place.HasPoint(at));
        return found < 0 ? null : sheet.From is not null ? sheet.Tab : found;
    }

    /// <summary>The menu along the top the pointer stands on, or what is at their far end, after the last.</summary>
    public int? LinkAt(Pointer pointer)
    {
        if (!IsVisibleInTree() || pointer.On(this) is not { } at)
            return null;
        int found = _linkPlaces.FindIndex(place => place.HasPoint(at));
        return found >= 0 ? found : null;
    }

    /// <summary>The row whose slider stands at <paramref name="pixel"/> of the display, and the level there.</summary>
    public (int Row, float Level)? LevelAt(Vector2I pixel)
    {
        if (RowOn(pixel) is not { } on || _sheet is not { } sheet || sheet.Rows[on.Row] is not { Mark: ModernMark.Slider, Held: false })
            return null;
        float start = _rowPlaces[on.Row].Size.X - Pad - Figure - 6 - SliderWidth;
        return on.At.X >= start - 7 && on.At.X <= start + SliderWidth + 4 ? (on.Row, Math.Clamp((on.At.X - start) / SliderWidth, 0, 1)) : null;
    }

    /// <summary>Which way a press at <paramref name="pixel"/> steps the choice there: back on its left mark, on elsewhere.</summary>
    public int? StepAt(Vector2I pixel)
    {
        if (RowOn(pixel) is not { } on || _sheet is not { } sheet || sheet.Rows[on.Row].Mark != ModernMark.Choice)
            return null;
        float right = _rowPlaces[on.Row].Size.X - Pad;
        float wide = Wide(_theme.Regular, sheet.Rows[on.Row].Value, RowSize);
        float split = right - 9 - wide / 2;
        return on.At.X < split && on.At.X > right - wide - 34 ? -1 : 1;
    }

    private (int Row, Vector2 At)? RowOn(Vector2I pixel)
    {
        if (!IsVisibleInTree())
            return null;
        Vector2 at = Pointer.OnItem(_view, pixel);
        if (!new Rect2(Vector2.Zero, _view.Size).HasPoint(at))
            return null;
        at.Y += _scroll.At;
        int found = _rowPlaces.FindIndex(place => place.HasPoint(at));
        return found >= 0 ? (found, at - _rowPlaces[found].Position) : null;
    }

    /// <summary>Scrolls the rows with a finger held on them; whether the update is the finger's alone.</summary>
    public bool Drags(IReadOnlyList<Touch> touches)
    {
        if (touches.Count == 0 || !IsVisibleInTree())
        {
            bool was = _scroll.Dragging;
            _scroll.LetGo();
            if (was)
                ShowScroll();
            return was;
        }

        Vector2 at = Pointer.OnItem(_view, touches[0].At);
        (bool taken, bool moved) = _scroll.Drag(at.Y, new Rect2(Vector2.Zero, _view.Size).HasPoint(at), MostScroll);
        if (moved)
            ShowScroll();
        return taken;
    }

    /// <summary>Whether <paramref name="pixel"/> of the display stands on the switch of the row there.</summary>
    public bool SwitchAt(Vector2I pixel) => RowOn(pixel) is { } on && _sheet is { } sheet && sheet.Rows[on.Row] is { Mark: ModernMark.Switch, Held: false }
        && on.At.X >= _rowPlaces[on.Row].Size.X - Pad - 26;

    /// <summary>Lights the tab or menu a mouse's pointer stands on.</summary>
    public void Hover(Pointer? pointer)
    {
        _scroll.Pointed = pointer is { Moved: true };
        int? tab = pointer is null ? null : TabAt(pointer), link = pointer is null ? null : LinkAt(pointer);
        if ((tab, link) == (_hoveredTab, _hoveredLink))
            return;
        (_hoveredTab, _hoveredLink) = (tab, link);
        _face.QueueRedraw();
        _links.QueueRedraw();
    }
}
