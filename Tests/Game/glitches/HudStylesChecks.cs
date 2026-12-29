using Engine.Configuration;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The game's own styles of the HUD, entries of the list a mod's styles stand in (#5311), are drawn as they were before there was
/// one: the nodes each has, and each picture, rectangle and word it is given, where, how large and in what colour, with the weapon
/// readout and without it, and an escape's countdown. FLOATING has the name of the station she is at beside them (<see cref="HudNames"/>), hidden while
/// the countdown shows with the readout.
/// </summary>
public sealed class HudStylesChecks
{
    /// <summary>For each of the game's styles, with the readout and without, in an escape and not, the counts and digest of the HUD's nodes and drawings are those kept from before mods had styles.</summary>
    [Check]
    public void TheGamesOwnStylesHaveTheNodesAndAreGivenWhatTheyWereBeforeModsHadStyles()
    {
        (string, bool, bool, string)[] cases =
        [
            (HudStyles.Classic, true, false, "57 24 419D22F2788F27E6"), (HudStyles.Classic, true, true, "77 25 E929866BDCC542E4"), (HudStyles.Floating, true, false, "45 38 1BEB33BF96B0558F"),
            (HudStyles.Floating, true, true, "59 39 F957B34EC97C01E7"), (HudStyles.Floating, false, false, "161 40 608533EC5557ECDE"), (HudStyles.Floating, false, true, "184 41 228C5B752F958DA4"),
        ];
        var wrong = new List<string>();
        foreach ((string style, bool selector, bool escaping, string expected) in cases)
        {
            string shown = Shown(style, selector, escaping);
            if (shown != expected)
                wrong.Add($"{style}, readout {selector}, escaping {escaping}: {shown}");
        }

        Expect.Equal("", string.Join("\n", wrong));
    }

    /// <summary>With no mod on, asking which style is shown and what its look says, as the HUD does each time it shows itself, and drawing the looks of a frame, make nothing but what the room's own looks do.</summary>
    [Check]
    public void WithNoModTheStyleIsAskedAndTheLooksDrawnWithNothingMade()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("styles_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Engine.Shared.Facing.Right);
        play.Steps(4);
        HudStyles styles = play.Session.Service<HudStyles>();
        string style = new PlayerSettings(play.Session.Configuration).HudStyle;
        Expect.Equal(0L, Made(() => styles.ShownBy(play.Session, style)), "the style shown, and what its look says");

        // The two are measured turn about and the least of each compared: measured one after the other, the second
        // once came out less than the first, the whole less than its part, as the runtime made the same work of less.
        long rooms = long.MaxValue, whole = long.MaxValue;
        for (int round = 0; round < 5; round++)
            (rooms, whole) = (Math.Min(rooms, Made(play.Room.Looks!.DrawFrame)), Math.Min(whole, Made(play.Session.DrawLooks)));
        Expect.Equal(rooms, whole, "a frame's looks, beyond what the room's own make");
    }

    /// <summary>With a mod's style chosen and the mod not installed, FLOATING is the style shown while the setting still holds the mod's.</summary>
    [Check]
    public void AStyleWhoseModIsNotThereIsKeptAndFloatingShownMeanwhile()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("hud_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Engine.Shared.Facing.Right);
        new PlayerChoices(play.Session.Configuration).HudStyle = MadeHud.Style;
        play.Steps(2);
        Expect.Equal(HudStyles.Floating, play.Session.Service<HudStyles>().Chosen(play.Session));
        Expect.Equal(MadeHud.Style, new Game.Settings.PlayerSettings(play.Session.Configuration).HudStyle);
    }

    /// <summary>The bytes <paramref name="act"/> allocates each time, once it has been done before.</summary>
    /// <param name="act">What is done, a hundred times uncounted and then a hundred counted.</param>
    private static long Made(Action act)
    {
        for (int warm = 0; warm < 100; warm++)
            act();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int time = 0; time < 100; time++)
            act();
        return (GC.GetAllocatedBytesForCurrentThread() - before) / 100;
    }

    /// <summary>What the HUD has and draws in <paramref name="style"/>, as how many nodes and things drawn, and a digest of them.</summary>
    /// <param name="style">The HUD's style.</param>
    /// <param name="selector">Whether the weapon readout is shown, WEAPON SELECT being MODERN.</param>
    /// <param name="escaping">Whether an escape's countdown is running.</param>
    private static string Shown(string style, bool selector, bool escaping)
    {
        using var play = new GlitchPlay("rooms/brinstar/green_brinstar_missile_refill.room", PixelPosition.FromWhole(130, 150), Engine.Shared.Facing.Left, tasSync: false);
        new PlayerChoices(play.Session.Configuration).HudStyle = style;
        new PlayerChoices(play.Session.Configuration).WeaponSelect = selector ? WeaponSelectStyle.Modern : WeaponSelectStyle.Classic;
        Engine.Actors.Inventory inventory = play.Samus.Inventory;
        inventory.SetCapacity(Engine.Actors.Inventory.Energy, 399);
        inventory.Restore(Engine.Actors.Inventory.Energy, 151);
        foreach ((string item, int most, int held) in new[] { (Data.Amounts.Missiles, 230, 117), (Data.Amounts.SuperMissiles, 50, 7), (Data.Amounts.PowerBombs, 50, 0) })
        {
            inventory.SetCapacity(item, most);
            inventory.Restore(item, held);
        }

        if (escaping)
            play.Session.Service<Escape>().Begin(18000);
        play.Steps(40);
        GameHud hud = ((Engine.Core.PlayingMode)play.Session.Mode).Hud ?? throw new CheckFailedException("Play shows no HUD.");
        var nodes = new List<string>();
        List(hud, "", nodes);
        var canvas = (HudCanvas)hud.FindChild("Canvas", recursive: true, owned: false);
        var drawing = (HudDrawing)typeof(HudCanvas).GetField("_drawing", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(canvas)!;
        string[] drawn = [.. drawing.All.Select(each => $"{each.Picture?.GetSize()} {each.Area} {each.Colour.ToHtml()} {each.Scale} {each.Edged} {each.Glows} {each.Glow?.GetSize()}{(each.Text is { } text ? $" {text.Words} {text.Lettering.File} {text.Dark?.File}" : "")}")];
        string all = string.Join("\n", nodes.Concat(drawn));
        return $"{nodes.Count} {drawn.Length} {Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(all)))[..16]}";
    }

    /// <summary>Lists a node and every one under it: its path, its class, whether it is shown and where it is placed.</summary>
    /// <param name="node">The node listed first.</param>
    /// <param name="within">The path of what it is in; empty for the HUD itself.</param>
    /// <param name="into">What the lines are added to, one to a node.</param>
    private static void List(Node node, string within, List<string> into)
    {
        // A node Godot named has a number of its own in its name.
        string name = node.Name.ToString().StartsWith('@') ? node.GetType().Name : node.Name.ToString();
        into.Add($"{within}/{name} {node.GetType().Name} {(node as CanvasItem)?.Visible} {(node as Node2D)?.Position} {(node as Control)?.Position}");
        foreach (Node child in node.GetChildren())
            List(child, $"{within}/{name}", into);
    }
}
