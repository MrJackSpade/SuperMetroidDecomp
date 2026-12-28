using Engine.Content;
using Engine.Core;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>Checks of the MODS page's rules: what a mod needs, when it is held at OFF, and what is said of work that failed.</summary>
public sealed class ModRulesChecks
{
    /// <summary>A mod needed is met only installed and switched on; else it says which of those it is not.</summary>
    [Check]
    public void ANeedIsMetOnlyByAModInstalledAndOn()
    {
        var installed = new Dictionary<string, bool> { ["lit-lab"] = true, ["fog"] = false };
        bool? On(string id) => installed.TryGetValue(id, out bool on) ? on : null;
        Expect.Equal("lit-lab Met, fog Off, gone NotInstalled", string.Join(", ", ModRules.NeedsOf(["lit-lab", "fog", "gone"], On).Select(need => $"{need.Id} {need.State}")));
        Expect.Equal(0, ModRules.NeedsOf(null, On).Count);
    }

    /// <summary>A manifest whose settings name an option the mod does not have is refused.</summary>
    [Check]
    public void SettingsThatNameNoOptionAreRefused() => Expect.Throws<InvalidDataException>(() => InstalledMods.ManifestOf(
        """{ "id": "mine", "name": "Mine", "settings": { "gone": "graphics" } }"""));

    /// <summary>A mod that is off is held there while it cannot go on; one that is on stays as the player has it.</summary>
    [Check]
    public void AModIsHeldAtOffOnlyWhileOffAndItCannotGoOn()
    {
        Expect.True(ModRules.HeldOff(on: false, switchedOnWith: null), "off, with a need that cannot be met, is held");
        Expect.False(ModRules.HeldOff(on: true, switchedOnWith: null), "on is left as it is");
        Expect.False(ModRules.HeldOff(on: false, switchedOnWith: ["m"]), "off, able to go on, can be switched on");
    }

    /// <summary>
    /// Switching a mod on switches on with it each mod it needs that is off, and theirs, two that need each other together;
    /// not where any of them needs a mod not installed, that cannot be on, whose code is
    /// for another version of what the game offers, or that cannot be beside one on or going on; and what keeps it off is
    /// the need that does, however deep, as the one it needs needs it.
    /// </summary>
    [Check]
    public void SwitchingAModOnSwitchesOnWhatItNeedsThatIsOff()
    {
        static string[] Needs(params string[] ids) => ids;
        var installed = new Dictionary<string, ModStanding>
        {
            ["a"] = new(false, true, Needs("b")),
            ["b"] = new(false, true, Needs("a")),
            ["c"] = new(false, true, Needs("d")),
            ["d"] = new(false, true, Needs("gone")),
            ["f"] = new(false, true, Needs("broken")),
            ["broken"] = new(true, false, null),
            ["g"] = new(false, true, Needs("rain", "a")),
            ["rain"] = new(true, true, null),
            ["h"] = new(false, true, Needs("later-code")),
            ["later-code"] = new(false, true, null, CodeFits: false),
            ["i"] = new(false, true, Needs("apart")),
            ["apart"] = new(false, true, null, Conflicts: ["rain"]),
            ["j"] = new(false, true, Needs("shy")),
            ["shy"] = new(false, true, null),
            ["jealous"] = new(true, true, null, Conflicts: ["shy"]),
            ["unread"] = new(false, false, null),
        };
        string GoesOn(string id) => ModRules.SwitchingOn(id, installed) is { Mods: { } going } ? string.Join(" ", going)
            : ModRules.SwitchingOn(id, installed).Blocking is { } need ? $"held by {need.Id} {need.State} {need.Beside}".TrimEnd() : "held";
        Expect.Equal("a b", GoesOn("a"), "two that need each other go on together");
        Expect.Equal("b a", GoesOn("b"), "from either");
        Expect.Equal("held by gone NotInstalled", GoesOn("c"), "not where one it needs needs a mod not installed, which keeps it off");
        Expect.Equal("held by broken CannotBeOn", GoesOn("f"), "nor one that cannot be on");
        Expect.Equal("held by later-code CannotBeOn", GoesOn("h"), "nor one whose code is for another version of what the game offers");
        Expect.Equal("held by apart CannotBeBeside rain", GoesOn("i"), "nor one that cannot be beside one on");
        Expect.Equal("held by shy CannotBeBeside jealous", GoesOn("j"), "nor one that one on cannot be beside");
        Expect.Equal("g a b", GoesOn("g"), "one on already is met as it is");
        Expect.Equal("rain", GoesOn("rain"), "one that needs nothing goes on alone");
        Expect.Equal("held", GoesOn("unread"), "one that cannot be on itself is held with no need to blame");
    }

    /// <summary>Work on mods that failed is told in a few words by its cause: nothing there, no connection, a download cut short, something the game cannot use.</summary>
    [Check]
    public void AFailureIsToldInAFewWordsByItsCause()
    {
        Expect.Equal("mods_not_found mods_failed_connection mods_failed_download mods_failed_wrong mods_failed_other", string.Join(" ",
            new Exception[] { new GitHubNotFoundException("x"), new GitHubUnreachableException("x"), new GitHubException("x"), new InvalidDataException("x"), new IOException("x") }
                .Select(ModRules.FailureWords)));
    }
}
