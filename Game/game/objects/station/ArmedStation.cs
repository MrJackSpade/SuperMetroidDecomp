using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game;

/// <summary>
/// A station Samus runs against, with an arm on either side of it: a map station, an energy station or a missile station. The
/// one on the side she uses reaches out to her cannon as the station works, and draws in again.
/// </summary>
/// <remarks>
/// <para>
/// Its arms are one drawing, the right one mirrored: the visuals <c>Left</c> and <c>Right</c> under its node <c>Arms</c>, which
/// keeps the station's own look, shown on every visual directly beneath it, from them. At rest each shows the first picture of
/// <see cref="ArmTimeline"/>. That timeline is played once by the arm she uses, its first update being the one the work begins
/// on; its cue "sound:" and a sound's name asks for that sound.
/// </para>
/// <para>
/// The arms only show and sound: when the station takes her, works and lets her go is the station's.
/// It is set in the room's rock (<see cref="ISetInRock"/>), which it was drawn as a part of, and shakes with it.
/// </para>
/// </remarks>
[ModOverridable]
public partial class ArmedStation : Station, ISetInRock, Rooms.IShownAtRest
{
    /// <summary>The data file of the timeline of the arm that reaches out, drawn as the left one.</summary>
    [Export(PropertyHint.File)]
    public virtual string ArmTimeline { get; set; } = "";

    /// <summary>What <see cref="ArmTimeline"/> says, read as it enters its room; null before.</summary>
    private FrameTimeline? _reach;

    /// <summary>The arm that is reaching out and what plays its timeline; null while neither is.</summary>
    private (ActorVisual Arm, TimelinePlayer Played)? _reaching;

    /// <summary>Whether the station was at work when last looked at, so that an arm reaches out once for each work it begins.</summary>
    private bool _wasAtWork;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        base.OnEnterRoom();
        (_reach, _reaching, _wasAtWork) = (FrameTimeline.Read(Room.Content, ArmTimeline), null, false);
        foreach (Facing side in Sides)
        {
            ActorVisual arm = ArmOn(side);
            arm.Bind(Room.Content);
            arm.Mirror(side == Facing.Right);
            arm.Show(_reach.Steps[0]);
        }
    }

    /// <summary>The sides of the station its arms are on.</summary>
    private static readonly Facing[] Sides = [Facing.Left, Facing.Right];

    /// <summary>What it shows as its room is entered, before anything in it has played: at rest, with both its arms drawn in.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The pictures, the first beneath the others.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        TimelineStep arm = FrameTimeline.Read(content, ArmTimeline).Steps[0];
        return [Rooms.RestPicture.Of(content, GetNode<ActorVisual>("Visual"), FrameTimeline.Read(content, RestTimeline).Steps[0]),
            .. Sides.Select(side => Rooms.RestPicture.Of(content, ArmOn(side), arm, mirrored: side == Facing.Right))];
    }

    /// <inheritdoc/>
    /// <remarks>
    /// An arm takes its update before the station does, so that what it sounds comes before what the station sounds on the
    /// same update.
    /// </remarks>
    protected override void OnStep()
    {
        // Work begun since its last turn, as a question it asked was answered, is begun already.
        ReachOutAsWorkBegins();
        PlayArm();
        base.OnStep();
        ReachOutAsWorkBegins();
    }

    /// <summary>The arm on a side of the station.</summary>
    /// <param name="side">The side of the station, not the way Samus faces.</param>
    /// <returns>The arm's visual.</returns>
    protected virtual ActorVisual ArmOn(Facing side) => GetNode<ActorVisual>($"Arms/{side}");

    /// <summary>Has the arm on the side Samus stands against begin its timeline and play its first update, where the station has begun to work since this was last asked.</summary>
    protected virtual void ReachOutAsWorkBegins()
    {
        bool atWork = WorkDone is < 1f;
        if (atWork && !_wasAtWork)
        {
            Facing side = Room.Player.Position.X.Whole < Position.X.Whole + Size.X / 2 ? Facing.Left : Facing.Right;
            _reaching = (ArmOn(side), new TimelinePlayer(_reach ?? throw new InvalidOperationException($"The station \"{Name}\" has not entered a room.")));
            PlayArm();
        }

        _wasAtWork = atWork;
    }

    /// <summary>Plays one update of the arm that is reaching out, if either is; one whose timeline is over is at rest again.</summary>
    protected virtual void PlayArm()
    {
        if (_reaching is not { } reaching)
            return;
        (ActorVisual arm, TimelinePlayer played) = reaching;
        if (played.IsOver)
        {
            _reaching = null;
            arm.Show(played.Timeline.Steps[0]);
            return;
        }

        foreach (string cue in played.Step())
        {
            if (Cue.Of(cue) is not { Name: "sound" } sound)
                throw Cue.Unknown(cue, $"An arm of the station \"{Name}\"");
            Sound(sound[1]);
        }

        arm.Show(played.Shown);
    }
}
