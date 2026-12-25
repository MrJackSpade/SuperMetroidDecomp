using Engine.Actors;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A source of Rinkas that shares a set of places with the other sources in its room, as those in Mother Brain's room
/// do. Each Rinka forms at one of the places: the source's own if it is in view and no other source is using it,
/// otherwise the first in view that is free, otherwise the first that is free at all; the place it takes is its own
/// from then on. Its first is chosen by the view as the room was set up, as the cartridge's door loader reserves it,
/// and a Rinka of its that leaves its window is placed anew at once, by the view then (<see cref="PlaceAnew"/>). Told
/// to "stop", it puts its Rinka out and makes no more. The view is the part of the room play goes by: the cartridge's,
/// and the display too without TAS SYNC (<see cref="Engine.Core.GameSession.PlayView"/>, #4568).
/// </summary>
[ModOverridable]
public partial class RinkaSpawner : Spawner, ITriggerTarget
{
    /// <summary>Which of the places is this source's own.</summary>
    [Export]
    public virtual int OwnPlace { get; set; }

    /// <summary>The Rinka it made last, which it puts out when it is stopped; null before its first.</summary>
    private Rinka? _rinka;

    /// <summary>Whether it has been told to stop, and makes no more Rinkas.</summary>
    private bool _stopped;

    /// <summary>The view as the room was set up, which its first Rinka's place is chosen by; null once that is made.</summary>
    private PixelRect? _viewAtSetUp;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        // What its first Rinka's place is chosen by is taken before the spawner makes it, as the room is set up.
        // The place it looks at first is its own as placed, then the last it took.
        LastPlace = OwnPlace;
        _viewAtSetUp = Room.Session.PlayView;
        base.OnEnterRoom();
    }

    /// <summary>The places are held among the Rinka sources of the room, whatever set they name.</summary>
    protected override bool SharesPlacesWith(Spawner other) => other is RinkaSpawner;

    /// <summary>It takes its place itself as it makes its Rinka, by the view its first is chosen by.</summary>
    protected override bool PlacesItself => true;

    /// <summary>Told a word by a trigger of the room, a rule or another thing of it: "stop", which ends its Rinka and has it make no more.</summary>
    /// <param name="what">The word; any but "stop" is an error.</param>
    public virtual void Triggered(string what)
    {
        if (what != "stop")
            throw new ArgumentException($"A Rinka source can be told to \"stop\", not \"{what}\".", nameof(what));
        _stopped = true;
        if (_rinka is { } rinka && IsInstanceValid(rinka))
            rinka.End();
        HeldPlace = -1;
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        if (_stopped)
            return;
        base.OnStep();
        if (AliveCount == 0)
            HeldPlace = -1;
    }

    /// <inheritdoc/>
    protected override Enemy CreateEnemy()
    {
        PixelRect view = _viewAtSetUp ?? Room.Session.PlayView;
        _viewAtSetUp = null;
        Vector2I place = TakePlace(view) ?? throw new InvalidOperationException($"The Rinka source \"{Name}\" took no place.");
        Position = PixelPosition.FromWhole(place.X, place.Y);
        var rinka = base.CreateEnemy() as Rinka
            ?? throw new InvalidOperationException($"The Rinka source \"{Name}\" makes something that is not a Rinka.");
        rinka.Source = this;
        _rinka = rinka;
        return rinka;
    }

    /// <summary>Gives up the place its Rinka held, for one of its killed and waiting to form again.</summary>
    public virtual void GiveUpPlace() => HeldPlace = -1;

    /// <summary>
    /// Holds again the place it last took, for a Rinka of its killed that now forms again there, as the cartridge's
    /// takes back the spawn point it last reserved: the place, in the room's pixels.
    /// </summary>
    /// <returns>The place, in the room's pixels.</returns>
    public virtual Vector2I HoldPlaceAgain()
    {
        HeldPlace = LastPlace;
        return Places[LastPlace];
    }

    /// <summary>
    /// Gives up the place its Rinka held and takes one again by the view as it stands, for a Rinka of its that has
    /// left its window and forms again: the place it is to form at, in the room's pixels.
    /// </summary>
    /// <returns>The place, in the room's pixels.</returns>
    public virtual Vector2I PlaceAnew()
    {
        HeldPlace = -1;
        return TakePlace(Room.Session.PlayView) ?? throw new InvalidOperationException($"The Rinka source \"{Name}\" took no place.");
    }

    /// <summary>
    /// The place its next Rinka forms at, by <paramref name="view"/>: its own, the last it took, if that is in view and
    /// free; otherwise the first in view that is free; otherwise the first that is free at all.
    /// </summary>
    protected override int ChoosePlace(PixelRect view, IReadOnlySet<int> taken)
    {
        bool InView(int place) => view.Contains(Places[place].X, Places[place].Y);
        int own = LastPlace;
        int chosen = own >= 0 && own < Places.Count && InView(own) && !taken.Contains(own) ? own : -1;
        if (chosen < 0)
            chosen = Enumerable.Range(0, Places.Count).Where(place => InView(place) && !taken.Contains(place)).DefaultIfEmpty(-1).First();
        if (chosen < 0)
            chosen = Enumerable.Range(0, Places.Count).Where(place => !taken.Contains(place)).DefaultIfEmpty(-1).First();
        if (chosen < 0)
            throw new InvalidOperationException($"The Rinka source \"{Name}\" found every place taken; the room has more sources than places.");
        return chosen;
    }
}
