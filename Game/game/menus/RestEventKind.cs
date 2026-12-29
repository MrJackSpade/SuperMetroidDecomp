namespace Game.Menus;

/// <summary>What happens of itself at rest (<see cref="TitleEntrance.RestEventAt"/>).</summary>
public enum RestEventKind
{
    /// <summary>The larva heaves hard, and the lights sag.</summary>
    Heave,

    /// <summary>The left screen glitches.</summary>
    LeftScreen,

    /// <summary>The right screen glitches.</summary>
    RightScreen,
}
