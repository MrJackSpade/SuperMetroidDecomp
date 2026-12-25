using Engine.Actors;
using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Tests.Randomizer;

/// <summary>
/// The game played from a layout of the world that is not the cartridge's, made here: doors joined to others, of another colour
/// or leading nowhere, and rooms come into by ways the cartridge has nobody come in by. What a mod lays is that mod's to check.
/// </summary>
public sealed class LaidWorldChecks
{
    /// <summary>The game alone gives no way to play besides its own: those are mods' (#5242).</summary>
    [Check]
    public void TheGameAloneGivesNoOtherWayToPlay() => Expect.False(Menus.WaysToPlayMode.AreIn(ContentLibrary.ForProject()));

    /// <summary>
    /// A door the world's layout joins to another than its scenes do carries Samus there: Main Hall's door to the Acid
    /// Statue room, joined to a door of Brinstar that Samus leaves by going right, brings her into that door's room at
    /// that door, the passage taking what it knows of the door from the door she arrives at.
    /// </summary>
    [Check]
    public void ADoorJoinedAnewCarriesSamusToTheDoorTheLayoutJoinsItTo()
    {
        using var play = new GlitchPlay("rooms/norfair/main_hall.room", PixelPosition.FromWhole(8, 648), Facing.Right, (0, 512));
        WorldIndex index = play.Session.WorldIndex;
        var hall = new ExitRef("rooms/norfair/main_hall.room", "ToAcidStatue");
        ExitRef statue = index.Exit(hall).LeadsTo ?? throw new CheckFailedException("Main Hall's door leads nowhere.");
        AuthoredDoor other = index.Exits.OfType<AuthoredDoor>()
            .Where(door => door.Travel == Door.Way.Right && door.SamusStep > 0 && door.LeadsTo is { } to && index.Exit(to).LeadsTo == door.Ref
                && index.PlaceOf(door.Ref.Room).Area == "brinstar" && index.PlaceOf(to.Room).Area == "brinstar")
            .OrderBy(door => door.Ref.Written, StringComparer.Ordinal).First();
        ExitRef otherTo = other.LeadsTo!.Value;
        var leads = new Dictionary<ExitRef, ExitRef?>(index.Authored.Leads)
        {
            [hall] = other.Ref, [other.Ref] = hall, [statue] = otherTo, [otherTo] = statue,
        };
        play.Session.UseLayout(index.Laid(leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Vector2I>()));

        Samus samus = play.Samus;
        samus.ChangeState(new RunningState());
        GameAction[] held = [GameAction.Left, GameAction.Right];
        for (int update = 0; update < 500 && !(play.Session.Mode is Engine.Core.PlayingMode playing && playing.Room.SceneFilePath == other.Ref.Room); update++)
            play.Step(held);
        Expect.Equal(other.Ref.Room, play.Room.SceneFilePath);
        PixelRect doorway = play.Room.Exits.Single(exit => exit.Name == other.Ref.Exit).Area;
        Expect.True(Math.Abs(samus.Position.X.Whole - doorway.Left) < 64, $"she comes in by {other.Ref}, at {samus.Position} beside its doorway {doorway}");
    }

    /// <summary>
    /// In a randomizer game Samus comes into Spore Spawn's room from above while he lives, is in view there, and goes
    /// back out by the door she came in by, as Map Rando has it, whose patch lets go the camera the cartridge holds down
    /// on his chamber: held there she was out of sight, and her shots, gone as they left the view, opened no door.
    /// </summary>
    [Check]
    public void SamusComesIntoSporeSpawnsRoomFromAboveWhileHeLivesAndGoesBackOut()
    {
        const string above = "rooms/brinstar/spore_spawn_super.room", room = "rooms/brinstar/spore_spawn.room";
        using var play = new GlitchPlay(above, PixelPosition.FromWhole(64, 139), Facing.Left);
        play.Session.Progress.Record(Data.StoryEvents.AllItemsSpawn);
        Expect.True(GoesThrough(GameAction.Left, room), "she comes into Spore Spawn's room from above");
        play.Steps(120);
        Expect.True(play.Session.Camera.View.Overlaps(play.Samus.BodyRect), $"she is in view: at {play.Samus.Position}, the view {play.Session.Camera.View}");
        Expect.True(GoesThrough(GameAction.Right, above), $"she goes back out by the door she came in by, not held at {play.Samus.Position}");

        // Shoots the door's cap and runs through the doorway.
        bool GoesThrough(GameAction way, string to)
        {
            for (int update = 0; update < 600; update++)
            {
                if (play.Session.Mode is Engine.Core.PlayingMode playing && playing.Room.SceneFilePath == to)
                    return true;
                play.Step(update % 20 == 0 ? [way, GameAction.Attack] : [way]);
            }

            return false;
        }
    }

    /// <summary>
    /// In a randomizer game Samus is in view however she comes to a boss that lives: a map may bring her in by any door of
    /// its room, and Map Rando lets go the cameras the cartridge holds away from those it never has her come in by.
    /// </summary>
    [Check]
    public void SamusIsInViewComingInByAnyDoorOfABossesRoom()
    {
        string[] rooms =
        [
            "brinstar/kraid", "brinstar/spore_spawn", "crateria/bomb_torizo", "maridia/botwoon", "maridia/draygon", "norfair/crocomire",
            "norfair/golden_torizo", "norfair/ridley", "wrecked_ship/phantoon",
        ];
        var unseen = new List<string>();
        foreach (string name in rooms)
        {
            string room = $"rooms/{name}.room";
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 128), Facing.Right);
            play.Session.Progress.Record(Data.StoryEvents.AllItemsSpawn);
            foreach (AuthoredDoor door in play.Session.WorldIndex.Exits.OfType<AuthoredDoor>().Where(door => door.Ref.Room == room))
            {
                play.RestartThrough(door.Ref.Exit, door.Travel == Door.Way.Right ? Facing.Left : Facing.Right);
                play.Steps(5);
                if (!play.Session.Camera.View.Overlaps(play.Samus.BodyRect))
                    unseen.Add($"{door.Ref} at {play.Samus.Position}, the view {play.Session.Camera.View}");
            }
        }

        Expect.Equal("", string.Join("; ", unseen));
    }

    /// <summary>
    /// An elevator whose door the world's layout leads nowhere stays at rest (#4941): in the Morph Ball Room, its shaft's
    /// door walled up, Samus stands on the elevator and presses up, as the owner did, and is not carried up into the
    /// walled shaft, where no door would ever take her out.
    /// </summary>
    [Check]
    public void AnElevatorWhoseDoorTheLayoutLeadsNowhereStaysAtRest()
    {
        const string room = "rooms/brinstar/morph_ball.room";
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(1360, 680), Facing.Right);
        WorldIndex index = play.Session.WorldIndex;
        var shaft = new ExitRef(room, "ToElevatorToBlueBrinstar");
        ExitRef above = index.Exit(shaft).LeadsTo ?? throw new CheckFailedException("The Morph Ball Room's elevator leads nowhere as authored.");
        var leads = new Dictionary<ExitRef, ExitRef?>(index.Authored.Leads) { [shaft] = null, [above] = null };
        play.Session.UseLayout(index.Laid(leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Vector2I>()));
        int restingY = play.RestingY(1408, 40);
        play.Restart(PixelPosition.FromWhole(1408, restingY), Facing.Right);
        play.Steps(20);
        for (int press = 0; press < 10; press++)
        {
            play.Step(GameAction.Up);
            play.Steps(5);
        }

        play.Steps(300);
        Samus samus = play.Samus;
        Expect.Equal(room, play.Room.SceneFilePath);
        Expect.False(samus.State is RidingElevatorState, $"she rides no elevator, in {samus.State.GetType().Name}");
        Expect.Equal(restingY, samus.Position.Y.Whole);
    }

    /// <summary>
    /// A door stands in its room as the world's layout says (#4956): the Landing Site's green door to the Crateria Tube,
    /// dealt red, is one red cap that missiles open; the Pit Room's grey one, dealt blue, is blue and held shut by nothing;
    /// and one opened from its other side is set up plain.
    /// </summary>
    [Check]
    public void ADoorStandsInItsRoomInTheColourItWasDealt()
    {
        const string site = "rooms/crateria/landing_site.room";
        var door = new ExitRef(site, "ToCrateriaTube");
        using var play = new GlitchPlay(site, PixelPosition.FromWhole(1152, 1160), Facing.Right, null);
        WorldIndex index = play.Session.WorldIndex;
        foreach (string colour in new[] { "red", "yellow", "blue" })
        {
            string file = $"objects/door_cap_{colour}_left.json", remembered = colour == "blue" ? "" : "door opened: a pair";
            play.Session.UseLayout(index.Laid(index.Authored.Leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Vector2I>(), null,
                new Dictionary<ExitRef, ExitHead> { [door] = new(file, remembered, "") }));
            play.Restart(PixelPosition.FromWhole(1152, 1160), Facing.Right);
            List<Engine.World.Objects.Barrier> caps = [.. play.Room.GetChildren().OfType<Engine.World.Objects.Barrier>().Where(cap => cap.ClosesBehindEntry == door.Exit)];
            Expect.Equal(1, caps.Count);
            Expect.Equal(file, caps[0].DataFile);
            Expect.Equal(remembered, caps[0].RememberedAs);
            Expect.False(caps[0].IsSealed);
        }
    }

    /// <summary>
    /// The door from Green Brinstar's main shaft to its own right half, dealt green, shows in each half that half's cap
    /// alone, though the two are one pair in one room; and the Crocomire Speedway's door to the save room, whose cap the
    /// cartridge has only as Samus comes in by it and two screens short of the door, stands beside the door (#4956).
    /// </summary>
    [Check]
    public void ADealtDoorsCapStandsAtItsDoorAndInItsOwnHalfOfTheRoom()
    {
        const string shaft = "rooms/brinstar/green_brinstar_main_shaft.room", speedway = "rooms/norfair/crocomire_speedway.room";
        var left = new ExitRef(shaft, "ToItsRightSide");
        var right = new ExitRef(shaft, "ToItsLeftSide");
        var save = new ExitRef(speedway, "ToCrocomireSave");
        using var play = new GlitchPlay(shaft, PixelPosition.FromWhole(128, 1900), Facing.Right, null);
        WorldIndex index = play.Session.WorldIndex;
        play.Session.UseLayout(index.Laid(index.Authored.Leads, index.Authored.Items, index.Authored.Places, new Dictionary<string, Vector2I>(), null, new Dictionary<ExitRef, ExitHead>
        {
            [left] = new("objects/door_cap_green_left.json", "door opened: halves", ""),
            [right] = new("objects/door_cap_green_right.json", "door opened: halves", ""),
            [save] = new("objects/door_cap_red_left.json", "door opened: save", ""),
        }));
        play.Restart(PixelPosition.FromWhole(128, 1900), Facing.Right);
        Expect.Equal("objects/door_cap_green_left.json at 224, 1888", CapsIn(play.Room, "green"));

        using var norfair = new GlitchPlay(speedway, PixelPosition.FromWhole(3200, 390), Facing.Right, null);
        norfair.Session.UseLayout(play.Session.Layout);
        norfair.Restart(PixelPosition.FromWhole(3200, 390), Facing.Right);
        Expect.Equal("objects/door_cap_red_left.json at 3296, 352", CapsIn(norfair.Room, "red_left"));

        static string CapsIn(Room room, string kind) => string.Join("; ", room.GetChildren().OfType<Engine.World.Objects.Barrier>()
            .Where(cap => cap.DataFile.StartsWith($"objects/door_cap_{kind}", StringComparison.Ordinal))
            .Select(cap => $"{cap.DataFile} at {cap.Position.X.Whole}, {cap.Position.Y.Whole}"));
    }
}
