using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The gates that slide down from their housings, and the switches beside them. A gate is a barrier that is only ever
/// told to open and shut; its switch is a barrier that never opens and tells it each time the right shot lands.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// How far a gate's housing reaches beyond its column toward its switch, in pixels: the cartridge draws that half of a
    /// block with the switch, whose own is the other half (#5499).
    /// </summary>
    private const int GateHousingReach = EngineRoomObjects.Block / 2;

    /// <summary>Where the lamp on a housing, a gate's or a shutter's, lies in the housing's own block, in pixels from its top left, its last pixel included.</summary>
    private const int LampLeft = 5, LampTop = 9, LampRight = 10, LampBottom = 12;

    /// <summary>The lamp's colours lit: amber, with a white heart.</summary>
    private static readonly int[] LampLit = [0xffb500, 0xffffff];

    /// <summary>The dark red the lamp is drawn in at rest.</summary>
    private const int LampDark = 0x632900;

    /// <summary>Whether <paramref name="path"/> is a picture of a gate's housing with its lamp lit.</summary>
    /// <param name="path">A path in the tree, of any file.</param>
    private static bool IsLitGateHousingPicture(string path) =>
        path.StartsWith("objects/gate/", StringComparison.Ordinal) && Path.GetFileName(path) == "housing_lit.png";

    /// <summary>
    /// Writes an emission map beside each picture of a gate's housing with its lamp lit (the experiment of #3999): the lamp,
    /// dark red at rest and lit amber while the column moves, gives off light only while lit (the owner's, 2026-11-30).
    /// The housing with its lamp dark has no map, so it does not glow.
    /// </summary>
    /// <exception cref="InvalidDataException">There is no such picture, or one shows no lit lamp where the lamp is taken to lie.</exception>
    private void WriteGateLampGlows()
    {
        string[] housings = [.. _tree.WrittenPaths.Where(IsLitGateHousingPicture)];
        if (housings.Length == 0)
            throw new InvalidDataException("No picture of a gate's housing has its lamp lit.");
        foreach (string picture in housings)
        {
            RgbaPixel[] pixels = _tree.ReadPicture(picture, out Extent16<ImagePixels> size);
            var emission = new RgbaPixel[pixels.Length];
            for (int down = LampTop; down <= LampBottom; down++)
            {
                for (int across = GateHousingReach + LampLeft; across <= GateHousingReach + LampRight; across++)
                {
                    RgbaPixel pixel = pixels[down * size.X + across];
                    if (pixel.A != 0 && LampLit.Contains((pixel.R << 16) | (pixel.G << 8) | pixel.B))
                        emission[down * size.X + across] = pixel;
                }
            }

            if (emission.All(pixel => pixel.A == 0))
                throw new InvalidDataException($"{picture} shows no lit lamp, where the lamp is taken to lie.");
            _tree.WriteMap(EngineAssetTree.EmissionPath(picture), size.X, size.Y, emission, PictureSource.Made("what of a gate's housing gives off light: its lamp, from its picture"));
        }
    }

    /// <summary>
    /// Writes the gate and its switch, their pictures for the sets of graphics of the rooms with a gate
    /// (#5514), once for each colouring those show it in (<see cref="BarrierColourings"/>). A switch is
    /// written for each of those whatever its colour: no room has a red or a yellow one, and a mod's room that gives a gate
    /// one finds its picture where the game's gates stand.
    /// </summary>
    /// <remarks>
    /// The old game draws the housing with the room's blocks and the column with a sprite that slides a pixel an update,
    /// behind the part of the housing that is drawn in front. Here the housing is one picture, with its lamp dark or lit,
    /// and the column another, and each step shows the two together, the column where it has slid to (#5499).
    /// </remarks>
    /// <exception cref="InvalidDataException">The cartridge draws a part of a gate otherwise than its one picture, shown where it is, does.</exception>
    private void WriteGates()
    {
        const string directory = AssetFamilyNames.RoomObjectDownwardGateVisualDirectoryName, folder = "objects/gate";
        const int block = EngineRoomObjects.Block;
        PlacedSets placed = SetsPlacing("a gate", setup => setup is DownwardGateSetup);

        const int way = (DownwardGateDefinitions.GateHeightInBlocks - 1) * block;
        if (DownwardGateDefinitions.ClosedPositionOffsetPixels != way)
            throw new InvalidDataException("A closed gate's column does not lie its whole way down, which the Godot gate's pictures take it to.");
        static bool BesideTheHousing(int across, int down) => across != 0;
        static bool AtItsTop(int across, int down) => (across, down) == (0, 0);
        const string housingsHalf = "blue-left-trigger", dark = "column-open", lit = "column-fully-lowered";
        static string FrameOf(DownwardGateImage image) =>
            (image.Draw is RoomObjectFrameDraw<DownwardGateDraw> framed
                ? framed.Frame
                : throw new InvalidDataException("A gate shows something that is not one of its own frames.")) switch
            {
                DownwardGateDraw.Open => dark,
                DownwardGateDraw.QuarterLowered => "column-quarter-lowered",
                DownwardGateDraw.HalfLowered => "column-half-lowered",
                DownwardGateDraw.ThreeQuartersLowered => "column-three-quarters-lowered",
                DownwardGateDraw.FullyLowered => lit,
                DownwardGateDraw.Closed => "column-closed",
                DownwardGateDraw draw => throw new InvalidDataException($"A gate shows {draw}, which is not a look of its column."),
            };

        // Whether every set the gate is pictured in draws a frame's top block, the housing, as it draws another's, turned.
        bool HousingIs(string frame, string other, PictureTurn turn = PictureTurn.None) =>
            placed.Rooms.Keys.All(set => RoomObjects.DrawsTurned(set, directory, frame, other, turn, AtItsTop));

        // The housing, drawn with its switch on its left: the half of it the cartridge draws with the switch, and its own
        // block. Clear pixels are left below it and on the side away from the switch, where its drawing ends in the open.
        string Housing(string frame, string name) => HousingIs(frame, frame, PictureTurn.FlipX)
            ? WriteBarrierPicture(folder, name, "gate_housing", placed.Rooms.Keys.ToDictionary(set => set, set => RoomObjects.DrawnPieced(
                set, directory, [(housingsHalf, BesideTheHousing, block - GateHousingReach, GateHousingReach), (frame, AtItsTop, 0, block)], SpriteMargin), StringComparer.Ordinal))
            : throw new InvalidDataException($"The housing of a gate in {frame} is not its own mirror image, which the Godot gate mirrors for a switch on its right.");
        string darkHousing = Housing(dark, "housing"), litHousing = Housing(lit, "housing-lit");
        string HousingOf(string frame) => HousingIs(frame, dark) ? darkHousing : HousingIs(frame, lit) ? litHousing
            : throw new InvalidDataException($"The housing of a gate in {frame} is neither the one with its lamp dark nor the one with it lit.");
        string column = WriteGateColumn(folder, way);

        // The gate with its column let down so many pixels, and the housing as the image has it. The column is laid over the
        // housing's picture, whose part in front, which is all it draws, then covers the column behind it. The old column is
        // a picture a block taller for each block it has passed, placed by its lowest block: so its top lies within
        // the housing's own block, and its foot that many pixels below the housing. As a block is passed the taller
        // picture is taken on the way down at once, and on the way up only once the next block is entered; shut, it
        // is the tallest, wholly below the housing. So as much of the one column is shown here, from its foot up.
        TimelineStepData Lowered(DownwardGateImage image, int pixels, bool rising)
        {
            List<TimelinePieceData> pieces = [new() { Picture = HousingOf(FrameOf(image)) }];
            if (pixels > 0)
            {
                bool whole = pixels % block == 0 && (rising || pixels == way);
                int tall = (whole ? pixels / block : pixels / block + 1) * block, top = whole ? block : pixels % block;
                // The clear pixels below its foot are shown while it hangs, and not once it stands on the floor.
                int shown = Math.Min(tall + SpriteMargin, DownwardGateDefinitions.GateHeightInBlocks * block - top);
                pieces.Add(new() { Picture = column, X = GateHousingReach, Y = top, From = [0, way - tall, block, shown] });
            }

            return new TimelineStepData { Pieces = pieces, Updates = 1 };
        }

        // The gate's visual stands at the middle of its column, about which it is mirrored for a switch on its right.
        Point fromItsMiddle = At(-GateHousingReach - block / 2, 0);

        // How far down from its top an image's blocks are solid: the old gate's blocks are filled a row at each image,
        // its housing's one row always, whatever the column's sprite shows between.
        static int SolidHeight(DownwardGateImage image)
        {
            DownwardGateDraw draw = image.Draw is RoomObjectFrameDraw<DownwardGateDraw> framed
                ? framed.Frame
                : throw new InvalidDataException("A gate shows something that is not one of its own frames.");
            int rows = DownwardGateObjectDraws.Describe(draw).Blocks.Cells.Count(cell => cell.Collision != SuperMetroid.Core.Rooms.LevelData.RoomCollisionType.Air);
            if (rows == 0 || DownwardGateObjectDraws.Describe(draw).Blocks.Cells.Take(rows).Any(cell => cell.Collision == SuperMetroid.Core.Rooms.LevelData.RoomCollisionType.Air))
                throw new InvalidDataException($"A gate's {draw} is not solid from its housing down without a gap, which the Godot gate's one solid part is.");
            return rows * block;
        }

        static List<string> Standing(DownwardGateImage image) =>
            ["blocking", string.Create(System.Globalization.CultureInfo.InvariantCulture, $"solid_height:{SolidHeight(image)}")];

        // A movement, an update a step: the images of the housing in turn, each for its own updates, and the column a
        // pixel further each update from the image that starts it moving, until its way is done. The first step of
        // each image says how far down the gate is solid from then.
        TimelineData Moving(IReadOnlyList<DownwardGateImage> images, DownwardGateMovement movement)
        {
            bool rising = movement == DownwardGateMovement.Rising;
            var steps = new List<TimelineStepData>();
            int? moved = null;
            (string Frame, int Lowered) shown = default;
            foreach (DownwardGateImage image in images)
            {
                if (image.Starts == movement)
                    moved = 0;
                for (int update = 0; update < image.Updates; update++)
                {
                    if (moved is { } so && so < way)
                        moved = so + 1;
                    int lowered = moved is { } far ? rising ? way - far : far : rising ? way : 0;
                    if (update > 0 && shown == (FrameOf(image), lowered))
                        steps[^1].Updates++;
                    else
                        steps.Add(Lowered(image, lowered, rising));
                    shown = (FrameOf(image), lowered);
                    if (update == 0)
                        steps[^1].Cues = Standing(image);
                }
            }

            if (moved != way)
                throw new InvalidDataException($"A gate's {movement} moves its column {moved} pixels of the {way} of its way.");
            return new TimelineData { Steps = steps, Offset = fromItsMiddle };
        }

        TimelineData Resting(DownwardGateImage image, int lowered)
        {
            TimelineStepData step = Lowered(image, lowered, rising: false);
            step.Cues = Standing(image);
            return new TimelineData { Steps = [step], LoopsTo = 0, Offset = fromItsMiddle };
        }

        // Nothing wears a gate down: only its switch moves it, and, shut, Samus inside its column, for whom the old
        // gate rises as for its switch. It starts shut. With no hit taking anything off it, it never shows itself
        // hurt, so it has no look for that.
        new EngineObjectFile<BarrierValues>(_tree, "objects/gate.json")
            .With(v => v.MaxHealth = 1)
            .With(v => v.AnyHit = 0)
            .With(v => v.OpensAroundPlayer = true)
            // It draws its column on its own first update, and stands aside unseen until then (#4193).
            .With(v => v.ShownOnFirstTurn = true)
            .With(v => v.OpenSound = EngineNames.Sound(DownwardGateDefinitions.MovementSound))
            .With(v => v.CloseSound = EngineNames.Sound(DownwardGateDefinitions.MovementSound))
            .Collider("Solid", 0, 0, block, DownwardGateDefinitions.GateHeightInBlocks * block)
            .Timeline("closed", Resting(DownwardGateMovementDefinitions.Closed, way))
            .Timeline("opening", Moving(DownwardGateMovementDefinitions.Reopening, DownwardGateMovement.Rising))
            .Timeline("open", Resting(DownwardGateMovementDefinitions.Open, 0))
            .Timeline("closing", Moving(DownwardGateMovementDefinitions.Closing, DownwardGateMovement.Lowering))
            .Write();
        WriteGateLampGlows();

        // A switch is the one block beside the gate's housing, on its left or its right. The old switch looks the same
        // however often it is struck: it only tells its gate and is ready again, so it has no look for opening or open.
        // Each colour is one picture and one timeline, as it stands on the left; the switch turns itself and its boxes over about
        // the middle of the gate's column for the right (#5509, #5490). So where they lie is from there.
        // The half of its block next to the gate shows the gate's housing, which is the same whatever the switch's colour and
        // is the gate's own to draw.
        EngineObjectFile<GateSwitchValues> switchFile = new EngineObjectFile<GateSwitchValues>(_tree, "objects/gate_switch.json")
            .With(v => v.MaxHealth = 1)
            .With(v => v.AnyHit = 0);
        (int Left, int Top, int Columns, int Rows)? boxes = null;
        foreach (DownwardGateTriggerColor color in DownwardGateTriggerDefinitions.Triggers.Keys.Select(trigger => trigger.Color).Distinct())
        {
            string colour = color.ToString().ToLowerInvariant();
            string frame = $"{colour}-left-trigger", onRight = $"{colour}-right-trigger";
            string thing = $"{colour}_gate_switch";
            (int left, int top, int columns, int rows) = RoomObjects.Bounds(directory, frame, BesideTheHousing);
            boxes ??= (left, top, columns, rows);
            if (boxes != (left, top, columns, rows))
                throw new InvalidDataException($"The gate's {frame} does not lie where the other colours' switches do, which the Godot switch's one set of boxes takes it to.");
            if (RoomObjects.Bounds(directory, onRight, BesideTheHousing) != (1 - left - columns, top, columns, rows))
                throw new InvalidDataException($"The gate's {onRight} does not lie as far to its right as its {frame} does to its left.");
            if (placed.Rooms.Keys.FirstOrDefault(set => !RoomObjects.DrawsColumnsAlike(set, directory, frame, housingsHalf, BesideTheHousing, block - GateHousingReach, GateHousingReach)) is { } differs)
                throw new InvalidDataException($"The gate's {frame} does not draw the housing's half as {housingsHalf} does in the graphics {differs}.");
            if (placed.Rooms.Keys.FirstOrDefault(set => !RoomObjects.DrawsTurned(set, directory, onRight, frame, PictureTurn.FlipX, BesideTheHousing)) is { } unlike)
                throw new InvalidDataException($"The gate's {onRight} is not its {frame} mirrored in the graphics {unlike}.");

            // A switch gives off light from its surface as a door's cap does (the experiment of #3999): what of it is not
            // as the switch in another colour, the green one for the blue and the blue one for the rest.
            string other = colour == "blue" ? "green" : "blue";
            Dictionary<string, RgbaPixel[]> emissions = RoomObjects.Emissions(
                directory, frame, directory, $"{other}-left-trigger", [.. placed.Rooms.Keys], BesideTheHousing, kept: (0, block - GateHousingReach));
            WriteBarrierPicture(folder, $"switch-{colour}", thing, placed.Rooms.Keys.ToDictionary(set => set, set =>
                RoomObjects.DrawnPieced(set, directory, [(frame, BesideTheHousing, 0, block - GateHousingReach)], margin: 0) with { Emission = emissions.GetValueOrDefault(set) },
                StringComparer.Ordinal));
            switchFile.Timeline(colour, new TimelineData
            {
                Steps = [new TimelineStepData { Picture = $"{folder}/{ColouringOf(thing)}/switch_{colour}.png", Updates = 1 }],
                LoopsTo = 0,
                Offset = At(left * block - block / 2, top * block),
            });

            DownwardGateTriggerDefinition onLeftRules = DownwardGateTriggerDefinitions.Triggers[new(color, HorizontalDirection.Left)];
            DownwardGateTriggerDefinition onRightRules = DownwardGateTriggerDefinitions.Triggers[new(color, HorizontalDirection.Right)];
            if (onLeftRules.RejectionSound != onRightRules.RejectionSound)
                throw new InvalidDataException($"A {colour} switch turns a shot away with another sound on the gate's right than on its left, and the Godot switch has one for both.");
            Dictionary<string, int> onLeft = GateSwitchSetOffBy(color, onLeftRules), onTheRight = GateSwitchSetOffBy(color, onRightRules);
            bool alike = onLeft.Count == onTheRight.Count && onLeft.Keys.All(onTheRight.ContainsKey);
            switchFile.Data.Colours[colour] = new GateSwitchColourData
            {
                DamagedBy = onLeft,
                DamagedByOnRight = alike ? null : onTheRight,
                RefusedSound = onLeftRules.RejectionSound is { } rejected ? EngineNames.Sound(rejected) : "",
            };
        }

        (int boxLeft, int boxTop, int boxColumns, int boxRows) = boxes ?? throw new InvalidDataException("The gates have no switches.");
        switchFile
            .Collider("Solid", boxLeft * block, boxTop * block, boxColumns * block, boxRows * block)
            .Collider("Hurtbox", boxLeft * block, boxTop * block, boxColumns * block, boxRows * block)
            .Write();
    }

    /// <summary>The kinds of hit that set off a gate's switch, each taking off the one it has.</summary>
    /// <param name="color">The switch's colour.</param>
    /// <param name="rules">What the old game says of the switch of that colour on one side.</param>
    private static Dictionary<string, int> GateSwitchSetOffBy(DownwardGateTriggerColor color, DownwardGateTriggerDefinition rules)
    {
        var setOffBy = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach ((SamusProjectileFamily family, string kind) in new[]
                 {
                     (SamusProjectileFamily.Beam, "beam"), (SamusProjectileFamily.Bomb, "bomb"), (SamusProjectileFamily.Missile, "missile"),
                     (SamusProjectileFamily.PowerBomb, "power_bomb"), (SamusProjectileFamily.SuperMissile, "super_missile"),
                 })
        {
            if (rules.SetOffBy.Accepts(family))
                setOffBy[kind] = 1;
        }

        // What takes a super missile the hyper beam of a randomizer game's escape sets off too.
        if (color == DownwardGateTriggerColor.Green)
            setOffBy[EngineLayouts.EscapeBeamKind] = 1;

        // The grapple's touch lands on the switch's block as the cartridge's shots do, as a beam.
        if (rules.SetOffBy.Accepts(BlockStrike.GrappleTouch.Instance.Family))
            setOffBy["grapple"] = 1;
        return setOffBy;
    }

    /// <summary>
    /// Writes the column of a gate, one picture as tall as it stands shut with <see cref="SpriteMargin"/> clear rows below its
    /// foot, and gives its path. It is the same in every room, not drawn with the room's blocks.
    /// </summary>
    /// <param name="folder">The gate's folder.</param>
    /// <param name="way">How tall it is, in pixels: as far as it slides.</param>
    /// <exception cref="InvalidDataException">
    /// A shorter picture the old game has of it is not the lower part of the tallest, or it is not its own mirror image.
    /// </exception>
    private string WriteGateColumn(string folder, int way)
    {
        const int block = EngineRoomObjects.Block;
        EnemyProjectileFrameId[] byBlocks =
        [
            EnemyProjectileFrameId.DownwardGateOneBlockTall, EnemyProjectileFrameId.DownwardGateTwoBlocksTall,
            EnemyProjectileFrameId.DownwardGateThreeBlocksTall, EnemyProjectileFrameId.DownwardGateFourBlocksTall,
        ];
        RgbaPixel[] Tall(int blocks)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.SpawnedFrame(EngineSheets.SharedSpawner, EnemySheetDefinitions.ProjectileFrameName(byBlocks[blocks - 1]));
            return (width, height) == (block, blocks * block) ? pixels
                : throw new InvalidDataException($"The picture of a gate's column {blocks} blocks tall is {width} pixels wide and {height} tall.");
        }

        static bool Alike(IEnumerable<RgbaPixel> one, IEnumerable<RgbaPixel> other) =>
            one.Zip(other).All(pair => pair.First == pair.Second || (pair.First.A == 0 && pair.Second.A == 0));

        if (way != byBlocks.Length * block)
            throw new InvalidDataException($"A gate's column slides {way} pixels, and its tallest picture is {byBlocks.Length} blocks tall.");
        RgbaPixel[] whole = Tall(byBlocks.Length);
        for (int blocks = 1; blocks < byBlocks.Length; blocks++)
        {
            if (!Alike(Tall(blocks), whole.Skip((byBlocks.Length - blocks) * block * block)))
                throw new InvalidDataException($"The picture of a gate's column {blocks} blocks tall is not the lower part of the tallest.");
        }

        var mirrored = new RgbaPixel[whole.Length];
        PictureTurns.Turn<RgbaPixel>(whole, block, way, PictureTurn.FlipX, mirrored);
        if (!Alike(whole, mirrored))
            throw new InvalidDataException("The column of a gate is not its own mirror image, which the Godot gate mirrors for a switch on its right.");

        string path = $"{folder}/column.png";
        var canvas = new RgbaPixel[block * (way + SpriteMargin)];
        whole.CopyTo(canvas, 0);
        _tree.WritePicture(path, block, way + SpriteMargin, canvas, PictureSource.Made("the column of a gate, as tall as it stands shut"));
        return path;
    }
}
