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
/// The corner's buttons on the page shown.
/// </content>
public abstract partial class ModsMode
{
    /// <summary>
    /// The corner's buttons on the page shown, and the notice at the bottom left: laid for the display the page is shown
    /// on, so not before the page is, as it is laid first as the menu comes; each update lays it again where it changed.
    /// </summary>
    private protected void ShowCorner()
    {
        CornerButtons corner = Corner;
        if (corner.IsInsideTree())
            corner.Show([.. CornerOf().Select(each => each.Button)], _notice);
    }

    /// <summary>
    /// The corner's buttons on the page shown, each with what it does, and B BACK on every one: on the first, A OPEN and
    /// SEL IMPORT; on INSTALLED, SEL IMPORT, and A OPEN, X SWITCH and, among two or more, Y MOVE on a mod, and while one is
    /// carried A PLACE and B CANCEL alone; on BROWSE, A OPEN on a mod and ◀▶ CHANGE on TAG; on REPOSITORIES, A REMOVE on one the
    /// player added (which asks YES or NO first) and A ADD on ADD; on a mod installed's page, X UPDATE, lit, for a mod from a repository where an update is offered, or X RELOAD for
    /// one from a file, and Y UNINSTALL; on a mod offered's, X INSTALL where none of its id is installed or the one
    /// installed cannot be read (#5113), X UPDATE, lit, where it is an update of the one installed, and Y UNINSTALL where one is
    /// installed. UNINSTALL's and REMOVE's are A CONFIRM and B CANCEL. The pictures' page has B BACK, and L and R with which of how
    /// many is shown where there is more than one.
    /// </summary>
    private IReadOnlyList<(CornerButtons.Button Button, Act Act)> CornerOf()
    {
        var buttons = new List<(CornerButtons.Button, Act)>();
        void Add(string control, string words, Act act) => buttons.Add((new CornerButtons.Button(control, words), act));
        void AddLit(string control, string words, Act act) => buttons.Add((new CornerButtons.Button(control, words, Colour: LitColour), act));
        if (_page == Page.Preview)
        {
            Add(Data.Controls.B, "menu_back", Act.Back);
            if (_preview.Pictures.Count > 1)
                buttons.Add((new CornerButtons.Button(Data.Controls.L, "mods_preview_count", Data.Controls.R,
                    Said: PreviewCount()), Act.Nothing));
            return buttons;
        }

        // While work is under way the page waits for it, but for going back where that stops it.
        if (_work is not null)
        {
            if (_stop is not null)
                Add(Data.Controls.B, "menu_back", Act.Back);
            return buttons;
        }

        // A mod carried is put down or put back; StepCarrying takes these itself.
        if (_carrying is not null)
        {
            Add(Data.Controls.B, "mods_cancel", Act.Nothing);
            Add(Data.Controls.A, "mods_place", Act.Nothing);
            return buttons;
        }

        Add(Data.Controls.B, _page == Page.Ask ? "mods_cancel" : "menu_back", Act.Back);
        if (OnTabs)
        {
            if (_page == Page.Installed)
                Add(Data.Controls.Select, "mods_import", Act.Import);
            Add(Data.Controls.A, NothingInstalled ? "mods_browse" : "mods_open", Act.Nothing);
            return buttons;
        }

        Row row = _shown.Length > 0 ? _shown[Math.Clamp(_row, 0, _shown.Length - 1)] : new(Act.Nothing);
        switch (_page)
        {
            case Page.Top:
                Add(Data.Controls.Select, "mods_import", Act.Import);
                Add(Data.Controls.A, "mods_open", Act.Open);
                break;
            case Page.Installed:
                Add(Data.Controls.Select, "mods_import", Act.Import);
                if (row.Act != Act.OpenInstalled)
                    break;
                if (!Rules.IsHeldOff(Mods.Find(Key(row))))
                    Add(Data.Controls.X, "mods_on_off", Act.SwitchListed);
                if (Mods.All.Count > 1)
                    Add(Data.Controls.Y, "mods_move", Act.Carry);
                Add(Data.Controls.A, "mods_open", Act.Open);
                break;
            case Page.Browse when row.Act == Act.OpenOffered:
                Add(Data.Controls.A, "mods_open", Act.Open);
                break;
            case Page.Browse when row.Act == Act.Tag:
                buttons.Add((new CornerButtons.Button(GameAction.Left.Name, "menu_hint_change", GameAction.Right.Name), Act.Tag));
                break;
            case Page.Repositories when row.Act == Act.AddRepository || !IsProject(row.Key):
                Add(Data.Controls.A, row.Act == Act.AddRepository ? "mods_add" : "mods_remove", Act.Open);
                break;
            case Page.Ask:
                Add(Data.Controls.A, "mods_confirm", Act.Open);
                break;
            case Page.InstalledMod:
                InstalledMod mod = Mods.Find(KeyShown());
                Add(Data.Controls.Y, "mods_uninstall", Act.Uninstall);
                if (mod.Unread is not null || mod.Manifest.Source is null)
                    Add(Data.Controls.X, "mods_reload", Act.Reload);
                else if (UpdateOf(mod) is not null)
                    AddLit(Data.Controls.X, "mods_update", Act.Update);
                break;
            case Page.Offered:
                RepositoryMod offered = OfferedShown();
                InstalledMod? installed = InstalledAs(offered.Id);
                if (installed is not null)
                    Add(Data.Controls.Y, "mods_uninstall", Act.Uninstall);
                if (installed is null || installed.Unread is not null)
                    Add(Data.Controls.X, "mods_install", Act.Install);
                else if (IsUpdate(offered, installed))
                    AddLit(Data.Controls.X, "mods_update", Act.Update);
                break;
        }

        AddToCorner(buttons, row);
        return buttons;
    }
}
