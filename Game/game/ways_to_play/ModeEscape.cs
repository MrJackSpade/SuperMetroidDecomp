using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Godot;
using Game.Menus;

namespace Game.WaysToPlay;

/// <summary>The escape from Zebes in a layout (<see cref="ModeLayout.Escape"/>, <see cref="LaidEscape"/>).</summary>
/// <param name="RecordsAsItBegins">The facts recorded as it begins.</param>
/// <param name="StationsSave">Whether a save station saves through it.</param>
/// <param name="BeamAlsoCarries">The hit kinds the hyper beam carries besides its own through it.</param>
/// <param name="Time">How long it lasts, in hundredths of a second; nil for the game's own time.</param>
[ModRecord("escape")]
public sealed record ModeEscape(IReadOnlyList<string> RecordsAsItBegins, bool StationsSave, IReadOnlyList<string> BeamAlsoCarries, int? Time)
{
    /// <summary>It as a layout holds it.</summary>
    public LaidEscape Laid() => new() { RecordsAsItBegins = [.. RecordsAsItBegins], StationsSave = StationsSave, BeamAlsoCarries = [.. BeamAlsoCarries], Time = Time };
}
