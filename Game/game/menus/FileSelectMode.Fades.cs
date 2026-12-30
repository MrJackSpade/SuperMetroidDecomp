using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Godot;
using Game.Loading;

namespace Game.Menus;

/// <content>
/// The screen's fades between its pages and as it is left.
/// </content>
public partial class FileSelectMode
{
    /// <summary>Fades the screen out, and then does <paramref name="then"/>: the mode to go to, or none to stay and fade back in.</summary>
    /// <param name="then">Called once the screen is black, where a page to stay on is changed unseen.</param>
    private void FadeOutTo(Func<GameMode?> then)
    {
        _afterFade = then;
        BeginFade(brightening: false);
    }

    /// <summary>Starts the screen brightening from black to full, or darkening from full to black.</summary>
    /// <param name="brightening">True to come up out of black, false to go into it.</param>
    private void BeginFade(bool brightening)
    {
        ScreenFade fade = _fade ?? throw NotShown();
        if (brightening)
            fade.FadeIn(_fadeLength);
        else
            fade.FadeOut(_fadeLength);
    }

    /// <summary>Whether the fade begun last has reached full brightness, or black.</summary>
    private bool FadeDone => (_fade ?? throw NotShown()).IsDone;

    /// <summary>Plays one update of the fade: it moves a level every so many updates, the first on the last of them.</summary>
    private void StepFade() => (_fade ?? throw NotShown()).Step();
}
