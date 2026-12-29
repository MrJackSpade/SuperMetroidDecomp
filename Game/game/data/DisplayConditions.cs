using Engine.Mods;

namespace Game.Data;

/// <summary>
/// What a look may ask of the display (#5311), by name: each holds as the player has GRAPHICS now
/// (<see cref="SuperMetroid.DisplayShows"/>).
/// </summary>
[ModNames("Display conditions")]
public static class DisplayConditions
{
    /// <summary>LIGHTING is on, and the game is not held to the cartridge's look.</summary>
    public const string Lighting = Engine.Looks.DisplayConditions.Lighting;

    /// <summary>The effects are drawn in depth: 3D EFFECTS is on, with the lighting that lights them.</summary>
    public const string Effects3D = Engine.Looks.DisplayConditions.Effects3D;

    /// <summary>REDUCED MOTION is on.</summary>
    public const string ReducedMotion = "reduced_motion";

    /// <summary>FLASHING is on: what flashes in the game comes and goes, where it is shown steady with it off.</summary>
    public const string Flashing = "flashing";

    /// <summary>SOFT FLASHES is on: every light of the game's that flashes moves by a fifth of its peak an update at most.</summary>
    public const string SoftFlashes = Engine.Looks.DisplayConditions.SoftFlashes;

    /// <summary>The HUD's style is CLASSIC, the cartridge's strip.</summary>
    public const string HudClassic = "hud_classic";

    /// <summary>The HUD's style is FLOATING.</summary>
    public const string HudFloating = "hud_floating";
}
