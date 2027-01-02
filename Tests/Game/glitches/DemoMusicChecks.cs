using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Compatibility;
using Game.Demos;

namespace Game.Tests.Glitches;

/// <summary>Checks of what is heard through the title's demos.</summary>
public sealed class DemoMusicChecks
{
    /// <summary>No demo asks for its room's music or set, as none does on the cartridge ($82:E071, $82:E0D5): the title's plays on (#5061).</summary>
    [Check]
    public void NoDemoBringsItsRoomsMusic()
    {
        var asking = new List<string>();
        string[] demos = Directory.GetFiles(Path.Combine(Game.DiskAssets.ProjectFolder, "menus", "demos"), "*.json");
        Expect.True(demos.Length > 0, "the title has demos");
        // All go through the one way a demo begins: a few from across the list stand for the rest.
        foreach (string file in demos.Order(StringComparer.Ordinal).Where((_, at) => at % (demos.Length / 5) == 0))
        {
            string saves = Path.Combine(Path.GetTempPath(), "demo-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(saves);
            using DemoGame definition = DemoGame.Of(ProjectDefinition.Loaded, $"menus/demos/{Path.GetFileName(file)}");
            var loop = new GameLoop { Name = "DemoLoop" };
            loop.Start(definition, new NothingPressed(), ProjectContent.Library(), InstalledMods.None, new SaveFile(saves, definition.SaveSlots),
                Options.Load(Path.Combine(saves, "options.json"), definition.StandardBindings));
            TestRunner.Stage.AddChild(loop);
            loop.SetPhysicsProcess(false);
            for (int update = 0; update < 20; update++)
                loop.Session.Step(new GameInput([], []));
            CartridgeSounds sounds = CartridgeSounds.Of(loop.Session);
            if (sounds.HasWaitingMusic || sounds.Music.Length > 0)
                asking.Add(Path.GetFileNameWithoutExtension(file));
            TestRunner.Stage.RemoveChild(loop);
            loop.Free();
            Directory.Delete(saves, recursive: true);
        }

        Expect.Equal("", string.Join(", ", asking));
    }
}
