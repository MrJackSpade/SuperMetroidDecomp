using Engine.Input;

namespace Game.Data;

/// <summary>
/// Which of what is told or asked is a shot (#5684): any of the game's firing intents (<see cref="Actions.Firing"/>), and the
/// intent of any item that can be armed but the X-ray scope, which is looked through, a mod's items among them (#5690). The use of
/// what is armed is none here, as it takes what is armed to say so (<see cref="Schemes.Armament.HoldsShot"/>).
/// </summary>
/// <param name="items">What can be armed, by name, each with the intent that uses it.</param>
public readonly struct Shots(IReadOnlyDictionary<string, HandItemData> items)
{
    /// <summary>What can be armed.</summary>
    private readonly IReadOnlyDictionary<string, HandItemData> _items = items;

    /// <summary>Whether <paramref name="action"/> fires a shot.</summary>
    /// <param name="action">An intent.</param>
    public bool Has(GameAction action)
    {
        if (Actions.Firing.Contains(action))
            return true;
        foreach ((string item, HandItemData data) in _items)
        {
            if (data.UsedBy == action.Name && !Equipment.IsLookedThrough(item))
                return true;
        }

        return false;
    }

    /// <summary>Whether <paramref name="input"/> holds a shot. A spread of bombs being thrown is one, as the shot is held for it.</summary>
    /// <param name="input">What is asked for, or told.</param>
    public bool AreHeld(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return input.Held.Any(Has) || input.WasPressed(Actions.BombSpread);
    }

    /// <summary>Whether a shot is pressed in <paramref name="input"/>, a kept or a handed one among them.</summary>
    /// <param name="input">What is asked for, or told.</param>
    public bool ArePressed(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        foreach (GameAction action in input.Pressed)
        {
            // A spread is thrown by a shot held on, and is no press.
            if (action != Actions.BombSpread && Has(action))
                return true;
        }

        return false;
    }

    /// <summary>Whether a shot is pressed afresh in <paramref name="input"/>.</summary>
    /// <param name="input">What Samus is told.</param>
    public bool ArePressedAfresh(GameInput input) => ArePressed(input) && !input.WasPressed(Commands.ShotKept) && !input.WasPressed(Commands.ShotHanded);
}
