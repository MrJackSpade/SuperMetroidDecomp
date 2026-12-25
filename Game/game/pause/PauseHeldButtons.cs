using Engine.Core;

namespace Game;

/// <summary>
/// Which of the buttons held on the pause screen count as repeating (<see cref="HeldButtons"/>). What was held when the last pause was left is still what it remembers when the next is
/// brought up, as on the cartridge.
/// </summary>
public sealed class PauseHeldButtons : HeldButtons;
