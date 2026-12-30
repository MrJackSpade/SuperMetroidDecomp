using Engine.Core;
using Game.Demos;

namespace Game.Tests.Glitches;

/// <summary>The game as a check of the title's demos begins it: the game's own definition, with one of the demos shown at once and none of the tester's assists.</summary>
public partial class DemoGame : SuperMetroid
{
    /// <summary>The demo's file among the assets; empty until <see cref="Of"/> gives it.</summary>
    private string _demo = "";

    /// <summary>The definition <paramref name="game"/>, everything it was given kept, with the demo in the file <paramref name="demo"/> shown first.</summary>
    /// <param name="game">The definition as the project keeps it, left as it is.</param>
    /// <param name="demo">The demo's file among the project's assets.</param>
    public static DemoGame Of(GameDefinition game, string demo)
    {
        DemoGame shown = GameHosting.Of<DemoGame>(game);
        shown._demo = demo;
        return shown;
    }

    /// <inheritdoc/>
    public override GameMode CreateFirstMode() => Demos.AttractDemoMode.Of(Engine.Content.ContentLibrary.ForProject(), _demo);

    /// <inheritdoc/>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
