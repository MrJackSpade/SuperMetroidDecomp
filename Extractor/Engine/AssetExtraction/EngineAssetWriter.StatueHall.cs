using SuperMetroid.AssetExtraction.Areas.Tourian.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.Core.Areas.Tourian.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Chozo;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;
using Look = SuperMetroid.Core.Fx.Artwork.TourianStatueBlockPicture;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The hall of the statue at the way into Tourian. The old game makes the statue of three things: the room's
/// background picture, which holds Kraid's and Draygon's figures and whose blocks at their eyes change; sprites for
/// Phantoon's and Ridley's figures and the statue's base; and colours that change as a guardian is let go. The Godot
/// hall shows each guardian as one figure, whole in each look it has, whichever way the old game drew it (#5570).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The hall's data file and the folder its pictures and effects are kept in.</summary>
    private const string StatueHallFile = "rooms/tourian_statue_hall.json", StatueHallFolder = "rooms/tourian_statue_hall";

    /// <summary>Whether <paramref name="path"/> is a picture of the statue hall, whose guardians' eyes are read from their looks.</summary>
    /// <param name="path">A picture's path in the asset tree.</param>
    private static bool IsStatueHallPicture(string path) => path.StartsWith(StatueHallFolder + "/", StringComparison.Ordinal);

    /// <summary>Whether a state of a room is of the hall of the statue at the way into Tourian.</summary>
    /// <param name="state">The state, of which only the setup is read.</param>
    private static bool HoldsTourianStatue(RoomStateSettings state) => state.SetupBehavior == RoomSetupBehavior.RunStatueUnlockingAnimations;

    /// <summary>A picture being put together a pixel at a time, with where its corner lies.</summary>
    /// <param name="left">Where its left edge lies in the background picture, in pixels.</param>
    /// <param name="top">Where its top edge lies there.</param>
    /// <param name="width">Its width in pixels.</param>
    /// <param name="height">Its height in pixels.</param>
    private sealed partial class Canvas(int left, int top, int width, int height)
    {
        /// <summary>Where its left edge lies in the background picture, in pixels.</summary>
        internal int Left { get; } = left;
        /// <summary>Where its top edge lies in the background picture, in pixels.</summary>
        internal int Top { get; } = top;
        /// <summary>Its width in pixels.</summary>
        internal int Width { get; } = width;
        /// <summary>Its height in pixels.</summary>
        internal int Height { get; } = height;
        /// <summary>Its pixels row by row from its top, clear until something is laid on them.</summary>
        internal RgbaPixel[] Pixels { get; } = new RgbaPixel[width * height];

        /// <summary>Lays a picture whose corner lies at a place over this one, where it falls inside it.</summary>
        /// <param name="pixels">The picture's pixels, row by row; its clear ones are laid too.</param>
        /// <param name="pictureWidth">The picture's width in pixels.</param>
        /// <param name="pictureHeight">The picture's height in pixels.</param>
        /// <param name="atX">Where the picture's left edge lies, counted as <see cref="Left"/> is.</param>
        /// <param name="atY">Where its top edge lies, counted as <see cref="Top"/> is.</param>
        internal void Lay(RgbaPixel[] pixels, int pictureWidth, int pictureHeight, int atX, int atY)
        {
            for (int y = 0; y < pictureHeight; y++)
            {
                for (int x = 0; x < pictureWidth; x++)
                {
                    int toX = atX + x - Left, toY = atY + y - Top;
                    if (toX >= 0 && toY >= 0 && toX < Width && toY < Height)
                        Pixels[toY * Width + toX] = pixels[y * pictureWidth + x];
                }
            }
        }
    }

    /// <summary>Writes the statue hall's data, its pictures and effects, and the patches of its floor.</summary>
    private void WriteStatueHall()
    {
        List<(RoomDefinition Room, RoomStateSettings State)> states = StatesOfRoomsWith(HoldsTourianStatue, "holds the statue at the way into Tourian");
        RoomStateSettings hall = states[0].State;
        if (states.Any(placed => placed.State.GraphicsSet != hall.GraphicsSet || placed.State.Background != hall.Background))
            throw new InvalidDataException("The statue hall is drawn more than one way, and its pictures are written for one.");
        TilesetDefinition tileset = RoomTilesets.Get(hall.GraphicsSet);
        string imageSheet = BackdropSheet(hall) ?? throw new InvalidDataException("The statue hall has no background picture of its own.");
        string blockSheet = RoomBlockSheet.NameOf(tileset);
        string spawner = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.TourianStatue);
        string entrance = TourianStatueShades.Entrance.Key;

        // The floor: clear when the way was opened before; crumbling away row by row as it opens.
        const string access = AssetFamilyNames.RoomObjectTourianAccessVisualDirectoryName;
        static (string Frame, RoomBlockShape Shape) FloorDrawn(RoomObjectDraw draw) => draw switch
        {
            RoomObjectFrameDraw<TourianAccessDraws.CrumbleDraw> crumbling =>
                (RoomObjectTourianAccessFrames.VisualId(draw), TourianAccessDraws.CrumbleFamily.Shape(crumbling.Frame)),
            RoomObjectFrameDraw<TourianAccessDraw> floor => (RoomObjectTourianAccessFrames.VisualId(draw), TourianAccessDraws.Family.Shape(floor.Frame)),
            _ => throw new InvalidDataException("The floor of the statue hall draws something that is not one of its own frames."),
        };
        TerrainChangeAt(states, "floor_clear", TourianAccessObjectDefinitions.FloorBlock, TourianAccessFloors.ForState(TourianAccessFloor.Clear),
            access, FloorDrawn, leaves: "floor_clear");
        PatchSequenceData floorCrumble = TerrainChangeAt(states, "floor_crumbles", TourianAccessObjectDefinitions.FloorBlock,
            TourianAccessFloors.ForState(TourianAccessFloor.Crumble), access, FloorDrawn);

        // The background picture, and the blocks of it that change with a guardian's eyes.
        (RgbaPixel[] plain, int imageWidth, int imageHeight) = _sheets.FrameShown(RoomBlockFamily, imageSheet, RoomBackgroundImage.FrameName);
        IReadOnlyList<RoomBackgroundCell> cells = _families.RoomBlocks.Backgrounds.TryGetValue(imageSheet, out IReadOnlyList<RoomBackgroundCell>? changing)
            ? changing
            : throw new InvalidDataException($"The installation lists no changing blocks for the background {imageSheet}.");
        const int cellSize = RoomGridConversions.BlockPixels, tileSize = cellSize / 2;
        int columns = imageWidth / cellSize;

        // The picture holds the figures of the guardians that are no sprites and nothing else, each drawn in tiles of a
        // palette of its own: that is what tells one's outline from the other's where the two meet.
        IReadOnlyList<int> tilePalettes = _families.RoomBlocks.BackgroundPalettes[imageSheet];
        int PaletteAt(int pixel) => tilePalettes[pixel / imageWidth / tileSize * (imageWidth / tileSize) + pixel % imageWidth / tileSize];
        if (Enumerable.Range(0, plain.Length).Any(pixel => plain[pixel].A != 0 && !TourianStatueColorDefinitions.BackgroundPalettes.Values.Contains(PaletteAt(pixel))))
            throw new InvalidDataException($"The background {imageSheet} draws something in a palette that is no guardian's, which nothing would show.");

        string soul = WriteStatueSoul(spawner, entrance);
        var statues = new Dictionary<string, StatueData>(StringComparer.Ordinal);
        foreach (TourianStatue statue in new[] { TourianStatue.Kraid, TourianStatue.Phantoon, TourianStatue.Draygon, TourianStatue.Ridley })
        {
            TourianStatueAnimationDefinition definition = TourianStatueAnimationDefinitions.Statues[statue];
            string name = EngineSheets.FileName(statue.ToString()), folder = $"{StatueHallFolder}/{name}";
            var data = new StatueData();

            // As it is let go it greys in steps, each held so many updates and the last left in place. The cartridge
            // steps its colours through colourings that are the straight blend from its own colours to its grey: the
            // first is its own, the last its grey, and each between a step further, to within the cartridge's
            // rounding of a colour (read from the assets' sheets, 2026-11-26). So the Godot hall shows the
            // grey picture over it so much the more opaque at each step.
            var greyingUpdates = new List<int>();
            foreach (AnimationBeat<int, SuperMetroid.Core.Fx.ColourEffects.ColourEffectCue>.Frame step in
                     SuperMetroid.Core.Fx.ColourEffects.ColourEffectShownFrames.Steps(definition.ColourEffect)
                         .OfType<AnimationBeat<int, SuperMetroid.Core.Fx.ColourEffects.ColourEffectCue>.Frame>())
            {
                greyingUpdates.Add(step.Duration);
            }

            if (greyingUpdates.Count < 2)
                throw new InvalidDataException($"The grey-out {definition.ColourEffect} of the statue of {statue} has fewer than two colourings, and so no steps from its own colours to grey.");
            data.GreyingUpdates = greyingUpdates;
            if (definition.GreyedSprite is { } sprite)
            {
                // A figure that is a sprite: each look of its eyes is a picture of the whole figure.
                TourianStatueDecoration placed = TourianStatueDecorationDefinitions.SpawnOrder.Single(decoration => decoration.Kind == sprite switch
                {
                    TourianSpriteStatue.Phantoon => RoomEnemyProjectileKind.TourianStatuePhantoon,
                    TourianSpriteStatue.Ridley => RoomEnemyProjectileKind.TourianStatueRidley,
                    _ => throw new InvalidDataException($"The statue has a sprite figure this does not know: {sprite}."),
                });
                EnemyProjectileFrameId figure = sprite == TourianSpriteStatue.Phantoon ? EnemyProjectileFrameId.TourianStatuePhantoon : EnemyProjectileFrameId.TourianStatueRidley;
                string artwork = EncounterArtworkKeys.Written.Of(TourianSpriteStatueEyeLookDefinitions.Encounters[sprite]);
                string Frame(Look look) => $"{EnemySheetDefinitions.ProjectileFrameName(figure)}|{artwork}={TourianSpriteStatueEyeLookDefinitions.LookNames[look]}";
                string released = Frame(Look.Released);
                string[] standing = [Frame(Look.EyesBright), Frame(Look.EyesDim), Frame(Look.EyesDark)], looks = [.. standing, released];

                // The looks it has: as it stands, its eyes glowing and dimming; with them put out, once it is let go; and that
                // turned grey. Each is cut with room for all of them, so that all lie alike.
                EngineSheetPictures glowing = _sheets.CutSpawnedShadesWithRoom(_tree, folder, spawner, standing, looks, entrance);
                EngineSheetPictures cleared = _sheets.CutSpawnedShadesWithRoom(_tree, $"{folder}/cleared", spawner, [released], looks, entrance, definition.ClearedShade.Key);
                EngineSheetPictures grey = _sheets.CutSpawnedShadesWithRoom(_tree, $"{folder}/grey", spawner, [released], looks, entrance, definition.ClearedShade.Key, definition.GreyShade.Key);
                data.InRoom = true;
                data.Bright = glowing.Of(Frame(Look.EyesBright));
                data.Dim = glowing.Of(Frame(Look.EyesDim));
                data.Dark = glowing.Of(Frame(Look.EyesDark));
                data.Released = cleared.Of(released);
                data.Grey = grey.Of(released);
                data.Offset = At(placed.Place.X + glowing.OffsetX, placed.Place.Y + glowing.OffsetY);
                data.GreyOffset = At(placed.Place.X + grey.OffsetX, placed.Place.Y + grey.OffsetY);
            }
            else
            {
                // A figure that is part of the background picture: the blocks at its eyes change, and its colours.
                string animation = $"animation {definition.Animation.Name}";
                var eyes = new List<(int X, int Y, string Picture)>();
                foreach (RoomBackgroundCell cell in cells)
                {
                    if (cell.Inputs.Any(input => input.Token == animation))
                    {
                        int at = cell.Cell;
                        eyes.Add((at % columns * cellSize, at / columns * cellSize, cell.Picture));
                    }
                }

                if (eyes.Count == 0)
                    throw new InvalidDataException($"The background {imageSheet} has no blocks that change with {definition.Animation.Name}.");

                // The figure alone in one look, in the colourings named, on a picture the size of the background: the
                // background's own tiles of it, with the blocks at its eyes as the look has them. Where one of those blocks
                // is clear, the background's own shows.
                int palette = TourianStatueColorDefinitions.BackgroundPalettes[statue];
                RgbaPixel[] Figure(Look look, params string[] shades)
                {
                    (RgbaPixel[] image, int _, int _) = _sheets.FrameShown(RoomBlockFamily, imageSheet, RoomBackgroundImage.FrameName, shades);
                    var figure = new RgbaPixel[image.Length];
                    for (int pixel = 0; pixel < image.Length; pixel++)
                    {
                        if (image[pixel].A != 0 && PaletteAt(pixel) == palette)
                            figure[pixel] = image[pixel];
                    }

                    foreach ((int x, int y, string picture) in eyes)
                    {
                        (RgbaPixel[] block, int width, int height) = _sheets.FrameShown(RoomBlockFamily, blockSheet, $"{picture}|{animation}={definition.Picture(look).Name}", shades);
                        for (int pixel = 0; pixel < width * height; pixel++)
                        {
                            if (block[pixel].A == 0)
                                continue;
                            int at = (y + pixel / width) * imageWidth + x + pixel % width;
                            figure[at] = PaletteAt(at) == palette
                                ? block[pixel]
                                : throw new InvalidDataException($"The block {picture} at the eyes of the statue of {statue} is not all in the statue's own palette.");
                        }
                    }

                    return figure;
                }

                // Its looks, all on one canvas: its eyes glowing and dimming, put out once it is let go, and that turned grey.
                (string Name, RgbaPixel[] Shown)[] looks =
                [
                    ("bright", Figure(Look.EyesBright)), ("dim", Figure(Look.EyesDim)), ("dark", Figure(Look.EyesDark)),
                    ("released", Figure(Look.Released, definition.ClearedShade.Key)),
                    ("grey", Figure(Look.Released, definition.ClearedShade.Key, definition.GreyShade.Key)),
                ];
                int[] drawn = [.. Enumerable.Range(0, plain.Length).Where(pixel => looks.Any(look => look.Shown[pixel].A != 0))];
                int left = drawn.Min(pixel => pixel % imageWidth) - SpriteMargin, top = drawn.Min(pixel => pixel / imageWidth) - SpriteMargin;
                int right = drawn.Max(pixel => pixel % imageWidth) + 1 + SpriteMargin, bottom = drawn.Max(pixel => pixel / imageWidth) + 1 + SpriteMargin;
                foreach ((string look, RgbaPixel[] shown) in looks)
                {
                    var cut = new Canvas(left, top, right - left, bottom - top);
                    cut.Lay(shown, imageWidth, imageHeight, 0, 0);
                    _tree.WritePicture($"{folder}/{look}.png", cut.Width, cut.Height, cut.Pixels, PictureSource.Made("a statue cut from the picture behind the statue hall"));
                }

                data.InRoom = false;
                data.Bright = $"{folder}/bright.png";
                data.Dim = $"{folder}/dim.png";
                data.Dark = $"{folder}/dark.png";
                data.Released = $"{folder}/released.png";
                data.Grey = $"{folder}/grey.png";
                data.Offset = data.GreyOffset = At(left, top);
            }

            WriteStatueEyeGlows(data.Bright, data.Dim, data.Dark);

            // What bursts from its eyes and falls as it is let go is coloured by their light; its soul is the one all four have.
            data.Soul = soul;
            string[] lit = [entrance, definition.Eye.Glow.Key];
            (string Name, TourianStatueProjectileSegment Segment, bool Loops, Action<string> Named)[] effects =
            [
                ("eye_glow", TourianStatueProjectileSegment.EyeGlow, false, file => data.EyeGlow = file),
                ("particle", TourianStatueProjectileSegment.Particle, true, file => data.Particle = file),
                ("tail", TourianStatueProjectileSegment.Tail, false, file => data.Tail = file),
                ("splash", TourianStatueProjectileSegment.Splash, false, file => data.Splash = file),
            ];
            foreach ((string effect, TourianStatueProjectileSegment segment, bool loops, Action<string> named) in effects)
                named(WriteStatueEffect($"{folder}/{effect}", spawner, segment, loops, lit));

            statues[name] = data;
        }

        // The statue's base, a sprite that stands in the room.
        TourianStatueDecoration baseDecoration = TourianStatueDecorationDefinitions.SpawnOrder.Single(decoration => decoration.Kind == RoomEnemyProjectileKind.TourianStatueBaseDecoration);
        string baseFrame = EnemySheetDefinitions.ProjectileFrameName(EnemyProjectileFrameId.TourianStatueBaseDecoration);
        EngineSheetPictures basePictures = _sheets.CutSpawnedShades(_tree, $"{StatueHallFolder}/base", spawner, [baseFrame], entrance);

        // The dust the sinking statue raises: so many puffs at once, each thrown a chance distance, so many times over.
        Animation<ChozoTourianDustSegment> descent = ChozoTourianDustAnimations.TourianDescentDust;
        List<IAnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>> puff = [.. ChozoTourianDustAnimations.Segments.Beats(descent.Phases[0].Segment)];
        EnemyProjectileScatter thrown = puff.OfType<AnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>.Event>()
            .Select(raised => raised.Raised).OfType<EnemyProjectileCommonCue.Scatter>().Single().Spread;
        string dust = $"{StatueHallFolder}/dust.json";
        _tree.WriteData(dust, SharedTimeline(dust, puff, null, EnemySheetDefinitions.ProjectileFrameName,
            static (EnemyProjectileCommonCue cue) => cue is EnemyProjectileCommonCue.Scatter or EnemyProjectileCommonCue.Signal
                ? null
                : throw new InvalidDataException($"The dust of the sinking statue raises {cue}, which this does not know.")).Serialize());

        _tree.WriteData(StatueHallFile, new StatueHallData
        {
            Statues = statues,
            Base = new StatueBaseData
            {
                Picture = basePictures.Of(baseFrame),
                Offset = At(baseDecoration.Place.X + basePictures.OffsetX, baseDecoration.Place.Y + basePictures.OffsetY),
            },
            Dust = dust,
            DustPuffs = TourianStatueSequenceDefinitions.DescentDustPuffs,
            DustRounds = descent.Phases[0].Plays,
            DustUpdates = puff.Sum(beat => beat is AnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>.Frame shown ? shown.Duration : 0),
            DustScatter = new DustScatterData
            {
                Width = thrown.Span.X,
                Height = thrown.Span.Y,
                MiddleX = thrown.Center.X,
                MiddleY = thrown.Center.Y,
            },
            FloorCrumble = floorCrumble,
            QuakeSound = EngineNames.Sound(EnemySound.Lavaquake),
            ReleaseSound = EngineNames.Sound(EnemySound.TourianStatueParticle),
            EyeGlowUpdates = 111,
            Sparks = 4,
            DescentDelay = 301,
            DescentDistance = 240,
            // The statue sinks a quarter of a pixel an update.
            DescentStep = Pixels.FromNumber(0.25),
            ShakeUpdates = 32,
            SettleUpdates = 128,
        }.Serialize());
    }

    /// <summary>
    /// Writes the soul that rises from a guardian as it is let go: one timeline and one picture of each of its steps for
    /// all four, as it is drawn alike in the light of each guardian's eyes (#5570).
    /// </summary>
    /// <param name="spawner">The statue, as the assets name what it spawns.</param>
    /// <param name="entrance">The shade the hall is entered in, by name.</param>
    /// <returns>The path of its timeline's file.</returns>
    /// <exception cref="InvalidDataException">The light of one guardian's eyes shows it otherwise than another's.</exception>
    private string WriteStatueSoul(string spawner, string entrance)
    {
        string[][] lights = [.. TourianStatueAnimationDefinitions.Statues.Select(statue => new[] { entrance, statue.Value.Eye.Glow.Key })];
        foreach (string frame in StatueEffectFrames(TourianStatueProjectileSegment.Soul))
        {
            RgbaPixel[] Shown(string[] lit) =>
                _sheets.FrameShown(AssetFamilyNames.EnemySheetDirectoryName, _sheets.SheetHolding(spawner, frame), frame, lit).Pixels;
            RgbaPixel[] first = Shown(lights[0]);
            foreach (string[] lit in lights)
            {
                if (!Shown(lit).AsSpan().SequenceEqual(first))
                    throw new InvalidDataException($"The soul's {frame} is not the same in the light {lit[1]} as in {lights[0][1]}, where one picture of it is written for all four guardians.");
            }
        }

        return WriteStatueEffect($"{StatueHallFolder}/soul", spawner, TourianStatueProjectileSegment.Soul, loops: true, lights[0]);
    }

    /// <summary>The names of the frames one of the statue's effects shows, each once, in the order they are first shown.</summary>
    /// <param name="segment">The effect's part of the statue's animations.</param>
    private static string[] StatueEffectFrames(TourianStatueProjectileSegment segment) =>
        [.. TourianStatueProjectileAnimations.Segments.Beats(segment)
            .Select(beat => beat.ShownFrame).Where(frame => frame.HasValue).Select(frame => EnemySheetDefinitions.ProjectileFrameName(frame!.Value))
            .Distinct(StringComparer.Ordinal)];

    /// <summary>Writes one effect of a guardian's being let go: its pictures, and the timeline that shows them.</summary>
    /// <param name="folder">The folder of its pictures, which the timeline's file is named for.</param>
    /// <param name="spawner">The statue, as the assets name what it spawns.</param>
    /// <param name="segment">The effect's part of the statue's animations.</param>
    /// <param name="loops">Whether it plays over and over.</param>
    /// <param name="lit">The shades' names it is shown in, the first laid down first.</param>
    /// <returns>The path of its timeline's file.</returns>
    private string WriteStatueEffect(string folder, string spawner, TourianStatueProjectileSegment segment, bool loops, string[] lit)
    {
        Dictionary<string, (string Of, PictureTurn Turn)> drawnAs = DrawnTurned(spawner, StatueEffectFrames(segment), lit);
        EngineSheetPictures pictures = _sheets.CutSpawnedShades(_tree, folder, spawner, drawnAs.Values.Select(way => way.Of), lit);

        // The hall itself does what these raise: the burst, the sparks, their tails. A step whose frame is another's
        // drawing turned, as a spark's three others are, shows that one's picture turned.
        TimelineData timeline = EngineTimelines.Of(TourianStatueProjectileAnimations.Segments, segment, loops,
            frame => EnemySheetDefinitions.ProjectileFrameName(frame), static (TourianStatueProjectileCue _) => null);
        foreach (TimelineStepData step in timeline.Steps)
        {
            if (step.Picture is not { Length: > 0 } frame)
                continue;
            (string of, PictureTurn turn) = drawnAs[frame];
            (step.Picture, step.Turn) = (pictures.Of(of), turn == PictureTurn.None ? null : (int)turn);
        }

        timeline.Offset = At(pictures.OffsetX, pictures.OffsetY);
        string file = $"{folder}.json";
        _tree.WriteData(file, timeline.Serialize());
        return file;
    }

    /// <summary>
    /// For each frame of what an enemy spawns, the first of them that draws the same turned about the place of what it
    /// shows, and the turn that makes the frame of it: the frame itself, as it is, where none before it does.
    /// </summary>
    /// <param name="spawner">The enemy, as the assets name what it spawns.</param>
    /// <param name="frames">The frames' names, in the order they are to be found in.</param>
    /// <param name="shades">The shades' names they are compared in, the first laid down first.</param>
    private Dictionary<string, (string Of, PictureTurn Turn)> DrawnTurned(string spawner, IReadOnlyList<string> frames, string[] shades)
    {
        var drawings = new List<(string Frame, Drawing Shows)>();
        var drawnAs = new Dictionary<string, (string Of, PictureTurn Turn)>(StringComparer.Ordinal);
        foreach (string frame in frames)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.FrameShown(AssetFamilyNames.EnemySheetDirectoryName, _sheets.SheetHolding(spawner, frame), frame, shades);
            (int originX, int originY) = _sheets.SpawnedOrigin(spawner, frame);
            Drawing shows = Drawing.Of(pixels, width, height, originX, originY);
            foreach ((string before, Drawing its) in drawings)
            {
                foreach (PictureTurn turn in PictureTurns.All)
                {
                    Drawing turned = its.TurnedAboutPlace(turn);
                    if ((turned.X, turned.Y) == (shows.X, shows.Y) && turned.IsDrawnAs(shows))
                        drawnAs.TryAdd(frame, (before, turn));
                }
            }

            if (drawnAs.TryAdd(frame, (frame, PictureTurn.None)))
                drawings.Add((frame, shows));
        }

        return drawnAs;
    }

    /// <summary>
    /// Writes the emission map beside each look of a guardian's glowing eyes (the experiment of #3999). Its eyes are
    /// what of its brightest look is not as its darkest, with the glints in them, which are the same in every look:
    /// a pixel with eye on two of its sides at least. Each look's own pixels glow there, each as bright as its
    /// strongest colour is against the strongest of the eyes at their brightest, squared, as a space pirate's eye
    /// glows: the darker ring of an eye dimmer than its middle, so it keeps its shading, and the dim and dark looks
    /// dimmer than the bright; a glint as bright as its look's eye is against the brightest look's, squared, so it
    /// dims with the eye.
    /// </summary>
    /// <param name="bright">The path of the written picture of its eyes at their brightest.</param>
    /// <param name="dim">The path of the one of its eyes dimmer.</param>
    /// <param name="dark">The path of the one of its eyes at their darkest.</param>
    /// <exception cref="InvalidDataException">The looks are not the same size, or its brightest and darkest are alike.</exception>
    private void WriteStatueEyeGlows(string bright, string dim, string dark)
    {
        RgbaPixel[] Read(string picture, out Extent16<ImagePixels> size) => _tree.ReadPicture(picture, out size);

        static float Strongest(RgbaPixel pixel) => Math.Max(pixel.R, Math.Max(pixel.G, pixel.B)) / 255f;
        static byte Dimmed(byte value, float by) => (byte)MathF.Round(value * by);

        RgbaPixel[] brightest = Read(bright, out Extent16<ImagePixels> size), darkest = Read(dark, out Extent16<ImagePixels> darkSize);
        if (darkSize.X != size.X || darkSize.Y != size.Y)
            throw new InvalidDataException($"A guardian's looks {bright} and {dark} are not the same size.");
        int width = size.X, height = size.Y;
        bool[] eyes = [.. Enumerable.Range(0, brightest.Length).Select(i => brightest[i].A != 0 && !brightest[i].Equals(darkest[i]))];
        if (!eyes.Any(eye => eye))
            throw new InvalidDataException($"A guardian's looks {bright} and {dark} show its eyes alike.");
        bool Eye(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && eyes[y * width + x];
        bool[] glints = [.. Enumerable.Range(0, brightest.Length).Select(i =>
        {
            int x = i % width, y = i / width;
            return !eyes[i] && brightest[i].A != 0 && (Eye(x - 1, y) ? 1 : 0) + (Eye(x + 1, y) ? 1 : 0) + (Eye(x, y - 1) ? 1 : 0) + (Eye(x, y + 1) ? 1 : 0) >= 2;
        })];
        float EyeLevel(RgbaPixel[] look) => Enumerable.Range(0, look.Length).Where(i => eyes[i]).Max(i => Strongest(look[i]));
        float brightestEye = EyeLevel(brightest);
        float strongestOfAll = Math.Max(brightestEye, Enumerable.Range(0, brightest.Length).Where(i => glints[i]).Select(i => Strongest(brightest[i])).DefaultIfEmpty(0).Max());
        if (brightestEye <= 0)
            throw new InvalidDataException($"A guardian's look {bright} shows its eyes black.");
        foreach (string look in new[] { bright, dim, dark })
        {
            RgbaPixel[] pixels = Read(look, out Extent16<ImagePixels> lookSize);
            if (lookSize.X != width || lookSize.Y != height)
                throw new InvalidDataException($"A guardian's looks {bright} and {look} are not the same size.");
            float glintLevel = MathF.Pow(EyeLevel(pixels) / brightestEye, 2);
            var emission = new RgbaPixel[pixels.Length];
            for (int i = 0; i < pixels.Length; i++)
            {
                if (!eyes[i] && !glints[i])
                    continue;
                RgbaPixel pixel = pixels[i];
                float by = MathF.Pow(Strongest(pixel) / strongestOfAll, 2) * (glints[i] ? glintLevel : 1);
                emission[i] = new RgbaPixel(Dimmed(pixel.R, by), Dimmed(pixel.G, by), Dimmed(pixel.B, by), pixel.A);
            }

            _tree.WriteMap(EngineAssetTree.EmissionPath(look), width, height, emission, PictureSource.Made("what of a statue gives off light, from its picture"));
        }
    }
}
