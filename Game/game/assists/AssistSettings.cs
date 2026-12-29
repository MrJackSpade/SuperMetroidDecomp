using Engine.Actors;
using Engine.Core;
using Engine.Ui;
using Game.Data;
using Godot;
using Engine.Json;

namespace Game.Assists;

/// <summary>
/// What a tester has asked of the game to make it easier to try: the old game's tester's options. None of it is the
/// cartridge's, and with all of it off the game plays as the cartridge does.
/// </summary>
/// <remarks>
/// It is written as it was before the game wrote its own JSON (#4793), with names as the code declares them, so that the
/// settings testers hold read as they did; a value an older file holds that the game no longer has is passed over.
/// </remarks>
[JsonSerializable]
[JsonNaming(JsonCase.Pascal)]
[JsonTolerant]
[Engine.Shared.NotForMods("The tester's own settings, kept on the device.")]
public sealed partial class AssistSettings
{
    /// <summary>
    /// Whatever hurts Samus takes its usual energy, but energy that would be gone is left at one; a shinespark does not
    /// end for want of energy and goes on costing her down to one.
    /// </summary>
    public bool Invincible { get; set; }

    /// <summary>Each kind of ammunition she can hold any of never stays at none.</summary>
    public bool AmmoNeverRunsOut { get; set; }

    /// <summary>She is given everything there is to collect, full, as a game begins or is loaded and as this is switched on.</summary>
    public bool GrantsAllEquipment { get; set; }

    /// <summary>The way down to Tourian is open in the statues' hall, with no boss counted beaten.</summary>
    public bool TourianOpen { get; set; }

    /// <summary>A saved game is loaded with its bosses outside Tourian, Shaktool's path and all five eye doors as they were before she met them.</summary>
    public bool ResetsBossesOnLoad { get; set; }

    /// <summary>An escape's countdown runs as usual down to one second and stays there.</summary>
    public bool CountdownHolds { get; set; }

    /// <summary>What the maps show beyond what she has explored and found.</summary>
    public MapReveal MapReveal { get; set; }
}
