using Engine.Actors;
using Engine.Content;
using Engine.Mods;
using Engine.World;
using Engine.World.Objects;
using Game.Settings;
using Godot;

namespace Game;

/// <summary>
/// A save station: a station that saves the game. Its data may give amounts it fills before it asks to save
/// (<see cref="SaveStationValues.FillsBeforeAsking"/>, <see cref="SaveRefill"/>); in hard mode, given none, it fills
/// what VARIA's refill does (#3038, <see cref="HardModeRules.SaveRefills"/>). Otherwise it asks at once, as the
/// cartridge's does. Its data is a station's, but a refill station's keys (<c>refills</c>, <c>works_when_full</c>) are
/// refused in it: a save station fills only what it fills before it asks.
/// Through the escape of a randomizer game it does not work, as Map Rando has it: a game saved then would be taken up
/// with no countdown.
/// It is set in the room's rock (<see cref="ISetInRock"/>), which it was drawn as a part of, and shakes with it.
/// It lays the place a game saved at it resumes at (<see cref="Lays"/>), which a room's file does not place.
/// </summary>
[ModOverridable]
public partial class SaveStation : Station, ISetInRock, Rooms.ILaysThings
{
    /// <summary>
    /// The entry point it names (<see cref="Station.ResumesAt"/>), at its own middle, with the view put at the room's top left:
    /// there whether or not the station is, as a saved game may resume in a room whose station is not there now.
    /// </summary>
    /// <param name="content">Not needed: an entry point has no definition.</param>
    /// <returns>What it lays in the room with it.</returns>
    public virtual IEnumerable<Rooms.LaidThing> Lays(ContentLibrary content)
    {
        if (ResumesAt.Length > 0)
        {
            yield return new Rooms.LaidThing(ResumesAt, Rooms.LaidPlace.Last,
                () => new EntryPoint { Position = ((Node2D)this).Position + (Vector2)Size / 2, PlacesView = true });
        }
    }

    /// <inheritdoc/>
    protected override bool CanBeUsed(Player player) => Escape.LaidUnderWay(Room.Session) is not { StationsSave: false } && base.CanBeUsed(player);

    /// <inheritdoc/>
    public override SaveStationValues Values => (SaveStationValues)base.Values;

    /// <inheritdoc/>
    protected override SaveStationValues NewValues() => new();

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        if (Values.Refills.Count > 0 || Values.WorksWhenFull)
        {
            throw new ContentException(DataFile,
                "refills and works_when_full are a refill station's: a save station fills what "
                + "fills_before_asking gives.");
        }

        foreach (SaveRefillData refill in Values.FillsBeforeAsking)
        {
            if (refill.Amount.Length == 0 || refill.EachUpdate <= 0)
            {
                throw new ContentException(DataFile, $"fills \"{refill.Amount}\" by {refill.EachUpdate} an update: "
                    + "a refill names an amount and fills it by more than none.");
            }
        }
    }

    /// <inheritdoc/>
    protected override IStationPrelude? PreludeFor(Player player)
    {
        IReadOnlyList<SaveRefillData> refills = Values.FillsBeforeAsking.Count > 0 ? Values.FillsBeforeAsking
            : HardModeRules.Holds(Room.Session) ? HardModeRules.SaveRefills(Room.Session) : [];
        return refills.Count > 0 ? new SaveRefill(player, refills) : null;
    }
}
