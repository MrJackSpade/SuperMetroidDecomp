using Engine.World;

namespace Game.Rooms;

/// <summary>
/// A warning typed out across the screen (<see cref="TypedWords"/>), whose second wording is shown where the words
/// read are built on one of the cartridge's languages that has it.
/// </summary>
public partial class TypedWarning : TypedWords
{
    /// <inheritdoc/>
    protected override bool ShowsIn(Room room, IReadOnlyList<string> languages) => languages.Contains(Settings.TextSettings.CartridgeLanguageOf(room.Session));
}
