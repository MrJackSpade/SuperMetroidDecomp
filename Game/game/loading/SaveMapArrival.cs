using Engine.Core;
using Engine.Input;
using Game.Menus;

namespace Game.Loading;

/// <summary>
/// The arrival of a game taken up from its map in the style of the HUD (<see cref="VisorSaveMap"/>): it waits in no black, as the
/// map stays up, and the map closes onto the HUD's own as the screen comes up behind it.
/// </summary>
public partial class SaveMapArrival : Arrival
{
    /// <summary>The map the game was taken up from.</summary>
    private readonly VisorSaveMap _map;

    /// <summary>An arrival at <paramref name="playing"/>, where Samus appears, as wherever a saved game is taken up from its map.</summary>
    /// <param name="playing">The play arrived at.</param>
    /// <param name="map">The map, which the load has let go of by the time this is given control.</param>
    public SaveMapArrival(PlayingMode playing, VisorSaveMap map) : base(playing, waits: 0, samusAppears: true) => _map = map;

    /// <inheritdoc/>
    protected override void Enter()
    {
        base.Enter();
        _map.GoTo(this);
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        GameMode next = base.Step(input);
        _map.CloseOnto(Playing);
        return next;
    }
}
