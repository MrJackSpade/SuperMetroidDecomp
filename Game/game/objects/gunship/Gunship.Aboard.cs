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
/// The stages of its taking her in, refilling her, saving and letting her out, and what they have it do.
/// </content>
public partial class Gunship
{
    /// <summary>Hovering, until she asks to be taken in.</summary>
    private sealed class Idle : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            ship.TakeSamusIn(samus);
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch opening to take her in.</summary>
    private sealed class WaitForHatchToOpen : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (--ship._timer <= 0)
                ship._phase.ChangeTo(new LowerSamus());
            return ship._phase.Current;
        }
    }

    /// <summary>Lowering her in.</summary>
    private sealed class LowerSamus : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            samus.BeMovedBy(PixelOffset.FromWhole(0, 2));
            if (samus.Position.Y.Whole < ship._restY + 18)
                return ship._phase.Current;
            ship.CloseHatch();
            ship._phase.ChangeTo(new WaitForHatchToClose());
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch closing over her.</summary>
    private sealed class WaitForHatchToClose : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (--ship._timer <= 0)
                ship._phase.ChangeTo(new RefillOrLeave());
            return ship._phase.Current;
        }
    }

    /// <summary>Refilling her; or, once the escape has begun, stopping the countdown to leave.</summary>
    private sealed class RefillOrLeave : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            if (ship.Room.Progress.Has(StoryEvents.EscapeStarted))
            {
                // She has made it: the countdown stops.
                ship._escape.Stop();
                ship._timer = 5;
                ship._phase.ChangeTo(new WaitForEngines());
                return ship._phase.Current;
            }

            if (!ship.Refill(samus))
                ship._phase.ChangeTo(new AskToSave());
            return ship._phase.Current;
        }
    }

    /// <summary>Asking her whether to save.</summary>
    private sealed class AskToSave : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            // The saving is heard and told of before the answer comes back: play stays stopped through both,
            // and the answer is back before the ship's next turn. Where the HUD tells that the game is saved in place of
            // the message, the question alone stops play, and the ship saves in a step of its own.
            if (ship.SaveQuestion.Length == 0)
                ship.Answered(yes: false);
            else if (ship.SavedMessage.Length > 0 && !ship.Room.Definition.ShowsDoneMessage(ship.Room.Session, ship.SavedMessage))
                ship.Room.RequestQuestion(ship.SaveQuestion, ship.BeginSaving);
            else
                ship.Room.RequestQuestion(ship.SaveQuestion, ship.Answered, ship.SavedMessage.Length == 0 ? null
                    : new MessageAfterYes(ship.Values.SavingSound, ship.Values.SavingUpdates, ship.SavedMessage, ship.Values.SavedMessageHoldUpdates, ship.Values.SavedMessageBeforeOpeningUpdates));
            return ship._phase.Current;
        }
    }

    /// <summary>Saving, where the HUD tells of it in place of a message.</summary>
    private sealed class Saving : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (ship._timer == 0)
                ship.LetHerOut();
            else
                ship._timer--;
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch opening to let her out.</summary>
    private sealed class WaitForExitHatch : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (--ship._timer <= 0)
                ship._phase.ChangeTo(new RaiseSamus());
            return ship._phase.Current;
        }
    }

    /// <summary>Raising her out onto the hull again.</summary>
    private sealed class RaiseSamus : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            samus.BeMovedBy(PixelOffset.FromWhole(0, -2));
            if (samus.Position.Y.Whole >= ship._restY - 30)
                return ship._phase.Current;
            ship.CloseHatch();
            ship._phase.ChangeTo(new FinishExit());
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch closing behind her, after which she is let go.</summary>
    private sealed class FinishExit : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            if (--ship._timer > 0)
                return ship._phase.Current;
            ship._phase.ChangeTo(new Idle());
            samus.ChangeState(StandingForwardState.Of(samus));
            return ship._phase.Current;
        }
    }

    /// <summary>With Samus standing on its hatch, a press of down takes her in.</summary>
    /// <param name="samus">Samus, who must be standing within 8 pixels of the ship's middle; she is turned to face forward.</param>
    protected virtual void TakeSamusIn(Player samus)
    {
        if (!samus.Input.WasPressed(GameAction.Down) || samus is not IStandsAtRest { StandsAtRest: true })
            return;
        PixelOffset from = samus.Position - Position;
        if (from.X.Whole <= -8 || from.X.Whole > 8 || from.Y.Whole <= -64 || from.Y.Whole > 0)
            return;
        samus.ChangeState(FacingForwardState.Of(samus, turned: true));

        // Going aboard ends an elevator's ride and disarms its door.
        _journey.End();

        // She is put over the ship's middle, keeping her part of a pixel, and the view does not follow that.
        if (samus.Position.X.Whole != Position.X.Whole)
        {
            samus.BeMovedAcrossUnfollowed(new PixelPosition(samus.Position.X.WithWhole(Position.X.Whole), samus.Position.Y));
        }

        OpenHatch();
        _phase.ChangeTo(new WaitForHatchToOpen());
    }

    /// <summary>
    /// Her answer has come back: a yes saves, and either way the pad opens to let her out, with its sound. It is
    /// acted on as it comes back, on the turn that asked, and the pad's wait counts from the ship's next turn: the
    /// cartridge's ship asks, saves and opens its pad in one turn (<c>$A2:AB1F</c>).
    /// </summary>
    /// <param name="yes">What she answered; no where the ship has no question to ask.</param>
    protected virtual void Answered(bool yes)
    {
        if (yes)
            Save();
        LetHerOut();
    }

    /// <summary>The pad opens to let her out.</summary>
    protected virtual void LetHerOut()
    {
        OpenHatch();
        _phase.ChangeTo(new WaitForExitHatch());
    }

    /// <summary>Her answer has come back, where the HUD tells of the saving: a yes saves, as a station does as its work begins, with its sound, and she waits it out.</summary>
    /// <param name="yes">What she answered; a no lets her out at once.</param>
    protected virtual void BeginSaving(bool yes)
    {
        if (!yes)
        {
            Answered(yes: false);
            return;
        }

        Save();
        if (Values.SavingSound.Length > 0)
            Room.Sounds.Request(Values.SavingSound, channel: "menu");
        _timer = Values.SavingUpdates;
        _phase.ChangeTo(new Saving());
    }

    /// <summary>Saves the game, to resume at the entry point it names.</summary>
    protected virtual void Save()
    {
        if (SavesAt.Length == 0)
            throw new InvalidOperationException($"The gunship \"{Name}\" names no entry point for a game saved in it to resume at.");
        Room.RequestSave(Room.SceneFilePath, SavesAt);
    }

    /// <summary>Gives her <see cref="GunshipValues.RefillEach"/> of her energy and of each kind of ammunition, her reserves taking the energy she has no room for.</summary>
    /// <param name="samus">Samus, whose inventory is filled, no further than full.</param>
    /// <returns>Whether she is still short of anything.</returns>
    protected virtual bool Refill(Player samus)
    {
        Inventory inventory = samus.Inventory;

        // Her energy takes its two; what of them it has no room for goes to her reserves, on the same update.
        EnergyRestore.Give(inventory, Values.RefillEach);
        bool shortOfAny = !inventory.IsFull(Inventory.Energy) || !inventory.IsFull(Amounts.ReserveEnergy);
        foreach (string amount in new[] { Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs })
        {
            inventory.Add(amount, Values.RefillEach);
            shortOfAny |= !inventory.IsFull(amount);
        }

        return shortOfAny;
    }
}
