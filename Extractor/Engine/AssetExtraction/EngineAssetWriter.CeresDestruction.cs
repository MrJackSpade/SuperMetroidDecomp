using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Frontend.CeresCinematics;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Ceres blowing up, and the gunship's flight down to Zebes.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes the destruction of Ceres: its data file and everything it names.</summary>
    private void WriteCeresDestruction()
    {
        const string folder = "cinematics/ceres_destruction";
        IntroCinematicArtwork artwork = IntroCinematic();
        var timelines = new Dictionary<string, TimelineData>(StringComparer.Ordinal);
        var places = new Dictionary<string, PlaceData>(StringComparer.Ordinal);

        // What drifts by the station: what the opening shows in space (#5567). The large asteroids have a drawing of their
        // own here on the cartridge, the same as the flight's pixel for pixel.
        foreach (CeresDestructionActorRole role in CeresDestructionActorDefinitions.DestructionSpawnOrder)
        {
            string name = Named(role);
            CeresAnimation animation = CeresDestructionActors.InitialActor(role).Animation;
            timelines[name] = ThingsInSpaceTheOpeningWrote[animation == CeresAnimation.DestructionLargeAsteroid ? CeresAnimation.LargeAsteroid : animation];
            places[name] = Place(artwork.CeresDestruction.DestructionActors[role].X, artwork.CeresDestruction.DestructionActors[role].Y);
        }

        // The blasts that break out over it, the small one's pictures shown by the one that comes again too (#5567).
        TimelineData[] small = CeresTimelines(
            [CeresExplosionDefinitions.InitialActor.Animation, CeresExplosionDefinitions.RepeatingActor.Animation],
            CeresSpriteColouring.Explosions, SpriteSheetId.CeresDestructionSprites, $"{folder}/small_explosion");
        (timelines["small_explosion"], timelines["repeating_small_explosion"]) = (small[0], small[1]);
        (string Name, CeresAnimation Animation)[] blasts =
        [
            ("large_explosion", CeresExplosionDefinitions.FinalWaveActor.Animation),
            ("station_blast", CeresExplosionDefinitions.StationBlastActor.Animation),
        ];
        foreach ((string name, CeresAnimation animation) in blasts)
            timelines[name] = CeresTimeline(animation, CeresSpriteColouring.Explosions, SpriteSheetId.CeresDestructionSprites, $"{folder}/{name}");

        // Zebes, its stars and its name.
        (string Name, ZebesRevealActorRole Role)[] revealed =
        [
            ("planet", ZebesRevealActorRole.Planet), ("stars_upper_left", ZebesRevealActorRole.StarsUpperLeft),
            ("stars_upper_right", ZebesRevealActorRole.StarsUpperRight), ("stars_lower_left", ZebesRevealActorRole.StarsLowerLeft),
            ("stars_lower_right", ZebesRevealActorRole.StarsLowerRight), ("title", ZebesRevealActorRole.Title),
            ("second_title", ZebesRevealActorRole.JapaneseSubtitle),
        ];
        // Zebes's name, and its name in Japanese, are white letters in a grey outline, a letter a cell: the outline is
        // the picture, and the letters are written over it (#4829), each name in a lettering of its own.
        var titleWords = new Dictionary<string, List<PlacedWordsData>>(StringComparer.Ordinal)
        {
            ["title"] = [], ["second_title"] = [],
        };
        var titleText = new Dictionary<string, WordArt>(StringComparer.Ordinal)
        {
            ["title"] = new(0, 0, 12, 2, "PLANET ZEBES", LetterInk.AllButDarkest, "ceres_destruction_planet_zebes", "ceres_title", Cells: true, ClearUnder: true),
            ["second_title"] = new(0, 0, 6, 2, "\u60D1\u661F\u30BC\u30FC\u30D9\u30B9", LetterInk.AllButDarkest,
                "ceres_destruction_planet_zebes_japanese", "ceres_title_japanese", Cells: true, ClearUnder: true),
        };
        foreach ((string name, ZebesRevealActorRole role) in revealed)
        {
            CeresDestructionActorDefinition seen = CeresDestructionActors.ZebesActor(role);
            timelines[name] = CeresTimeline(seen.Animation, seen.Colouring, SpriteSheetId.ZebesRevealSprites, $"{folder}/{name}", static cue => cue switch
            {
                CeresCue.FadeInZebesTitle => "fade_in",
                CeresCue.SpawnJapaneseTitleIfNeeded => "second_title",
                CeresCue.FadeOutZebesTitle => "fade_out",
                CeresCue.StartFlyingToZebes => "fly",
                _ => throw new InvalidDataException($"The name of Zebes raises {cue}, which this does not know."),
            }, titleText.TryGetValue(name, out WordArt? spelt) ? [spelt] : null, titleWords.GetValueOrDefault(name));
            places[name] = Place(artwork.CeresDestruction.RevealActors[role].X, artwork.CeresDestruction.RevealActors[role].Y);
        }

        // The great blast that takes the station is a power bomb's: what is seen of it on each update from the one
        // after it goes off, the oval it shows and the colour it adds inside it, until its glow has faded. On the
        // update it goes off it shows nothing.
        var blast = new SuperMetroid.Core.Samus.Projectiles.PowerBombBlastTimeline();
        var glowColours = _cartridge.Maps.Game.PowerBombGlowColors;
        var blastOvals = new List<int>();
        var blastGlows = new List<int>();
        blast.Start();
        blast.StepFrame(glowColours);
        while (blast.IsRunning)
        {
            blastOvals.Add(blast.ShownRadius);
            blastGlows.Add((blast.GlowColor.Red << 16) | (blast.GlowColor.Green << 8) | blast.GlowColor.Blue);
            if (blastOvals.Count > 4096)
                throw new InvalidDataException("The old station blast does not end.");
            blast.StepFrame(glowColours);
        }

        // The station's colours are changed where it is drawn, so its map of regions is written with it.
        string station = _sheets.WriteSpriteWithRegions(_tree, SpriteSheetId.CeresFloor, CeresFloors.FrameName(CeresFloorShot.Station), $"{folder}/station_floor.png");
        // Flying out of the blast, and down to Zebes, the gunship is the opening's, pixel for pixel (#5568).
        (string Front, string Rear) gunship = GunshipInFlightTheOpeningWrote;
        // The stars beyond the standard screen's sides on a wide display while the station is seen (#4435): those
        // seen from behind the gunship on its way there, in the same colours as the vortex's own stars, and stars alone.
        string spaceBeyond = OnlyPicture(ThingsInSpaceTheOpeningWrote[CeresFlightActors.RearViewActor(CeresRearViewActorRole.RearStars).Animation]);
        (string zebes, int zebesStarsWidth) = WriteZebesComingClear(
            folder, [.. revealed.Select(each => each.Name).Where(name => name.StartsWith("stars_", StringComparison.Ordinal))], timelines, places);
        _tree.WriteData("cinematics/ceres_destruction.json", new CeresDestructionData
        {
            Backdrop = Colour(artwork.CeresFlight.Backdrop),
            SpaceBeyond = spaceBeyond,
            StationFloor = station,
            ExplosionFloor = gunship.Front,
            ApproachFloor = gunship.Rear,
            // The station's lights blink on the turning floor until the planet is set up, and the gunship's engine
            // flickers on the approach's floor from then: the old game's two changes of colours, step for step.
            NavigationLights = ColourSteps(CeresDestructionSceneDefinitions.NavigationLights, shade => ShadeChange(
                shade, SpriteFamily, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
                {
                    [station] = [EngineSheets.SheetOf(SpriteSheetId.CeresFloor)],
                    [gunship.Front] = [EngineSheets.SheetOf(SpriteSheetId.CeresFloor)],
                })),
            EngineFlicker = ColourSteps(CeresDestructionSceneDefinitions.GunshipEngineFlicker, shade => ShadeChange(
                shade, SpriteFamily, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
                {
                    [gunship.Rear] = [EngineSheets.SheetOf(SpriteSheetId.CeresFloor)],
                })),
            Zebes = zebes,
            // The stars beside the planet, which alone are shown again beyond the standard screen's sides (#4551).
            ZebesStarsWidth = zebesStarsWidth,
            BlastSound = EngineNames.Sound(SamusSound.PowerBombExplosion),
            BlastOvals = blastOvals,
            BlastGlows = blastGlows,
            BlastHeightParts = SuperMetroid.Core.Samus.Abilities.PowerBombExplosionDefinitions.OvalHeightParts,
            BlastWidthParts = SuperMetroid.Core.Samus.Abilities.PowerBombExplosionDefinitions.OvalWidthParts,
            SecondTitleLanguages = [CartridgeLanguages[1]],
            TitleWords = titleWords["title"],
            SecondTitleWords = titleWords["second_title"],
            Places = places,
            Timelines = timelines,
        }.Serialize());
    }

    /// <summary>
    /// How much lower the picture of Zebes that comes clear out of coarse blocks shows everything than the planet and the
    /// stars that take its place do, in pixels: on the cartridge the one is a background and the others are sprites, and all
    /// of it jumps up a pixel as they change over.
    /// </summary>
    private const int ZebesComingClearLower = 1;

    /// <summary>
    /// Gives the picture of Zebes among its stars that comes clear out of coarse blocks (#5565). Its stars are those shown
    /// once it is clear, pixel for pixel, so it is drawn from their pictures; its planet is a drawing of its own, which
    /// differs in 88 pixels from the one shown then, and has a picture of its own.
    /// </summary>
    /// <param name="folder">The folder of the tree the scene's pictures are in.</param>
    /// <param name="stars">The names of the four parts of the stars, whose pictures are written already.</param>
    /// <param name="timelines">The scene's timelines by name, those of the stars among them.</param>
    /// <param name="places">Where each thing of the scene is put, by name.</param>
    /// <returns>The picture's name, and how many columns at each side of it show only stars.</returns>
    /// <exception cref="InvalidDataException">The picture does not show one of the stars, or shows nothing else.</exception>
    private (string Picture, int StarsWidth) WriteZebesComingClear(
        string folder, IReadOnlyList<string> stars, Dictionary<string, TimelineData> timelines, Dictionary<string, PlaceData> places)
    {
        string whole = $"{folder}/zebes.png", planet = $"{folder}/zebes_planet.png";
        (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(SpriteSheetId.CeresCinematicPictures, CeresCinematicPictures.ZebesPlanet);
        int starsWidth = StarsBesidePlanet(whole, pixels, width, height);

        // Each star is taken out of the picture where its own picture shows it, and the planet is what is left.
        var parts = new List<PicturePartData>();
        foreach (string name in stars)
        {
            string picture = OnlyPicture(timelines[name]);
            Point offset = timelines[name].Offset ?? throw new InvalidDataException($"The timeline of {name} does not say where its picture lies.");
            int left = places[name].X + offset.X, top = places[name].Y + offset.Y + ZebesComingClearLower;
            RgbaPixel[] shown = _tree.ReadPicture(picture, out Extent16<ImagePixels> size);
            for (int pixel = 0; pixel < shown.Length; pixel++)
            {
                if (shown[pixel].A == 0)
                    continue;
                int x = left + pixel % size.X, y = top + pixel / size.X;
                if (x < 0 || x >= width || y < 0 || y >= height || pixels[y * width + x] != shown[pixel])
                    throw new InvalidDataException($"The picture of Zebes does not show the star of {picture} at ({x}, {y}).");
                pixels[y * width + x] = default;
            }

            parts.Add(new PicturePartData { Picture = picture, X = left, Y = top });
        }

        (int planetLeft, int planetTop, int right, int bottom) = DrawnBox(pixels, width, height);
        int across = right - planetLeft, down = bottom - planetTop;
        var drawn = new RgbaPixel[across * down];
        for (int y = 0; y < down; y++)
            Array.Copy(pixels, (planetTop + y) * width + planetLeft, drawn, y * across, across);
        _tree.WritePicture(planet, across, down, drawn, PictureSource.Made(
            "the planet of the cartridge's picture of Zebes among its stars, the stars taken out"));
        parts.Insert(0, new PicturePartData { Picture = planet, X = planetLeft, Y = planetTop });
        _tree.WriteDrawnFrom(whole, width, height, parts);
        return (whole, starsWidth);
    }
}
