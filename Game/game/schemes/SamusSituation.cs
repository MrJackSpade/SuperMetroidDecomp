using Engine.Input;
using Engine.Shared;

namespace Game.Schemes;

/// <summary>
/// What Samus's control schemes are given of her (#5254), beside what the engine gives of any player
/// (<see cref="SchemeSituation"/>): what the rules of her controls are settled by. What she is armed with is not hers, and is the
/// schemes' own (<see cref="Armament"/>).
/// </summary>
public sealed record SamusSituation : SchemeSituation
{
    /// <summary>Whether she is boosting, running at her full speed.</summary>
    public bool Boosting { get; init; }

    /// <summary>Whether she may crawl here, which she needs to roll up.</summary>
    public bool MayCrawl { get; init; }

    /// <summary>How her arm is held in a jump or a fall: at rest, out, or forward.</summary>
    public Engine.Actors.AirArm Arm { get; init; }

    /// <summary>Whether she spins toward a wall within reach of a jump off it.</summary>
    public bool SpinsTowardWall { get; init; }

    /// <summary>The way she was launched away from a wall by a jump off it the scheme asked for, on the update before; none otherwise.</summary>
    public Facing? LaunchedAway { get; init; }

    /// <summary>Whether the way ahead and the way behind her held together are read as one way, as the cartridge has it.</summary>
    public bool BothWaysReadAsOne { get; init; }

    /// <summary>Whether her grapple's line is out.</summary>
    public bool LineIsOut { get; init; }

    /// <summary>Whether her X-ray scope's beam is open.</summary>
    public bool ScopeIsOpen { get; init; }

    /// <summary>Whether her beam is charged as far as its special attack asks for.</summary>
    public bool ChargedForSpecialAttack { get; init; }

    /// <summary>Whether the beams she carries have a special attack: one of the four, and one alone.</summary>
    public bool HasSpecialAttack { get; init; }

    /// <summary>Whether her beam is charged as far as a spread of bombs asks for.</summary>
    public bool ChargedForSpread { get; init; }

    /// <summary>Whether she can throw a spread of bombs: she can lay bombs, and has none out.</summary>
    public bool CanThrowSpread { get; init; }

    /// <summary>Whether her charge was forgotten since the last update was settled.</summary>
    public bool ChargeWasForgotten { get; init; }

    /// <summary>Whether her weapons took the shot of the last update, held or let go: not while something else has her hands.</summary>
    public bool TookShot { get; init; }

    /// <summary>The input of the update before, a shot pressed in which some things take on this one: as it was settled where she was played on that update, and as it was asked where she was not, as through a door.</summary>
    public GameInput InputBefore { get; init; } = GameInput.None;

    /// <summary>Whether her last change of pose handed a shot to this update's firing.</summary>
    public bool ShotIsHanded { get; init; }

    /// <summary>Whether play is held to the cartridge's, which sets aside everything the cartridge does not do.</summary>
    public bool HeldToCartridge { get; init; }

    /// <summary>
    /// The items of her hand she has collected, by name: one counted that she has room for, whatever she has left of it, and one not counted
    /// that is on. Redux's next item goes round these ($90:C52D).
    /// </summary>
    public IReadOnlySet<string> Owns { get; init; } = new HashSet<string>();

    /// <summary>The items of her hand she could take in hand now, by name: one counted that she has some of, and one not counted that is on.</summary>
    public IReadOnlySet<string> MayTake { get; init; } = new HashSet<string>();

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
