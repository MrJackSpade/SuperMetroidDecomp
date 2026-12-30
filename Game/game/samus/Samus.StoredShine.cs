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

/// <content>
/// Her stored shine: storing it, its time counted down, what reads as holding one, and spending it.
/// </content>
public partial class Samus
{
    /// <summary>How many more updates a stored shine lasts; over while she has none.</summary>
    private Countdown _shine = Countdown.Over;

    /// <summary>Whether she has a shine stored.</summary>
    public virtual bool HasStoredShine => _shine.IsRunning;

    /// <summary>
    /// Whether she reads as holding a shine, as a jump into a windup and her body's flicker test it: a stored shine,
    /// or a crystal flash's colouring still showing, or what is left of a spark's glow standing uncounted, both of
    /// which the cartridge keeps in the stored shine's timer. A finished flash's colouring, ending, is not: the
    /// cartridge's finish clears that timer on the update it lets her go.
    /// </summary>
    public virtual bool ReadsAsHoldingShine => HasStoredShine || _crystalFlashColouring == CrystalFlashColouring.Showing || SparkGlowStands;

    /// <summary>
    /// Whether taking up <paramref name="stance"/> in a jump spends a stored shine on a shinespark: aiming level with
    /// her arm at rest, aiming up, or aiming diagonally up.
    /// </summary>
    /// <param name="stance">How she aims and holds her arm in the jump.</param>
    /// <returns>Whether it does.</returns>
    protected virtual bool SpendsShine(AirStance stance) =>
        ReadsAsHoldingShine && (stance.Aim is Aim.Up or Aim.DiagonalUp || stance == new AirStance(Aim.Forward));

    /// <summary>Stores a shine, as crouching at full boost does.</summary>
    public virtual void StoreShine()
    {
        _shine = Countdown.Of(Values.StoredShineUpdates);
        _crystalFlashColouring = CrystalFlashColouring.None;
        _shineGlowPlace = 0;

        // The stored shine's time takes the place of whatever stood of a spark's glow.
        (_sparkGlow, _sparkGlowCounts) = (Countdown.Over, false);
    }

    /// <summary>
    /// Counts the stored shine's time down, once an update, and asks for its sound a while after it is stored. As on
    /// the cartridge, neither is done while a drained Samus glows, nor on the update a charged shot's or a hyper
    /// shot's glow ends and her suit is shown again.
    /// </summary>
    protected virtual void CountStoredShine()
    {
        if (!_shine.IsRunning)
            return;
        if (State is DrainedState { Glows: true } || _shotGlow is { EndsOnNextStep: true })
            return;
        if (_shine.Remaining == Values.StoredShineUpdates - Values.StoredShineSoundUpdates)
            Room.Sounds.Request(Sounds.StoredShine, channel: "samus", priority: SoundPriority.High);
        _shine = _shine.Stepped();
    }

    /// <summary>
    /// Ends the stored shine, and with it any crystal flash's colouring that read as one: used up by a shinespark or a
    /// crystal flash, or ended as the X-ray's colouring of her takes their place.
    /// </summary>
    public virtual void SpendShine() => (_shine, _crystalFlashColouring) = (Countdown.Over, CrystalFlashColouring.None);
}
