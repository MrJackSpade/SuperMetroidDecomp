using Engine.Core;

namespace Game.Tests;

/// <summary>The game begun in the mode a check of a mod makes, with none of the tester's assists, whatever they last kept.</summary>
public partial class ModdedGame : SuperMetroid
{
    /// <summary>Makes the first mode; null for the game's own, in one not made by <see cref="Of"/>.</summary>
    private Func<GameMode>? _first;

    /// <summary>The project's game, begun in the mode <paramref name="first"/> makes.</summary>
    /// <param name="first">Makes the mode, asked as the game starts.</param>
    public static ModdedGame Of(Func<GameMode> first)
    {
        ModdedGame game = GameHosting.Of<ModdedGame>(ProjectDefinition.Loaded);
        game._first = first;
        return game;
    }

    /// <inheritdoc/>
    public override GameMode CreateFirstMode() => _first?.Invoke() ?? base.CreateFirstMode();

    /// <inheritdoc/>
    protected override Assists.TesterAssists CreateAssists() => Assists.TesterAssists.Off();
}
