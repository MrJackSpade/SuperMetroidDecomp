using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Ui;
using Game.Cinematics;
using Godot;
using Engine.Scripting;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>What the screens that are a mod's code (#4979) have in common: the data that names them.</summary>
public static class ScriptedScreen
{
    /// <summary>The screen the data file at <paramref name="path"/> gives.</summary>
    /// <param name="content">The game's content, the mods that give such screens laid over it.</param>
    /// <param name="path">Where the file lies in the assets tree, within <see cref="ScriptedMode.Folder"/> or <see cref="ScriptedPage.Folder"/>.</param>
    /// <exception cref="ContentException">The file cannot be read as one, or names nothing.</exception>
    public static ScriptedScreenData Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        ScriptedScreenData data = content.Data<ScriptedScreenData>(path);
        return data.Name.Length > 0 && data.Code.Length > 0 ? data : throw new ContentException(path, "gives no name, or no code.");
    }
}
