using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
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
/// Its wall, which comes down once it is dead.
/// </content>
public partial class Botwoon
{
    /// <summary>The change to the terrain that brings its wall down; null until its values are read.</summary>
    private Engine.World.PatchSequence? _wallCrumble;

    /// <summary>How many updates its wall has been coming down for, by which the explosions work down it.</summary>
    private int _wallAge;

    // How long its wall's crumble holds before the first row goes, and what is left of that as the wall falls.
    /// <summary>How many updates the crumble waits before its first row goes, as its data gives it.</summary>
    private int _wallCrumbleHold;

    /// <summary>How many updates of that wait are left once the wall has begun to fall.</summary>
    private int _wallHeldFor;

    /// <summary>Whether the wall's first row has gone, and what is told of it has been.</summary>
    private bool _wallOpen;

    /// <summary>How many updates until the next explosion on the falling wall.</summary>
    private int _largeIn = 1;

    /// <summary>How many updates until the next two puffs of smoke on the falling wall.</summary>
    private int _smallIn = 1;

    /// <summary>Its wall comes down, at the end of which the fight is over.</summary>
    private sealed class WallFalling : State<Botwoon>
    {
        /// <inheritdoc/>
        public override State<Botwoon> Step(Botwoon botwoon)
        {
            botwoon.WallFall();
            return botwoon._phase.Current;
        }
    }

    /// <summary>Starts the wall coming down: what it tells of its room sets its crumble off, and what it held scatters out.</summary>
    protected virtual void BeginWallFall()
    {
        _phase.ChangeTo(new WallFalling());
        // What it tells sets the wall's crumble off.
        this.Tell(ToldOfRoom, "wall_falls");
        (_wallHeldFor, _wallOpen) = (_wallCrumbleHold, false);
        HoldWall();
        DropScattered(Drops, Values.WallDrops, Engine.Shared.Scatter.From(Values.WallDropScatter), PixelPosition.Origin);
    }

    /// <summary>
    /// Counts one update of the hold before the wall's first row crumbles, the update its fall begins on among them
    /// as the crumble itself counts it, and as the hold runs out tells what is told then: the wall stands in the
    /// view's way for as long as it stands whole.
    /// </summary>
    protected virtual void HoldWall()
    {
        if (_wallOpen || (_wallHeldFor > 0 && --_wallHeldFor > 0))
            return;
        _wallOpen = true;
        this.Tell(ToldWhenWallFalls, WallFallsMessage);
    }

    /// <summary>Moves the wall's fall on by one update: explosions work down it, and at the end the fight is over.</summary>
    protected virtual void WallFall()
    {
        HoldWall();
        if (_wallAge >= Values.WallUpdates)
        {
            AskVictoryMusic();

            // The fight is won, and it is taken out as it is, with no death of its own and nothing dropped: its body
            // has blown up piece by piece, and what it had to drop scattered out of its wall.
            RecordWon();
            Vanish();
            return;
        }

        if (_wallAge >= Values.WallBurstsFromUpdate)
        {
            int top = _wallAge - Values.WallBurstsAbove;
            if (--_largeIn <= 0)
            {
                _largeIn = Values.WallExplosionEvery;
                PixelPosition burst = PixelPosition.FromWhole(Values.WallX + Random.Draw().Part(0, Values.WallExplosionAcrossDigits), top + Random.Draw().Part(0, Values.WallExplosionDownDigits));
                if (Values.WallExplosionEffect.Length > 0)
                    LeaveEffect(Values.WallExplosionEffect, burst);
                Sound(Values.ExplosionSound);
            }

            if (--_smallIn <= 0)
            {
                _smallIn = Values.WallSmokeEvery;
                for (int puff = 0; puff < Values.WallSmokePuffs && Values.SmokeEffect.Length > 0; puff++)
                    LeaveEffect(Values.SmokeEffect, PixelPosition.FromWhole(Values.WallX - Values.WallSmokeLeft + Random.Draw().Part(0, Values.WallSmokeAcrossDigits), top + Random.Draw().Part(0, Values.WallSmokeDownDigits)));
            }
        }

        _wallAge++;
    }
}
