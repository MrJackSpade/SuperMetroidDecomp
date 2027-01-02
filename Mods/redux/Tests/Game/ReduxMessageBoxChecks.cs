using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.World.Objects;

namespace Game.Tests.Mods.Redux;

/// <summary>
/// Super Metroid Redux's quicker item messages as an option of the project's mod <c>redux</c>, MESSAGE BOXES: how many
/// updates an item's message holds before a press closes it, given in each item's data; and its look, the item's name
/// alone with no box behind it and its icon under it, and a station's or the save's words with no box, given in how the game
/// shows its messages.
/// </summary>
public sealed class ReduxMessageBoxChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its message boxes on and its other options off.</summary>
    private static readonly ProjectMod Quick = new("redux", "message_boxes");

    /// <summary>The project's mod of Super Metroid Redux, with its message boxes off.</summary>
    private static readonly ProjectMod Without = new("redux", "one_shot_doors");

    /// <summary>The cartridge's hold of an item's message ($85:8490 LDX #$0168).</summary>
    private const int CartridgeHold = 360;

    /// <summary>Redux's hold of it, the operand it writes at $85:8491.</summary>
    private const int ReduxHold = 32;

    /// <summary>
    /// Every item's message, the scanner's among them, holds 32 updates with the option, as Redux's, and the cartridge's 360 without it; the
    /// fanfare is the cartridge's either way.
    /// </summary>
    [Check]
    public void EveryItemsMessageHoldsAsReduxs()
    {
        foreach ((ProjectMod mod, int hold) in new[] { (Quick, ReduxHold), (Without, CartridgeHold) })
        {
            using var play = new GlitchPlay("rooms/brinstar/morph_ball.room", PixelPosition.FromWhole(1360, 680), Facing.Right,
                projectMods: [mod], tasSync: false);
            GameSession session = play.Session;
            string[] items = [.. session.Content.DataNamesIn("items").Where(name => !name.EndsWith("_looks", StringComparison.Ordinal))];
            Expect.Equal(22, items.Length, $"the items {string.Join(", ", items)}");
            foreach (string item in items)
            {
                string file = $"items/{item}.json";
                ItemAnnouncement announced = session.Definition.AnnouncesItem(session, ItemType.Read(session.Content, file));
                Expect.Equal(hold, announced.MessageHoldUpdates, $"{file} {(mod == Quick ? "with" : "without")} the option");
                Expect.Equal("item_fanfare", announced.Fanfare, $"{file}'s fanfare");
            }
        }
    }

    /// <summary>
    /// An item's message with the option is Redux's: its name alone in the menus' shadowed letters, with no box, no
    /// description and no button, where Redux writes it ($85:8000 and $85:8426 blank, its names' tilemaps from $85:877F):
    /// Missile's in a message four rows tall at column 13 with the middle of its icon under it, the Varia Suit's one row
    /// tall at column 10, the Morph Ball's and the Spazer's in Redux's own words. Without the option the game writes it.
    /// </summary>
    [Check]
    public void AnItemsMessageIsReduxsNameAndIcon()
    {
        foreach (ProjectMod mod in new[] { Quick, Without })
        {
            using var play = new GlitchPlay("rooms/brinstar/morph_ball.room", PixelPosition.FromWhole(1360, 680), Facing.Right,
                projectMods: [mod], tasSync: false);
            GameSession session = play.Session;
            MessageBoxStyle style = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile);
            foreach ((string item, string name, int column, int height) in new[]
            {
                ("missile_tank", "MISSILE", 13, 48), ("varia_suit", "VARIA SUIT", 10, 24),
                ("morph_ball", "MORPH BALL", 9, 24), ("spazer_beam", "SPAZER BEAM", 12, 24),
            })
            {
                WrittenMessage written = session.Definition.WritesMessage(session, item, style.Lettering)
                    ?? throw new InvalidOperationException($"The game writes no message for {item}.");
                var shown = new BoxedMessage(item, false, written, style, session.Content, session.Text);
                try
                {
                    var laid = (Godot.Control)shown.GetChild(0);
                    if (mod == Without)
                    {
                        Expect.True(laid.GetNodeOrNull("Box") is not null, $"without the option {item}'s message is written in its box");
                        continue;
                    }

                    Expect.Equal(new Godot.Vector2(256, height), laid.Size, $"{item}'s message is the screen's width and Redux's rows tall");
                    PixelText line = laid.GetNode<PixelText>("Line0");
                    Expect.Equal(name, line.Text, $"{item}'s name");
                    Expect.Equal(new Godot.Vector2(8 * column, 8), line.Position, $"{item}'s name lies at Redux's column, a row down");
                    Expect.Equal(1, laid.GetChildCount(), $"{item}'s message shows its name and nothing more");
                    Godot.Image picture = ((Godot.TextureRect)laid).Texture.GetImage();
                    int scale = picture.GetWidth() / 256;
                    bool any = false;
                    (int X, int Y)? stray = null;
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < 256; x++)
                        {
                            bool inked = picture.GetPixel(x * scale, y * scale).A > 0;
                            bool icon = item == "missile_tank" && x is >= 128 and < 136 && y is >= 16 and < 32;
                            any |= inked;
                            stray ??= inked && !icon ? (x, y) : null;
                        }
                    }

                    Expect.Equal(null, stray, $"{item}'s message is clear but for its icon, with no box behind it");
                    Expect.Equal(item == "missile_tank", any, $"{item}'s message shows {(item == "missile_tank" ? "its icon" : "no icon")}");
                }
                finally
                {
                    shown.Free();
                }
            }
        }
    }

    /// <summary>
    /// A station's and the save's messages with the option are Redux's: their words with no box behind them, the stations'
    /// in the titles' shadowed letters where Redux writes them ($85:8000 blank, its tilemaps from $85:8CFF), and the save's
    /// question with the cartridge's arrow, shadowed, beside the answer chosen, which is in the save's own ink. Without the
    /// option they are the cartridge's boxes.
    /// </summary>
    [Check]
    public void AStationsMessageIsReduxsWordsWithNoBox()
    {
        foreach (ProjectMod mod in new[] { Quick, Without })
        {
            using var play = new GlitchPlay("rooms/brinstar/morph_ball.room", PixelPosition.FromWhole(1360, 680), Facing.Right,
                projectMods: [mod], tasSync: false);
            GameSession session = play.Session;
            MessageBoxStyle style = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile);
            foreach ((string message, bool asks, bool yes, int height, int secondX) in new[]
            {
                ("map_data_access_completed", false, true, 40, 88), ("missile_recharge_completed", false, true, 40, 80),
                ("save_completed", false, true, 24, -1), ("save_confirmation", true, true, 48, 64),
                ("save_confirmation", true, false, 48, 64), ("gunship_save_confirmation", true, false, 48, 64),
            })
            {
                var shown = new BoxedMessage(message, asks, null, style, session.Content, session.Text);
                shown.Choose(yes);
                try
                {
                    // Choosing lays the box again; the layout it replaces is freed only at the frame's end.
                    var laid = (Godot.Control)shown.GetChild(shown.GetChildCount() - 1);
                    Godot.Image picture = ((Godot.TextureRect)laid).Texture.GetImage();
                    int scale = picture.GetWidth() / 256;
                    var inked = new List<(int X, int Y)>();
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < 256; x++)
                        {
                            if (picture.GetPixel(x * scale, y * scale).A > 0)
                                inked.Add((x, y));
                        }
                    }

                    if (mod == Without)
                    {
                        Expect.True(inked.Count > 256 * 8, $"without the option {message} is the cartridge's box, {inked.Count} pixels drawn");
                        continue;
                    }

                    Expect.Equal(new Godot.Vector2(256, height), laid.Size, $"{message} is Redux's rows tall");
                    Expect.Equal(new Godot.Vector2(64, 8), laid.GetNode<PixelText>("Line0").Position, $"{message}'s first line lies at Redux's column 8");
                    if (secondX >= 0)
                        Expect.Equal(new Godot.Vector2(secondX, asks ? 16 : 24), laid.GetNode<PixelText>("Line1").Position, $"{message}'s second line");
                    // The arrow lies beside the answer chosen, as the cartridge's: YES at x 80, NO at x 152.
                    int arrowX = yes ? 64 : 136;
                    Expect.True(inked.All(pixel => asks && pixel.X >= arrowX && pixel.X < arrowX + 16 && pixel.Y is >= 32 and < 40),
                        $"{message} shows nothing behind its words but, for a question, its arrow beside {(yes ? "yes" : "no")}");
                    Expect.Equal(asks, inked.Count > 0, $"{message} {(asks ? "shows" : "has no")} arrow");
                    string expected = message == "save_completed" ? "messages/lettering/shadowed_notice_ffb500.json" : "messages/lettering/shadowed_title_font.json";
                    Expect.Equal(expected, laid.GetNode<PixelText>("Line0").Font?.File, $"what {message} is written in");
                }
                finally
                {
                    shown.Free();
                }
            }
        }
    }

    /// <summary>Every word of a message with the option, in every language of the game, is of letters the menus' font has.</summary>
    [Check]
    public void EveryLanguagesWordsAreInTheMenusLetters()
    {
        using var play = new GlitchPlay("rooms/brinstar/morph_ball.room", PixelPosition.FromWhole(1360, 680), Facing.Right, projectMods: [Quick], tasSync: false);
        GameSession session = play.Session;
        MessageBoxStyle style = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile);
        Expect.True(style.Notices.Count > 21, $"{style.Notices.Count} messages are laid out");
        LetterFont font = LetterFont.Read(session.Content, "messages/lettering/shadowed_title_font.json");
        foreach (string language in new[] { "brazilian_portuguese", "english", "french", "german", "italian", "japanese", "spanish" })
        {
            GameText words = GameText.Read(session.Content, $"languages/{language}.json");
            foreach ((string form, Engine.Values.NoticeData notice) in style.Notices)
            {
                foreach (string named in notice.Answers.Select(answer => answer.Words).Append(notice.Words))
                    Expect.Equal("", string.Concat(words.Get(named).Where(letter => letter != '\n' && !font.Has(letter))), $"{language}'s {named}, for {form}");
            }
        }
    }

    /// <summary>The quicker message still waits for a press (#5230), with the game's own controls and with the GBA scheme.</summary>
    [Check]
    public void AQuickerMessageStaysUpWithNothingPressed()
    {
        foreach (string? scheme in new[] { null, "gba" })
            ItemMessageRuns.StaysUpUntilAPress(scheme, Quick);
    }

    /// <summary>
    /// Samus walks into the Morph Ball and holds jump from the update its message shows: with the option the message
    /// hands play back 328 updates sooner than without it, the difference between the cartridge's hold and Redux's.
    /// </summary>
    [Check]
    public void APressClosesAnItemsMessageSooner()
    {
        int redux = UpdatesShown(Quick);
        int stock = UpdatesShown(Without);
        Expect.True(stock > CartridgeHold, $"without the option the message shows {stock} updates, past the cartridge's hold");
        Expect.Equal(CartridgeHold - ReduxHold, stock - redux, $"the message shows {redux} updates with the option, {stock} without");
    }

    /// <summary>
    /// Takes the Morph Ball with <paramref name="mod"/> laid, holding jump from the update its message shows: how many
    /// updates the message is shown for.
    /// </summary>
    /// <param name="mod">The Redux mod, with the message boxes' option on or off.</param>
    private static int UpdatesShown(ProjectMod mod)
    {
        using var play = new GlitchPlay("rooms/brinstar/morph_ball.room", PixelPosition.FromWhole(1360, 680), Facing.Right,
            projectMods: [mod], tasSync: false);
        Item ball = play.Room.Objects.OfType<Item>().Single(item => item.RememberedAs == "morph_ball_exposed_morph_ball");
        int x = ball.Position.X.Whole - 40;
        play.Restart(PixelPosition.FromWhole(x, play.RestingY(x, ball.Position.Y.Whole / 16 - 2)), Facing.Right);
        play.Steps(2);
        for (int update = 0; update < 300 && play.Session.Mode is not MessageBoxMode; update++)
            play.Step(GameAction.Right);
        Expect.True(play.Session.Mode is MessageBoxMode, "the Morph Ball's message shows");

        int shown = 0;
        for (; shown < 1000 && play.Session.Mode is MessageBoxMode; shown++)
            play.Step(GameAction.Jump);
        Expect.True(play.Session.Mode is PlayingMode, "the message hands play back");
        return shown;
    }
}
