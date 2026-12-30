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
/// The rows of each page: which a page has, how each is drawn and what is said of it, and the cursor's move among them.
/// </content>
public abstract partial class ModsMode
{
    /// <summary>
    /// The rows of <paramref name="page"/>, of <paramref name="key"/>; a list with nothing in it has a row that says so,
    /// which does nothing.
    /// </summary>
    private Row[] RowsOf(Page page, string? key) => page switch
    {
        Page.Top => [new(Act.Installed), new(Act.Browse), new(Act.Repositories)],
        Page.Installed => Mods.All.Count == 0 ? [new(Act.Nothing)]
            : [.. Mods.All.Select(mod => new Row(Act.OpenInstalled, mod.Id))],
        Page.InstalledMod => key is { } id && Mods.Find(id) is var mod
            ? mod.Unread is not null ? [new(Act.Switch)]
            : [new(Act.Switch), .. mod.Options.Select(option => new Row(Act.SwitchOption, option.Id)), .. PagesOf(mod).Select(page => new Row(Act.OpenPage, page)), .. NeedsRows(mod.Manifest), .. AboutRows(mod.Manifest)]
            : throw new InvalidOperationException("A mod's page is of no mod."),
        Page.Browse => [new(Act.Tag), new(Act.Search), .. _browse.Found(_offered).Any() ? _browse.Found(_offered).Select(mod => new Row(Act.OpenOffered, KeyOf(mod))) : [new Row(Act.Nothing)]],
        Page.Details or Page.Preview => [new(Act.Nothing)],
        Page.Ask => [new(Act.Yes), new(Act.No)],
        Page.Offered => OfferedOf(key ?? throw new InvalidOperationException("A mod's page is of no mod.")).Manifest is var offered
            ? [.. (offered.Options ?? []).Select(option => new Row(Act.OfferedOption, option.Id)), .. NeedsRows(offered), .. AboutRows(offered)]
            : [],
        _ => [.. Repositories().Select(repository => new Row(Act.Repository, repository)), new(Act.AddRepository)],
    };

    /// <summary>A row NEEDS for each mod the mod <paramref name="manifest"/> describes needs, by its id.</summary>
    private static Row[] NeedsRows(Engine.Values.ModManifestData manifest) => [.. (manifest.Requires ?? []).Select(id => new Row(Act.Needs, id))];

    /// <summary>DETAILS, and PREVIEWS where the mod <paramref name="manifest"/> describes gives previews.</summary>
    /// <param name="manifest">What a mod installed, or one offered, says of itself.</param>
    private static Row[] AboutRows(Engine.Values.ModManifestData manifest) =>
        [new(Act.Details), .. manifest.Previews is { Count: > 0 } ? [new Row(Act.Previews)] : Array.Empty<Row>()];

    /// <summary>A row as a page in the frame draws it: its name, its value at the right and what it is said as (<see cref="Tone"/>), a second value before that, whether it is held (dim), the group it heads or stands in, and whether a rule stands before it.</summary>
    private protected readonly record struct RowLook(string Name, string? Value = null, Tone Tone = Tone.Plain, string? Second = null, bool SecondLit = false,
        bool Held = false, string? Group = null, bool Ruled = false);

    /// <summary>What a row's value is said as, which each look has a colour for.</summary>
    private protected enum Tone
    {
        /// <summary>As any value.</summary>
        Plain,

        /// <summary>Switched on.</summary>
        On,

        /// <summary>Asking to be seen: something is wrong, or newer.</summary>
        Lit,

        /// <summary>Of less weight than the row's name.</summary>
        Dim,
    }

    /// <summary>Lays the page shown, the cursor on <paramref name="row"/>, one past its last going to the last.</summary>
    private protected void ShowRows(int row)
    {
        _shown = RowsOf(_page, _key);
        _row = Math.Clamp(row, 0, _shown.Length - 1);
        ShowPage();
    }

    /// <summary>The heading of <paramref name="page"/>: a mod's page's is the mod's name.</summary>
    private protected string HeadingOf(Page page) => page switch
    {
        Page.Top => Said("mods_heading"),
        Page.Installed => Said("mods_installed_list"),
        Page.Browse => Said("mods_browse"),
        Page.Repositories => Said("mods_repositories"),
        Page.InstalledMod => NameOf(Mods.Find(KeyShown()).Manifest),
        Page.Offered => NameOf(OfferedShown().Manifest),
        Page.Details => Said("mods_details"),
        Page.Ask => Said(_askFrom == Page.Repositories ? "mods_remove_heading" : "mods_uninstall_heading"),
        _ => Said("mods_previews"),
    };

    /// <summary>
    /// How a row of a page in the frame is drawn: a mod installed with ON or OFF, and before it, lit, that
    /// an update is offered; a mod offered with INSTALLED, or, lit, that it is an update,
    /// a rule before the first; a repository with how many mods it offers; the mod's settings, and its own pages, what
    /// it needs, DETAILS and PICTURES, under their groups' headings; a list's row that says it has nothing, dim.
    /// </summary>
    private protected RowLook LookOf(Row row, int at)
    {
        string Words(string key) => Said(key);
        string group = Words("mods_group_mod");
        bool afterFind = at > 0 && _shown[at - 1].Act == Act.Search;
        switch (row.Act)
        {
            case Act.OpenInstalled:
                InstalledMod mod = Mods.Find(Key(row));
                bool updates = UpdateOf(mod) is not null;
                if (IsSetAside(mod))
                    return new(NameOf(mod.Manifest), Words("mods_set_aside"), Tone.Lit);
                if (_carrying?.Id == mod.Id)
                    return new(NameOf(mod.Manifest), OnOff(mod.On), mod.On ? Tone.On : Tone.Plain, Words("mods_moving"), true);
                return new(NameOf(mod.Manifest), OnOff(mod.On), mod.On ? Tone.On : Tone.Plain,
                    updates ? UpdateOffered() : null, updates);
            case Act.OpenOffered:
                RepositoryMod offered = OfferedOf(Key(row));
                InstalledMod? installed = InstalledAs(offered.Id);
                return installed is null ? new(NameOf(offered.Manifest), Ruled: afterFind)
                    : IsUpdate(offered, installed) ? new(NameOf(offered.Manifest), UpdateOffered(), Tone.Lit, Ruled: afterFind)
                    : new(NameOf(offered.Manifest), Words("mods_installed_list"), Ruled: afterFind);
            case Act.Switch:
                InstalledMod switched = Mods.Find(KeyShown());
                return IsSetAside(switched) ? new(Words("mods_switched_on"), Words("mods_set_aside"), Tone.Lit)
                    : new(Words("mods_switched_on"), OnOff(switched.On), switched.On ? Tone.On : Tone.Plain, Held: Rules.IsHeldOff(switched));
            case Act.SwitchOption:
                InstalledOption option = OptionOf(row);
                return new(OptionName(option.Name), OnOff(option.On), option.On ? Tone.On : Tone.Plain, Held: !IsLive(Mods.Find(KeyShown())), Group: Words("menu_options"));
            case Act.OfferedOption:
                Engine.Values.ModOptionData offeredOption = OfferedOptionOf(row);
                return new(OptionName(offeredOption.Name), OnOff(offeredOption.On), Held: true, Group: Words("menu_options"));
            case Act.OpenPage:
                return new(ScriptedScreen.Read(Session.Content, Key(row)).Name.Capitals(InCapitals), Group: group);
            case Act.Needs:
                ModNeed need = NeedShown(Key(row));
                return new(NeedWords(need), Held: need.State == NeedState.Met, Group: group);
            case Act.Details:
                return new(Words("mods_details"), Group: group);
            case Act.Previews:
                return new(Words("mods_previews"), Group: group);
            case Act.Tag:
                return new(Words("mods_tag"), (_browse.Tag ?? Words("mods_all")).Capitals(InCapitals));
            case Act.Search:
                return new(Words("mods_find"), $"{(_typing?.Entry is { } searching ? searching.Text : _browse.Search.Capitals(InCapitals))}_");
            case Act.Repository:
                int offers = (_offered ?? []).Count(each => string.Equals(each.Repository, Key(row), StringComparison.OrdinalIgnoreCase));
                if (_offered is not null && _notFound.Contains(Key(row)))
                    return new(Key(row).Capitals(InCapitals), Words("mods_not_found"), Tone.Lit);
                return new(Key(row).Capitals(InCapitals), _offered is null ? null
                    : offers == 1 ? Words("mods_repository_mod") : Said("mods_repository_mods", ("count", $"{offers}")), Tone.Dim);
            case Act.AddRepository:
                return _typing?.Entry is { } typing ? new(Words("mods_add"), $"{typing.Text}_", Ruled: true)
                    : new(Words("mods_add"), Words("mods_owner_name"), Tone.Dim, Ruled: true);
            case Act.Yes:
                return new(Words("title_menu_yes"));
            case Act.No:
                return new(Words("title_menu_no"));
            default:
                return new(Words(_page == Page.Installed ? "mods_none" : _reading is not null ? "mods_working" : OffersReadingAgain && FailedToRead ? "menus_mods_not_read" : "mods_found_none"), Held: true, Ruled: afterFind);
        }
    }

    /// <summary>What a row of a page in the frame does, said under the rows while the cursor is on it; none where nothing need be said.</summary>
    private protected string? RowAbout(Row row) => row.Act switch
    {
        Act.OpenInstalled => Mods.Find(Key(row)) is var mod && IsSetAside(mod)
            ? $"{Said("mods_failed", ("why", WhyAside(mod)))}." : mod.Manifest.Description?.Capitals(InCapitals),
        Act.OpenOffered => OfferedOf(Key(row)).Manifest.Description?.Capitals(InCapitals),
        Act.Switch when IsSetAside(Mods.Find(KeyShown())) => Said("mods_failed_held", ("why", WhyAside(Mods.Find(KeyShown())))),
        Act.Switch => Rules.SwitchingOn(KeyShown()).Blocking is { } unmet && Rules.IsHeldOff(Mods.Find(KeyShown()))
            ? Said("mods_held_needs", ("name", NameById(unmet.Id)), ("why", WhyNotMet(unmet)))
            : Said("mods_about_switch"),
        Act.SwitchOption => IsLive(Mods.Find(KeyShown())) ? OptionOf(row).Description?.Capitals(InCapitals)
            : Said(IsSetAside(Mods.Find(KeyShown())) ? "mods_option_locked_aside" : "mods_option_locked_off"),
        Act.OfferedOption => InstalledAs(OfferedShown().Id) is not null ? Said("mods_option_on_its_page")
            : string.Join(" ", new[] { OfferedOptionOf(row).Description?.Capitals(InCapitals), Said("mods_option_once_installed") }.Where(words => !string.IsNullOrEmpty(words))),
        Act.Needs => NeedShown(Key(row)) is { State: not NeedState.Met } unmet ? $"{WhyNotMet(unmet)}." : null,
        Act.Details => Said("mods_about_details"),
        Act.Previews => Said("mods_about_pictures"),
        Act.Tag => Said("mods_about_tag"),
        Act.Search => Said("mods_about_find"),
        Act.Repository when _offered is not null && _notFound.Contains(Key(row)) => Said("mods_nothing_at", ("repository", Key(row).Capitals(InCapitals))),
        Act.Repository => Said(IsProject(row.Key) ? "mods_about_project" : "mods_about_repository"),
        Act.AddRepository => Said("mods_about_add"),
        Act.Yes when _askFrom == Page.Repositories => Said("mods_about_remove_yes", ("repository", KeyShown().Capitals(InCapitals))),
        Act.Yes => Said("mods_about_yes", ("name", NameOf(Mods.Find(UninstallingId()).Manifest))),
        Act.No => Said("mods_about_keep"),
        Act.Nothing when _page == Page.Installed => Said("mods_about_none"),
        Act.Nothing when _page == Page.Browse => _offered is null ? ReadingSaid : Said("mods_about_found_none"),
        _ => null,
    };

    /// <summary>What a row names, an error for one that names nothing.</summary>
    /// <param name="row">A row whose act needs a mod, an option, a page or a repository.</param>
    private protected static string Key(Row row) => row.Key ?? throw new InvalidOperationException($"A row {row.Act} names nothing.");

    /// <summary>
    /// The rows of DETAILS, a table with no row to choose: the mod's maker, the repository it is from, its tags, the mods it needs (lit where one is missing) and those it cannot be
    /// beside, each where it names any; and that it changes play (which TAS SYNC sets aside) where it is installed and does.
    /// </summary>
    private protected IReadOnlyList<RowLook> DetailLooks()
    {
        Engine.Values.ModManifestData manifest = ManifestShown() ?? throw new InvalidOperationException("A mod's details are of no mod.");
        var looks = new List<RowLook>();
        void Add(string key, string? value, bool wrong = false)
        {
            if (value is { Length: > 0 })
                looks.Add(new(Said(key), value.Capitals(InCapitals), wrong ? Tone.Lit : Tone.Dim));
        }

        IReadOnlyList<ModNeed> needs = Rules.NeedsOf(manifest);
        Add("mods_detail_by", manifest.Author);
        Add("mods_detail_from", manifest.Source);
        Add("mods_detail_tags", string.Join(", ", manifest.Tags ?? []));
        Add("mods_detail_needs", string.Join(", ", needs.Select(need => NameById(need.Id))), wrong: needs.Any(need => need.State != NeedState.Met));
        Add("mods_detail_not_with", string.Join(", ", (manifest.Conflicts ?? []).Select(NameById)));
        if (_from == Page.InstalledMod && Mods.Find(KeyShown()).ChangesPlay)
            looks.Add(new(Said("mods_changes_play")));
        return looks;
    }

    /// <summary>The option of the mod offered shown that <paramref name="row"/> names.</summary>
    private protected Engine.Values.ModOptionData OfferedOptionOf(Row row) => (OfferedShown().Manifest.Options ?? []).FirstOrDefault(option => option.Id == Key(row))
        ?? throw new KeyNotFoundException($"The mod offered \"{OfferedShown().Id}\" has no option \"{Key(row)}\".");

    /// <summary>The option of the mod shown that <paramref name="row"/> names.</summary>
    /// <param name="row">A row that switches an option, by its id; one the mod has not is an error.</param>
    private protected InstalledOption OptionOf(Row row) => Mods.Find(KeyShown()).Options.FirstOrDefault(option => option.Id == Key(row))
        ?? throw new KeyNotFoundException($"The mod \"{KeyShown()}\" has no option \"{Key(row)}\".");

    private string OnOff(bool on) => Said(on ? "menu_on" : "menu_off");

    /// <summary>A mod's name as the page shows it, in capitals, as the lettering draws them.</summary>
    private protected string NameOf(Engine.Values.ModManifestData manifest) => manifest.Name.Capitals(InCapitals);

    /// <summary>Moves the cursor onto <paramref name="row"/>, with the sound of it moving; what was said goes.</summary>
    private void MoveTo(int row)
    {
        _row = row;
        _said = null;
        Sound(menu => menu.MoveSound);
        ShowChoice();
    }

    /// <summary>Says <paramref name="said"/> beneath the rows; null for what the cursor's row is.</summary>
    /// <param name="said">In the player's language, broken into two lines at most.</param>
    private void Say(string? said)
    {
        _said = said;
        ShowSaid();
    }
}
