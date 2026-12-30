using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its brood: the dance before the fight, and those that come to bury it.
/// </content>
public partial class Draygon
{
    /// <summary>One of its brood that comes to bury it.</summary>
    /// <param name="X">How far across the room it starts, in pixels.</param>
    /// <param name="Y">How far down the room it starts, in pixels.</param>
    /// <param name="Heading">The way it drifts, a pixel an update, in turns of 256 from right through down.</param>
    /// <param name="Effect">The effect that shows it, by the data file of its timeline.</param>
    protected internal sealed record Burier(int X, int Y, int Heading, string Effect);

    /// <summary>The steps of its brood's dance, one an update, which each dancer takes in turn from where it waits.</summary>
    private readonly List<PixelOffset> _dance = [];

    /// <summary>How many updates into the dance each dancer sets off, one for each dancer there is.</summary>
    private readonly List<int> _dancerDelays = [];

    /// <summary>Those of its brood that come to bury it, as its data gives them.</summary>
    private readonly List<Burier> _buriers = [];

    /// <summary>The dancers still in the room, each with when it sets off and the number of the step it takes next.</summary>
    private readonly List<(Effect Sprite, int Delay, int Step)> _dancers = [];

    /// <summary>Its brood come to bury it, each with how far it drifts an update; empty until it lies on the floor.</summary>
    private readonly List<(Effect Sprite, PixelOffset Drift)> _burying = [];

    /// <summary>How many updates its brood has danced.</summary>
    private int _danced;

    /// <summary>It waits out of sight, its brood waiting to dance.</summary>
    private sealed class IntroDelay : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            if (draygon._wait == draygon.Values.IntroUpdates)
            {
                // Its brood waits at the left of the swim line until each sets off. They are creatures, and glow
                // faintly as every enemy does (#4601).
                foreach (int delay in draygon._dancerDelays)
                {
                    Effect dancer = draygon.LeaveEffect(draygon.Values.DancerEffect, PixelPosition.FromWhole(draygon.Values.DancersStartX, draygon.Values.SwimLineY));
                    dancer.GlowFaintly(draygon.Room.Definition.EnemyGlow);
                    draygon._dancers.Add((dancer, delay, 0));
                }
            }

            // The delay is counted out over its updates, and the dance begins on the one after.
            if (draygon._wait > 0)
            {
                draygon._wait--;
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon._phase.ChangeTo(new IntroDance());
            draygon._danced = 0;
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>Its brood dances.</summary>
    private sealed class IntroDance : State<Draygon>
    {
        /// <inheritdoc/>
        public override State<Draygon> Step(Draygon draygon)
        {
            if (draygon._danced >= draygon.Values.IntroDanceUpdates)
            {
                draygon._phase.ChangeTo(new SwoopSetupRight());
                draygon._pass = Facing.Right;
                draygon.ShowAfterStage();
                return draygon._phase.Current;
            }

            draygon.StepDancers();
            draygon._danced++;
            draygon.ShowAfterStage();
            return draygon._phase.Current;
        }
    }

    /// <summary>Moves each of its brood that has set off one step along the dance; one that has finished is gone.</summary>
    protected virtual void StepDancers()
    {
        for (int index = _dancers.Count - 1; index >= 0; index--)
        {
            (Effect sprite, int delay, int step) = _dancers[index];
            if (_danced < delay)
                continue;
            if (step >= _dance.Count)
            {
                Room.Remove(sprite);
                _dancers.RemoveAt(index);
                continue;
            }

            sprite.Position += _dance[step];
            _dancers[index] = (sprite, delay, step + 1);
        }
    }

    /// <summary>Moves the brood that buries it one update on their way.</summary>
    protected virtual void MoveBurialBrood()
    {
        foreach ((Effect sprite, _) in _burying)
            sprite.Fly();
    }
}
