namespace SuperMetroid.Core.Frontend.Title.Artwork;

/// <summary>Names the title sheet's frames.</summary>
public static partial class TitleSpriteDefinitions
{
    /// <summary>The title sheet's frame for <paramref name="sprite"/>.</summary>
    /// <param name="sprite">The composition, whose written name follows <c>Title.</c></param>
    public static string FrameName(TitleSprite sprite) => $"Title.{TitleSpriteKeys.Written.Of(sprite)}";

    /// <summary>
    /// The title sheet's frame for the letter <paramref name="typed"/> types: the last of its card's letters it shows
    /// (#1513, #1979).
    /// </summary>
    /// <param name="typed">A card and how many of its characters show; that count, from 1, numbers the letter.</param>
    public static string LetterFrameName(TitleCardTyping typed) => $"Title.{TitleCardKeys.Written.Of(typed.Card)}.Letter{typed.Letters}";
}
