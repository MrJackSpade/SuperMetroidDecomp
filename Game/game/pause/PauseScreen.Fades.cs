using Engine.Configuration;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>
/// The fades: the whole screen's as the pause comes on and goes, at the cartridge's pace or quicker, and the pace of the darkness a page turns under (<see cref="PauseTurn"/>).
/// </content>
public partial class PauseScreen
{
    /// <summary>Sets the screen so dark, with the wait before the first step of the fade from there.</summary>
    /// <param name="dark">How dark, from 0, not at all, to the levels the session's darkness has, black.</param>
    private void BeginFade(int dark) => Session.Darkness.Restart(dark, FadeWait);

    /// <summary>Plays one update of the fade of the whole screen, a step at a time after its wait, and says whether it is done.</summary>
    /// <param name="darker">Whether it goes toward black, or away from it.</param>
    private bool StepFade(bool darker) => darker ? Session.Darkness.Darken(FadeStep) : Session.Darkness.Brighten(FadeStep);

    /// <summary>
    /// Whether the screen fades at the cartridge's pace: while play is held to the cartridge's, whose updates of the pause
    /// each draw a random number. Otherwise it fades quicker, so that pausing and turning a page feel quick.
    /// </summary>
    private bool AtCartridgePace => Settings.CartridgePlay.Holds(Session);

    /// <summary>
    /// Whether the screen moves as it opens, closes and turns its pages, breaking into blocks and sliding: not at the
    /// cartridge's pace, nor where the player asked for less motion (<see cref="ReducedMotion"/>),
    /// when it fades.
    /// </summary>
    private bool Moves => !AtCartridgePace && !ReducedMotion;

    /// <summary>How many updates the fade waits before each step: the cartridge's, or none.</summary>
    private int FadeWait => AtCartridgePace ? Data().Fade.Wait : 0;

    /// <summary>How many levels each step of the fade goes: one, as the cartridge's, or <see cref="QuickFadeStep"/>.</summary>
    private int FadeStep => AtCartridgePace ? 1 : QuickFadeStep;

    /// <summary>How many levels a step of the quicker fade goes, so that each way takes about eight updates.</summary>
    private int QuickFadeStep => ScreenData().QuickFadeStep;

    /// <summary>How much the screen's own fade, which its pages turn under, takes away of them now: none to all (1).</summary>
    public float Covering => _turn?.Covering ?? 0;
}
