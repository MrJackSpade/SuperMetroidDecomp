
namespace SuperMetroid.AssetExtraction.Video;

/// <summary>VRAM writes addressed by the cartridge's encoded destination words, which only extraction and the checks decode.</summary>
internal static partial class SnesVramPortWrites
{
    /// <summary>Runs the mode-1 VRAM port sequence a queued transfer to <paramref name="encodedDestination"/> runs.</summary>
    /// <param name="vram">The video memory written.</param>
    /// <param name="bytes">What the transfer copies, a low byte then a high byte for each word.</param>
    /// <param name="encodedDestination">The queue's word: the VRAM word address in bits 0-14, bit 15 set to write down a column.</param>
    internal static void ExecuteQueuedAssetWrite(this SnesVram vram, ReadOnlySpan<byte> bytes, int encodedDestination) =>
        vram.ExecuteQueuedAssetWrite(bytes, VramDmaDestination.FromNative(checked((ushort)encodedDestination)));

    /// <summary>Runs the mode-1 VRAM port sequence a queued transfer to <paramref name="destination"/> runs.</summary>
    /// <param name="vram">The video memory written.</param>
    /// <param name="bytes">What the transfer copies, a low byte then a high byte for each word.</param>
    /// <param name="destination">The word it starts at, and whether it runs along a row or down a column.</param>
    internal static void ExecuteQueuedAssetWrite(this SnesVram vram, ReadOnlySpan<byte> bytes, VramDmaDestination destination) =>
        vram.WriteThroughPort(bytes, destination.Word, destination.WordIncrement);
}
