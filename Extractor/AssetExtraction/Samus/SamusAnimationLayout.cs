using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Poses;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// The game's layout of Samus's animations (#1473, #1535, #2048), which only the extractor knows. The game numbers an
/// animation's frames from its start, one after another through its segments, each as long as its frames, its cue and the
/// values the cue carries; it lays the animations' programs out one after another in the cartridge; and it reads a frame
/// as a byte of that layout, so a frame on a value a cue carries reads the value as a step and a frame past an animation's
/// end reads a later animation. The extractor decodes that reading once into the named outcomes the game holds, each keyed
/// by the animation's own name,
/// and the analysis of the frames Samus's body can show follows it here.
/// </summary>
internal sealed partial class SamusAnimationLayout
{
    /// <summary>A step read for an animation: the step, the animation it was read in, its frame there and how far that animation lies after the one read.</summary>
    /// <param name="Step">The step read.</param>
    /// <param name="Animation">The animation the step was read in.</param>
    /// <param name="Frame">The frame of that animation the step lies at, counted from its start.</param>
    /// <param name="Shift">How many frames after the read animation that animation starts; zero for the read animation itself.</param>
    internal readonly partial record struct StepRead(SamusPoseAnimationStep Step, SamusPoseAnimation Animation, int Frame, int Shift);

    /// <summary>A program laid out after another: its animation and how many frames later it starts.</summary>
    /// <param name="Animation">The animation the later program holds.</param>
    /// <param name="Shift">The frames, a byte of the cartridge each, from the earlier program's start to this one's.</param>
    private readonly partial record struct Successor(SamusPoseAnimation Animation, int Shift);

    /// <summary>Every program's animation, in the order of their names: the assets hold each animation's outcomes once, under its name.</summary>
    internal readonly SamusPoseAnimation[] programs;

    /// <summary>Each animation's program's successor, or none for the last program laid out.</summary>
    private readonly Dictionary<SamusPoseAnimation, Successor?> successors;

    /// <summary>Where each animation's program starts in the programs' bank.</summary>
    internal readonly Dictionary<SamusPoseAnimation, int> starts;

    /// <summary>The step each cue value's frame of each animation reads, by frame counted from the program's start.</summary>
    private readonly Dictionary<SamusPoseAnimation, IReadOnlyDictionary<int, SamusPoseAnimationStep>> cueValueSteps;

    /// <summary>The extracted form of each animation's cue-value steps, by the frame's name.</summary>
    internal readonly Dictionary<SamusPoseAnimation, IReadOnlyDictionary<string, SamusOverreadDocument.CueValueStep>> documentCueValueSteps;

    /// <summary>Keeps the layout read from the cartridge.</summary>
    /// <param name="programs">Every animation laid out, in the order of the animations' names.</param>
    /// <param name="successors">The program that follows each in the cartridge, null for the last.</param>
    /// <param name="starts">Each program's bank-$91 address.</param>
    /// <param name="cueValueSteps">What each frame that lies on a cue's value reads as, by frames from the program's start.</param>
    /// <param name="documentCueValueSteps">The same steps as they are written to the assets, by the frame's written name.</param>
    private SamusAnimationLayout(SamusPoseAnimation[] programs, Dictionary<SamusPoseAnimation, Successor?> successors,
        Dictionary<SamusPoseAnimation, int> starts,
        Dictionary<SamusPoseAnimation, IReadOnlyDictionary<int, SamusPoseAnimationStep>> cueValueSteps,
        Dictionary<SamusPoseAnimation, IReadOnlyDictionary<string, SamusOverreadDocument.CueValueStep>> documentCueValueSteps)
    {
        this.programs = programs;
        this.successors = successors;
        this.starts = starts;
        this.cueValueSteps = cueValueSteps;
        this.documentCueValueSteps = documentCueValueSteps;
    }

    /// <summary>Reads the layout of every program and decodes the step every cue value's frame reads.</summary>
    /// <param name="cartridge">The cartridge, whose program table at $91:B010 and bank-$91 programs are read.</param>
    /// <exception cref="InvalidDataException">Two records of one program start apart, two programs start together, or a cue value names no frame.</exception>
    internal static SamusAnimationLayout Read(ICartridgeSource cartridge)
    {
        Ensure.NotNull(cartridge);
        SamusAnimationProgramLayout.LaidOutProgram[] laidOut = SamusAnimationProgramLayout.Read(cartridge);
        var successors = new Dictionary<SamusPoseAnimation, Successor?>();
        for (int index = 0; index < laidOut.Length; index++)
        {
            successors.Add(laidOut[index].Program, index + 1 < laidOut.Length
                ? new Successor(laidOut[index + 1].Program, laidOut[index + 1].Start - laidOut[index].Start)
                : null);
        }
        Dictionary<SamusPoseAnimation, IReadOnlyDictionary<int, SamusAnimationCueValueDecoding.DecodedStep>> decoded =
            SamusAnimationCueValueDecoding.CueValueSteps(cartridge, laidOut);
        var steps = new Dictionary<SamusPoseAnimation, IReadOnlyDictionary<int, SamusPoseAnimationStep>>();
        var documentSteps = new Dictionary<SamusPoseAnimation, IReadOnlyDictionary<string, SamusOverreadDocument.CueValueStep>>();
        foreach (SamusAnimationProgramLayout.LaidOutProgram program in laidOut)
        {
            SamusPoseAnimation animation = program.Program;
            Dictionary<int, SamusOverreadDocument.CueValueStep> named = decoded[animation].ToDictionary(pair => pair.Key, pair => Named(animation, pair.Value));
            documentSteps.Add(animation, named.ToDictionary(pair => animation.NameOf(FrameAt(animation, pair.Key)), pair => pair.Value, StringComparer.Ordinal));
            steps.Add(animation, named.ToDictionary(pair => pair.Key, pair => SamusOverreadServicesReader.CueValueStep(animation, pair.Value)));
        }
        var names = new WrittenOrder<SamusAnimationName>(Ensure.EveryMemberOnce(SamusAnimationNameKeys.ListedOrder));
        SamusPoseAnimation[] programs = [.. laidOut.Select(program => program.Program).OrderBy(animation => names.PlaceOf(animation.Name))];
        return new SamusAnimationLayout(programs, successors, laidOut.ToDictionary(program => program.Program, program => program.Start), steps, documentSteps);
    }

    /// <summary>How far into the game's layout of <paramref name="animation"/> <paramref name="frame"/> lies.</summary>
    /// <param name="animation">The animation, the spans of whose earlier segments are counted.</param>
    /// <param name="frame">A segment of it and a frame counted from that segment's start; the last segment's may lie past its span.</param>
    /// <exception cref="ArgumentException">The animation has no such frame, or the frame lies past its segment's span.</exception>
    internal static int Offset(SamusPoseAnimation animation, SamusAnimationFrame frame)
    {
        Ensure.NotNull(animation);
        int index = IndexOf(animation, animation.Require(frame).Segment);
        if (index < animation.Segments.Count - 1 && frame.Frame >= Span(animation, index))
            throw new ArgumentException($"Segment {frame.Segment} of the {animation.Name} animation spans no frame {frame.Frame}.", nameof(frame));
        int start = 0;
        for (int segment = 0; segment < index; segment++)
            start += Span(animation, segment);
        return start + frame.Frame;
    }

    /// <summary>How far into the game's layout of its own animation <paramref name="place"/> lies, which it lands at in any other.</summary>
    /// <param name="place">A frame together with the animation it is named in.</param>
    internal static int Offset(SamusAnimationPlace place) => Offset(place.Animation, place.Frame);

    /// <summary>The frame of <paramref name="animation"/> lying <paramref name="offset"/> frames into the game's layout of it.</summary>
    /// <param name="animation">The animation whose segment holding the offset is found.</param>
    /// <param name="offset">Frames from the animation's start; one past every segment is counted on from the last segment's start.</param>
    /// <exception cref="ArgumentOutOfRangeException">The offset is negative.</exception>
    internal static SamusAnimationFrame FrameAt(SamusPoseAnimation animation, int offset)
    {
        Ensure.NotNull(animation);
        Ensure.AtLeastZero(offset);
        int start = 0;
        for (int segment = 0; segment < animation.Segments.Count - 1; segment++)
        {
            int span = Span(animation, segment);
            if (offset < start + span)
                return new SamusAnimationFrame(animation.Segments[segment].Name, offset - start);
            start += span;
        }
        return new SamusAnimationFrame(animation.Segments[^1].Name, offset - start);
    }

    /// <summary>How many frames <paramref name="animation"/>'s own steps span in its layout, its last end cue included.</summary>
    /// <param name="animation">The animation, measured to the end cue of its last segment without the values that cue carries.</param>
    internal static int StepCount(SamusPoseAnimation animation)
    {
        Ensure.NotNull(animation);
        SamusAnimationSegment last = animation.Segments[^1];
        return Offset(animation, new SamusAnimationFrame(last.Name, last.CueFrame)) + 1;
    }

    /// <summary>
    /// How many frames of the game's layout the segment of <paramref name="animation"/> at <paramref name="index"/> spans
    /// (#2395, #2530): its delays, its end cue, the frames its cue's operands take and the runs no segment names laid out
    /// after it; a lead, which the game lays out in one run with the segment after it, spans its delays alone.
    /// </summary>
    /// <param name="animation">The animation, by whose name the unnamed runs laid out in it are found.</param>
    /// <param name="index">The segment's place among the animation's segments, from 0.</param>
    internal static int Span(SamusPoseAnimation animation, int index)
    {
        SamusAnimationSegment segment = animation.Segments[index];
        if (segment.End is not { } end)
            return segment.Delays.Count;
        return segment.CueFrame + 1 + SamusAnimationCueValueDecoding.OperandFrames(end) + SamusAnimationUnnamedRunDefinitions.All
            .Where(run => run.Animation == animation.Name && run.After == segment.Name)
            .Sum(run => run.Delays + 1 + SamusAnimationCueValueDecoding.OperandFrames(run.End));
    }

    /// <summary>The place of the segment named <paramref name="name"/> among <paramref name="animation"/>'s segments.</summary>
    /// <param name="animation">The animation whose segments are searched in their order.</param>
    /// <param name="name">The name looked for; one the animation lacks throws.</param>
    /// <exception cref="ArgumentException">The animation has no such segment.</exception>
    private static int IndexOf(SamusPoseAnimation animation, SamusAnimationSegmentName name)
    {
        for (int index = 0; index < animation.Segments.Count; index++)
        {
            if (animation.Segments[index].Name == name)
                return index;
        }
        throw new ArgumentException($"The {animation.Name} animation has no segment {name}.", nameof(name));
    }

    /// <summary>The step of <paramref name="animation"/>'s own at <paramref name="offset"/>, or null for a cue's value or a frame past it.</summary>
    /// <param name="animation">The only animation read: nothing laid out after it answers here.</param>
    /// <param name="offset">Frames from the animation's start; a negative one reads no step.</param>
    internal static SamusPoseAnimationStep? OwnStepAt(SamusPoseAnimation animation, int offset) =>
        offset >= 0 ? Ensure.NotNull(animation).TryStepAt(FrameAt(animation, offset)) : null;

    /// <summary>
    /// The step at <paramref name="offset"/> frames into the game's layout of <paramref name="animation"/>, reading a cue's
    /// value or past the animation's end as the game does; null where the game's animation fails.
    /// </summary>
    /// <param name="animation">The animation Samus plays, where the reading starts.</param>
    /// <param name="offset">Frames from its start, which may lie past its end and so in a later program.</param>
    internal StepRead? Read(SamusPoseAnimation animation, int offset) =>
        TryRead(animation, offset, out StepRead read) ? read : null;

    /// <summary>
    /// Reads the step at <paramref name="offset"/> frames into the game's layout of <paramref name="animation"/>, as
    /// <see cref="Read(SamusPoseAnimation, int)"/> does, into <paramref name="read"/>; false where the game's animation fails.
    /// </summary>
    /// <param name="animation">The animation Samus plays, where the reading starts.</param>
    /// <param name="offset">Frames from its start, which may lie past its end and so in a later program.</param>
    /// <param name="read">Receives the step with the animation it was found in, or the default when there is none.</param>
    internal bool TryRead(SamusPoseAnimation animation, int offset, out StepRead read)
    {
        read = default;
        SamusPoseAnimation reading = animation;
        int frame = offset;
        int shift = 0;
        SamusPoseAnimationStep? step = StepOf(reading, frame);
        while (step is null)
        {
            if (successors[reading] is not { } next || frame < next.Shift)
                return false;
            reading = next.Animation;
            frame -= next.Shift;
            shift += next.Shift;
            step = StepOf(reading, frame);
        }
        read = new StepRead(step, reading, frame, shift);
        return true;
    }

    /// <summary>
    /// How far into <paramref name="animation"/>'s layout a cue read at <paramref name="offset"/> moves it when it names
    /// <paramref name="target"/>: the target's place in the animation the cue was read in, shifted by as much as that
    /// animation lies after the one read.
    /// </summary>
    /// <param name="animation">The animation Samus plays, whose layout the answer is counted in.</param>
    /// <param name="offset">Where the cue is read, in frames from that animation's start.</param>
    /// <param name="target">The frame the cue names, in the animation the cue itself lies in.</param>
    /// <exception cref="InvalidDataException">The frame reads no step.</exception>
    internal int TargetOffset(SamusPoseAnimation animation, int offset, SamusAnimationFrame target)
    {
        if (!TryRead(animation, offset, out StepRead read))
            throw new InvalidDataException(
                $"Samus animation frame {offset} of the {animation.Name} animation reads no step whose cue could name a frame.");
        return Offset(read.Animation, read.Animation.Require(target)) + read.Shift;
    }

    /// <summary>The step <paramref name="frame"/> frames into <paramref name="animation"/>'s program names itself: one of its own, or a value one of its cues carries.</summary>
    /// <param name="animation">The animation whose own steps, then cue values, are looked in.</param>
    /// <param name="frame">Frames from the program's start.</param>
    /// <returns>The step, or null for a frame that lies past the program.</returns>
    private SamusPoseAnimationStep? StepOf(SamusPoseAnimation animation, int frame) =>
        OwnStepAt(animation, frame) ??
        (cueValueSteps[animation].TryGetValue(frame, out SamusPoseAnimationStep? step) ? step : null);

    /// <summary>A decoded cue value's step as the assets hold it, the frames it selects named in <paramref name="animation"/>.</summary>
    /// <param name="animation">The animation the cue value lies in, which its frame numbers count from the start of.</param>
    /// <param name="step">The step as decoded, its frames still numbers; one before the program's start throws.</param>
    private static SamusOverreadDocument.CueValueStep Named(SamusPoseAnimation animation, SamusAnimationCueValueDecoding.DecodedStep step) =>
        new(CueValueStepKindKeys.Written.Of(step.Kind), step.Ticks,
            step.Frames is { } frames
                ? [.. frames.Select(frame => frame >= 0
                    ? animation.NameOf(FrameAt(animation, frame))
                    : throw new InvalidDataException($"A Samus animation cue value selects frame {frame}, before its program's start."))]
                : null,
            step.Items, step.Poses);
}
