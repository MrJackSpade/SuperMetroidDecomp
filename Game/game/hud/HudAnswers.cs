using Engine.Ui;
using Engine.Actors;
using Engine.Core;
using Engine.World;
using Godot;

namespace Game;

/// <summary>
/// What of the HUD answers play in every style but CLASSIC, made as the style is chosen and let go of as another is: her energy rolls to
/// a new value (<see cref="EnergyRoll"/>), and each new second of an escape's countdown flashes it bright; and the area, station or boss
/// she comes to is named (<see cref="HudNames"/>). How far the HUD's parts move with her, each by its depth (<see cref="HudMotion"/>), is
/// worked out for a mod's style alone. With REDUCED MOTION her energy shows at once, a name whole at once, and nothing moves. The HUD
/// draws by it in FLOATING, its parts still; in a mod's style it draws her energy by it, and tells the look of it all
/// (<see cref="Engine.Looks.HudFacts"/>), which draws the rest.
/// </summary>
/// <remarks>
/// It reads play and changes nothing of it: it counts updates of its own, one for each the HUD is shown for, and what moves by play
/// holds still while play is held.
/// </remarks>
internal sealed class HudAnswers(HudNames names)
{
    /// <summary>How far her energy, nearest her eye, and the map, furthest from it, move as the HUD does: half as far again, and half as far.</summary>
    private const double EnergyNear = 1.5, MapNear = 0.5;

    /// <summary>How many times as bright as it is a new second shows the countdown, and for how many updates.</summary>
    private const float Click = 1.6f;
    private const int ClickUpdates = 2;

    private readonly HudMotion _motion = new();
    private EnergyRoll _roll = new();
    private Vector2I _moved;
    private long _updates, _steppedOn = -1, _playedOn = -1, _hurtAt = long.MinValue / 2;
    private int? _second;
    private int _clickLeft;

    /// <summary>Her energy as it is shown: what she has, or where a roll to it has got to, between two whole values.</summary>
    public double Energy { get; private set; }

    /// <summary>Whether her energy has yet to roll to what she has.</summary>
    public bool Rolls { get; private set; }

    /// <summary>How far each part of the HUD lies from its place in a mod's style: her energy; what is carried, the weapon readout and the countdown; and the map.</summary>
    public (Vector2I Energy, Vector2I Middle, Vector2I Map) Moved => (HudMotion.At(_moved, EnergyNear), _moved, HudMotion.At(_moved, MapNear));

    /// <summary>The names of the areas, the stations and the bosses she comes to.</summary>
    public HudNames Names { get; } = names;

    /// <summary>How many times as bright as it is the countdown shows.</summary>
    public float CountdownBright => _clickLeft > 0 ? Click : 1;

    /// <summary>
    /// The HUD is shown as play stands in <paramref name="room"/>: takes a step for each update, however often it is shown in it. A name
    /// waits while none <paramref name="mayName"/> show, for what else is at the top or for a pause.
    /// </summary>
    public void Step(GameSession session, Room room, bool mayName)
    {
        Player samus = room.Player;
        bool moves = VisorOptics.Moves(session.Configuration);
        if (session.UpdateNumber != _steppedOn)
        {
            _steppedOn = session.UpdateNumber;
            _updates++;
            int energy = samus.Inventory.Amount(Inventory.Energy);
            if (!moves)
                _roll = new EnergyRoll();
            Energy = _roll.Step(energy, _updates);
            Rolls = Energy != energy;
        }

        // While she dies the HUD goes black where it stands.
        bool still = !moves || Hud.IsHerDeath(session);
        if (still)
            _moved = Vector2I.Zero;
        // As every look does, the rest moves only on an update of play that does not hold what is about her still.
        if (session.UpdateNumber == _playedOn || !room.WasPlayedOn(session.UpdateNumber) || room.HoldsStill(Stopped.Surroundings))
            return;
        _playedOn = session.UpdateNumber;

        // A hit shakes it, once; energy lost any other way does not.
        bool hit = samus.HurtAt != _hurtAt && session.Clock.Updates - samus.HurtAt <= 1;
        _hurtAt = samus.HurtAt;
        Vector2I moved = _motion.Step(new Vector2I(samus.Position.X.Whole, samus.Position.Y.Whole), samus.IsOnGround, hit);
        if (!still)
            _moved = moved;

        Escape escape = session.Service<Escape>();
        int? second = escape.IsShown ? escape.Seconds : null;
        _clickLeft = second is not null && _second is not null && second != _second ? ClickUpdates : Math.Max(0, _clickLeft - 1);
        _second = second;
        if (mayName)
            Names.Step(session, room);
    }
}
