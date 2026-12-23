using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>Import-only reader for the stream consumed by native <c>APU_UploadBank</c>.</summary>
public static partial class SpcUploadStreamReader
{
    /// <summary>
    /// The host import's safety bound of 69,632 collected bytes, checked before each upload block; not a native
    /// block-length field or an exact stream size.
    /// </summary>
    private const int MaximumStreamBytes = 69_632;

    /// <summary>Copies one terminated upload stream from contiguous LoROM file order.</summary>
    /// <param name="cartridge">The cartridge read.</param>
    /// <param name="sourceAddress">
    /// The SNES address of the stream's first byte, in the upper half ($8000-$FFFF) of its bank; the stream runs on from
    /// one bank's end to the next bank's $8000.
    /// </param>
    /// <param name="includeExecutionAddress">Whether the word after the closing zero length, where the driver starts, is copied too.</param>
    /// <exception cref="ArgumentOutOfRangeException">The address is not in a bank's upper half.</exception>
    /// <exception cref="InvalidDataException">No closing zero length was met within the safety bound.</exception>
    public static byte[] Read(ICartridgeSource cartridge, int sourceAddress,
        bool includeExecutionAddress = false)
    {
        Ensure.NotNull(cartridge);
        if ((uint)sourceAddress > SnesBusLayout.MaximumAddress || !SnesAddress.FromBusAddress(sourceAddress).IsUpperLoRomWindow)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sourceAddress),
                sourceAddress,
                "SPC upload source must be a 24-bit upper-window LoROM address.");
        }

        List<byte> bytes = [];
        SnesAddress cursor = SnesAddress.FromBusAddress(sourceAddress);
        while (bytes.Count < MaximumStreamBytes)
        {
            int byteCount = ReadWord(cartridge, ref cursor, bytes);
            if (byteCount == 0)
            {
                // Extraction retains the final SPC execution word; the managed driver
                // does not need it when consuming an upload at runtime.
                if (includeExecutionAddress) ReadWord(cartridge, ref cursor, bytes);
                return [.. bytes];
            }

            // The destination word belongs to the wire stream even though only the SPC
            // player interprets it. Keep it byte-for-byte identical to ROM.
            ReadByte(cartridge, ref cursor, bytes);
            ReadByte(cartridge, ref cursor, bytes);
            for (int index = 0; index < byteCount; index++)
                ReadByte(cartridge, ref cursor, bytes);
        }

        throw new InvalidDataException(
            $"SPC upload at ${SnesAddressMath.BankNumber(sourceAddress):X2}:{SnesAddressMath.OffsetInBank(sourceAddress):X4} " +
            $"did not terminate within ${MaximumStreamBytes:X} bytes.");
    }

    /// <summary>Copies the next two stream bytes and interprets their little-endian wire value.</summary>
    /// <param name="cartridge">The cartridge read.</param>
    /// <param name="cursor">The address of the low byte; moved past both.</param>
    /// <param name="bytes">The stream copied so far, which both bytes are added to.</param>
    private static ushort ReadWord(ICartridgeSource cartridge, ref SnesAddress cursor,
        List<byte> bytes) =>
        // Arguments evaluate left to right: the low byte is copied before the high byte.
        unchecked(LittleEndianBytes.Word(ReadByte(cartridge, ref cursor, bytes), ReadByte(cartridge, ref cursor, bytes)));

    /// <summary>Copies one source byte and advances over LoROM bank boundaries in file order.</summary>
    /// <param name="cartridge">The cartridge read.</param>
    /// <param name="cursor">The address of the byte; moved to the next, past a bank's end if need be.</param>
    /// <param name="bytes">The stream copied so far, which the byte is added to.</param>
    private static byte ReadByte(ICartridgeSource cartridge, ref SnesAddress cursor,
        List<byte> bytes)
    {
        bytes.Add(cartridge.ReadCartridgeByte((int)cursor));
        // C pointer arithmetic over RomPtr crosses from one bank's $FFFF directly to the next bank's $8000.
        cursor = cursor.NextLoRomByte();
        return bytes[^1];
    }

}
