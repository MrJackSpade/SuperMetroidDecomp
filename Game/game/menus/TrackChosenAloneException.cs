namespace Game.Menus;

/// <summary>
/// The file the player chose to install as a mod is one track of a music pack, and the system gave the game that file
/// alone, not the rest of its folder, so the pack cannot be made of it (<see cref="ModFileImport"/>): the pack's zip is to
/// be chosen. The player is told so in words of its own (<see cref="ModRules.FailureWords"/>).
/// </summary>
/// <param name="message">What happened, for the log.</param>
internal sealed class TrackChosenAloneException(string message) : Exception(message);
