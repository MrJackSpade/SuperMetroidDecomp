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
/// Opening a page and going back from one, and what the page shown is of.
/// </content>
public abstract partial class ModsMode
{
    /// <summary>
    /// Goes back a page, the cursor on what it came from; from the first page, to the title at its rest. In the modern looks,
    /// from a row of a tab it goes to the tabs, as the settings do.
    /// </summary>
    private protected ModsMode GoBack()
    {
        if (GoesBackOwnWay())
            return this;
        Sound(_ => BackSound);

        string? from = _key;
        Row[] Rows(Page page) => RowsOf(page, null);
        int At(Page page, Func<Row, bool> came) => Math.Max(0, Array.FindIndex(Rows(page), row => came(row)));
        switch (_page)
        {
            case Page.Top:
                ScreenFade fade = _fade ?? throw NotShown();
                fade.FadeOut(fade.Levels);

                // The looks of the mods laid now have their shaders drawn before anything else is shown (#5311).
                // A mod switched on that asks to reach a host or keep a store is asked about first (#5922).
                _afterFade = () => Engine.Looks.LookShadersMode.Before(Session, () => ModApprovalMode.Due(Session, static () => new TitleMode(TitleMode.Beginning.AtRest))
                    ?? new TitleMode(TitleMode.Beginning.AtRest));
                return this;
            case Page.Installed:
                Open(Page.Top, null, At(Page.Top, row => row.Act == Act.Installed));
                return this;
            case Page.InstalledMod:
                Open(Page.Installed, null, At(Page.Installed, row => row.Key == from));
                return this;
            case Page.Browse:
                Open(Page.Top, null, At(Page.Top, row => row.Act == Act.Browse));
                return this;
            case Page.Offered:
                Open(Page.Browse, null, At(Page.Browse, row => row.Key == from));
                return this;
            default:
                Open(Page.Top, null, At(Page.Top, row => row.Act == Act.Repositories));
                return this;
            case Page.Ask when _askFrom == Page.Repositories:
                Open(Page.Repositories, null, At(Page.Repositories, row => row.Key == from));
                return this;
            case Page.Ask:
                Open(_askFrom, _key, 0);
                return this;
            case Page.Details:
            case Page.Preview:
                Act came = _page == Page.Details ? Act.Details : Act.Previews;
                Open(_from, _key, Math.Max(0, Array.FindIndex(RowsOf(_from, _key), row => row.Act == came)));
                return this;
        }
    }

    /// <summary>Shows <paramref name="page"/>, of <paramref name="key"/>, the cursor on <paramref name="row"/>; what was said goes.</summary>
    /// <param name="page">Which page.</param>
    /// <param name="key">The mod or repository it is of, as <see cref="_key"/> has it; null for a page of nothing.</param>
    /// <param name="row">Which of its rows, the first being 0; one past its last goes to the last.</param>
    private protected void Open(Page page, string? key, int row)
    {
        (_page, _key, _said, _notice) = (page, key, null, null);
        ShowRows(row);
    }

    /// <summary>What the page shown is of.</summary>
    private protected string KeyShown() => _key ?? throw new InvalidOperationException($"The page {_page} is of nothing.");

    /// <summary>The id of the mod UNINSTALL asks of.</summary>
    private protected string UninstallingId() => _askFrom == Page.InstalledMod ? KeyShown() : OfferedShown().Id;

    /// <summary>The pages of its own <paramref name="mod"/> gives, while it is on, by their data files (#4979).</summary>
    /// <param name="mod">The mod, whose folder a page must lie in as the content now has it; one another mod lies over is not its.</param>
    private IEnumerable<string> PagesOf(InstalledMod mod) => Session.Content.FilesWithin(ScriptedPage.Folder).Select(file => $"{ScriptedPage.Folder}/{file}")
        .Where(page => Path.GetFullPath(Session.Content.WhereOf(page)).StartsWith(mod.Folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));

    /// <summary>The page of the mod the page shown is of: the one DETAILS, PICTURES or UNINSTALL was opened from, and REPOSITORIES for REMOVE; the page itself for any other.</summary>
    private protected Page PageOfMod() => _page switch
    {
        Page.Details or Page.Preview => _from,
        Page.Ask => _askFrom,
        _ => _page,
    };

    /// <summary>The manifest of the mod the page shown is of; none on a page of no mod.</summary>
    private protected Engine.Values.ModManifestData? ManifestShown() => PageOfMod() switch
    {
        Page.InstalledMod => Mods.Find(KeyShown()).Manifest,
        Page.Offered => OfferedShown().Manifest,
        _ => null,
    };
}
