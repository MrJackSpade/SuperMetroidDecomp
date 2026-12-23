using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Input;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What the cinematics, the menus and the rest of what is shown outside play share: sprites' timelines, places, colours and recordings.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>A place on the screen or in a room, as a data file writes one.</summary>
    /// <param name="x">Pixels to the right of what it is counted from.</param>
    /// <param name="y">Pixels below it.</param>
    private static Point At(int x, int y) => new() { X = x, Y = y };

    /// <summary>A place on the screen, as a data file writes one where the place is the corner of something placed there.</summary>
    /// <param name="x">Pixels from the left of the screen.</param>
    /// <param name="y">Pixels from its top.</param>
    private static PlaceData Place(int x, int y) => new() { X = x, Y = y };

    /// <summary>A colour as a data file writes one.</summary>
    /// <param name="colour">The colour, of eight bits a channel.</param>
    /// <returns><c>#</c> and then red, green and blue as two hexadecimal digits each.</returns>
    private static string Colour(RgbColor colour) => $"#{colour.Red:x2}{colour.Green:x2}{colour.Blue:x2}";

    /// <summary>The name the Godot game gives something the old game names in capitalised words.</summary>
    /// <typeparam name="TName">The old game's enum.</typeparam>
    /// <param name="name">Its member, whose name is written in lower case, its words joined by underscores.</param>
    private static string Named<TName>(TName name)
        where TName : struct, Enum => EngineSheets.FileName(name.ToString());

    /// <summary>
    /// The timelines of the old game's cinematic sprites that show the same pictures: the pictures are cut once from
    /// their sheet, in the shade they are drawn in, into <paramref name="folder"/>, and each timeline says where they lie
    /// from its sprite's place.
    /// </summary>
    /// <typeparam name="TSegment">What names a segment of the animations.</typeparam>
    /// <typeparam name="TEvent">What the animations raise beside their pictures.</typeparam>
    /// <typeparam name="TBeat">The kind of beat the segments are made of.</typeparam>
    /// <typeparam name="TShown">The kind of beat that shows a pose.</typeparam>
    /// <param name="segments">The beats of every segment of the sprite's family of animations.</param>
    /// <param name="animations">The animation of each sprite.</param>
    /// <param name="sheet">The sheet their pictures are on.</param>
    /// <param name="family">The family each pose's picture is named in.</param>
    /// <param name="folder">The folder their pictures are written under.</param>
    /// <param name="shade">The shade they are drawn in, or none for the sheet's own colours.</param>
    /// <param name="cue">The cue an event becomes, or null for one the Godot game does not hear.</param>
    /// <param name="words">
    /// The words each frame's picture spells, which are taken out of it (#4829) and given back in <paramref name="cut"/>,
    /// each placed from the timeline's point.
    /// </param>
    /// <param name="cut">Where the words taken out are given back.</param>
    /// <param name="fileName">Gives, for a pose, its picture's file name, without its ending; null for the name of its frame.</param>
    /// <param name="drawnAs">Gives, for a pose, the one whose picture shows it, where the game turns that picture to it; null where each shows its own.</param>
    /// <returns>A timeline for each of <paramref name="animations"/>, in their order.</returns>
    private TimelineData[] SpriteTimelines<TSegment, TEvent, TBeat, TShown>(
        AnimationSegmentPlay<TSegment, CinematicSpritePose, TEvent, TBeat, TShown> segments, IReadOnlyList<Animation<TSegment>> animations, SpriteSheetId sheet,
        Func<CinematicSpritePose, CinematicSpriteFamily> family, string folder, PictureShade? shade, Func<TEvent, string?> cue,
        IReadOnlyList<WordArt>? words = null, List<PlacedWordsData>? cut = null, Func<CinematicSpritePose, string>? fileName = null,
        Func<CinematicSpritePose, CinematicSpritePose>? drawnAs = null)
        where TSegment : struct
        where TEvent : notnull
        where TBeat : class, IAnimationBeat<CinematicSpritePose, TEvent>
        where TShown : class
    {
        string FrameOf(CinematicSpritePose pose)
        {
            CinematicSpritePose drawn = drawnAs?.Invoke(pose) ?? pose;
            return CinematicSpriteFrames.FrameName(family(drawn), drawn);
        }

        var frames = new List<string>();
        var fileNames = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Animation<TSegment> animation in animations)
        {
            (List<IAnimationBeat<CinematicSpritePose, TEvent>> lead, List<IAnimationBeat<CinematicSpritePose, TEvent>>? cycle) = EngineTimelines.Played(segments, animation);
            foreach (CinematicSpritePose pose in lead.Concat(cycle ?? []).Select(beat => beat.ShownFrame).OfType<CinematicSpritePose>())
            {
                frames.Add(FrameOf(pose));
                if (fileName is not null)
                    fileNames[FrameOf(pose)] = fileName(pose);
            }
        }

        Func<string, string>? named = fileName is null ? null : frame => fileNames[frame];
        // A timeline whose pictures spell words shows one picture: its words are taken out of it as it is written.
        if (words is not null && frames.Distinct(StringComparer.Ordinal).Count() != 1)
            throw new InvalidDataException($"The timeline of {folder} spells words over {frames.Distinct(StringComparer.Ordinal).Count()} pictures, not one.");
        var taken = new List<PlacedWordsData>();
        Action<string, RgbaPixel[], int, int>? beforeWriting = words is null ? null
            : (frame, pixels, width, height) => taken.AddRange(words.SelectMany(word => CutWord(pixels, width, height, word, frame)));
        EngineSheetPictures pictures = shade is { } drawn
            ? _sheets.CutSprites(_tree, sheet, folder, frames, named, beforeWriting, drawn.Key)
            : _sheets.CutSprites(_tree, sheet, folder, frames, named, beforeWriting);
        foreach (PlacedWordsData each in taken)
            (each.X, each.Y) = (each.X + pictures.OffsetX, each.Y + pictures.OffsetY);
        cut?.AddRange(taken);
        return
        [
            .. animations.Select(animation =>
            {
                TimelineData timeline = EngineTimelines.Of(segments, animation, pose => pictures.Of(FrameOf(pose)), cue);
                timeline.Offset = At(pictures.OffsetX, pictures.OffsetY);
                return timeline;
            }),
        ];
    }

    /// <summary>
    /// The timeline of one of the old game's cinematic sprites, all of whose poses are of one family, as
    /// <see cref="SpriteTimelines{TSegment, TEvent, TBeat, TShown}"/> writes it: its pictures are its own.
    /// </summary>
    /// <typeparam name="TSegment">What names a segment of the animations.</typeparam>
    /// <typeparam name="TEvent">What the animations raise beside their pictures.</typeparam>
    /// <typeparam name="TBeat">The kind of beat the segments are made of.</typeparam>
    /// <typeparam name="TShown">The kind of beat that shows a pose.</typeparam>
    /// <param name="segments">The beats of every segment of the sprite's family of animations.</param>
    /// <param name="animation">Which of the animations is written, by the segments it plays.</param>
    /// <param name="sheet">The sheet its pictures are on.</param>
    /// <param name="family">The one family its poses' pictures are named in.</param>
    /// <param name="folder">The folder its pictures are written under.</param>
    /// <param name="shade">The shade it is drawn in, or null for the sheet's own colours.</param>
    /// <param name="cue">The cue an event becomes, or null for one the Godot game does not hear.</param>
    private TimelineData SpriteTimeline<TSegment, TEvent, TBeat, TShown>(
        AnimationSegmentPlay<TSegment, CinematicSpritePose, TEvent, TBeat, TShown> segments, Animation<TSegment> animation, SpriteSheetId sheet,
        CinematicSpriteFamily family, string folder, PictureShade? shade, Func<TEvent, string?> cue)
        where TSegment : struct
        where TEvent : notnull
        where TBeat : class, IAnimationBeat<CinematicSpritePose, TEvent>
        where TShown : class =>
        SpriteTimelines(segments, [animation], sheet, _ => family, folder, shade, cue)[0];

    /// <summary>The cue of an animation that raises none.</summary>
    /// <param name="cue">Never given, there being no such cue.</param>
    /// <returns>Always null.</returns>
    private static string? NoCue(NoAnimationCue cue) => null;

    /// <summary>The Godot game's names of the actions one of the old game's inputs holds, in the old game's order of them.</summary>
    /// <param name="held">The actions held together, as flags; none gives an empty list.</param>
    /// <exception cref="InvalidDataException">The input holds something the Godot game has no action for.</exception>
    private static List<string> Actions(GameplayAction held)
    {
        (GameplayAction Old, string Name)[] names =
        [
            (GameplayAction.Up, "up"), (GameplayAction.Down, "down"), (GameplayAction.Left, "left"), (GameplayAction.Right, "right"),
            (GameplayAction.Start, "pause"), (GameplayAction.Shoot, "attack"), (GameplayAction.Jump, "jump"), (GameplayAction.Dash, "run"),
            (GameplayAction.ItemSelect, "item_select"), (GameplayAction.ItemCancel, "item_cancel"), (GameplayAction.AimUp, "angle_up"),
            (GameplayAction.AimDown, "angle_down"),
        ];
        var actions = new List<string>();
        GameplayAction left = held;
        foreach ((GameplayAction old, string name) in names)
        {
            if (!held.HasFlag(old))
                continue;
            actions.Add(name);
            left &= ~old;
        }

        return left == GameplayAction.None ? actions : throw new InvalidDataException($"A recording holds {left}, which the Godot game has no action for.");
    }

    /// <summary>
    /// One of the old game's recordings as the Godot game's data writes one, played in a room from an entry point.
    /// The Godot game takes an action as pressed when it is first held; where the old recording says otherwise, the
    /// stretch says what it presses. It is a <typeparamref name="TDemo"/>, the kind of demo it is played as.
    /// </summary>
    /// <typeparam name="TDemo">The data the demo is written as.</typeparam>
    /// <param name="recording">The old recording: what is held and newly pressed, stretch by stretch, and how it ends.</param>
    /// <param name="room">The scene of the room it is played in.</param>
    /// <param name="entryPoint">The name of the entry point she starts at there.</param>
    private static TDemo Recording<TDemo>(DemoRecording recording, string room, string entryPoint)
        where TDemo : DemoRecordingData, new()
    {
        var inputs = new List<DemoStretchData>();
        GameplayAction before = GameplayAction.None;
        foreach (DemoInput input in recording.Inputs)
        {
            // The old game goes on reporting an input's presses for as long as the input lasts.
            bool pressesThroughout = input.NewlyPressed != GameplayAction.None && input.Duration > 1;
            for (int update = 0; update < (pressesThroughout ? input.Duration : 1); update++)
            {
                var stretch = new DemoStretchData { Held = Actions(input.Held), Updates = pressesThroughout ? 1 : input.Duration };
                if (input.NewlyPressed != (input.Held & ~before))
                    stretch.Pressed = Actions(input.NewlyPressed);
                inputs.Add(stretch);
                before = input.Held;
            }
        }

        var data = new TDemo { Room = room, EntryPoint = entryPoint, Inputs = inputs };
        if (recording.End is DemoRecordingEnd.HoldLastInput)
            data.Ends = "holding";
        return data;
    }
}
