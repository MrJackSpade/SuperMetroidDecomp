using Engine.Core;

namespace Game;

/// <summary>
/// What the diagnostic shows around play (#4907): no title, but every set of the title's demos from the first, straight
/// through, those of a completed game too (<see cref="Menus.DemoReel"/>, <see cref="Engine.Core.DemoSchedule.StraightThrough"/>),
/// until the last has played out. Nothing is pressed in it, so it is never paused, never begins a new game and never
/// sees Samus die; a mod that fails ends the run, which has no one to show it to.
/// </summary>
public partial class SuperMetroid
{
    /// <summary>It begins on the first demo.</summary>
    public override GameMode CreateFirstMode() => new Demos.DemoReel();

    /// <summary>A diagnostic run is over once the last of the title's demos has played out.</summary>
    /// <param name="session">The run's session, whose schedule of demos says how far it has come.</param>
    public override bool HasDiagnosed(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return _demos.HasShownAll;
    }

    /// <inheritdoc/>
    public override GameMode CreateModFailureMode(GameSession session, Engine.Content.ModFailure failure) =>
        throw new InvalidOperationException($"A mod failed in the diagnostic run: {failure}");

    /// <inheritdoc/>
    public override GameMode CreatePauseMode(PlayingMode playing, PauseAsker askedBy) =>
        throw new InvalidOperationException("A diagnostic run is never paused: nothing is pressed in it.");

    /// <inheritdoc/>
    public override GameMode CreateModeForNewGame(GameSession session) =>
        throw new InvalidOperationException("A diagnostic run never begins a new game: it plays the title's demos.");

    /// <inheritdoc/>
    public override GameMode CreateDeathMode(PlayingMode playing) =>
        throw new InvalidOperationException("Samus never dies in the title's demos, which a diagnostic run plays.");

    /// <summary>Its demos go straight through; and no unlock of the achievements of a diagnostic run counts as Ranked (#5971).</summary>
    private partial void AddServicesAroundPlay(SessionServices services)
    {
        services.Add(_demos);
        services.Add(new Achievements.AchievementTracker(casualBecause: "diagnostic"));
    }

    /// <summary>The schedule of the run's demos: every one once, straight through.</summary>
    private readonly Engine.Core.DemoSchedule _demos = Engine.Core.DemoSchedule.StraightThrough();
}
