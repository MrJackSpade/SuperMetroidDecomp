using Engine.Content;

namespace Game.Menus;

/// <summary>
/// The questions of the mods' rules (<see cref="ModRules"/>) as they are asked of the mods installed: what a mod needs and
/// how each of those stands, what switching a mod on would switch on with it, and whether it is held at OFF.
/// </summary>
/// <param name="mods">The mods installed, which each question is answered by as they stand when it is asked.</param>
internal sealed class InstalledModRules(InstalledMods mods)
{
    /// <summary>What the mod <paramref name="manifest"/> describes needs, each with how it stands by the mods installed (<see cref="ModRules.NeedsOf"/>).</summary>
    internal IReadOnlyList<ModNeed> NeedsOf(Engine.Values.ModManifestData manifest) =>
        ModRules.NeedsOf(manifest.Requires, id => mods.All.FirstOrDefault(mod => mod.Id == id)?.On);

    /// <summary>
    /// Whether <paramref name="mod"/> is held at OFF, as something it needs could not be met by switching it on
    /// (<see cref="ModRules.HeldOff"/>).
    /// </summary>
    internal bool IsHeldOff(InstalledMod mod) => mod.Unread is null && ModRules.HeldOff(mod.On, SwitchingOn(mod.Id).Mods);

    /// <summary>What switching the mod installed as <paramref name="id"/> on does: the mods it switches on, or what it needs that keeps it off (<see cref="ModRules.SwitchingOn"/>).</summary>
    internal (IReadOnlyList<string>? Mods, ModNeed? Blocking) SwitchingOn(string id) => ModRules.SwitchingOn(id, mods.All.DistinctBy(each => each.Id).ToDictionary(each => each.Id, each =>
        new ModStanding(each.On, each.Unread is null, each.Manifest.Requires,
            each.Manifest.Api is not { } written || written == Engine.Mods.ModThings.Api, each.Manifest.Conflicts)));
}
