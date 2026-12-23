namespace Engine.Core;

/// <summary>
/// The Android diagnostic readies what the game readies on a handheld before its title: its assets, made from the ROM the
/// player chooses where there are none or they are another version's, and the folder of the player's files, asked for
/// where it is due (#5091), which holds the options and mods the run plays with.
/// </summary>
public partial class GameLoop
{
    private partial void BeforeRun(GameDefinition definition, Action then)
    {
        if (definition.SetupBeforePlay(definition.ConfigurationOf(OptionsBeforePlay(definition)), () => ChooseFolder(definition, then)) is { } setup)
            AddChild(setup);
        else
            ChooseFolder(definition, then);
    }

    /// <summary>Asks for the folder of the player's files where it is due, again until it can be reached, then goes on.</summary>
    /// <param name="definition">The game to be played, whose words the asking is in.</param>
    /// <param name="then">What goes on with the run, once no folder is due.</param>
    private void ChooseFolder(GameDefinition definition, Action then)
    {
        try
        {
            if (!AsksFolder(definition, () => ChooseFolder(definition, then)))
                then();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }
}
