using Engine.Audio;
using Engine.Input;
using Godot;

namespace Game.Tools;

/// <summary>
/// The attract sequence, as the recorder plays it (#4071): the game begins as it does when switched on, on an empty
/// folder of saves, and nothing is pressed: the title's opening plays to the title at rest, which, left alone, shows
/// its demos; they go straight through, every set one after another, those of a completed game too, with no return
/// to the title between them (<see cref="AttractMovieGame"/>). Its last update to record is the first black one after
/// the last demo, before the title begins again.
/// </summary>
public sealed class AttractPlay : UnattendedPlay
{
    /// <summary>The game's own schedule of its demos, which knows when the last asked for has been shown.</summary>
    private readonly Engine.Core.DemoSchedule _schedule;

    /// <summary>
    /// Begins the game under <paramref name="host"/>, its sound played into <paramref name="sound"/>, to show at most
    /// <paramref name="demos"/> demos, drawn in <paramref name="look"/>.
    /// </summary>
    /// <param name="host">The node the game is put under, in the window that is recorded.</param>
    /// <param name="sound">What the game's sounds are played into.</param>
    /// <param name="demos">How many demos to show; the greatest number shows every one.</param>
    /// <param name="look">The settings of the display it is drawn with.</param>
    /// <param name="playersTitle">Whether the title is the one a player sees, and not the cartridge's.</param>
    public AttractPlay(Node host, ISoundOutput sound, int demos, RecordedLook look, bool playersTitle)
        : base(host, sound, AttractMovieGame.Of(ProjectGame(), demos, playersTitle), "attract-movie", look, new NothingPressed()) =>
        _schedule = Session.Service<Engine.Core.DemoSchedule>();

    /// <inheritdoc/>
    protected override bool HasShownAll => _schedule.HasShownAll;
}
