using Engine.Looks;
using Engine.Mods;

namespace Game;

/// <summary>
/// What the HUD shows, as a look of the HUD sees it (#5311), as the HUD was last brought up to date. Its places are in the HUD's
/// own pixels, which are the display's, with nought at the corner of the standard screen.
/// </summary>
/// <param name="View">All of the display.</param>
/// <param name="Parts">What the HUD always shows, each part's place: the energy, what is carried, and the map, in that order.</param>
/// <param name="Top">The place at the top of the display for what the HUD shows now and then, as a countdown.</param>
/// <param name="Countdown">An escape's countdown; nil while none shows.</param>
/// <param name="Selected">The icon of the item selected; nil while none is, or while the weapon readout shows it instead.</param>
/// <param name="Carried">What the player carries of the things the HUD has an icon for, each by its name, as
/// <c>big_rockets</c>, in the order of the icons, whether or not the weapon readout shows them instead; none while they
/// carry none.</param>
/// <param name="Works">The work the room's stations are at, as a save or a recharge; none while none is at any.</param>
/// <param name="LowEnergy">Whether the energy is low enough for the game to warn of it.</param>
/// <param name="Update">The update of play the HUD shows.</param>
/// <param name="HurtAt">The update of play on which something last hit the player; what the room takes, by its heat or its liquid, is no hit.</param>
/// <param name="Pausing">Whether the game is about to be paused.</param>
/// <param name="Death">The player's death, while it is played, as far as it has come now; nil while they live.</param>
/// <param name="Pause">The pause coming on, shown or going, as it is now; nil while play is not paused.</param>
/// <param name="Stations">The stations of the room, at work or not, in the order they stand in its file; none in a room with none.</param>
/// <param name="Raining">Whether rain falls on the room now, by the conditions of the room's own rain, whichever look draws it.</param>
/// <param name="Energy">The player's energy as the HUD draws it.</param>
/// <param name="Map">The map of the area the player is in; nil in a room on no map.</param>
/// <param name="Moved">How far the HUD lies from its place as it moves with the player, for the look to draw it there; the HUD's picture and the places told are at rest.</param>
/// <param name="Name">The name of the area, the station or the boss the player has come to, as it shows now, for the look to draw; nil while none is due, or something else has its place.</param>
[ModRecord("hud")]
public sealed record HudFacts(LookRect View, IReadOnlyList<HudPart> Parts, HudTop Top, HudCountdown? Countdown, HudItem? Selected, IReadOnlyList<string> Carried, IReadOnlyList<HudWork> Works,
    bool LowEnergy, double Update, double HurtAt, bool Pausing, HudDeath? Death, HudPause? Pause,
    IReadOnlyList<HudStation> Stations, bool Raining, HudEnergy Energy, SeenMap? Map, HudMoved Moved, HudNaming? Name);
