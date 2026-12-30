using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>The crystal flash offered as a power bomb's blast ends, the bomb kept for it, and where its colouring of her is.</content>
public partial class Samus
{
    /// <summary>Where a crystal flash's colouring of her is.</summary>
    private enum CrystalFlashColouring
    {
        /// <summary>None is running.</summary>
        None,

        /// <summary>It runs, as it goes on doing when the flash is cut short.</summary>
        Showing,

        /// <summary>The flash is done: it runs until the end of the update after.</summary>
        EndingNext,

        /// <summary>It runs until the end of this update.</summary>
        Ending,
    }

    /// <summary>Where the colouring of the last crystal flash is: none, running, or running out.</summary>
    private CrystalFlashColouring _crystalFlashColouring;

    /// <summary>A crystal flash's colouring of her begins.</summary>
    public virtual void BeginCrystalFlashColouring()
    {
        _crystalFlashColouring = CrystalFlashColouring.Showing;
        (_flashBody, _flashBubble) = (new Engine.Ui.ColouringStepsPlay(Colours.Glow("crystal_flash_body")), new Engine.Ui.ColouringStepsPlay(Colours.Glow("crystal_flash_bubble")));
    }

    /// <summary>The crystal flash is done, and its colouring ends at the end of the update after.</summary>
    public virtual void FinishCrystalFlashColouring() => _crystalFlashColouring = CrystalFlashColouring.EndingNext;

    /// <summary>The power bomb of hers whose blast ended as this update opened; none if none.</summary>
    private PowerBomb? _blastEnded;

    /// <summary>The power bomb kept for the crystal flash its blast started, until the flash's own blast begins.</summary>
    private PowerBomb? _flashBomb;

    /// <summary>
    /// A power bomb of hers has ended its blast as this update opens: a crystal flash may start this update, if she
    /// lies exactly where it lies, and her sounds are then asked for again. The bomb waits to be told. Beneath a
    /// message, on an update she does not play, the flash is offered at once, by what was held on the last update she
    /// played, as the cartridge offers it whatever the game is doing; nothing is asked for again then.
    /// </summary>
    /// <param name="bomb">The bomb, still in the room until it is told whether a flash takes it.</param>
    public virtual void PowerBombBlastEnded(PowerBomb bomb)
    {
        ArgumentNullException.ThrowIfNull(bomb);
        if (Room.UpdateIsSuspended)
            OfferCrystalFlash(bomb);
        else
            _blastEnded = bomb;
    }

    /// <summary>
    /// The blast a crystal flash of hers started has ended: her sounds are asked for again, unless it ended beneath a
    /// message, and no flash is offered.
    /// </summary>
    public virtual void CrystalFlashBlastEnded()
    {
        if (!Room.UpdateIsSuspended)
            ResumeSoundsAfterBlast();
    }

    /// <summary>The rise of her crystal flash is done: the flash's own blast begins where she has risen to, and the power bomb's hold is let go.</summary>
    public virtual void BeginCrystalFlashBlast()
    {
        _flashBomb?.BeginFlashBlast(Position);
        _flashBomb = null;
    }

    /// <summary>A crystal flash that ends before its rise is done lets the bomb kept for it go.</summary>
    public virtual void GiveUpCrystalFlashBlast()
    {
        _flashBomb?.LeaveAfterBlast(Room);
        _flashBomb = null;
    }

    /// <summary>As a blast ends, the sounds it turned away are asked for again.</summary>
    protected virtual void ResumeSoundsAfterBlast()
    {
        // The blast turned every sound away, so as it ends her spin's sound is asked for again, a wall jump's too, or
        // else a charge's that had begun to sound.
        if (SpinSound is { } spinSound)
            Room.Sounds.Request(spinSound, channel: "samus", priority: SoundPriority.High);
        else if (ChargeIsSounding)
            Room.Sounds.Request(Sounds.ChargingResumed, channel: "weapons", priority: SoundPriority.High);
    }

    /// <summary>
    /// Starts a crystal flash if a power bomb's blast ended where she lies as this update opened, as the cartridge
    /// offers one only then; she may be doing anything. Her sounds are then asked for again, by what she is doing
    /// once the flash has been offered: a flash begun from a spin asks for the charge's sound, not the spin's.
    /// </summary>
    protected virtual void StartCrystalFlashIfOffered()
    {
        if (_blastEnded is not { } bomb)
            return;
        _blastEnded = null;
        OfferCrystalFlash(bomb);
        ResumeSoundsAfterBlast();
    }

    /// <summary>
    /// Offers her the crystal flash as <paramref name="bomb"/>'s blast ends: it starts if she lies exactly where the
    /// bomb lies and may start one, and otherwise the bomb leaves.
    /// </summary>
    /// <param name="bomb">The bomb, by the whole pixel it lies at; kept for the flash's own blast if one starts.</param>
    protected virtual void OfferCrystalFlash(PowerBomb bomb)
    {
        PixelPosition at = bomb.Position;
        if (at.X.Whole == Position.X.Whole && at.Y.Whole == Position.Y.Whole && CrystalFlashStarts())
        {
            // The bomb is kept, and with it the hold that allows one power bomb at a time, until the flash's own blast begins.
            _flashBomb = bomb;
            ChangeState(CrystalFlashState.Of(this));
        }
        else
        {
            bomb.LeaveAfterBlast(Room);
        }
    }
}
