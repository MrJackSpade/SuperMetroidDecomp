namespace Game.Menus;

/// <summary>
/// What the title's lit entrance shows on an update (<see cref="TitleEntrance.At"/>): the strength and reach of each of
/// the lab's lights, the fog's, the logo's and REBIRTH's as they come in, and how far in each part of the rest is.
/// </summary>
/// <param name="Time">The seconds since it began, by which the fog drifts and the dust turns.</param>
/// <param name="Ambient">The room's own light, dark at its brightest.</param>
/// <param name="Larva">How much of the larva shows, from none to all.</param>
/// <param name="Glow">The larva's glow, breathing and swelling as it feeds.</param>
/// <param name="GlowReach">How far its glow reaches, in pixels.</param>
/// <param name="Lamp">The capsule's lamps.</param>
/// <param name="LampReach">How far their light runs along the column, in pixels.</param>
/// <param name="Screen0">The left screen, before its flicker.</param>
/// <param name="Screen1">The right screen, before its flicker.</param>
/// <param name="Fog">How much haze fills the room.</param>
/// <param name="Neon">The wall's blue strips.</param>
/// <param name="NeonReach">How far either side of the column they are lit, in pixels.</param>
/// <param name="LogoLight">The warm light the logo, and REBIRTH as it strikes, throw on the lab.</param>
/// <param name="LogoShown">How much of the logo shows.</param>
/// <param name="LogoBright">How bright it burns, one at its own colours.</param>
/// <param name="LogoOpen">How far it has opened from the middle, from none to all.</param>
/// <param name="RebirthShown">How much of REBIRTH shows.</param>
/// <param name="RebirthBright">How bright it burns, one at its own colours.</param>
/// <param name="Prompt">How much of PRESS START shows.</param>
/// <param name="PromptDown">How far below its place PRESS START stands, in pixels, rising into it.</param>
/// <param name="Copyright">How much of the copyright shows.</param>
/// <param name="Corners">How much of the corner's buttons show.</param>
/// <param name="Update">How much of UPDATE shows.</param>
/// <param name="Tank">How much the tank is picked out in the dark, lit faintly cold and outlined.</param>
/// <param name="Shape">How much the larva shows as a dark shape alone, unlit, before it is shown itself.</param>
/// <param name="FogLight">A faint cold light the air catches, its fog seen by it in the dark.</param>
/// <param name="FogSince">Seconds since the capsule vented and began to pour its cold (<see cref="TitleFog"/>): below none, nothing yet.</param>
/// <param name="FogStops">Seconds after the vent the capsule stops pouring.</param>
/// <param name="FogThick">How thick the capsule's cold lies, as a share of its own thickness.</param>
/// <param name="FogLift">How far the capsule's cold lifts off the floor as it warms, as a share of its whole lift: at 0 it keeps to the floor.</param>
/// <param name="JarDark">How far the capsule's inside is held to one faint light, whatever else lights the scene, as much of it as the dark shape is shown (Shape): 1 through the opening's scenes, so it reads alike in each, and in the entrance until the larva comes up and its glow lights it; 0, not held.</param>
/// <param name="FogNear">How far round the capsule its own cold light catches the fog, in pixels; 0, the whole room.</param>
/// <param name="FogStir">How much its cold moves once it lies: churning and rising, at 1, as in the opening's scenes; less, stiller.</param>
public readonly record struct TitleEntranceLook(
    float Time, float Ambient, float Larva, float Glow, float GlowReach, float Lamp, float LampReach, float Screen0,
    float Screen1, float Fog, float Neon, float NeonReach, float LogoLight, float LogoShown, float LogoBright,
    float LogoOpen, float RebirthShown, float RebirthBright, float Prompt, float PromptDown, float Copyright, float Corners,
    float Update, float Tank = 0, float Shape = 0, float FogLight = 0, float FogSince = -1, float FogStops = float.PositiveInfinity, float FogStir = 1, float FogThick = 1, float FogNear = 0, float FogLift = 1, float JarDark = 0);
