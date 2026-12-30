using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The stages of the fight: waiting on his eye, drifting, tracking, swooping, his rains and his rage.
/// </content>
public partial class Phantoon
{
    /// <summary>It waits for its eye's timeline, whose cue says what comes next.</summary>
    private sealed class WaitingOnEye : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It drifts in its figure of eight with its eye shut, dropping flames.</summary>
    private sealed class FigureEight : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.StepFigureEight();
            phantoon.StepFlameBursts();
            if (--phantoon._eyeClosedWait > 0)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._phase.ChangeTo(new WaitingOnEye());
            phantoon.PlayPart("Eye", "eye_open");
            phantoon._nextIsRain = false;
            for (int flame = 0; flame < phantoon.Values.SpiralFlames; flame++)
                ((PhantoonFlame)phantoon.Fire("flame", phantoon.FlameCentre, PixelVelocity.Zero)).Spiral(phantoon, phantoon.Values.SpiralFirstAngle - flame * (Turns.PerTurn / phantoon.Values.SpiralFlames));
            phantoon.Sound(phantoon.Values.SpiralSound);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Its eye is open and follows Samus, and can be hurt.</summary>
    private sealed class EyeTracks : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (phantoon.Ends())
            {
                phantoon._roundDamage = 0;
                if (!phantoon._swoopAfterWindow)
                {
                    phantoon._phase.ChangeTo(new WaitingOnEye());
                    phantoon.SetHurtAreas(eye: false, body: false, touch: false);
                    phantoon.PlayPart("Eye", "eye_close_and_pick");
                    phantoon._nextIsRain = true;
                    phantoon.StepOwnParts();
                    return phantoon._phase.Current;
                }

                phantoon._swoopAfterWindow = false;
                phantoon._wait = phantoon.Values.BeforeSwoopUpdates;
                phantoon._phase.ChangeTo(new BecomeSolidAndSwoop());
            }

            phantoon.LookAtSamus();
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It turns solid to swoop at Samus.</summary>
    private sealed class BecomeSolidAndSwoop : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.LookAtSamus();
            phantoon.BeginSwoop();
            phantoon.ShowWhole(1);
            phantoon.SetHurtAreas(eye: true, body: true, touch: true);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It swoops, solid, its eye open to harm.</summary>
    private sealed class Swooping : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.LookAtSamus();
            phantoon.Swoop(phantoon.Target.Y.Whole - phantoon.Values.SwoopAboveTarget);
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._phase.ChangeTo(new FadeOutWhileSwooping());
            phantoon.SetHurtAreas(eye: false, body: false, touch: false);
            phantoon.PlayPart("Eye", "eye_close");
            phantoon.ResumeFade();
            phantoon._roundDamage = 0;
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It fades from sight, its swoop carrying it on, its eye shut.</summary>
    private sealed class FadeOutWhileSwooping : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            phantoon.Swoop(phantoon.Target.Y.Whole - phantoon.Values.SwoopAboveTarget);
            if (phantoon.FadeOut(clock))
            {
                phantoon._phase.ChangeTo(new HiddenWait());
                phantoon._wait = phantoon.Values.HiddenUpdates;
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It is out of sight for a while.</summary>
    private sealed class HiddenWait : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (phantoon.Ends())
                phantoon._phase.ChangeTo(new PickNextAppearance());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Chance picks where it next comes into sight.</summary>
    private sealed class PickNextAppearance : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            bool right = phantoon.Random.Draw().Part(0, 1) == 1;
            PhantoonRainData appears = right ? phantoon.Values.AppearsRight : phantoon.Values.AppearsLeft;
            phantoon._pathPlace = appears.PathPlace;
            // Only his whole pixels are set: the part of a pixel he had each way stays his.
            phantoon.Position = new PixelPosition(phantoon.Position.X.WithWhole(appears.X), phantoon.Position.Y.WithWhole(appears.Y));
            phantoon._pathBackward = false;
            phantoon._pathSpeed = Pixels.FromWhole(1);
            phantoon._nextIsRain = false;
            phantoon.SecondRoundSettings(clock);
            phantoon._phase.ChangeTo(new FadeInBeforeFigureEight());
            phantoon.ResumeFade();
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It fades into sight there, to drift again.</summary>
    private sealed class FadeInBeforeFigureEight : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (phantoon.FadeIn(clock, phantoon.Values.FadeSteps))
                phantoon._phase.ChangeTo(new FigureEight());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>A rain of flames hangs over the room, and its eye opens for harm.</summary>
    private sealed class BecomeSolidAfterRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            phantoon.ResumeFade();
            phantoon.SetHurtAreas(eye: true, body: true, touch: false);
            phantoon.PlayPart("Eye", "eyeball_centred");
            phantoon._phase.ChangeTo(new FadeInDuringRain());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It comes into sight beneath the rain, all but at once.</summary>
    private sealed class FadeInDuringRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (!phantoon.FadeIn(clock, phantoon.Values.RainFadeSteps))
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon.SetHurtAreas(eye: true, body: true, touch: true);
            phantoon._phase.ChangeTo(new TrackDuringRain());
            phantoon._wait = phantoon.Values.RainWindowUpdates;
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It hangs still in sight beneath the rain, its eye open to harm.</summary>
    private sealed class TrackDuringRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._roundDamage = 0;
            if (phantoon._swoopAfterWindow)
            {
                phantoon._swoopAfterWindow = false;
                phantoon._nextIsRain = true;
                phantoon.BeginSwoop();
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }

            phantoon._phase.ChangeTo(new FadeOutDuringRain());
            phantoon.ResumeFade();
            phantoon.SetHurtAreas(eye: false, body: false, touch: false);
            phantoon.PlayPart("Eye", "eye_close");
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It was not hurt, and fades from sight for another rain.</summary>
    private sealed class FadeOutDuringRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (phantoon.FadeOut(clock))
            {
                phantoon._phase.ChangeTo(new SpawnRain());
                phantoon._wait = phantoon.Values.RainHidingWaits[phantoon.Random.Draw().Part(0, 3)];
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It is out of sight, and then hangs a rain of flames where chance has it.</summary>
    private sealed class SpawnRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            (int place, int x, int y) = phantoon._rainPatterns[phantoon.Random.Draw().Part(0, 3)];
            phantoon._pathPlace = place;
            // Only his whole pixels are set, as where he next appears is: the part of a pixel he had stays his.
            phantoon.Position = new PixelPosition(phantoon.Position.X.WithWhole(x), phantoon.Position.Y.WithWhole(y));
            phantoon._pathBackward = false;
            phantoon._phase.ChangeTo(new BecomeSolidAfterRain());
            phantoon.Rain(x);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It fades from sight as it drifts on, until its first rain hangs.</summary>
    private sealed class FadeOutBeforeFirstRain : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            phantoon.FadeOut(clock);
            phantoon.StepFigureEight();
            phantoon.StepFlameBursts();
            if (--phantoon._eyeClosedWait > 0)
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._swoopAfterWindow = false;
            phantoon._phase.ChangeTo(new BecomeSolidAfterRain());
            // The first rain hangs as if it were in the middle when it is in the left half of the room, and as if at
            // the right otherwise; it stays where its drifting has brought it.
            (_, int rainX, _) = phantoon._rainPatterns[phantoon.Position.X.Whole < Screen / 2 ? 0 : 2];
            phantoon.Rain(rainX);
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>A Super Missile has enraged it, and it fades from sight.</summary>
    private sealed class FadeOutBeforeRage : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (phantoon.FadeOut(clock))
            {
                phantoon._phase.ChangeTo(new HiddenBeforeRage());
                phantoon._wait = phantoon.Values.HiddenBeforeRageUpdates;
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It is out of sight before its rage.</summary>
    private sealed class HiddenBeforeRage : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            phantoon._phase.ChangeTo(new FadeInForRage());
            // Only his whole pixels are set: the part of a pixel he had stays his.
            phantoon.Position = new PixelPosition(phantoon.Position.X.WithWhole(phantoon.Values.RagePlace.X), phantoon.Position.Y.WithWhole(phantoon.Values.RagePlace.Y));
            phantoon.ResumeFade();
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It fades into sight at the top of the room.</summary>
    private sealed class FadeInForRage : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (phantoon.FadeIn(clock, phantoon.Values.FadeSteps))
            {
                phantoon._phase.ChangeTo(new Enraged());
                phantoon._wait = phantoon.Values.BeforeRageUpdates;
                phantoon.ResumeFade();
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>It throws its waves of flame from there.</summary>
    private sealed class Enraged : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            if (!phantoon.Ends())
            {
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }
            // Waves of flame fan out from it, turning one way and then the other.
            bool odd = phantoon._rageWaves % 2 == 1;
            PhantoonValues values = phantoon.Values;
            for (int flame = 0; flame < (odd ? values.RageFlamesOdd : values.RageFlamesEven); flame++)
            {
                int angle = odd ? Turns.PerTurn / 2 + flame * values.RageFlameApart : values.RageEvenFirstAngle - flame * values.RageFlameApart;
                ((PhantoonFlame)phantoon.Fire("flame", PixelPosition.FromWhole(phantoon.Position.X.Whole, phantoon.Position.Y.Whole + values.MouthDown), PixelVelocity.Zero)).Rage(phantoon, angle, odd ? -values.RageFlameTurn : values.RageFlameTurn);
            }

            phantoon.Sound(phantoon.Values.RageSound);
            if (++phantoon._rageWaves < values.RageWaves)
            {
                phantoon._wait = values.RageWaveUpdates;
                phantoon.StepOwnParts();
                return phantoon._phase.Current;
            }

            phantoon.PlayPart("Eye", "eye_close");
            phantoon._rageWaves = 0;
            phantoon._phase.ChangeTo(new FadeOutAfterRage());
            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }

    /// <summary>Its rage is over, and it fades from sight.</summary>
    private sealed class FadeOutAfterRage : State<Phantoon>
    {
        /// <inheritdoc/>
        public override State<Phantoon> Step(Phantoon phantoon)
        {
            long clock = phantoon.Room.Clock.Updates;
            if (phantoon.FadeOut(clock))
            {
                phantoon._phase.ChangeTo(new HiddenWait());
                phantoon._wait = phantoon.Values.HiddenUpdates;
            }

            phantoon.StepOwnParts();
            return phantoon._phase.Current;
        }
    }
}
