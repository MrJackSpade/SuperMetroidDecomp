using Engine.Shared;
using Godot;

namespace Game.Menus;

/// <summary>
/// The rows of a page of the Godot game's own menus, top to bottom, in the cartridge's white lettering
/// (<see cref="OptionsMenuLook"/>): a page's main entries large, as the file select's SAMUS DATA, and an entry's sub-items
/// small under it, a character in, as its DATA CLEAR; each with what it is set to beside it, where the page has a column
/// for that. The rows stand a slot apart, as many as fit on the screen at once; a page with more shows the stretch of them
/// that holds the row chosen, moved on only as far as that takes. It holds no settings and acts on nothing.
/// </summary>
public partial class MenuRows : Control
{
    /// <summary>One row: its name, and whether it is a sub-item of the row above it.</summary>
    public readonly record struct Row(string Name, bool Sub = false);

    /// <summary>Where a page's first row's slot stands down, how far apart the slots stand, and the line a page's slots stay above.</summary>
    private const int PageFirstRowY = 40, RowStep = 20, PageBottom = 216;

    /// <summary>How tall a slot is: a large character's height, a small one standing in its middle.</summary>
    private const int SlotHeight = 16;

    /// <summary>How far left of a row's name the cursor stands, as the cartridge's options have it beside their rows.</summary>
    private const int CursorLeft = 8;

    /// <summary>How a greyed row's lettering is shown: at half its brightness.</summary>
    private static readonly Color GreyedOut = new(0.5f, 0.5f, 0.5f);

    private readonly Row[] _rows;
    private readonly int _nameX;
    private readonly Label[] _names;
    private readonly Label?[] _values;
    private readonly int? _valueX;
    private readonly int _firstRowY;
    private readonly int _bottom;

    /// <summary>The first row shown.</summary>
    private int _top;

    /// <summary>
    /// The rows, their names standing across at <paramref name="nameX"/> (a sub-item's a character further), and what each
    /// is set to at <paramref name="valueX"/>, or nothing where the page has no settings; the first row shown, its slot at
    /// <paramref name="firstRowY"/> down, under a page's heading unless another is given; the slots shown all above the
    /// line <paramref name="bottom"/>, the page's foot unless something stands below them.
    /// </summary>
    public MenuRows(IReadOnlyList<Row> rows, int nameX, int? valueX, int firstRowY = PageFirstRowY, int bottom = PageBottom)
    {
        ArgumentNullException.ThrowIfNull(rows);
        _rows = [.. rows];
        _nameX = nameX;
        _valueX = valueX;
        _firstRowY = firstRowY;
        _bottom = bottom;
        Name = "Rows";
        MouseFilter = MouseFilterEnum.Ignore;
        _names = new Label[_rows.Length];
        _values = new Label?[_rows.Length];
        for (int index = 0; index < _rows.Length; index++)
        {
            OptionsMenuLook.Lettering lettering = LetteringOf(index);
            _names[index] = OptionsMenuLook.Words($"Name{index + 1}", _rows[index].Name, lettering, NameXOf(index), 0);
            AddChild(_names[index]);
            if (valueX is { } x)
            {
                _values[index] = OptionsMenuLook.Words($"Value{index + 1}", "", OptionsMenuLook.Lettering.Large, x, 0);
                AddChild(_values[index]);
            }
        }

        Lay();
    }

    /// <summary>How many rows stand on the screen at once.</summary>
    private int Fitting => (_bottom - SlotHeight - _firstRowY) / RowStep + 1;

    /// <summary>Shows what row <paramref name="row"/> is set to.</summary>
    public void Show(int row, string value) =>
        OptionsMenuLook.Rewrite(_values[row] ?? throw new InvalidOperationException("These rows have no settings to show."), value);

    /// <summary>Shows row <paramref name="row"/> greyed out, its name and what it is set to, or not.</summary>
    public void Grey(int row, bool greyed)
    {
        Color shown = greyed ? GreyedOut : Colors.White;
        _names[row].Modulate = shown;
        if (_values[row] is { } value)
            value.Modulate = shown;
    }

    /// <summary>
    /// Brings row <paramref name="row"/> onto the screen, moving the rows shown no further than that takes, and says where
    /// the cursor stands beside it: in the middle of its slot, a character left of its name.
    /// </summary>
    public PixelPosition Choose(int row)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, _rows.Length);
        _top = Math.Clamp(_top, row - Fitting + 1, row);
        Lay();
        return PixelPosition.FromWhole(NameXOf(row) - CursorLeft, SlotY(row) + SlotHeight / 2);
    }

    /// <summary>Stands each row shown in its slot, and hides the others.</summary>
    private void Lay()
    {
        for (int index = 0; index < _rows.Length; index++)
        {
            bool shown = index >= _top && index < _top + Fitting;
            Stand(_names[index], LetteringOf(index), NameXOf(index), index, shown);
            if (_values[index] is { } value)
                Stand(value, OptionsMenuLook.Lettering.Large, _valueX ?? throw new InvalidOperationException("A row has a setting and the page no column for it."), index, shown);
        }
    }

    /// <summary>Stands words in <paramref name="lettering"/> in row <paramref name="row"/>'s slot, in its middle, at <paramref name="x"/>.</summary>
    private void Stand(Label label, OptionsMenuLook.Lettering lettering, int x, int row, bool shown)
    {
        label.Visible = shown;
        label.Position = OptionsMenuLook.PlaceOf(lettering, x, SlotY(row) + (SlotHeight - OptionsMenuLook.CellHeight(lettering)) / 2);
    }

    private int SlotY(int row) => _firstRowY + (row - _top) * RowStep;

    private OptionsMenuLook.Lettering LetteringOf(int row) => _rows[row].Sub ? OptionsMenuLook.Lettering.Small : OptionsMenuLook.Lettering.Large;

    private int NameXOf(int row) => _nameX + (_rows[row].Sub ? OptionsMenuLook.CellWidth : 0);
}
