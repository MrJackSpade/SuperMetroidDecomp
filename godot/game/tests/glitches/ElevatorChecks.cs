using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Godot;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// When an elevator takes her as the cartridge's does, glitches included: Classic's technique verifications, each
/// against the original CPU's records its capture keeps.
/// </summary>
public sealed class ElevatorChecks
{
    /// <summary>Where the probes' elevator stands: over the middle of the one block it rests on.</summary>
    private static readonly Vector2I ElevatorAt = new(136, 256);

    /// <summary>
    /// Samus standing, running, crouching or spin jumping on the floor beside or over an elevator's block, at each of 32
    /// places across it, on an even update or an odd one, with nothing pressed, the elevator's way pressed or the other
    /// way: the ride begins as on the original CPU, and a ride begun takes her over its middle, facing forward:
    /// Classic's elevator grab (#454, its native capture <c>elevator-grab-contact-454.zip</c>, 3,072 cases). The probe's
    /// room is 16 blocks by 32, its floor along row 16, the elevator's block in column 8 of it. The probe ran her
    /// contact with the floor and then the elevator's turn; the check plays the update in which the elevator's turn
    /// reads that contact. The probe read her height before her own movement in that update, which the check's update
    /// goes on to; her height through the ride is <see cref="AnElevatorsRideBeginsAsOnTheCartridge"/>'s.
    /// </summary>
    [Check]
    public void AnElevatorTakesHerAsOnTheCartridge()
    {
        string[] lines = Lines("elevator-grab-contact-454.zip", "elevator-grab-454-v2.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int up, int parity, int left, int kind, int x, int input, int status, int finalX) =
            (Column("up"), Column("parity"), Column("left"), Column("kind"), Column("x"), Column("input"),
             Column("status"), Column("finalX"));

        bool goesDown = false;
        GlitchRoom room = WithElevator(GlitchRoom.Open("elevator_grab", 16, 32, (_, row) => row == 16), () => goesDown);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(64, 235), Facing.Right);
        int cases = 0;
        foreach (string line in lines.Skip(1))
        {
            string[] cells = line.Split(',');
            goesDown = cells[up] == "0";
            bool facesLeft = cells[left] == "1";
            int kindOf = int.Parse(cells[kind]);
            GameAction way = goesDown ? GameAction.Down : GameAction.Up;
            GameAction[] pressed = cells[input] switch
            {
                "0" => [],
                "1" => [way],
                "2" => [way == GameAction.Up ? GameAction.Down : GameAction.Up],
                var other => throw new CheckFailedException($"The capture's input {other} is none the probe made."),
            };

            // A run is kept up by the way she runs held; every other pose stands on its own.
            GameAction[] held = kindOf == 1 ? [facesLeft ? GameAction.Left : GameAction.Right] : [];
            play.Restart(PixelPosition.FromWhole(64, 235), facesLeft ? Facing.Left : Facing.Right);
            Samus samus = play.Samus;
            samus.ChangeState(kindOf switch
            {
                0 => new StandingState(),
                1 => new RunningState(),
                2 => new CrouchingState(),
                3 => new SpinJumpingState(SpinJumpingState.Start.FromGround),
                _ => throw new CheckFailedException($"The capture's kind {kindOf} is none the probe made."),
            });
            samus.Position = PixelPosition.FromWhole(int.Parse(cells[x]), ElevatorAt.Y - samus.HalfHeight);
            samus.Velocity = PixelVelocity.Zero;
            play.HoldAlready(held);

            // Her contact is made as she moves, which follows the elevator's turn: on the update before the one whose
            // elevator's turn reads it. The probe's even or odd update is the one she makes it on.
            if (!MatchesParity(play, int.Parse(cells[parity])))
                play.Step(held);
            play.Step(held);
            play.Step([.. held, .. pressed]);

            bool begun = ElevatorJourney.Of(play.Session).Status == ElevatorJourney.Stage.Leaving;
            string Case() => string.Join(',', cells.Take(6));
            Expect.Equal(cells[status] == "0001", begun, $"case {Case()}: whether the ride began");
            if (begun)
            {
                Expect.Equal(cells[finalX], Hex(samus.Position.X.Whole), $"case {Case()}: her place across on the elevator");
                Expect.True(samus.State is RidingElevatorState, $"case {Case()}: she faces forward on the ride, in {samus.State.GetType().Name}");
            }

            cases++;
        }

        Expect.Equal(3072, cases, "the capture's cases");
    }

    /// <summary>
    /// Samus standing aiming diagonally up beside or over an elevator's block, or dropped onto the floor there from 16
    /// pixels up, or walking toward it for 8 updates, at each of 32 places, on even or odd updates, the elevator's way
    /// pressed every fourth update from one of seven delays: her place matches the original CPU's on every update of 24,
    /// or until the ride begins, and whether it has: Classic's elevator grab timeline (#454, its native capture
    /// <c>elevator-grab-timeline-454.zip</c>, 5,376 cases). The probe's room is 64 blocks by 192, its floor along row
    /// 16, the elevator's block in column 8 of it; the check's is 16 by 32, as far as anything of the probe's reaches in
    /// its 24 updates. Its cases are played in one play, restarted for each: each gives her all the probe gave. The check plays the input the probe recorded.
    /// </summary>
    [Check(SplitsCases = true)]
    public void AnElevatorsRideBeginsAsOnTheCartridge()
    {
        bool goesDownNow = false;
        GlitchRoom room = WithElevator(GlitchRoom.Open("elevator_ride", 16, 32, (_, row) => row == 16), () => goesDownNow);
        RunPositionMatrix("elevator-grab-timeline-454.zip", "elevator-grab-timeline-454-v3.csv", 5376,
            ["up", "parity", "left", "scenario", "start", "delay"], new CaptureRun(CasePlay.Restarted), (key, recorded) =>
            {
                (int parity, bool left, int scenario, int start) = (key[1], key[2] == 1, key[3], key[4]);
                goesDownNow = key[0] == 0;
                PixelPosition at = PixelPosition.FromWhole(start, scenario == 1 ? 219 : 235);
                return (room, at, left, (play, samus) =>
                {
                    // The probe equips the Morph Ball, as a press of Down while crouched asks.
                    samus.Inventory.Grant(Equipment.MorphBall);

                    // The probe's first update is even or odd as it says: an update first, away from the elevator,
                    // where the clock's turn is the other.
                    if (!MatchesParity(play, parity))
                    {
                        samus.Position = PixelPosition.FromWhole(start - 96, 235);
                        play.Step();
                        samus.ChangeState(new StandingState());
                        samus.Position = at;
                        samus.Velocity = PixelVelocity.Zero;
                    }
                }, (play, frame) => recorded.Held(frame));
            },
            ("status", samus => ElevatorJourney.Of(samus.Room.Session).Status == ElevatorJourney.Stage.Leaving ? "0001" : "0000"));
    }

    /// <summary>
    /// Whether the next update the play plays is even or odd as the probe's <paramref name="parity"/> is: the clock reads
    /// through an update the count of those before it.
    /// </summary>
    private static bool MatchesParity(GlitchPlay play, int parity) => play.Session.Clock.Updates % 2 == parity % 2;

    /// <summary>
    /// <paramref name="room"/> with the probes' elevator in it, resting on the block under its middle, taking Samus down
    /// when <paramref name="goesDown"/> says so as the room is entered.
    /// </summary>
    private static GlitchRoom WithElevator(GlitchRoom room, Func<bool> goesDown) => room with
    {
        Furnishing = () =>
        {
            var elevator = ResourceLoader.Load<PackedScene>("res://game/objects/elevator/elevator.tscn").Instantiate<Elevator>();
            elevator.Position = PixelPosition.FromWhole(ElevatorAt.X, ElevatorAt.Y);
            elevator.GoesDown = goesDown();
            elevator.TurnsWithEnemies = true;
            elevator.RestsOn = new Rect2I(ElevatorAt.X - 8, ElevatorAt.Y, 16, 16);
            return [elevator];
        },
    };
}
