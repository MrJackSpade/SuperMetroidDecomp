using Engine.Input;
using Rebirth.Shared;

namespace Game.Schemes;

/// <summary>
/// What Samus's control schemes are given of her (#5254), beside what the engine gives of any player
/// (<see cref="SchemeSituation"/>): what the rules of her controls are settled by.
/// </summary>
public sealed record SamusSituation : SchemeSituation
{
    /// <summary>Whether she is boosting, running at her full speed.</summary>
    public bool Boosting { get; init; }

    /// <summary>Whether she may crawl here, which she needs to roll up.</summary>
    public bool MayCrawl { get; init; }

    /// <summary>The item in her hand; empty for none.</summary>
    public string InHand { get; init; } = "";

    /// <summary>Whether the game's rules have a quick morph roll her up in the state she is in, as Redux's ITEM CANCEL with down does (#5255).</summary>
    public bool QuickMorphs { get; init; }

    /// <summary>Whether she spins toward a wall within reach of a jump off it.</summary>
    public bool SpinsTowardWall { get; init; }

    /// <summary>The way she was launched away from a wall by a jump off it the scheme asked for, on the update before; none otherwise.</summary>
    public Facing? LaunchedAway { get; init; }

    /// <summary>Whether play is held to the cartridge's, which sets aside everything the cartridge does not do.</summary>
    public bool HeldToCartridge { get; init; }

    /// <summary>
    /// <paramref name="situation"/> as hers: itself where the game gave it of her, and otherwise what it says of any player,
    /// with nothing said of what is hers alone, as before play or with no one in it (<see cref="SchemeSituation.None"/>).
    /// </summary>
    public static SamusSituation Of(SchemeSituation situation)
    {
        ArgumentNullException.ThrowIfNull(situation);
        return situation as SamusSituation ?? new SamusSituation
        {
            State = situation.State, Form = situation.Form, Aim = situation.Aim, Facing = situation.Facing,
            OnGround = situation.OnGround, InAnothersHands = situation.InAnothersHands,
        };
    }
}
