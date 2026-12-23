using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The things several of whose sprites move apart. The old game draws them all in one picture for each place they come to;
/// here each sprite is one picture, cut out of those, and a step of a timeline shows the sprites together, each where that
/// step has it (<see cref="TimelineStepData.Pieces"/>).
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>What a timeline shown in sprites (<see cref="ShownInSprites"/>) shows.</summary>
    /// <param name="Own">
    /// The sprites written for it, each by its file's name, with a frame that draws it: what the frame draws furthest up,
    /// and of that furthest left, that touches nothing else it draws.
    /// </param>
    /// <param name="Of">The files of the effects whose pictures it shows beside its own, each written before it.</param>
    private sealed partial record ShownSprites((string Name, EnemyProjectileFrameId Frame)[] Own, string[] Of);

    /// <summary>The timelines whose steps show sprites that move apart, by their files.</summary>
    private static readonly Dictionary<string, ShownSprites> InSprites = new(StringComparer.Ordinal)
    {
        // Mother Brain's charge draws in three sparks, each a pixel that brightens as it nears (#5531).
        [DustFile(DustExplosionAnimation.MotherBrainElbowChargeParticle)] = new(
        [
            ("spark_dim", EnemyProjectileFrameId.DustExplosionSparksGathering), ("spark_yellow", EnemyProjectileFrameId.DustExplosionSparksDrawingIn),
            ("spark_white", EnemyProjectileFrameId.DustExplosionSparksConverging),
        ], []),
        [DustFile(DustExplosionAnimation.MotherBrainElbowChargeEnergy)] = new(
            [("spark_burst", EnemyProjectileFrameId.DustExplosionSpark)], [DustFile(DustExplosionAnimation.MotherBrainElbowChargeParticle)]),

        // Four stones, shown together at first and then flung apart, cooling as they fall: the two to the right are the two
        // to the left mirrored (#5533).
        [DustFile(DustExplosionAnimation.RockParticles)] = new(
        [
            ("stone_hot", EnemyProjectileFrameId.DustExplosionPebblesFlyingOut), ("stone_cooling", EnemyProjectileFrameId.DustExplosionPebblesTurningOver),
            ("stone_dim", EnemyProjectileFrameId.DustExplosionPebblesDropping), ("stone_ash", EnemyProjectileFrameId.DustExplosionPebblesTurningAshen),
        ], []),

        // The burst of an enemy Samus's touch kills is other effects' blasts, smoke and stones, but for one picture: the
        // cluster of fireballs, four clouds of smoke grown together with a middle that is no other effect's (#5532).
        [DeathFile(EnemyDeathExplosion.SamusContact)] = new(
            [("fireball_cluster", EnemyProjectileFrameId.EnemyDeathFireballCluster)],
            [
                EffectFile(RoomEffectActorKind.SmallExplosion), EffectFile(RoomEffectActorKind.Smoke), EffectFile(RoomEffectActorKind.SmokePuff),
                DustFile(DustExplosionAnimation.RockParticles),
            ]),
    };

    /// <summary>How many clear pixels are left on every side of what is drawn on a sprite cut out of a frame.</summary>
    /// <remarks>
    /// How a picture's surface faces is read from the pixels beside each, so a drawing that touched its picture's edge
    /// would be lit otherwise there.
    /// </remarks>
    private const int SpriteMargin = 1;

    /// <summary>The canvas that holds every one of <paramref name="drawn"/> with <see cref="SpriteMargin"/> clear pixels about them all.</summary>
    /// <param name="drawn">What is drawn, one at least, each where it lies from the place of one thing.</param>
    /// <returns>Where its left and top edges lie from that place, and its size.</returns>
    private static (int Left, int Top, int Width, int Height) CanvasOf(IReadOnlyCollection<Drawing> drawn)
    {
        int left = drawn.Min(each => each.X) - SpriteMargin, top = drawn.Min(each => each.Y) - SpriteMargin;
        int right = drawn.Max(each => each.X + each.Width) + SpriteMargin, bottom = drawn.Max(each => each.Y + each.Height) + SpriteMargin;
        return (left, top, right - left, bottom - top);
    }

    /// <summary>Writes what is drawn as a picture, laid on its canvas.</summary>
    /// <param name="path">The picture's path.</param>
    /// <param name="drawn">What is drawn, where it lies from the thing's place.</param>
    /// <param name="canvas">Where the canvas's edges lie from that place, and its size, which must hold what is drawn.</param>
    /// <param name="source">The frame it is cut from.</param>
    private void WriteDrawing(string path, Drawing drawn, (int Left, int Top, int Width, int Height) canvas, PictureSource source)
    {
        var pixels = new RgbaPixel[canvas.Width * canvas.Height];
        for (int y = 0; y < drawn.Height; y++)
        {
            int row = (drawn.Y - canvas.Top + y) * canvas.Width;
            drawn.Pixels.AsSpan(y * drawn.Width, drawn.Width).CopyTo(pixels.AsSpan(row + drawn.X - canvas.Left));
        }

        _tree.WritePicture(path, canvas.Width, canvas.Height, pixels, source);
    }

    /// <summary>Writes what is drawn as a sprite of its own, on a canvas no larger than it needs (<see cref="CanvasOf"/>).</summary>
    /// <param name="path">The sprite's path.</param>
    /// <param name="drawn">What is drawn.</param>
    /// <param name="source">The frame it is cut from.</param>
    private PictureOfAShownDrawing WriteSprite(string path, Drawing drawn, PictureSource source)
    {
        (int Left, int Top, int Width, int Height) canvas = CanvasOf([drawn]);
        WriteDrawing(path, drawn, canvas, source);
        return new PictureOfAShownDrawing(path, canvas.Left, canvas.Top, canvas.Width, canvas.Height, drawn);
    }

    /// <summary>Where a picture cut from one of the pictures every room shares comes from.</summary>
    /// <param name="frame">That picture's name on its sheet.</param>
    private PictureSource SpawnedSource(string frame) =>
        PictureSource.Cut(AssetFamilyNames.EnemySheetDirectoryName, _sheets.SheetHolding(EngineSheets.SharedSpawner, frame), frame);

    /// <summary>
    /// The sprites a frame is drawn in, found from its first pixel on: at each pixel no sprite found so far covers, the
    /// largest of the sprites, whichever way it is turned, that draws exactly what the frame does from there.
    /// </summary>
    /// <param name="drawn">What the frame draws.</param>
    /// <param name="sprites">The sprites it may be drawn in, each any number of times.</param>
    /// <returns>The sprites as a step shows them, placed from the place of what the frame shows, and what none of them draws; null where they draw all of it.</returns>
    private static (List<TimelinePieceData> Pieces, Drawing? Left) SpritesIn(Drawing drawn, IEnumerable<PictureOfAShownDrawing> sprites)
    {
        (PictureOfAShownDrawing Sprite, PictureTurn Turn, Drawing Shows)[] ways = [.. sprites
            .SelectMany(sprite => PictureTurns.All.Select(turn => (Sprite: sprite, Turn: turn, Shows: sprite.Shows.Turned(turn))))
            .OrderByDescending(way => way.Shows.Pixels.Count(pixel => pixel.A != 0))];
        var left = (RgbaPixel[])drawn.Pixels.Clone();
        var rest = new RgbaPixel[left.Length];
        var pieces = new List<TimelinePieceData>();
        for (int at = 0; at < left.Length; at++)
        {
            if (left[at].A == 0)
                continue;
            bool found = false;
            foreach ((PictureOfAShownDrawing sprite, PictureTurn turn, Drawing shows) in ways)
            {
                // The first pixel left of the frame can only be the first the sprite draws, in its top row.
                int x = at % drawn.Width - Array.FindIndex(shows.Pixels, pixel => pixel.A != 0), y = at / drawn.Width;
                if (!shows.LiesOn(left, drawn.Width, x, y))
                    continue;
                shows.TakeFrom(left, drawn.Width, x, y);
                (int clearLeft, int clearTop) = sprite.ClearBefore(turn);
                pieces.Add(new TimelinePieceData
                {
                    Picture = sprite.Path, X = drawn.X + x - clearLeft, Y = drawn.Y + y - clearTop, Turn = turn == PictureTurn.None ? null : (int)turn,
                });
                found = true;
                break;
            }

            if (!found)
                (rest[at], left[at]) = (left[at], default);
        }

        return (pieces, rest.Any(pixel => pixel.A != 0) ? Drawing.Of(rest, drawn.Width, drawn.Height, -drawn.X, -drawn.Y) : null);
    }

    /// <summary>Has a step show sprites: one alone and unturned as its picture, and any others together as its pieces.</summary>
    /// <param name="step">The step, of a timeline with no offset of its own.</param>
    /// <param name="pieces">The sprites, placed from the place of the thing shown.</param>
    private static void ShowSprites(TimelineStepData step, List<TimelinePieceData> pieces)
    {
        if (pieces is [{ Turn: null } alone])
            (step.Picture, step.Offset) = (alone.Picture, At(alone.X, alone.Y));
        else
            (step.Picture, step.Pieces) = (null, pieces);
    }

    /// <summary>
    /// A timeline of one of the effects every room shares shown in sprites (<see cref="InSprites"/>): its own are written
    /// into a folder named as its file is, and each step shows those that draw exactly what the step's frame does.
    /// </summary>
    /// <param name="file">The timeline's own file.</param>
    /// <param name="shows">The sprites it shows.</param>
    /// <param name="timeline">The timeline, each step's picture the name of its frame; it is changed and given back.</param>
    /// <exception cref="InvalidDataException">An effect whose pictures it shows is not written yet, or a frame draws something no sprite does.</exception>
    private TimelineData ShownInSprites(string file, ShownSprites shows, TimelineData timeline)
    {
        var own = new List<PictureOfAShownDrawing>();
        foreach ((string name, EnemyProjectileFrameId from) in shows.Own)
        {
            string frame = EnemySheetDefinitions.ProjectileFrameName(from);
            own.Add(WriteSprite($"{file[..file.LastIndexOf('.')]}/{name}.png", SpawnedDrawing(frame).Pieces()[0], SpawnedSource(frame)));
        }

        _picturesShared[file] = own;
        List<PictureOfAShownDrawing> sprites = [.. own];
        foreach (string other in shows.Of)
        {
            sprites.AddRange(_picturesShared.TryGetValue(other, out List<PictureOfAShownDrawing>? pictures)
                ? pictures
                : throw new InvalidDataException($"The timeline {file} shows the pictures of {other}, which are not cut yet."));
        }

        foreach (TimelineStepData step in timeline.Steps)
        {
            if (step.Picture is not { Length: > 0 } frame)
                continue;
            (List<TimelinePieceData> pieces, Drawing? rest) = SpritesIn(SpawnedDrawing(frame), sprites);
            if (rest is not null)
                throw new InvalidDataException($"The timeline {file} shows {frame}, some of which none of its sprites draws pixel for pixel.");
            ShowSprites(step, pieces);
        }

        return timeline;
    }
}
