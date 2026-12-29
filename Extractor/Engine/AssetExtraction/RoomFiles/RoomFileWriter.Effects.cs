using System.Text.RegularExpressions;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// How a room's effect in the old code becomes its liquid and its room effects.
/// </summary>
/// <remarks>
/// The old code gives each version of a room one "effect": perhaps a liquid with a level, perhaps rain or fog or spores,
/// with the colour effects it starts. One of those colour effects is the heat that burns Samus, so a room that starts it
/// has heat. Each of the others that shows on the room's own pictures (rock that glows, lights, lightning) is a colour
/// effect placed in the room, in the order the old effect starts them. A room entered by certain doors shows a different
/// effect than by its others; what is placed for such an effect is present only when the room was entered at that door's
/// entry point.
/// </remarks>
internal sealed partial class RoomFileWriter
{
    /// <summary>A liquid that lies below the room all through (Liquid).</summary>
    internal const string LiquidKind = "liquid";

    /// <summary>An effect laid over the room (OverlayEffect).</summary>
    internal const string OverlayKind = "overlay_effect";

    /// <summary>What lies behind the room wavering with its water (BackdropWaveEffect).</summary>
    internal const string WaveKind = "backdrop_wave_effect";

    /// <summary>The Fireflea rooms' dark (FirefleaDarkness).</summary>
    internal const string DarknessKind = "fireflea_darkness";

    // The experiment of #3999: rain as falling drops, fog as drifting mist, a hot room's shimmer, and water's look.

    /// <summary>Rain as falling drops (ParticleRain).</summary>
    internal const string RainKind = "particle_rain";

    /// <summary>Fog as drifting mist (RealFog).</summary>
    internal const string FogKind = "real_fog";

    /// <summary>Spores falling as petals (FallingSpores).</summary>
    internal const string SporesKind = "falling_spores";

    /// <summary>The air shimmering over a hot room's liquid (HeatShimmer).</summary>
    internal const string ShimmerKind = "heat_shimmer";

    /// <summary>Water dripping from a ceiling where the cartridge drew drips as blocks (#4389; DrippingWater).</summary>
    internal const string DripsKind = "dripping_water";

    /// <summary>
    /// The glow of a hot room's rock, which the colour effects of its heat pulse (old names ending so, <see cref="HeatColours"/>)
    /// give off light from (HeatGlow).
    /// </summary>
    internal const string HeatGlowKind = "heat_glow";

    /// <summary>The endings of the names of the colour effects of a hot room's heat pulse.</summary>
    internal static IReadOnlyList<string> HeatColours { get; } = ["HeatGlow", "HeatPhase"];

    /// <summary>
    /// Colour effects whose colours glow, lighting nothing (the experiment of #3999): Mother Brain's room's flashing red lights,
    /// the green lights all over the Wrecked Ship's tiles once its power is back (the owner's, 2026-12-01), and the flashing
    /// red lights on the tubes in Red Brinstar's walls (#4386); in the statues' hallway that last effect is the pillars'
    /// lights, which throw their light too (<see cref="BeaconRoomsThrowing"/>).
    /// </summary>
    internal static IReadOnlyList<string> ShiningColours { get; } = ["TourianGlowingArkanoidBlocksAndRedOrbs", "WreckedShipGreenLights", "BeaconFlashing"];

    /// <summary>The colour effect of Tourian's throbbing red lights, which light the rooms about them outside Mother Brain's (#4337).</summary>
    internal const string TourianLights = "TourianGlowingArkanoidBlocksAndRedOrbs";

    /// <summary>
    /// The flashing red lights' effect, whose rooms where it throws light as it glows are <see cref="BeaconRoomsThrowing"/>.
    /// </summary>
    internal const string BeaconLights = "BeaconFlashing";

    /// <summary>
    /// The rooms where the flashing red lights throw light as they glow: the statues' hallway, whose pillars' red lights the
    /// owner asked to emit and throw (#4337); the tubes' lights elsewhere emit only (#4386).
    /// </summary>
    internal static IReadOnlyList<string> BeaconRoomsThrowing { get; } = ["StatuesHallway"];

    /// <summary>
    /// The colour effect of the throbbing blue star holes of Spore Spawn's room, which glow and throw a soft blue light about
    /// them (#4327).
    /// </summary>
    internal const string SporeHoles = "SporeSpawnBlueBackgroundSpores";

    /// <summary>Colour effects whose colours glow where, and while, they show red, lighting nothing: the escape's red flashes (#4284).</summary>
    internal static IReadOnlyList<string> RedFlashColours { get; } =
    [
        "TourianBackgroundRedFlashing", "TourianGeneralLevelRedFlashing", "TourianRedFlashingArkanoidBlocksAndRedOrbs", "OldTourianRedFlashing",
        "UpperCrateriaRedFlashing",
    ];

    /// <summary>A liquid of the room's own, with its look: water in depth, or lava or acid that boils (the experiment of #3999; RoomLiquid).</summary>
    internal const string RoomLiquidKind = "room_liquid";

    /// <summary>A colour effect on the room's own pictures (ColourEffect).</summary>
    internal const string ColoursKind = "colour_effect";

    /// <summary>What heat takes from Samus each update, in hundredths of a point of energy.</summary>
    private const int HeatDamage = 25;

    /// <summary>How far each size of tide carries a liquid's surface, and how fast it turns above and below where it lies.</summary>
    private static readonly Dictionary<LiquidTide, (int Reach, double Above, double Below)> Tides = new()
    {
        [LiquidTide.Small] = (8, 0.75, 1.125),
        [LiquidTide.Large] = (32, 0.5, 0.875),
    };

    /// <summary>The overlays the old code's kinds of effect are, by the name each is known by.</summary>
    private static readonly Dictionary<RoomFxType, string> Overlays = new()
    {
        [RoomFxType.Rain] = "rain",
        [RoomFxType.Fog] = "fog",
        [RoomFxType.Spores] = "spores",
    };

    /// <summary>The liquid each of the old code's kinds of effect fills a room with. The water of the statues' hall is water.</summary>
    private static readonly Dictionary<RoomFxType, string> Liquids = new()
    {
        [RoomFxType.Water] = "water",
        [RoomFxType.TourianEntranceStatue] = "water",
        [RoomFxType.Lava] = "lava",
        [RoomFxType.Acid] = "acid",
    };

    /// <summary>The liquids whose effect moves, and stirs the game's random number, though it has no level in the room.</summary>
    private static readonly HashSet<RoomFxType> Stirring = [RoomFxType.Lava, RoomFxType.Acid];

    /// <summary>
    /// What follows a liquid's name in the name of its type, by how the old code colours it: liquids of one kind that differ in
    /// colour are types of their own.
    /// </summary>
    private static readonly Dictionary<(string Liquid, RoomEffectTint Tint), string> Coloured = new()
    {
        [("water", RoomEffectTint.WaterAndAcid)] = "",
        [("water", RoomEffectTint.GreenMaridiaWater)] = "_green",
        [("water", RoomEffectTint.IndigoMaridiaWater)] = "_indigo",
        [("water", RoomEffectTint.PurpleMaridiaWater)] = "_purple",
        [("water", RoomEffectTint.TealMaridiaWater)] = "_teal",
        [("lava", RoomEffectTint.Lava)] = "",
        [("acid", RoomEffectTint.None)] = "",
        [("acid", RoomEffectTint.Lava)] = "_lava",
        [("acid", RoomEffectTint.WaterAndAcid)] = "_water",
    };

    /// <summary>
    /// Each of the old code's colour effects that shows on a room's own pictures, by name: those whose colours are the room's
    /// own (<see cref="ColourEffectRoomColourDefinitions.RoomColours"/>), with how each starts and what it watches.
    /// </summary>
    internal static IReadOnlyDictionary<string, ColourEffectDefinition> RoomColourEffects { get; } =
        Enum.GetValues<ColourEffectId>()
            .Where(effect => ColourEffectRoomColourDefinitions.RoomColours.Contains(ColourEffectAnimations.Definition(effect).Colours))
            .ToDictionary(effect => effect.ToString(), ColourEffectAnimations.Definition, StringComparer.Ordinal);

    /// <summary>One of the old code's colour effects on a room's own pictures, as the colour effect placed in the room.</summary>
    /// <param name="name">The colour effect, by its name in the old code.</param>
    /// <param name="context">What the room says of itself.</param>
    /// <exception cref="InvalidDataException">The effect starts, or watches something, in a way this does not know.</exception>
    internal static Placed ColourEffect(string name, RoomContext context)
    {
        ColourEffectDefinition old = RoomColourEffects[name];
        Placed placed = EffectAtCorner(ColoursKind, name)
            .With("effect_name", RoomJson.Snake(name))
            .With("steps_file", "colours/{graphics}/" + RoomJson.Snake(name) + ".json");
        RoomFields MiniBoss() => RoomJson.Fact(context.Boss("AreaMiniBoss") + "_defeated");
        if (old.Start == ColourEffectStart.SkippedOnceAreaMiniBossIsDead)
            placed.OnlyWhen = RoomJson.None([MiniBoss()]);
        else if (old.Start != ColourEffectStart.Plain)
            throw new InvalidDataException($"The colour effect {name} starts in a way this does not know: {old.Start}.");
        switch (old.Condition)
        {
            case ColourEffectCondition.EndsWhenAreaMiniBossDies:
                placed.With("ends_when", MiniBoss());
                break;
            case ColourEffectCondition.RestartsWhileSamusIsHigh high:
                placed.With("restarts_while", RoomJson.PlayerAbove(high.Height));
                break;
            case ColourEffectCondition.WatchesNothing:
                break;
            default:
                throw new InvalidDataException($"The colour effect {name} watches something this does not know: {old.Condition}.");
        }

        return placed;
    }

    /// <summary>What one of the old code's effects places.</summary>
    /// <param name="effect">The effect.</param>
    /// <param name="context">What the room says of itself.</param>
    /// <param name="toldSpeed">
    /// The speed a liquid with a level to go to and no speed of its own is given by whatever of the room tells it to go.
    /// </param>
    /// <exception cref="InvalidDataException">No liquid is known for the effect's kind in its colour.</exception>
    private static List<Placed> EffectThings(RoomEffectDefinition effect, RoomContext context, double? toldSpeed)
    {
        var placed = new List<Placed>();
        RoomFxType kind = effect.Type;
        if (Liquids.TryGetValue(kind, out string? liquid) && effect.LiquidStartLevel is int start)
        {
            int? target = effect.LiquidTargetLevel;
            if (!Coloured.TryGetValue((liquid, effect.Tint), out string? colour))
                throw new InvalidDataException($"No liquid is known for the effect {kind} coloured {effect.Tint}.");
            string name = liquid + colour;
            var water = effect.Liquid as RoomWater;

            // A liquid given a level to go to and no speed stays where it is, unless something of the room gives it a speed
            // as it tells it to go: then it waits where it is to be told.
            bool moves = target is not null && !effect.LiquidLevelSpeed.IsZero;
            // One that waits to be told to fall waits raised, as one that waits to be told to rise waits low.
            bool waits = target is not null && !moves && toldSpeed is not null;
            bool rises = (moves || waits) && target < start;
            bool falls = (moves || waits) && target > start;
            int low = falls ? target!.Value : start;
            int high = rises ? target!.Value : start;
            double speed = waits ? toldSpeed!.Value : Math.Abs((double)effect.LiquidLevelSpeed.Pixels);

            Placed thing = EffectAtCorner(RoomLiquidKind, "Liquid")
                .With(liquid == "water" ? "water_look" : "boiling_look", true)
                .With("type_file", $"liquids/{name}.json")
                .With("drifts", water is { SurfaceDrift: true } ? true : null)
                // Water held back from her until something of the room lets it in: the glass tube does, once it is broken.
                .With("held_back", water is { IgnoresSurfaceUntilEnabled: true } ? true : null)
                .With("low_surface", low != 0 ? low : null)
                .With("high_surface", high != 0 ? high : null)
                .With("starts_raised", falls ? true : null);
            if (rises || falls)
            {
                thing.With("move_speed", speed != 1 ? speed : null)
                    .With("move_delay", effect.LiquidMoveDelay != 0 ? effect.LiquidMoveDelay : null);
            }

            if (effect.Liquid is { } tidal && Tides.TryGetValue(tidal.Tide, out (int Reach, double Above, double Below) tide))
            {
                thing.With("tide_reach", tide.Reach != 0 ? tide.Reach : null)
                    .With("tide_turn_above", tide.Above != 0.75 ? tide.Above : null)
                    .With("tide_turn_below", tide.Below != 1.125 ? tide.Below : null);
            }

            // It sets off by itself as the room is set up: the old effect's step sets it waiting on its second pass, which a
            // door's passage makes before play begins.
            if ((rises || falls) && !waits)
                thing.With("sets_off_at_once", true);
            placed.Add(thing);
        }
        else if (Stirring.Contains(kind) && effect.LiquidStartLevel is null)
        {
            // Lava's or acid's effect with no level: the liquid is the room's, lying below it all through. Nothing is ever
            // under it and it is seen nowhere, but it moves, and the game's random number is stirred by its moves as by any
            // lava's: the old effect stirs the number whether or not it has a level (RoomFxOverlayState).
            string stirred = Liquids[kind];
            if (!Coloured.TryGetValue((stirred, effect.Tint), out string? colour))
                throw new InvalidDataException($"No liquid is known for the effect {kind} coloured {effect.Tint}.");
            placed.Add(EffectAtCorner(LiquidKind, "Liquid")
                .With("type_file", $"liquids/{stirred + colour}.json")
                .With("lies_below_room", true));
        }

        // What lies behind the room wavers with its water, or sways with the heat of its lava or acid, where the old effect
        // says so, whether or not any liquid is in sight. The statue's water moves the statue with that motion, not the
        // background.
        bool wavesBackdrops = effect.Liquid switch
        {
            RoomWater water => water.BackgroundWave,
            RoomLavaOrAcid hot => hot.Haze != HeatHazeDirection.None,
            _ => false,
        };
        if (wavesBackdrops && kind is RoomFxType.Lava or RoomFxType.Acid)
        {
            // The air shimmers over the heat, in place of the cartridge's swaying, which shows with the shimmer switched off.
            placed.Add(EffectAtCorner(ShimmerKind, "HeatShimmer")
                .With("effect_name", "heat_shimmer")
                .With("wave_file", "effects/backdrop_wave_heat.json"));
        }
        else if (wavesBackdrops && kind == RoomFxType.Water)
        {
            placed.Add(EffectAtCorner(WaveKind, "BackdropWave")
                .With("effect_name", "backdrop_wave")
                .With("wave_file", "effects/backdrop_wave_water.json"));
        }

        // The heat's burn is one of the old effect's colour effects, so it is held still with the room's colours.
        if (effect.ColourEffects.Contains(ColourEffectId.SamusInHeat))
        {
            placed.Add(EffectAtCorner(OverlayKind, "Heat")
                .With("effect_name", "heat")
                .With("damage_hundredths", HeatDamage)
                .With("among_colours", true));
        }

        if (kind == RoomFxType.Rain)
        {
            // Rain falls as drops, over the overlay's own pictures, shown with rain switched off.
            placed.Add(EffectAtCorner(RainKind, "Rain").With("effect_name", "rain").With("look_file", "effects/rain.json"));
        }
        else if (kind == RoomFxType.Fog)
        {
            // Fog drifts as the overlay's own look says.
            placed.Add(EffectAtCorner(FogKind, "Fog").With("effect_name", "fog").With("look_file", "effects/fog.json"));
        }
        else if (kind == RoomFxType.Spores)
        {
            // Spores fall as petals one by one, cut from the overlay's own pictures, its look the overlay's.
            placed.Add(EffectAtCorner(SporesKind, "Spores").With("effect_name", "spores").With("look_file", "effects/spores.json"));
        }
        else if (Overlays.TryGetValue(kind, out string? overlay))
        {
            placed.Add(EffectAtCorner(OverlayKind, kind.ToString())
                .With("effect_name", overlay)
                .With("look_file", $"effects/{overlay}.json"));
        }

        if (kind == RoomFxType.Fireflea)
            placed.Add(EffectAtCorner(DarknessKind, "Darkness").With("effect_name", "darkness"));

        // Its colour effects on the room's own pictures, in the order it starts them.
        placed.AddRange(effect.ColourEffects
            .Select(colourEffect => colourEffect.ToString())
            .Where(RoomColourEffects.ContainsKey)
            .Select(name => ColourEffect(name, context)));
        return placed;
    }

    /// <summary>What a version's effect places.</summary>
    /// <param name="state">The version, whose effect selection is placed.</param>
    /// <param name="context">What the room says of itself.</param>
    /// <param name="arrival">For one of the old code's doors, the entry point of the room it arrives at.</param>
    /// <param name="toldSpeed">As for <see cref="EffectThings"/>.</param>
    /// <exception cref="InvalidDataException">The version has no effect selection.</exception>
    internal static List<Placed> PlaceEffects(RoomStateSettings state, RoomContext context, Func<DoorDefinition, string> arrival, double? toldSpeed)
    {
        RoomFxSelection selection = state.Fx ?? throw new InvalidDataException($"The room state {state.Name} has no effect selection.");
        var placed = new List<Placed>();
        List<(string Point, RoomEffectDefinition Effect)> byDoor = [.. selection.DoorEffects.Select(doorEffect => (arrival(doorEffect.Door), doorEffect.Effect))];

        // A thing's own condition, if it has one, together with the way the room was entered.
        static RoomFields Also(Placed thing, RoomFields entered) => thing.OnlyWhen is null ? entered : RoomJson.All([thing.OnlyWhen, entered]);

        foreach ((string point, RoomEffectDefinition effect) in byDoor)
        {
            List<Placed> mine = EffectThings(effect, context, toldSpeed);
            foreach (Placed thing in mine)
                thing.OnlyWhen = Also(thing, RoomJson.EnteredAt(point));
            placed.AddRange(mine);
        }

        if (selection.Default is { } fallback)
        {
            List<Placed> mine = EffectThings(fallback, context, toldSpeed);
            if (byDoor.Count > 0)
            {
                foreach (Placed thing in mine)
                    thing.OnlyWhen = Also(thing, RoomJson.None(byDoor.Select(door => RoomJson.EnteredAt(door.Point))));
            }

            placed.AddRange(mine);
        }

        return placed;
    }

    /// <summary>A thing of a kind that is no enemy, standing at the room's corner, as each of a room's effects does.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="name">The name it is given.</param>
    private static Placed EffectAtCorner(string kind, string name)
    {
        Placed placed = Placed.Kinded(kind, name);
        placed.At = (0, 0);
        placed.Enemy = false;
        return placed;
    }

    /// <summary>
    /// The Chozo statues built of tiles (the experiment of #3999): the common tiles 69-73 and 100-102, mirrored or not, in every
    /// area's set but Ceres's, whose own tiles of those numbers are other things; the extractor shares the Wrecked Ship's as
    /// the Bowling Alley's Chozo. Light falls on them through and through, as on a thing standing in the room, not as on rock.
    /// </summary>
    internal static Regex StatueTile { get; } =
        new(@"^tiles/((?!ceres|blue_ceres|white_ceres|shared)[^/]+/(69|70|71|72|73|100|101|102)(_h)?(_v)?|shared/bowling_alley_chozo_[a-z_]+)\.png$");

    /// <summary>
    /// Glass, the one thing that stops Samus and lets light through (the owner's, 2026-12-05, #4558: "nothing that blocks samus
    /// should allow light _out the other side_", save "the noob tube glass" and "The wrecked ship has glass domes as well.
    /// Those should let light pass through. Baiscally only glass because... glass"): Maridia's glass tube, its top and its
    /// bottom, and the Wrecked Ship's glass domes, as the ship has them with its power off and on; and the clear picture of a
    /// cell that is a thing of glass placed in the room.
    /// </summary>
    internal static Regex GlassTile { get; } =
        new(@"^tiles/(?:clear_glass|(?:sandless|sandy)_maridia/(?:806|807|808|809|810|862|863)"
            + @"|wrecked_ship_power_o(?:n|ff)/(?:350|351|382|383|458|459))(?:_[^/]*)?\.png$");
}
