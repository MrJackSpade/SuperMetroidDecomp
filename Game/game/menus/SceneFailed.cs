using Engine.Content;
using Engine.Core;
using Engine.Input;

namespace Game.Menus;

/// <summary>
/// Where a scene the menus play (<see cref="DemoGame"/>) stops at a mod's failure: it holds what is wrong, for the page the
/// scene is shown on to tell of in the scene's place (<see cref="ModernLiveRoom"/>).
/// </summary>
internal sealed partial class SceneFailed(ModFailure failure) : GameMode
{
    /// <summary>What is wrong, and with which mod.</summary>
    public ModFailure Failure { get; } = failure;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input) => this;
}
