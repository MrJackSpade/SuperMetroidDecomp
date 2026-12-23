using SuperMetroid.Core.Saves;
using static SuperMetroid.Core.Frontend.FileSelect.Artwork.FileSelectPresentationDefinitions;

namespace SuperMetroid.Core.Frontend.FileSelect.Artwork;

/// <summary>
/// Names the file-select document's parts (<see cref="FileSelectPresentationDefinitions"/>): its pages, patches,
/// each bordered heading's sprite, and the menus' pictures of its pages and fields (#1467).
/// </summary>
public static partial class FileSelectParts
{
    /// <summary>The JSON name of a foreground page.</summary>
    /// <param name="page">A page of the menu: the slots, or a stage of a copy or a clear.</param>
    public static string PageName(FileSelectPage page) =>
        FileSelectPresentationDefinitions.PageNames[page];

    /// <summary>The JSON name of a slot-field patch.</summary>
    /// <param name="patch">The ENERGY label, the NO DATA label or the clock's colon.</param>
    public static string PatchName(FileSelectPatch patch) =>
        FileSelectPresentationDefinitions.PatchNames[patch];

    /// <summary>The JSON name of a bordered heading's sprite.</summary>
    /// <param name="border">SAMUS DATA, DATA COPY MODE or DATA CLEAR MODE.</param>
    public static string BorderSpriteName(FileSelectBorder border) =>
        FileSelectPresentationDefinitions.BorderSpriteNames[border];

    /// <summary>The menus' picture of the file-select backdrop page (#1467).</summary>
    public const string BackgroundFrame = "FileSelect.Background";

    /// <summary>The menus' picture of <paramref name="page"/>, without its slots' fields (#1467).</summary>
    /// <param name="page">The page, by whose <see cref="PageName"/> the picture's ends.</param>
    public static string PageFrame(FileSelectPage page) => $"FileSelect.Page.{PageName(page)}";

    /// <summary>The menus' picture of decimal digit <paramref name="digit"/> (#1467).</summary>
    /// <param name="digit">0 through 9; any other throws.</param>
    public static string DigitFrame(int digit) =>
        $"FileSelect.Digit.{Ensure.BetweenInclusive(0, FileSelectPresentationDefinitions.DigitCount - 1, digit)}";

    /// <summary>The menus' picture of save slot <paramref name="slot"/>'s letter (#1467, #1976).</summary>
    /// <param name="slot">A, B or C.</param>
    public static string LetterFrame(SaveSlot slot) =>
        $"FileSelect.Letter.{FileSelectPresentationDefinitions.SlotLetterNames[slot]}";

    /// <summary>The menus' picture of a slot field's <paramref name="patch"/>, placed at the patch's anchor (#1467).</summary>
    /// <param name="patch">The label, by whose <see cref="PatchName"/> the picture's ends.</param>
    public static string PatchFrame(FileSelectPatch patch) => $"FileSelect.Patch.{PatchName(patch)}";

    /// <summary>The menus' picture of the word HARD, which the Godot game's file select marks a file on Hard with (#3038).</summary>
    public const string HardWordFrame = "FileSelect.Word.Hard";

    /// <summary>The menus' picture of an energy tank, filled or empty (#1467, #2416).</summary>
    /// <param name="filled">Whether the file's energy fills the tank.</param>
    public static string TankFrame(bool filled) => filled ? "FileSelect.Tank.Filled" : "FileSelect.Tank.Empty";

    /// <summary>The name the helmet picture <paramref name="frame"/> is written under.</summary>
    /// <param name="frame">One picture of the animation the selected slot's helmet plays.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="frame"/> is not one of the helmet's pictures.</exception>
    internal static string HelmetSpriteName(FileSelectHelmetFrame frame) =>
        HelmetSpriteNames[frame];
}
