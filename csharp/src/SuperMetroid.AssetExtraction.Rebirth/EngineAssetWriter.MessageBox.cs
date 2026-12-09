using System.Text.Json.Nodes;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The game's messages: the picture of each, for every set of graphics a room is drawn with; the lettering and words
/// of the item messages, which the Godot game writes out (#4480 to #4500) unless told not to (#4787); and how a message is
/// shown (<c>messages/box.json</c>): the window that opens and closes about it, when a question reads its answer, and
/// what a written message is drawn with.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The file of how a message is shown.</summary>
    private const string MessageBoxFile = "messages/box.json";

    /// <summary>
    /// The name the Godot game keeps one of the old controller's buttons under: the control an action of play is on,
    /// whose glyph a written message draws.
    /// </summary>
    private static string ControlName(ControllerButton button) => button switch
    {
        ControllerButton.A => "a",
        ControllerButton.B => "b",
        ControllerButton.X => "x",
        ControllerButton.Y => "y",
        ControllerButton.Select => "select",
        ControllerButton.L => "l",
        ControllerButton.R => "r",
        _ => throw new InvalidDataException($"The Godot game keeps no control for the old button {button}."),
    };

    /// <summary>The ending of the name of the picture of <paramref name="button"/>'s glyph.</summary>
    private static string ButtonPictureName(ControllerButton button) => EngineSheets.FileName(ControllerButtonKeys.Written.Of(button));

    /// <summary>How many updates <paramref name="message"/> stays up before it can be dismissed.</summary>
    /// <exception cref="InvalidDataException">The message is one that is not held.</exception>
    private static int MessageHold(GameplayMessageId message) => GameplayMessageBoxDefinitions.Message(message).MinimumDisplayFrames
        ?? throw new InvalidDataException($"The message {message} has no time it stays up.");

    /// <summary>
    /// How many updates one of the old message box's pauses lasts: the pause is begun on a box's pauses of its own
    /// and counted until it is over.
    /// </summary>
    private static int UpdatesOf(Action<MessageBoxPauses> begin)
    {
        var pauses = new MessageBoxPauses();
        begin(pauses);
        int updates = 0;
        while (!pauses.IsOver)
        {
            pauses.Advance();
            updates++;
        }

        return updates;
    }

    /// <summary>
    /// What each update of one of the old message box's pauses does while the box covers play: whether the music's
    /// queue gets its turn, how many turns the sounds' queues get, and whether the room's liquid, statues and a power
    /// bomb's blast move.
    /// </summary>
    private static JsonArray PauseOf(Action<MessageBoxPauses> begin)
    {
        var pauses = new MessageBoxPauses();
        begin(pauses);
        var updates = new JsonArray();
        while (!pauses.IsOver)
        {
            MessageBoxFrameAudio update = pauses.Advance();
            if (update.MusicQueuePasses > 1)
                throw new InvalidDataException("An update of a message box's pause gives the music more than one turn.");
            updates.Add(new JsonObject
            {
                ["music"] = update.MusicQueuePasses != 0,
                ["sound_turns"] = update.SoundQueuePasses,
                ["opens_room"] = update.AdvancesLiquidWaveAndStatueDescent,
            });
        }

        return updates;
    }

    /// <summary>
    /// When the old save question looks at the controller: how many updates it waits after its window has opened
    /// before its first look, and how many between one look and the next, counted on the old cadence itself.
    /// </summary>
    private static (int First, int Between) QuestionReads()
    {
        var cadence = new SaveChoiceInputCadence();
        cadence.Begin();
        int WaitsBeforeRead()
        {
            int waits = 0;
            while (true)
            {
                SaveChoiceInputCadence.Update update = cadence.Advance();
                if (update == SaveChoiceInputCadence.Update.ReadsController)
                    return waits;
                if (update != SaveChoiceInputCadence.Update.Waits)
                    throw new InvalidDataException($"The save question's cadence gave {update} with no choice moved.");
                waits++;
            }
        }

        int first = WaitsBeforeRead();
        return (first, WaitsBeforeRead());
    }

    /// <summary>
    /// Writes the pictures of the game's messages, once for every set of graphics a room is drawn with: a message is
    /// drawn with the room's own colours. One that asks yes or no has a picture of each answer chosen; one that names a
    /// button, a picture of each button its glyph can show and one of none. The item messages are written out by the
    /// game, their lettering and words too, and their pictures are shown with the player's ITEM DESCRIPTIONS off (#4787).
    /// Then writes how a message is shown.
    /// </summary>
    private void WriteMessages()
    {
        const string family = AssetFamilyNames.RoomBlockSheetDirectoryName, folder = "messages";
        GiveItemMessageWords();
        var buttons = new JsonObject();
        foreach (string graphicsSet in Layouts.GraphicsSets)
        {
            string sheet = "Messages." + graphicsSet;
            void Write(ShownMessage form, string name)
            {
                (RgbaPixel[] pixels, int width, int height) = _sheets.PictureOf(family, sheet, form.FrameName);
                if (height > 2 * GameplayMessageBoxDefinitions.Timing.MaximumRadiusPixels)
                    throw new InvalidDataException($"The picture {form.FrameName} of {sheet} is taller than the message's open window.");
                _tree.WritePicture($"{folder}/{EngineRoomObjects.GraphicsName(graphicsSet)}/{name}.png", width, height, pixels);
            }

            foreach (GameplayMessageId id in Enum.GetValues<GameplayMessageId>())
            {
                GameplayMessageDefinition message = GameplayMessageBoxDefinitions.Message(id);
                if (message.PanelBinding is { } binding)
                {
                    buttons[MessageName(id)] = binding switch
                    {
                        GameplayMessagePanelButtonBinding.Shoot => "attack",
                        GameplayMessagePanelButtonBinding.Run => "run",
                        _ => throw new InvalidDataException($"The message {id} names the button of {binding}, which the Godot game has no action for."),
                    };
                    foreach (ControllerButton button in GameplayMessageBoxDefinitions.Buttons.GlyphOrder)
                        Write(new ShownMessage(id, button, null), MessageName(id) + "_" + ControlName(button));
                    Write(new ShownMessage(id, ControllerButton.None, null), MessageName(id) + "_unbound");
                }
                else if (message.Confirmation != GameplayMessageConfirmation.None)
                {
                    Write(new ShownMessage(id, null, SaveChoice.Yes), MessageName(id) + "_yes");
                    Write(new ShownMessage(id, null, SaveChoice.No), MessageName(id) + "_no");
                }
                else
                    Write(new ShownMessage(id, null, null), MessageName(id));
            }
        }

        (int firstRead, int betweenReads) = QuestionReads();
        _tree.WriteData(MessageBoxFile, new JsonObject
        {
            ["pictures"] = folder,
            ["centre_y"] = GameplayMessageBoxDefinitions.Layout.WindowCenterY,
            ["full_radius"] = GameplayMessageBoxDefinitions.Timing.MaximumRadiusPixels,
            ["radius_step"] = GameplayMessageBoxDefinitions.Timing.RadiusStepPixels,
            // The old box's first update of nothing is the update of play that asked for it, which the Godot game
            // stops part way through; and the rest of that update is played on the last update of nothing once
            // the box has closed.
            ["before_opening"] = PauseOf(pauses => pauses.BeginBeforeOpening()),
            ["after_closing"] = PauseOf(pauses => pauses.BeginAfterClosing()),
            // The old game asks every library of sounds to stop as a box opens over play.
            ["silences_sounds"] = true,
            ["first_read_updates"] = firstRead,
            ["updates_between_reads"] = betweenReads,
            // The old question's choice is moved by the menus' left and right, and by select: select is the button the
            // old game gives the choosing of an item to.
            ["move_actions"] = new JsonArray("menu_left", "menu_right", "item_select"),
            ["move_sound"] = EngineNames.Sound(SamusSound.MenuCursor),
            ["written"] = WriteMessageLettering(family, Layouts.GraphicsSets),
            ["buttons"] = buttons,
        });
    }
}
