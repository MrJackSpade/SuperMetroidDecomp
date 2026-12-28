using Engine.Content;
using Engine.Core;

namespace Game.Menus;

/// <summary>How a mod the MODS page shows stands with what it needs (<see cref="ModsMode"/>).</summary>
public enum NeedState
{
    /// <summary>The mod needed is installed and switched on.</summary>
    Met,

    /// <summary>No mod of its id is installed.</summary>
    NotInstalled,

    /// <summary>One is installed, but switched off.</summary>
    Off,

    /// <summary>One is installed, off, and cannot be switched on: it cannot be read, or its code is for another version of what the game offers.</summary>
    CannotBeOn,

    /// <summary>One is installed, off, and cannot be beside a mod that is on or would go on with it (<see cref="ModNeed.Beside"/>).</summary>
    CannotBeBeside,
}

/// <summary>A mod another needs: its id, and how it stands; and the mod it cannot be beside, where that is how it stands.</summary>
public readonly record struct ModNeed(string Id, NeedState State, string? Beside = null);

/// <summary>
/// A mod installed, as switching another on asks of it: whether it is switched on, whether it can be on at
/// all (its manifest is read), the mods it needs, as its manifest names them, whether
/// its code is for the version of what the game offers code, and the mods it cannot be beside.
/// </summary>
public readonly record struct ModStanding(bool On, bool CanBeOn, IReadOnlyList<string>? Requires, bool CodeFits = true, IReadOnlyList<string>? Conflicts = null);

/// <summary>
/// The rules of the MODS page that have cases, apart from how it is drawn (<see cref="ModsMode"/>): whether what a mod needs
/// is there, whether it may be switched on, and what is said of work that failed.
/// </summary>
public static class ModRules
{
    /// <summary>
    /// Each mod <paramref name="requires"/> names (a mod's <see cref="Rebirth.Values.ModManifestData.Requires"/>), with how it
    /// stands by <paramref name="on"/>, which gives whether the mod installed under an id is on, or none.
    /// </summary>
    public static IReadOnlyList<ModNeed> NeedsOf(IReadOnlyList<string>? requires, Func<string, bool?> on)
    {
        ArgumentNullException.ThrowIfNull(on);
        return [.. (requires ?? []).Select(id => new ModNeed(id, on(id) switch { null => NeedState.NotInstalled, true => NeedState.Met, false => NeedState.Off }))];
    }

    /// <summary>
    /// What switching the mod installed as <paramref name="id"/> on does, by <paramref name="installed"/>, how each mod
    /// installed stands by its id: the mods it switches on, it and each mod it needs that is off, and each of theirs, so
    /// that two that need each other go on together. None where something one of them needs cannot be met so, which is
    /// then given: it is not installed, cannot be on, or cannot be beside
    /// a mod that is on or would go on with it; the first found, from the mod asking down, as the one it needs needs it.
    /// None, and nothing given, where the mod asking cannot be on itself.
    /// </summary>
    public static (IReadOnlyList<string>? Mods, ModNeed? Blocking) SwitchingOn(string id, IReadOnlyDictionary<string, ModStanding> installed)
    {
        ArgumentNullException.ThrowIfNull(installed);
        if (!installed.TryGetValue(id, out ModStanding asking) || !asking.CanBeOn)
            return (null, null);
        var going = new List<string>();
        var needed = new List<string>();
        ModNeed? blocking = null;
        bool Goes(string each, ModStanding mod)
        {
            going.Add(each);
            foreach (string need in mod.Requires ?? [])
            {
                if (!installed.TryGetValue(need, out ModStanding have))
                    blocking = new ModNeed(need, NeedState.NotInstalled);
                else if (have is { On: true, CanBeOn: true } || going.Contains(need))
                    continue;
                else if (!have.CanBeOn || !have.CodeFits)
                    blocking = new ModNeed(need, NeedState.CannotBeOn);
                else
                {
                    needed.Add(need);
                    if (Goes(need, have))
                        continue;
                }

                return false;
            }

            return true;
        }

        if (!Goes(id, asking))
            return (null, blocking);

        // A mod it switches on that cannot be beside a mod on, or one going on with it, nor one that cannot be beside it.
        string[] on = [.. installed.Where(each => each.Value is { On: true, CanBeOn: true }).Select(each => each.Key).Union(going)];
        foreach (string need in needed)
        {
            ModStanding have = installed[need];
            if (on.FirstOrDefault(other => other != need && ((have.Conflicts ?? []).Contains(other) || (installed[other].Conflicts ?? []).Contains(need))) is { } beside)
                return (null, new ModNeed(need, NeedState.CannotBeBeside, beside));
        }

        return (going, null);
    }

    /// <summary>
    /// Whether a mod switched <paramref name="on"/> or off, that switching on would switch on the mods
    /// <paramref name="switchedOnWith"/> (<see cref="SwitchingOn"/>), is held at OFF: it is off and something it needs could
    /// not be met by switching on, so switching it on would only set it aside. One that is on stays as the player has it.
    /// </summary>
    public static bool HeldOff(bool on, IReadOnlyList<string>? switchedOnWith) => !on && switchedOnWith is null;

    /// <summary>
    /// The name, among the game's words, of what the player is told of work on mods that failed with <paramref name="why"/>:
    /// a few words, by its cause, short enough for the corner of the page; the whole of it is for the log.
    /// </summary>
    public static string FailureWords(Exception why) => why switch
    {
        GitHubNotFoundException => "mods_not_found",
        GitHubUnreachableException => "mods_failed_connection",
        GitHubException => "mods_failed_download",
        InvalidDataException => "mods_failed_wrong",
        _ => "mods_failed_other",
    };
}
