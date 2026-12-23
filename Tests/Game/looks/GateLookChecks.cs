using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Engine.World.Objects;
using Game.Objects;
using Game.Tests.Glitches;
using Godot;

namespace Game.Tests.Looks;

/// <summary>How the downward gates and their switches are drawn: each part one picture, on whichever side it stands.</summary>
public sealed class GateLookChecks
{
    /// <summary>A gate with its switch on its left, and one with it on its right, both blue: the room, and where Samus stands clear of it.</summary>
    private static readonly (string Room, PixelPosition Stands, bool OnRight)[] Gates =
    [
        ("rooms/norfair/kronic_boost.room", PixelPosition.FromWhole(140, 379), false),
        ("rooms/brinstar/pink_brinstar_hoppers.room", PixelPosition.FromWhole(85, 80), true),
    ];

    /// <summary>
    /// A colour of switch is one picture, shown as it is on the gate's left and mirrored on its right (#5509), and lies
    /// there within its block.
    /// </summary>
    [Check]
    public void ASwitchIsOnePictureMirroredOnTheGatesRight()
    {
        foreach ((string path, PixelPosition stands, bool onRight) in Gates)
        {
            using var play = new GlitchPlay(path, stands, onRight ? Facing.Right : Facing.Left);
            play.Step();
            var visual = play.Room.GetNode<Barrier>("GateSwitch").GetNode<ActorVisual>("Visual");
            Expect.Equal("switch_blue.png", visual.Picture[(visual.Picture.LastIndexOf('/') + 1)..], path);
            Expect.Equal(!onRight, visual.ShownName == visual.Picture, $"whether the picture is shown as it is in {path}");
            Expect.Equal(new Vector2I(onRight ? 24 : -16, 0), visual.ShownOffset + (Vector2I)visual.Position, path);
            Expect.Equal(new Vector2(8, 16), visual.ShownPicture!.GetSize(), path);
            Expect.True(visual.HasFront && visual.ShownEmission is not null, $"it is drawn in front and glows, in {path}");
        }
    }

    /// <summary>
    /// A switch of each colour on each side is one definition (#5490): what sets it off and the sound of a shot it turns away
    /// are its colour's, a yellow one's by its side too, and its solid and its hurtbox are the block on its side of the gate.
    /// </summary>
    [Check]
    public void ASwitchIsWhatItsColourAndSideSay()
    {
        PixelPosition stood = PixelPosition.FromWhole(140, 360);
        (Dictionary<string, object> floorTile, Func<int, int, char?> floor) = Captures.StandingFloor(stood);
        var shown = new List<string>();
        foreach (Gate.Colour colour in Enum.GetValues<Gate.Colour>())
        {
            foreach (Facing side in new[] { Facing.Left, Facing.Right })
            {
                var room = new GlitchRoom($"gate_switch_{colour}_{side}".ToLowerInvariant(), [.. Enumerable.Range(0, 32).Select(row =>
                    string.Concat(Enumerable.Range(0, 16).Select(column => floor(column, row) ?? '.')))])
                {
                    Graphics = "heated_norfair",
                    Tiles = new Dictionary<char, Dictionary<string, object>> { ['f'] = floorTile },
                    Furnishing = () =>
                    {
                        var placed = ResourceLoader.Load<PackedScene>("res://game/objects/gate/gate_switch.tscn").Instantiate<GateSwitch>();
                        (placed.Name, placed.Position) = ("GateSwitch", PixelPosition.FromWhole(112, 320));
                        (placed.Colour, placed.Side, placed.ComesBack) = (colour, side, Barrier.ComesBackWhen.AtOnce);
                        return [placed];
                    },
                };
                using var play = new GlitchPlay(room, stood, Facing.Left);
                play.Step();
                GateSwitch made = play.Room.GetNode<GateSwitch>("GateSwitch");
                foreach (string part in new[] { "Solid", "Hurtbox" })
                    Expect.Equal(new PixelRect(side == Facing.Right ? 16 : -16, 0, 16, 16), made.GetNode<Collider>(part).Rect, $"{part} of {colour} {side}");
                Expect.True(made.GetNode<ActorVisual>("Visual").Picture.EndsWith($"/switch_{colour}.png".ToLowerInvariant(), StringComparison.Ordinal), $"the picture of {colour} {side}");
                shown.Add($"{colour} {side}: {string.Join(" ", made.DamagedBy.Keys.Order(StringComparer.Ordinal))} / {made.RefusedSound}".ToLowerInvariant());
            }
        }

        Expect.Equal(string.Join("\n",
            "blue left: beam bomb grapple missile super_missile / ",
            "blue right: beam bomb grapple missile super_missile / ",
            "red left: missile super_missile / enemy_dud_shot",
            "red right: missile super_missile / enemy_dud_shot",
            "green left: escape_beam super_missile / enemy_dud_shot",
            "green right: escape_beam super_missile / enemy_dud_shot",
            "yellow left: power_bomb / enemy_dud_shot",
            "yellow right: beam bomb grapple missile super_missile / enemy_dud_shot"), string.Join("\n", shown));
    }

    /// <summary>
    /// A gate is one housing and one column that slides (#5499): every step of its timelines shows the housing, its lamp lit
    /// only while the gate moves, and as much of the column as hangs below or behind it, whose foot rises and sinks a pixel
    /// an update.
    /// </summary>
    [Check]
    public void AGatesColumnIsOnePictureThatSlides()
    {
        const string housings = "objects/gate/{colouring:gate_housing}/", column = "objects/gate/column.png";
        BarrierValues values = ContentLibrary.ForProject().Data<BarrierValues>("objects/gate.json");
        string Shows(string timeline) => string.Join(" ", FrameTimeline.From(values.Timelines![timeline]).Steps.Select(step =>
        {
            IReadOnlyList<TimelinePiece> pieces = step.Pieces!;
            Expect.True(pieces.Count is 1 or 2, $"a housing, and a column or none, in {timeline}");
            string housing = pieces[0].Picture == housings + "housing.png" ? "dark" : pieces[0].Picture == housings + "housing_lit.png" ? "lit" : pieces[0].Picture;
            if (pieces.Count == 1)
                return $"{housing}:0x{step.Updates}";
            Expect.Equal(column, pieces[1].Picture, timeline);
            // The piece shown is cut at the column's top alone, whose foot is its 64th row: so the foot lies as far below
            // the housing's block as the piece's top does, and what is left of the column below the cut.
            return $"{housing}:{pieces[1].At.Y + 64 - pieces[1].From!.Value.Y - 16}x{step.Updates}";
        }));
        Expect.Equal("dark:64x1", Shows("closed"));
        Expect.Equal("dark:0x1", Shows("open"));
        Expect.Equal(string.Join(" ", Enumerable.Range(1, 63).Reverse().Select(foot => $"lit:{foot}x1").Append("lit:0x9")), Shows("opening"));
        Expect.Equal(string.Join(" ", Enumerable.Range(1, 63).Select(foot => $"lit:{foot}x1").Prepend("dark:0x16").Append("lit:64x9")), Shows("closing"));
    }

    /// <summary>
    /// A gate's housing and its switches are one picture for each colouring the sets of graphics draw them in, not one for
    /// each set (#5514).
    /// </summary>
    [Check]
    public void AGateIsOnePictureForEachColouringOfIt()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        string housing = content.Data<BarrierValues>("objects/gate.json").Timelines!["closed"].Steps[0].Pieces![0].Picture!;
        string Switch(string colour) => content.Data<GateSwitchValues>("objects/gate_switch.json").Timelines![colour].Steps[0].Picture!;
        string Shown(string graphics) => string.Join(" ", new[] { housing, Switch("blue"), Switch("red"), Switch("green"), Switch("yellow") }
            .Select(picture => content.DrawnWith(graphics).Named(picture)["objects/gate/".Length..].Split('/')[0]));
        Expect.Equal("brinstar brinstar green_blue_brinstar plain brinstar", Shown("green_blue_brinstar"));
        Expect.Equal("brinstar brinstar red_brinstar_kraid plain brinstar", Shown("red_brinstar_kraid"));
        Expect.Equal("heated_norfair norfair norfair plain heated_norfair", Shown("heated_norfair"));
        Expect.Equal("unheated_norfair norfair norfair plain unheated_norfair", Shown("unheated_norfair"));
        Expect.Equal("sandless_maridia sandless_maridia sandless_maridia plain sandless_maridia", Shown("sandless_maridia"));
    }

    /// <summary>
    /// A gate's housing reaches out over the near half of its switch's block, on whichever side that is, and its lamp gives
    /// off light only while its column moves.
    /// </summary>
    [Check]
    public void AGatesHousingReachesToItsSwitchAndItsLampLightsAsItMoves()
    {
        foreach ((string path, PixelPosition stands, bool onRight) in Gates)
        {
            using var play = new GlitchPlay(path, stands, onRight ? Facing.Right : Facing.Left);
            play.Step();
            play.Step();
            Gate gate = play.Room.GetNode<Gate>("Gate");
            var visual = gate.GetNode<ActorVisual>("Visual");
            Expect.Equal(onRight ? PictureTurn.FlipX : PictureTurn.None, visual.Turned, path);
            // Shut, it is eight pixels of housing toward the switch, the column's sixteen, and one clear on the other side.
            Expect.Equal(new Vector2I(onRight ? -1 : -8, 0), visual.ShownOffset + (Vector2I)visual.Position, path);
            Expect.Equal(new Vector2(25, 80), visual.ShownPicture!.GetSize(), path);
            Expect.True(visual.HasFront, $"its housing is drawn in front, in {path}");
            Expect.True(gate.IsDark && visual.ShownEmission is null, $"its lamp is dark while it rests shut, in {path}");

            gate.Triggered("toggle");
            play.Step();
            play.Step();
            Expect.True(!gate.IsDark && visual.ShownEmission is not null, $"its lamp lights the room as it opens, in {path}");
        }
    }
}
