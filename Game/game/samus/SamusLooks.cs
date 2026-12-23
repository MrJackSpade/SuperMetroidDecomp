using Engine.Actors;

namespace Game;

/// <summary>
/// The names of the ways Samus looks, one for each thing she can be doing. Her timelines, and the heights her shots
/// leave from, are named by them.
/// </summary>
public static class SamusLooks
{
    /// <summary>The look of the state <paramref name="samus"/> is in.</summary>
    /// <param name="samus">Samus as she is now.</param>
    public static string Of(Samus samus) => Of(samus, samus.State);

    /// <summary>Whether <paramref name="samus"/> is shown facing out of the screen: in the front view's own look, or in her appearance where a saved game is taken up.</summary>
    /// <param name="samus">Samus, by the look of what she is doing.</param>
    public static bool FacesOut(Samus samus) => Of(samus) is "facing_forward" or AppearingState.Appearance;

    /// <summary>The look of <paramref name="state"/>: a change of posture has the look of what it leads to, and the picture between plays as that look is taken up.</summary>
    /// <param name="samus">Samus, for how far a wall jump of hers has got, the look she died in and her body's form.</param>
    /// <param name="state">What she is doing, or was, or is to do.</param>
    public static string Of(Samus samus, PlayerState state) => state switch
    {
        // A wall jump shows its launch and then the spin it goes into; let go of, she is in a spin like any other.
        WallJumpingState when samus.WallJumpLook is { } wallJump => wallJump,
        IPlayerLook own => own.Look,
        TurningState { Crouched: true } => "crouching",
        UsingStationState { FacingOut: true } => "facing_forward",
        WallStoppedState => "wall_stopped",
        TurningState turn when samus.IsMoonwalkJumpTurn(turn) => "moonwalk_jump_turn",
        CrawlingState => "morph_ball",
        DyingState => samus.DeathLook,

        // The rest are every player's (a change of posture, and held, the look of what it leads to or was), and what
        // is none of those goes by her body's form.
        _ => PlayerLooks.OfState(state, another => Of(samus, another)) ?? (samus.Form == Player.Crawling ? "morph_ball" : "standing"),
    };
}
