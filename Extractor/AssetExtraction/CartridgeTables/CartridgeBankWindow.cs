using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.CartridgeTables;

/// <summary>
/// Resolves a bank-local pointer read from cartridge data against the bank of a cataloged
/// cartridge window (#629). Native data stores 16-bit pointers whose bank is implied by the
/// table that owns them; codecs name that bank through a <see cref="CpuBusCell"/>.
/// </summary>
internal static partial class CartridgeBankWindow
{
    /// <summary>The CPU address of bank-local <paramref name="offset"/> in the bank holding <paramref name="window"/>.</summary>
    /// <param name="window">The range the pointer belongs to, of which only the bank is used.</param>
    /// <param name="offset">The sixteen-bit pointer; it is not checked to lie in the window.</param>
    internal static int At(CpuBusCell window, int offset) => (SnesAddressMath.BankBase(window.Address)) | offset;
}
