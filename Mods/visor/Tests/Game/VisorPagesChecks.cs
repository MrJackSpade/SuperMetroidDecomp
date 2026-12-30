using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Godot;
using Game.Loading;

namespace Game.Tests.Mods.Visor;

/// <summary>
/// The project's mod Visor HUD in what the game shows in the style of the HUD beside the HUD itself: the pages of words its glass
/// lights, the band of a message, and an escape's countdown; and that play goes the same with it.
/// </summary>
public sealed class VisorPagesChecks
{
    /// <summary>Play goes the same with the visor, its names of places shown, as with CLASSIC.</summary>
    [Check]
    public void PlayGoesTheSameWithTheVisorAndWithClassic() =>
        Expect.True(HudStyleRuns.Played(HudStyles.Classic) == HudStyleRuns.Played(VisorModChecks.Visor, new ProjectMod("visor", "visor_names")), "play goes the same");

    /// <summary>The glass lights the game over page in its six lines, from the first frame the page is shown.</summary>
    [Check]
    public void TheGlassLightsTheGameOverPageALineAtATime()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Facing.Right,
            projectMods: [new ProjectMod("visor")], first: static () => new GameOverWithHud { Style = VisorModChecks.Visor });
        for (int update = 0; update < 120; update++)
        {
            play.Step();
            if (play.Session.Mode is not GameOverMode)
                continue;
            HudStage stage = StageOf(play);
            play.Session.DrawLooks();
            if (!stage.IsVisibleInTree())
                continue;
            Expect.Equal(6f, LinesLit(stage));
            return;
        }

        throw new CheckFailedException("The page does not power on within two seconds.");
    }

    /// <summary>The glass lights the map of a saved game in its four lines as it waits for an answer, and in the map's alone as the game loads.</summary>
    [Check]
    public void TheGlassLightsTheMapOfASavedGame()
    {
        using var play = new GlitchPlay(Gunship.Room, PixelPosition.FromWhole(1152, 900), Facing.Right,
            projectMods: [new ProjectMod("visor")], first: static () => new SavedThenMap(VisorModChecks.Visor));
        play.Step();
        play.Step(GameAction.Confirm);
        play.Steps(VisorSaveMapMotion.AnswersOn(Hud.StylesOf(play.Session.Content).SaveMap.Motion) + 2);
        play.Session.DrawLooks();
        Expect.Equal(4f, LinesLit(StageOf(play)));
        play.Step(GameAction.Confirm);
        for (int update = 0; update < 20 && play.Session.Mode is not GameLoad; update++)
            play.Step();
        play.Session.DrawLooks();
        Expect.Equal(1f, LinesLit(StageOf(play)));
    }

    /// <summary>The band a message is on is curved with the visor's glass.</summary>
    [Check]
    public void TheBandOfAMessageIsCurvedWithTheGlass()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("visor_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Facing.Right, projectMods: [new ProjectMod("visor")]);
        new PlayerChoices(play.Session.Configuration).HudStyle = VisorModChecks.Visor;
        play.Step();
        MessageBoxStyle look = MessageBoxStyle.Read(play.Session.Content, play.Session.Definition.MessageBoxFile);
        using ShownMessage? shown = play.Session.Definition.ShowsMessage(play.Session, "save_completed", asks: false, look);
        Expect.True(shown is VisorBand { Curve: > 0 }, "the band is curved");
        shown!.Free();
    }

    /// <summary>
    /// In VISOR the escape's countdown is in place from its first frame: at the top of the display's middle with the
    /// readout shown, at either size, and with WEAPON SELECT CLASSIC, whose items lie there, clear of them and under the map.
    /// </summary>
    [Check]
    public void TheCountdownIsClearOfTheStripsItemsWhateverWeaponIsSet()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("countdown", 32, 16, (_, row) => row == 12), PixelPosition.FromWhole(256, 171), Engine.Shared.Facing.Right, projectMods: [new ProjectMod("visor")]);
        play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        GameHud hud = (play.Session.Mode as PlayingMode ?? throw new CheckFailedException("The game is not in play.")).Hud
            ?? throw new CheckFailedException("Play shows no HUD.");
        play.Session.Service<Escape>().Begin(18000);

        Vector2 Placed(ReadoutSize weapon, WeaponSelectStyle select = WeaponSelectStyle.Modern)
        {
            new PlayerChoices(play.Session.Configuration).HudStyle = VisorModChecks.Visor;
            new PlayerChoices(play.Session.Configuration).WeaponReadout = weapon;
            new PlayerChoices(play.Session.Configuration).WeaponSelect = select;
            play.Steps(2);
            Node2D timer = hud.FindChild("Timer", true, false) as Node2D ?? throw new CheckFailedException("The HUD shows no countdown.");
            Expect.True(timer.IsVisibleInTree(), $"the countdown shows with WEAPON {weapon}");
            return timer.Position;
        }

        float middle = play.Session.Shown.Size.X / 2f - play.Session.Shown.Margin.X;
        Vector2 small = Placed(ReadoutSize.Small);
        Expect.Equal(middle, small.X);
        Expect.Equal(small, Placed(ReadoutSize.Large));
        // With WEAPON SELECT CLASSIC its area, from 20 pixels above its place, lies under the strip's items and the map, its
        // light (6 pixels larger) clear of theirs.
        Vector2 off = Placed(ReadoutSize.Small, WeaponSelectStyle.Classic);
        Control missiles = hud.GetNode<Control>($"{Amounts.Missiles}Control");
        Expect.True(missiles.Visible, "WEAPON SELECT CLASSIC shows the strip's items");
        Expect.True(off.Y - 20 - 6 >= 32 + 6, $"the countdown at {off} lies under the strip");
        Expect.True(off.X > middle, $"the countdown at {off} lies toward the map");
    }

    /// <summary>The stage the page shown now is drawn on.</summary>
    /// <param name="play">A game showing one of the pages.</param>
    private static HudStage StageOf(GlitchPlay play) =>
        play.Session.Mode.FindChild("Stage", recursive: true, owned: false) as HudStage ?? throw new CheckFailedException("The look draws no page.");

    /// <summary>How many lines the glass lit in the frame drawn last.</summary>
    /// <param name="stage">The stage the page is drawn on.</param>
    private static float LinesLit(HudStage stage) => (float)new ShownLook(stage).Pen("glass").Given("part_count");
}
