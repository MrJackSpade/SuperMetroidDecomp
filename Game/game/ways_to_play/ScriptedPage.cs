using Engine.Configuration;
using Engine.Mods;

namespace Game.WaysToPlay;

/// <summary>
/// A page of a mod's own that is its code (#4979), opened from the mod's page among the mods: a heading, rows the code adds,
/// and a few lines it says beneath them, in the look of the game's own menus (<see cref="ScriptedRows"/>). Going back, by
/// cancel or BACK, goes to the mod's page again. Its code takes the place of any member it has a function for; it is made by
/// <see cref="ScriptedPageScreen.Of"/>, as the class whose members its code answers.
/// </summary>
[ModKind("page")]
[ModOverridable]
public partial class ScriptedPage : ScriptedPageScreen, Settings.IShownUnfiltered
{
    /// <summary>The folder of the assets tree mods' pages are in, which only mods give.</summary>
    public const string Folder = "pages";

    /// <summary>What the settings it reads are read from (<see cref="ConfigurationAttribute"/>): the configuration of its session.</summary>
    protected new virtual IConfiguration Configuration => Session.Configuration;

    /// <summary>
    /// The language the game's words are shown in (#5942): the name of its file of words, as <c>spanish</c>, one of the languages
    /// folder's; none for English, the game's own.
    /// </summary>
    [Configuration("Text:Language")]
    public virtual partial string? Language { get; }

    /// <summary>The page is opened: its rows are added here.</summary>
    [ModName("enter")]
    protected override void Entered()
    {
    }

    /// <summary>The row <paramref name="row"/> was chosen, by the number it was added as.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    [ModName("on_chosen")]
    protected override void Chosen(int row)
    {
    }

    /// <summary>The cursor has come to the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    [ModName("on_moved_to")]
    protected override void MovedTo(int row)
    {
    }

    /// <summary>The player entered the words asked for in the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, the first being 1.</param>
    /// <param name="text">The words, in the case they were typed in.</param>
    [ModName("on_typed")]
    protected override void Typed(int row, string text)
    {
    }

    /// <summary>Adds a row named <paramref name="name"/>, and gives its number, from 1. Rows are added as the page is opened.</summary>
    /// <param name="name">The words of the row.</param>
    /// <returns>The row's number, the first being 1.</returns>
    protected virtual int AddRow(string name) => Rows.Add(name);

    /// <summary>Shows <paramref name="value"/> beside the row <paramref name="row"/>.</summary>
    /// <param name="row">The row's number, as it was given when the row was added.</param>
    /// <param name="value">What is shown.</param>
    protected virtual void SetValue(int row, string value) => Rows.SetValue(row, value);

    /// <summary>Says <paramref name="words"/> beneath the rows, in place of what it said before.</summary>
    /// <param name="words">What is said; empty for nothing.</param>
    protected virtual void Say(string words) => Rows.Say(words);

    /// <summary>Has the sound <paramref name="name"/> heard.</summary>
    /// <param name="name">The sound, by its name: its file is <c>sounds/</c>, the name, and <c>.ogg</c>.</param>
    protected virtual void PlaySound(string name) => Session.Sounds.Request(name, channel: "menu");

    /// <summary>Closes the page.</summary>
    protected virtual void Close() => MarkClosed();

    /// <summary>
    /// Asks the player to type words in the row <paramref name="row"/> (#5931), as a login's name or a room's code: the keys or a
    /// touch screen's keyboard go to them, shown beside the row as they are typed, in the case they are typed in, until they are
    /// entered, which tells <c>on_typed</c>, or put away by cancel, which leaves the row as it was.
    /// </summary>
    /// <param name="row">The row's number, as it was given when the row was added.</param>
    /// <param name="typed">The words there to begin with; none for none.</param>
    protected virtual void AskText(int row, string? typed = null) => BeginTyping(row, typed);
}
