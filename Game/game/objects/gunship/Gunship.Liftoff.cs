using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Game.Data;
using Godot;

namespace Game.Objects;

/// <content>
/// The stages of its leaving the planet: its engines catching, its dust, and its rise.
/// </content>
public partial class Gunship
{
    /// <summary>How many updates it has shaken for as its engines catch.</summary>
    private int _rumble;

    /// <summary>How fast it rises as it leaves, in pixels an update, once it gathers speed.</summary>
    private Pixels _escapeSpeed;

    /// <summary>The effects of the dust its engines raise to its right, one for each place of <see cref="GunshipValues.DustAcross"/>.</summary>
    private readonly List<string> _dustEffects = [];

    /// <summary>A moment before its engines catch.</summary>
    private sealed class WaitForEngines : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (--ship._timer <= 0)
            {
                ship._rumble = 0;
                ship._phase.ChangeTo(new FireUpEngines());
            }
            return ship._phase.Current;
        }
    }

    /// <summary>Shaking on the ground as they catch, raising dust.</summary>
    private sealed class FireUpEngines : State<Gunship>
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            // It shakes on the ground, harder as its engines catch, and raises dust.
            int shake = (ship._rumble >= 64 ? 2 : 1) * (ship._rumble % 2 == 1 ? 1 : -1);
            samus.BeMovedBy(PixelOffset.FromWhole(0, shake));
            ship.PlaceAbout(samus);
            if (++ship._rumble == 64)
            {
                // Each cloud is one of the enemies' shots on the cartridge: it holds one of the room's places while
                // it plays, and is not made with none free. Those to the right come first.
                ship.RaiseDust(samus, toLeft: false);
                ship.RaiseDust(samus, toLeft: true);
            }

            if (ship._rumble >= 128)
                ship._phase.ChangeTo(new SteadyLiftoff());
            return ship._phase.Current;
        }
    }

    /// <summary>Rising at one speed.</summary>
    private sealed class SteadyLiftoff : State<Gunship>
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            samus.BeMovedBy(PixelOffset.FromWhole(0, -2));
            ship.PlaceAbout(samus);
            if (ship.Position.Y.Whole < ship._restY - 223)
            {
                ship._escapeSpeed = Pixels.FromWhole(2);
                ship._phase.ChangeTo(new AcceleratingLiftoff());
            }
            return ship._phase.Current;
        }
    }

    /// <summary>Rising faster and faster.</summary>
    private sealed class AcceleratingLiftoff : State<Gunship>
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            ship.Accelerate(samus);
            if (ship.Position.Y.Whole >= ship._restY - 863)
                return ship._phase.Current;
            ship._phase.ChangeTo(new Away());
            ship.Tell(ship.ToldWhenAway, "start");
            return ship._phase.Current;
        }
    }

    /// <summary>Gone from the planet, what follows it told to start; it still rises.</summary>
    private sealed class Away : State<Gunship>
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            ship.Accelerate(samus);
            return ship._phase.Current;
        }
    }

    /// <summary>
    /// Raises the clouds of dust of one side of the ship, from the nearest out. They are drawn to its right: to its left
    /// each is the one of its right mirrored.
    /// </summary>
    /// <param name="samus">Samus, aboard, whom the clouds rise about.</param>
    /// <param name="toLeft">Whether they rise to the ship's left.</param>
    protected virtual void RaiseDust(Player samus, bool toLeft)
    {
        for (int cloud = 0; cloud < Values.DustAcross.Length; cloud++)
        {
            int across = toLeft ? -Values.DustAcross[cloud] : Values.DustAcross[cloud];
            if (Compatibility.EnemyEffects.LeaveWhereverSeen(Room, _dustEffects[cloud], samus.Position + PixelOffset.FromWhole(across, 80)) is not { } dust)
                continue;
            foreach (ActorVisual visual in EntityNode.ChildrenOf<ActorVisual>(dust))
                visual.Mirror(toLeft);
        }
    }

    /// <summary>Rises with her a little faster than on the update before, up to nearly ten pixels an update, where its speed drops back to nine and grows again.</summary>
    /// <param name="samus">Samus, who is moved, the ship being set about her.</param>
    protected virtual void Accelerate(Player samus)
    {
        _escapeSpeed += Pixels.FromNumber(0.25);
        if (_escapeSpeed >= Pixels.FromWhole(10))
            _escapeSpeed = Pixels.FromWhole(9);
        samus.BeMovedBy(new PixelOffset(Pixels.Zero, -_escapeSpeed));
        PlaceAbout(samus);
    }
}
