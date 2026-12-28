using Engine.Content;
using Engine.Shared;
using MapEditor;

namespace Engine.Core;

/// <summary>
/// The editor's start of the loop: the room being made, played by the player's own devices and options, with the mod in the folder the
/// program was told. What the player saves and changes there is kept apart from their games, and not at all once it is played.
/// </summary>
public partial class GameLoop
{
    /// <summary>Begins play in the room the program was started for.</summary>
    /// <param name="definition">The game the project names.</param>
    partial void Begin(GameDefinition definition)
    {
        try
        {
            PlayedRoom played = PlayedRoom.Of(definition);
            ContentLibrary content = ContentLibrary.ForProject();
            string[] arguments = [.. Godot.OS.GetCmdlineArgs(), .. Godot.OS.GetCmdlineUserArgs()];
            string kept = Godot.ProjectSettings.GlobalizePath("user://map_editor/played");
            if (Directory.Exists(kept))
                Directory.Delete(kept, recursive: true);
            Directory.CreateDirectory(kept);

            // The player's own options are read, and what is changed of them as the room is played changes a copy.
            string theirs = PlayerFiles.PathOfPlay(PlayerFiles.OptionsFile), copied = Path.Combine(kept, PlayerFiles.OptionsFile);
            if (File.Exists(theirs))
                File.Copy(theirs, copied);
            Options options = Options.Load(copied, definition.StandardBindings);
            SettleRenderer(definition, options, startsAgain: false);
            var mods = new InstalledMods(Path.Combine(kept, InstalledMods.Folder), definition.IsLookOrSound);
            mods.PlayWith(InstalledMods.AskedFolder(arguments) ?? throw new InvalidOperationException("The editor names no mod to play the room with."));
            SaveFile saves = definition.SavesIn(Path.Combine(kept, PlayerFiles.SavesFolder));
            if (!DrawsShaders(definition, options, content, asksAfterCrash: false, () => PlayRoom(played, content, mods, saves, options)))
                PlayRoom(played, content, mods, saves, options);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Plays the room, its shaders drawn.</summary>
    private void PlayRoom(GameDefinition definition, ContentLibrary content, InstalledMods mods, SaveFile saves, Options options)
    {
        try
        {
            Play(definition, new Input.MappedDevices(Devices(options)), content, mods, saves, options);
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }
}
