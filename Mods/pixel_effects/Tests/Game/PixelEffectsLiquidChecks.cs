using System.Text.RegularExpressions;
using Engine.Actors;
using Engine.Content;
using Engine.Looks;
using Engine.Tests;
using Engine.World;
using Engine.World.Effects;
using Game.Effects;
using Godot;
using static Game.Tests.LiquidRuns;

namespace Game.Tests.Mods.PixelEffects;

/// <summary>
/// The project's mod Pixel Effects beside the game's own water, lava and acid (<c>looks/liquids</c>, #5478): but for the moving
/// surface, which is the mod's alone, each is drawn as the game draws it, once, from the game's own parts, and none of it is read
/// by play.
/// </summary>
public sealed class PixelEffectsLiquidChecks
{
    /// <summary>With no mod her splashes and the enemies' are, on every update, those the mod throws.</summary>
    [Check]
    public void HerSplashesAndTheEnemiesAreThrownWithNoModAsTheModThrowsThemOnEveryUpdate()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            string[] mods, games;
            using (var modded = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
                mods = Splashing(modded, scene, entry, room => RingsOf(ModsOf(room)));
            using (var play = new ModPlaying(ModPlaying.NewGame))
                games = Splashing(play, scene, entry, room => RingsOf(LookOf(room)));
            Expect.True(ThrownIn(mods[^1]).Length >= 2, $"the mod throws splashes in {scene}: {mods[^1]}");
            for (int update = 0; update < mods.Length; update++)
                Expect.Equal(games[update], mods[update], $"the splashes on update {update} in {scene}");
        }
    }

    /// <summary>With the mod on her breath's bubbles are still the game's own.</summary>
    [Check]
    public void HerBreathsBubblesAreTheGamesWithTheModOn()
    {
        using ModPlaying play = Modded();
        BreathesAsThePullRequestHasIt(play);
    }

    /// <summary>With no mod her way under the water is, on every update, the one the mod lays.</summary>
    [Check]
    public void HerWayUnderTheWaterIsLaidWithNoModAsTheModLaysItOnEveryUpdate()
    {
        string[] mods, games;
        using (var modded = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
            mods = Swimming(modded, ModsOf);
        using (var play = new ModPlaying(ModPlaying.NewGame))
            games = Swimming(play, LookOf);
        for (int update = 0; update < mods.Length; update++)
            Expect.Equal(mods[update], games[update], $"her way on update {update}");
    }

    /// <summary>With no mod the shader of lava and acid is given, on every update, what the mod gives its own.</summary>
    [Check]
    public void LavaAndAcidAreGivenTheSameWithNoModAsTheModGivesThemOnEveryUpdate()
    {
        foreach ((string scene, string entry) in Liquids.Skip(1))
        {
            string[] mods, games;
            using (var modded = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects")))
                mods = Splashing(modded, scene, entry, room => GivenTo(ModsOf(room)));
            using (var play = new ModPlaying(ModPlaying.NewGame))
                games = Splashing(play, scene, entry, static room => GivenTo(LookOf(room)));
            for (int update = 0; update < mods.Length; update++)
                Expect.Equal(mods[update], games[update], $"on update {update} in {scene}");
        }
    }

    /// <summary>The mod's shader draws by the splashes, the way and the bodies its look is told, which are those told with no mod.</summary>
    [Check]
    public void TheLookIsToldWithTheModOnWhatItIsWithNoModAndDrawsByIt()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            using ModPlaying modded = Modded(), play = new(ModPlaying.NewGame);
            Expect.Equal(Told(play, scene, entry, LookOf), Told(modded, scene, entry, ModsOf), $"what a look is told in {scene}");
        }
    }

    /// <summary>The mod's code watches nothing go through the liquid itself: it takes what the game tells it.</summary>
    [Check]
    public void TheModsCodeWatchesNothingGoThroughTheLiquidAndTakesWhatItIsTold()
    {
        string code = File.ReadAllText(RepositoryFolder.Of("Mods", "pixel_effects", "Release", "looks", "liquids", "liquids.luau"));
        foreach (string told in new[] { "liquid:splashes()", "liquid:splashes_until()", "liquid:splashing()", "liquid:drops()", "liquid:bodies()", "liquid:way()", "liquid:way_until()" })
            Expect.True(code.Contains(told, StringComparison.Ordinal), $"it takes {told}");

        // It asks where no enemy is and not how she moves, keeps nothing of where a body was, and works out no splash's drops.
        foreach (string own in new[] { ":enemies()", ":position()", ":speed()", "feet_were", "head_was", "waded", "swum", "bit32", "liquid_surface" })
            Expect.False(code.Contains(own, StringComparison.Ordinal), $"it holds no {own}");
    }

    /// <summary>The mod's shader takes in the parts of the liquids the engine offers, and declares nothing they do.</summary>
    [Check]
    public void TheModsShaderHoldsNoCopyOfTheGamesPartsAndTakesThemIn()
    {
        string own = File.ReadAllText(RepositoryFolder.Of("Mods", "pixel_effects", "Release", "looks", "liquids", "liquid.gdshader"));
        IReadOnlyDictionary<string, string> offered = Engine.World.Effects.LiquidParts.All;
        Expect.True(own.Contains("#include \"look:water_body\"", StringComparison.Ordinal) && own.Contains("#include \"look:hot_liquid\"", StringComparison.Ordinal), "it takes in the water and lava and acid");

        // What each part declares, its shader declares nowhere itself.
        var declares = new Regex(@"^(?:uniform )?(?:const )?(?:void|float|bool|vec[234]) (\w+)(?=\(| [=:;]|;)", RegexOptions.Multiline);
        string[] games = [.. offered.Values.SelectMany(piece => declares.Matches(piece.ReplaceLineEndings("\n"))).Select(static match => match.Groups[1].Value).Distinct()];
        Expect.True(games.Length > 100 && games.Contains("splash_at") && games.Contains("fumes") && games.Contains("trail31") && games.Contains("water_body"), $"the parts declare {string.Join(" ", games)}");
        Expect.Equal("", string.Join(" ", declares.Matches(own.ReplaceLineEndings("\n")).Select(static match => match.Groups[1].Value).Intersect(games)));

        // Its shader in a room holds the text of each: the one source.
        using var modded = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        string mods = ((ShaderMaterial)ModsPen(Begin(modded, WaterRoom, WaterEntry)).Material).Shader.Code;
        foreach ((string name, string piece) in offered)
            Expect.True(mods.ReplaceLineEndings("\n").Contains(OwnTextOf(piece), StringComparison.Ordinal), $"the mod's shader holds {name}");
    }

    /// <summary>With the mod on the game's lamps light the lava and the acid as ever, and the mod lights none.</summary>
    [Check]
    public void TheLampsOverLavaAndAcidAreTheGamesAloneWithTheModOn()
    {
        foreach ((string scene, string entry) in Liquids.Skip(1))
        {
            using ModPlaying play = Modded();
            Room room = LitByItsLamps(play, scene, entry);
            Expect.Equal(0, ModsPen(room).GetChildren().OfType<PointLight2D>().Count(static light => light.Enabled), "the mod lights none");
        }
    }

    /// <summary>With the mod on, neither the cartridge's splash and liquid nor the game's own look of it shows beside the mod's.</summary>
    [Check]
    public void WithTheModOnTheGameDrawsNoLiquidOrSplashBesideTheMods()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
            Room room = Begin(play, scene, entry);
            Dive(play, room);
            Expect.False(SplashOf(room).ShowsOwnPicture, "the cartridge's splash is not shown");
            Expect.False(room.GetNode<Liquid>("Liquid").Visible, "nor its liquid");
            Expect.False(scene == WaterRoom ? room.GetNode<RealWater>("WaterLook").Visible : room.GetNode<BoilingLiquid>("BoilingLook").GetNode<Node2D>("Drawn").Visible, "nor the game's own of it");
            Expect.Equal(0, Thrown(LookOf(room)), "which throws no splash");
            Expect.True(RingsOf((ShaderMaterial)ModsPen(room).Material).Split('\n').Any(static ring => !ring.StartsWith("(0, 0, 0, 0)", StringComparison.Ordinal)), "the mod throws it");
        }
    }

    /// <summary>
    /// The shaders of the liquid's moving surface and the sand's lift hold no local array (which Adreno drivers misread, #5741)
    /// and no raw <c>tanh</c> (which can overflow <c>exp(2x)</c> to <c>NaN</c> on 16-bit floats, turning open liquid black).
    /// </summary>
    [Check]
    public void TheSurfaceAndLiftShadersHoldNoLocalArrayOrRawTanh()
    {
        var comments = new Regex(@"//[^\n]*|/\*[\s\S]*?\*/");
        var array = new Regex(@"\b(?:bool|u?int|float|[biu]?vec[234]|mat[234])(?:\s+\w+)?\s*\[");
        var rawTanh = new Regex(@"\btanh\s*\(");
        foreach (string path in new[] { "looks/liquids/surface.gdshader", "looks/sand/lift.gdshader" })
        {
            string code = comments.Replace(File.ReadAllText(RepositoryFolder.Of("Mods", "pixel_effects", "Release", path)), "");
            Expect.Equal("", array.Match(code).Value, $"{path} holds no local array");
            Expect.Equal("", rawTanh.Match(code).Value, $"{path} holds no raw tanh");
        }
    }

    /// <summary>Play goes the same with the mod on and off.</summary>
    [Check]
    public void PlayGoesTheSameWithTheModOnAndOff()
    {
        foreach ((string scene, string entry) in Liquids)
        {
            using ModPlaying modded = Modded(), play = new(ModPlaying.NewGame);
            Expect.Equal(Went(play, play.Enter(scene, entry)), Went(modded, modded.Enter(scene, entry)), $"play in {scene}");
        }
    }

    /// <summary>A new game begun with the mod on.</summary>
    private static ModPlaying Modded() => new(ModPlaying.NewGame, new ProjectMod("pixel_effects"));

    /// <summary>The shader the mod draws the liquid of <paramref name="room"/> with.</summary>
    private static ShaderMaterial ModsOf(Room room) => (ShaderMaterial)ModsPen(room).Material;

    /// <summary>The pen the mod's look draws the liquid with.</summary>
    private static LookPen ModsPen(Room room) =>
        ShownLook.In(room, "looks/liquids/look.json").Pen("liquid");
}
