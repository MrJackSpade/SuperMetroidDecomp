using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Engine.Filters;
using Game.MusicPacks;
using Game.Settings;
using Game.Sprites;
using Godot;
using Game.WaysToPlay;

namespace Game.Menus;

/// <content>
/// A mod's pictures and previews: the picture L and R turn to, bringing those of the mods offered, and the page of previews.
/// </content>
public abstract partial class ModsMode
{
    /// <summary>The key of the mod whose pictures L and R turn, and the one turned to; a mod reached shows its first.</summary>
    private string? _pictureOf;
    private int _pictureAt;

    /// <summary>The page of a mod's previews: the pictures shown, and the one shown now.</summary>
    private protected readonly ModPreviewsPage _preview = new();

    /// <summary>The words that say which of how many preview pictures is shown, for the one and the count they were last said for.</summary>
    private (int At, int Count, string Words)? _previewCount;

    /// <summary>The pictures of mods offered being brought, by the mods' keys, taken as each bringing ends.</summary>
    private readonly Dictionary<string, Task<IReadOnlyList<Image>>> _bringing = [];

    /// <summary>The preview pictures of the mods offered, by their keys, once downloaded.</summary>
    private readonly Dictionary<string, IReadOnlyList<Image>> _offeredPreviews = [];

    /// <summary>Turns the picture of the mod shown by <paramref name="by"/>; not where it has no other.</summary>
    private protected bool TurnsPicture(int by)
    {
        // From a list L and R turn the tabs: a mod's own page turns its pictures by them.
        if (ModShown() is not { Pictures: > 1 } turned)
            return false;
        Sound(menu => menu.MoveSound);
        _pictureAt = (turned.At + by + turned.Pictures) % turned.Pictures;
        Redraw();
        return true;
    }

    /// <summary>Which of how many preview pictures is shown, in words, said again only as either changes: the corner asks each update.</summary>
    private string PreviewCount()
    {
        if (_previewCount is not { } said || said.At != _preview.At || said.Count != _preview.Pictures.Count)
            _previewCount = said = (_preview.At, _preview.Pictures.Count, Said("mods_preview_count", ("at", $"{_preview.At + 1}"), ("count", $"{_preview.Pictures.Count}")));
        return said.Words;
    }

    /// <summary>The scenes the mods installed are shown by.</summary>
    private readonly ModPreviews _scenes = new();

    /// <summary>Which picture of how many the mod of <paramref name="key"/>, with <paramref name="count"/>, shows: the one L and R turned to, its first where it was not the mod they turned.</summary>
    private int PictureAt(string key, int count)
    {
        if (_pictureOf != key)
            (_pictureOf, _pictureAt) = (key, 0);
        return count == 0 ? 0 : (_pictureAt % count + count) % count;
    }

    /// <summary>The pictures of the mods installed being read beside the page, by the mod's id and the picture's place, each with its path, taken as its reading ends.</summary>
    private readonly Dictionary<(string Mod, int At), (string Path, Task<Image> Reading)> _readingPictures = [];

    /// <summary>
    /// The picture of <paramref name="mod"/>, installed, L and R turned to, once it is read, which this begins beside the
    /// page as a mod offered's are brought, so that no update waits on the disk (#5866); which it is and of how many; none
    /// until it is read, or where it has none or it cannot be read.
    /// </summary>
    private (Texture2D? Picture, int At, int Count) PictureOf(InstalledMod mod)
    {
        IReadOnlyList<string> paths = mod.Unread is null ? mod.Manifest.Previews ?? [] : [];
        int at = PictureAt(mod.Id, paths.Count);
        if (paths.Count == 0)
            return (null, 0, 0);
        if (_pictures.TryGetValue((mod.Id, at), out Texture2D? picture))
            return (picture, at, paths.Count);
        string path = paths[at];
        if (!_readingPictures.ContainsKey((mod.Id, at)))
            _readingPictures[(mod.Id, at)] = (path, Task.Run(() => PreviewOf(mod, path)));
        return (null, at, paths.Count);
    }

    /// <summary>Takes the picture read for the mod and the place of <paramref name="key"/>, none where it could not be read, and draws the page again.</summary>
    /// <param name="key">The mod's id and the picture's place among its previews.</param>
    /// <param name="path">The picture's path within the mod, which a warning names.</param>
    /// <param name="reading">The reading, ended.</param>
    private void PictureRead((string Mod, int At) key, string path, Task<Image> reading)
    {
        _readingPictures.Remove(key);
        Texture2D? picture;
        try
        {
            picture = ImageTexture.CreateFromImage(reading.GetAwaiter().GetResult());
        }
        catch (ContentException broken)
        {
            // A mod's broken preview is no picture, and the log says which and why.
            GD.PushWarning($"The preview {path} of the mod \"{key.Mod}\" could not be read: {broken.Message}");
            picture = null;
        }

        _pictures[key] = picture;
        if (_page is not (Page.Top or Page.Preview) && _work is null && _typing is null)
            Redraw();
    }

    /// <summary>
    /// The picture of <paramref name="offered"/> L and R turned to, once its pictures are brought, which this begins; which
    /// it is and of how many, as its manifest counts them until they are brought; none until then, or where it has none.
    /// </summary>
    private (Texture2D? Picture, int At, int Count) PictureOf(RepositoryMod offered)
    {
        string key = KeyOf(offered);
        if (offered.Manifest.Previews is not { Count: > 0 } paths)
            return (null, PictureAt(key, 0), 0);
        if (!_offeredPreviews.TryGetValue(key, out IReadOnlyList<Image>? brought))
        {
            Bring(offered);
            return (null, PictureAt(key, paths.Count), paths.Count);
        }

        int at = PictureAt(key, brought.Count);
        if (brought.Count == 0)
            return (null, 0, 0);
        if (!_pictures.TryGetValue((key, at), out Texture2D? picture))
            picture = _pictures[(key, at)] = ImageTexture.CreateFromImage(brought[at]);
        return (picture, at, brought.Count);
    }

    /// <summary>Begins bringing the pictures of <paramref name="offered"/> quietly, unless they are being brought already.</summary>
    private void Bring(RepositoryMod offered) =>
        _bringing.TryAdd(KeyOf(offered), ModRepository.Previews(offered, OnGitHub));

    /// <summary>Takes the pictures brought for the mod of <paramref name="key"/>, none where they could not be, and draws the page again.</summary>
    private void Brought(string key, Task<IReadOnlyList<Image>> bringing)
    {
        _bringing.Remove(key);
        if (!bringing.IsCompletedSuccessfully)
            GD.PushWarning($"The previews of the mod \"{key}\" could not be brought: {bringing.Exception?.GetBaseException().Message ?? "the bringing was given up"}");
        _offeredPreviews[key] = bringing.IsCompletedSuccessfully ? bringing.Result : [];
        if (_page is not (Page.Top or Page.Preview) && _work is null && _typing is null)
            Redraw();
    }

    /// <summary>The preview picture at <paramref name="path"/> in <paramref name="mod"/>, installed.</summary>
    /// <param name="mod">The mod, whose own folder the picture is read from, and which a failure is laid to.</param>
    /// <param name="path">The PNG's path within the mod, as its manifest names it.</param>
    /// <exception cref="ContentException">It is not there, or is no PNG.</exception>
    private static Image PreviewOf(InstalledMod mod, string path)
    {
        try
        {
            return ModRepository.PictureOf(File.ReadAllBytes(Path.Combine(mod.Folder, path)), path);
        }
        catch (Exception wrong) when (wrong is IOException or InvalidDataException)
        {
            throw new ContentException(path, wrong.Message, wrong) { InMod = new ModPlace(mod.Folder, path, 0) };
        }
    }

    /// <summary>Shows <paramref name="pictures"/>, the previews of the mod shown, from the one L and R turned to; with none, says so and stays.</summary>
    private void OpenPreviews(IReadOnlyList<Image> pictures)
    {
        // Pictures that could not be brought leave the page as it is, saying so.
        if (pictures.Count == 0)
        {
            Say(Said("mods_no_picture"));
            return;
        }

        _from = _page;
        _preview.Show(pictures, Math.Clamp(ModShown()?.At ?? 0, 0, pictures.Count - 1));
        Open(Page.Preview, _key, 0);
    }

    /// <summary>
    /// On the page of a mod's previews, goes back by the corner's BACK, and shows the picture the input turns to
    /// (<see cref="ModPreviewsPage.Turns"/>); the mod's page then shows the one shown last.
    /// </summary>
    private ModsMode StepPreview(GameInput input)
    {
        CornerButtons corner = Corner;
        if (corner.Pressed(input, Data.Controls.B))
            return GoBack();
        if (!_preview.Turns(input, corner))
            return this;
        Sound(menu => menu.MoveSound);
        _pictureAt = _preview.At;
        ShowPreview();
        return this;
    }
}
