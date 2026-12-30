using Engine.Core;
using Engine.Input;
using Game.Menus;

namespace Game.Loading;

/// <summary>
/// What follows a game's load (<see cref="GameLoad"/>), laid over the play it made. The screen is held black for the
/// load's waits, on which nothing plays: no random number is drawn and neither the music nor the sounds get a turn.
/// Then play goes on beneath it while the screen comes up from black, a level every other update, and when it is
/// full play is its own. The HUD comes with play's first update: it is drawn over the screen's darkness, and would show over the black.
/// </summary>
public partial class Arrival : ArrivalMode, Engine.Core.ITakes<Compatibility.KeptExploredMaps>
{
    /// <summary>The session's explored maps the cartridge keeps, handed as this is made.</summary>
    private Compatibility.KeptExploredMaps _keptMaps = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.KeptExploredMaps>.Take(Compatibility.KeptExploredMaps service) => _keptMaps = service;

    /// <summary>
    /// How many updates the black is held after a load: sixty for the music, and seven more, or sixteen more for
    /// the landing on Zebes after Ceres.
    /// </summary>
    public const int OrdinaryWaits = 67, LandingWaits = 76;

    /// <summary>How many levels the screen comes up in, and how many updates each takes: the first of them waits, the second steps.</summary>
    private const int Levels = 15, UpdatesALevel = 2;

    /// <summary>Whether Samus appears as the arrival begins, as she does loaded from a save.</summary>
    private readonly bool _samusAppears;

    /// <summary>Whether the screen is held black first, with the HUD hidden until play's first update.</summary>
    private bool _hidesHud;

    /// <summary>An arrival at <paramref name="playing"/>.</summary>
    /// <param name="playing">The play arrived at.</param>
    /// <param name="waits">The updates the screen is black before play.</param>
    /// <param name="savesAt">Where the game is saved as the arrival begins; null for no save.</param>
    /// <param name="samusAppears">Whether Samus appears as it begins.</param>
    public Arrival(PlayingMode playing, int waits, (string Room, string EntryPoint)? savesAt = null, bool samusAppears = false)
        : base(playing, waits, Levels, UpdatesALevel, savesAt) =>
        (_samusAppears, _hidesHud) = (samusAppears, waits > 0);

    /// <summary>
    /// Saving stores the live explored map the cartridge keeps as the area's, with whatever the game before left in
    /// it and the cell Samus starts in, which the cartridge marks as it sets her up.
    /// </summary>
    protected override void BeforeSaving()
    {
        Compatibility.KeptExploredMaps maps = _keptMaps;
        maps.MarkWhereSamusIs(Session);
        maps.Store(Playing.Room.Place.Area);
    }

    /// <summary>
    /// The HUD, which the room's setup has shown once, is hidden for as long as the screen is black. Samus's appearance begins
    /// before play's first update, which is its first: the black's waits are none of it.
    /// </summary>
    protected override void OnBegun()
    {
        if (_hidesHud)
            Playing.Hud?.Visible = false;
        if (_samusAppears)
            ((IShownByScenes)Session.Player).Appear();
    }

    /// <inheritdoc/>
    /// <remarks>The music's turns begin with play's own, so its first update is the one the HUD comes with.</remarks>
    public override GameMode Step(GameInput input)
    {
        if (_hidesHud && GivesMusicItsTurn)
        {
            _hidesHud = false;
            Playing.Hud?.Visible = true;
        }

        return base.Step(input);
    }
}
