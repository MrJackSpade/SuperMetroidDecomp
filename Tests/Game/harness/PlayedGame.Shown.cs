using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Tests;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Tests;

/// <content>What a check reads of what the game shows: frames, looks, the HUD, and what is on the screen.</content>
public abstract partial class PlayedGame
{
    /// <summary>Has a frame drawn: the looks draw as they do before each picture the player sees. The check fails where one of them fails.</summary>
    public void DrawFrame() => Play(static session => session.DrawLooks());

    /// <summary>Plays <paramref name="updates"/> updates as <see cref="Run"/> does, and draws a frame after each.</summary>
    /// <param name="updates">How many are played.</param>
    /// <param name="held">The actions held on each; none for nothing held.</param>
    public void Frames(int updates, params GameAction[] held)
    {
        for (int update = 0; update < updates; update++)
        {
            Step(held);
            DrawFrame();
        }
    }

    /// <summary>Switches the 3D effects on or off, as the options menu does, and draws a frame.</summary>
    /// <param name="on">Whether they show.</param>
    public void ShowIn3D(bool on) => ShownWith(player => player.Effects3D = on);

    /// <summary>Changes the display's settings, as the options menu does, and draws a frame.</summary>
    /// <param name="change">The change.</param>
    public void ShownWith(Action<PlayerChoices> change)
    {
        Set(change);
        DrawFrame();
    }

    /// <summary>The look whose data is at <paramref name="file"/>, made for the room; the check fails where there is none.</summary>
    /// <param name="file">The look's data file, by its path among the assets, such as <c>looks/mist/look.json</c>.</param>
    public ShownLook Look(string file) => ShownLook.In(Room, file);

    /// <summary>The look whose data is at <paramref name="file"/>, made for the room, or null where there is none.</summary>
    /// <param name="file">The look's data file, as <see cref="Look"/> takes it.</param>
    public ShownLook? LookOrNone(string file) => ShownLook.FoundIn(Room, file);

    /// <summary>The bits of the kind <paramref name="kind"/> the room's looks have thrown and not yet let go, those still waiting among them.</summary>
    /// <param name="kind">The bits' name in the look, such as <c>spark</c>; one never thrown gives none.</param>
    public IReadOnlyList<ThrownBit> Bits(string kind) => ThrownBit.In(Room, kind);

    /// <summary>The HUD over the room, while a menu or a message is over it too; the check fails where play shows none.</summary>
    public Hud Hud
    {
        get
        {
            GameMode? mode = Session.Mode;
            while (mode is not null and not PlayingMode)
                mode = mode.Keeps;
            return (Hud)((mode as PlayingMode)?.Hud ?? throw new CheckFailedException("Play shows no HUD."));
        }
    }

    /// <summary>What the HUD draws of its own, in order, whether or not a look shows it in its place.</summary>
    internal IReadOnlyList<HudDrawing.Drawn> HudDrawn => ((HudCanvas)Hud.FindChild("Canvas", recursive: true, owned: false)).Shown;

    /// <summary>The stage the look of a mod's style of the HUD is shown on; the check fails where the style chosen is none of a mod's.</summary>
    public HudStage HudStage =>
        // One before it is let go of only at the end of a frame, and no frame passes in a check.
        Hud.GetChildren().OfType<HudStage>().SingleOrDefault(made => !made.IsQueuedForDeletion()) ?? throw new CheckFailedException("The HUD is shown by no look.");

    /// <summary>The look of a mod's style of the HUD.</summary>
    public ShownLook HudLook => new(HudStage);

    /// <summary>Everything of the kind <typeparamref name="T"/> in the mode in control, at any depth, each before what is under it; what is on its way out is left out.</summary>
    /// <typeparam name="T">The kind of node, such as <see cref="Label"/> for the words of a page.</typeparam>
    public IEnumerable<T> OnScreen<T>()
        where T : Node =>
        Session.Mode.FindChildren("*", "", recursive: true, owned: false).OfType<T>().Where(static shown => !shown.IsQueuedForDeletion());
}
