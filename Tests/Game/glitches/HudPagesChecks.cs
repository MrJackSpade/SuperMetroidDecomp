using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The pages of words shown in the style of the HUD (<see cref="HudPages"/>, #5311), with the project's mod Visor HUD, whose look
/// draws them: the game over page and the warning at Ceres, the lines each is told in, and that neither takes an update of play.
/// </summary>
public sealed class HudPagesChecks
{
    /// <summary>The style of the project's mod Visor HUD, and the mod.</summary>
    private const string Visor = Looks.VisorModChecks.Visor;

    /// <summary>What the checks play with: the project's mod Visor HUD alone.</summary>
    private static readonly ProjectMod[] Mods = [new("visor")];

    /// <summary>
    /// The page's lines, given in any order, come out as six: the title, the egg, the words to find the larva, those to try
    /// again, and YES and NO each joined with its words and its cursor's place.
    /// </summary>
    [Check]
    public void TheGameOverPageLightsByRowsWithTheEggAndCursorsInPlace()
    {
        // The cartridge's page: title, find the larva, try again, yes and its words, no and its words.
        Rect2I title = new(88, 40, 70, 16), find = new(40, 112, 180, 8), tryAgain = new(80, 128, 90, 8);
        Rect2I yes = new(56, 152, 22, 16), toGame = new(88, 160, 120, 8), no = new(56, 184, 22, 16), toTitle = new(88, 192, 100, 8);
        Rect2I egg = new(114, 70, 20, 40), yesCursor = new(30, 150, 20, 20), noCursor = new(30, 182, 20, 20);
        List<Rect2I> parts = Menus.GameOverMode.PageLines([no, toTitle, title, yes, find, toGame, tryAgain], egg, [yesCursor, noCursor]);
        Expect.Equal(6, parts.Count);
        Expect.Equal(title, parts[0]);
        Expect.Equal(egg, parts[1]);
        Expect.Equal(find, parts[2]);
        Expect.Equal(tryAgain, parts[3]);
        Expect.Equal(yes.Merge(toGame).Merge(yesCursor), parts[4]);
        Expect.Equal(no.Merge(toTitle).Merge(noCursor), parts[5]);
    }

    /// <summary>With the Visor HUD the game over page is shown within 120 updates, and on its first frame shown its glass has been given all six lines.</summary>
    [Check]
    public void TheGameOverPageShowsNothingUntilTheLookHasItsLines()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Rebirth.Shared.Facing.Right,
            projectMods: Mods, first: static () => new GameOverWithHud { Style = Visor });
        bool shown = false;
        for (int update = 0; update < 120 && !shown; update++)
        {
            play.Step();
            if (play.Session.Mode is not Menus.GameOverMode over)
                continue;
            HudStage stage = over.FindChild("Stage", recursive: true, owned: false) as HudStage ?? throw new CheckFailedException("The look draws no game over page.");
            play.Session.DrawLooks();
            shown = stage.IsVisibleInTree();
            // While it shows, the look has had its lines: the page is never drawn whole and unlit.
            if (shown)
                Expect.Equal(6f, (float)((ShaderMaterial)stage.FindChild("glass", recursive: true, owned: false).Get("material")).GetShaderParameter("part_count"));
        }

        Expect.True(shown, "the page powers on within two seconds");
    }

    /// <summary>
    /// The game over page takes its answer on the same update with every HUD, a mod's whose look draws it too, play held to the
    /// cartridge's by TAS SYNC, as a movie's game (#5156), or not at all. Down is pressed on every other update, beginning with the
    /// first and then with the second, so that a style an update slower than another is seen whichever update the cartridge takes
    /// it on (#5164).
    /// </summary>
    [Check]
    public void TheGameOverPageTakesItsAnswerWhenTheCartridgesDoesWithEveryHud()
    {
        foreach (bool odd in new[] { false, true })
        {
            int classic = Answered(HudStyles.Classic, Held.TasSync, odd);
            foreach (Held held in new[] { Held.TasSync, Held.Movie, Held.No })
            {
                foreach (string style in new[] { HudStyles.Classic, HudStyles.Floating, Visor })
                    Expect.Equal(classic, Answered(style, held, odd), $"with the {style} HUD, held by {held}, pressed on {(odd ? "odd" : "even")} updates");
            }
        }
    }

    /// <summary>What holds play to the cartridge's: nothing, the player's TAS SYNC, or a movie being played.</summary>
    private enum Held
    {
        /// <summary>Nothing holds it: TAS SYNC is off and no movie is played.</summary>
        No,

        /// <summary>The player's own setting TAS SYNC is on.</summary>
        TasSync,

        /// <summary>The game is played as a movie, with TAS SYNC off.</summary>
        Movie
    }

    /// <summary>On which update of the page its cursor first moves, down pressed on every other one, the first or the second.</summary>
    /// <param name="style">The HUD's style, a mod's or one of the game's own.</param>
    /// <param name="held">What holds play to the cartridge's.</param>
    /// <param name="odd">Whether down is pressed on the first, third and so on, not on the second, fourth and so on.</param>
    private static int Answered(string style, Held held, bool odd)
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Rebirth.Shared.Facing.Right,
            projectMods: Mods, tasSync: held == Held.TasSync,
            first: () => new GameOverWithHud { Style = style });
        ((GlitchGame)play.Session.Definition).Movie = held == Held.Movie;
        play.Step();
        var over = play.Session.Mode as Menus.GameOverMode ?? throw new CheckFailedException("The game is not over.");
        int? at = null;
        for (int update = 1; update < 600; update++)
        {
            if (update % 2 == (odd ? 1 : 0))
                play.Step(GameAction.MenuDown);
            else
                play.Step();
            int y = (int)over.FindChild("Page", recursive: true, owned: false).GetParent().GetChildren().OfType<Node2D>().Last().Position.Y;
            if (at is { } before && before != y)
                return update;
            at = y;
        }

        throw new CheckFailedException($"The page with the {style} HUD takes no answer.");
    }

    /// <summary>
    /// Changing the HUD's style while the Ceres warning is up, in a language whose warning has a second line, moves that line
    /// with the rest (#5161): onto the look's page and off it, before it has come up and after, and it comes up and stays.
    /// </summary>
    [Check]
    public void TheCeresWarningsSecondLineFollowsTheHudStyle()
    {
        foreach (bool afterItShows in new[] { true, false })
        {
            using var play = new GlitchPlay("rooms/ceres/ceres_ridley.room", PixelPosition.FromWhole(60, 171), Rebirth.Shared.Facing.Right, projectMods: Mods);
            play.Session.Configuration.Update<TextSettings>(text => text with { Language = "japanese" });
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = Visor });
            play.Step();
            (play.Room.FindChild("Getaway", true, false) as Engine.World.RoomSequence ?? throw new CheckFailedException("The room has no getaway.")).Start();
            Node? subtitle = null;
            Until(() => afterItShows ? (subtitle = play.Room.FindChild("Subtitle", true, false)) is Node2D { Visible: true } : play.Room.FindChild("Heading", true, false) is not null);
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyles.Classic });
            Until(() => (subtitle = play.Room.FindChild("Subtitle", true, false)) is Node2D { Visible: true });
            play.Steps(5);
            Expect.True(GodotObject.IsInstanceValid(subtitle) && subtitle!.IsInsideTree() && OnVisor(subtitle) is false, $"the second line is off the visor with CLASSIC, changed {(afterItShows ? "after" : "before")} it showed");
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = Visor });
            play.Steps(5);
            Expect.True(GodotObject.IsInstanceValid(subtitle) && subtitle!.IsInsideTree() && OnVisor(subtitle) is true, "the second line is back on the visor with VISOR");

            void Until(Func<bool> reached)
            {
                for (int update = 0; !reached(); update++)
                {
                    if (update == 3000)
                        throw new CheckFailedException("What was waited for in the getaway did not come within 3000 updates.");
                    play.Samus.Inventory.Fill(Engine.Actors.Inventory.Energy);
                    play.Step();
                }
            }
        }

        static bool OnVisor(Node line)
        {
            for (Node? up = line.GetParent(); up is not null; up = up.GetParent())
            {
                if (up is HudStage)
                    return true;
            }

            return false;
        }
    }

    /// <summary>The warning's lines come out as two, its heading and its words, the words' rectangle taking in the subtitle's where there is one; with no words there are none, subtitle or not.</summary>
    [Check]
    public void TheCeresWarningLightsItsHeadingThenItsWordsWithTheirSubtitle()
    {
        Rect2I heading = new(96, 40, 64, 8), words = new(16, 56, 224, 24), subtitle = new(32, 88, 160, 8);
        List<Rect2I> parts = Game.Rooms.Ceres.CeresGetaway.PageLines([heading, words], [subtitle]);
        Expect.Equal(2, parts.Count);
        Expect.Equal(heading, parts[0]);
        Expect.Equal(new Rect2I(16, 56, 224, 40), parts[1]);
        // With no subtitle, as in most languages, the words are lit as they are.
        Expect.Equal(words, Game.Rooms.Ceres.CeresGetaway.PageLines([heading, words], [])[1]);
        Expect.Equal(0, Game.Rooms.Ceres.CeresGetaway.PageLines([], [subtitle]).Count);
    }
}

/// <summary>The game over page, come to with a style of the HUD.</summary>
public partial class GameOverWithHud : GameMode
{
    /// <summary>The HUD's style.</summary>
    public required string Style { get; init; }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = Style });
        return new Menus.GameOverMode();
    }
}
