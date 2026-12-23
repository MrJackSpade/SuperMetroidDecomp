using Engine.Actors;
using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Game.Effects;
using Game.Settings;
using Godot;
using Rebirth.Values;

namespace Game.Tests;

/// <summary>
/// SOFT FLASHES (<see cref="DisplaySettings.SoftFlashes"/>, #5311): off until set and kept with the options; with it off the
/// game's lights that flash and a room's colour effects show what they want at once, as they did before it was; with it on
/// each moves by a fifth of its peak an update at most, once an update: the Landing Site's lightning, a power bomb's light,
/// the Wrecked Ship's sparks, a hyper shot's rainbow, in depth and drawn as its picture, and Samus's body glowing with it.
/// </summary>
public sealed class SoftFlashesChecks
{
    /// <summary>A little over float's rounding, for the bound of a fifth.</summary>
    private const float Slack = 1e-4f;

    /// <summary>The setting is off by default, and on or off as it was saved once the options file is read again.</summary>
    [Check]
    public void SoftFlashesAreOffUntilSetAndKeptInTheOptionsFile()
    {
        Expect.False(new ConfigurationRoot([], SettingNames.Now).Get<DisplaySettings>().SoftFlashes, "SOFT FLASHES is off by default");
        using var assets = new Engine.Tests.Content.TempAssets();
        string file = Path.Combine(assets.Folder, "options.json");
        foreach (bool on in new[] { true, false })
        {
            Options options = Options.Load(file, new Dictionary<string, List<string>>());
            options.ConfigurationOf(SettingNames.Now).Update<DisplaySettings>(display => display with { SoftFlashes = on });
            options.Save();
            Options read = Options.Load(file, new Dictionary<string, List<string>>());
            Expect.Equal(on, read.ConfigurationOf(SettingNames.Now).Get<DisplaySettings>().SoftFlashes);
        }
    }

    /// <summary>The light of a game in play softens flashes from as the setting is shown on, and no more once it is shown off.</summary>
    [Check]
    public void TheWorldsLightSoftensFlashesAsTheSettingIsShown()
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is Engine.Core.PlayingMode);
        Expect.False(play.Session.Light.SoftensFlashes, "flashes are not softened by default");
        Soften(play, on: true);
        Expect.True(play.Session.Light.SoftensFlashes, "flashes are softened with SOFT FLASHES on");
        Soften(play, on: false);
        Expect.False(play.Session.Light.SoftensFlashes, "and not once it is off again");
    }

    /// <summary>With the setting off, whatever colours the Landing Site's lightning shows are exactly those of one of its steps.</summary>
    [Check]
    public void WithoutSoftFlashesTheLightningShowsEachOfItsStepsAtOnceAndNothingBetween()
    {
        (IReadOnlyList<IReadOnlyList<ColourSwap>> steps, IReadOnlyList<(int Update, ColourSwap[] Swaps)> shown) = Lightning(soft: false);
        Expect.True(shown.Count >= 2, $"the lightning flashes within the updates watched: it was shown {shown.Count} times");
        foreach ((int update, ColourSwap[] swaps) in shown)
            Expect.True(steps.Any(step => step.SequenceEqual(swaps)), $"on update {update} it shows colours none of its steps has");
    }

    /// <summary>With the setting on, the lightning shows colours between its steps too, is shown at most once an update, and no channel of any colour moves by more than a fifth from one showing to the next.</summary>
    [Check]
    public void WithSoftFlashesTheLightningNearsEachStepAFifthOfAChannelOnceAnUpdate()
    {
        (IReadOnlyList<IReadOnlyList<ColourSwap>> steps, IReadOnlyList<(int Update, ColourSwap[] Swaps)> shown) = Lightning(soft: true);
        Expect.True(shown.Count >= 2, $"the lightning flashes within the updates watched: it was shown {shown.Count} times");
        Expect.True(shown.Any(call => !steps.Any(step => step.SequenceEqual(call.Swaps))), "it shows colours between its steps");
        for (int at = 1; at < shown.Count; at++)
        {
            Expect.True(shown[at].Update > shown[at - 1].Update, $"it is shown twice on update {shown[at].Update}");
            var before = shown[at - 1].Swaps.ToDictionary(swap => (swap.From, swap.Region), swap => swap.To);
            var now = shown[at].Swaps.ToDictionary(swap => (swap.From, swap.Region), swap => swap.To);
            foreach ((Color From, int Region) key in before.Keys.Union(now.Keys))
            {
                Color was = before.GetValueOrDefault(key, key.From), shows = now.GetValueOrDefault(key, key.From);
                float moved = Math.Max(Math.Max(Math.Abs(shows.R - was.R), Math.Abs(shows.G - was.G)), Math.Max(Math.Abs(shows.B - was.B), Math.Abs(shows.A - was.A)));
                Expect.True(moved <= SoftFlashes.MostChange + Slack, $"on update {shown[at].Update} {key.From} went from {was} to {shows}");
            }
        }
    }

    /// <summary>The light of a power bomb's explosion jumps by more than a fifth of its strongest in some update with the setting off, and in none with it on, where it is still shown.</summary>
    [Check]
    public void WithoutSoftFlashesAPowerBombsLightComesOnAtOnceAndWithThemMovesAFifthOfItsStrongestAnUpdate()
    {
        IReadOnlyList<float> sharp = PowerBombLight(play => Soften(play, on: false), out float strongest);
        Expect.True(Steps(sharp).Max() > strongest * SoftFlashes.MostChange + Slack, "without SOFT FLASHES its light comes on at once");
        IReadOnlyList<float> soft = PowerBombLight(play => Soften(play, on: true), out _);
        Expect.True(soft.Max() > 0, "with SOFT FLASHES its light is shown");
        Expect.True(Steps(soft).Max() <= strongest * SoftFlashes.MostChange + Slack, $"with SOFT FLASHES it moved {Steps(soft).Max()} in an update, more than a fifth of {strongest}");
    }

    /// <summary>The lights of the Wrecked Ship's sparks jump by more than a fifth of their strength in some update with the setting off, and in none with it on; they are shown either way.</summary>
    [Check]
    public void WithoutSoftFlashesTheWreckedShipsSparksFlickerAndWithThemMoveAFifthOfTheirStrengthAnUpdate()
    {
        (float Largest, int Lights) sharp = SparkLights(soft: false);
        Expect.True(sharp.Lights > 0, "a spark's light is shown");
        Expect.True(sharp.Largest > 1, "without SOFT FLASHES a spark's light moves more than a fifth of its strength in an update");
        (float Largest, int Lights) soft = SparkLights(soft: true);
        Expect.True(soft.Lights > 0, "a spark's light is shown");
        Expect.True(soft.Largest <= 1 + Slack, $"with SOFT FLASHES a spark's light moved {soft.Largest} fifths of its strength in an update");
    }

    /// <summary>
    /// Drawn in depth or as its picture, the colour of a hyper shot's light and of Samus's body's jumps by more than a fifth
    /// of a channel with the setting off; with it on neither their colours nor their strengths move by more than a fifth.
    /// </summary>
    [Check]
    public void WithoutSoftFlashesAHyperShotsRainbowAndHerBodysJumpAndWithThemMoveAFifthOfAChannelAnUpdate()
    {
        foreach (bool inDepth in new[] { true, false })
        {
            Rainbow sharp = HyperShot(soft: false, inDepth);
            Expect.True(sharp.ShotColour > SoftFlashes.MostChange + Slack, $"without SOFT FLASHES the shot's light jumps ({(inDepth ? "in depth" : "as its picture")})");
            Expect.True(sharp.BodyColour > SoftFlashes.MostChange + Slack, "without SOFT FLASHES her body's light jumps");
            Rainbow soft = HyperShot(soft: true, inDepth);
            Expect.True(soft.ShotColour <= SoftFlashes.MostChange + Slack, $"with SOFT FLASHES the shot's light moved {soft.ShotColour} of a channel in an update ({(inDepth ? "in depth" : "as its picture")})");
            Expect.True(soft.ShotEnergy <= 1 + Slack, $"with SOFT FLASHES the shot's light moved {soft.ShotEnergy} fifths of its strength in an update");
            Expect.True(soft.BodyColour <= SoftFlashes.MostChange + Slack, $"with SOFT FLASHES her body's light moved {soft.BodyColour} of a channel in an update");
            Expect.True(soft.BodyEnergy <= 1 + Slack, $"with SOFT FLASHES her body's light moved {soft.BodyEnergy} fifths of its strength in an update");
        }
    }

    /// <summary>Sets SOFT FLASHES <paramref name="on"/> or off and shows the settings at once, as the options menu does.</summary>
    /// <param name="play">The game whose setting it is.</param>
    /// <param name="on">Whether flashes are to be softened.</param>
    private static void Soften(ModPlaying play, bool on)
    {
        play.Session.Configuration.Update<DisplaySettings>(display => display with { SoftFlashes = on });
        ShownSettings.Apply(play.Session);
    }

    /// <summary>How far each value of <paramref name="values"/> is from the one before it, the first from none.</summary>
    /// <param name="values">A light's strength on each update, in order.</param>
    private static IEnumerable<float> Steps(IReadOnlyList<float> values) => values.Select((value, at) => Math.Abs(value - (at == 0 ? 0 : values[at - 1])));

    /// <summary>
    /// The Landing Site's lightning, watched with SOFT FLASHES <paramref name="soft"/> or not from as the room comes in: the
    /// colours of each of its steps, and what it shows on each update it is shown, each colour changed and what it is shown as.
    /// </summary>
    /// <param name="soft">Whether flashes are softened, from before the room is entered; it is watched for 300 updates.</param>
    private static (IReadOnlyList<IReadOnlyList<ColourSwap>> Steps, IReadOnlyList<(int Update, ColourSwap[] Swaps)> Shown) Lightning(bool soft)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is Engine.Core.PlayingMode);
        Soften(play, soft);
        Room room = play.Enter("rooms/crateria/landing_site.room", "AtGunship");
        ColourEffect lightning = room.GetChildren().OfType<ColourEffect>().FirstOrDefault(effect => effect.IsActive && effect.StepsFile.Contains("crateria_lightning", StringComparison.Ordinal))
            ?? throw new CheckFailedException("the Landing Site's lightning runs");
        var sky = new ShownColours();
        lightning.ShowOn(sky);
        ColourStepsData data = room.Content.Data<ColourStepsData>(lightning.StepsFile);
        IReadOnlyList<ColourSwap>[] steps = [.. data.Steps.Select(step => (IReadOnlyList<ColourSwap>)[.. ColourChange.From(step.Colours).On(sky)])];
        for (int update = 1; update <= 300; update++)
        {
            sky.Update = update;
            play.Run(1);
        }

        return (steps, sky.Shown);
    }

    /// <summary>
    /// The strength of a power bomb's light on each update from as it is laid in the long hall until it is gone, with
    /// <paramref name="set"/> done first, a frame drawn twice each update; and its strongest.
    /// </summary>
    /// <param name="set">Sets the game up before the bomb is laid, once Samus is in the hall with all her equipment.</param>
    /// <param name="strongest">The strength the light may reach, at the share every light is given.</param>
    /// <returns>Its strength on each update it was drawn on, 0 where it was out; a second drawing in an update that moved it fails the check.</returns>
    private static IReadOnlyList<float> PowerBombLight(Action<ModPlaying> set, out float strongest)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Enter("rooms/crateria/statues_hallway.room", "ToGreenPiratesShaft");
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        set(play);
        play.Run(2);
        strongest = 3.2f * play.Session.Light.Given;
        var samus = (Samus)play.Session.Player;
        PowerBomb bomb = Glitches.Captures.LayPowerBomb(samus, samus.Position);
        var shown = new List<float>();
        for (int update = 0; update < 600 && GodotObject.IsInstanceValid(bomb) && bomb.IsInsideTree(); update++)
        {
            play.Session.Step(GameInput.None);
            play.Session.DrawLooks();
            if (!GodotObject.IsInstanceValid(bomb) || bomb.GetChildren().OfType<PowerBombInDepth>().SingleOrDefault() is not { } drawn)
                break;
            var light = drawn.GetNode<PointLight2D>("Light");
            float energy = light.Enabled ? light.Energy : 0;
            play.Session.DrawLooks();
            Expect.Equal(energy, light.Enabled ? light.Energy : 0);
            shown.Add(energy);
        }

        Expect.True(shown.Count > 0, "the bomb's explosion is drawn");
        return shown;
    }

    /// <summary>
    /// The Wrecked Ship's sparks in Electric Death with its power back, SOFT FLASHES <paramref name="soft"/> or not: the most
    /// any spark's light moved in an update, in fifths of its strength, and how many sparks' lights were shown.
    /// </summary>
    /// <param name="soft">Whether flashes are softened; if so each update is drawn twice, and the second drawing may move nothing.</param>
    private static (float Largest, int Lights) SparkLights(bool soft)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is Engine.Core.PlayingMode);
        play.Session.Progress.Record(Game.Data.Bosses.Defeated(Game.Data.Bosses.Phantoon));
        Soften(play, soft);
        play.Enter("rooms/wrecked_ship/electric_death.room", "ToWreckedShipEnergyTank");
        var was = new Dictionary<PointLight2D, float>();
        float largest = 0;
        for (int update = 0; update < 180; update++)
        {
            play.Session.Step(GameInput.None);
            play.Session.DrawLooks();
            Expect.True(play.Session.Mode is Engine.Core.PlayingMode, $"play goes on, under {play.Session.Mode.GetType().Name}");
            var now = new Dictionary<PointLight2D, float>();
            // The shots in depth hold the sparks' lights, and nothing else with nothing fired.
            foreach (PointLight2D light in Looks.ShotsInDepthLookChecks.DepthOf(play).GetChildren().OfType<PointLight2D>())
            {
                float energy = light.Enabled ? light.Energy : 0;
                if (energy <= 0 && !was.ContainsKey(light))
                    continue;
                float fifth = (light.TextureScale > 0.5f ? 2.6f : 1.5f) * play.Session.Light.Given * SoftFlashes.MostChange;
                largest = Math.Max(largest, Math.Abs(energy - was.GetValueOrDefault(light)) / fifth);
                now[light] = energy;
            }

            if (soft)
            {
                play.Session.DrawLooks();
                foreach ((PointLight2D light, float energy) in now)
                    Expect.Equal(energy, light.Enabled ? light.Energy : 0);
            }

            foreach (PointLight2D light in now.Keys)
                was[light] = now[light];
        }

        return (largest, was.Count);
    }

    /// <summary>
    /// The most a hyper shot's light and her body's light moved in an update: its colour in a channel's share, and its
    /// strength in fifths of its strongest.
    /// </summary>
    /// <param name="ShotColour">The most any channel of the shot's light's colour moved, 1 being a whole channel.</param>
    /// <param name="ShotEnergy">The most the shot's light's strength moved, 1 being a fifth of its strongest.</param>
    /// <param name="BodyColour">The same of her body's light's colour.</param>
    /// <param name="BodyEnergy">The same of her body's light's strength.</param>
    private sealed record Rainbow(float ShotColour, float ShotEnergy, float BodyColour, float BodyEnergy);

    /// <summary>
    /// A hyper shot fired along the long hall, SOFT FLASHES <paramref name="soft"/> or not, drawn in depth or as its own
    /// picture glowing (<paramref name="inDepth"/>): how much its light and her body's moved from update to update.
    /// </summary>
    /// <param name="soft">Whether flashes are softened.</param>
    /// <param name="inDepth">Whether the 3D effects are on, and the shot is drawn in depth.</param>
    private static Rainbow HyperShot(bool soft, bool inDepth)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        Room room = play.Enter("rooms/crateria/statues_hallway.room", "ToGreenPiratesShaft");
        Game.Assists.TesterAssists.GrantEquipment(play.Session);
        DrainedState.GiveHyperBeam(play.Session.Player);
        play.Session.Configuration.Update<DisplaySettings>(display => display with { Effects3D = inDepth });
        Soften(play, soft);
        play.Run(2);
        play.Session.Step(new GameInput([GameAction.Attack], [GameAction.Attack]));
        var samus = (Samus)play.Session.Player;
        BodyGlow glow = samus.GetChildren(includeInternal: true).OfType<BodyGlow>().Single();
        PointLight2D body = glow.GetNode<PointLight2D>("Light");
        (Color Colour, float Energy)? shotWas = null, bodyWas = null;
        float shotColour = 0, shotEnergy = 0, bodyColour = 0, bodyEnergy = 0;
        int shotSeen = 0, bodySeen = 0;
        for (int update = 0; update < 40; update++)
        {
            play.Session.Step(GameInput.None);
            play.Session.DrawLooks();
            // What follows the game each frame drawn, as the frame is drawn: her body's glow, and the glow of a picture.
            glow._Process(0);
            foreach (SurfaceEmission shown in room.FindChildren("*", "", recursive: true, owned: false).OfType<SurfaceEmission>())
                shown._Process(0);
            if (ShotLight(play, room, inDepth) is ({ } shot, float strongest))
            {
                shotSeen++;
                if (shotWas is { } before)
                {
                    shotColour = Math.Max(shotColour, Channels(before.Colour, shot.Color));
                    shotEnergy = Math.Max(shotEnergy, Math.Abs(shot.Energy - before.Energy) / (strongest * SoftFlashes.MostChange));
                }

                shotWas = (shot.Color, shot.Energy);
            }
            else
            {
                shotWas = null;
            }

            if (body.Enabled)
            {
                bodySeen++;
                if (bodyWas is { } before)
                {
                    bodyColour = Math.Max(bodyColour, Channels(before.Colour, body.Color));
                    bodyEnergy = Math.Max(bodyEnergy, Math.Abs(body.Energy - before.Energy) / (3f * play.Session.Light.Given * SoftFlashes.MostChange));
                }

                bodyWas = (body.Color, body.Energy);
            }
            else
            {
                bodyWas = null;
            }
        }

        Expect.True(shotSeen > 2, $"the hyper shot's light is shown ({shotSeen} updates)");
        Expect.True(bodySeen > 2, $"her body's light is shown ({bodySeen} updates)");
        return new Rainbow(shotColour, shotEnergy, bodyColour, bodyEnergy);
    }

    /// <summary>
    /// The light of the hyper shot flying now, in depth or of its picture's glow, and its strongest: in depth as strong as it
    /// is, which is steady; of its glow, the glow's strength at the share every light is given. None while none is shown.
    /// </summary>
    /// <param name="play">The game being played.</param>
    /// <param name="room">The room the shot flies in, looked through for it.</param>
    /// <param name="inDepth">Whether the shot is drawn in depth, and its light is among those of the shots so drawn.</param>
    private static (PointLight2D Light, float Strongest)? ShotLight(ModPlaying play, Room room, bool inDepth)
    {
        if (room.GetChildren().OfType<Projectile>().FirstOrDefault(shot => shot.Settings.Timeline is { } timeline && timeline.Contains("/hyper_", StringComparison.Ordinal)) is not { } hyper)
            return null;
        if (inDepth)
            return Looks.ShotsInDepthLookChecks.DepthOf(play).GetChildren().OfType<PointLight2D>().FirstOrDefault(light => light.Enabled) is { } solid ? (solid, solid.Energy) : null;
        foreach (SurfaceEmission glow in hyper.GetChildren().OfType<SurfaceEmission>())
        {
            if (glow.GetChildren(includeInternal: true).OfType<PointLight2D>().FirstOrDefault(light => light.Enabled) is { } lit)
                return (lit, glow.Strength * play.Session.Light.Given);
        }

        return null;
    }

    /// <summary>The most any channel of <paramref name="to"/> is from <paramref name="from"/>.</summary>
    /// <param name="from">The colour on one update.</param>
    /// <param name="to">The colour on a later one; alpha is held against alpha too.</param>
    private static float Channels(Color from, Color to) =>
        Math.Max(Math.Max(Math.Abs(to.R - from.R), Math.Abs(to.G - from.G)), Math.Max(Math.Abs(to.B - from.B), Math.Abs(to.A - from.A)));

    /// <summary>Something shown a room's colours, which records what it is shown and on which update: it shows the pictures of every place.</summary>
    private sealed class ShownColours : IRecoloured
    {
        /// <summary>What <see cref="Shown"/> gives.</summary>
        private readonly List<(int Update, ColourSwap[] Swaps)> _shown = [];

        /// <summary>The update being played, which the check sets before each and which what is shown is recorded under.</summary>
        public int Update { get; set; }

        /// <summary>Everything shown so far, in order: the update, and each colour changed with what it is changed to.</summary>
        public IReadOnlyList<(int Update, ColourSwap[] Swaps)> Shown => _shown;

        /// <summary>Records what it is shown.</summary>
        /// <param name="source">What the recolouring is of, which is not looked at.</param>
        /// <param name="swaps">The colours changed; none for the colours as they are.</param>
        public void Recolour(string source, IReadOnlyList<ColourSwap> swaps) => _shown.Add((Update, [.. swaps]));

        /// <summary>Yes, so that every colour of every step is asked of it.</summary>
        /// <param name="place">The folder of pictures asked after.</param>
        public bool ShowsPicturesIn(string place) => true;
    }
}
