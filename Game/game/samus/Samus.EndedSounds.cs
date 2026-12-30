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

/// <content>The sounds stopped once she has been shown, as her boost and her spin end.</content>
public partial class Samus
{
    /// <summary>Whether she was in a spin or a wall jump as the update began, whose sound is stopped if she is then in neither.</summary>
    private bool _spunAtStart;

    /// <summary>Whether the speed booster's sound was asked for as she reached full boost, and is still to be stopped as the boost ends.</summary>
    private bool _boostSounding;

    /// <summary>
    /// Shows her on an update she is not played on, as a door's waits and fades show her: what is looked at once she
    /// has been shown is looked at then too, by whether a shot is held on that update, and
    /// by how the last update she was played on began. So a spin that update ended has its sound's stop asked for
    /// again on every such update, as the cartridge asks it, and the first of a door's, on which sounds are still
    /// let in, puts it in the queue once more.
    /// </summary>
    /// <param name="shotHeld">Whether a shot is held on that update, as the controls say.</param>
    public virtual void BeShownUnplayed(bool shotHeld)
    {
        LookAfterShown(shotHeld);
        StopEndedSounds(shotHeld);
    }

    /// <summary>
    /// As the cartridge does once she has been shown: on the update her boost ends the speed booster's sound is
    /// stopped, and on the update a spin or a wall jump ends the spin's is. Quicksand that stops her momentum forgets
    /// the boost's sound without stopping it. The attack is as <paramref name="input"/> holds it: the input of the
    /// update she is shown on.
    /// </summary>
    /// <param name="shotHeld">Whether a shot is held on that update.</param>
    protected virtual void StopEndedSounds(bool shotHeld)
    {
        if (Room.Terrain.BlocksIn(BodyRect).Any(block => block.Type.Contact == BlockContact.PullsDown && block.Type.StopsMomentum))
            _boostSounding = false;
        if (_boostSounding && !IsBoosting)
        {
            _boostSounding = false;
            Room.Sounds.Request(Sounds.SpeedBoosterStop, channel: "samus", priority: SoundPriority.Essential);
        }

        if (_spunAtStart && State is not (SpinJumpingState or WallJumpingState))
        {
            // A scene's showing of her asks for no stop of a spin's sound, having asked for none of the sound.
            if (!IsShownByScene)
                Room.Sounds.Request(Sounds.SpinJumpStop, channel: "samus", priority: SoundPriority.Essential);

            // A charge that had begun to sound is asked for again at the next look after she is shown, if the attack
            // is held now and still held then.
            if (ChargeIsSounding && shotHeld)
                _chargingSoundArmed = true;
        }
    }
}
