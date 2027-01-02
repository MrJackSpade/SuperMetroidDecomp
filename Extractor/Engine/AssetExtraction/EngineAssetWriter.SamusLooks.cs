using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Samus;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Death;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Samus.Grapple;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;
using HudItem = SuperMetroid.Core.Samus.HudItem;
using P = SuperMetroid.Core.Samus.Poses.SamusPoseId;
using Seg = SuperMetroid.Core.Samus.Poses.SamusAnimationSegmentName;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// How Samus looks: her pictures, cut once in their sheet's own colours, and a timeline for every look the Godot game gives her,
/// each the old pose's own animation. The Godot game names a timeline for her look, the way she faces and her aim.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The family of sheets Samus, her shots and her effects are on.</summary>
    private const string SpriteFamily = AssetFamilyNames.SpriteSheetDirectoryName;

    /// <summary>Her suits, as her colours are named for them.</summary>
    private static readonly (string Name, SamusSuit Suit)[] SamusSuits =
        [("power", SamusSuit.Power), ("varia", SamusSuit.Varia), ("gravity", SamusSuit.Gravity)];

    /// <summary>The two sides she faces, as her timelines are named for them.</summary>
    private static readonly string[] SamusSides = ["right", "left"];

    /// <summary>What <see cref="SamusPictures"/> cut; null until it is first asked for.</summary>
    private EngineSheetPictures? _samusPictures;

    /// <summary>What the assets hold of Samus's body: which picture each frame of each pose shows, and how high it sits.</summary>
    private SamusBodyBinding SamusBody => _cartridge.SamusBody.Binding;

    /// <summary>The sheet her body's pictures are on.</summary>
    private static string SamusBodySheet => SpriteSheetDefinitions.FileNames[SpriteSheetId.SamusBody];

    /// <summary>
    /// Her body's pictures, cut once, in their sheet's own colours, onto canvases that are all alike, by the frame's
    /// name. Every colouring of her, her suits' own among them, is a change of those colours ("samus/colours.json"),
    /// so each picture some of whose colours are changed by region has its map of regions beside it.
    /// </summary>
    /// <remarks>A frame of her swing on the grapple beam that is another turned half round has no picture of its own (<see cref="SamusHalfRound"/>).</remarks>
    private EngineSheetPictures SamusPictures => _samusPictures ??= _sheets.CutNamed(
        _tree, SpriteFamily, SamusBodyPlace, SamusBodySheet, SamusBodyFrames.Where(frame => !SamusHalfRound.ContainsKey(frame)), shade: null, EngineSheets.FileName,
        regionMaps: true, roomFor: SamusBodyFrames);

    /// <summary>The names of every frame of her body's sheet.</summary>
    private IReadOnlyCollection<string> SamusBodyFrames => _sheets.FramesOf(SpriteFamily, SamusBodySheet);

    /// <summary>What <see cref="SamusHalfRound"/> found; null until it is first asked for.</summary>
    private Dictionary<string, string>? _samusHalfRound;

    /// <summary>
    /// The frames of her swing on the grapple beam that draw another of them turned half round about her canvas's middle, by
    /// name, each with the frame whose picture it is shown by (#5526). The swing's frames go round by equal shares of a
    /// turn, a whole turn after a whole turn, so the frame half round from one is that many frames after it.
    /// Where the two are not drawn alike, pixel for pixel, each keeps its own picture.
    /// </summary>
    private Dictionary<string, string> SamusHalfRound
    {
        get
        {
            if (_samusHalfRound is not null)
                return _samusHalfRound;
            EngineSheetPictures canvas = _sheets.CutNamed(
                _tree, SpriteFamily, SamusBodyPlace, SamusBodySheet, [], shade: null, EngineSheets.FileName, roomFor: SamusBodyFrames);
            var found = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (P pose in new[] { P.GrappleSwingRightPose, P.GrappleSwingLeftPose })
            {
                string Name(int frame) => new SamusBodyFrame(pose, new SamusAnimationFrame(Seg.Main, frame)).Name;
                int frames = SamusPoseTraits.Of(pose).Animation.Segment(Seg.Main).Delays.Count;
                for (int frame = GrappleSwingDirection.Count / 2; frame < frames; frame++)
                {
                    string own = Name(frame), other = Name(frame - GrappleSwingDirection.Count / 2);
                    if (!SamusBodyFrames.Contains(own) || !SamusBodyFrames.Contains(other) || found.ContainsKey(other)
                        || _sheets.HasRegions(SpriteFamily, SamusBodySheet, own) || _sheets.HasRegions(SpriteFamily, SamusBodySheet, other)
                        || _sheets.CanvasPixels(SpriteFamily, SamusBodySheet, own, canvas) is not { } shown
                        || _sheets.CanvasPixels(SpriteFamily, SamusBodySheet, other, canvas) is not { } drawn)
                        continue;
                    var turned = new RgbaPixel[drawn.Length];
                    PictureTurns.Turn<RgbaPixel>(drawn, canvas.Width, canvas.Height, PictureTurn.FlipX | PictureTurn.FlipY, turned);
                    if (turned.AsSpan().SequenceEqual(shown))
                        found.Add(own, other);
                }
            }

            return _samusHalfRound = found;
        }
    }

    /// <summary>The picture of one frame of her body's sheet; empty for a frame that shows nothing.</summary>
    /// <param name="frame">The frame's name on the sheet.</param>
    private string SamusPicture(string frame) =>
        _sheets.ShowsNothing(SpriteFamily, SamusBodySheet, frame) ? "" : SamusPictures.Of(frame);

    /// <summary>One step of a timeline of hers: a frame of a pose's animation shown for so many updates.</summary>
    /// <param name="Pose">The old pose.</param>
    /// <param name="Frame">The frame, by its segment and its place in that segment.</param>
    /// <param name="Updates">How many updates it is shown for, above nought.</param>
    private readonly partial record struct SamusStep(P Pose, SamusAnimationFrame Frame, int Updates);

    /// <summary>One step as a timeline writes it: the picture the frame shows, lifted as the assets lift it.</summary>
    /// <param name="step">The step; one shown for no updates, or whose frame has no picture, throws.</param>
    private TimelineStepData SamusStepWritten(SamusStep step)
    {
        if (step.Updates <= 0)
            throw new InvalidDataException($"Samus's pose {step.Pose} shows its frame {step.Frame} for no updates, which a timeline cannot.");
        if (!SamusBody.ShownFrames.TryPictureFrame(step.Pose, step.Frame, out SamusAnimationFrame picture))
            throw new InvalidDataException($"The installation has no picture for Samus's pose {step.Pose} at its frame {step.Frame}.");
        string frame = new SamusBodyFrame(step.Pose, picture).Name;

        // Turned in itself, where its canvas lies, and not about her place, which the swing lifts it from.
        TimelineStepData written = SamusHalfRound.TryGetValue(frame, out string? drawn)
            ? new() { Pieces = [new TimelinePieceData { Picture = SamusPicture(drawn), Turn = (int)(PictureTurn.FlipX | PictureTurn.FlipY) }], Updates = step.Updates }
            : new() { Picture = SamusPicture(frame), Updates = step.Updates };

        // The old game draws the picture so many pixels above her place.
        int rise = SamusBody.Gameplay.OriginRise(step.Pose, picture);
        if (rise != 0)
            written.Offset = new() { X = 0, Y = -rise };
        return written;
    }

    /// <summary>What follows a picture's name in its double's (<see cref="SamusDoubled"/>).</summary>
    private const string DoubleEnding = "b.png";

    /// <summary>
    /// One step of her run as two, of a picture and of its double: a picture of its own name, "run_0b.png" after
    /// "run_0.png", that the list of names draws from the first. The two look as the one did, and a mod that gives the
    /// first alone gives both; one that gives the double too draws the stride in twice as many, by giving nothing
    /// but pictures.
    /// </summary>
    /// <param name="step">The step, of a picture that lasts two updates at least.</param>
    private TimelineStepData[] SamusDoubled(SamusStep step)
    {
        TimelineStepData first = SamusStepWritten(step), second = SamusStepWritten(step);
        if (first.Picture is not { Length: > 0 } picture || step.Updates < 2)
            throw new InvalidDataException($"Samus's pose {step.Pose} has at its frame {step.Frame} no picture that can be shown as two.");
        second.Picture = picture[..^".png".Length] + DoubleEnding;
        _tree.WriteDrawnFrom(second.Picture, SamusPictures.Width, SamusPictures.Height, [new PicturePartData { Picture = picture, X = 0, Y = 0 }]);
        (first.Updates, second.Updates) = (step.Updates - step.Updates / 2, step.Updates / 2);
        return [first, second];
    }

    /// <summary>
    /// How many updates a picture she holds for good is drawn through before it comes round, and her breathing at least;
    /// and how many the way down from a jump's top is drawn through before it comes to that.
    /// </summary>
    private const int DrawnThrough = 120, TippingOver = 30;

    /// <summary>What a later picture drawn from another is named with after it, before its number; and one of the way down from a jump's top.</summary>
    private const string LaterPicture = "_p", SinkingPicture = "_s";

    /// <summary>The names already written as drawn from another picture: poses share pictures, and looks share poses.</summary>
    private readonly HashSet<string> _samusLater = new(StringComparer.Ordinal);

    /// <summary>
    /// A look's steps with each written in parts, a picture's first part showing it and the rest names of their own drawn
    /// from it: the look is as it was, and a mod draws it as finely as it likes by giving nothing but pictures. A step of
    /// three updates or fewer has a part an update, a longer one twenty-four a second. A picture held for good, and
    /// breathing, come round only after <see cref="DrawnThrough"/> updates or as near as whole breaths come.
    /// </summary>
    /// <param name="played">The steps, and the one it goes back to after the last, or null where it ends there.</param>
    /// <returns>The steps written, the one gone back to, and which step of <paramref name="played"/> each is a part of.</returns>
    private (List<TimelineStepData> Steps, int? LoopsTo, List<SamusStep> Of) SamusInParts((List<SamusStep> Steps, int? LoopsTo) played)
    {
        var written = new List<TimelineStepData>();
        var of = new List<SamusStep>();
        var shown = new Dictionary<string, int>(StringComparer.Ordinal);
        int? loopsTo = null;
        void Write(SamusStep step, int updates, int part, int parts)
        {
            TimelineStepData one = SamusStepWritten(step with { Updates = updates });
            if (one.Picture is { Length: > 0 } picture)
            {
                int before = shown.GetValueOrDefault(picture);
                shown[picture] = before + 1;
                if (before > 0)
                    one.Picture = SamusLater(picture, LaterPicture, before);
            }

            if (parts > 1)
                one.Part = [part, parts];
            written.Add(one);
            of.Add(step);
        }

        for (int at = 0; at < played.Steps.Count; at++)
        {
            SamusStep step = played.Steps[at];
            if (at == played.LoopsTo)
            {
                loopsTo = written.Count;
                List<SamusStep> round = played.Steps[at..];
                if (round.Count == 1 && step.Updates > 1)
                {
                    // Held for good: each four parts stand for ten updates, and share what holds a picture longer.
                    int[] parts = [.. SamusParts(DrawnThrough)];
                    for (int part = 0; part < parts.Length; part++)
                        Write(step, parts[part], part % 4, 4);
                    break;
                }

                if (round.TrueForAll(each => each.Updates >= 8))
                {
                    for (int breaths = DrawnThrough / round.Sum(each => each.Updates); breaths > 1; breaths--)
                        round.ForEach(Whole);
                }
            }

            Whole(step);
        }

        return (written, loopsTo, of);

        void Whole(SamusStep step)
        {
            int[] parts = [.. SamusParts(step.Updates)];
            for (int part = 0; part < parts.Length; part++)
                Write(step, parts[part], part, parts.Length);
        }
    }

    /// <summary>How long each part is of a step of so many updates (<see cref="SamusInParts"/>).</summary>
    /// <param name="updates">The step's updates.</param>
    private static IEnumerable<int> SamusParts(int updates)
    {
        if (updates <= 3)
            return Enumerable.Repeat(1, updates);
        if (updates == 4)
            return [2, 2];
        var parts = new List<int>();
        for (int left = updates; left > 0; left -= parts[^1])
            parts.Add(left is 1 or 2 ? left : left == 4 ? 2 : parts.Count % 2 == 0 ? 3 : 2);
        return parts;
    }

    /// <summary>The name of a later picture drawn from <paramref name="picture"/>, listed as drawn from it.</summary>
    /// <param name="picture">The picture it shows.</param>
    /// <param name="ending">What its name has after the picture's, before its number.</param>
    /// <param name="number">Its number.</param>
    private string SamusLater(string picture, string ending, int number)
    {
        string named = $"{picture[..^".png".Length]}{ending}{number}.png";
        if (_samusLater.Add(named))
            _tree.WriteDrawnFrom(named, SamusPictures.Width, SamusPictures.Height, [new PicturePartData { Picture = picture, X = 0, Y = 0 }]);
        return named;
    }

    /// <summary>
    /// The way down from a jump's top, in pictures drawn from the one the jump holds: she tips over, and then falls for as
    /// long as it lasts. Its own look only where a mod draws it, for the old game shows one picture all the way.
    /// </summary>
    /// <param name="held">The step the jump holds.</param>
    private (List<TimelineStepData> Steps, int LoopsTo) SamusSinking(SamusStep held)
    {
        int[] tipping = [.. SamusParts(TippingOver)], falling = [.. SamusParts(DrawnThrough)];
        var steps = new List<TimelineStepData>();
        foreach (int updates in tipping.Concat(falling))
        {
            TimelineStepData one = SamusStepWritten(held with { Updates = updates });
            one.Picture = SamusLater(one.Picture ?? throw new InvalidDataException($"Samus's jump {held.Pose} holds no picture."), SinkingPicture, steps.Count);
            one.Part = [steps.Count % 4, 4];
            steps.Add(one);
        }

        return (steps, tipping.Length);
    }

    /// <summary>A timeline of her body's pictures.</summary>
    /// <param name="steps">Its steps as they are written; none at all throws.</param>
    /// <param name="loopsTo">The step it goes back to after its last, from 0, or null where it ends there.</param>
    private TimelineData SamusTimeline(IEnumerable<TimelineStepData> steps, int? loopsTo)
    {
        List<TimelineStepData> written = [.. steps];
        if (written.Count == 0)
            throw new InvalidDataException("A timeline of Samus's shows no frame.");
        var timeline = new TimelineData
        {
            Steps = written,
            Offset = new() { X = SamusPictures.OffsetX, Y = SamusPictures.OffsetY },
        };
        if (loopsTo is { } to)
            timeline.LoopsTo = to;
        return timeline;
    }

    /// <summary>A timeline of steps of her poses.</summary>
    /// <param name="played">The steps, and the one it goes back to after the last, or null where it ends there.</param>
    private TimelineData SamusTimeline((List<SamusStep> Steps, int? LoopsTo) played) =>
        SamusTimeline(played.Steps.Select(SamusStepWritten), played.LoopsTo);

    /// <summary>The frames of one segment of a pose's animation, each for its own length.</summary>
    /// <param name="pose">The old pose whose animation it is.</param>
    /// <param name="segment">The segment, which the pose's animation must have.</param>
    private static List<SamusStep> SamusSegment(P pose, Seg segment)
    {
        SamusAnimationSegment played = SamusPoseTraits.Of(pose).Animation.Segment(segment);
        var steps = new List<SamusStep>();
        for (int frame = 0; frame < played.Delays.Count; frame++)
            steps.Add(new SamusStep(pose, new SamusAnimationFrame(segment, frame), played.Delays[frame]));
        return steps;
    }

    /// <summary>
    /// The steps a pose's animation plays, and the step it comes round to where it goes on for good. It is played from
    /// its first segment, or from <paramref name="from"/>: each segment's frames, then on as its end says. A segment
    /// that plays one again comes round to it; breathing comes round while her energy is not low; one that hands on to
    /// another pose ends the timeline, since what she does next is the Godot game's to say.
    /// </summary>
    /// <param name="pose">The pose.</param>
    /// <param name="from">The segment to begin at; the animation's first when not given.</param>
    /// <param name="oneSegment">Whether to play that one segment and no more: it comes round only if it plays itself again.</param>
    private static (List<SamusStep> Steps, int? LoopsTo) SamusPlayed(P pose, Seg? from = null, bool oneSegment = false)
    {
        IReadOnlyList<SamusAnimationSegment> segments = SamusPoseTraits.Of(pose).Animation.Segments;
        int IndexOf(Seg name)
        {
            for (int index = 0; index < segments.Count; index++)
            {
                if (segments[index].Name == name)
                    return index;
            }

            throw new InvalidDataException($"The animation of Samus's pose {pose} has no segment {name}.");
        }

        var steps = new List<SamusStep>();
        var firstStep = new Dictionary<Seg, int>();
        int at = from is { } named ? IndexOf(named) : 0;
        while (true)
        {
            SamusAnimationSegment segment = segments[at];
            if (firstStep.TryGetValue(segment.Name, out int round))
                return (steps, round);
            firstStep[segment.Name] = steps.Count;
            steps.AddRange(SamusSegment(pose, segment.Name));
            switch (segment.End)
            {
                case SamusAnimationRepeat repeat when firstStep.TryGetValue(repeat.Target.Segment, out int first):
                    return (steps, first + repeat.Target.Frame);
                case SamusAnimationRestart when firstStep.TryGetValue(segments[0].Name, out int start):
                    return (steps, start);
                case SamusAnimationLoopUnlessLowEnergy:
                    return (steps, firstStep[segment.Name]);
                case not null when oneSegment:
                    return (steps, null);
                case null when oneSegment:
                    return (steps, null);
                case null:
                    at++;
                    break;
                case SamusAnimationRepeat repeat:
                    if (repeat.Target.Frame != 0)
                        throw new InvalidDataException($"The animation of Samus's pose {pose} goes on into the middle of a segment it has not played.");
                    at = IndexOf(repeat.Target.Segment);
                    break;
                case SamusAnimationRestart:
                    at = 0;
                    break;
                case SamusAnimationCue cue when cue.ContinuesToNextSegment:
                    at++;
                    break;
                default:
                    return (steps, null);
            }
        }
    }

    /// <summary>One frame of a pose held for good.</summary>
    /// <param name="pose">The old pose.</param>
    /// <param name="frame">The one frame of its animation shown.</param>
    /// <returns>A single step that goes back to itself.</returns>
    private static (List<SamusStep> Steps, int? LoopsTo) SamusHeld(P pose, SamusAnimationFrame frame) => ([new SamusStep(pose, frame, 1)], 0);

    /// <summary>How far above her middle a pose's shots start; the two sides' poses must agree.</summary>
    /// <param name="right">The pose of the look facing right.</param>
    /// <param name="left">The pose of the same look facing left.</param>
    /// <returns>The height in pixels.</returns>
    private static int SamusShotHeight(P right, P left)
    {
        int height = SamusPoseTraits.Of(right).ProjectileHeight;
        return SamusPoseTraits.Of(left).ProjectileHeight == height
            ? height
            : throw new InvalidDataException($"Samus's poses {right} and {left} start their shots at different heights, which one height for the look cannot say.");
    }

    /// <summary>How far above her middle the shots of all of <paramref name="poses"/> start; they must agree.</summary>
    /// <param name="named">What the poses are of, in words, for the error.</param>
    /// <param name="poses">The poses, at least one.</param>
    /// <returns>The height in pixels.</returns>
    private static int SamusShotHeight(string named, params P[] poses)
    {
        int height = SamusPoseTraits.Of(poses[0]).ProjectileHeight;
        return poses.All(pose => SamusPoseTraits.Of(pose).ProjectileHeight == height)
            ? height
            : throw new InvalidDataException($"Samus's poses for {named} start their shots at different heights, which one height cannot say.");
    }

    /// <summary>
    /// Where the arm cannon's cover lies at each step of a timeline, or null when none of its steps shows the cover:
    /// for each step an empty group where the pose draws no cover, and otherwise the place of its middle from hers, lifted as
    /// the pose's art is, the way it aims and whether it lies in front of her body. The aims used are gathered into
    /// <paramref name="aims"/>.
    /// </summary>
    /// <param name="steps">The timeline's steps.</param>
    /// <param name="aims">The ways the cover has been found to aim so far; added to.</param>
    private List<ArmCannonPlaceData>? ArmCannonPlaces(List<SamusStep> steps, HashSet<SamusProjectileDirection> aims)
    {
        var places = new List<ArmCannonPlaceData>();
        bool shows = false;
        foreach (SamusStep step in steps)
        {
            SamusArmCannonPlacement placement = SamusBody.Gameplay.ArmCannon.Placement(step.Pose);
            if (placement.DrawOrder == SamusArmCannonDrawOrder.Hidden)
            {
                places.Add(new ArmCannonPlaceData());
                continue;
            }

            if (!placement.Offsets.TryGetValue(step.Frame, out Offset16<RoomPixels> offset))
                throw new InvalidDataException($"Samus's pose {step.Pose} draws the arm cannon's cover, but the installation has no place for it at its frame {step.Frame}.");
            SamusProjectileDirection aim = placement.Direction(step.Pose, step.Frame);
            aims.Add(aim);
            places.Add(new ArmCannonPlaceData
            {
                // The old game places the cover by its corner.
                X = offset.X + ArmCannonCoverSize / 2,
                Y = offset.Y - SamusBody.Gameplay.ArtOrigin(step.Pose) + ArmCannonCoverSize / 2,
                Aim = EngineSheets.FileName(aim.ToString()),
                // The old game lists its sprites frontmost first: a cover drawn before her body lies in front of it.
                InFront = placement.DrawOrder == SamusArmCannonDrawOrder.BeforeBody,
            });
            shows = true;
        }

        return shows ? places : null;
    }

    /// <summary>How many pixels the arm cannon's cover is across and down: one small sprite of the old game's.</summary>
    private const int ArmCannonCoverSize = 8;

    /// <summary>
    /// What turns the pictures of the arm cannon's cover to aim <paramref name="aim"/>: those drawn straight up as she faces
    /// right, or for a diagonal those drawn up and to the right.
    /// </summary>
    /// <param name="aim">The way the cover aims.</param>
    private static PictureTurn ArmCannonTurn(SamusProjectileDirection aim) => aim switch
    {
        SamusProjectileDirection.UpFacingRight or SamusProjectileDirection.UpRight => PictureTurn.None,
        SamusProjectileDirection.UpFacingLeft or SamusProjectileDirection.UpLeft => PictureTurn.FlipX,
        SamusProjectileDirection.DownFacingRight => PictureTurn.FlipY,
        SamusProjectileDirection.DownFacingLeft => PictureTurn.FlipX | PictureTurn.FlipY,
        SamusProjectileDirection.Right or SamusProjectileDirection.DownRight => PictureTurn.SwapAxes | PictureTurn.FlipX,
        SamusProjectileDirection.Left or SamusProjectileDirection.DownLeft => PictureTurn.SwapAxes,
        _ => throw new InvalidDataException($"The arm cannon's cover has no turn to aim {aim}."),
    };

    /// <summary>
    /// The drawing of the arm cannon's cover shown aiming <paramref name="aim"/>, by the word its pictures are named with:
    /// one for the ways straight along an axis and one for the diagonals. Slightly open, the old game draws it otherwise aiming
    /// left and right than up and down, no turn of the one being the other, so that is a drawing of its own.
    /// </summary>
    /// <param name="aim">The way the cover aims.</param>
    /// <param name="frame">How far open it is.</param>
    private static string ArmCannonDrawing(SamusProjectileDirection aim, SamusArmCannonCoverFrame frame) => aim switch
    {
        SamusProjectileDirection.UpRight or SamusProjectileDirection.UpLeft or SamusProjectileDirection.DownRight or SamusProjectileDirection.DownLeft => "diagonal",
        SamusProjectileDirection.Right or SamusProjectileDirection.Left when frame == SamusArmCannonCoverFrame.SlightlyOpen => "level",
        _ => "straight",
    };

    /// <summary>
    /// The arm cannon's cover: how long what she has selected must stay as it is before the cover opens or closes, what
    /// opens it, its pictures for each way it aims (slightly, half and fully open) and how the game turns them there, where
    /// their corner lies from the cover's middle, and its <paramref name="places"/> by timeline. The pictures lie as they are
    /// drawn aiming up, or up and to the right, and every aim the old game draws is held to them turned (#5507).
    /// </summary>
    /// <param name="places">Where the cover lies at each step of each timeline that shows it, by the timeline's name.</param>
    /// <param name="aims">Every way the cover aims in those, each of which gets its three pictures; the first of each drawing's is the one written.</param>
    /// <exception cref="InvalidDataException">A frame of the cover is not one small sprite from its place, or not the picture it shares, turned.</exception>
    private ArmCannonData ArmCannonWritten(Dictionary<string, List<ArmCannonPlaceData>> places, IReadOnlyCollection<SamusProjectileDirection> aims)
    {
        SamusArmCannonCoverFrame[] opening = [SamusArmCannonCoverFrame.SlightlyOpen, SamusArmCannonCoverFrame.HalfOpen, SamusArmCannonCoverFrame.FullyOpen];
        // The picture of an aim in one stage of the opening, turned back to lie as the one it shares does.
        string Picture(SamusProjectileDirection aim, SamusArmCannonCoverFrame opened)
        {
            string frame = SamusOverlaySheetDefinitions.ArmCannonFrame(aim, opened);
            if (_sheets.SpriteSize(SpriteSheetId.SamusOverlays, frame) != (ArmCannonCoverSize, ArmCannonCoverSize, 0, 0))
                throw new InvalidDataException($"The arm cannon's cover {frame} is not one sprite of {ArmCannonCoverSize} by {ArmCannonCoverSize} pixels with its corner at its place.");
            return SharedSprite(
                SpriteSheetId.SamusOverlays, frame, PictureTurns.Undoing(ArmCannonTurn(aim)),
                $"samus/arm_cannon/{ArmCannonDrawing(aim, opened)}_{EngineSheets.FileName(opened.ToString())}.png");
        }

        var shown = new Dictionary<string, ArmCannonAimData>(StringComparer.Ordinal);
        foreach (SamusProjectileDirection aim in aims)
        {
            shown[EngineSheets.FileName(aim.ToString())] = new ArmCannonAimData
            {
                Pictures = EngineNames.List(opening.Select(opened => Picture(aim, opened))),
                Turn = (int)ArmCannonTurn(aim),
            };
        }

        // What she has selected, as the Godot game names it.
        static string Selection(HudItem item) => item switch
        {
            HudItem.Beam => "",
            HudItem.Missile => "missiles",
            HudItem.SuperMissile => "super_missiles",
            HudItem.PowerBomb => "power_bombs",
            HudItem.Grapple => "grapple_beam",
            HudItem.XRay => "xray_scope",
            _ => throw new InvalidDataException($"Samus's selection {item} has no name in the Godot game."),
        };

        return new ArmCannonData
        {
            SteadyUpdates = SamusArmCannonDefinitions.StableSelectionUpdates,
            OpenedBy = EngineNames.List(Enum.GetValues<HudItem>().Where(SamusArmCannonOpening.Opens).Select(item => Selection(item))),
            Offset = new() { X = -ArmCannonCoverSize / 2, Y = -ArmCannonCoverSize / 2 },
            Aims = shown,
            Places = places,
        };
    }

    /// <summary>
    /// Writes every timeline of Samus's into <paramref name="timelines"/>, into <paramref name="heights"/> how far
    /// above her middle the shots of each look start: by the look's name, and by the look's and the aim's where an aim has
    /// a pose of its own, and into <paramref name="coverPlaces"/> where the arm cannon's cover lies at each step of each
    /// timeline that shows it, gathering the ways it aims into <paramref name="coverAims"/>.
    /// </summary>
    /// <param name="timelines">Her timelines by name; added to.</param>
    /// <param name="heights">The shots' heights in pixels, by look, or by look and aim; added to.</param>
    /// <param name="coverPlaces">The cover's places by the name of the timeline; added to.</param>
    /// <param name="coverAims">The ways the cover aims; added to.</param>
    private void WriteSamusLooks(
        Dictionary<string, TimelineData> timelines, Dictionary<string, int> heights, Dictionary<string, List<ArmCannonPlaceData>> coverPlaces,
        HashSet<SamusProjectileDirection> coverAims)
    {
        void AddInParts(string name, (List<SamusStep> Steps, int? LoopsTo) played)
        {
            (List<TimelineStepData> steps, int? loopsTo, List<SamusStep> of) = SamusInParts(played);
            timelines.Add(name, SamusTimeline(steps, loopsTo));
            if (ArmCannonPlaces(of, coverAims) is { } places)
                coverPlaces.Add(name, places);
        }

        void AddSinking(string name, SamusStep held)
        {
            (List<TimelineStepData> steps, int loopsTo) = SamusSinking(held);
            timelines.Add(name, SamusTimeline(steps, loopsTo));
            if (ArmCannonPlaces([.. steps.Select(_ => held)], coverAims) is { } places)
                coverPlaces.Add(name, places);
        }

        void Add(string name, (List<SamusStep> Steps, int? LoopsTo) played)
        {
            timelines.Add(name, SamusTimeline(played));
            if (ArmCannonPlaces(played.Steps, coverAims) is { } places)
                coverPlaces.Add(name, places);
        }

        // Her run, each picture followed by its double, for a mod to draw the stride in twice as many (SamusDoubled).
        void Running(string? aim, P right, P left)
        {
            string held = aim is null ? "" : "_" + aim;
            foreach ((string name, P pose) in new[] { ($"running_right{held}", right), ($"running_left{held}", left) })
            {
                (List<SamusStep> steps, int? loopsTo) = SamusPlayed(pose);
                if (loopsTo != 0)
                    throw new InvalidDataException($"Samus's run {pose} does not come round to its first picture, and is not one stride.");
                timelines.Add(name, SamusTimeline(steps.SelectMany(SamusDoubled), loopsTo));
                if (ArmCannonPlaces([.. steps.SelectMany(step => new[] { step, step })], coverAims) is { } places)
                    coverPlaces.Add(name, places);
            }

            heights["running" + held] = SamusShotHeight(right, left);
        }

        // A look, or a look with one aim, shown by one old pose for each side.
        void Look(string look, string? aim, P right, P left, Seg? from = null, bool oneSegment = false, string suffix = "")
        {
            string held = aim is null ? "" : "_" + aim;
            foreach ((string side, P pose) in new[] { ("right", right), ("left", left) })
            {
                (List<SamusStep> Steps, int? LoopsTo) played = SamusPlayed(pose, from, oneSegment);
                AddInParts($"{look}_{side}{held}{suffix}", played);
                if (look == "jumping")
                    AddSinking($"{look}_sinking_{side}{held}{suffix}", played.Steps[^1]);
            }

            if (suffix.Length == 0)
                heights[aim is null ? look : $"{look}_{aim}"] = SamusShotHeight(right, left);
        }

        // The pictures shown once as one look gives way to another.
        void Passing(string from, string to, P right, P left, string held = "")
        {
            string suffix = held.Length == 0 ? "" : "_" + held;
            AddInParts($"{from}_to_{to}_right{suffix}", SamusPlayed(right));
            AddInParts($"{from}_to_{to}_left{suffix}", SamusPlayed(left));
        }

        Look("standing", null, P.FacingRightNormalPose, P.FacingLeftNormalPose);
        Look("standing", null, P.FacingRightNormalPose, P.FacingLeftNormalPose, from: Seg.LowEnergyBreathe, suffix: "_low");
        Look("standing", "up", P.StandingAimUpRightPose, P.StandingAimUpLeftPose);
        Look("standing", "diagonal_up", P.StandingAimDiagonalUpRightPose, P.StandingAimDiagonalUpLeftPose);
        Look("standing", "diagonal_down", P.StandingAimDiagonalDownRightPose, P.StandingAimDiagonalDownLeftPose);

        // Stopped against a wall she has run into, level and aiming diagonally up and down.
        Look("wall_stopped", null, P.RanIntoWallRightPose, P.RanIntoWallLeftPose);
        Look("wall_stopped", "diagonal_up", P.RanIntoWallAimUpRightPose, P.RanIntoWallAimUpLeftPose);
        Look("wall_stopped", "diagonal_down", P.RanIntoWallAimDownRightPose, P.RanIntoWallAimDownLeftPose);

        Running(null, P.MovingRightNormalPose, P.MovingLeftNormalPose);
        Running("diagonal_up", P.RunningAimDiagonalUpRightPose, P.RunningAimDiagonalUpLeftPose);
        Running("diagonal_down", P.RunningAimDiagonalDownRightPose, P.RunningAimDiagonalDownLeftPose);

        // Running with her arm held out, once the attack has been held in a run aiming level.
        Running("arm_out", P.MovingRightGunExtendedPose, P.MovingLeftGunExtendedPose);

        // The Godot Samus, like the old turning poses, faces the way she turns to from the turn's start.
        Look("turning", null, P.TurningLeftToRightPose, P.TurningRightToLeftPose);
        Look("turning", "up", P.TurningLeftToRightAimUpPose, P.TurningRightToLeftAimUpPose);
        Look("turning", "diagonal_up", P.TurningLeftToRightAimDiagonalUpPose, P.TurningRightToLeftAimDiagonalUpPose);
        Look("turning", "diagonal_down", P.TurningLeftToRightAimDiagonalDownPose, P.TurningRightToLeftAimDiagonalDownPose);

        // The turn a moonwalk makes with the jump has poses of its own, by the moonwalk's aim, and fires the shot the
        // moonwalk hands it from their heights. She faces the way she turns to, so the pose that turns to the right is
        // the right-facing one.
        Look("moonwalk_jump_turn", null, P.MoonwalkTurnToSpinJumpRightPose, P.MoonwalkTurnToSpinJumpLeftPose);
        Look("moonwalk_jump_turn", "diagonal_up", P.MoonwalkTurnToSpinJumpAimUpRightPose, P.MoonwalkTurnToSpinJumpAimUpLeftPose);
        Look("moonwalk_jump_turn", "diagonal_down", P.MoonwalkTurnToSpinJumpAimDownRightPose, P.MoonwalkTurnToSpinJumpAimDownLeftPose);

        Look("crouching", null, P.CrouchingRightPose, P.CrouchingLeftPose);
        Look("crouching", null, P.CrouchingRightPose, P.CrouchingLeftPose, from: Seg.LowEnergyBreathe, suffix: "_low");
        Look("crouching", "up", P.CrouchingAimUpRightPose, P.CrouchingAimUpLeftPose);
        Look("crouching", "diagonal_up", P.CrouchingAimDiagonalUpRightPose, P.CrouchingAimDiagonalUpLeftPose);
        Look("crouching", "diagonal_down", P.CrouchingAimDiagonalDownRightPose, P.CrouchingAimDiagonalDownLeftPose);

        Look("jumping", null, P.NeutralJumpRightPose, P.NeutralJumpLeftPose);
        Look("jumping", "up", P.NormalJumpAimUpRightPose, P.NormalJumpAimUpLeftPose);
        Look("jumping", "down", P.NormalJumpAimDownRightPose, P.NormalJumpAimDownLeftPose);
        Look("jumping", "diagonal_up", P.NormalJumpAimDiagonalUpRightPose, P.NormalJumpAimDiagonalUpLeftPose);
        Look("jumping", "diagonal_down", P.NormalJumpAimDiagonalDownRightPose, P.NormalJumpAimDiagonalDownLeftPose);

        // Aiming level in a jump: steering the way she faces, and with her arm held out.
        Look("jumping", "moving", P.NormalJumpForwardRightPose, P.NormalJumpForwardLeftPose);
        Look("jumping", "arm_out", P.NormalJumpGunExtendedRightPose, P.NormalJumpGunExtendedLeftPose);

        Look("falling", null, P.FallingRightPose, P.FallingLeftPose);
        Look("falling", "up", P.FallingAimUpRightPose, P.FallingAimUpLeftPose);
        Look("falling", "down", P.FallingAimDownRightPose, P.FallingAimDownLeftPose);
        Look("falling", "diagonal_up", P.FallingAimDiagonalUpRightPose, P.FallingAimDiagonalUpLeftPose);
        Look("falling", "diagonal_down", P.FallingAimDiagonalDownRightPose, P.FallingAimDiagonalDownLeftPose);
        Look("falling", "arm_out", P.FallingGunExtendedRightPose, P.FallingGunExtendedLeftPose);

        // A plain fall that has reached its fast-fall speed: the fast fall's picture, then its held one over and over.
        Look("falling", "fast", P.FallingRightPose, P.FallingLeftPose, from: Seg.FastFall);

        // Turning in the air, out of a jump and out of a fall. She faces the new way from the turn's start, so the
        // pose that turns to the right is the right-facing look. A turn made aiming diagonally down shows the turn
        // that aims straight down, as the old choice of poses has it, and there is none aiming diagonally down.
        Look("air_turning_jump", null, P.TurningLeftToRightJumpPose, P.TurningRightToLeftJumpPose);
        Look("air_turning_jump", "up", P.TurningLeftToRightJumpAimUpPose, P.TurningRightToLeftJumpAimUpPose);
        Look("air_turning_jump", "down", P.TurningLeftToRightJumpAimDownPose, P.TurningRightToLeftJumpAimDownPose);
        Look("air_turning_jump", "diagonal_up", P.TurningLeftToRightJumpAimDiagonalUpPose, P.TurningRightToLeftJumpAimDiagonalUpPose);
        Look("air_turning_jump", "diagonal_down", P.TurningLeftToRightJumpAimDownPose, P.TurningRightToLeftJumpAimDownPose);
        Look("air_turning_fall", null, P.TurningLeftToRightFallingPose, P.TurningRightToLeftFallingPose);
        Look("air_turning_fall", "up", P.TurningLeftToRightFallingAimUpPose, P.TurningRightToLeftFallingAimUpPose);
        Look("air_turning_fall", "down", P.TurningLeftToRightFallingAimDownPose, P.TurningRightToLeftFallingAimDownPose);
        Look("air_turning_fall", "diagonal_up", P.TurningLeftToRightFallingAimDiagonalUpPose, P.TurningRightToLeftFallingAimDiagonalUpPose);
        Look("air_turning_fall", "diagonal_down", P.TurningLeftToRightFallingAimDownPose, P.TurningRightToLeftFallingAimDownPose);

        // The kick off the wall, and each of the spins it goes into once the kick has been shown: the Godot game
        // chooses among them as the old pose's own cue does.
        Look("wall_jumping", null, P.WallJumpRightPose, P.WallJumpLeftPose, from: Seg.Launch, oneSegment: true);
        Look("wall_jump_spinning", null, P.WallJumpRightPose, P.WallJumpLeftPose, from: Seg.OrdinarySpin, oneSegment: true);
        Look("wall_jump_space", null, P.WallJumpRightPose, P.WallJumpLeftPose, from: Seg.SpaceJumpSpin, oneSegment: true);
        Look("wall_jump_screw", null, P.WallJumpRightPose, P.WallJumpLeftPose, from: Seg.ScrewAttackSpin, oneSegment: true);
        Look("spin_jumping", null, P.SpinJumpRightPose, P.SpinJumpLeftPose);
        Look("space_jumping", null, P.SpaceJumpRightPose, P.SpaceJumpLeftPose);
        Look("screw_attacking", null, P.ScrewAttackRightPose, P.ScrewAttackLeftPose);

        // The braced picture each kind of spin shows for as long as it is ready to jump off a wall it has found.
        Look("spin_jumping_wall_ready", null, P.SpinJumpRightPose, P.SpinJumpLeftPose, from: Seg.WallJumpReady, oneSegment: true);
        Look("space_jumping_wall_ready", null, P.SpaceJumpRightPose, P.SpaceJumpLeftPose, from: Seg.WallJumpReady, oneSegment: true);
        Look("screw_attacking_wall_ready", null, P.ScrewAttackRightPose, P.ScrewAttackLeftPose, from: Seg.WallJumpReady, oneSegment: true);
        // The ball's timelines are its roll, written by WriteBallRoll; its shots start as its poses' do.
        heights["morph_ball"] = SamusShotHeight(P.MorphBallGroundRightPose, P.MorphBallGroundLeftPose);
        Look("knocked_back", null, P.KnockbackRightPose, P.KnockbackLeftPose);
        // Rebirth faces her in a boost the way it carries her, the cartridge's pose's own facing. The cartridge names its
        // boost poses the other way, by how she is drawn: a boost carrying her right is DamageBoostLeftPose, drawn facing
        // left and flipping backwards (#4503).
        Look("damage_boost", null, P.DamageBoostLeftPose, P.DamageBoostRightPose);

        Look("moonwalking", null, P.MoonwalkFacingRightPose, P.MoonwalkFacingLeftPose);
        Look("moonwalking", "diagonal_up", P.MoonwalkAimUpRightPose, P.MoonwalkAimUpLeftPose);
        Look("moonwalking", "diagonal_down", P.MoonwalkAimDownRightPose, P.MoonwalkAimDownLeftPose);

        Look("grabbed", null, P.DraygonGrabbedNeutralRightPose, P.DraygonGrabbedNeutralLeftPose);
        Look("grabbed", "diagonal_up", P.DraygonGrabbedAimUpRightPose, P.DraygonGrabbedAimUpLeftPose);
        Look("grabbed", "diagonal_down", P.DraygonGrabbedAimDownRightPose, P.DraygonGrabbedAimDownLeftPose);
        Look("grabbed", "firing", P.DraygonGrabbedFiringRightPose, P.DraygonGrabbedFiringLeftPose);
        Look("grabbed", "moving", P.DraygonGrabbedMovingRightPose, P.DraygonGrabbedMovingLeftPose);

        Look("shinespark_windup", null, P.ShinesparkWindupRightPose, P.ShinesparkWindupLeftPose);
        Look("shinespark_horizontal", null, P.ShinesparkHorizontalRightPose, P.ShinesparkHorizontalLeftPose);
        Look("shinespark_vertical", null, P.ShinesparkVerticalRightPose, P.ShinesparkVerticalLeftPose);
        Look("shinespark_diagonal", null, P.ShinesparkDiagonalRightPose, P.ShinesparkDiagonalLeftPose);

        // Held in place by the grapple's line, standing or crouched. A line fired straight down holds her in the
        // down-left pose whichever way she faces, crouched or not, as the old table of connections has it.
        Look("grapple_standing", null, P.GrappleStandingRightPose, P.GrappleStandingLeftPose);
        Look("grapple_standing", "diagonal_down", P.GrappleStandingDownRightPose, P.GrappleStandingDownLeftPose);
        Look("grapple_standing", "down", P.GrappleStandingDownLeftPose, P.GrappleStandingDownLeftPose);
        Look("grapple_crouching", null, P.GrappleCrouchingRightPose, P.GrappleCrouchingLeftPose);
        Look("grapple_crouching", "diagonal_down", P.GrappleCrouchingDownRightPose, P.GrappleCrouchingDownLeftPose);
        Look("grapple_crouching", "down", P.GrappleStandingDownLeftPose, P.GrappleStandingDownLeftPose);

        // Against a wall, holding on by the line: each pose is named for the side she is on, and faces the other way.
        Look("grapple_wall_contact", null, P.GrappleWallContactLeftPose, P.GrappleWallContactRightPose);

        // Swinging, she is shown one of so many ways by the way the line runs from her. Half the ways are the other half
        // turned half round, and are shown by their pictures (SamusHalfRound).
        for (int way = 0; way < GrappleSwingDirection.Count; way++)
        {
            SamusAnimationFrame frame = new GrappleSwingPicture(GrappleSwingDirection.FromNumber(way)).AnimationFrame;
            Add($"grappling_{way}_right", SamusHeld(P.GrappleSwingRightPose, frame));
            Add($"grappling_{way}_left", SamusHeld(P.GrappleSwingLeftPose, frame));
        }

        // Looking through the scope, her head is held one of five ways.
        (string Name, SamusAnimationFrame Frame)[] scope =
        [
            ("up", XrayScopeDefinitions.Aims.Up), ("raised", XrayScopeDefinitions.Aims.Raised), ("level", XrayScopeDefinitions.Aims.Level),
            ("lowered", XrayScopeDefinitions.Aims.Lowered), ("down", XrayScopeDefinitions.Aims.Down),
        ];
        foreach ((string name, SamusAnimationFrame frame) in scope)
        {
            Add($"xray_standing_{name}_right", SamusHeld(P.XrayingStandingRightPose, frame));
            Add($"xray_standing_{name}_left", SamusHeld(P.XrayingStandingLeftPose, frame));
            Add($"xray_crouching_{name}_right", SamusHeld(P.XrayingCrouchingRightPose, frame));
            Add($"xray_crouching_{name}_left", SamusHeld(P.XrayingCrouchingLeftPose, frame));
        }

        // Facing out of the screen: in a station, in the gunship, on an elevator, taking a suit.
        SamusAnimationFrame still = new(Seg.Still, 0);
        Add("facing_forward", SamusHeld(P.ForwardFacingPowerSuitPose, still));
        Add("collecting_suit", SamusHeld(P.ForwardFacingPowerSuitPose, still));

        // The old game has one pose facing out of the screen for the power suit and another for the other two.
        Add("facing_forward_suited", SamusHeld(P.ForwardFacingSuitedPose, still));
        Add("collecting_suit_suited", SamusHeld(P.ForwardFacingSuitedPose, still));

        // Appearing where a saved game is taken up: the front view's appearance, played through to the picture it
        // rests on. Its first picture is given as the game loads and counted down from her first update, so it shows
        // for an update less than it is given.
        foreach ((string name, P pose) in new[] { ("appearing", P.ForwardFacingPowerSuitPose), ("appearing_suited", P.ForwardFacingSuitedPose) })
        {
            (List<SamusStep> steps, int? loopsTo) = SamusPlayed(pose, Seg.Appearance);
            steps[0] = steps[0] with { Updates = SuperMetroid.Core.World.SavedGameAppearanceDefinitions.FirstFrameTimer - 1 };
            Add(name, (steps, loopsTo));
        }

        // A crystal flash: she rises, glows while her ammunition is taken, and finishes standing.
        foreach ((string side, P pose, P standing) in new[]
        {
            ("right", P.CrystalFlashRightPose, P.FacingRightNormalPose),
            ("left", P.CrystalFlashLeftPose, P.FacingLeftNormalPose),
        })
        {
            // A picture the flash itself turns to is given the flash's own hold, which is counted down on the update
            // it is given: it shows for an update less.
            static SamusStep TurnedTo(SamusStep first) => first with { Updates = CrystalFlashDefinitions.PhasePictureHold - 1 };

            List<SamusStep> steps = [.. SamusSegment(pose, Seg.Rise)];
            int risen = steps.Sum(step => step.Updates);
            List<SamusStep> rising = SamusSegment(pose, Seg.Rising);
            while (risen < CrystalFlashDefinitions.RaiseUpdates)
            {
                steps.AddRange(rising);
                risen += rising.Sum(step => step.Updates);
            }

            // The glow's first picture is turned to as the rise ends, and the glow comes round from its second.
            List<SamusStep> glowing = SamusSegment(pose, Seg.Glow);
            steps.Add(TurnedTo(glowing[0]));
            int glow = steps.Count;
            steps.AddRange(glowing.Skip(1));
            steps.Add(glowing[0]);
            Add($"crystal_flash_{side}", (steps, glow));

            // The finish is turned to as the last of her ammunition is taken, and ends with her standing.
            List<SamusStep> finish = SamusSegment(pose, Seg.Finish);
            finish[0] = TurnedTo(finish[0]);
            finish.Add(SamusPlayed(standing).Steps[0] with { Updates = 1 });
            Add($"crystal_flash_finish_{side}", (finish, finish.Count - 1));
        }

        // Drained. The old game shows the left-facing crouch whichever way she faces for all but kneeling and rising,
        // so those looks are written once, for either side.
        Add("drained_pinned", SamusPlayed(SamusDrainedAnimationDefinitions.RainbowBeamKnockbackPose));
        Add("drained_right", SamusPlayed(P.DrainedCrouchingRightPose, Seg.Held));
        Add("drained_left", SamusPlayed(P.DrainedCrouchingLeftPose, Seg.Held));
        Add("drained_struggling", SamusPlayed(SamusDrainedAnimationDefinitions.GetUpPose, Seg.FailedStand, oneSegment: true));
        Add("drained_getting_up_right", SamusPlayed(P.DrainedCrouchingRightPose, Seg.StandUp, oneSegment: true));
        Add("drained_getting_up_left", SamusPlayed(P.DrainedCrouchingLeftPose, Seg.StandUp, oneSegment: true));

        // Released by what drained her, she shows the release's place for its timer and then stands up, as the old
        // game sets the crouch's frame there and lets the animation run on into its stand-up: the rainbow beam leaves
        // her in the left-facing crouch, the giant Metroid in either. The place is named in the left-facing animation;
        // in the right-facing one it lands on the sixth picture of the held crouch, as the cartridge reads it there.
        List<SamusStep> releasedLeft = [new(P.DrainedCrouchingLeftPose, SamusDrainedAnimationDefinitions.ReleaseCrouchingFrame.Frame, SamusDrainedAnimationDefinitions.SetFrameTimer)];
        releasedLeft.AddRange(SamusSegment(P.DrainedCrouchingLeftPose, Seg.StandUp));
        Add("drained_released_left", (releasedLeft, null));
        List<SamusStep> releasedRight = [new(P.DrainedCrouchingRightPose, new SamusAnimationFrame(Seg.Held, 5), SamusDrainedAnimationDefinitions.SetFrameTimer)];
        releasedRight.AddRange(SamusSegment(P.DrainedCrouchingRightPose, Seg.StandUp));
        Add("drained_released_right", (releasedRight, null));
        Add("drained_standing_right", SamusPlayed(P.DrainedStandingRightPose));
        Add("drained_standing_left", SamusPlayed(P.DrainedStandingLeftPose));
        Add("drained_frozen", SamusPlayed(SamusDrainedAnimationDefinitions.GetUpPose, Seg.Frozen));

        WriteSamusDeath(timelines);

        // Landing, crouching and curling up each pass through a picture or two of their own.
        // A landing out of a jump or a fall is by the way she aims, as the old table of landings has it: its own
        // pictures aiming up and diagonally, the firing landing aiming level with the attack held, and the plain one
        // aiming level or straight down.
        // Her shots leave from a height of their own while she settles from any landing, and while a jump gathers.
        heights["landing"] = SamusShotHeight(
            "landing",
            P.NormalLandingRightPose, P.NormalLandingLeftPose, P.LandingAimUpRightPose, P.LandingAimUpLeftPose,
            P.LandingAimDiagonalUpRightPose, P.LandingAimDiagonalUpLeftPose, P.LandingAimDiagonalDownRightPose, P.LandingAimDiagonalDownLeftPose,
            P.FiringLandingRightPose, P.FiringLandingLeftPose, P.SpinLandingRightPose, P.SpinLandingLeftPose);
        heights["jump_start"] = SamusShotHeight(
            "a jump's gathering",
            P.NeutralJumpTransitionRightPose, P.NeutralJumpTransitionLeftPose,
            P.NormalJumpTransitionAimUpRightPose, P.NormalJumpTransitionAimUpLeftPose,
            P.NormalJumpTransitionAimDiagonalUpRightPose, P.NormalJumpTransitionAimDiagonalUpLeftPose,
            P.NormalJumpTransitionAimDiagonalDownRightPose, P.NormalJumpTransitionAimDiagonalDownLeftPose);

        // She can fire while she crouches down and while she stands up, from heights those poses have of their own,
        // by the way she aims.
        heights["changing_to_crouch"] = SamusShotHeight(P.CrouchingTransitionRightPose, P.CrouchingTransitionLeftPose);
        heights["changing_to_stand"] = SamusShotHeight(P.StandingTransitionRightPose, P.StandingTransitionLeftPose);
        heights["changing_to_crouch_up"] = SamusShotHeight(P.CrouchingTransitionAimUpRightPose, P.CrouchingTransitionAimUpLeftPose);
        heights["changing_to_stand_up"] = SamusShotHeight(P.StandingTransitionAimUpRightPose, P.StandingTransitionAimUpLeftPose);
        heights["changing_to_crouch_diagonal_up"] = SamusShotHeight(P.CrouchingTransitionAimDiagonalUpRightPose, P.CrouchingTransitionAimDiagonalUpLeftPose);
        heights["changing_to_stand_diagonal_up"] = SamusShotHeight(P.StandingTransitionAimDiagonalUpRightPose, P.StandingTransitionAimDiagonalUpLeftPose);
        heights["changing_to_crouch_diagonal_down"] = SamusShotHeight(P.CrouchingTransitionAimDiagonalDownRightPose, P.CrouchingTransitionAimDiagonalDownLeftPose);
        heights["changing_to_stand_diagonal_down"] = SamusShotHeight(P.StandingTransitionAimDiagonalDownRightPose, P.StandingTransitionAimDiagonalDownLeftPose);


        foreach (string from in new[] { "falling", "jumping" })
        {
            Passing(from, "standing", P.NormalLandingRightPose, P.NormalLandingLeftPose);
            Passing(from, "standing", P.LandingAimUpRightPose, P.LandingAimUpLeftPose, held: "up");
            Passing(from, "standing", P.LandingAimDiagonalUpRightPose, P.LandingAimDiagonalUpLeftPose, held: "diagonal_up");
            Passing(from, "standing", P.LandingAimDiagonalDownRightPose, P.LandingAimDiagonalDownLeftPose, held: "diagonal_down");
            Passing(from, "standing", P.FiringLandingRightPose, P.FiringLandingLeftPose, held: "firing");
        }
        foreach (string spin in new[]
                 {
                     "spin_jumping", "space_jumping", "screw_attacking",
                     "spin_jumping_wall_ready", "space_jumping_wall_ready", "screw_attacking_wall_ready",
                 })
        {
            Passing(spin, "standing", P.SpinLandingRightPose, P.SpinLandingLeftPose);
            Passing(spin, "morph_ball", P.MorphingTransitionRightPose, P.MorphingTransitionLeftPose);
        }

        // A wall jump lands as a spin does.
        Passing("wall_jumping", "standing", P.SpinLandingRightPose, P.SpinLandingLeftPose);
        Passing("wall_jump_spinning", "standing", P.SpinLandingRightPose, P.SpinLandingLeftPose);
        Passing("wall_jump_space", "standing", P.SpinLandingRightPose, P.SpinLandingLeftPose);
        Passing("wall_jump_screw", "standing", P.SpinLandingRightPose, P.SpinLandingLeftPose);

        Passing("standing", "crouching", P.CrouchingTransitionRightPose, P.CrouchingTransitionLeftPose);
        Passing("wall_stopped", "crouching", P.CrouchingTransitionRightPose, P.CrouchingTransitionLeftPose);
        Passing("crouching", "standing", P.StandingTransitionRightPose, P.StandingTransitionLeftPose);
        foreach (string from in new[] { "crouching", "falling", "jumping" })
            Passing(from, "morph_ball", P.MorphingTransitionRightPose, P.MorphingTransitionLeftPose);
        foreach (string to in new[] { "crouching", "falling" })
            Passing("morph_ball", to, P.UnmorphingTransitionRightPose, P.UnmorphingTransitionLeftPose);
    }

    /// <summary>
    /// Her death: its pose (a ball's picture and then the upright one, which holds), the pictures of her suit breaking
    /// up, which are on a sheet of their own and each name the step of her death's colours they are shown in, and
    /// how the death is played.
    /// </summary>
    /// <remarks>
    /// The sheet has the breaking up for each side, the left's an exact mirror of the right's about her place (#5525). The right's
    /// are written, and the game mirrors them where she died facing left. The pieces that fly off her are sprites of their own,
    /// which the steps show beside her body (<see cref="WriteSuitBreaking"/>).
    /// </remarks>
    /// <param name="timelines">Her timelines by name, to which her death's three are added: the pose for each side, and the breaking up.</param>
    private void WriteSamusDeath(Dictionary<string, TimelineData> timelines)
    {
        string sheet = SpriteSheetDefinitions.FileNames[SpriteSheetId.SamusDeath];
        SamusDeathSteps deathSteps = SamusBody.DeathSteps;
        IReadOnlyList<IAnimationBeat<SamusDeathExplosionFrame, NoAnimationCue>> explosion =
            [.. SamusDeathAnimations.ExplosionSegments.Beats(SamusDeathExplosionSegment.Explosion)];
        // Cut once, in their sheet's own colours, as her body's are: her colours are changed where they are drawn.
        // The names of the files say nothing of a side, being for both.
        (EngineSheetPictures canvas, Dictionary<string, (string? Picture, List<TimelinePieceData>? Pieces)> breaking) = WriteSuitBreaking(
            sheet, [.. SamusDeathSheetDefinitions.Explosion.Select(frame =>
                (SamusDeathSheetDefinitions.ExplosionFrame(HorizontalDirection.Right, frame), EngineSheets.FileName($"Explosion.{frame}")))]);
        foreach ((string side, P pose) in new[] { ("right", P.DeathSequenceRightPose), ("left", P.DeathSequenceLeftPose) })
        {
            // The pose: the picture a ball begins it on, then the upright one, which every other death begins on and
            // which holds. Every picture of the pose lasts as long as the others.
            timelines.Add($"dying_{side}", SamusTimeline(
                [
                    SamusStepWritten(new SamusStep(pose, SamusDeathSequenceDefinitions.BallStart, SamusDeathSequenceDefinitions.InitialFrameHold)),
                    SamusStepWritten(new SamusStep(pose, SamusDeathSequenceDefinitions.UprightStart, SamusDeathSequenceDefinitions.InitialFrameHold)),
                ],
                loopsTo: 1));
        }

        var steps = new List<TimelineStepData>();
        foreach (IAnimationBeat<SamusDeathExplosionFrame, NoAnimationCue> beat in explosion)
        {
            if (beat is not AnimationBeat<SamusDeathExplosionFrame, NoAnimationCue>.Frame shown)
                throw new InvalidDataException($"The breaking up of Samus's suit has a beat this does not know: {beat.GetType().Name}.");
            (string? picture, List<TimelinePieceData>? pieces) = breaking[SamusDeathSheetDefinitions.ExplosionFrame(HorizontalDirection.Right, shown.Shown)];
            steps.Add(new TimelineStepData
            {
                Picture = picture,
                Pieces = pieces,
                Updates = shown.Duration,

                // These pictures lie on a canvas of their own; the step puts them where that canvas lies.
                Offset = new() { X = canvas.OffsetX - SamusPictures.OffsetX, Y = canvas.OffsetY - SamusPictures.OffsetY },

                // The step of her death's colours the cartridge's table shows the picture in.
                Cues = [$"shade:{deathSteps.ExplosionShade(shown.Shown).Step}"],
            });
        }

        timelines.Add("death_explosion", SamusTimeline(steps, null));

        var flash = new List<DeathFlashStepData>();
        foreach (IAnimationBeat<SamusDeathShade, NoAnimationCue> beat in SamusDeathAnimations.FlashSegments.Beats(SamusDeathFlashSegment.Flash))
        {
            if (beat is not AnimationBeat<SamusDeathShade, NoAnimationCue>.Frame shown)
                throw new InvalidDataException($"The flash of Samus's death has a beat this does not know: {beat.GetType().Name}.");
            flash.Add(new DeathFlashStepData { Shade = shown.Shown.Step, Updates = shown.Duration });
        }

        var whiteout = new List<string>();
        foreach (SamusWhiteoutShade shade in SamusWhiteoutShade.All)
            whiteout.Add(Colour(deathSteps.WhiteoutColour(shade)));
        _tree.WriteData("samus/death.json", new DeathData
        {
            FadeParts = SuperMetroid.Core.Frontend.SamusDeathDefinitions.FadeParts,
            MusicSet = MusicSetName(SuperMetroid.Core.Audio.MusicDataSet.Death),
            Music = MusicName(SuperMetroid.Core.Frontend.SamusDeathDefinitions.FanfareTrack),
            MusicWait = SuperMetroid.Core.Frontend.SamusDeathDefinitions.FanfareDelay.Updates,
            PoseFirstUpdates = SamusDeathSequenceDefinitions.InitialFrameHold,
            BeforeFlashUpdates = SamusDeathSequenceDefinitions.PreFlashFrameCount,
            FlashUpdates = SamusDeathSequenceDefinitions.FlashFrameCount,
            FlashFirstWait = SamusDeathSequenceDefinitions.FirstFlashShadeUpdates,
            Flash = flash,
            FlashLastShade = SamusDeathShade.First.Step,
            Whiteout = whiteout,
            WhiteoutResting = SamusWhiteoutShade.Brightest.Step,
            WhiteoutLast = SamusWhiteoutShade.Final.Step,

            // The old last black-out waits one update before each level; it is written as a number there.
            FinalFadeWait = 1,
        }.Serialize());
    }

    /// <summary>The place of the grapple beam's own pictures.</summary>
    private const string SamusGrapplePlace = "samus/grapple";

    /// <summary>How many pixels each of the grapple beam's own pictures is across and down: one small sprite of the old game's.</summary>
    private const int GrapplePictureSize = 8;

    /// <summary>
    /// What turns the pictures of the grapple beam's line to lie as the old game draws a line that lies so and is mirrored so:
    /// the straight ones, drawn level, laid over their diagonal for a line near upright, and either drawing then mirrored.
    /// </summary>
    /// <param name="lies">Whether the line is drawn level, diagonal or upright.</param>
    /// <param name="mirrored">How it is mirrored there.</param>
    private static PictureTurn GrappleRopeTurn(GrappleRopeOrientation lies, SpriteMirror mirrored) =>
        (lies == GrappleRopeOrientation.Vertical ? PictureTurn.SwapAxes : PictureTurn.None)
        | (mirrored.HasFlag(SpriteMirror.Horizontal) ? PictureTurn.FlipX : PictureTurn.None)
        | (mirrored.HasFlag(SpriteMirror.Vertical) ? PictureTurn.FlipY : PictureTurn.None);

    /// <summary>
    /// The grapple beam's own pictures and how they are shown: the line's, for each way it can lie and be mirrored, in the
    /// order its pattern steps through them, with the turn they are shown by, and the way each angle step shows; its end's;
    /// how long each shows; how many pixels of the line each of the line's pictures stands for; and where a picture's corner
    /// lies from its middle. The line is two drawings, one straight and one diagonal, and every way the old game draws it is
    /// held to them turned (#5506).
    /// </summary>
    /// <exception cref="InvalidDataException">A frame is not one small sprite about its middle, or not the picture it shares, turned.</exception>
    private GrappleLineData SamusGrappleLine()
    {
        // Each is laid about its middle, so that turned about it a picture lies where it lay.
        string Centred(string frame)
        {
            const int middle = GrapplePictureSize / 2;
            return _sheets.SpriteSize(SpriteSheetId.Grapple, frame) == (GrapplePictureSize, GrapplePictureSize, middle, middle)
                ? frame
                : throw new InvalidDataException($"The grapple beam's {frame} is not one sprite of {GrapplePictureSize} by {GrapplePictureSize} pixels about its middle.");
        }

        // The picture of a way the line lies at one step of its pattern, turned back to lie as the one it shares does.
        string RopePicture(GrappleRopeOrientation lies, SpriteMirror mirrored, GrappleRopePicture shown)
        {
            string drawing = lies == GrappleRopeOrientation.Diagonal ? "diagonal" : "straight";
            return SharedSprite(
                SpriteSheetId.Grapple, Centred(GrappleSheets.RopeFrame(lies, shown, mirrored)), PictureTurns.Undoing(GrappleRopeTurn(lies, mirrored)),
                $"{SamusGrapplePlace}/rope_{drawing}_{EngineSheets.FileName(shown.ToString())}.png");
        }

        static AnimationBeat<T, NoAnimationCue>.Frame Shown<T>(IAnimationBeat<T, NoAnimationCue> beat)
            where T : struct => beat as AnimationBeat<T, NoAnimationCue>.Frame
                ?? throw new InvalidDataException($"The grapple beam's pictures have a beat this does not know: {beat.GetType().Name}.");
        var rope = GrappleAnimations.RopeSegments.Beats(GrappleRopeSegment.Travelling).Select(Shown).ToList();
        var end = GrappleAnimations.EndpointSegments.Beats(GrappleEndpointSegment.Cycling).Select(Shown).ToList();
        if (rope.Select(beat => beat.Duration).Distinct().Count() != 1 || end.Select(beat => beat.Duration).Distinct().Count() != 1)
            throw new InvalidDataException("The grapple beam's pictures do not each show for the same time, which its data gives as one number.");

        // The ways the line is shown, and the way each angle step shows: by how it lies and how it is mirrored there.
        var ways = new List<GrappleRopeWayData>();
        var wayOfAngle = new List<int>();
        var known = new Dictionary<(GrappleRopeOrientation, SpriteMirror), int>();
        for (int step = 0; step < RotationAngle.StepsPerTurn; step++)
        {
            RotationAngle angle = RotationAngle.FromSteps(step);
            (GrappleRopeOrientation Lies, SpriteMirror Mirrored) key = (GrappleRopeOrientations.For(angle), SamusGrappleBeamDrawing.RopeMirror(angle));
            if (!known.TryGetValue(key, out int way))
            {
                way = known.Count;
                known.Add(key, way);
                ways.Add(new GrappleRopeWayData
                {
                    Pictures = EngineNames.List(rope.Select(beat => RopePicture(key.Lies, key.Mirrored, beat.Shown))),
                    Turn = (int)GrappleRopeTurn(key.Lies, key.Mirrored),
                });
            }

            wayOfAngle.Add(way);
        }

        List<string> ends = EngineNames.List(end.Select(beat =>
        {
            string frame = Centred(GrappleSheets.EndpointFrame(beat.Shown));
            return SharedSprite(SpriteSheetId.Grapple, frame, $"{SamusGrapplePlace}/{EngineSheets.FileName(frame)}.png");
        }));
        return new GrappleLineData
        {
            Spacing = GrappleBeamDefinitions.Rendering.SegmentSpacing,
            PictureUpdates = rope[0].Duration,
            FirstPictureUpdates = GrappleBeamDefinitions.Rendering.FirstSegmentAnimationDelay,
            Rope = ways,
            RopeOfAngle = wayOfAngle,
            End = ends,
            EndUpdates = end[0].Duration,
            Offset = new() { X = -GrapplePictureSize / 2, Y = -GrapplePictureSize / 2 },
        };
    }

    /// <summary>The data file of the timeline of one of the puffs and splashes Samus raises.</summary>
    /// <param name="kind">Which puff or splash, whose name the file takes.</param>
    internal static string SamusParticleFile(SamusParticleKind kind) => $"samus/effects/{EngineSheets.FileName(kind.ToString())}.json";

    /// <summary>The pictures cut of each puff and splash of hers, once they are asked for.</summary>
    private readonly Dictionary<SamusParticleKind, EngineSheetPictures> _samusParticlePictures = [];

    /// <summary>
    /// The pictures of one of the puffs and splashes Samus raises, cut the first time they are asked for into a folder named
    /// as its timeline's file is. Those another effect shows too (<see cref="ShowsPicturesOf"/>) are kept for it.
    /// </summary>
    /// <param name="kind">Which puff or splash; one that never ends throws.</param>
    private EngineSheetPictures SamusParticlePictures(SamusParticleKind kind)
    {
        if (_samusParticlePictures.TryGetValue(kind, out EngineSheetPictures? cut))
            return cut;
        string sheet = SpriteSheetDefinitions.FileNames[SpriteSheetId.SamusAtmosphere];
        string file = SamusParticleFile(kind);
        IEnumerable<string> frames = SamusParticleBeats(kind).Select(beat => beat.ShownFrame).Where(frame => frame.HasValue)
            .Select(frame => SamusAtmosphereSheetDefinitions.FrameName(frame!.Value)).Distinct(StringComparer.Ordinal);
        EngineSheetPictures pictures = _sheets.CutNamed(_tree, SpriteFamily, file[..file.LastIndexOf('.')], sheet, frames, null, EngineSheets.FileName);
        KeepForOthers(file, pictures, pictures.Paths.Keys, frame => SpriteDrawing(sheet, frame));
        _samusParticlePictures.Add(kind, pictures);
        return pictures;
    }

    /// <summary>The beats one of the puffs and splashes Samus raises plays, once, and is gone.</summary>
    /// <param name="kind">Which puff or splash.</param>
    /// <exception cref="InvalidDataException">It never ends.</exception>
    private static List<IAnimationBeat<SamusAtmosphereFrame, NoAnimationCue>> SamusParticleBeats(SamusParticleKind kind)
    {
        (List<IAnimationBeat<SamusAtmosphereFrame, NoAnimationCue>> lead, List<IAnimationBeat<SamusAtmosphereFrame, NoAnimationCue>>? cycle) =
            EngineTimelines.Played(SamusParticleAnimations.Segments, SamusParticleAnimations.Animations[kind]);
        return cycle is null ? lead : throw new InvalidDataException($"Samus's {kind} never ends, which an effect left in a room must.");
    }

    /// <summary>Writes the puffs and splashes Samus raises: her landing's dust, and what she throws up crossing a liquid's surface.</summary>
    private void WriteSamusParticles()
    {
        foreach (SamusParticleKind kind in SamusParticleAnimations.Animations.Keys)
        {
            string file = SamusParticleFile(kind);
            if (kind == SamusParticleKind.DivingSplash)
            {
                _tree.WriteData(file, DivingSplash(file).Serialize());
                continue;
            }

            // Lava's spray shows the very frames her dust does, for other lengths, and so her dust's pictures (#5528).
            EngineSheetPictures pictures = SamusParticlePictures(kind == SamusParticleKind.LavaSpray ? SamusParticleKind.Dust : kind);
            TimelineData timeline = EngineTimelines.Of<SamusAtmosphereFrame, NoAnimationCue>(
                SamusParticleBeats(kind), null, frame => pictures.Of(SamusAtmosphereSheetDefinitions.FrameName(frame)), static _ => null);
            timeline.Offset = new() { X = pictures.OffsetX, Y = pictures.OffsetY };

            // One that drifts the same way wherever it is raised, as her dust rises, moves on each update it is shown.
            // Lava spray drifts to the side it is thrown, which is not known here.
            if (SteadyParticles.SingleOrDefault(steady => steady.Kind == kind) is { } drifting && drifting.Drift != default)
                timeline.Steps = Drifted(kind, timeline, drifting.Drift.X, drifting.Drift.Y);
            _tree.WriteData(file, timeline.Serialize());
        }
    }

    /// <summary>
    /// The timeline of the splash Samus throws up as she dives, written with its pictures: the spouts it goes up in, which
    /// change shape, and the droplets it throws, one cluster of them that lies to either side and falls (#5536). Each of the
    /// old game's pictures that draws the droplets has them taken out, and its step shows them over what is left of it.
    /// </summary>
    /// <param name="file">The timeline's file, whose path without its ending is the pictures' folder.</param>
    /// <exception cref="InvalidDataException">A picture draws the droplets otherwise than twice.</exception>
    private TimelineData DivingSplash(string file)
    {
        string sheet = SpriteSheetDefinitions.FileNames[SpriteSheetId.SamusAtmosphere], folder = file[..file.LastIndexOf('.')];
        TimelineData timeline = EngineTimelines.Of<SamusAtmosphereFrame, NoAnimationCue>(
            SamusParticleBeats(SamusParticleKind.DivingSplash), null, SamusAtmosphereSheetDefinitions.FrameName, static _ => null);
        string[] frames = [.. timeline.Steps.Select(step => step.Picture!).Distinct(StringComparer.Ordinal)];

        // In the picture of the droplets alone, the one cluster lies to the left of the splash's place and the other to its right.
        string alone = SamusAtmosphereSheetDefinitions.FrameName(SamusAtmosphereFrame.DivingSplashDroplets);
        PictureOfAShownDrawing droplets = WriteSprite($"{folder}/droplets.png", SpriteDrawing(sheet, alone).LeftOfPlace(), PictureSource.Cut(SpriteFamily, sheet, alone));
        Dictionary<string, (List<TimelinePieceData> Pieces, Drawing? Left)> shown = frames.ToDictionary(
            frame => frame, frame => SpritesIn(SpriteDrawing(sheet, frame), [droplets]), StringComparer.Ordinal);

        // The spouts all lie on the one canvas, with or without droplets about them.
        EngineSheetPictures spouts = _sheets.CutNamed(
            _tree, SpriteFamily, folder, sheet, frames.Where(frame => shown[frame].Pieces.Count == 0), null, EngineSheets.FileName, roomFor: frames);
        foreach ((string frame, (List<TimelinePieceData> pieces, Drawing? rest)) in shown)
        {
            if (pieces.Count is not (0 or 2))
                throw new InvalidDataException($"The diving splash's picture {frame} draws its droplets {pieces.Count} times, not to either side.");
            if (rest is null)
                continue;
            string picture = $"{folder}/{EngineSheets.FileName(frame)}.png";
            if (pieces.Count > 0)
                WriteDrawing(picture, rest, (spouts.OffsetX, spouts.OffsetY, spouts.Width, spouts.Height), PictureSource.Cut(SpriteFamily, sheet, frame));
            pieces.Insert(0, new TimelinePieceData { Picture = picture, X = spouts.OffsetX, Y = spouts.OffsetY });
        }

        foreach (TimelineStepData step in timeline.Steps)
            ShowSprites(step, shown[step.Picture!].Pieces);
        return timeline;
    }

    /// <summary>Samus's particles that move the same way, or not at all, wherever they are raised.</summary>
    private static readonly SamusSteadyParticle[] SteadyParticles =
    [
        SamusParticleKindDefinitions.SurfaceSplash, SamusParticleKindDefinitions.DivingSplash, SamusParticleKindDefinitions.Bubbles,
        SamusParticleKindDefinitions.Dust,
    ];

    /// <summary>
    /// The steps of a particle's timeline that moves by (<paramref name="x"/>, <paramref name="y"/>) on each update it is
    /// shown, its first among them, as the cartridge moves it before it draws it: each update a step of its own, placed so
    /// much further than the one before.
    /// </summary>
    /// <param name="kind">Which particle, for the errors.</param>
    /// <param name="timeline">Its timeline as it would play in one place; left as it is.</param>
    /// <param name="x">The pixels it moves right on each update, or left where below nought.</param>
    /// <param name="y">The pixels it moves down on each update, or up where below nought.</param>
    /// <exception cref="InvalidDataException">The timeline loops or rests, or a step shows nothing or raises a cue.</exception>
    private static List<TimelineStepData> Drifted(SamusParticleKind kind, TimelineData timeline, int x, int y)
    {
        if (timeline.LoopsTo is not null)
            throw new InvalidDataException($"Samus's {kind} comes round to a step, which splitting its steps by update would not keep.");
        var drifted = new List<TimelineStepData>();
        int shown = 0;
        foreach (TimelineStepData step in timeline.Steps)
        {
            string picture = step.Picture ?? "";
            if (picture.Length == 0 || step.Cues is not null || step.Offset is not null)
                throw new InvalidDataException($"A step of Samus's {kind} shows nothing, raises a cue or has a place of its own, which splitting it by update would not keep.");
            for (int update = 0; update < step.Updates; update++)
            {
                shown++;
                drifted.Add(new TimelineStepData
                {
                    Picture = picture,
                    Updates = 1,
                    Offset = new() { X = x * shown, Y = y * shown },
                });
            }
        }

        return drifted;
    }
}
