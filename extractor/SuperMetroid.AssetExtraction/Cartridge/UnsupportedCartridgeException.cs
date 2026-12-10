namespace SuperMetroid.AssetExtraction.Cartridge;

/// <summary>
/// The file given as the cartridge is not the supported one (<see cref="SupportedCartridge"/>): not a 3 MiB image, or
/// another revision, a PAL image or a modified ROM. Its message is written for the player, who chose the file. Rebirth's
/// asset program tells it apart from other failures (#4672), so the game can ask for another file.
/// </summary>
public sealed partial class UnsupportedCartridgeException(string message) : Exception(message);
