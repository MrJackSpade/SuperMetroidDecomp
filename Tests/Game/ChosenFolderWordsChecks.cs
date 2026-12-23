using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Godot;

namespace Game.Tests;

/// <summary>Checks of what the screen that asks for the player's own folder says, in this game's languages (#5091).</summary>
public sealed class ChosenFolderWordsChecks
{
    /// <summary>What the screen says stands above its choices in every language, on the standard screen.</summary>
    [Check]
    public void TheScreensWordsFitInEveryLanguage()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        var screen = new Control { Size = GameSession.StandardScreen };
        Label words = ChosenFolderScreen.LabelOfWords();
        screen.AddChild(words);
        TestRunner.Stage.AddChild(screen);
        try
        {
            var over = new List<string>();
            foreach (string language in content.DataNamesIn("languages"))
            {
                GameText text = GameText.Read(content, $"languages/{language}.json");
                foreach (string name in (string[])[ChosenFolderScreen.AskWords, ChosenFolderScreen.AgainWords, ChosenFolderScreen.LostWords, ChosenFolderScreen.RefusedWords,
                    ChosenFolderScreen.ElsewhereWords, ChosenFolderScreen.NotAllowedWords, ChosenFolderScreen.FailedWords, ChosenFolderScreen.BothWords, ChosenFolderScreen.MovingWords])
                {
                    words.Text = text.Get(name).Replace("{folder}", "Documents/Super Metroid Rebirth", StringComparison.Ordinal).Replace("{error}", "Documents/Super Metroid Rebirth", StringComparison.Ordinal);
                    float tall = words.GetMinimumSize().Y, room = screen.Size.Y * (words.AnchorBottom - words.AnchorTop);
                    if (tall > room)
                        over.Add($"{language}'s {name}: {tall} of {room}");
                }
            }

            Expect.Equal("", string.Join("; ", over));
        }
        finally
        {
            screen.GetParent().RemoveChild(screen);
            screen.Free();
        }
    }
}
