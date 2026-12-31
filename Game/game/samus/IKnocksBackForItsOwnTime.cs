namespace Game;

/// <summary>
/// What knocks Samus back for a time of its own with its hits (a hit whose <see cref="Engine.Shared.Hit.Source"/> it is),
/// and not for her own knockback's (<see cref="Engine.Values.PlayerValues.KnockbackUpdates"/>): what the cartridge has strike
/// her by a boss's own code, as Ridley's tail. A mod that lengthens her knockback leaves its time as it is, as Super Metroid
/// Redux lengthens only the cartridge's ordinary touch and shots' ($A0:A57B, $A0:9929).
/// </summary>
public interface IKnocksBackForItsOwnTime
{
    /// <summary>How many updates its hit knocks her back for.</summary>
    int KnockbackUpdates { get; }
}
