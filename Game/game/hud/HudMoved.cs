using Engine.Looks;
using Engine.Mods;

namespace Game;

/// <summary>How far the HUD lies from its place as it moves with the player (<see cref="HudFacts"/>), each part by its depth.</summary>
/// <param name="Energy">The energy, nearest the eye.</param>
/// <param name="Middle">What is carried, and what shows now and then, as a countdown.</param>
/// <param name="Map">The map, furthest from the eye.</param>
[ModRecord("hud_moved")]
public sealed record HudMoved(HudShift Energy, HudShift Middle, HudShift Map);
