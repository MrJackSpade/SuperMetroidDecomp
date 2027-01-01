using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World.Objects;
using Game.Settings;
using Game.Menus;

namespace Game.Messages;

/// <summary>
/// The item messages written out (#4480 to #4500): an item's name over the instruction manual's description of it and,
/// where a button uses it, how, in the control scheme played with (#4295, #5088) and with the buttons the player has
/// (#4294). The words are the game's (<c>&lt;message&gt;_title</c>, <c>_description</c>, a line apiece, and
/// <c>_controls</c>, or <c>_controls_</c> and the scheme's name where the schemes differ, which a mod gives for its own, and
/// <c>_controls_auto_run</c> where AUTO RUN, #4290, changes them, <c>_controls_morph</c> where MORPH has a button, #5255, and so
/// down rolls her up nowhere); in braces in them is what is drawn in place of words:
/// <c>{icon}</c>, the item's icon, and the name of an input of the scheme's, the button it is on: the glyph of the cartridge's
/// control it is on, as the cartridge's
/// messages draw a button, or, on a control the cartridge's messages draw none of (an item's own button, confirming),
/// the button bound to it, named and drawn as the options' Mapping page names and draws it (the cartridge's lettering has
/// not every character a button's name can hold, as an axis's "+"). The tanks of ammunition, the Energy Tank and the
/// Reserve Tank are written out so for the first of each kind alone; every later one shows the cartridge's message
/// (#4523, #4569, #4588). With the player's ITEM DESCRIPTIONS off, every item message is the cartridge's (#4787).
/// </summary>
public static partial class ItemMessages
{
    /// <summary>
    /// The messages whose description is written out only for the first of their kind, each with its item's type; a
    /// later one is the cartridge's own line under the title (#4523).
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> FirstOnly = new Dictionary<string, string>
    {
        ["missile_tank"] = "items/missile_tank.json",
        ["super_missile_tank"] = "items/super_missile_tank.json",
        ["power_bomb_tank"] = "items/power_bomb_tank.json",
        ["energy_tank"] = "items/energy_tank.json",
        ["reserve_tank"] = "items/reserve_tank.json",
    };

    /// <summary>What an item's message says: its title, the lines that describe it, and how it is used now.</summary>
    /// <param name="Title">The item's name.</param>
    /// <param name="Description">What it is, a line apiece, with names in braces still in them; none for a message that is the cartridge's.</param>
    /// <param name="Use">The line that says how it is used, or the cartridge's own line; none where there is neither.</param>
    private sealed record Said(string Title, IReadOnlyList<string> Description, IReadOnlyList<string> Use);

    /// <summary>
    /// What the message named <paramref name="message"/> says, or null for one that is no item's. With ITEM DESCRIPTIONS
    /// off, and for a tank after the first of its kind, it is the cartridge's: its line,
    /// <c>&lt;message&gt;_cartridge</c>, under its title, or the title alone for one whose cartridge message has no line.
    /// </summary>
    /// <param name="session">The game: its text, whether ITEM DESCRIPTIONS is on, and what Samus carries, which tells the first tank of a kind.</param>
    /// <param name="message">The message's name, which its words' names begin with; the same as its item's type.</param>
    private static Said? SaidBy(GameSession session, string message)
    {
        GameText text = session.Text;
        // A creature scanned is told of as an item is: its name, and that it is done.
        if (message.StartsWith(CreatureScan.MessagePrefix, StringComparison.Ordinal))
            return new Said(text.Get(message), [text.Get("scan_completed")], []);
        if (!text.Has(message + "_description"))
            return null;
        string title = text.Get(message + "_title");
        if (!new PlayerSettings(session.Configuration).ItemDescriptions
            || (FirstOnly.TryGetValue(message, out string? typeFile) && !FirstOfItsKind(session, typeFile)))
        {
            return new Said(title, [], text.Has(message + "_cartridge") ? [text.Get(message + "_cartridge")] : []);
        }

        return new Said(title, text.Get(message + "_description").Split('\n'), ControlsOf(session, message) is { } controls ? [text.Get(controls)] : []);
    }

    /// <summary>The message named <paramref name="message"/> written out for the cartridge's box, or null for a message that is no item's.</summary>
    /// <param name="session">The game, whose text, control scheme and bindings it is written by.</param>
    /// <param name="message">The message's name, which its words' names begin with.</param>
    /// <param name="lettering">Where the pictures of the item's icon and of the buttons are found.</param>
    public static WrittenMessage? Write(GameSession session, string message, MessageLettering lettering)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(lettering);
        return SaidBy(session, message) is { } said ? new WrittenMessage(said.Title, [.. said.Description.Concat(said.Use).Select(Line)]) : null;

        // A direction is its word, as the cartridge writes it.
        IReadOnlyList<WrittenPiece> Line(string line) =>
        [
            .. MessageLettering.Parts(message, line).Select(part => part.Named.Length == 0 ? WrittenPiece.Of(part.Words)
                : part.Named == IconName ? WrittenPiece.PictureAt(lettering.IconOf(message))
                : Directions.Contains(part.Named) ? WrittenPiece.Of(session.Text.Get($"word_{part.Named}"))
                : Glyph(session, lettering, part.Named) is { } glyph ? Button(glyph)
                : NamedButton(session, part.Named) is { } button ? WrittenPiece.Of(button.Drawn, button.Size) : null).OfType<WrittenPiece>(),
        ];

        WrittenPiece Button(string glyph)
        {
            ButtonPicture button = ButtonPicture.Of(session.Content, session.Text, glyph);
            return WrittenPiece.Of(button, button.PictureSize);
        }
    }

    /// <summary>
    /// The message named <paramref name="message"/> for the visor's band, or null for a message that is no item's: the item's
    /// picture with it, each button as the key <paramref name="look"/> gives its glyph, and a direction as its arrow's.
    /// </summary>
    /// <param name="session">The game, whose text, control scheme and bindings it is written by, and whose room gives the item's picture.</param>
    /// <param name="message">The message's name, which its words' names begin with.</param>
    /// <param name="lettering">Says which glyph each button has, and where the item's icon is.</param>
    /// <param name="look">The band's data, whose picture of a key stands for each glyph; a glyph with none is an error.</param>
    public static BandMessage? ForBand(GameSession session, string message, MessageLettering lettering, VisorMessagesData look)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(lettering);
        ArgumentNullException.ThrowIfNull(look);
        return SaidBy(session, message) is { } said
            ? new BandMessage(said.Title, [.. said.Use.Select(Line)], [.. said.Description.Select(Line)], PictureOf(session, message)) : null;

        IReadOnlyList<BandPiece> Line(string line) =>
        [
            .. MessageLettering.Parts(message, line).Select(part => part.Named.Length == 0 ? new BandPiece(part.Words)
                : part.Named == IconName ? Picture(lettering.IconOf(message))
                : Glyph(session, lettering, part.Named) is { } glyph ? Key(KeyOfGlyph(look, glyph)) with { Glyph = glyph }
                : NamedButton(session, part.Named) is { } button ? new BandPiece("", button.Drawn, button.Size) : new BandPiece("")),
        ];

        // The letter on a key is cut out of it, so that the glass shows through.
        BandPiece Key(string path)
        {
            ButtonPicture key = ButtonPicture.CutOut(session.Content, session.Text, path);
            return new BandPiece("", key, key.PictureSize);
        }

        BandPiece Picture(string path)
        {
            Godot.Texture2D picture = session.Content.LoadTexture(path);
            return new BandPiece("", new Godot.TextureRect { Texture = picture, MouseFilter = Godot.Control.MouseFilterEnum.Ignore }, (Godot.Vector2I)picture.GetSize());
        }
    }

    /// <summary>The picture of the key that stands for the button whose glyph is <paramref name="glyph"/>.</summary>
    /// <param name="look">The band's data, which gives a key for each glyph.</param>
    /// <param name="glyph">The path of the glyph's picture; one with no key is an error.</param>
    private static string KeyOfGlyph(VisorMessagesData look, string glyph) =>
        look.Keys.TryGetValue(glyph, out string? key) ? key : throw new Engine.Content.ContentException(VisorBand.DataFile, $"has no key for the button {glyph}.");

    /// <summary>
    /// The picture of the item <paramref name="message"/> announces as it lay in the room, in the room's set of
    /// graphics: its type's one picture, or the first of the timeline that shows it. None for a message no item's type
    /// names (its type's file is <c>items/&lt;message&gt;.json</c>) or for an item with no picture.
    /// </summary>
    /// <param name="session">The game, whose room in play gives the graphics; with none in play there is no picture.</param>
    /// <param name="message">The message's name, by which the item's type is found.</param>
    private static Godot.Texture2D? PictureOf(GameSession session, string message)
    {
        // An item's pictures are named for the graphics of the room it lies in: with no room in play there are none to name.
        if (session.RoomInPlay?.Content is not { } content)
            return null;
        string typeFile = $"items/{message}.json";
        if (!content.Has(typeFile))
            return null;
        ItemType type = ItemType.Read(content, typeFile);
        string picture = type.Picture.Length > 0 ? type.Picture
            : type.Timeline.Length > 0 && FrameTimeline.Read(content, type.Timeline).Steps is [var first, ..] ? first.Picture : "";
        return picture.Length > 0 ? content.LoadTexture(picture) : null;
    }

    /// <summary>
    /// Whether the item of the type in <paramref name="typeFile"/>, its message showing as it has just been collected, is the
    /// first of its kind: the amount it expands holds no more than Samus starts with and it added. She starts with energy
    /// alone (<see cref="Engine.Values.PlayerValues.StartingEnergy"/>).
    /// </summary>
    /// <param name="session">The game, whose player's capacity already holds what the item added.</param>
    /// <param name="typeFile">The data file of the tank's type, which says what it expands and by how much.</param>
    private static bool FirstOfItsKind(GameSession session, string typeFile)
    {
        ItemType type = ItemType.Read(session.Content, typeFile);
        int starting = type.Expands == Engine.Actors.Inventory.Energy ? session.Player.Values.StartingEnergy : 0;
        return session.Player.Inventory.Capacity(type.Expands) <= starting + type.ExpandsBy;
    }

    /// <summary>
    /// The name of the words that say how the item <paramref name="message"/> announces is used now; null where none do, as
    /// where those there are name an input the scheme played with has not.
    /// </summary>
    /// <param name="session">The game: its text, the control scheme played with, and whether AUTO RUN is on.</param>
    /// <param name="message">The message's name; AUTO RUN's words for it are looked for first, then MORPH's, the scheme's, and those for all.</param>
    private static string? ControlsOf(GameSession session, string message)
    {
        GameText text = session.Text;
        ControlScheme scheme = session.Schemes.Play;
        // CUSTOM has every input of CLASSIC's and begins on its buttons, so an item is told of as it is under CLASSIC.
        string style = scheme is Schemes.CustomScheme ? Schemes.ClassicScheme.Called : scheme.Name;
        string autoRun = message + "_controls_auto_run", morph = message + "_controls_morph";
        string[] names =
        [
            .. CartridgePlay.Allows(session, new PlayerSettings(session.Configuration).AutoRun) ? [autoRun] : (string[])[],
            .. scheme is Schemes.SamusScheme { MorphIsMapped: true } ? [morph] : (string[])[],
            $"{message}_controls_{style.ToLowerInvariant()}", message + "_controls",
        ];
        return names.FirstOrDefault(name => text.Has(name) && MessageLettering.Named(text.Get(name)).All(input => input == IconName || scheme.Has(input) || session.Schemes.Menus.Has(input)));
    }

    /// <summary>What stands in words for the item's icon.</summary>
    private const string IconName = "icon";

    /// <summary>The ways a direction may be, by name.</summary>
    private static readonly string[] Directions = ["up", "down", "left", "right"];

    /// <summary>What the options name the button the input named <paramref name="named"/> is on, on what is played with; nothing where it has no name.</summary>
    /// <param name="session">The game, whose bindings are read, a controller's named where one is played on.</param>
    /// <param name="named">The input's name, as the words have it in braces.</param>
    private static string NameOfButton(GameSession session, string named) =>
        ButtonMapping.NameOf(session.Options, session.Text, MessageLettering.ButtonsOf(session, named), session.Devices);

    /// <summary>The button the input named <paramref name="named"/> is on, named as the options name it; none for a face button bound before #4896, which is named nothing (#5046).</summary>
    /// <param name="session">The game, whose bindings are read, a controller's named where one is played on.</param>
    /// <param name="named">The input's name, as the words have it in braces.</param>
    /// <returns>The name written in the menus' small lettering, and how large it is in pixels.</returns>
    private static (Godot.Control Drawn, Godot.Vector2I Size)? NamedButton(GameSession session, string named)
    {
        string button = NameOfButton(session, named);
        return button.Length == 0 ? null
            : (OptionsMenuLook.Words(session.Content, "Button", button, OptionsMenuLook.Lettering.Small, 0, 0),
                new Godot.Vector2I(button.Length * OptionsMenuLook.CellWidth, OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small)));
    }

    /// <summary>
    /// The glyph a message draws for the input named <paramref name="action"/>, as the lettering draws an input's
    /// (<see cref="MessageLettering.GlyphOfInput"/>): where no controller's button names one, the cartridge's glyph of the
    /// control the action is on, as long as the scheme played with has it on the same buttons as the cartridge's controls do.
    /// </summary>
    /// <param name="session">The game, whose schemes and bindings say which button the input is on.</param>
    /// <param name="lettering">Where the glyphs are found; a button it has none for is passed over.</param>
    /// <param name="action">The input's name, as the words have it in braces.</param>
    /// <returns>The path of the glyph's picture; null where there is none to draw.</returns>
    private static string? Glyph(GameSession session, MessageLettering lettering, string action) =>
        lettering.GlyphOfInput(session, action, () =>
            !session.Schemes.Play.Has(action)
            || MessageLettering.ButtonsOf(session, action).SequenceEqual(session.Schemes.Mapping.ButtonsOf(session.Definition.FirstScheme(session), action))
                ? lettering.GlyphOf(Schemes.CartridgeControls.ControlOf(session.Options, action)) : null);
}
