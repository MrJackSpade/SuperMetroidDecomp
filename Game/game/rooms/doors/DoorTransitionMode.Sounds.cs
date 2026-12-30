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
/// The sounds and the music through the passage: which updates give them a turn, and what is stopped as the door is entered.
/// </content>
public partial class DoorTransitionMode
{
    /// <summary>
    /// The music waiting gets no turn on the updates that carry the next room's load on: the scroll's, and the one
    /// that aligns Samus.
    /// </summary>
    public override bool GivesMusicItsTurn => _stage.Current is not (Scrolling or AligningSamus);

    /// <summary>The sounds waiting get no turn on an update that leaves the next room's load running: the load's own, and the scroll's.</summary>
    public override ClosingSoundWork SoundWorkAtClose => _closing;

    /// <summary>Whether a shot is held in <paramref name="input"/>, which no scheme has settled, as she is not played through a door.</summary>
    /// <param name="input">What the player asks for on this update.</param>
    private bool HoldsShot(GameInput input) => _schemes.Armed(Session).HoldsShot(input);

    /// <summary>
    /// Tells Samus's sounds and the enemies' to stop as the door is entered: her spin's alone while she spins, and
    /// otherwise all of hers unless the attack is held or a charge has begun to sound. The attack is as
    /// <paramref name="input"/> holds it, the input of this update, the door's first. No number of sounds waiting
    /// turns these away.
    /// </summary>
    /// <param name="samus">Samus, by whether she spins and whether a charge of hers sounds.</param>
    /// <param name="input">What is held on the door's first update.</param>
    private void StopSounds(Samus samus, GameInput input)
    {
        if (samus.IsSpinningInTheAir)
            Session.Sounds.Request(Sounds.SpinJumpStop, channel: "samus", priority: SoundPriority.Essential);
        else if (!HoldsShot(input) && !samus.ChargeIsSounding)
            Session.Sounds.Request(Sounds.SamusStop, channel: "samus", priority: SoundPriority.Essential);
        Session.Sounds.Request(Sounds.EnemyStop, channel: "enemies", priority: SoundPriority.Essential);
    }
}
