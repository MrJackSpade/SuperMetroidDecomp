using Engine.Core;
using Engine.Input;

namespace Game.Demos;

/// <summary>
/// Where a diagnostic run begins (#4907): no title, but the first of the title's demos
/// at once, from every set it has, a completed game's after its own, which the schedule then goes through straight
/// (<see cref="DemoSchedule.StraightThrough"/>).
/// </summary>
public partial class DemoReel : GameMode, ITakes<DemoSchedule>
{
    /// <summary>The title's data file, which says the sets of demos.</summary>
    private const string TitleDataFile = "menus/title.json";

    /// <summary>The schedule of the run's demos, which the session hands it.</summary>
    private DemoSchedule _schedule = null!;

    /// <inheritdoc/>
    public void Take(DemoSchedule service) => _schedule = service;

    /// <summary>Hands over to the first demo of the first set.</summary>
    /// <param name="input">What is pressed, unread: nothing is in a diagnostic run.</param>
    public override GameMode Step(GameInput input)
    {
        TitleData data = Session.Content.Data<TitleData>(TitleDataFile);
        List<IReadOnlyList<string>> sets = [.. data.DemoSets, .. data.CompletedDemoSets];
        string demo = _schedule.FromTitle(sets);
        Session.BeginAgain();
        return AttractDemoMode.Of(Session.Content, demo);
    }
}
