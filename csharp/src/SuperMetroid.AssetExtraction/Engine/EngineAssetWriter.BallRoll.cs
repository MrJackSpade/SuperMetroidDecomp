using System.Text.Json.Nodes;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Artwork;
using P = SuperMetroid.Core.Samus.Poses.SamusPoseId;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The morph ball turned as it rolls, for the Godot game, which shows it by how far it has rolled rather than by the
/// cartridge's rolling pictures (#4322). The cartridge's pictures of the roll on the ground are one ball turned, under
/// shading and a glint that stay where they are: the part every picture draws alike, pixel for pixel once each is laid
/// where the first lies (they rise and fall a pixel as it rolls), and the ball's brightest colour, its glint. The
/// ball's first picture is turned about its middle, the shading and the glint drawn over it unturned, the ball's
/// outline kept as it is; a step for each pixel its rim rolls through, a whole turn over the steps, the way it turns
/// rolling to the right. Each such picture is written once, and steps that turn out alike show the one picture.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The look the ball's roll is shown for, as her timelines are named for it.</summary>
    private const string BallLook = "morph_ball";

    /// <summary>
    /// Writes the ball's timelines into <paramref name="timelines"/>, one for each way she faces, and returns its group
    /// "ball_roll": the "look" its timelines show and the ball's "radius" in pixels, by which the game reads how far it
    /// has turned from how far it has rolled.
    /// </summary>
    private JsonObject WriteBallRoll(JsonObject timelines)
    {
        int? radius = null;
        foreach ((string side, P pose) in (ReadOnlySpan<(string, P)>)[("right", P.MorphBallGroundRightPose), ("left", P.MorphBallGroundLeftPose)])
        {
            int sideRadius = WriteBallRolled(side, pose, timelines);
            if (radius is { } other && other != sideRadius)
                throw new InvalidDataException($"The morph ball facing {side} is of another size than facing the other way.");
            radius = sideRadius;
        }

        return new JsonObject { ["look"] = BallLook, ["radius"] = radius!.Value };
    }

    /// <summary>Writes the ball facing <paramref name="side"/> turned through a whole turn, and its timeline; returns its radius.</summary>
    private int WriteBallRolled(string side, P pose, JsonObject timelines)
    {
        List<SamusStep> steps = SamusPlayed(pose).Steps;
        int width = SamusPictures.Width, height = SamusPictures.Height;
        var canvases = new List<RgbaPixel[]>();
        foreach (SamusStep step in steps)
        {
            if (!SamusBody.ShownFrames.TryPictureFrame(step.Pose, step.Frame, out SamusAnimationFrame picture))
                throw new InvalidDataException($"The installation has no picture for Samus's pose {step.Pose} at its frame {step.Frame}.");
            string frame = new SamusBodyFrame(step.Pose, picture).Name;
            canvases.Add(_sheets.CanvasPixels(SpriteFamily, SamusBodySheet, frame, SamusPictures)
                ?? throw new InvalidDataException($"The morph ball's frame {frame} shows nothing."));
        }

        RgbaPixel[] first = canvases[0];
        (int left, int top, int right, int bottom) = DrawnBox(first, width, height);
        if (right - left != bottom - top || (right - left) % 2 != 0)
            throw new InvalidDataException($"The morph ball facing {side} is not a ball of a whole radius: {right - left} by {bottom - top}.");
        int radius = (right - left) / 2;

        // What stays: what every picture draws alike once laid where the first lies by its drawn box, and the glint.
        RgbaPixel brightest = first.Where(pixel => pixel.A != 0).MaxBy(pixel => pixel.R + pixel.G + pixel.B);
        var stays = new bool[first.Length];
        for (int i = 0; i < first.Length; i++)
            stays[i] = first[i].A != 0;
        foreach (RgbaPixel[] canvas in canvases)
        {
            (int l, int t, _, _) = DrawnBox(canvas, width, height);
            for (int i = 0; i < first.Length; i++)
            {
                int fromX = i % width - left + l, fromY = i / width - top + t;
                bool inside = fromX >= 0 && fromY >= 0 && fromX < width && fromY < height;
                stays[i] &= first[i] == brightest || (inside && canvas[fromY * width + fromX] == first[i]);
            }
        }

        int turns = first.Count(pixel => pixel.A != 0) - stays.Count(stay => stay);
        if (turns == 0 || turns == first.Count(pixel => pixel.A != 0))
            throw new InvalidDataException($"The morph ball facing {side} has nothing that turns, or nothing that stays.");

        // What turns, with each pixel of what stays filled from the nearest pixel that turns, so none of the shading
        // turns with it.
        var turning = (RgbaPixel[])first.Clone();
        for (int i = 0; i < first.Length; i++)
        {
            if (!stays[i])
                continue;
            int x = i % width, y = i / width, best = int.MaxValue;
            for (int j = 0; j < first.Length; j++)
            {
                if (first[j].A == 0 || stays[j])
                    continue;
                int dx = j % width - x, dy = j / width - y, distance = dx * dx + dy * dy;
                if (distance < best)
                    (best, turning[i]) = (distance, first[j]);
            }
        }

        // A step for each pixel the rim rolls through in a whole turn.
        int count = (int)Math.Round(2 * Math.PI * radius);
        double middleX = (left + right) / 2.0, middleY = (top + bottom) / 2.0;
        JsonObject lifted = SamusStepWritten(steps[0]);
        var written = new Dictionary<string, string>(StringComparer.Ordinal);
        var shown = new List<JsonObject>();
        for (int step = 0; step < count; step++)
        {
            // Turned clockwise on the screen, as rolling to the right turns it: each pixel shows what lay where it
            // turned from.
            double angle = 2 * Math.PI * step / count, cos = Math.Cos(angle), sin = Math.Sin(angle);
            var turned = new RgbaPixel[first.Length];
            for (int i = 0; i < first.Length; i++)
            {
                if (first[i].A == 0)
                    continue;
                if (stays[i])
                {
                    turned[i] = first[i];
                    continue;
                }

                double dx = i % width + 0.5 - middleX, dy = i / width + 0.5 - middleY;
                int fromX = (int)Math.Floor(middleX + dx * cos + dy * sin), fromY = (int)Math.Floor(middleY - dx * sin + dy * cos);
                turned[i] = NearestTurning(turning, fromX, fromY, width, height);
            }

            string key = Convert.ToBase64String(System.Runtime.InteropServices.MemoryMarshal.AsBytes(turned.AsSpan()));
            if (!written.TryGetValue(key, out string? path))
            {
                path = $"{SamusBodyPlace}/morph_ball_rolled_{side}_{written.Count}.png";
                _tree.WritePicture(path, width, height, turned);
                written[key] = path;
            }

            var shownStep = (JsonObject)lifted.DeepClone();
            shownStep["picture"] = path;
            shownStep["updates"] = 1;
            shown.Add(shownStep);
        }

        timelines.Add($"{BallLook}_{side}", SamusTimeline(shown, loopsTo: 0));
        return radius;
    }

    /// <summary>The colour of what turns at a place, or of its nearest pixel that is drawn where the place lies outside it.</summary>
    private static RgbaPixel NearestTurning(RgbaPixel[] turning, int x, int y, int width, int height)
    {
        if (x >= 0 && y >= 0 && x < width && y < height && turning[y * width + x].A != 0)
            return turning[y * width + x];
        RgbaPixel nearest = default;
        int best = int.MaxValue;
        for (int j = 0; j < turning.Length; j++)
        {
            if (turning[j].A == 0)
                continue;
            int dx = j % width - x, dy = j / width - y, distance = dx * dx + dy * dy;
            if (distance < best)
                (best, nearest) = (distance, turning[j]);
        }

        return nearest;
    }

    /// <summary>The box a picture draws in: its first column and row drawn, and the column and row past its last.</summary>
    private static (int Left, int Top, int Right, int Bottom) DrawnBox(RgbaPixel[] pixels, int width, int height)
    {
        int left = width, top = height, right = 0, bottom = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].A == 0)
                continue;
            int x = i % width, y = i / width;
            (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x + 1), Math.Max(bottom, y + 1));
        }

        return right == 0 ? throw new InvalidDataException("A picture of the morph ball draws nothing.") : (left, top, right, bottom);
    }
}
