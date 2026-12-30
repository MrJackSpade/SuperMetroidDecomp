using Game.Menus;
namespace Game.Demos;

/// <summary>The game's demos are the title's: after them the title comes back.</summary>
public partial class AttractDemoMode : Settings.IShownUnfiltered
{
    /// <summary>
    /// After the last of a set the title begins again from its opening, the music stopped; a demo cut short by a press
    /// brings the title back at rest.
    /// </summary>
    /// <param name="cutShort">Whether a press, or play that led elsewhere, ended the demo, and not the set's own end.</param>
    private partial Engine.Core.GameMode AfterDemos(bool cutShort) =>
        new TitleMode(cutShort ? TitleMode.Beginning.AtRest : TitleMode.Beginning.AfterDemos);
}
