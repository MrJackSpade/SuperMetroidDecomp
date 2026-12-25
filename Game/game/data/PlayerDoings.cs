using Engine.Mods;

namespace Game.Data;

/// <summary>
/// What a look may ask Samus is doing (#5311), by name (<see cref="Samus.IsSeenDoing"/>): for a look alone, which nothing of
/// play asks.
/// </summary>
[ModNames("What the player is doing")]
public static class PlayerDoings
{
    /// <summary>She runs along the ground.</summary>
    public const string Running = "running";

    /// <summary>She rolls along the ground in the Morph Ball.</summary>
    public const string Rolling = "rolling";

    /// <summary>She spins in the air, as she jumps on the move.</summary>
    public const string SpinJumping = "spin_jumping";

    /// <summary>Her Speed Booster runs at its full speed.</summary>
    public const string Boosting = "boosting";

    /// <summary>She flies in a Shinespark, wound up and not yet crashed.</summary>
    public const string Shinesparking = "shinesparking";

    /// <summary>She flies in a Shinespark the game shows: not one a look shows in its place (<c>draw_shinespark</c>), which gives off what it does of its own.</summary>
    public const string ShowingShinespark = "showing_shinespark";

    /// <summary>Her Screw Attack strikes what touches her.</summary>
    public const string ScrewAttacking = "screw_attacking";

    /// <summary>She gathers a Crystal Flash, before it ends.</summary>
    public const string CrystalFlashing = "crystal_flashing";
}
