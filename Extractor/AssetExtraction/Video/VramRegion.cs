using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Video;

/// <summary>
/// A bounded, typed view of consecutive VRAM words (#630): a tilemap, a character block or
/// another named allocation from a layout catalog. Callers address it by word or byte offset
/// within the region and exchange tilemap words, character bytes or port word streams; the
/// VMADD base and the byte-address arithmetic stay behind the view. A struct over the backend,
/// so uploads and reads allocate nothing.
/// </summary>
internal readonly partial struct VramRegion
{
    /// <summary>Backend VRAM whose words are exposed through this bounded view.</summary>
    internal readonly SnesVram vram;
    /// <summary>First physical VMADD word in the region.</summary>
    internal readonly int first;

    /// <summary>Binds the VRAM words described by <paramref name="cell"/>.</summary>
    /// <param name="vram">The video memory the view writes through to.</param>
    /// <param name="cell">The words it covers; a range of colour or sprite memory throws.</param>
    public VramRegion(SnesVram vram, PpuLayoutCell cell)
        : this(Ensure.NotNull(vram), Ensure.NotNull(cell).Region == PpuLayoutRegion.Vram
            ? cell.Offset
            : throw new ArgumentException($"{cell} is not a VRAM region.", nameof(cell)), cell.Count)
    {
    }

    /// <summary>Binds an already validated physical word range.</summary>
    /// <param name="vram">The video memory the view writes through to.</param>
    /// <param name="first">The address of the region's first word.</param>
    /// <param name="wordCount">How many words it covers.</param>
    private VramRegion(SnesVram vram, int first, int wordCount)
    {
        this.vram = vram;
        this.first = first;
        WordCount = wordCount;
    }

    /// <summary>The region's size in words.</summary>
    internal int WordCount { get; }

    /// <summary>The region's size in bytes.</summary>
    internal int ByteCount => WordCount * sizeof(ushort);

    /// <summary>Copies consecutive bytes in, as the VRAM-targeting decompressor or a byte DMA does.</summary>
    /// <param name="bytes">What is copied in, none of which may run past the region.</param>
    /// <param name="byteOffset">How many bytes into the region the first goes.</param>
    public void Load(ReadOnlySpan<byte> bytes, int byteOffset = 0)
    {
        CheckBytes(byteOffset, bytes.Length);
        vram.LoadBytes(first * sizeof(ushort) + byteOffset, bytes);
    }

    /// <summary>Rejects a byte span that crosses this region's physical allocation.</summary>
    /// <param name="byteOffset">The span's first byte, counted from the region's start.</param>
    /// <param name="byteCount">The span's length in bytes.</param>
    private void CheckBytes(int byteOffset, int byteCount)
    {
        if (byteOffset < 0 || byteCount < 0 || byteOffset + byteCount > ByteCount)
            throw new ArgumentOutOfRangeException(nameof(byteOffset), byteOffset,
                $"Bytes {byteOffset}+{byteCount} exceed the {ByteCount}-byte VRAM region at ${first:X4}.");
    }
}
