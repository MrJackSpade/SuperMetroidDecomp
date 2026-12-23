using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The bodies of the big bosses. The old game drew each on a layer of the room's background, so the assets
/// keeps it on a sheet of its own, with a list that says for each of the boss's frames which picture of the sheet it
/// is and where that picture's corner lies from the boss's place.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>A boss's body cut for the Godot game.</summary>
    /// <param name="Boss">The boss, as the assets name its body.</param>
    /// <param name="Pictures">The pictures of its sheet.</param>
    /// <param name="Frames">Each of its frames: the picture it shows, and where the picture's corner lies from the boss's place.</param>
    private sealed partial record BossBody(string Boss, EngineSheetPictures Pictures, IReadOnlyDictionary<string, (string Picture, int X, int Y)> Frames)
    {
        /// <summary>One of its frames.</summary>
        /// <param name="frame">The frame, found by its name in the body's list.</param>
        /// <exception cref="InvalidDataException">Its body has no such frame.</exception>
        private (string Picture, int X, int Y) Of(EnemyFrameId frame) => Frames.TryGetValue(EnemySheetDefinitions.FrameName(frame), out (string, int, int) found)
            ? found
            : throw new InvalidDataException($"The body of {Boss} has no frame {EnemySheetDefinitions.FrameName(frame)}.");

        /// <summary>The picture of one of its frames.</summary>
        /// <param name="frame">A frame of the body; several can share one picture.</param>
        internal string Picture(EnemyFrameId frame) => Pictures.Of(Of(frame).Picture);

        /// <summary>Where the corner of one of its frames' pictures lies from the boss's place.</summary>
        /// <param name="frame">A frame of the body.</param>
        /// <returns>Pixels right and down, negative for left and up.</returns>
        internal (int X, int Y) Anchor(EnemyFrameId frame)
        {
            (string _, int x, int y) = Of(frame);
            // The sheet's pictures share one corner, which a picture's own place on the canvas is measured from.
            return (x + Pictures.OffsetX, y + Pictures.OffsetY);
        }
    }

    /// <summary>The sheet of a boss's body, as the assets name it.</summary>
    private const string BossBodySheetPrefix = "BossBody.";

    /// <summary>Cuts the body of <paramref name="boss"/> into <paramref name="folder"/>.</summary>
    /// <param name="boss">The boss's name, which ends its body's sheet's.</param>
    /// <param name="folder">The folder of the tree its pictures go in.</param>
    /// <exception cref="InvalidDataException">The assets keep no body of that boss.</exception>
    private BossBody CutBossBody(string boss, string folder)
    {
        const string family = AssetFamilyNames.BossBodySheetDirectoryName;
        var frames = new Dictionary<string, (string Picture, int X, int Y)>(StringComparer.Ordinal);
        foreach ((string frame, string picture, int x, int y) in _sheets.BossBodyFrames(boss))
            frames[frame] = (picture, x, y);
        EngineSheetPictures pictures = _sheets.Cut(_tree, family, folder, _sheets.SheetNamed(family, BossBodySheetPrefix + boss));
        return new BossBody(boss, pictures, frames);
    }

    /// <summary>
    /// The timeline of one of a boss's animations whose frames are of its body. Its pictures lie where the body's list
    /// puts each, measured from <paramref name="origin"/>: the corner the boss's data gives every picture of it.
    /// </summary>
    /// <typeparam name="TSegment">What names the parts of the boss's animations.</typeparam>
    /// <typeparam name="TEvent">What the animations raise between their frames.</typeparam>
    /// <param name="body">The body its pictures are of.</param>
    /// <param name="segments">The beats of every part of the boss's animations.</param>
    /// <param name="animation">The animation written.</param>
    /// <param name="origin">That corner, in pixels from the boss's place.</param>
    /// <param name="cue">What the game is told for each event, or null for one it is not told of.</param>
    private static TimelineData BossBodyTimeline<TSegment, TEvent>(
        BossBody body, AnimationSegments<TSegment, EnemyFrameId, TEvent> segments, Animation<TSegment> animation, (int X, int Y) origin, Func<TEvent, string?> cue)
        where TSegment : struct
        where TEvent : notnull
    {
        var anchors = new Dictionary<string, (int X, int Y)>(StringComparer.Ordinal);
        string Picture(EnemyFrameId frame)
        {
            if (frame == EnemyFrameId.PointAtOrigin)
                return "";
            string picture = body.Picture(frame);
            (int X, int Y) anchor = body.Anchor(frame);
            if (picture.Length > 0)
            {
                if (anchors.TryGetValue(picture, out (int X, int Y) known) && known != anchor)
                    throw new InvalidDataException($"The body of {body.Boss} shows the picture {picture} in two places.");
                anchors[picture] = anchor;
            }

            return picture;
        }

        TimelineData timeline = EngineTimelines.Of(segments, animation, Picture, cue);
        // The whole timeline lies where its first picture does; a step whose picture lies elsewhere says how far off.
        (int X, int Y)? first = null;
        foreach (TimelineStepData step in timeline.Steps)
        {
            string picture = step.Picture ?? "";
            if (picture.Length == 0)
                continue;
            (int X, int Y) anchor = anchors[picture];
            first ??= anchor;
            if (anchor != first)
                step.Offset = new() { X = anchor.X - first.Value.X, Y = anchor.Y - first.Value.Y };
        }

        if (first is { } placed && placed != origin)
            timeline.Offset = new() { X = placed.X - origin.X, Y = placed.Y - origin.Y };
        return timeline;
    }

    /// <summary>
    /// Starts the data file of a boss whose body is on a sheet of its own. Every picture of it is measured from the
    /// corner of <paramref name="main"/>, the frame its own visual shows.
    /// </summary>
    /// <typeparam name="TValues">The values the game reads the boss's file as.</typeparam>
    /// <param name="file">The file's path in the tree.</param>
    /// <param name="id">The old enemy the boss is, whose values it takes.</param>
    /// <param name="body">Its body, already cut.</param>
    /// <param name="main">The frame of the body the boss rests on.</param>
    private EngineEnemy<TValues> BossWithBody<TValues>(string file, EnemyDefinitionId id, BossBody body, EnemyFrameId main)
        where TValues : EnemyValues, new()
    {
        var boss = new EngineEnemy<TValues>(_tree, _sheets, file, id, body.Pictures, EngineEnemy.NoPlaces);
        (int x, int y) = body.Anchor(main);
        boss.Data.PictureOffset = new() { X = x, Y = y };
        return boss;
    }
}
