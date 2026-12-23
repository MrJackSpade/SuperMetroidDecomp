using Engine.Content;
using Engine.World;
using Engine.World.Effects;
using Godot;

namespace Game.Rooms;

/// <summary>
/// A liquid of this game's rooms with what goes with it: each an option of it, which it lays in the room (<see cref="Lays"/>)
/// under its own condition. A room with several liquids, of which one is there at a time, asks each for its own. One that needs a
/// condition of its own is placed by the room itself.
/// </summary>
/// <remarks>What it lays has the number its own name ends in, by which the look of water finds its liquid: "WaterLook2" of "Liquid2".</remarks>
[Tool]
public partial class RoomLiquid : Liquid, ILaysThings
{
    /// <summary>How a room shakes as its lava or acid moves (<see cref="RisingLiquidQuake"/>).</summary>
    public enum Quake
    {
        /// <summary>It does not.</summary>
        None,

        /// <summary>It shakes, and rumbles.</summary>
        Rumbling,

        /// <summary>It shakes, and is not heard.</summary>
        Silent,
    }

    /// <summary>The sounds lava bubbles with, by name.</summary>
    private static readonly string[] BubblingSounds = ["enemy_lava_bubbling_burst", "enemy_lava_bubbling_falling", "enemy_lava_bubbling_rising"];

    /// <summary>The rumble of a quake, by name.</summary>
    private const string QuakeSound = "enemy_lavaquake";

    /// <summary>Whether it is drawn as water in depth (<see cref="RealWater"/>), where the display shows that.</summary>
    [Export]
    public bool WaterLook { get; set; }

    /// <summary>Whether it is drawn as lava or acid that boils (<see cref="BoilingLiquid"/>), where the display shows that.</summary>
    [Export]
    public bool BoilingLook { get; set; }

    /// <summary>Whether what lies behind the room waves under it (<see cref="BackdropWaveEffect"/>).</summary>
    [Export]
    public bool WavesBackdrop { get; set; }

    /// <summary>Whether the room shakes as it moves, and whether that is heard.</summary>
    [Export]
    public Quake Quakes { get; set; }

    /// <summary>Whether it is heard to bubble, as lava is (<see cref="LavaBubbling"/>).</summary>
    [Export]
    public bool Bubbles { get; set; }

    /// <summary>What it is asked for: its look and the waves beside it, and after the room's surroundings the quake and the bubbling.</summary>
    /// <param name="content">Not needed: none of them has a definition.</param>
    public IEnumerable<LaidThing> Lays(ContentLibrary content)
    {
        if (WaterLook)
            yield return Part("WaterLook", LaidPlace.Beside, () => new RealWater { PresentWhen = PresentWhen });
        if (BoilingLook)
            yield return Part("BoilingLook", LaidPlace.Beside, () => new BoilingLiquid { Liquid = new NodePath($"../{Name}"), PresentWhen = PresentWhen });
        if (WavesBackdrop)
        {
            yield return Part("BackdropWave", LaidPlace.Beside,
                () => new BackdropWaveEffect { WaveFile = "effects/backdrop_wave_water.json", EffectName = "backdrop_wave", PresentWhen = PresentWhen });
        }

        if (Quakes != Quake.None)
        {
            yield return Part("LiquidQuake", LaidPlace.AfterSurroundings,
                () => new RisingLiquidQuake { Sound = QuakeSound, Silent = Quakes == Quake.Silent, StartsWhen = Always(), PresentWhen = PresentWhen });
        }

        if (Bubbles)
        {
            yield return Part("LavaBubbling", LaidPlace.AfterSurroundings,
                () => new LavaBubbling { Sounds = [.. BubblingSounds], StartsWhen = Always(), PresentWhen = PresentWhen });
        }
    }

    /// <summary>A condition that always holds, by which a sequence starts as its room is set up.</summary>
    private static Condition Always() => new() { Kind = ConditionKind.All };

    /// <summary>One of its parts, named for what it is and numbered as it is itself.</summary>
    /// <param name="name">The name of the part of a room's first liquid.</param>
    /// <param name="place">Where it comes among the room's things.</param>
    /// <param name="make">Makes it.</param>
    private LaidThing Part(string name, LaidPlace place, Func<Node> make) => new(RoomLaying.Numbered(name, this), place, make);
}
