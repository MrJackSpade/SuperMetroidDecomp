using System.Collections.Immutable;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// What a room's characters show for each value of the appearance inputs that reach them (#1466): which inputs reach a
/// run of characters, every assignment of values to them, and what shows at the run under one, as the cartridge's
/// bindings and animation uploads would leave it. Extraction pictures each block, background cell and written word for
/// every assignment and names the picture by it, so the room chooses a picture by the inputs alone.
/// </summary>
internal static partial class RoomAppearanceComposition
{
    /// <summary>
    /// Which input's artwork shows where several reach the same characters, first to last (#2567): an animation's frame, then
    /// Kraid's backdrop, then an encounter's look; written out so the precedence's declaration order carries nothing.
    /// </summary>
    private static readonly WrittenOrder<AppearancePrecedence> Precedence = new(Ensure.EveryMemberOnce<AppearancePrecedence>(
        [AppearancePrecedence.Animation, AppearancePrecedence.KraidBackdrop, AppearancePrecedence.EncounterLook]));

    /// <summary>The inputs some option of which shows over any of <paramref name="characters"/> of <paramref name="set"/>, in token order.</summary>
    /// <param name="set">The background characters.</param>
    /// <param name="characters">The characters' numbers in the set.</param>
    /// <param name="options">What the inputs can show.</param>
    internal static ImmutableArray<AppearanceInput> InputsOver(BgCharacterSet set, IEnumerable<int> characters, AppearanceOptions options)
    {
        Ensure.NotNull(options);
        var reached = new HashSet<AppearanceInput>();
        foreach (int character in Ensure.NotNull(characters))
        {
            foreach (AppearanceOption option in options.Reaching(set, character))
                reached.Add(option.Input);
        }
        return [.. reached.OrderBy(input => input.Token, StringComparer.Ordinal).ThenBy(options.FirstOptionOf)];
    }

    /// <summary>
    /// Every assignment of a value to each of <paramref name="inputs"/>, in order: the room's load, when
    /// <paramref name="withLoaded"/>, and each value an option gives the input.
    /// </summary>
    /// <param name="inputs">The inputs; for none, one assignment of nothing is returned.</param>
    /// <param name="options">What gives each input its values.</param>
    /// <param name="withLoaded">Whether an input may also show what the room loads, its first value then.</param>
    internal static IEnumerable<AppearanceAssignment> Assignments(ImmutableArray<AppearanceInput> inputs, AppearanceOptions options, bool withLoaded)
    {
        Ensure.NotNull(options);
        IEnumerable<Dictionary<AppearanceInput, string>> assignments = [new Dictionary<AppearanceInput, string>()];
        foreach (AppearanceInput input in inputs)
        {
            string[] values = [.. (withLoaded ? [RoomAppearanceValues.Loaded] : Array.Empty<string>()), .. options.ValuesOf(input)];
            assignments = [.. assignments.SelectMany(earlier => values.Select(value =>
                new Dictionary<AppearanceInput, string>(earlier) { [input] = value }))];
        }
        return [.. assignments.Select(chosen => new AppearanceAssignment(inputs, chosen))];
    }

    /// <summary>
    /// What shows over <paramref name="characters"/> while the inputs take the values of
    /// <paramref name="assignment"/>: an animation that paints them shows its selected frame
    /// (#1406); otherwise the newest artwork shown there, a later encounter look over an earlier; otherwise what
    /// <paramref name="load"/> binds there. False where
    /// nothing shows, or where an animation's selected frame does not reach them.
    /// </summary>
    /// <param name="characters">A run of one character set, all of which one artwork shows over.</param>
    /// <param name="assignment">The value each input takes; an input it does not hold shows nothing of its own.</param>
    /// <param name="options">The artwork each value of each input shows.</param>
    /// <param name="load">What the room's load binds, or null to show nothing where no input does.</param>
    /// <param name="shown">The artwork, and where in it the first character lies.</param>
    /// <returns>Whether something shows there.</returns>
    internal static bool TryShowing(CharacterSpan characters, AppearanceAssignment assignment, AppearanceOptions options,
        BgArtworkBindings? load, out BgArtworkShown shown)
    {
        (BgCharacterSet set, int first, int count) = characters;
        Ensure.NotNull(assignment);
        AppearanceOption[] reaching = Ensure.NotNull(options).Reaching(set, first);
        // The first animation by name that paints the characters and has selected a frame shows that frame there: their
        // tokens share one prefix before the name, and two animations of one name are one input.
        AnimationAppearance? selected = reaching.Select(option => option.Input).OfType<AnimationAppearance>()
            .Where(candidate => assignment.TryValueOf(candidate, out string? value) && value != RoomAppearanceValues.Loaded)
            .OrderBy(candidate => candidate.Animation.Name, StringComparer.Ordinal)
            .FirstOrDefault();
        if (selected is not null)
        {
            AppearanceOption? frame = options.Option(selected, assignment.ValueOf(selected));
            if (frame is null || !frame.Upload.Covers(set, first))
            {
                shown = default;
                return false;
            }
            shown = frame.Upload.ShownAt(first);
            return true;
        }
        AppearanceOption? bound = null;
        foreach (AppearanceOption option in reaching)
        {
            AppearancePrecedence precedence = PrecedenceOf(option.Input);
            if (precedence == AppearancePrecedence.Animation || !assignment.TryValueOf(option.Input, out string? value) || value != option.Value)
                continue;
            if (bound is null || Precedence.PlaceOf(precedence) <= Precedence.PlaceOf(PrecedenceOf(bound.Input)))
                bound = option;
        }
        if (bound is not null)
        {
            shown = bound.Upload.ShownAt(first);
            return true;
        }
        if (load is not null)
            return load.TryShowing(set, first, count, out shown);
        shown = default;
        return false;
    }


    /// <summary>The precedence <paramref name="input"/>'s artwork shows with where it and another's reach the same characters.</summary>
    /// <param name="input">The appearance input.</param>
    /// <returns>The input's precedence, whose place in <see cref="Precedence"/> settles it.</returns>
    /// <exception cref="InvalidDataException">The input is of no kind extraction pictures.</exception>
    private static AppearancePrecedence PrecedenceOf(AppearanceInput input) => input switch
    {
        AnimationAppearance => AppearancePrecedence.Animation,
        KraidBackdropAppearance => AppearancePrecedence.KraidBackdrop,
        EncounterLookAppearance => AppearancePrecedence.EncounterLook,
        _ => throw new InvalidDataException($"No precedence is defined for appearance input {input.Token}."),
    };
}
