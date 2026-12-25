using Engine.Mods;
using Engine.Shared;

namespace Game.Enemies;

/// <summary>
/// One of the four burning links of a Nuclear Waffle's chain: one of its shots, as the cartridge's is, holding one of
/// the room's places for what enemies launch, and one her shots cannot destroy (<see cref="DudShot"/>). The Waffle puts
/// it where its sweep has it, each update, and shows it itself.
/// </summary>
[ModOverridable]
public partial class NuclearWaffleLink : DudShot
{
    /// <summary>Puts it at <paramref name="at"/>.</summary>
    /// <param name="at">Where in the room its middle goes, as the Waffle's sweep has it on this update.</param>
    public virtual void Place(PixelPosition at) => Position = at;
}
