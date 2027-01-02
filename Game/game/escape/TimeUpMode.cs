using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Cinematics;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// Time is up. Play goes on while the screen goes white over it, then stops while the white screen goes black. On
/// Zebes what follows a death follows; on Ceres the station is first seen blowing up with Samus still aboard.
/// </summary>
/// <remarks>
/// The white-out is the countdown's own (<see cref="Escape.StepWhiteOut"/>), shown by what is shown over play, so
/// that whatever takes play from beneath this mode, a door or a refill from her reserves, leaves it where it stood,
/// and the time up that comes back goes on with it.
/// </remarks>
public partial class TimeUpMode : GameMode, Engine.Core.ITakes<Escape>, Engine.Core.ITakes<Compatibility.SharedFadeCount>
{
    /// <summary>The session's escape's countdown, handed as this is made.</summary>
    private Escape _escape = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Escape>.Take(Escape service) => _escape = service;

    /// <summary>The session's count of steps the gradual fades share, handed as this is made.</summary>
    private Compatibility.SharedFadeCount _fadeCount = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Compatibility.SharedFadeCount>.Take(Compatibility.SharedFadeCount service) => _fadeCount = service;

    /// <summary>
    /// The terms play goes on beneath the white-out on, as the cartridge has it: Samus with no energy left does not
    /// begin to die, though her reserves may still save her; the pause is refused; and nothing of the escape's takes
    /// play again, the time up least of all.
    /// </summary>
    private static readonly PlayTerms BeneathTheWhiteOut = new() { PlayerMayDie = false, MayPause = false, MayConverse = false, ServicesMayTakeOver = false };

    /// <summary>The play it goes on over, which it hands back to if Samus's reserves save her.</summary>
    private readonly PlayingMode _playing;

    /// <summary>Whether the white-out is done and the screen is going black, a level an update from however dark it stood.</summary>
    private bool _blackingOut;

    /// <summary>Time running out on <paramref name="playing"/>.</summary>
    /// <param name="playing">The play under way as the countdown ran out, which goes on beneath the white-out.</param>
    public TimeUpMode(PlayingMode playing)
    {
        ArgumentNullException.ThrowIfNull(playing);
        _playing = playing;
    }

    /// <inheritdoc/>
    public override GameMode? Keeps => _playing;

    /// <summary>
    /// Has the time up begin at its fade to black, with no white-out: time ran out on the update the pause's darkening
    /// went black, and the cartridge goes on from the black screen.
    /// </summary>
    public void BeginAtBlackOut() => _blackingOut = true;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        Escape escape = _escape;
        if (!_blackingOut)
        {
            // A whole update of play, and then the white-out's step, which it takes whatever the update led to.
            GameMode? next = _playing.PlayBeneath(input, BeneathTheWhiteOut);
            bool whitened = escape.StepWhiteOut(_fadeCount);
            _playing.Hud?.Refresh(Session, _playing.Room);
            if (next is not null)
                return next;

            // Her reserves saving her take the update from the time up: play is its own again, and on Zebes the
            // time up comes back after its next update.
            if (_playing.Room.EnergySettled == EmptyEnergy.Saved)
                return _playing;
            if (whitened)
            {
                // The fade to black is the screen's own darkness, a level every update from where it stands.
                Session.Darkness.SetPace(0, 0);
                _blackingOut = true;
            }

            return this;
        }

        // The fade to black plays nothing: on each of its updates the liquid and the statues still move, and then
        // the update's random number is drawn.
        _playing.Room.OpenUpdate(movesLiquid: true, opensProjectiles: false);
        if (!Session.Darkness.Darken())
            return this;
        Session.Darkness.SetPace(0, 0);

        // On the update it reaches black the countdown is stopped, every library is told to stop, which no number of
        // sounds waiting turns away, and what follows begins.
        escape.Stop();
        Session.Sounds.StopAll(SoundPriority.Essential);
        return Session.Progress.Has(StoryEvents.EscapeStarted)
            ? new DeathBlackOut()
            : new CeresDestruction { SamusAboard = true };
    }
}
