using Engine.Looks;
using Engine.Mods;

namespace Game;

/// <summary>The player's energy as the HUD draws it now (<see cref="HudFacts"/>), each thing it draws of it by the rectangle it takes up within its dark edge.</summary>
/// <param name="Tanks">The tanks, the first to fill first; none while there are none.</param>
/// <param name="Figures">The two figures, the tens first.</param>
/// <param name="Reserves">The tanks of the reserve, the first to fill first; none while there are none, or where the
/// HUD draws none, as with the weapon readout off.</param>
/// <param name="Auto">The mark that says the reserves refill the energy by themselves; nil while it is not drawn.</param>
/// <param name="Amount">How much energy there is.</param>
/// <param name="Shown">The value it shows as: what there is, or, while it rolls to a new amount as a counter's wheels turn, where it has got to, between two whole values.</param>
[ModRecord("hud_energy")]
public sealed record HudEnergy(IReadOnlyList<LookRect> Tanks, IReadOnlyList<LookRect> Figures, IReadOnlyList<LookRect> Reserves, LookRect? Auto, double Amount, double Shown);
