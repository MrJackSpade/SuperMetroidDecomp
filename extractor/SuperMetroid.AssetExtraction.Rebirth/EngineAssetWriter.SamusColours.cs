using System.Text.Json.Nodes;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Colours;
using G = SuperMetroid.Core.Samus.Colours.SamusGlowSegment;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Samus's colours: every colouring the old game gives her as a change of the colours of her one set of pictures, and
/// every glow as the colourings it shows in turn with the updates each shows for.
/// </summary>
/// <remarks>
/// <code>
/// {
///   "starting": "suit_starting_0",
///   "suits": { "power": "suit_power_0", "varia": "suit_varia_0", "gravity": "suit_gravity_0" },
///   "hurt": "hurt_hurt_0",
///   "drain_flash": { "power": "speed_booster_power_3" },
///   "glows": { "stored_shine_power": { "steps": [ { "shade": "stored_shine_power_0", "updates": 1 } ], "loops_from": 0 } },
///   "shades": { "suit_power_0": { "samus/body": { "5a5a00": "734200" }, "samus/death": { "5a5a00": "734200" } } },
///   "cartridge": {
///     "shades": { "suit_varia_0": { "65": { "colour": "732100", "address": "9b9522" } } },
///     "pictured": { "samus/body/crystal_flash_left_pose_glow_0.png": [ "crystal_flash_body_0", "crystal_flash_bubble_0" ] },
///     "unpictured": "suit_power_0",
///     "frames": { "samus/body/standing_right_pose_main_0.png": [ [ 1, 0 ] ] }
///   }
/// }
/// </code>
/// A shade is named for the old colouring and its step. It lists, for the pictures of each place, the colours it
/// changes as <see cref="ShadeChange"/> writes them. A glow that "loops_from" a step goes back to it after its last,
/// and one that does not ends after its last.
/// <para>
/// "cartridge" is what the game needs to colour a sprite sheet made for the cartridge, which rewrites Samus's palettes in
/// it, as the cartridge so rewritten would show it (#4757). Its "shades" give every shade's colours as the cartridge
/// holds them: by the ink of her sheets it colours (sixteen to a palette row, her suit's row starting at 64), the colour,
/// and where the colour is read as it is from one of her palettes, the address of its word there. Its "pictured" names
/// the body pictures stored already coloured, each with the shades whose colours it shows, and its "unpictured" the
/// shade every other body picture is stored in the colours of. Its "frames" give, for every body picture, each pose and animation frame of the cartridge's that
/// draws it, by the cartridge's numbers: such a sheet names its images by those.
/// </para>
/// </remarks>
public sealed partial class EngineAssetWriter
{
    /// <summary>The folder her body's pictures are written under.</summary>
    private const string SamusBodyPlace = "samus/body";

    /// <summary>The folder the pictures of her suit breaking up are written under.</summary>
    private const string SamusDeathPlace = "samus/death";

    /// <summary>Writes her colours.</summary>
    /// <exception cref="InvalidDataException">A glow has a beat that shows no colouring.</exception>
    private void WriteSamusColours()
    {
        string deathSheet = SpriteSheetDefinitions.FileNames[SpriteSheetId.SamusDeath];
        string grappleSheet = SpriteSheetDefinitions.FileNames[SpriteSheetId.Grapple];
        var shades = new JsonObject();
        // The colouring each written shade is, by the name it is written under.
        var shadeNamed = new Dictionary<string, PictureShade>(StringComparer.Ordinal);

        // The name a colouring is written under; it is written the first time it is named. One laid over her beams'
        // colours (a crystal flash's) keeps the colours it sets as they are pictured: left out, her beams' colours
        // would show through it, black where the flash's bubble lies.
        string Shade(PictureShade shade, bool laidOver = false)
        {
            string name = $"{EngineSheets.FileName(shade.Effect)}_{shade.Step}";
            if (shades.ContainsKey(name))
                return name;
            var places = new Dictionary<string, IReadOnlyList<string>> { [SamusBodyPlace] = [SamusBodySheet] };
            if (_sheets.HasShade(SpriteFamily, deathSheet, shade.Key))
                places[SamusDeathPlace] = [deathSheet];

            // The grapple beam's own pictures are hers too, and take her colourings where their sheet has them.
            if (_sheets.HasShade(SpriteFamily, grappleSheet, shade.Key))
                places[SamusGrapplePlace] = [grappleSheet];

            // Her shots' pictures are hers too, and take her colourings where the sheet they were cut from has them.
            foreach (SuperMetroid.Core.Progression.SamusBeamCombination shotBeams in Enum.GetValues<SuperMetroid.Core.Progression.SamusBeamCombination>())
            {
                string shotSheet = SpriteSheetDefinitions.FileNames[ProjectileSheetFrames.For(shotBeams)];
                if (_sheets.HasShade(SpriteFamily, shotSheet, shade.Key))
                    places[$"samus/shots/{BeamsName(shotBeams)}/pictures"] = [shotSheet];
            }
            shades[name] = ShadeChange(shade.Key, SpriteFamily, places, keepsUnchanged: laidOver);
            shadeNamed.Add(name, shade);
            return name;
        }

        string SuitName(SamusSuit suit) => SamusSuits.Single(named => named.Suit == suit).Name;
        var glows = new SortedDictionary<string, JsonObject>(StringComparer.Ordinal);
        foreach ((G glow, Animation<G> animation) in SamusGlowAnimationDefinitions.Animations)
        {
            (List<IAnimationBeat<PictureShade, NoAnimationCue>> lead, List<IAnimationBeat<PictureShade, NoAnimationCue>>? cycle) =
                EngineTimelines.Played(SamusGlowAnimationDefinitions.Segments, animation);
            var steps = new JsonArray();
            bool laidOver = glow.Glow is SamusGlow.CrystalFlashBody or SamusGlow.CrystalFlashBubble;
            foreach (IAnimationBeat<PictureShade, NoAnimationCue> beat in lead.Concat(cycle ?? []))
            {
                if (beat is not AnimationBeat<PictureShade, NoAnimationCue>.Frame shown)
                    throw new InvalidDataException($"Samus's glow {glow} has a beat this does not know: {beat.GetType().Name}.");
                steps.Add(new JsonObject { ["shade"] = Shade(shown.Shown, laidOver), ["updates"] = shown.Duration });
            }

            var written = new JsonObject { ["steps"] = steps };
            if (cycle is not null)
                written["loops_from"] = lead.Count;
            glows.Add(EngineSheets.FileName(glow.Glow.ToString()) + (glow.Suit is { } suit ? "_" + SuitName(suit) : ""), written);
        }

        // Her suit coming to its colours as she appears where a saved game is taken up, in each suit: one of the old
        // game's colour effects, whose frames are colourings of her own pictures. It plays once through.
        foreach ((SamusSuit suit, SuperMetroid.Core.Fx.ColourEffects.ColourEffectId effect) in new[]
        {
            (SamusSuit.Power, SuperMetroid.Core.World.SavedGameAppearanceDefinitions.PowerSuitGlow),
            (SamusSuit.Varia, SuperMetroid.Core.World.SavedGameAppearanceDefinitions.VariaSuitGlow),
            (SamusSuit.Gravity, SuperMetroid.Core.World.SavedGameAppearanceDefinitions.GravitySuitGlow),
        })
        {
            var steps = new JsonArray();
            foreach ((PictureShade shade, int updates) in ColourFramesPlayedOnce(effect))
                steps.Add(new JsonObject { ["shade"] = Shade(shade), ["updates"] = updates });
            glows.Add("loading_" + SuitName(suit), new JsonObject { ["steps"] = steps });
        }

        var suits = new JsonObject();
        var drainFlash = new JsonObject();
        foreach ((string name, SamusSuit suit) in SamusSuits)
        {
            suits[name] = Shade(SamusShades.Suit(suit));
            drainFlash[name] = Shade(SamusShades.FullBodyCycle(SamusFullBodyCycleShades.SpeedBoostShade(suit)));
        }

        // Her beams' colours, for each set of beams she can have switched on, named as the old game names the set.
        var beams = new JsonObject();
        foreach (SuperMetroid.Core.Progression.SamusBeamCombination combination in Enum.GetValues<SuperMetroid.Core.Progression.SamusBeamCombination>())
            beams[EngineSheets.FileName(combination.ToString())] = Shade(SamusShades.Beam(combination));
        // Her death's colourings, step by step: her suit's in each suit, those of her body without the suit, and those
        // her beams' colours whiten through. Each changes the pictures of whichever of her sheets has it.
        string DeathShade(PictureShade shade)
        {
            string name = $"{EngineSheets.FileName(shade.Effect)}_{shade.Step}";
            if (shades.ContainsKey(name))
                return name;
            var places = new Dictionary<string, IReadOnlyList<string>>();
            if (_sheets.HasShade(SpriteFamily, SamusBodySheet, shade.Key))
                places[SamusBodyPlace] = [SamusBodySheet];
            if (_sheets.HasShade(SpriteFamily, deathSheet, shade.Key))
                places[SamusDeathPlace] = [deathSheet];
            if (places.Count == 0)
                throw new InvalidDataException($"Neither of Samus's sheets has the shade {shade.Key} of her death.");
            shades[name] = ShadeChange(shade.Key, SpriteFamily, places);
            shadeNamed.Add(name, shade);
            return name;
        }

        var deathSuits = new JsonObject();
        foreach ((string name, SamusSuit suit) in SamusSuits)
        {
            var steps = new JsonArray();
            foreach (SuperMetroid.Core.Samus.Death.SamusDeathShade step in SuperMetroid.Core.Samus.Death.SamusDeathShade.All)
                steps.Add(DeathShade(SamusShades.DeathSuit(suit, step)));
            deathSuits[name] = steps;
        }

        var deathSuitless = new JsonArray();
        foreach (SuperMetroid.Core.Samus.Death.SamusDeathShade step in SuperMetroid.Core.Samus.Death.SamusDeathShade.All)
            deathSuitless.Add(DeathShade(SamusShades.DeathSuitless(step)));
        var deathWhiteout = new JsonArray();
        foreach (SuperMetroid.Core.Samus.Death.SamusWhiteoutShade step in SuperMetroid.Core.Samus.Death.SamusWhiteoutShade.All)
            deathWhiteout.Add(DeathShade(SamusShades.DeathWhiteout(step)));

        string starting = Shade(SamusShades.StartingSuit);
        string startingBeams = Shade(SamusShades.StartingBeams);
        string hurt = Shade(SamusShades.Hurt(SamusHurtColorVariant.Hurt));
        var samus = SamusSheetInputs.Load(_cartridge);
        // The body pictures the sheet pictures already coloured, each with the shades it is pictured in.
        var pictured = new SortedDictionary<string, JsonArray>(StringComparer.Ordinal);
        foreach ((string frame, PictureShade[] colouring) in SamusBodySheetComposer.Colourings(samus))
        {
            string picture = SamusPicture(frame);
            if (picture.Length == 0)
                throw new InvalidDataException($"Samus's body frame {frame} is pictured coloured, but shows nothing.");
            var names = new JsonArray([.. colouring.Select(shade => (JsonNode)Shade(shade, laidOver: true))]);
            if (pictured.TryGetValue(picture, out JsonArray? other) && other.ToJsonString() != names.ToJsonString())
                throw new InvalidDataException($"Samus's body picture {picture} is pictured in two colourings.");
            pictured[picture] = names;
        }

        // The cartridge's pose and animation frame of every body frame each picture shows.
        var frames = new SortedDictionary<string, JsonArray>(StringComparer.Ordinal);
        foreach ((string frame, (int pose, int animationFrame)) in SamusBodySheetComposer.CartridgeFrames(samus))
        {
            string picture = SamusPicture(frame);
            if (picture.Length == 0)
                continue;
            if (!frames.TryGetValue(picture, out JsonArray? read))
                frames.Add(picture, read = []);
            read.Add(new JsonArray(pose, animationFrame));
        }
        var cartridge = new JsonObject
        {
            ["shades"] = CartridgeShades(samus.Readings, shadeNamed),
            ["pictured"] = new JsonObject([.. pictured.Select(entry => KeyValuePair.Create(entry.Key, (JsonNode?)entry.Value))]),
            ["unpictured"] = Shade(SamusShades.Suit(SamusSuit.Power)),
            ["frames"] = new JsonObject([.. frames.Select(entry => KeyValuePair.Create(entry.Key, (JsonNode?)entry.Value))]),
        };
        var glowsWritten = new JsonObject();
        foreach ((string name, JsonObject glow) in glows)
            glowsWritten[name] = glow;
        _tree.WriteData("samus/colours.json", new JsonObject
        {
            ["starting"] = starting,
            ["starting_beams"] = startingBeams,
            ["beams"] = beams,
            ["suits"] = suits,
            ["hurt"] = hurt,
            ["drain_flash"] = drainFlash,
            ["death"] = new JsonObject { ["suits"] = deathSuits, ["suitless"] = deathSuitless, ["whiteout"] = deathWhiteout },
            ["glows"] = glowsWritten,
            ["shades"] = shades,
            ["cartridge"] = cartridge,
        });
    }

    /// <summary>
    /// Each written shade's colours as the cartridge holds them (#4757): by the ink of her sheets it gives a colour, the
    /// colour and, where it is read as it is from one of her palettes, the address of its word there.
    /// </summary>
    /// <exception cref="InvalidDataException">A written shade is none of her sheets' shades.</exception>
    private static JsonObject CartridgeShades(IReadOnlyList<SamusShadeReading> readings, IReadOnlyDictionary<string, PictureShade> written)
    {
        var byShade = readings.ToDictionary(reading => reading.Shade.Shade);
        var shades = new JsonObject();
        foreach ((string name, PictureShade shade) in written.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            if (!byShade.TryGetValue(shade, out SamusShadeReading? reading))
                throw new InvalidDataException($"Samus's shade {name} is none of her sheets' shades.");
            var inks = new JsonObject();
            foreach ((int ink, RgbColor colour) in reading.Shade.InkColours)
            {
                var given = new JsonObject
                {
                    ["colour"] = ((colour.Red << 16) | (colour.Green << 8) | colour.Blue).ToString("x6", System.Globalization.CultureInfo.InvariantCulture),
                };
                if (reading.Addresses.TryGetValue(ink, out int address))
                    given["address"] = address.ToString("x6", System.Globalization.CultureInfo.InvariantCulture);
                inks[ink.ToString(System.Globalization.CultureInfo.InvariantCulture)] = given;
            }
            shades[name] = inks;
        }
        return shades;
    }
}
