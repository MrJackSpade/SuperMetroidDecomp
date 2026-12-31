namespace Game.Schemes;

/// <summary>
/// The rules a control scheme may play by, as a mod's scheme lists them under <c>rules</c> in its data (#5689): how its inputs are
/// read, and how Samus is played under it, for as long as it is in use. None is an intent: no player asks for one, none is held or
/// has a button, and none reaches Samus. The scheme settles by them (<see cref="SamusScheme"/>).
/// </summary>
[Engine.Mods.ModNames("Rules of a control scheme")]
public static class SchemeRule
{
    /// <summary>She never walks backwards, though the player's MOONWALK is on: she turns round when the way behind her is asked for, whatever is held.</summary>
    public const string NeverMoonwalks = "never_moonwalks";

    /// <summary>
    /// With a way held down only aims: pressed, it does not crouch her out of a run or as she sets off. Running at full boost, she
    /// crouches and stores a shinespark as the way is let go with down held, pressed afresh then or not.
    /// </summary>
    public const string AimsRunning = "aims_running";

    /// <summary>A shot out of a spin jump leaves the way she is asked to aim, and not always level.</summary>
    public const string ShootsAsAimed = "shoots_as_aimed";

    /// <summary>
    /// While a diagonal is asked for she keeps to it: up and down do not aim her away from it, but crouch her and stand her up once
    /// she aims that way already, and a spin jump goes on spinning. Rolled up in the ball it is both diagonals, as a crystal flash asks for.
    /// </summary>
    public const string KeepsAngle = "keeps_angle";

    /// <summary>
    /// Ammunition is out only while <c>ready_ammunition</c> is held, with nothing to choose first: the next item is then the other
    /// of the Missiles and the Super Missiles, and asked for with a full charge it lets loose the beam's special attack.
    /// </summary>
    public const string ReadiesAmmunition = "readies_ammunition";

    /// <summary>The scheme says itself whether she runs, by <c>run</c>: the player's AUTO RUN is not added to it, and the run toggled has her walk where it says she runs.</summary>
    public const string SettlesRunning = "settles_running";

    /// <summary>
    /// The player's AUTO RUN turns <c>run</c> about, at rest too: she runs while it is not held, and walks while it is, as Super Metroid
    /// Redux's AUTO RUN turns the dash button about ($90:FB9F). Only her play is settled so: what reads the intents, as a message does,
    /// is told of <c>run</c> as it is held.
    /// </summary>
    public const string TurnsRunAbout = "turns_run_about";

    /// <summary>
    /// The HUD shows what the scheme's code says is chosen (its <c>shown</c>), as Redux's shows the item its next item chose whether
    /// or not it is armed ($80:9C56), and sounds as that changes: arming it or putting it away sounds nothing.
    /// </summary>
    public const string ShowsItsChoice = "shows_its_choice";

    /// <summary>Every one of them.</summary>
    public static IReadOnlySet<string> All { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        NeverMoonwalks, AimsRunning, ShootsAsAimed, KeepsAngle, ReadiesAmmunition, SettlesRunning, TurnsRunAbout, ShowsItsChoice,
    };
}
