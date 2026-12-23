using SuperMetroid.Core;

using SuperMetroid.Core.Assets;
namespace SuperMetroid.AssetExtraction.Video;

/// <summary>
/// A bounded, typed view of consecutive CGRAM colours (#630). Callers address colours by their
/// index within the named range and exchange <see cref="RgbColor"/> values; the CGRAM slot, the
/// native word encoding and bit-15 masking stay behind the view. A struct over the backend, so
/// palette fades and render lookups allocate nothing.
/// </summary>
public readonly partial struct CgramPalette
{
    /// <summary>Underlying colour table to which writes must propagate: CGRAM or a screen palette.</summary>
    private readonly IPaletteColors cgram;
    /// <summary>First CGRAM color slot represented by this bounded view.</summary>
    private readonly int first;

    /// <summary>Binds the CGRAM colours described by <paramref name="cell"/>.</summary>
    /// <param name="cgram">The 256 colours the view reads and writes through to.</param>
    /// <param name="cell">The range it covers; one of video or sprite memory throws.</param>
    public CgramPalette(IPaletteColors cgram, PpuLayoutCell cell)
        : this(Ensure.NotNull(cgram), Ensure.NotNull(cell).Region == PpuLayoutRegion.Cgram
            ? cell.Offset
            : throw new ArgumentException($"{cell} is not a CGRAM range.", nameof(cell)), cell.Count)
    {
    }

    /// <summary>Creates a validated subview using a parent range's CGRAM offset and color count.</summary>
    /// <param name="cgram">The 256 colours the view reads and writes through to.</param>
    /// <param name="first">The place among the 256 of the view's colour zero.</param>
    /// <param name="count">How many colours it covers.</param>
    private CgramPalette(IPaletteColors cgram, int first, int count)
    {
        this.cgram = cgram;
        this.first = first;
        Count = count;
    }

    /// <summary>The number of colours in the range.</summary>
    internal int Count { get; }

    /// <summary>The range's colours, in CGRAM order.</summary>
    public ReadOnlySpan<RgbColor> Colors => cgram.Colors.Slice(first, Count);

    /// <summary>Writes one colour.</summary>
    /// <param name="index">The colour's place in the range, from 0; one outside it throws.</param>
    /// <param name="color">What the underlying table holds there from now on.</param>
    public void Write(int index, RgbColor color) => cgram.SetColor(first + Index(index), color);

    /// <summary>A sub-range of <paramref name="count"/> colours starting at <paramref name="start"/>.</summary>
    /// <param name="start">The place in this range the new one's colour zero has.</param>
    /// <param name="count">How many colours it covers, none past this range's end.</param>
    public CgramPalette Slice(int start, int count)
    {
        CheckSpan(start, count);
        return new(cgram, first + start, count);
    }

    /// <summary>Rejects a color index outside this view before adding its CGRAM base offset.</summary>
    /// <param name="index">A place in the view, returned as it is when it is within it.</param>
    private int Index(int index) => (uint)index < (uint)Count
        ? index
        : throw new ArgumentOutOfRangeException(nameof(index), index, $"The palette range holds {Count} colours.");

    /// <summary>Guards a requested color span against the bounds of this palette view.</summary>
    /// <param name="start">The first place of the span, which may not be negative.</param>
    /// <param name="count">The colours in the span, which may not be negative or run past the view.</param>
    private void CheckSpan(int start, int count)
    {
        if (start < 0 || count < 0 || start + count > Count)
            throw new ArgumentOutOfRangeException(nameof(start), start, $"Colours {start}+{count} exceed the {Count}-colour range.");
    }
}
