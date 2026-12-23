using Engine.Core;
using Engine.Tests;
using Game.Saves;
using Game.Settings;

namespace Game.Tests;

/// <summary>Checks of the saved games earlier versions of the game wrote, as this one reads them (<see cref="EarlierVersions"/>).</summary>
public sealed class EarlierSaveChecks
{
    [Check]
    public void AnEscapeKeptAsAPartOfTheLayoutIsAmongWhatTheGameAddsToIt()
    {
        // The layout of a save made while the escape was a part of the layout itself, beside its other parts.
        const string Old = """
            {
             "Facts": [],
             "Layout": {
              "Exits": {},
              "Escape": { "Records": ["a", "b"], "StationsSave": false, "BeamAlsoCarries": ["bomb"], "Time": 6000 },
              "Items": {}
             },
             "Room": "rooms/crateria/parlor.room"
            }
            """;
        var save = (Rebirth.Json.JsonObject)Rebirth.Json.JsonValue.Parse(EarlierVersions.Save(Old));
        var layout = (Rebirth.Json.JsonObject)save["Layout"]!;
        Expect.True(layout["Escape"] is null, "the layout keeps no escape of its own");
        Expect.True(layout["Exits"] is not null && layout["Items"] is not null, "the layout's other parts are as they were");
        var escape = new LaidEscape();
        escape.Deserialize(((Rebirth.Json.JsonText)((Rebirth.Json.JsonObject)layout["Added"]!)[LaidEscape.Part]!).Value);
        Expect.True(escape.RecordsAsItBegins.SequenceEqual(["a", "b"]));
        Expect.False(escape.StationsSave);
        Expect.True(escape.BeamAlsoCarries.SequenceEqual(["bomb"]));
        Expect.Equal(6000, escape.Time!.Value);

        // A save whose layout kept none is as it was.
        const string None = """{ "Facts": [], "Layout": { "Exits": {}, "Items": {} }, "Room": "rooms/crateria/parlor.room" }""";
        Expect.Equal(None, EarlierVersions.Save(None));
    }

    [Check]
    public void ASaveFromBeforeSettingsWereSharedKeepsItsDifficultyAndEscapeTimeAsFacts()
    {
        string folder = Path.Combine(Path.GetTempPath(), "rebirth-earlier-saves-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            // A save of v1.2.0 to before v2.0.0: its own settings, its difficulty and its world's escape time among them,
            // and its room by the scene it was then.
            File.WriteAllText(Path.Combine(folder, "slot1.json"), """
                {
                  "Facts": ["one"], "Explored": [], "PlayUpdates": 12, "Owned": [], "SwitchedOn": [],
                  "Amounts": { "energy": 55 }, "Capacities": { "energy": 99 },
                  "Room": "res://game/rooms/crateria/parlor.tscn", "EntryPoint": "Save",
                  "Settings": { "hard_mode": "true", "zebes_escape_time": "12345", "lights": "false" }
                }
                """);
            var saves = new SaveFile(folder, 3) { FromEarlier = EarlierVersions.Save };
            SaveData read = saves.Read(1);
            Expect.True(read.Facts.SequenceEqual(["one", HardModeRules.Fact, Escape.ZebesTimeFact(12345)]), string.Join(", ", read.Facts));
            Expect.True(HardModeRules.IsOn(read), "a game saved on Hard then is on Hard");
            Expect.Equal("rooms/crateria/parlor.room", read.Room);
            Expect.Equal(55, read.Amounts["energy"]);
            Expect.Equal(12L, read.PlayUpdates);

            // A save that kept neither is read as it is, with nothing recorded.
            File.WriteAllText(Path.Combine(folder, "slot2.json"), """
                {
                  "Facts": ["one"], "Explored": [], "PlayUpdates": 3, "Owned": [], "SwitchedOn": [], "Amounts": {}, "Capacities": {},
                  "Room": "rooms/crateria/parlor.room", "EntryPoint": "Save", "Settings": { "lights": "false" }
                }
                """);
            Expect.True(saves.Read(2).Facts.SequenceEqual(["one"]));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
