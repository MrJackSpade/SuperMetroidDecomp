using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// His fades into sight and out of it, which share one count.
/// </content>
public partial class Phantoon
{
    /// <summary>The count his fades share, and whether the last fade has finished and waits to be let run again.</summary>
    private int _fade;

    /// <summary>Whether the last fade has finished, so that nothing fades until it is let run again (<see cref="ResumeFade"/>).</summary>
    private bool _fadeDone;

    /// <summary>
    /// The fade he shows: toward being seen or not, and from how solid he was as it began over the steps of the count
    /// it had left. Null once a fade has finished or he has been shown at a set strength.
    /// </summary>
    private (bool Appearing, VisualFade Fade)? _shownFade;

    /// <summary>
    /// Lets the fade run again. Its count is not started over: as on the cartridge, his fades share one count that
    /// only a fade running to its end starts over, so a fade broken off leaves the next to go on from where it stopped.
    /// </summary>
    protected virtual void ResumeFade() => _fadeDone = false;

    /// <summary>Takes a step of fading in over <paramref name="steps"/> on the updates it fades on, and returns whether the fade is over.</summary>
    /// <param name="clock">The session's count of updates: a fade moves on the even ones.</param>
    /// <param name="steps">How many steps the whole fade takes.</param>
    /// <returns>True once it is wholly in sight.</returns>
    protected virtual bool FadeIn(long clock, int steps) => Fade(clock, steps, appearing: true);

    /// <summary>Takes a step of fading out on the updates it fades on, and returns whether the fade is over.</summary>
    /// <param name="clock">The session's count of updates: a fade moves on the even ones.</param>
    /// <returns>True once it is wholly out of sight.</returns>
    protected virtual bool FadeOut(long clock) => Fade(clock, Values.FadeSteps, appearing: false);

    /// <summary>
    /// Takes a step of a fade. A fade's count runs from nothing to one past its length, the first step moving nothing
    /// and the last reaching its end, and the step after finishes it and starts the count over. A fade that goes on
    /// from a count left by one broken off starts from how solid he is and gets there over the steps it has left.
    /// </summary>
    /// <param name="clock">The session's count of updates: a fade moves on the even ones.</param>
    /// <param name="steps">How many steps the whole fade takes.</param>
    /// <param name="appearing">Whether he fades into sight, or from it.</param>
    /// <returns>Whether the fade is over, as it stays until it is let run again.</returns>
    protected virtual bool Fade(long clock, int steps, bool appearing)
    {
        if (_fadeDone)
            return true;
        if (clock % Values.FadeEvery != 0)
            return false;
        if (_fade > steps + 1)
        {
            // He is left as the fade he was showing ran to, which a fade begun past its end never showed.
            if (_shownFade is { } ended)
                SetVisible(ended.Appearing ? 1 : 0);
            (_fade, _fadeDone, _shownFade) = (0, true, null);
            return true;
        }

        // A fade the other way starts from how solid he is; one the same way goes on as it was.
        if (_shownFade is not { } running || running.Appearing != appearing)
            _shownFade = running = (appearing, new VisualFade(Whole.Solid, appearing ? 1 : 0, Math.Max(_fade, 1), steps));
        SetVisible(running.Fade.LevelAt(_fade));
        _fade++;
        return false;
    }
}
