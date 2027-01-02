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
/// Her running stride, the stages of the speed booster's boost that are counted in strides, and her footsteps.
/// </content>
public partial class Samus
{
    /// <summary>The stage of the speed booster's boost she is at, from 0; -1 while no boost has begun.</summary>
    private int _boostStage = -1;
    // The stride is counted here and not by a PictureCount, whose lengths are settled as it begins and which ends after
    // its last picture: a stride's pictures come round again, each one's length is taken from her speed as it begins
    // (StridePictureUpdates), and her footsteps read which picture it is at.

    /// <summary>
    /// The picture of her running stride she is at, how many more updates it lasts, and how many strides are left to
    /// complete before the boost's stage is done.
    /// </summary>
    private int _strideAt, _strideLeft, _stridesLeft;

    /// <summary>How many updates the picture of her stride she is at lasts in all, by which what shows her knows how far through it she is.</summary>
    private int _strideLasts;

    /// <summary>Whether she was running as the update began, so that her stride moves on though she leaves the run on it.</summary>
    private bool _ranFromStart;

    /// <summary>Whether the speed booster has brought her to full speed: she is boosting.</summary>
    public virtual bool IsBoosting => Values.BoostStrideCounts.Length > 0 && _boostStage >= FullBoostStage;

    /// <summary>How far through the speed booster's stages she is: 0 before the first is done, up to the last when boosting.</summary>
    public virtual int BoostStage => Math.Max(0, _boostStage);

    /// <summary>The picture of her running stride she is at, counted from nought: the stride the boost is counted by, each picture lasting as her dash and the boost's stage have it.</summary>
    public virtual int StridePicture => _strideAt;

    /// <summary>
    /// Which of <paramref name="steps"/> pictures shows her stride now, where a timeline draws the one stride in a number of
    /// its own, as a mod's may: the one as far through them as she is through the stride play counts, so that a foot comes
    /// down where play has it at every pace. Drawn in as many as play counts, it is <see cref="StridePicture"/>. Nothing
    /// in play reads it.
    /// </summary>
    /// <param name="steps">How many pictures the stride is drawn in, one at least; more than it lasts updates, some are passed over.</param>
    /// <returns>The picture, from 0.</returns>
    public virtual int StrideShownIn(int steps)
    {
        int counted = Values.RunStrideUpdates.Length;
        if (steps == counted || _strideLasts <= 0)
            return _strideAt;
        int gone = Math.Clamp(_strideLasts - _strideLeft, 0, _strideLasts - 1);
        return (_strideAt * _strideLasts + gone) * steps / (counted * _strideLasts);
    }

    /// <summary>Takes her stride to a picture, to last so many updates.</summary>
    /// <param name="picture">Which picture of the stride, from 0.</param>
    /// <param name="updates">How many updates it lasts, her slowing among them.</param>
    protected virtual void BeginStridePicture(int picture, int updates) => (_strideAt, _strideLeft, _strideLasts) = (picture, updates, updates);

    /// <summary>The last stage of the boost: the one at which she is boosting.</summary>
    protected virtual int FullBoostStage => Values.BoostStrideCounts.Length - 1;

    /// <summary>Brings her straight to full boost, as a shinespark does.</summary>
    public virtual void BoostFully() => _boostStage = FullBoostStage;

    /// <summary>Ends her boost.</summary>
    public virtual void EndBoost() => _boostStage = -1;

    /// <inheritdoc/>
    protected override void OnMomentumBegan()
    {
        if (!Inventory.Can(Abilities.SpeedBoost) || Values.BoostStrideCounts.Length == 0)
            return;
        _boostStage = 0;
        _stridesLeft = Values.BoostStrideCounts[0];
        // The speed booster's glow starts over with the run, from its first colouring on the update she reaches full
        // boost, unless the screw attack's glow moves the place they share before then ($90:973E); so it does as play
        // resumes with a run that has its momentum and no boost begun ($91:E633).
        (_cyclePlace, _speedGlowLeft) = (0, 1);
    }

    /// <summary>
    /// Quicksand's surface leaves of her own speed across only the part of a pixel below a half, as the cartridge's
    /// takes its whole pixels and its half-pixel bit ($84:B408).
    /// </summary>
    protected override Pixels SpeedKeptWhereMomentumIsTaken(Pixels own) => Pixels.FromParts(0, own.Fraction % (Pixels.FractionsPerPixel / 2));

    /// <summary>
    /// Quicksand's surface clears her momentum and her boost's count itself ($84:B408), whatever kept a boost past her
    /// momentum: it loads no colours of her suit's and leaves the place and count of the glows as they stand, so she
    /// keeps the colours she shows.
    /// </summary>
    protected override void OnMomentumTakenByBlock(bool hadMomentum)
    {
        if (!hadMomentum && _boostStage < 0)
            return;
        EndBoost();
        _boostColoursLeft = true;
    }

    /// <summary>
    /// Her boost ends with her momentum, except in a shinespark, as an elevator's ride takes her, and as the X-ray
    /// Scope is taken up: the cartridge's setups for the ride and the scope clear her run's speed and leave the boost's
    /// count as it stood, so a boost she had, half or full, a shinespark's not yet spent among them, outlasts them.
    /// </summary>
    protected override void OnMomentumLost()
    {
        if (State is ShinesparkState or RidingElevatorState or XrayState)
            return;
        EndBoost();
        // Ending her boost starts the place and the count the screw attack's glow and the boost's share over and puts
        // her suit's colours on her ($91:DE53).
        (_cyclePlace, _speedGlowLeft) = (0, 1);
        ShowSuitColours();
    }

    /// <summary>
    /// Asks for her footsteps' sound on the last update of each picture of her stride that brings a foot down, as the
    /// cartridge does: not in a boss's room, not while she holds a shine as the game's tests see it, not once the
    /// boost is at its full stage, and not while a scene is showing her. The request counts among the sounds waiting
    /// whether or not it is heard.
    /// </summary>
    protected virtual void StepFootsteps()
    {
        if (_strideLeft != 1 || !Values.FootContacts.Contains(_strideAt))
            return;
        if (Room.HasBoss || ReadsAsHoldingShine || IsBoosting || IsShownByScene)
            return;
        Room.Sounds.Request(Sounds.Footsteps, channel: "samus");
    }

    /// <summary>The strides a boost taken down a stage has to complete before it climbs back, as many as the cartridge's count of them holds.</summary>
    private const int StridesToClimbBack = 255;

    /// <summary>
    /// Moves her running stride on by one update. The speed booster's boost is counted in strides: each one completed
    /// with momentum and the dash held counts one off the stage she is at, and with none left the stage is done. How
    /// long each picture of the stride lasts depends on what carries her, so the stages come quicker as they go.
    /// </summary>
    protected virtual void StepStride()
    {
        if (Values.RunStrideUpdates.Length == 0 || --_strideLeft > 0)
            return;
        int next = _strideAt + 1;
        if (next < Values.RunStrideUpdates.Length)
        {
            BeginStridePicture(next, StridePictureUpdates(next));
            return;
        }

        // The stride is complete, and begins again.
        BeginStridePicture(0, CountCompletedStride() + StrideSlowing);
    }

    /// <summary>
    /// Counts a completed stride toward the boost, and says how long the first picture of the next lasts before her
    /// slowing. The boost is counted in strides: each one completed with momentum and the dash held counts one off
    /// the stage she is at, and with none left the stage is done.
    /// </summary>
    /// <returns>How many updates it lasts.</returns>
    protected virtual int CountCompletedStride()
    {
        bool dashing = MovedWithMomentum && DashIsHeld;
        if (!dashing)
            return Values.RunStrideUpdates[0];
        if (_boostStage < 0)
            return Values.DashStrideUpdates[0];

        // A stride counted off a stage with none left takes the boost down a stage, to climb back from there.
        if (_stridesLeft > 0)
            _stridesLeft--;
        else if (_boostStage > 0)
            (_boostStage, _stridesLeft) = (_boostStage - 1, StridesToClimbBack);
        else
            throw new InvalidOperationException("The boost's first stage has no strides left and no stage to go down to.");
        if (_stridesLeft > 0)
            return Values.RunStrideUpdates[0];

        // The stage is done. Reaching the last, she is boosting, and the stride starts again at the pace the echo's
        // request picks by how many sounds it found waiting.
        int pace = _boostStage;
        if (!IsBoosting)
        {
            _boostStage = Math.Min(_boostStage + Values.BoostStageStep, FullBoostStage);
            pace = _boostStage;
            if (IsBoosting)
            {
                SoundAdmission echo = Room.Sounds.Request(Sounds.SpeedBooster, channel: "samus");
                _boostSounding = true;
                pace = PaceAsBoostBegins(echo.Admitted, echo.Waiting);
                if (pace == Values.BoostStrideCounts.Length)
                {
                    // A stage past the last: no strides to count, and a first picture as long as whatever lies there.
                    _stridesLeft = 0;
                    return _stridePace.Updates(0);
                }
            }
        }

        _stridesLeft = Values.BoostStrideCounts[pace];
        return Values.BoostStrideUpdates[pace * Values.RunStrideUpdates.Length];
    }

    /// <summary>The stage at whose pace her stride starts again as her boost begins: as many as the sounds the echo's request found waiting.</summary>
    /// <param name="admitted">Whether the echo's sound is to be heard, and was not turned away.</param>
    /// <param name="waiting">How many sounds it found waiting.</param>
    /// <returns>The stage, from 0; one past the last where as many sounds waited as there are stages.</returns>
    protected virtual int PaceAsBoostBegins(bool admitted, int waiting) => admitted ? waiting : Values.PaceAfterEchoTurnedAway;

    /// <summary>
    /// How many updates a picture of her stride lasts now: by her dash and the boost's stage while her movement left
    /// her momentum, and otherwise its own length, each slowed as she is. As the cartridge animates her before it
    /// answers her input, a run whose input asks nothing, which ends her momentum, is timed as she moved.
    /// </summary>
    /// <param name="picture">Which picture of the stride, from 0.</param>
    /// <returns>How many updates.</returns>
    protected virtual int StridePictureUpdates(int picture)
    {
        if (!MovedWithMomentum)
            return Values.RunStrideUpdates[picture] + StrideSlowing;
        return StrideSlowing + (Inventory.Can(Abilities.SpeedBoost)
            ? Values.BoostStrideUpdates[BoostStage * Values.RunStrideUpdates.Length + picture]
            : Values.DashStrideUpdates[picture]);
    }

    /// <summary>
    /// The updates added to each picture of her stride that follows another: as many as her pictures are then held
    /// longer, by the liquid she is in or by what clings to her, as the cartridge adds its delay to every picture of
    /// her animation.
    /// </summary>
    protected virtual int StrideSlowing => PictureHold(asChangeBegins: false);
}
