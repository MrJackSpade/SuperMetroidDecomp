using Engine.Content;
using Engine.World;
using Engine.World.Effects;
using Godot;

namespace Game.Rooms;

/// <summary>
/// The heat of a hot room, all of it: what burns Samus, the pulse of the rock's colours, the glow of what they colour, and the
/// shimmer of the air. It does nothing of itself, and lays each of those in the room (<see cref="Lays"/>). A room that is hot in
/// two ways, by where Samus came in, has one for each.
/// </summary>
public partial class RoomHeat : Node, IPlaced, ILaysThings
{
    /// <summary>
    /// A pulse of the rock's colours: what the room calls it, and its file of steps, whose name is also the effect's.
    /// </summary>
    /// <param name="Name">The name of its node.</param>
    /// <param name="StepsFile">The file of its steps, in the colours of the room's set of graphics.</param>
    /// <param name="EffectName">The name it shows its colours under.</param>
    private readonly record struct Pulse(string Name, string StepsFile, string EffectName);

    /// <summary>The pulse of the foreground, which carries the phase the heat is at, and those of its green and its purple rock: the three that colour things standing in a room too.</summary>
    private static readonly Pulse
        Phase = new("NorfairForegroundAndHeatPhase", "colours/{graphics}/norfair_foreground_and_heat_phase.json", "norfair_foreground_and_heat_phase"),
        Green = new("NorfairGreenForegroundHeatGlow", "colours/{graphics}/norfair_green_foreground_heat_glow.json", "norfair_green_foreground_heat_glow"),
        Purple = new("NorfairPurpleForegroundHeatGlow", "colours/{graphics}/norfair_purple_foreground_heat_glow.json", "norfair_purple_foreground_heat_glow");

    /// <summary>Every pulse, in the order they step.</summary>
    private static readonly Pulse[] Pulses =
    [
        Phase,
        Green,
        Purple,
        new("NorfairDarkForegroundHeatGlow", "colours/{graphics}/norfair_dark_foreground_heat_glow.json", "norfair_dark_foreground_heat_glow"),
    ];

    /// <summary>The ongoing damage of the heat on each update, in hundredths of a point.</summary>
    private const int BurnHundredths = 25;

    /// <summary>The things placed in the room, by name, that take the colours of the foreground's pulse with the rock (<see cref="ColourEffect.OnThings"/>).</summary>
    [Export]
    public string[] PhaseOnThings { get; set; } = [];

    /// <summary>The things placed in the room, by name, that take the colours of the green rock's pulse.</summary>
    [Export]
    public string[] GreenOnThings { get; set; } = [];

    /// <summary>The things placed in the room, by name, that take the colours of the purple rock's pulse.</summary>
    [Export]
    public string[] PurpleOnThings { get; set; } = [];

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>
    /// The shimmer, the heat that burns, the pulses in order, and the glow, which shines over whatever of the room's surroundings
    /// comes after: each there when the heat is.
    /// </summary>
    /// <param name="content">Not needed: none of them has a definition.</param>
    public IEnumerable<LaidThing> Lays(ContentLibrary content)
    {
        yield return Part("HeatShimmer", LaidPlace.Beside,
            () => new HeatShimmer { WaveFile = "effects/backdrop_wave_heat.json", EffectName = "heat_shimmer", PresentWhen = PresentWhen });
        yield return Part("Heat", LaidPlace.Beside,
            () => new OverlayEffect { EffectName = Game.Data.RoomEffects.Heat, DamageHundredths = BurnHundredths, AmongColours = true, PresentWhen = PresentWhen });
        foreach (Pulse pulse in Pulses)
        {
            yield return Part(pulse.Name, LaidPlace.Beside, () => new ColourEffect
            {
                StepsFile = pulse.StepsFile,
                EffectName = pulse.EffectName,
                OnThings = pulse == Phase ? PhaseOnThings : pulse == Green ? GreenOnThings : pulse == Purple ? PurpleOnThings : [],
                PresentWhen = PresentWhen,
            });
        }

        yield return Part("HeatGlow", LaidPlace.AfterSurroundings, () => new HeatGlow
        {
            GlowsWith = [.. Pulses.Select(pulse => new NodePath("../" + RoomLaying.Numbered(pulse.Name, this)))],
            PresentWhen = PresentWhen,
        });
    }

    /// <summary>One of its parts, named for what it is and numbered as the heat is.</summary>
    /// <param name="name">The name of the part of a room's first heat.</param>
    /// <param name="place">Where it comes among the room's things.</param>
    /// <param name="make">Makes it.</param>
    private LaidThing Part(string name, LaidPlace place, Func<Node> make) => new(RoomLaying.Numbered(name, this), place, make);
}
