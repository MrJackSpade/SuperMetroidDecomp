using Engine.Input;

namespace Game.Menus;

/// <summary>
/// The binding of a button on a Mapping page of the options (<see cref="OptionsMenuMode"/>): which row's input waits for the
/// next button pressed, and what the button last given gives, which the menu takes none of until it is let go. The menu
/// says which presses stop the waiting and gives the button; this keeps how the binding stands.
/// </summary>
internal sealed class ButtonBinding
{
    /// <summary>
    /// What the button a Mapping row was last given gives, while it is held yet from being given: the press was the row's,
    /// and gives the menu none of it until it is let go (#5048).
    /// </summary>
    private GameAction[] _givenAsBound = [];

    /// <summary>The input of the Mapping row confirmed, whose button is the next pressed; null while no row waits for one.</summary>
    internal string? Input { get; private set; }

    /// <summary>Whether a row waits for its button, when every press is the binding's.</summary>
    internal bool Waits => Input is not null;

    /// <summary><paramref name="input"/> less what the button last given still gives, held yet from being given; what of it has been let go is given again from here.</summary>
    /// <param name="input">The update's input, as the menu was given it.</param>
    internal GameInput WithoutGiven(GameInput input)
    {
        _givenAsBound = [.. _givenAsBound.Where(input.IsHeld)];
        return _givenAsBound.Aggregate(input, (left, given) => left.Without(given));
    }

    /// <summary>The row of <paramref name="input"/> was confirmed, and waits for its button.</summary>
    /// <param name="input">The row's input, by its name.</param>
    internal void Begin(string? input) => Input = input;

    /// <summary>The row stops waiting, and is given no button.</summary>
    internal void Stop() => Input = null;

    /// <summary>The row waiting was given its button, which gives the menu none of <paramref name="given"/> until it is let go.</summary>
    /// <param name="given">The inputs the button pressed gives, by their names.</param>
    internal void Gave(IEnumerable<string> given)
    {
        Input = null;
        _givenAsBound = [.. given.Select(each => new GameAction(each))];
    }
}
