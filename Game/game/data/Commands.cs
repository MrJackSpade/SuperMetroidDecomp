using Engine.Input;

namespace Game.Data;

/// <summary>
/// What a control scheme tells Samus beside the intents (<see cref="Actions"/>): each is only the settling's reading of several
/// presses, of her state or of the player's settings (<see cref="Schemes.SamusScheme"/>). No player asks for one by itself, so
/// none is an intent: no scheme answers one, a mod's code cannot, and CUSTOM has no input for one (#5687).
/// </summary>
[NotForMods("A scheme's settling gives these and Samus carries them out: a mod asks what the player asks for, by the intents.")]
public static class Commands
{
    /// <summary>Walk backwards, given only on the updates she does: the player's MOONWALK is on, and a shot or an angle is held with the way behind her (#5685).</summary>
    public static GameAction Moonwalk { get; } = new("moonwalk");

    /// <summary>The shot that straightens a spin out on this update leaves the way she is asked to aim, and not level (#5685).</summary>
    public static GameAction ShootAsAimed { get; } = new("shoot_as_aimed");

    /// <summary>Forget the beam's charge, as an item chosen has her do (#5684).</summary>
    public static GameAction ForgetCharge { get; } = new("forget_charge");

    /// <summary>The shot pressed with this is no fresh press: it was pressed on the update before, for what takes one made too soon (#5684).</summary>
    public static GameAction ShotKept { get; } = new("shot_kept");

    /// <summary>The shot pressed with this is no press: her last change of pose handed one to this update's firing, and this says what it would fire (#5684).</summary>
    public static GameAction ShotHanded { get; } = new("shot_handed");

    /// <summary>Hold a scope that is open where it is, though something else has been armed since (#5684).</summary>
    public static GameAction HoldScopeOpen { get; } = new("hold_scope_open");

    /// <summary>The golden Torizo's four are held together and nothing else, for its gifts (#5683).</summary>
    public static GameAction GoldenTorizoCode { get; } = new("golden_torizo_code");

    /// <summary>Every one of them: names no mod's intent may take.</summary>
    public static IReadOnlySet<GameAction> All { get; } = new HashSet<GameAction> { Moonwalk, ShootAsAimed, ForgetCharge, ShotKept, ShotHanded, HoldScopeOpen, GoldenTorizoCode };
}
