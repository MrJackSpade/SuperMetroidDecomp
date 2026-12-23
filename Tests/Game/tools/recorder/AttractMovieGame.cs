using Engine.Core;

namespace Game.Tools;

/// <summary>
/// The game as the attract sequence's renderer runs it (<see cref="AttractPlay"/>, #4071): as the cartridge plays it,
/// with none of the tester's assists, its title's demos gone through straight, every set one after another with no
/// return to the title between them (<see cref="Engine.Core.DemoSchedule.StraightThrough"/>).
/// </summary>
public partial class AttractMovieGame : SuperMetroid, Tests.Movies.IPlaysMovie
{
    /// <summary>How many demos it shows at most: all of them unless the renderer is asked for fewer.</summary>
    private int _most = int.MaxValue;

    /// <summary>The definition <paramref name="game"/>, everything it was given kept, its demos shown straight through, at most <paramref name="most"/> of them.</summary>
    /// <param name="game">The project's own definition of the game, as Godot loads it.</param>
    /// <param name="most">How many demos to show; the greatest number shows every one.</param>
    public static AttractMovieGame Of(GameDefinition game, int most)
    {
        AttractMovieGame movie = Tests.GameHosting.Of<AttractMovieGame>(game);
        movie._most = most;
        return movie;
    }

    /// <inheritdoc/>
    public bool PlaysMovie => true;

    /// <summary>Its demos go straight through.</summary>
    protected override Engine.Core.DemoSchedule CreateDemoSchedule() => Engine.Core.DemoSchedule.StraightThrough(_most);

    /// <summary>It plays as the cartridge plays: with none of the tester's assists, whatever they last kept.</summary>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
