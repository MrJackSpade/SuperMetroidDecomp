using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Intro.Artwork;

namespace SuperMetroid.Core.Frontend.Ending.Artwork;

/// <summary>
/// How the ending places its typed texts (#1513, #2195), as the title places its cards (<c>Title.Artwork.TitleSpriteDrawing</c>):
/// the sheet pictures each text's letters once, and a typed text places each letter it has typed at the actor's origin, as
/// its typing step showed them. A letter that shows nothing places nothing.
/// </summary>
public static partial class EndingTypedTextDrawing
{
    /// <summary>The sheet's frame for the letter <paramref name="typed"/> types: the last of its text's letters it shows.</summary>
    /// <param name="typed">A text and how many of its letters show; that count, from 1, is the letter's number on the sheet.</param>
    public static string LetterFrameName(EndingTextTyping typed) =>
        $"{CinematicSpriteFamilyKeys.Written.Of(EndingSpriteSheets.Cinematic(EndingTextAnimations.Family))}.{EndingTypedTextKeys.Written.Of(typed.Text)}.Letter{typed.Letters}";
}
