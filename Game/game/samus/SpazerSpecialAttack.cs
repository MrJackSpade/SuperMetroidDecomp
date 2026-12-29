using Engine.Actors;
using Engine.Actors.Components;
using Engine.Mods;
using Engine.Shared;
using Engine.World;

namespace Game;

/// <summary>
/// A light of the spazer beam's special attack: the four wheel half-way round her, meet overhead, wheel out and rain
/// down; one that comes near the view's top falls at once.
/// </summary>
[ModOverridable]
public partial class SpazerSpecialAttack : SpecialAttack
{
    /// <summary>The other light that wheels the same way, which goes with this one.</summary>
    private SpazerSpecialAttack? _partner;

    /// <summary>How far it has got: wheeling round her, in toward the point overhead, out from it, or falling, each a state of its own.</summary>
    private readonly StateMachine<SpazerSpecialAttack> _stage;

    /// <summary>Makes it, wheeling round her.</summary>
    public SpazerSpecialAttack()
    {
        _stage = new StateMachine<SpazerSpecialAttack>(this, new WheelingRound());
    }

    /// <inheritdoc/>
    protected override string BeamShots => Data.Abilities.SpazerShots;

    /// <summary>A light of the trailing pair, and a leading one that has begun to fall, carry the spazer uncharged.</summary>
    protected override bool TurnsCharged => Part < 2 && _stage.Current is not Falling;

    /// <inheritdoc/>
    protected override void BeginOwn(bool facingRight, IReadOnlyList<SpecialAttack> lights, SamusValues values)
    {
        _stage.ChangeTo(new WheelingRound());
        _partner = (SpazerSpecialAttack)lights[Part ^ 2];
        // Two wheel one way and two the other.
        (Angle, Radius, Turn) = (0, 40, Part % 2 == 0 ? 4 : -4);
        Direction = "down";
    }

    /// <summary>
    /// Plays one update of a spazer light: it wheels half-way round her, meets the others overhead, wheels out and
    /// falls; one that comes near the view's top falls at once.
    /// </summary>
    /// <param name="room">The room, by whose view it falls and is gone.</param>
    /// <param name="samus">Samus, whom it stays about until it falls.</param>
    protected override void StepLight(Room room, Player samus) => _stage.Step();

    /// <summary>They wheel half-way round her, then leap out wide above her.</summary>
    private sealed class WheelingRound : State<SpazerSpecialAttack>
    {
        /// <inheritdoc/>
        public override State<SpazerSpecialAttack> Step(SpazerSpecialAttack light)
        {
            light.Place((Player)light.Launcher!, 0);
            light.Angle += light.Turn;
            if (Turns.Wrap(light.Angle) != 128)
                return this;
            (light.Radius, light.Turn, light.Direction) = (160, light.Turn / 2, "up");
            return new WheelingIn();
        }
    }

    /// <summary>They wheel in toward a point overhead and meet there.</summary>
    private sealed class WheelingIn : State<SpazerSpecialAttack>
    {
        /// <inheritdoc/>
        public override State<SpazerSpecialAttack> Step(SpazerSpecialAttack light)
        {
            var samus = (Player)light.Launcher!;
            Room room = samus.Room;
            light.Place(samus, 114);
            if (light.Position.Y.Whole - room.Camera.Top < 16)
            {
                light.BeginFall();
                return light._stage.Current;
            }

            light.Angle += light.Turn;
            light.Radius -= 5;
            if (light.Radius > 0)
                return this;
            (light.Radius, light.Turn, light.Angle) = (0, -light.Turn, light.Angle + 128);
            if (light.Part == 0)
                light.Sound(room, light.EndSound);
            return new WheelingOut();
        }
    }

    /// <summary>They wheel out again, and fall.</summary>
    private sealed class WheelingOut : State<SpazerSpecialAttack>
    {
        /// <inheritdoc/>
        public override State<SpazerSpecialAttack> Step(SpazerSpecialAttack light)
        {
            var samus = (Player)light.Launcher!;
            light.Place(samus, 114);
            if (light.Position.Y.Whole - samus.Room.Camera.Top < 16)
            {
                light.BeginFall();
                return light._stage.Current;
            }

            light.Angle += light.Turn;
            light.Radius += 5;
            if (light.Radius >= 96)
                light.BeginFall();
            return light._stage.Current;
        }
    }

    /// <summary>It falls, and is gone once that has taken it far enough below the view's top.</summary>
    private sealed class Falling : State<SpazerSpecialAttack>
    {
        /// <inheritdoc/>
        public override State<SpazerSpecialAttack> Step(SpazerSpecialAttack light)
        {
            Room room = ((Player)light.Launcher!).Room;
            light.Position += PixelOffset.FromWhole(0, 8);
            if (light.Position.Y.Whole - room.Camera.Top >= 248)
                light.Leave(room);
            return this;
        }
    }

    /// <summary>
    /// A spazer light spent before it falls takes its partner with it; and with its partner already gone it empties
    /// the partner's place among her shots all the same, whatever shot of hers has taken that place since.
    /// </summary>
    /// <param name="room">The room it was spent in, which its partner leaves too.</param>
    protected override void OnEnded(Room room)
    {
        if (_partner is not { } partner || _stage.Current is Falling)
            return;
        // The partner goes there and then, on this light's own step: one that comes before it among her shots has
        // had its step on this update, and held her weapons by it; one that comes after has not, and has none.
        if (!partner.HasEnded)
            partner.Leave(room);
        else
            ((Samus)room.Player).ClearShotPlace(Part ^ 2);
    }

    /// <summary>Has it fall from where it is, the leading pair stepping right and the trailing pair left, as the shot it falls as.</summary>
    protected virtual void BeginFall()
    {
        Position += PixelOffset.FromWhole(Part < 2 ? 16 : -16, 0);
        _stage.ChangeTo(new Falling());
        Direction = "down";
        if (FallsAs is { } echo)
            BecomeShotOf(echo);
        else
            RestartTrail();
    }
}
