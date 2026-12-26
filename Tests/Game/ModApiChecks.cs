using Engine.Mods;
using Engine.Tests;
using Godot;

namespace Game.Tests;

/// <summary>What the makers of mods read of what the game offers their code is as the game has it (#4979).</summary>
public sealed class ModApiChecks
{
    /// <summary>The documents of it are those the marks on the game's classes give: the build writes them (#5074).</summary>
    [Check]
    public void TheDocumentsAreAsTheGameHasThem()
    {
        string folder = RepositoryFolder.Of("Docs", "mod-api");
        Expect.Equal(string.Join(" ", ModApi.Documents().Keys.Order(StringComparer.Ordinal)), string.Join(" ", Directory.GetFiles(folder).Select(Path.GetFileName).Order(StringComparer.Ordinal)));
        foreach ((string file, string text) in ModApi.Documents())
        {
            string held = File.ReadAllText(Path.Combine(folder, file)).Replace("\r\n", "\n", StringComparison.Ordinal);
            Expect.Equal("", string.Join(" ", LinksToNowhere(file, text)));
            Expect.True(held == text, $"docs/mod-api/{file} is as the game has it, which the build writes");
        }
    }

    /// <summary>A look's code knows the kinds of a look alone, and code that plays none of them (#5311): neither is given a thing of the other's.</summary>
    [Check]
    public void ALooksCodeAndCodeThatPlaysKnowNoThingOfEachOthers()
    {
        Expect.True(ModApi.IsForLooks("seen_room"), "a room as a look sees it is a look's");
        Expect.False(ModApi.IsForLooks("room"), "the room as play has it is not a look's");
        var room = new Engine.World.Room { Name = "a" };
        var look = new ModThings("look-checks", static _ => "", static _ => false, static (_, _) => { }, forLooks: true);
        var plays = new ModThings("play-checks", static _ => "", static _ => false, static (_, _) => { }, forLooks: false);
        Expect.Throws<InvalidOperationException>(() => look.HandleOf(room));
        Expect.Throws<InvalidOperationException>(() => plays.HandleOf(new Engine.Looks.SeenRoom(room)));
        look.Code.Dispose();
        plays.Code.Dispose();
        room.Free();
    }

    /// <summary>The links of the page <paramref name="file"/> to other pages of the reference, or places in them, that there are not.</summary>
    /// <param name="file">The page's file name, which a link that names only a place in a page is of.</param>
    /// <param name="text">The page's text; its links up out of the reference and to the web are not looked at.</param>
    private static IEnumerable<string> LinksToNowhere(string file, string text)
    {
        Dictionary<string, string> pages = ModApi.Documents();
        foreach (System.Text.RegularExpressions.Match link in System.Text.RegularExpressions.Regex.Matches(text, @"\]\((?!\.\.|http)([\w.]*)(?:#([\w-]+))?\)"))
        {
            string page = link.Groups[1].Length == 0 ? file : link.Groups[1].Value, place = link.Groups[2].Value;
            if (!pages.TryGetValue(page, out string? led) || (place.Length > 0 && !led.Split('\n').Any(line => line.StartsWith('#') && line.TrimStart('#', ' ').ToLowerInvariant().Replace(' ', '-') == place)))
                yield return link.Value;
        }
    }
}
