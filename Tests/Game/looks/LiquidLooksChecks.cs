using Engine.Actors;
using Engine.Configuration;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Effects;
using Game.Effects;
using Game.Tests.Glitches;
using Godot;
using static Game.Tests.LiquidRuns;

namespace Game.Tests.Looks;

/// <summary>
/// The game's own water, lava and acid as pull request #5233 draws them but for their moving surface (#5234): the water below its
/// surface, the splashes, the bubbles of her breath, lava's and acid's look and the lamps over acid, and none of it read by play.
/// </summary>
public sealed class LiquidLooksChecks
{
    [Check]
    public void TheSplashesAreThrownOnceHoweverManyUpdatesAFrameShowsAndStandStillWhilePlayDoes()
    {
        string? first = null;
        foreach ((int updates, int frames) in new[] { (1, 1), (2, 1), (1, 3) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            string[] rings = Splashing(play, WaterRoom, WaterEntry, room => RingsOf(LookOf(room)), updates, frames);
            Expect.True(rings[^1].Length > 100, "splashes are thrown");
            string thrown = string.Join("\n", ThrownIn(rings[^1]));
            Expect.Equal(first ?? thrown, thrown, $"{updates} updates to {frames} frames");
            first = thrown;
        }
    }

    [Check]
    public void TheGamesOwnSplashShowsNothingBesideTheWatersAndShowsAgainWithReducedMotionOrThe3DEffectsOff()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            Room room = Begin(play, scene, entry);
            Dive(play, room);
            Effect splash = SplashOf(room);
            Expect.False(splash.ShowsOwnPicture, $"the cartridge's splash is not shown in {scene}");
            Expect.True(Thrown(LookOf(room)) > 0, "the liquid's own is thrown");
            Expect.Equal(0f, (float)LookOf(room).GetShaderParameter("steady"));

            play.ShownWith(static display => display.ReducedMotion = true);
            Expect.True(splash.ShowsOwnPicture, "with REDUCED MOTION the cartridge's is shown");
            Expect.Equal(1f, (float)LookOf(room).GetShaderParameter("steady"));
            play.ShownWith(static display => display.ReducedMotion = false);
            Expect.False(splash.ShowsOwnPicture, "and not after");
            play.ShownWith(static display => display.Effects3D = false);
            Expect.True(splash.ShowsOwnPicture && room.GetNode<Liquid>("Liquid").Visible, "with the 3D effects off the cartridge's splash and liquid are shown");
        }
    }

    [Check]
    public void AModsDrawOfTheGamesSplashHasTheLiquidThrowNoneOfHerFeetAndDrawBaseHasItThrown()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            string name = scene == WaterRoom ? "draw_diving_splash" : "draw_lava_spray";
            foreach (bool based in new[] { false, true })
            {
                using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, $"return {{ {name} = function(self, effect) {(based ? "self:draw_base()" : "")} end }}"));
                Room room = Begin(play, scene, entry);
                Dive(play, room);
                Expect.False(SplashOf(room).ShowsOwnPicture, "the cartridge's splash is not shown");
                Expect.Equal(based ? 1 : 0, Thrown(LookOf(room)), $"splashes thrown in {scene} where the mod's {name} {(based ? "has the game's drawn" : "is empty")}");
            }
        }
    }

    [Check]
    public void TheCartridgesBubblesShowWithReducedMotionAndAModsDrawBubblesTakesTheBreathsPlace()
    {
        using (var play = new ModPlaying(ModPlaying.NewGame, static _ => { }))
        {
            Room room = Begin(play, WaterRoom, WaterEntry);
            room.Player.Position = PixelPosition.FromWhole(room.Player.Position.X.Whole, room.GetNode<Liquid>("Liquid").Surface.Whole + 60);
            Effect own = play.PlaceEffect("samus/effects/bubbles.json", room.Player.Position);
            play.Session.DrawLooks();
            play.Run(10);
            play.Session.DrawLooks();
            Expect.False(own.ShowsOwnPicture, "the cartridge's bubbles are not shown");
            Expect.True(room.GetNode<BreathBubbles>("BreathBubbles").Lit.Count > 0, "a breath rises");
            play.ShownWith(static display => display.ReducedMotion = true);
            Expect.True(own.ShowsOwnPicture, "with REDUCED MOTION the cartridge's bubbles are shown");
            Expect.Equal(0, room.GetNode<BreathBubbles>("BreathBubbles").Lit.Count);
        }

        foreach (bool based in new[] { false, true })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, mods => ModPlaying.InstallLook(mods, $"return {{ draw_bubbles = function(self, effect) {(based ? "self:draw_base()" : "")} end }}"));
            Room room = Begin(play, WaterRoom, WaterEntry);
            Effect taken = play.PlaceEffect("samus/effects/bubbles.json", room.Player.Position);
            play.Session.DrawLooks();
            Expect.False(taken.ShowsOwnPicture, "the cartridge's bubbles are not shown");
            Expect.Equal(based, room.GetNodeOrNull("BreathBubbles") is not null, "the game's breath rises only where the mod has it drawn");
        }
    }

    [Check]
    public void WithReducedMotionTheWaterHoldsStillAndSheLeavesNoWayThroughIt()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = Begin(play, WaterRoom, WaterEntry);
        play.ShownWith(static display => display.ReducedMotion = true);
        Expect.Equal(1f, (float)LookOf(room).GetShaderParameter("steady"));
        string way = Swim(play, room, LookOf, 1, 1)[^1];
        Expect.True(LookOf(room).GetShaderParameter("trail0").VariantType == Variant.Type.Vector4, "the shader is given her way");
        Expect.True(way.Split('\n')[..32].All(static point => point == "(0, 0, 0, 0)"), way);
    }

    /// <summary>Her breath's bubbles are the pull request's, on the game's own breath.</summary>
    [Check]
    public void HerBreathsBubblesAreThePullRequestsOnTheGamesOwnBreath()
    {
        using var play = new ModPlaying(ModPlaying.NewGame);
        BreathesAsThePullRequestHasIt(play);
    }

    /// <summary>The whole of her way under the water is laid, and the same however many updates a frame shows.</summary>
    [Check]
    public void HerWayUnderTheWaterIsLaidTheSameHoweverManyUpdatesAFrameShows()
    {
        string? first = null;
        foreach ((int updates, int frames) in new[] { (1, 1), (2, 1), (1, 3) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame);
            string way = Swimming(play, LookOf, updates, frames)[^1];
            Expect.Equal(32, way.Split('\n').Count(static point => point.StartsWith('(') && !point.StartsWith("(0, 0, 0, 0)", StringComparison.Ordinal)));
            Expect.Equal(first ?? way, way, $"{updates} updates to {frames} frames");
            first ??= way;
        }
    }

    /// <summary>The shader of lava and acid compiles and is told which it draws, and the acid's on which updates it hurts her.</summary>
    [Check]
    public void LavaAndAcidAreDrawnByOneShaderToldWhichItIsAndWhenTheAcidHurtsHer()
    {
        foreach ((string scene, string entry) in Liquids.Skip(1))
        {
            using var play = new ModPlaying(ModPlaying.NewGame);
            string[] given = Splashing(play, scene, entry, static room => GivenTo(LookOf(room)));
            Expect.True(LookOf(play.Room).Shader.GetShaderUniformList().Count > 40, "the game's shader compiles");
            // Lava boils thick and acid thin, as the shader's uniform says (#5846).
            Expect.Equal(scene == LavaRoom, (bool)LookOf(play.Room).GetShaderParameter("boils_thick"));
            if (scene == AcidRoom)
                Expect.True(given.Any(static each => each.Contains("burning 1", StringComparison.Ordinal)) && given.Any(static each => each.Contains("burning 0", StringComparison.Ordinal)), "the acid hurts her on some updates and not on others");
        }
    }

    /// <summary>A look of a liquid is told the splashes, her way and the bodies in it as the game's own look draws by them.</summary>
    [Check]
    public void ALookOfALiquidIsToldTheSplashesHerWayAndTheBodiesAsTheGamesOwnLookDrawsByThem()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            using var play = new ModPlaying(ModPlaying.NewGame);
            Told(play, scene, entry, LookOf);
        }
    }

    /// <summary>The game's shaders of its liquids hold the text of each part the game offers a mod's look that is of theirs: the one source.</summary>
    [Check]
    public void TheGamesLiquidsAreMadeOfThePartsItOffersALook()
    {
        IReadOnlyDictionary<string, string> offered = Engine.World.Effects.LiquidParts.All;
        Expect.Equal("hot_liquid liquid liquid_splash water_body", string.Join(" ", offered.Keys.Order(StringComparer.Ordinal)));
        using var play = new ModPlaying(ModPlaying.NewGame);
        string water = LookOf(Begin(play, WaterRoom, WaterEntry)).Shader.Code, hot = LookOf(Begin(play, LavaRoom, LavaEntry)).Shader.Code;
        foreach ((string name, string piece) in offered)
        {
            string text = OwnTextOf(piece);
            Expect.Equal(name != "hot_liquid", water.ReplaceLineEndings("\n").Contains(text, StringComparison.Ordinal), $"the game's water holds {name}");
            Expect.Equal(name != "water_body", hot.ReplaceLineEndings("\n").Contains(text, StringComparison.Ordinal), $"the game's lava and acid hold {name}");
        }
    }

    /// <summary>The acid is lit halfway toward green at half strength, and the lava as it was.</summary>
    [Check]
    public void TheAcidIsLitHalfwayTowardGreenAtHalfStrengthAndTheLavaAsItWas()
    {
        foreach ((string scene, string entry) in Liquids.Skip(1))
        {
            using var play = new ModPlaying(ModPlaying.NewGame);
            LitByItsLamps(play, scene, entry);
        }
    }

    /// <summary>Play goes the same with the liquids' looks shown and with the 3D effects, and so the looks, off.</summary>
    [Check]
    public void PlayGoesTheSameWithTheLiquidsLooksOff()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            using ModPlaying shown = new(ModPlaying.NewGame), off = new(ModPlaying.NewGame);
            string with = Went(shown, shown.Enter(scene, entry));
            Room room = off.Enter(scene, entry);
            off.ShownWith(static display => display.Effects3D = false);
            Expect.Equal(with, Went(off, room), $"play in {scene}");
        }
    }
}
