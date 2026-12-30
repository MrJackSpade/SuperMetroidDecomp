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
/// Switching a mod on and off with the mods it needs, and what is said of a need not met or a mod set aside.
/// </content>
public abstract partial class ModsMode
{
    /// <summary>The mod <paramref name="id"/> as the mod shown needs it, with how it stands.</summary>
    private ModNeed NeedShown(string id) => Rules.NeedsOf(ManifestShown() ?? throw new InvalidOperationException("A NEEDS row is of no mod.")).First(need => need.Id == id);

    /// <summary>The mod installed under <paramref name="id"/>; none where none is.</summary>
    /// <param name="id">The mod's id, whichever repository it came from.</param>
    private protected InstalledMod? InstalledAs(string id) => Mods.All.FirstOrDefault(mod => mod.Id == id);

    /// <summary>The questions of the mods' rules, as they are asked of the mods installed.</summary>
    private InstalledModRules Rules => _rules ??= new InstalledModRules(Mods);

    /// <summary>What <see cref="Rules"/> made; null until it is first asked for.</summary>
    private InstalledModRules? _rules;

    /// <summary>
    /// Switches <paramref name="mod"/> off, or on with each mod it needs that is off (<see cref="ModRules.SwitchingOn"/>);
    /// one whose manifest cannot be read, on its own, to be told of as it is laid.
    /// </summary>
    private void Switch(InstalledMod mod)
    {
        foreach (string id in mod.On || mod.Unread is not null ? [mod.Id] : Rules.SwitchingOn(mod.Id).Mods ?? [])
            Mods.Switch(id, !mod.On);
        Changed(null);
    }

    /// <summary>A mod needed, as NEEDS LIT LAB.</summary>
    private string NeedWords(ModNeed need) => Said("mods_needs", ("name", NameById(need.Id)));

    /// <summary>Why <paramref name="need"/> is not met: the mod is not installed, cannot be on, or is switched off.</summary>
    private string WhyNotMet(ModNeed need) => need.State switch
    {
        NeedState.NotInstalled => Said("mods_need_not_installed"),
        NeedState.CannotBeOn => Said("mods_need_cannot_be_on"),
        NeedState.CannotBeBeside => Said("mods_need_not_beside", ("name", NameById(need.Beside ?? ""))),
        _ => Said("mods_need_off"),
    };

    /// <summary>
    /// The lit lines of what is wrong with the mod <paramref name="manifest"/> describes, as the page says them beside its
    /// picture: each NEEDS not met and why.
    /// </summary>
    private IEnumerable<string> WrongOf(Engine.Values.ModManifestData manifest) =>
        Rules.NeedsOf(manifest).Where(need => need.State != NeedState.Met).SelectMany(need => new[] { NeedWords(need), WhyNotMet(need) });

    /// <summary>A mod's name by its id: the one installed, else the one offered, else the id.</summary>
    private string NameById(string id) => InstalledAs(id) is { } installed ? NameOf(installed.Manifest)
        : (_offered ?? []).FirstOrDefault(mod => mod.Id == id) is { } offered ? NameOf(offered.Manifest) : id.Capitals(InCapitals);

    /// <summary>
    /// What is wrong with <paramref name="mod"/>, set aside, in a line without its last full stop: in the game's words
    /// where its failure names them, else the first line of the failure's own; none where it has no failure.
    /// </summary>
    private string WhyAside(InstalledMod mod) =>
        ((mod.Unread ?? Mods.AllSetAside.FirstOrDefault(wrong => wrong.Mod == mod.Id)) is not { } failure ? ""
        : failure.Words is { } words ? Said(words.Name, [.. words.Given.Select(given => (given.Item1, given.Item2.Capitals(InCapitals)))])
        : (failure.Problem ?? "").Split('\n')[0].Capitals(InCapitals)).TrimEnd('.');

    /// <summary>Whether <paramref name="mod"/> is set aside: it cannot be read, or something in it is wrong.</summary>
    private protected bool IsSetAside(InstalledMod mod) => mod.Unread is not null || Mods.AllSetAside.Any(wrong => wrong.Mod == mod.Id);

    /// <summary>Whether <paramref name="mod"/> is played with, so its settings may change: switched on and not set aside.</summary>
    private bool IsLive(InstalledMod mod) => mod.On && !IsSetAside(mod);
}
