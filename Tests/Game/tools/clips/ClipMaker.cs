using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Tests;
using Game.Menus;
using Game.Settings;
using Game.Tests;
using Godot;
using Game.Demos;

namespace Game.Tools;

/// <summary>
/// Makes the clips of the project's mods (<see cref="ModClip"/>), the scene <c>Tests/clips.ps1</c> runs. Each mod's scene is played as
/// the MODS page plays it, with 3D EFFECTS on and with them off, and every path asked of the assets meanwhile is noted: the
/// mod's files at those paths are its clip. The clip is then played as a player browsing sees it: it is written only where
/// nothing asked for then is a file of the mod's that the clip has not, and where it shows what the mod did with the 3D effects off,
/// picture for picture. With them on no two showings are alike, as mist and embers go by chance.
/// </summary>
/// <remarks>
/// Arguments, after Godot's <c>--</c>: the ids of the mods, all with a scene where none is given. A clip's size is printed as it is written. It ends
/// with 0 once every clip is, and with 1 on an error, which it prints in full.
/// </remarks>
public partial class ClipMaker : Node
{
    /// <summary>How large the scene is shown: as beside the rows of a page.</summary>
    private static readonly Vector2 Shown = new(160, 90);

    /// <summary>The updates between two pictures compared: an odd count, as what blinks is shown on every other one.</summary>
    private const int Between = 7;

    /// <inheritdoc/>
    public override async void _Ready()
    {
        try
        {
            string[] asked = OS.GetCmdlineUserArgs();
            var listed = new Engine.Values.ModRepositoryData();
            listed.Deserialize(File.ReadAllText(RepositoryFolder.Of(ModRepository.Folder, ModRepository.Manifest)));
            foreach (string id in asked.Length > 0 ? asked : [.. listed.Mods.Keys.Where(static id => File.Exists(Path.Combine(FilesOf(id), ModPreviews.File)))])
                await Make(id, ModRepository.Described(id, listed.Mods[id]));
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception);
            GetTree().Quit(1);
        }
    }

    private static string FilesOf(string id) => RepositoryFolder.Of(ModRepository.Folder, id, ModRepository.Released);

    private async Task Make(string id, Engine.Values.ModManifestData described)
    {
        var asked = new ConcurrentDictionary<string, bool>(StringComparer.Ordinal);
        await Pictures(id, null, effects: true, asked);
        List<string> whole = await Pictures(id, null, effects: false, asked);

        // What is read as a mod is laid, and not by its path as it is played with.
        foreach (string always in (string[])[ModPreviews.File, InstalledMods.ManifestFile, ContentLibrary.EventsFile, PictureNames.File])
            asked[always] = true;
        string folder = FilesOf(id);
        string[] on = [.. (described.Options ?? []).Where(static option => option.On).Select(static option => $"{InstalledMods.OptionsFolder}/{option.Id}/")];
        string[] all = [.. Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Select(file => Path.GetRelativePath(folder, file).Replace('\\', '/'))];
        string[] Read() => [.. all.Where(path => asked.ContainsKey(on.FirstOrDefault(option => path.StartsWith(option, StringComparison.Ordinal)) is { } option ? path[option.Length..] : path))];
        string[] packed = Read();
        byte[] clip = ModClip.Of(packed.Select(path => (path, File.ReadAllBytes(Path.Combine(folder, path)))));
        var offered = new RepositoryMod("", $"{clip.Length}", described, ProjectDefinition.Loaded.Repository, null);
        LiveScene scene = new OfferedClips().Keep(offered, ModClip.FilesIn(clip), ProjectDefinition.Loaded);
        await Pictures(id, scene, effects: true, asked);
        List<string> shown = await Pictures(id, scene, effects: false, asked);
        if (Read().Except(packed).ToList() is { Count: > 0 } lacking)
            throw new InvalidOperationException($"The clip of {id} lacks what it asks for: {string.Join(", ", lacking)}.");
        if (!whole.SequenceEqual(shown))
            throw new InvalidOperationException($"The clip of {id} shows another picture than the mod at update {Enumerable.Range(0, whole.Count).First(at => at >= shown.Count || whole[at] != shown[at]) * Between}.");
        File.WriteAllBytes(RepositoryFolder.Of(ModRepository.Folder, ModRepository.Clips, id + ModClip.Ending), clip);
        GD.Print($"[clip] {id}: {clip.Length} bytes, {packed.Length} of {all.Length} files, {shown.Count} pictures the mod's own");
    }

    /// <summary>What one showing of the scene of the mod <paramref name="id"/> looks like, a picture every so many updates, each by its hash.</summary>
    /// <param name="id">The mod, installed whole.</param>
    /// <param name="scene">The scene of its clip, to be played in place of the installed mod's; null for the mod's.</param>
    /// <param name="effects">Whether 3D EFFECTS is on.</param>
    /// <param name="asked">Given every path asked of the assets.</param>
    private async Task<List<string>> Pictures(string id, LiveScene? scene, bool effects, ConcurrentDictionary<string, bool> asked)
    {
        string folder = Path.Combine(Path.GetTempPath(), "clip-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        ModdedGame game = ModdedGame.Of(ModernSettingsMode.AtHome);
        var loop = new GameLoop { Name = "Clips" };
        try
        {
            ContentLibrary content = ContentLibrary.ForProject();
            content.TellAsked(path => asked[path] = true);
            InstalledMods mods = ProjectMods.InstallInto(Path.Combine(folder, InstalledMods.Folder), [ProjectMods.AsItComes(id)]);
            mods.Switch(id, false);
            Options options = Options.Load(Path.Combine(folder, "options.json"), game.StandardBindings);
            new PlayerChoices(game.ConfigurationOf(options)).Effects3D = effects;
            loop.Start(game, new Engine.Input.NothingPressed(), content, mods, new SaveFile(Path.Combine(folder, "saves"), game.SaveSlots), options);
            AddChild(loop);
            loop.SetPhysicsProcess(false);
            scene ??= new ModPreviews().Of(mods.Find(id)) ?? throw new InvalidOperationException($"The mod \"{id}\" gives no {ModPreviews.File}.");
            var room = new ModernLiveRoom(loop.Session) { Size = Shown, Visible = true, Scene = scene };
            AddChild(room);
            try
            {
                return await Shows(room, scene);
            }
            finally
            {
                room.Free();
            }
        }
        finally
        {
            loop.Free();
            game.Dispose();
            Directory.Delete(folder, recursive: true);
        }
    }

    private async Task<List<string>> Shows(ModernLiveRoom room, LiveScene scene)
    {
        var pictures = new List<string>();
        for (int shown = 0; ;)
        {
            room.Step();
            if (room.FailureOf(scene) is { } failure)
                throw new InvalidOperationException($"The scene stops at a failure of the mod \"{failure.Mod}\": {failure.File} {failure.Line}: {failure.Problem}");
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            bool shows = room.Played?.Mode is AttractDemoMode { Shows: true } || (shown > 0 && room.Played?.Mode.Keeps is AttractDemoMode);
            if (!shows && shown > 0)
                return pictures;
            if (shows && shown++ % Between == 0)
                pictures.Add(Convert.ToHexString(SHA256.HashData(room.GetNode<SubViewport>("LivePicture").GetTexture().GetImage().GetData())));
        }
    }
}
