using System.IO.Compression;
using Engine.Content;
using Engine.Filters;
using Game.MusicPacks;
using Game.Sprites;

namespace Game.Menus;

/// <summary>
/// A file the player chose to install as a mod, on the MODS page (<see cref="ModsMode"/>): which files may be chosen, and
/// the making of the mod of one, by its kind. An archive with a manifest is a mod as it is; one without is the music pack
/// or the shader pack it holds; one track of a music pack is taken with the rest of its folder; a single shader with its
/// preset; a sprite sheet as the sprite set it makes.
/// </summary>
internal static class ModFileImport
{
    /// <summary>The files the chooser offers: a mod's archive, a music pack, a shader or a sprite sheet.</summary>
    internal static string[] Filters => ["*.zip,*.png,*.slang,*.glsl,*.pcm"];

    /// <summary>Makes the mod of what <paramref name="chosen"/> holds, the file <paramref name="file"/> at <paramref name="address"/>, in <paramref name="folder"/>.</summary>
    /// <param name="chosen">The file, open at its beginning.</param>
    /// <param name="address">Where the chooser said it is, beside which a music track's fellows are looked for.</param>
    /// <param name="file">Its name with its ending, which tells what kind of file it is.</param>
    /// <param name="name">Its name without the ending, which a mod made of it is called by.</param>
    /// <param name="folder">The empty folder the mod's files are put in, before it is installed.</param>
    /// <exception cref="InvalidDataException">It holds nothing a mod is made of.</exception>
    /// <exception cref="TrackChosenAloneException">It is one track of a music pack, given without the rest of its folder.</exception>
    internal static void MakeOf(Stream chosen, string address, string file, string name, string folder)
    {
        byte[] Whole()
        {
            using var bytes = new MemoryStream();
            chosen.CopyTo(bytes);
            return bytes.ToArray();
        }

        if (ShaderImport.IsShader(file))
        {
            ShaderImport.MakeOfShader(Whole(), file, folder);
            return;
        }

        if (file.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
        {
            SamusSpriteImport.MakeMod(Whole(), name, ContentLibrary.ForProject(), folder);
            return;
        }

        if (MusicPackImport.IsTrack(file))
        {
            // Android gives the game the file chosen alone, not the folder it lies in.
            if (!File.Exists(address))
                throw new TrackChosenAloneException("This system gives the game one file alone, not the rest of its folder: choose the music pack's zip.");
            MusicPackImport.MakeOfFolder(Path.GetDirectoryName(Path.GetFullPath(address))!, folder);
            return;
        }

        using var archive = new ZipArchive(chosen, ZipArchiveMode.Read);
        if (InstalledMods.HoldsManifest(archive))
        {
            InstalledMods.Unpack(archive, folder);
        }
        else if (MusicPackImport.IsPack(archive))
        {
            MusicPackImport.MakeOfArchive(archive, name, folder);
        }
        else
        {
            ShaderImport.MakeOfPack(archive, name, folder);
        }
    }
}
