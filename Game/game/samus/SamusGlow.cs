using Engine.Ui;

namespace Game;

/// <summary>
/// One of Samus's glows: the colourings it shows in turn, and the step it goes back to after its last if it goes
/// round (<see cref="ColouringSteps"/>), with what the cartridge reads past its end. Her data lists them
/// (<see cref="SamusColours"/>); what makes her glow keeps its own place in one.
/// </summary>
/// <remarks>
/// <code>
/// { "steps": [ { "shade": "stored_shine_power_0", "updates": 1 } ], "loops_from": 0 }
/// </code>
/// A glow with no "loops_from" ends after its last step. "past_end", which most glows have none of, lists the
/// colourings a place past the last step reads (<see cref="SamusGlow.PastEnd"/>).
/// </remarks>
/// <param name="Steps">Its steps, in order.</param>
/// <param name="LoopsFrom">The step it goes back to after its last; null for one that ends there.</param>
public sealed record SamusGlow(IReadOnlyList<ColouringStep> Steps, int? LoopsFrom) : ColouringSteps(Steps, LoopsFrom)
{
    /// <summary>The glow <paramref name="data"/> writes.</summary>
    /// <exception cref="InvalidDataException">It has no step, a step that shows for no updates, or goes back to a step it does not have.</exception>
    /// <param name="data">The glow as her colours file writes it.</param>
    public static SamusGlow From(SamusGlowData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        ColouringStep[] steps = [.. data.Steps.Select(step => new ColouringStep(step.Shade, step.Updates))];
        int? loopsFrom = data.LoopsFrom;
        if (steps.Length == 0 || steps.Any(step => step.Updates < 1))
            throw new InvalidDataException("A glow of Samus's has no step, or a step that shows for no updates.");
        if (loopsFrom is < 0 || loopsFrom >= steps.Length)
            throw new InvalidDataException($"A glow of Samus's goes back to its step {loopsFrom}, which it does not have.");
        ColouringStep[] pastEnd = [.. data.PastEnd.Select(step => new ColouringStep(step.Shade, step.Updates))];
        if (pastEnd.Any(step => step.Updates < 1))
            throw new InvalidDataException("A glow of Samus's has a colouring past its end that shows for no updates.");
        return new SamusGlow(steps, loopsFrom) { PastEnd = pastEnd };
    }

    /// <summary>
    /// The colourings a place past its last step reads, in order from the first such place: what the cartridge finds
    /// past the end of the glow's table, where another glow sharing its place has left that place further on.
    /// </summary>
    public IReadOnlyList<ColouringStep> PastEnd { get; init; } = [];

    /// <summary>
    /// The step <paramref name="place"/> reads, for something that keeps the place and the step's updates itself: past
    /// its last step what lies past it (<see cref="PastEnd"/>), and beyond that its last step.
    /// </summary>
    /// <param name="place">The place, from 0 for the first step; it may be past the last.</param>
    public override ColouringStep At(int place) =>
        place < Steps.Count ? Steps[place] : place - Steps.Count < PastEnd.Count ? PastEnd[place - Steps.Count] : Steps[^1];
}
