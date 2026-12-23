using Engine.Ui;
using System.Reflection;
using Engine.Actors;
using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// What of the HUD answers play as FLOATING draws it (<see cref="HudAnswers"/>): her energy rolls to a new value, the escape's countdown
/// clicks bright each new second, and the HUD's parts move with her, each by its depth. CLASSIC has none of it, a mod's style is
/// told of it and draws all but her energy itself, and play goes the same with it and without.
/// </summary>
public sealed class FloatingHudChecks
{
    private const string Visor = Looks.VisorModChecks.Visor;

    /// <summary>Play on a floor in <paramref name="style"/>, she at rest on it.</summary>
    private static GlitchPlay Standing(string style, WeaponSelectStyle weapon = WeaponSelectStyle.Modern, bool still = false)
    {
        var play = new GlitchPlay(GlitchRoom.Open("floating_floor", 48, 28, (_, row) => row >= 24), PixelPosition.FromWhole(256, 24 * 16 - 21), Facing.Right,
            projectMods: style == Visor ? [new ProjectMod("visor")] : null, tasSync: false);
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style, WeaponSelect = weapon, ReducedMotion = still });
        play.Steps(60);
        return play;
    }

    private static Hud HudOf(GlitchPlay play) => (Hud)(((PlayingMode)play.Session.Mode).Hud ?? throw new CheckFailedException("Play shows no HUD."));

    private static List<HudDrawing.Drawn> DrawnOn(GlitchPlay play) => ((HudCanvas)HudOf(play).FindChild("Canvas", recursive: true, owned: false)).Shown;

    /// <summary>The value a roll shows on each update, the first the one the change came on.</summary>
    private static double[] Rolled(EnergyRoll roll, int energy, long from, int updates) => [.. Enumerable.Range(0, updates).Select(update => roll.Step(energy, from + update))];

    /// <summary>A change of a point or two shows at once; a greater one rolls over 1.3 updates a point, from six to twenty-six, slow at both ends.</summary>
    [Check]
    public void HerEnergyRollsByTheUpdateToANewValue()
    {
        var roll = new EnergyRoll();
        Expect.Equal(350.0, roll.Step(350, 0), "the first value shows at once");
        Expect.Equal(348.0, roll.Step(348, 1), "two points less show at once");
        // 120 points take the most updates there are.
        double[] down = Rolled(roll, 228, 2, 28);
        Expect.Equal(348.0, down[0]);
        Expect.Equal(288.0, down[13], "half of the way at half of the time");
        Expect.True(down[25] is > 228 and < 230 && down[26] == 228.0 && down[27] == 228.0, $"it ends on the twenty-sixth update: {string.Join(" ", down)}");
        // Ten points take thirteen updates, and three the least there are.
        double[] up = Rolled(roll, 238, 40, 14);
        Expect.True(up[12] < 238 && up[13] == 238.0, string.Join(" ", up));
        double[] least = Rolled(roll, 241, 60, 7);
        Expect.Equal(239.5, least[3]);
        Expect.True(least[5] < 241 && least[6] == 241.0, string.Join(" ", least));
    }

    /// <summary>A new change during a roll carries on from where the roll is, and one of a point or two turns it without starting it over.</summary>
    [Check]
    public void AChangeDuringARollCarriesOnFromWhereItIs()
    {
        var roll = new EnergyRoll();
        roll.Step(300, 0);
        Expect.Equal(250.0, Rolled(roll, 200, 1, 14)[13]);
        double[] back = Rolled(roll, 290, 15, 27);
        Expect.True(back[0] is < 250 and > 240, $"it begins where the roll was: {back[0]}");
        Expect.True(back[1] > back[0] && back[25] < 290 && back[26] == 290.0, string.Join(" ", back));

        roll.Step(200, 100);
        for (int update = 101; update < 113; update++)
            roll.Step(200, update);
        Expect.Equal(290 - (290 - 199) / 2.0, roll.Step(199, 113), "half of the way to the new value, at half of the first roll's time");
        Expect.True(roll.Step(199, 125) > 199 && roll.Step(199, 126) == 199.0, "it ends when the first roll would have");
    }

    /// <summary>
    /// In play the figures turn for the updates of a roll, in FLOATING and in a mod's style, in the weapon readout and with WEAPON SELECT
    /// CLASSIC, and the tanks are full or empty as the value shown has them; and with REDUCED MOTION and in CLASSIC nothing turns.
    /// </summary>
    [Check]
    public void HerEnergysFiguresTurnAndHerTanksFollowThem()
    {
        foreach ((string style, WeaponSelectStyle weapon, bool still, bool turns) in new[]
        {
            (HudStyles.Floating, WeaponSelectStyle.Modern, false, true), (HudStyles.Floating, WeaponSelectStyle.Classic, false, true), (HudStyles.Floating, WeaponSelectStyle.Modern, true, false),
            (HudStyles.Classic, WeaponSelectStyle.Modern, false, false), (Visor, WeaponSelectStyle.Modern, false, true), (Visor, WeaponSelectStyle.Classic, false, true), (Visor, WeaponSelectStyle.Modern, true, false),
        })
        {
            using GlitchPlay play = Standing(style, weapon, still);
            Inventory inventory = play.Samus.Inventory;
            inventory.SetCapacity(Inventory.Energy, 399);
            inventory.Restore(Inventory.Energy, 310);
            play.Steps(60);
            Expect.Equal(0, Turning(play), $"{style}: at rest");
            inventory.Spend(Inventory.Energy, inventory.Amount(Inventory.Energy) - 230);
            var turning = new List<bool>();
            for (int update = 0; update < 40; update++)
            {
                play.Step();
                turning.Add(Turning(play) > 0);
            }

            // The first of the twenty-six updates shows the value it rolls from, whole, and the slow start and end of it show values so near a whole one that no row is cut.
            string told = $"{style}, {weapon}, still {still}: {string.Join("", turning.Select(each => each ? '#' : '.'))}";
            Expect.Equal(turns, turning.Count(each => each) > 15, told);
            Expect.False(turning[0] || turning.Skip(26).Any(each => each), told);
            if (!turns)
            {
                Expect.False(turning.Exists(each => each), told);
                continue;
            }

            inventory.Spend(Inventory.Energy, 2);
            play.Step();
            Expect.Equal(0, Turning(play), "a change of two shows at once");

            // From 228 to 128, a tank empties as the figures pass its hundred.
            inventory.Spend(Inventory.Energy, 100);
            var full = new List<int>();
            for (int update = 0; update < 27; update++)
            {
                play.Step();
                full.Add(FullTanks(play, weapon));
            }

            Expect.True(full[0] == 2 && full[5] == 2 && full[26] == 1 && full.SequenceEqual(full.OrderDescending()), $"{weapon}: {string.Join(" ", full)}");
        }
    }

    /// <summary>How many figures are drawn turning.</summary>
    private static int Turning(GlitchPlay play) => DrawnOn(play).Count(drawn => drawn.Text?.Coming is not null);

    private static int FullTanks(GlitchPlay play, WeaponSelectStyle weapon)
    {
        Engine.Content.ContentLibrary content = play.Session.Content;
        if (weapon == WeaponSelectStyle.Classic)
            return DrawnOn(play).Count(drawn => drawn.Picture == content.LoadTexture(Hud.StylesOf(content).Pictures[HudOf(play).Values.TankFull]));
        ReadoutLook look = ReadoutLook.Read(content);
        return DrawnOn(play).Count(drawn => drawn.Picture is null && drawn.Area.Size == new Vector2I(look.Data.Energy.Square, look.Data.Energy.Square) && drawn.Colour == WeaponReadoutRules.Snap(new Color(look.Data.Tank)));
    }

    /// <summary>The HUD takes one step for each update, however often it is shown in it, as a pause's screen shows it again.</summary>
    [Check]
    public void TheHudTakesOneStepAnUpdateHoweverOftenItIsShown()
    {
        using GlitchPlay play = Standing(HudStyles.Floating);
        play.Samus.Inventory.Spend(Inventory.Energy, 60);
        play.Steps(10);
        Hud hud = HudOf(play);
        HudAnswers floating = AnswersOf(play) ?? throw new CheckFailedException("FLOATING answers nothing.");
        hud.Refresh(play.Session, play.Room);
        double once = floating.Energy;
        for (int again = 0; again < 5; again++)
            hud.Refresh(play.Session, play.Room);
        Expect.True(once is > 39 and < 99, $"the roll is under way: {once}");
        Expect.Equal(once, floating.Energy);
    }

    /// <summary>Each new second flashes the countdown, its label and its figures, for two updates, in FLOATING alone, REDUCED MOTION or not.</summary>
    [Check]
    public void EachNewSecondOfTheCountdownFlashesItBright()
    {
        foreach ((string style, bool still, bool flashes) in new[] { (HudStyles.Floating, false, true), (HudStyles.Floating, true, true), (HudStyles.Classic, false, false), (Visor, false, false) })
        {
            using GlitchPlay play = Standing(style, still: still);
            Escape escape = play.Session.Service<Escape>();
            escape.Begin(18000);
            Texture2D label = play.Session.Content.LoadTexture(HudOf(play).Values.Timer.Label);
            var wrong = new List<string>();
            int? before = null;
            int clicks = 0, left = 0;
            for (int update = 0; update < 260; update++)
            {
                play.Step();
                int? second = escape.IsShown ? escape.Seconds : null;
                bool clicked = before is not null && second is not null && second != before;
                (left, before, clicks) = (clicked ? 2 : Math.Max(0, left - 1), second, clicks + (clicked ? 1 : 0));
                if (second is null)
                    continue;
                float bright = flashes && left > 0 ? 1.6f : 1;
                Color shown = DrawnOn(play).Find(drawn => drawn.Picture == label).Colour, figures = ((Node2D)HudOf(play).FindChild("Timer", recursive: true, owned: false)).Modulate;
                if (shown != new Color(bright, bright, bright) || figures != shown)
                    wrong.Add($"update {update}: {shown} {figures}");
            }

            Expect.Equal(5, clicks);
            Expect.Equal("", string.Join("\n", wrong), $"{style}, still {still}");
        }
    }

    /// <summary>
    /// As she sets off, jumps up and comes down the HUD's parts move against her, her energy further than what is in the middle; as a hit shakes
    /// it her energy goes furthest and the map least; and at rest each is in its place. With REDUCED MOTION, in CLASSIC and in a mod's
    /// style, whose glass moves instead, nothing is drawn out of its place.
    /// </summary>
    [Check]
    public void ThePartsMoveWithHerEachByItsDepth()
    {
        foreach ((string style, bool still) in new[] { (HudStyles.Floating, false), (HudStyles.Floating, true), (HudStyles.Classic, false), (Visor, false) })
        {
            using GlitchPlay play = Standing(style, still: still);
            Vector2I[] rest = Places(play, style);
            Vector2 control = ((Control)HudOf(play).FindChild("EnergyControl", recursive: true, owned: false)).Position;
            var moved = new List<string>();
            for (int update = 0; update < 150; update++)
            {
                if (update == 80)
                    play.Samus.TakeHit(new Hit(20, HitSide.Enemies, new HitKind("contact")), play.Samus.GetChildren().OfType<Engine.Collision.Collider>().First());
                if (update < 10)
                    play.Step(GameAction.Right);
                else if (update is >= 14 and < 30)
                    play.Step(GameAction.Jump);
                else
                    play.Step();
                moved.Add(string.Join(" ", Places(play, style).Zip(rest).Select(place => place.First - place.Second)));
                Expect.Equal(control, ((Control)HudOf(play).FindChild("EnergyControl", recursive: true, owned: false)).Position, "her energy's control stays where it is");
            }

            if (style != HudStyles.Floating || still)
            {
                Expect.Equal("(0, 0) (0, 0) (0, 0)", string.Join("|", moved.Distinct()), $"{style}, still {still}");
                continue;
            }

            // Her energy, the weapon readout and the map.
            foreach ((int update, string places) in new[]
            {
                (8, "(0, 0) (0, 0) (0, 0)"), (12, "(-2, 0) (-1, 0) (-1, 0)"), (20, "(0, 2) (0, 1) (0, 1)"), (32, "(0, 0) (0, 0) (0, 0)"), (40, "(0, -2) (0, -1) (0, -1)"),
                (79, "(0, 0) (0, 0) (0, 0)"), (80, "(3, 0) (2, 0) (1, 0)"), (82, "(-3, 2) (-2, 1) (-1, 1)"), (84, "(5, 2) (3, 1) (2, 1)"), (149, "(0, 0) (0, 0) (0, 0)"),
            })
                Expect.Equal(places, moved[update], $"update {update}");
        }
    }

    /// <summary>Where what is drawn of her energy, of the weapon readout and of the map lies; CLASSIC's strip's parts.</summary>
    private static Vector2I[] Places(GlitchPlay play, string style)
    {
        List<HudDrawing.Drawn> drawn = DrawnOn(play);
        if (style == HudStyles.Classic)
            return [.. drawn.Take(3).Select(part => part.Area.Position)];
        Engine.Content.ContentLibrary content = play.Session.Content;
        ReadoutLook look = ReadoutLook.Read(content);
        // Her energy's figures are the only ones written: her beam, which she has selected, has no count.
        return
        [
            drawn.Find(each => each.Text?.Lettering.File == look.Figures.File).Area.Position, drawn.Find(each => each.Picture == look.Picture(look.Data.Unlimited)).Area.Position,
            drawn.Find(each => each.Picture == content.LoadTexture(Hud.StylesOf(content).MapBorder.Picture)).Area.Position,
        ];
    }

    /// <summary>What answers play is made for every style but CLASSIC, and let go of as that is chosen.</summary>
    [Check]
    public void EveryStyleButClassicAnswersPlay()
    {
        using GlitchPlay play = Standing(Visor);
        foreach (string style in new[] { Visor, HudStyles.Classic, HudStyles.Floating, HudStyles.Classic, HudStyles.Floating, Visor })
        {
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style });
            play.Steps(2);
            Expect.Equal(style != HudStyles.Classic, AnswersOf(play) is not null, style);
        }
    }

    /// <summary>As she dies her energy rolls on to nought by her death's own updates, though play stops part way through it, and is drawn so.</summary>
    [Check]
    public void HerEnergyRollsOnToNoughtAsSheDies()
    {
        using GlitchPlay play = Standing(HudStyles.Floating);
        Hud hud = HudOf(play);
        HudAnswers answers = AnswersOf(play) ?? throw new CheckFailedException("FLOATING answers nothing.");
        var canvas = (HudCanvas)hud.FindChild("Canvas", recursive: true, owned: false);
        play.Samus.Inventory.Spend(Inventory.Energy, 99);
        var shown = new List<double>();
        for (int update = 0; update < 40; update++)
        {
            play.Step();
            shown.Add(answers.Energy);
        }

        Expect.True(play.Session.Mode is DeathMode, "she is dying");
        Expect.True(shown[0] == 99 && shown[25] > 0 && shown[26] == 0 && shown.SequenceEqual(shown.OrderDescending()), string.Join(" ", shown));
        Expect.False(canvas.Shown.Exists(drawn => drawn.Text?.Coming is not null), "her figures are drawn at rest on nought");
    }

    private static HudAnswers? AnswersOf(GlitchPlay play) => (HudAnswers?)typeof(Hud).GetField("_answers", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(HudOf(play));

    /// <summary>Play goes the same with FLOATING, the mod Visor HUD's style and CLASSIC: the game's random number and where she is, update by update, as she runs, jumps, is hit and escapes.</summary>
    [Check]
    public void PlayGoesTheSameWhateverTheStyle()
    {
        string Played(string style)
        {
            using var play = new GlitchPlay("rooms/brinstar/big_pink.room", PixelPosition.FromWhole(400, 1100), Facing.Right, projectMods: style == Visor ? [new ProjectMod("visor", "visor_names")] : null, tasSync: false,
                configured: settings => settings.Update<DisplaySettings>(group => group with { HudStyle = style }));
            play.Samus.Inventory.SetCapacity(Inventory.Energy, 399);
            play.Samus.Inventory.Restore(Inventory.Energy, 300);
            var told = new System.Text.StringBuilder();
            for (int update = 0; update < 600; update++)
            {
                if (update == 200)
                    play.Session.Service<Escape>().Begin(18000);
                if (update == 260)
                    play.Samus.TakeHit(new Hit(60, HitSide.Enemies, new HitKind("contact")), play.Samus.GetChildren().OfType<Engine.Collision.Collider>().First());
                GameAction going = update / 150 % 2 == 0 ? GameAction.Right : GameAction.Left;
                if (update % 60 is >= 20 and < 40)
                    play.Step(going, GameAction.Jump);
                else
                    play.Step(going);
                told.Append(play.Session.Random.Last).Append(' ').Append(play.Samus.Position).Append(' ').Append(play.Samus.Inventory.Amount(Inventory.Energy)).Append('\n');
            }

            return told.ToString();
        }

        string floating = Played(HudStyles.Floating);
        Expect.True(floating.Split('\n').Distinct().Count() > 300, "she goes about");
        Expect.True(floating == Played(HudStyles.Classic), "play goes the same with CLASSIC");
        Expect.True(floating == Played(Visor), "play goes the same with the visor");
    }
}
