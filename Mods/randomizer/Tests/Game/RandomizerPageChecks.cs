using System.Reflection;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Menus;
using Game.WaysToPlay;

namespace Game.Tests.Mods.Randomizer;

/// <summary>Checks of the Randomizer's own page as the game's menus show it.</summary>
public sealed class RandomizerPageChecks
{
    private const BindingFlags Inside = BindingFlags.NonPublic | BindingFlags.Instance;

    /// <summary>A choice of a mod's own page is stepped back by left's own button, as it is on by right's: the corner's CHANGE is a tap's alone.</summary>
    [Check]
    public void AChoiceOfAModsPageStepsBackByLeft()
    {
        using var play = new ModPlaying(static () => new ScriptedMode("modes/randomizer.json", [], static () => new TitleMode()), new ProjectMod("randomizer"));
        play.Run(60);
        object rows = typeof(ScriptedMode).GetProperty("Rows", Inside)!.GetValue(play.Session.Mode)!;
        var values = (Dictionary<int, string>)typeof(ScriptedRows).GetField("_values", Inside)!.GetValue(rows)!;
        var choices = (System.Collections.IDictionary)typeof(ScriptedRows).GetField("_choices", Inside)!.GetValue(rows)!;
        int choice = choices.Keys.Cast<int>().Min();
        for (int row = 1; row < choice; row++)
            play.Press(GameAction.MenuDown);
        string before = values[choice];
        Button(play, GameAction.Right.Name, GameAction.MenuRight);
        string after = values[choice];
        Expect.True(after != before, "right steps the choice on");
        Button(play, GameAction.Left.Name, GameAction.MenuLeft);
        Expect.Equal(before, values[choice]);
    }

    /// <summary>Presses the button bound to <paramref name="control"/>, which gives <paramref name="actions"/>.</summary>
    private static void Button(ModPlaying play, string control, params GameAction[] actions)
    {
        play.Session.Step(new GameInput(actions, actions, [play.Session.Options.Bindings[control][0]]));
        play.Run(1);
    }
}
