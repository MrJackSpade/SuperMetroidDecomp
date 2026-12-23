using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Ending;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Frontend.Intro.Artwork;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Samus in the ending as whole figures (#5566): the cartridge puts her together from a body and a helmet, or an upper and a
/// lower half, each a sprite of its own; where the two stand together as one, one picture shows her whole.
/// </summary>
/// <remarks>
/// Out of her suit, and with her helmet off, she waits in two parts all the same: the ending fades her in there part by
/// part, so that each part shows through the one before it, which one picture would not show. Her arm and her bare head
/// move by themselves in her gesture and are sprites of their own.
/// </remarks>
public sealed partial class EngineAssetWriter
{
    /// <summary>The folder of the ending's pictures.</summary>
    private const string EndingFolder = "cinematics/ending";

    /// <summary>
    /// The picture of Samus standing in all her armour as her gesture begins, her helmet over her body, which the pause screen
    /// draws her in colour from. As she waits before it her body is over her helmet, and her picture there is another.
    /// </summary>
    private const string ArmouredSamusAtRest = $"{EndingFolder}/armoured_gesture/armoured_resting.png";

    /// <summary>A part of Samus as the cartridge draws it in the ending: one frame of a sheet, where it lies on the screen.</summary>
    /// <param name="Frame">The frame's name on its sheet.</param>
    /// <param name="Pixels">Its colours, row by row.</param>
    /// <param name="Width">How many pixels a row has.</param>
    /// <param name="Height">How many rows there are.</param>
    /// <param name="X">Its left edge on the screen, in pixels.</param>
    /// <param name="Y">Its top edge on the screen, in pixels.</param>
    private readonly record struct EndingPart(string Frame, RgbaPixel[] Pixels, int Width, int Height, int X, int Y);

    /// <summary>The name on its sheet of the frame that shows Samus in <paramref name="pose"/> in the ending's reward.</summary>
    /// <param name="pose">The pose.</param>
    private static string RewardFrame(CinematicSpritePose pose) => CinematicSpriteFrames.FrameName(CinematicSpriteFamily.EndingReward, pose);

    /// <summary>A part of Samus in the ending, in the colours it is drawn in there.</summary>
    /// <param name="sheet">The sheet its frame is on.</param>
    /// <param name="frame">The frame's name on it.</param>
    /// <param name="start">Where the part stands and the colours it takes.</param>
    private EndingPart PartOfSamus(SpriteSheetId sheet, string frame, EndingRewardStart start)
    {
        (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(sheet, frame, EndingShade(start.Colouring, EndingColourLoad.PostCredits).Key);
        (int _, int _, int originX, int originY) = _sheets.SpriteSize(sheet, frame);
        return new EndingPart(frame, pixels, width, height, start.Position.X - originX, start.Position.Y - originY);
    }

    /// <summary>The rectangle of the screen that takes in every one of <paramref name="parts"/>.</summary>
    /// <param name="parts">The parts, at least one.</param>
    private static (int X, int Y, int Width, int Height) Around(IReadOnlyCollection<EndingPart> parts)
    {
        int left = parts.Min(part => part.X), top = parts.Min(part => part.Y);
        return (left, top, parts.Max(part => part.X + part.Width) - left, parts.Max(part => part.Y + part.Height) - top);
    }

    /// <summary>Writes parts of Samus, one laid over another, as one picture.</summary>
    /// <param name="path">The picture's path in the tree.</param>
    /// <param name="canvas">The rectangle of the screen the picture shows, which holds every part.</param>
    /// <param name="parts">The parts, the one behind the others first.</param>
    private void WriteEndingFigure(string path, (int X, int Y, int Width, int Height) canvas, params ReadOnlySpan<EndingPart> parts)
    {
        var pixels = new RgbaPixel[canvas.Width * canvas.Height];
        var frames = new List<string>();
        foreach (EndingPart part in parts)
        {
            frames.Add(part.Frame);
            int across = part.X - canvas.X, down = part.Y - canvas.Y;
            for (int y = 0; y < part.Height; y++)
            {
                for (int x = 0; x < part.Width; x++)
                {
                    RgbaPixel pixel = part.Pixels[y * part.Width + x];
                    if (pixel.A > 0)
                        pixels[(down + y) * canvas.Width + across + x] = pixel;
                }
            }
        }

        _tree.WritePicture(path, canvas.Width, canvas.Height, pixels, PictureSource.Made($"Samus in the ending, put together from {string.Join(" with, over it, ", frames)}"));
    }

    /// <summary>
    /// The timeline of Samus waiting in all her armour: one picture, of her body over her helmet, as the cartridge's body, put up
    /// first, is drawn in front. She is not faded in there, so that one picture shows what the two did.
    /// </summary>
    /// <param name="sheet">The sheet of her in her suit.</param>
    private TimelineData ArmouredWaiting(SpriteSheetId sheet)
    {
        EndingPart Part(EndingSpriteDefinition sprite) =>
            EndingSceneAnimations.Pictures.Segments.Beats(sprite.Animation) is [AnimationBeat<CinematicSpritePose, EndingSceneCue>.HeldFrame held]
                ? PartOfSamus(sheet, RewardFrame(held.Shown), new EndingRewardStart(sprite.Position, sprite.Colouring))
                : throw new InvalidDataException($"Samus waiting in her armour ({sprite.Animation}) is not one picture held.");

        EndingSpriteDefinition standing = EndingActorDefinitions.ArmoredRewardBody;
        EndingPart helmet = Part(EndingActorDefinitions.ArmoredRewardHead), body = Part(standing);
        (int X, int Y, int Width, int Height) canvas = Around([helmet, body]);
        const string path = $"{EndingFolder}/armoured_idle/armoured_waiting.png";
        WriteEndingFigure(path, canvas, helmet, body);
        TimelineData timeline = EngineTimelines.Of(
            EndingSceneAnimations.Pictures.Segments, EndingSceneAnimations.Pictures.StartingWith(standing.Animation), _ => path,
            static (EndingSceneCue cue) => throw new InvalidDataException($"Samus waiting in her armour raises {cue}, which this does not know."));
        timeline.Offset = At(canvas.X - standing.Position.X, canvas.Y - standing.Position.Y);
        return timeline;
    }

    /// <summary>
    /// The timeline of Samus waiting in a part whose picture is the one her gesture begins with, which it names.
    /// </summary>
    /// <param name="sprite">The part as she waits.</param>
    /// <param name="gesture">The name of the part's timeline in her gesture, which is its pictures' folder.</param>
    /// <param name="actor">The part in her gesture.</param>
    /// <param name="shown">That timeline, written already.</param>
    /// <exception cref="InvalidDataException">The part does not wait where and as it begins its gesture.</exception>
    private static TimelineData WaitingAsGesture(EndingSpriteDefinition sprite, string gesture, EndingRewardActor actor, TimelineData shown)
    {
        EndingRewardStart start = EndingRewardActors.Get(actor).Start;
        if (sprite.Position != start.Position || sprite.Colouring != start.Colouring)
            throw new InvalidDataException($"Samus's {actor} does not wait where, and in the colours, she begins her gesture.");
        TimelineData timeline = EngineTimelines.Of(
            EndingSceneAnimations.Pictures.Segments, EndingSceneAnimations.Pictures.StartingWith(sprite.Animation),
            pose => $"{EndingFolder}/{gesture}/{EngineSheets.FileName(RewardFrame(pose))}.png",
            (EndingSceneCue cue) => throw new InvalidDataException($"Samus's {actor}, waiting, raises {cue}, which this does not know."));
        if (timeline.Steps.Any(step => step.Picture != shown.Steps[0].Picture))
            throw new InvalidDataException($"Samus's {actor} does not wait in the picture her gesture begins with ({shown.Steps[0].Picture}).");
        timeline.Offset = shown.Offset;
        return timeline;
    }

    /// <summary>
    /// The timeline of two parts of Samus in her gesture as one: a part that changes, and one that stands still with it for as
    /// long as it is there. Each picture shows the two together, or the first alone once the second is over.
    /// </summary>
    /// <param name="name">The timeline's name, which is its pictures' folder.</param>
    /// <param name="sheet">The sheet both parts are on.</param>
    /// <param name="changing">The part whose timeline it is, and from whose place the pictures are placed.</param>
    /// <param name="still">The part that stands still: one picture, shown from the start.</param>
    /// <param name="stillInFront">Whether the still part is drawn over the other.</param>
    /// <param name="cue">The cue an event of the gesture becomes.</param>
    /// <param name="fileName">Gives, for a pose of the changing part, its picture's file name, without its ending.</param>
    /// <exception cref="InvalidDataException">The still part is not one picture shown once, or ends in the middle of a picture of the other.</exception>
    private TimelineData WholeGesture(
        string name, SpriteSheetId sheet, EndingRewardActor changing, EndingRewardActor still, bool stillInFront, Func<EndingRewardGestureCue, string?> cue,
        Func<CinematicSpritePose, string> fileName)
    {
        EndingRewardActorDefinition leads = EndingRewardActors.Get(changing), stands = EndingRewardActors.Get(still);
        var fileNames = new Dictionary<string, string>(StringComparer.Ordinal);

        // The timelines name each step's frame, until its picture is written.
        TimelineData timeline = EngineTimelines.Of(
            EndingRewardAnimations.Gesture.Segments, EndingRewardAnimations.Gesture.StartingWith(leads.Animation),
            pose =>
            {
                string frame = RewardFrame(pose);
                fileNames[frame] = fileName(pose);
                return frame;
            },
            cue);
        TimelineData stood = EngineTimelines.Of(
            EndingRewardAnimations.Gesture.Segments, EndingRewardAnimations.Gesture.StartingWith(stands.Animation), RewardFrame, cue);
        if (timeline.LoopsTo is not null || stood is not { LoopsTo: null, Steps: [{ Picture: { Length: > 0 } stillFrame, Cues: null, Updates: var lasts }] })
            throw new InvalidDataException($"Samus's {still} is not one picture that stands still through her gesture with her {changing}.");

        EndingPart stillPart = PartOfSamus(sheet, stillFrame, stands.Start);
        Dictionary<string, EndingPart> parts = fileNames.Keys.ToDictionary(frame => frame, frame => PartOfSamus(sheet, frame, leads.Start), StringComparer.Ordinal);
        (int X, int Y, int Width, int Height) canvas = Around([stillPart, .. parts.Values]);
        var written = new Dictionary<string, bool>(StringComparer.Ordinal);
        int played = 0;
        foreach (TimelineStepData step in timeline.Steps)
        {
            string frame = step.Picture is { Length: > 0 } shown ? shown : throw new InvalidDataException($"Samus's {changing} hides in her gesture, where one picture was to show her whole.");
            EndingPart part = parts[frame];
            bool together = played < lasts;
            played += step.Updates;
            if (together && played > lasts)
                throw new InvalidDataException($"Samus's {still} ends in the middle of the picture {frame} of her gesture.");

            string path = $"{EndingFolder}/{name}/{fileNames[frame]}.png";
            if (written.TryAdd(frame, together))
            {
                if (!together)
                    WriteEndingFigure(path, canvas, part);
                else if (stillInFront)
                    WriteEndingFigure(path, canvas, part, stillPart);
                else
                    WriteEndingFigure(path, canvas, stillPart, part);
            }
            else if (written[frame] != together)
            {
                throw new InvalidDataException($"The picture {frame} of Samus's gesture is shown both with her {still} and without it.");
            }

            step.Picture = path;
        }

        if (played < lasts)
            throw new InvalidDataException($"Samus's {still} outlasts her {changing} in her gesture.");
        timeline.Offset = At(canvas.X - leads.Start.Position.X, canvas.Y - leads.Start.Position.Y);
        return timeline;
    }
}
