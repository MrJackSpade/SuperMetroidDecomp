namespace Rebirth.Values.Game;

/// <summary>What the data file of a mouth creature gives it. All of it is made up for this game: the cartridge has only its pictures.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MouthCreatureValues : EnemyValues
{
    /// <summary>How many updates it waits before each drift.</summary>
    public int WaitUpdates { get; set; } = 16;

    /// <summary>How many updates pass between one gain of speed and the next.</summary>
    public int AccelerationInterval { get; set; } = 5;

    /// <summary>How much its gain of speed itself grows each time, as a number of pixels.</summary>
    public double AccelerationStep { get; set; } = 0.0859375;

    /// <summary>The speed at which it stops gathering more, as a number of pixels, of which it goes nearly half.</summary>
    public double MaximumSpeed { get; set; } = 3.99609375;

    /// <summary>How far off its line Samus must be, in 256ths of a turn, for it to stop and aim again.</summary>
    public int OffTargetTurn { get; set; } = 48;

    /// <summary>How near Samus must be, in pixels across and in pixels down, for its mouth to be part open.</summary>
    public int PartOpenWithin { get; set; } = 96;

    /// <summary>How near Samus must be, in pixels across and in pixels down, for its mouth to be wide open, which is when it bites.</summary>
    public int WideOpenWithin { get; set; } = 48;

    /// <summary>The speed it draws back with once it has bitten her, as a number of pixels, of which it goes nearly half.</summary>
    public double DrawBackSpeed { get; set; } = 3;

    /// <summary>How many updates it draws back for once it has bitten her.</summary>
    public int DrawBackUpdates { get; set; } = 24;
}
