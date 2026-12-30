using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Menus;
using Game.Demos;
using Game.Loading;

namespace Game.Tests.Glitches;

/// <summary>The HUD is drawn over the screen's darkness, so it is hidden while a load or a demo holds the screen black.</summary>
public sealed class HudWhileBlackChecks
{
    /// <summary>A game's load holds the screen black with no HUD over it, and the HUD comes with play's first update.</summary>
    [Check]
    public void ALoadShowsNoHudUntilPlayBegins()
    {
        const string Room = "rooms/crateria/landing_site.room";
        var at = PixelPosition.FromWhole(1152, 900);
        using var play = new GlitchPlay(Room, at, Facing.Right,
            first: () => new Arrival(new PlayingMode(Room, new RoomEntry("", PixelVelocity.Zero, Facing.Right) { At = at }), Arrival.OrdinaryWaits));
        Engine.Ui.GameHud hud = ((PlayingMode)play.Session.Mode.Keeps!).Hud ?? throw new CheckFailedException("play has no HUD");
        Expect.False(hud.Visible, "no HUD as the load begins");
        for (int update = 0; update < Arrival.OrdinaryWaits; update++)
        {
            play.Step();
            Expect.False(hud.Visible, $"no HUD on black update {update}");
        }

        play.Step();
        Expect.True(hud.Visible, "the HUD comes with play");
    }

    /// <summary>One of the demos the title shows.</summary>
    private const string Demo = "menus/demos/first_set_1.json";

    /// <summary>A demo of the title's shows its HUD while its play is seen, and none on the updates the screen is black, before it and once a press has ended it.</summary>
    [Check]
    public void ADemoShowsItsHudOnlyWhileItIsSeen()
    {
        using var play = new ModPlaying(static () => AttractDemoMode.Of(Engine.Content.ContentLibrary.ForProject(), Demo));
        var demo = (AttractDemoMode)play.Session.Mode;
        int black = 0, seen = 0;
        for (int update = 0; ReferenceEquals(play.Session.Mode, demo); update++)
        {
            Expect.True(update < 100, "the press ends the demo");
            bool isBlack = play.Session.Darkness.IsBlack;
            Expect.Equal(!isBlack, demo.Hud!.Visible, $"whether the HUD shows on update {update}");
            (black, seen) = isBlack ? (black + 1, seen) : (black, seen + 1);
            if (seen == 40)
                play.Step(Engine.Input.GameAction.Confirm);
            else
                play.Step();
        }

        Expect.True(black >= 9 && seen == 40, $"{black} updates of it black, {seen} seen");
    }
}
