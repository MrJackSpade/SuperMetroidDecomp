using Engine.Content;
using Engine.Tests;
using Engine.Tests.World;
using Engine.World.Objects;
using Godot;

namespace Game.Tests;

/// <summary>Checks of the data of a save station.</summary>
public sealed class SaveStationChecks
{
    /// <summary>
    /// A save station's data is a station's, but it refuses a refill station's keys: it fills only what it fills before
    /// it asks, so data that gives it amounts to refill or has it work for one who is full is refused as it is read.
    /// </summary>
    [Check]
    public void ASaveStationsDataRefusesARefillStationsKeys()
    {
        foreach ((string refills, string full) in new[] { ("[\"energy\"]", "false"), ("[]", "true") })
        {
            using var world = new StandInWorld(
                "................", "................", "................", "................", "................",
                "################").StartAt(100, 80);
            world.Assets.With("objects/save_station.json",
                $$"""{ "fills_before_asking": [], "refills": {{refills}}, "works_when_full": {{full}} }""");
            world.Place(new SaveStation
            {
                Name = "Save", DataFile = "objects/save_station.json", Kind = Station.Does.Saves,
                Size = new Vector2I(32, 48), WorkUpdates = 3,
            }, 84, 32);
            Expect.Throws<ContentException>(() => world.Setup(), $"refills {refills}, works_when_full {full}");
        }
    }
}
