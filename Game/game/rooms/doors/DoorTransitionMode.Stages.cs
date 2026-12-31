using Engine.Actors.Components;
using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game;

/// <content>
/// The steps of the passage, each a state of its own, from the door's first update to play having control again.
/// </content>
public partial class DoorTransitionMode
{
    /// <summary>The door's first update, before which an elevator going down rides on for its wait.</summary>
    private sealed class Entering : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            GameInput input = passage._input;
            Room room = passage._playing.Room;
            Samus samus = passage.Passing;
            // An elevator's door, going down: the ride goes on behind the door for its wait, each update played
            // as one of the door's waits for sounds, and the passage begins on the update after.
            if (!passage._elevatorAsked)
            {
                passage._elevatorAsked = true;
                ElevatorJourney journey = passage._journey;
                if (journey.DoorArmed && journey.GoesDown)
                    passage._elevatorWait = passage._pace.ElevatorDownWaitUpdates;
            }

            if (passage._elevatorWait > 0)
            {
                passage._elevatorWait--;
                room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
                room.StepForTransition(enemies: true);
                samus.CountHeldWhileShown(input);
                passage.PlaceLit();
                passage._next = passage;
                return passage._stage.Current;
            }

            passage.PassageBegun = true;

            // The door's first update: the room's enemies run once more with sounds still let in, and then
            // Samus's sounds and the enemies' are told to stop. From here until the next room has faded in
            // every sound asked for is turned away.
            room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
            room.StepForTransition(enemies: true);
            samus.CountHeldWhileShown(input);
            passage.StopSounds(samus, input);
            CartridgeSounds.Of(passage.Session).DoorTurnsSoundsAway = true;

            // The next room is begun now, and made ready while the door waits and fades, not all as it is entered (#4938).
            passage._playing.PrepareRoom(passage._toRoom, passage._toExit);
            passage._stage.ChangeTo(new WaitingForSounds());
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>The room left goes on until no sound asked for is still waiting.</summary>
    private sealed class WaitingForSounds : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            GameInput input = passage._input;
            Room room = passage._playing.Room;
            Samus samus = passage.Passing;
            room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
            room.StepForTransition(enemies: true);
            samus.CountHeldWhileShown(input);
            if (!passage.Session.Sounds.HasQueuedSounds)
                passage._stage.ChangeTo(new FadingOut());
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>The room left darkens but for what stays lit, a step an update.</summary>
    private sealed class FadingOut : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            GameInput input = passage._input;
            Room room = passage._playing.Room;
            Samus samus = passage.Passing;
            ScreenFade fade = passage._fade ?? throw new InvalidOperationException("The door's passage has not taken control.");
            room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
            if (passage.TakeFadeStep(out int moved))
            {
                fade.Cover(passage._fadeLastStep, passage._fadeLastStep);
                passage._stage.ChangeTo(new BeginningDisplay());
            }
            else
            {
                fade.Cover(moved, passage._fadeLastStep);
                room.StepForTransition(enemies: true);
                samus.CountHeldWhileShown(input);
            }

            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>The room is dark, and its liquid moves for the last time.</summary>
    private sealed class BeginningDisplay : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            Room room = passage._playing.Room;
            // The last update on which the liquid and the statues move, until the next room is loaded.
            room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
            passage._stage.ChangeTo(new AligningView());
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>The view is moved until it stands square to a screen across the door's way.</summary>
    private sealed class AligningView : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            passage.Session.OpenUpdate();
            if (passage.ViewIsSquare())
            {
                passage._wait = passage._pace.SetupWaitUpdates;
                passage._stage.ChangeTo(new WaitingForSetup());
            }

            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>A set wait, while the cartridge sets up the next room.</summary>
    private sealed class WaitingForSetup : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            passage.Session.OpenUpdate();
            if (--passage._wait == 0)
                passage._stage.ChangeTo(new MovingToScrollStart());
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>Where Samus stands is noted, for the scroll to carry her on from.</summary>
    private sealed class MovingToScrollStart : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            Samus samus = passage.Passing;
            // The scroll starts from where she stands now; a door going down alone does not move her yet.
            passage.Session.OpenUpdate();
            passage._sourceSamus = samus.Position;
            passage._stage.ChangeTo(new PlacingSamus());
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>An update on which the cartridge places Samus for the load; nothing is moved here.</summary>
    private sealed class PlacingSamus : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            passage.Session.OpenUpdate();
            passage._stage.ChangeTo(new Loading());
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>The next room is put in play with Samus in it, and the scroll's first two steps are taken.</summary>
    private sealed class Loading : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            Room room = passage._playing.Room;
            Samus samus = passage.Passing;
            // The cartridge's main loop turns once as the next room's load ends, and a random number is drawn
            // then; the room's enemies are set up some updates after. Its load lasts some of the scroll's
            // updates, the scroll carrying on by itself meanwhile: how many is the time its hardware takes over
            // that room (IRoomLoadPace). The game's own load is this one update: the number is drawn on it and
            // the enemies set up in it.
            (passage._turnIn, passage._enemiesIn, passage._loadEndsIn) = (passage._loads.UpdatesBeforeTurn, passage._loads.UpdatesBeforeEnemies, passage._loads.UpdatesBeforeLoadEnds);
            if (passage._turnIn == 0)
                passage.Session.OpenUpdate();
            passage.Load(samus);
            passage._stage.ChangeTo(new Scrolling());
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>
    /// The next room scrolls in, an update to each step or to two, and its enemies are set up on the way. A load that outlasts
    /// the scroll holds the door at the scroll's end until it is over, as the cartridge waits for the scroll only once its
    /// room's load is done ($82:E526).
    /// </summary>
    private sealed class Scrolling : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            Room room = passage._playing.Room;
            Samus samus = passage.Passing;
            ScreenFade fade = passage._fade ?? throw new InvalidOperationException("The door's passage has not taken control.");
            // The scroll's own updates open with nothing: no random number is drawn on them, but for the one
            // the main loop's turn falls on where the room's load has lasted into the scroll. The enemies are
            // set up before the update's step of the scroll.
            if (passage._turnIn > 0)
            {
                if (--passage._turnIn == 0)
                {
                    passage.Session.OpenUpdate();
                    if (passage._enemiesIn == 0)
                        passage.SetUpEnemies(samus);
                }
            }
            else
            {
                if (passage._enemiesIn > 0 && --passage._enemiesIn == 0)
                    passage.SetUpEnemies(samus);
                if (passage._loadEndsIn > 0)
                    passage._loadEndsIn--;
            }

            // VARIA's fast doors (#3025) take the scroll's step twice an update, once if the first ends it.
            bool scrolled = passage._scrollLeft == 0;
            if (!scrolled)
            {
                passage.Scroll(samus);
                scrolled = --passage._scrollLeft == 0;
                if (!scrolled && passage.DoublesScroll)
                {
                    passage.Scroll(samus);
                    scrolled = --passage._scrollLeft == 0;
                }
            }

            if (scrolled && passage._turnIn == 0 && passage._loadEndsIn == 0)
            {
                if (!passage._enemiesSetUp)
                    throw new InvalidOperationException($"The load of \"{passage._toRoom}\" is over with its enemies still to be set up {passage._enemiesIn} updates on.");

                // The view comes to rest on the screen Samus arrives in, a little lower for a door going up, and the
                // room's objects run once before the fade begins.
                passage._view = passage.RestingView;
                passage.Session.Camera.MoveTo(passage._view.X, passage._view.Y);
                passage.Session.Shown.Hold(passage._toShift);
                room.StepForTransition(objects: true);
                passage._stage.ChangeTo(new AligningSamus());
            }
            else
            {
                room.ShowNow();
            }

            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>Samus is brought to the edge of her half block, by a door across.</summary>
    private sealed class AligningSamus : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            Room room = passage._playing.Room;
            Samus samus = passage.Passing;
            // A doorway across brings her to the edge of its half block; one up or down, nowhere.
            int x = samus.Position.X.Whole;
            if (passage._way == Door.Way.Right)
                samus.Position = new PixelPosition(samus.Position.X.WithWhole(x - x % HalfBlock + HalfBlock - 1), samus.Position.Y);
            else if (passage._way == Door.Way.Left)
                samus.Position = new PixelPosition(samus.Position.X.WithWhole(x - x % HalfBlock), samus.Position.Y);
            room.ShowNow();
            passage._stage.ChangeTo(new SteppingBlocks());
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>The next room's terrain takes its first step, still dark.</summary>
    private sealed class SteppingBlocks : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            Room room = passage._playing.Room;
            room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
            room.StepForTransition(terrain: true);
            passage._stage.ChangeTo(new WaitingForMusic());
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>The room stays dark until no music asked for is still waiting, and its own is asked for.</summary>
    private sealed class WaitingForMusic : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            Room room = passage._playing.Room;
            // Once no music waits, the room's own is asked for: its set was asked for as it was set up.
            room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
            if (!passage.Session.Sounds.HasQueuedMusic)
            {
                CartridgeSounds sounds = CartridgeSounds.Of(passage.Session);
                if (!sounds.DemoPlaying)
                    sounds.AskRoomMusic(room);
                passage._stage.ChangeTo(new Finishing());
            }

            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>Samus is moved clear of the doorway, or given to the elevator she rides.</summary>
    private sealed class Finishing : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            Room room = passage._playing.Room;
            Samus samus = passage.Passing;
            ScreenFade fade = passage._fade ?? throw new InvalidOperationException("The door's passage has not taken control.");
            // Only now is she moved clear of the doorway's blocks at the screen's edges.
            room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
            samus.Position = new PixelPosition(
                samus.Position.X.WithWhole(OffFarEdge(OffNearEdge(samus.Position.X.Whole))),
                samus.Position.Y.WithWhole(OffNearEdge(samus.Position.Y.Whole)));

            // An elevator's door leaves her in the elevator's hands. One going down sets her up for the ride
            // afresh though she rides already: she is turned to face the screen again, which lifts her again,
            // the body she rides in being still the one she boarded with.
            ElevatorJourney ride = passage._journey;
            if (ride.DoorArmed && samus.State is not RidingElevatorState)
                samus.ChangeState(RidingElevatorState.Of(samus));
            else if (ride.DoorArmed && ride.GoesDown)
                samus.TurnToFaceForward();
            room.ShowNow();

            // A door forces the screen fully lit before the room beyond fades in, however dark a pause's fade left it.
            passage.Session.Darkness.Show(0);
            passage._fadeSteps = 0;
            passage._stage.ChangeTo(new FadingIn());
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }

    /// <summary>The next room comes to light, a step an update, its enemies already going on; then play has control.</summary>
    private sealed class FadingIn : State<DoorTransitionMode>
    {
        /// <inheritdoc/>
        public override State<DoorTransitionMode> Step(DoorTransitionMode passage)
        {
            GameInput input = passage._input;
            Room room = passage._playing.Room;
            Samus samus = passage.Passing;
            ScreenFade fade = passage._fade ?? throw new InvalidOperationException("The door's passage has not taken control.");
            room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
            room.StepForTransition(terrain: true, enemies: true, enemyProjectiles: true);
            samus.CountHeldWhileShown(input);
            if (passage.TakeFadeStep(out int shown))
            {
                fade.Cover(0, passage._fadeLastStep);

                // The view takes her to have stood where the scroll last put her, so it follows the alignment
                // and the nudge as moves of hers on the first update of play.
                passage.Session.Camera.TakePlayerToHaveStoodAtX(passage._stoodAtX);
                passage.Session.Camera.TakePlayerToHaveStoodAtY(passage._stoodAtY);

                // Sounds are let in again, and the spin's, stopped as the door was entered, is asked for anew.
                CartridgeSounds.Of(passage.Session).DoorTurnsSoundsAway = false;
                if (samus.SpinSound is { } spinSound)
                    passage.Session.Sounds.Request(spinSound, channel: "samus", priority: SoundPriority.High);
                passage.Session.Shown.Release();
                passage._next = passage._playing;
                return passage._stage.Current;
            }

            fade.Cover(passage._fadeLastStep - shown, passage._fadeLastStep);
            passage.PlaceLit();
            passage._next = passage;
            return passage._stage.Current;
        }
    }
}
