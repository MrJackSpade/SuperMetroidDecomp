using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>A row of a modern menu, as it now stands: its name, what it shows, and what it is for.</summary>
internal sealed record ModernRow(
    string Name, ModernMark Mark = ModernMark.None, string Value = "", bool On = false, float Level = 0, string? Group = null,
    bool Sub = false, bool Held = false, string? About = null, bool Warns = false)
{
    /// <summary>What is played where it is told of, in place of its picture, where it can be; none for a row with nothing to show so.</summary>
    public LiveScene? Scene { get; init; }

    /// <summary>The preset of the filter <see cref="Scene"/> is drawn through; none for one shown as it is.</summary>
    public string? Filter { get; init; }

    /// <summary>What the look says the row chosen is, over what it is for; its name where none is given.</summary>
    public string? AboutTitle { get; init; }

    /// <summary>What the row is for at length, said in place of <see cref="About"/> where there is room.</summary>
    public ModernHelp? Help { get; init; }

    /// <summary>Whether the setting is other than a new player has it, which a mark after its name says.</summary>
    public bool Changed { get; init; }

    /// <summary>What is said in place of a <see cref="ModernMark.Key"/>'s button where it has none.</summary>
    public string? Unset { get; init; }

    /// <summary>Whether a switch held still shows what it is set to, being held only for now; any other held is off.</summary>
    public bool HeldAsSet { get; init; }

    /// <summary>Whether it does what the page is for, and so is written heavier than the settings above it.</summary>
    public bool Acts { get; init; }

    /// <summary>A picture shown with what the row is for.</summary>
    public Texture2D? Picture { get; init; }

    /// <summary>Whether a scene of it is still to come, whose room is kept for it.</summary>
    public bool SceneComes { get; init; }

    /// <summary>What a card says of its saved game; null for one that holds none.</summary>
    public ModernSave? Save { get; init; }

    /// <summary>The scene played behind the whole page while the row is chosen; null for none.</summary>
    public LiveScene? Behind { get; init; }

    /// <summary>What is said of it under its name, which is then larger; each line of it on a line of its own.</summary>
    public string? Under { get; init; }
}
