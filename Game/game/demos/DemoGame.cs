using Engine.Core;
using Engine.Ui;
using Godot;
using Game.Menus;

namespace Game.Demos;

/// <summary>
/// The game as it plays a scene over and over (<see cref="LiveScene"/>), for a page of the menus to show within the game
/// being played: with the HUD only in a scene that is there to show it, and no filter, which the game
/// about it is shown through itself.
/// </summary>
internal sealed partial class DemoGame : SuperMetroid
{
    private Engine.Content.ContentLibrary? _content;

    /// <summary>The scene it plays, from the next time it starts over.</summary>
    public LiveScene? Scene { get; set; }

    /// <summary>The game <paramref name="session"/> is of, reading <paramref name="content"/>, playing <paramref name="scene"/>.</summary>
    public static DemoGame Of(GameSession session, Engine.Content.ContentLibrary content, LiveScene scene)
    {
        ArgumentNullException.ThrowIfNull(session);
        var game = new DemoGame();
        foreach (Godot.Collections.Dictionary property in session.Definition.GetPropertyList())
        {
            var usage = (PropertyUsageFlags)property["usage"].AsInt64();
            if (!usage.HasFlag(PropertyUsageFlags.ScriptVariable) || !usage.HasFlag(PropertyUsageFlags.Storage))
                continue;
            StringName name = property["name"].AsStringName();
            game.Set(name, session.Definition.Get(name));
        }

        (game.Scene, game._content) = (scene, content);
        return game;
    }

    /// <inheritdoc/>
    public override GameMode CreateFirstMode() => Scene is { } scene && _content is { } content
        ? AttractDemoMode.Previewing(scene.Name, scene.DataIn(content), scene.Save) : throw new InvalidOperationException("The game has no scene to play.");

    /// <summary>A failure of a mod stops the scene, and is told where the scene was shown (<see cref="ModernLiveRoom"/>).</summary>
    /// <inheritdoc/>
    public override GameMode CreateModFailureMode(GameSession session, Engine.Content.ModFailure failure) => new SceneFailed(failure);

    /// <summary>No: whether a newer release is out is asked once, by the game the menus are of.</summary>
    protected override bool OffersReleases => false;

    /// <inheritdoc/>
    public override GameHud? CreateHud() => Scene?.ShowsHud == true ? base.CreateHud() : null;

    /// <inheritdoc/>
    public override PictureFilter? FiltersPicture(GameSession session) => null;
}
