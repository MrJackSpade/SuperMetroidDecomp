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
/// What a page shows of a mod beside its rows, installed or offered.
/// </content>
public abstract partial class ModsMode
{
    /// <summary>
    /// What a page shows of a mod beside its rows: what its manifest says, the picture L and R turned to, which of how many
    /// pictures it is, whether an update of it is offered, what is wrong with it, whether it changes play, each NEEDS met,
    /// and the scene it is shown by in place of the pictures, or that one is still to come.
    /// </summary>
    private protected sealed record ModLook(Engine.Values.ModManifestData Manifest, Texture2D? Picture, int At, int Pictures, bool Updates, IReadOnlyList<string> Wrong, bool ChangesPlay, IReadOnlyList<string> Met, LiveScene? Scene = null, bool SceneComes = false);

    /// <summary>The mod the page shown is of, or on INSTALLED and BROWSE the one the cursor is on, BROWSE's first while it is on TAG or FIND; none on REPOSITORIES, or a list with none.</summary>
    private protected ModLook? ModShown()
    {
        Row row = _shown[_row];
        return PageOfMod() switch
        {
            Page.Installed => row.Act == Act.OpenInstalled ? LookOf(Mods.Find(Key(row))) : null,
            Page.Browse => row.Act == Act.OpenOffered ? LookOf(OfferedOf(Key(row))) : _browse.Found(_offered).FirstOrDefault() is { } found ? LookOf(found) : null,
            Page.Repositories => null,
            _ => PageOfMod() == Page.InstalledMod ? LookOf(Mods.Find(KeyShown())) : LookOf(OfferedShown()),
        };
    }

    /// <summary>
    /// What a page shows of <paramref name="mod"/>, installed: that it is set aside, as it is wrong, each mod it needs that
    /// is not there and why, and each NEEDS that is met.
    /// </summary>
    private ModLook LookOf(InstalledMod mod)
    {
        bool aside = IsSetAside(mod);
        (Texture2D? picture, int at, int count) = PictureOf(mod);
        return new ModLook(mod.Manifest, picture, at, count, UpdateOf(mod) is not null,
            [.. aside ? [Said("mods_failed", ("why", WhyAside(mod)))] : Array.Empty<string>(), .. WrongOf(mod.Manifest)], mod.ChangesPlay, MetOf(mod.Manifest),
            // The scene stands in the place of the first picture, and L and R turn from it to the others.
            aside || at > 0 ? null : _scenes.Shown(mod));
    }

    /// <summary>
    /// What a page shows of <paramref name="offered"/>: whether it is an update of the one installed, each
    /// mod it needs that is not there, and each NEEDS met.
    /// </summary>
    private ModLook LookOf(RepositoryMod offered)
    {
        (Texture2D? picture, int at, int count) = PictureOf(offered);
        OfferedClips clips = _clips;
        return new(offered.Manifest, picture, at, count, InstalledAs(offered.Id) is { } installed && IsUpdate(offered, installed),
            [.. WrongOf(offered.Manifest)], false, MetOf(offered.Manifest), at > 0 ? null : clips.Of(offered), at == 0 && clips.Comes(offered));
    }

    /// <summary>Each NEEDS of the mod <paramref name="manifest"/> describes that is met.</summary>
    private IReadOnlyList<string> MetOf(Engine.Values.ModManifestData manifest) => [.. Rules.NeedsOf(manifest).Where(need => need.State == NeedState.Met).Select(NeedWords)];

    /// <summary>That an update is offered, as a mod's row and page say it.</summary>
    private protected string UpdateOffered() => Said("mods_update_offered", ("name", Said("mods_update")));

    /// <summary>The mod offered that is an update of <paramref name="mod"/>, of the mods offered read so far; none where none is.</summary>
    private RepositoryMod? UpdateOf(InstalledMod mod) => (_offered ?? []).FirstOrDefault(offered => offered.Id == mod.Id && IsUpdate(offered, mod));
}
