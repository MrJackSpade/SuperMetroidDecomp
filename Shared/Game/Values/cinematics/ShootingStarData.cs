namespace Rebirth.Values.Game;

/// <summary>One of the shooting stars Samus waits among, once the credits are over.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ShootingStarData
{
    /// <summary>How much speed it gains across every update, in 256ths of a pixel.</summary>
    public int Across { get; set; }

    /// <summary>How much speed it gains down every update, in 256ths of a pixel.</summary>
    public int Down { get; set; }

    /// <summary>How long each of its looks lasts as it brightens; zero for one that stays faint.</summary>
    public int Period { get; set; }

    /// <summary>How long it waits before it first sets out.</summary>
    public int Delay { get; set; }
}
