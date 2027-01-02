using Engine.Content;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Effects;
using Engine.World.Objects;
using Game.Objects;
using Game.Rooms;
using Godot;

namespace Game.Tests.Rooms;

/// <summary>Checks of what the things a room's file places lay beside themselves (<see cref="Game.Rooms.RoomLaying"/>). That a room's outline has it as the room does is <see cref="RoomFileChecks"/>'s.</summary>
public sealed class RoomLayingChecks
{
    /// <summary>
    /// Each save station of the game has the place a game saved at it resumes at laid as the last thing of its room but for the
    /// ways out, at its middle and with the view at the room's top left, there always: also in the Wrecked Ship, whose station is not (#5492).
    /// </summary>
    [Check]
    public void ASaveStationLaysThePlaceItsGamesResumeAt()
    {
        int stations = 0;
        foreach ((string path, Room room) in Rooms())
        {
            foreach (SaveStation station in room.GetChildren().OfType<SaveStation>())
            {
                stations++;
                var resumes = (EntryPoint)room.GetChildren().Last(child => child is not RoomExit);
                Expect.Equal(station.ResumesAt, resumes.Name.ToString(), path);
                Expect.Equal(((Node2D)station).Position + new Vector2(8, 24), resumes.Position, path);
                Expect.True(resumes.PlacesView && resumes.ViewAt == Vector2I.Zero, path);
            }
        }

        Expect.Equal(19, stations);
    }

    /// <summary>
    /// Each elevator of the game has the door of its shaft laid at the end of the room it goes to, among the room's doors by its
    /// name, and leading to a room whose elevator's door leads back; and the place play begins at on it laid as the last thing of
    /// the room, over the blocks it rests on, with the view on its screen (#5489).
    /// </summary>
    [Check]
    public void AnElevatorLaysTheDoorOfItsShaftAndThePlacePlayBeginsAt()
    {
        var leads = new Dictionary<ExitRef, ExitRef>();
        foreach ((string path, Room room) in Rooms())
        {
            foreach (Elevator elevator in room.GetChildren().OfType<Elevator>())
            {
                Vector2 at = ((Node2D)elevator).Position;
                Door door = room.GetNode<Door>(elevator.WayOut);
                leads.Add(new ExitRef(path, door.Name), new ExitRef(door.LeadsToRoom, door.LeadsToExit));
                Expect.Equal(elevator.GoesDown ? Door.Way.Down : Door.Way.Up, door.Travel, path);
                Expect.Equal(new Vector2(at.X - 16, elevator.GoesDown ? elevator.ArrivesAtY - 80 : 0), door.Position, path);
                Expect.Equal(new Vector2I(32, 16), door.Size, path);
                Expect.Equal(new Vector2I(16, elevator.GoesDown ? -24 : 40), door.ArrivalOffset, path);
                string[] ways = [.. room.GetChildren().OfType<Door>().Select(way => way.Name.ToString())];
                Expect.Equal(string.Join(" ", ways.Order(StringComparer.Ordinal)), string.Join(" ", ways), path);

                var begins = room.GetChild<EntryPoint>(room.GetChildCount() - 1);
                Expect.Equal(elevator.BeginsAt, begins.Name.ToString(), path);
                Expect.Equal(new Vector2(at.X, elevator.RestsOn.Position.Y - 24), begins.Position, path);
                Expect.True(begins.PlacesView && new Rect2(begins.ViewAt, new Vector2(256, 256)).HasPoint(begins.Position), path);
            }
        }

        Expect.Equal(14, leads.Count);
        foreach ((ExitRef door, ExitRef to) in leads)
            Expect.Equal(door, leads[to]);
    }

    /// <summary>
    /// Each item of the game in a Chozo ball has the ball laid straight after it, the item at its middle: 23 of them, and in the
    /// Bowling Alley and the Gravity Suit's room, where the item may be there without its ball, the ball by a condition of its
    /// own (#5494).
    /// </summary>
    [Check]
    public void AnItemInABallLaysTheBall()
    {
        var alone = new List<string>();
        int balls = 0;
        foreach ((string path, Room room) in Rooms())
        {
            foreach (PlacedItem item in room.GetChildren().OfType<PlacedItem>().Where(item => item.InBall))
            {
                balls++;
                Barrier ball = room.GetChild<Barrier>(item.GetIndex() + 1);
                Expect.Equal("objects/item_shell.json", ball.DataFile, path);
                Expect.Equal(((Node2D)item).Position - new Vector2(8, 8), ((Node2D)ball).Position, path);
                Condition there = ball.PresentWhen!;
                Condition notTaken = there.Kind == ConditionKind.All ? there.Parts[1] : there;
                Expect.Equal(ConditionKind.None, notTaken.Kind, path);
                Expect.Equal(item.RememberedAs, notTaken.Parts[0].About, path);
                if (item.BallWhen is not null)
                    alone.Add(path);
            }
        }

        Expect.Equal(23, balls);
        Expect.Equal("rooms/wrecked_ship/bowling_alley.room rooms/wrecked_ship/gravity_suit.room", string.Join(" ", alone.Order(StringComparer.Ordinal)));
    }

    /// <summary>
    /// Each gate of the game has its switch laid straight after it, at its own place, of the colour and on the side the gate
    /// says, never opening and telling that gate to open or shut: 11 of them (#5490).
    /// </summary>
    [Check]
    public void AGateLaysItsSwitch()
    {
        var gates = new List<string>();
        foreach ((string path, Room room) in Rooms())
        {
            foreach (Gate gate in room.GetChildren().OfType<Gate>())
            {
                GateSwitch laid = room.GetChild<GateSwitch>(gate.GetIndex() + 1);
                Expect.Equal(RoomLaying.Numbered("GateSwitch", gate), laid.Name.ToString(), path);
                Expect.Equal(((Node2D)gate).Position, ((Node2D)laid).Position, path);
                Expect.True(laid is { ComesBack: Barrier.ComesBackWhen.AtOnce, TellsWhat: "toggle" } && laid.PresentWhen == gate.PresentWhen, path);
                Expect.True(laid.GetNode(laid.TellsWhenOpened.Single()) == gate, path);
                gates.Add($"{Path.GetFileNameWithoutExtension(path)} {laid.Colour} {laid.Side}".ToLowerInvariant());
                Expect.Equal("objects/gate_switch.json", laid.DataFile, path);
            }
        }

        Expect.Equal(string.Join("\n",
            "caterpillar green right",
            "crab_tunnel green left",
            "crocomire_escape green right",
            "double_chamber blue left",
            "east_tunnel green right",
            "fast_ripper green left",
            "grapple_tutorial3 green left",
            "green_hill_zone blue left",
            "kronic_boost blue left",
            "pink_brinstar_hoppers blue right",
            "upper_norfair_farming blue left"), string.Join("\n", gates.Order(StringComparer.Ordinal)));
    }

    /// <summary>
    /// Each heat of the game's hot rooms, two in the four that are hot in two ways, has laid straight after it the shimmer's
    /// place, what burns Samus and the four pulses of colour in order, and a glow after the surroundings that goes by those four,
    /// all under its own condition (#5488).
    /// </summary>
    [Check]
    public void AHeatLaysAllThatAHotRoomHas()
    {
        string[] pulses = ["norfair_foreground_and_heat_phase", "norfair_green_foreground_heat_glow", "norfair_purple_foreground_heat_glow", "norfair_dark_foreground_heat_glow"];
        int heats = 0, rooms = 0;
        foreach ((string path, Room room) in Rooms())
        {
            RoomHeat[] here = [.. room.GetChildren().OfType<RoomHeat>()];
            heats += here.Length;
            rooms += here.Length > 0 ? 1 : 0;
            foreach (RoomHeat heat in here)
            {
                int at = heat.GetIndex();
                Room.OnlyLookPlace shimmer = room.OnlyLooks.Single(look => look.Name == RoomLaying.Numbered("HeatShimmer", heat));
                Expect.Equal("heat_shimmer", shimmer.LookName, path);
                OverlayEffect burns = room.GetChild<OverlayEffect>(at + 1);
                Expect.Equal(burns.Name.ToString(), shimmer.Following[0], path);
                Expect.True(burns is { EffectName: "heat", DamageHundredths: 25, AmongColours: true }, path);
                ColourEffect[] colours = [.. Enumerable.Range(at + 2, 4).Select(index => room.GetChild<ColourEffect>(index))];
                Expect.Equal(string.Join(" ", pulses), string.Join(" ", colours.Select(colour => colour.EffectName)), path);
                HeatGlow glow = room.GetNode<HeatGlow>(RoomLaying.Numbered("HeatGlow", heat));
                Expect.True(glow.GetIndex() > at + 5, path);
                Expect.Equal(string.Join(" ", colours.Select(colour => $"../{colour.Name}")), string.Join(" ", glow.GlowsWith.Select(each => each.ToString())), path);
                Condition?[] conditions = [shimmer.PresentWhen, burns.PresentWhen, glow.PresentWhen, .. colours.Select(colour => colour.PresentWhen)];
                Expect.True(conditions.All(when => when == heat.PresentWhen), path);
            }
        }

        Expect.Equal((48, 52), (rooms, heats));
    }

    /// <summary>
    /// Each liquid of the game's rooms is asked for a look, and has laid what it is asked for and nothing else, under its own condition: the looks given
    /// their places, those of lava and acid of the liquid that lays them, the waves beside it, and the quake and the bubbling
    /// after the room's surroundings, the quake first (#5493).
    /// </summary>
    [Check]
    public void ALiquidLaysWhatItIsAskedFor()
    {
        var laid = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach ((string path, Room room) in Rooms())
        {
            foreach (RoomLiquid liquid in room.GetChildren().OfType<RoomLiquid>())
            {
                Expect.True(liquid.WaterLook || liquid.BoilingLook, $"{liquid.Name} of {path} has a look in depth");
                string Named(string name) => RoomLaying.Numbered(name, liquid);
                T? Laid<T>(string name, bool asked)
                    where T : Node, IPlaced
                {
                    T? found = room.GetNodeOrNull<T>(Named(name));
                    Expect.True(!asked || (found is not null && found.PresentWhen == liquid.PresentWhen), $"{Named(name)} of {path}");
                    laid[name] = laid.GetValueOrDefault(name) + (asked ? 1 : 0);
                    return asked ? found : null;
                }

                foreach ((string name, string look, bool asked) in new[] { ("WaterLook", "real_water", liquid.WaterLook), ("BoilingLook", "boiling_liquid", liquid.BoilingLook) })
                {
                    if (!asked)
                        continue;
                    Room.OnlyLookPlace place = room.OnlyLooks.Single(each => each.Name == Named(name));
                    Expect.True(place.LookName == look && place.PresentWhen == liquid.PresentWhen, $"{Named(name)} of {path}");
                    laid[name] = laid.GetValueOrDefault(name) + 1;
                }

                BackdropWaveEffect? wave = Laid<BackdropWaveEffect>("BackdropWave", liquid.WavesBackdrop);
                Expect.True(wave is null || wave.GetIndex() == liquid.GetIndex() + 1, path);
                RisingLiquidQuake? quake = Laid<RisingLiquidQuake>("LiquidQuake", liquid.Quakes != RoomLiquid.Quake.None);
                Expect.True(quake is null || quake.Silent == (liquid.Quakes == RoomLiquid.Quake.Silent), path);
                LavaBubbling? bubbling = Laid<LavaBubbling>("LavaBubbling", liquid.Bubbles);
                Expect.True(quake is null || bubbling is null || bubbling.GetIndex() == quake.GetIndex() + 1, path);
            }
        }

        Expect.Equal("BackdropWave 45, BoilingLook 55, LavaBubbling 24, LiquidQuake 19, WaterLook 62",
            string.Join(", ", laid.OrderBy(each => each.Key, StringComparer.Ordinal).Select(each => $"{each.Key} {each.Value}")));
    }

    /// <summary>
    /// In the escape's last room and in Climb the quake of the rising acid is laid before the escape, so that it plays first on each
    /// update and the escape's own shaking is given over its. In Climb the trigger past the shaft's wall,
    /// given between the two, is what the quake is laid before (#5493).
    /// </summary>
    [Check]
    public void WhereAcidRisesInTheEscapeItsQuakeIsLaidBeforeTheEscape()
    {
        var found = new List<string>();
        foreach ((string path, Room room) in Rooms())
        {
            if (path is not ("rooms/crateria/climb.room" or "rooms/crateria/bomb_torizo.room" or "rooms/tourian/tourian_escape4.room"))
                continue;
            found.Add(path);
            int escape = room.GetNode<EscapeRoom>("Escape").GetIndex();
            Expect.True(room.GetChildren().OfType<RisingLiquidQuake>().All(quake => quake.GetIndex() < escape), path);
        }

        Expect.Equal(3, found.Count);
    }

    /// <summary>
    /// Each door of the game has its way out laid, at the doorway, passed the other way than the door faces and leading where the
    /// door does; and what shuts it, straight after it in order, or after the thing it names: a standard door's caps, each by its
    /// name, facing the door's way and tied to its way out where it closes behind whoever comes in, or none where it says so; and the
    /// sliding door of one of the Ceres station (#4531).
    /// </summary>
    [Check]
    public void ADoorLaysItsWayOutAndWhatShutsIt()
    {
        var doors = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach ((string path, Room room) in Rooms())
        {
            foreach (RoomDoor door in room.GetChildren().OfType<RoomDoor>())
            {
                string which = $"{door.Name} of {path}";
                Door way = room.GetNode<Door>(door.WayOut);
                Expect.Equal(door.Position, way.Position, which);
                Expect.Equal((door.LeadsToRoom, door.LeadsToExit), (way.LeadsToRoom, way.LeadsToExit), which);
                Expect.Equal(door.Facing switch { Door.Way.Left => Door.Way.Right, Door.Way.Right => Door.Way.Left, Door.Way.Up => Door.Way.Down, _ => Door.Way.Up }, way.Travel, which);
                string kind;
                if (door is StandardDoor standard)
                {
                    DoorCap[] caps = [.. standard.GetChildren().OfType<DoorCap>()];
                    Node before = door.WayOutBeside ? way : door;
                    for (int at = 0; at < caps.Length; at++)
                    {
                        Barrier cap = room.GetNode<Barrier>(caps[at].Name.ToString());
                        if (caps[at].After.Length > 0)
                            Expect.True(room.GetNode(caps[at].After).GetIndex() < cap.GetIndex(), which);
                        else
                        {
                            Expect.Equal(before.GetIndex() + 1, cap.GetIndex(), which);
                            before = cap;
                        }

                        Expect.Equal($"objects/door_cap_{caps[at].Colour}_{door.Facing}.json".ToLowerInvariant(), cap.DataFile, which);
                        Expect.Equal(caps[at].ClosesBehind ? door.WayOut : "", cap.ClosesBehindEntry, which);
                        Expect.Equal(caps[at].RememberedAs, cap.RememberedAs, which);
                        Expect.True(cap.PresentWhen == caps[at].PresentWhen && cap.HeldShutBy == caps[at].HeldShutBy && cap.HeldOpenBy == caps[at].HeldOpenBy, which);
                    }

                    kind = caps.Length switch { 0 => "no cap", 1 => "one cap", _ => "several caps" };
                }
                else
                {
                    var ceres = (CeresDoor)door;
                    Barrier sliding = room.GetChild<Barrier>(door.GetIndex() + 1);
                    Expect.Equal(ceres.SlidingDoor, sliding.Name.ToString(), which);
                    Expect.True(sliding is { TurnsWithEnemies: true, ClosesBehindEntry: "" }, which);
                    kind = "Ceres";
                }

                doors[kind] = doors.GetValueOrDefault(kind) + 1;
            }
        }

        // Ceres's twelve are the cartridge's ten and the two of the scanner's room off the stairs, its own and the stairs' into it.
        Expect.Equal("Ceres 12, no cap 12, one cap 508, several caps 24",
            string.Join(", ", doors.OrderBy(each => each.Key, StringComparer.Ordinal).Select(each => $"{each.Key} {each.Value}")));
    }

    /// <summary>
    /// A cap that names a thing of the room is laid straight after it, one laid so later coming after it, and one that names none
    /// straight after its door; and one that names a thing the room has not is refused (#4531).
    /// </summary>
    [Check]
    public void ACapIsLaidStraightAfterTheThingItNames()
    {
        var room = new Room();
        room.AddChild(new Node2D { Name = "Early" });
        room.AddChild(new Node2D { Name = "Late" });
        room.AddChild(DoorWith("Door", "Out", false, ("BlueCap", ""), ("GreyCap", "Early")));
        room.AddChild(DoorWith("Door2", "Out2", false, ("GreyCap2", "Early")));
        var lost = new Room();
        lost.AddChild(DoorWith("Door", "Out", false, ("BlueCap", "Nothing")));
        try
        {
            RoomLaying.LayIn(room, ProjectContent.Library());
            Expect.Equal("Early GreyCap GreyCap2 Late Door BlueCap Door2 Out Out2", string.Join(" ", room.GetChildren().Select(child => child.Name.ToString())));
            Expect.Throws<ContentException>(() => RoomLaying.LayIn(lost, ProjectContent.Library()));
        }
        finally
        {
            room.Free();
            lost.Free();
        }
    }

    /// <summary>A door that says so lays its way out straight after itself, wherever its name comes among the room's ways out (#4531).</summary>
    [Check]
    public void AWayOutLaidBesideItsDoorStandsWhereTheDoorDoes()
    {
        var room = new Room();
        room.AddChild(DoorWith("Door", "Zenith", true, ("BlueCap", "Last")));
        room.AddChild(new Door { Name = "Middle" });
        room.AddChild(new Node2D { Name = "Last" });
        try
        {
            RoomLaying.LayIn(room, ProjectContent.Library());
            Expect.Equal("Door Zenith Middle Last BlueCap", string.Join(" ", room.GetChildren().Select(child => child.Name.ToString())));
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>A standard door with blue caps, in no room.</summary>
    /// <param name="name">What the room calls it.</param>
    /// <param name="wayOut">What its way out is called.</param>
    /// <param name="beside">Whether it lays that beside itself.</param>
    /// <param name="caps">Each cap's name, and the thing it comes after; empty for none.</param>
    private static StandardDoor DoorWith(string name, string wayOut, bool beside, params (string Name, string After)[] caps)
    {
        var door = new StandardDoor { Name = name, WayOut = wayOut, WayOutBeside = beside };
        foreach ((string cap, string after) in caps)
            door.AddChild(new DoorCap { Name = cap, After = after });
        return door;
    }

    /// <summary>A standard door with no cap that does not say so is refused, and so is one that says so and has one.</summary>
    [Check]
    public void AStandardDoorSaysWhetherItHasACap()
    {
        var silent = new StandardDoor { Name = "Silent", WayOut = "Out" };
        var both = new StandardDoor { Name = "Both", WayOut = "Out", NoCap = true };
        both.AddChild(new DoorCap { Name = "BlueCap" });
        try
        {
            Expect.Throws<LayingException>(() => _ = silent.Lays(ProjectContent.Library()).ToList());
            Expect.Throws<LayingException>(() => _ = both.Lays(ProjectContent.Library()).ToList());
        }
        finally
        {
            silent.Free();
            both.Free();
        }
    }

    /// <summary>A room whose file places a thing by the name of one that another of its things lays is refused, and the thing named.</summary>
    [Check]
    public void AThingLaidUnderANameTheRoomHasIsRefused()
    {
        var room = new Room();
        room.AddChild(new EntryPoint { Name = "Twice" });
        room.AddChild(new SaveStation { Name = "SaveStation", ResumesAt = "Twice" });
        try
        {
            Expect.Throws<ContentException>(() => RoomLaying.LayIn(room, ProjectContent.Library()));
        }
        finally
        {
            room.Free();
        }
    }

    /// <summary>Every room of the game, by its file, as the game makes it; each is let go of as the next is asked for.</summary>
    private static IEnumerable<(string Path, Room Room)> Rooms()
    {
        ContentLibrary content = ProjectContent.Library();
        Engine.Core.GameDefinition game = ProjectDefinition.Loaded;
        foreach (string path in game.RoomsIn(content))
        {
            Room room = game.CreateRoom(path, content);
            yield return (path, room);
            room.Free();
        }
    }
}
