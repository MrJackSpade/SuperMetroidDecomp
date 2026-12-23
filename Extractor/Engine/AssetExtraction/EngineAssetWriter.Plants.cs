using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The plants of Brinstar that seize Samus: what each kind does, from the old game's own definitions, and what one looks like.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>What a plant is called where it is a thing placed in a room: its data file and its folder of pictures are named so.</summary>
    internal const string PlantThing = "samus_eater_plant";

    /// <summary>What one hanging from a ceiling is called, which shows the same pictures upside down.</summary>
    internal const string HangingPlantThing = PlantThing + "_upside_down";

    /// <summary>
    /// How many updates a room's moving blocks have been stepped once the passage of a door into it is over: once before it
    /// fades in, and on each of the fifteen updates of the fade. A thing standing in the room has been stepped once.
    /// </summary>
    private const int BlockUpdatesInPassage = 16;

    /// <summary>
    /// Writes a plant as the thing seen of it (#5542): one picture for each of its looks, the three it steps through while it waits
    /// and the three it chews with, drawn as the one in a floor stands, and its data file, with a look of each name, and that of one
    /// hanging from a ceiling, whose scene turns the same pictures top for bottom. The blocks of every plant are held to them.
    /// </summary>
    /// <exception cref="InvalidDataException">Two plants draw a look differently, or one steps through pictures as it chews.</exception>
    private void WritePlantsSeen()
    {
        var looks = new Dictionary<string, TimelineData>(StringComparer.Ordinal);
        PictureSource source = PictureSource.Made("a plant laid from the blocks its room draws it with");
        foreach (ThingInBlocks thing in EngineLayouts.ThingsInBlocks.Where(thing => thing.Pictured == PlantThing))
        {
            foreach ((_, RoomStateSettings state) in EngineLayouts.States().Where(shown => thing.IsDrawnIn(shown.Room, shown.State)))
            {
                (IReadOnlyList<EngineLayouts.LaidBlocks> laid, int updates) = Layouts.DrawnInTurn(thing, state);
                EngineLayouts.LaidBlocks[] drawn = [.. laid.Select(blocks => thing.MirrorOf is null ? blocks : blocks.Turned(PictureTurns.Undoing(thing.Turn)))];
                var pictures = new List<string>();
                for (int at = 0; at < drawn.Length; at++)
                {
                    // A picture shown before in the round is that one again.
                    string picture = $"idle_{Enumerable.Range(0, at + 1).First(earlier => ShowTheSame(drawn[earlier], drawn[at])) + 1}";
                    WriteFixturePicture(PlantThing, state, drawn[at], source, picture);
                    pictures.Add(FixturePicturePath(PlantThing, picture));
                }

                looks["idle"] = InStepWithBlocks(pictures, updates);
            }
        }

        foreach (EngineLayouts.PlacedPlant plant in Layouts.Plants)
        {
            bool hangs = plant.Kind.Side == VerticalDirection.Up;
            foreach (SamusEaterDraw look in EngineLayouts.PlantLooks(plant.Kind))
            {
                string name = EngineLayouts.PlantLook(look), side = hangs ? "ceiling_" : "floor_";
                if (!name.StartsWith(side, StringComparison.Ordinal))
                    throw new InvalidDataException($"The look {name} is not one of a plant of the {side[..^1]}.");
                string picture = name[side.Length..];
                (IReadOnlyList<EngineLayouts.LaidBlocks> drawn, _) = Layouts.DrawnPlant(plant, look);
                if (drawn.Any(other => !ShowTheSame(drawn[0], other)))
                    throw new InvalidDataException($"A plant steps through pictures in its look {name}.");
                WriteFixturePicture(PlantThing, plant.State, hangs ? drawn[0].Turned(PictureTurn.FlipY) : drawn[0], source, picture);
                looks[picture] = new TimelineData { Steps = [new TimelineStepData { Picture = FixturePicturePath(PlantThing, picture), Updates = 1 }], LoopsTo = 0 };
            }
        }

        foreach (string thing in new[] { PlantThing, HangingPlantThing })
        {
            EngineObjectFile<RoomObjectValues> file = new EngineObjectFile<RoomObjectValues>(_tree, $"{FixtureFolder(thing)}.json").With(v => v.PictureOffset = At(0, 0));
            foreach ((string look, TimelineData timeline) in looks)
                file.Timeline(look, timeline);
            file.Write();
        }
    }

    /// <summary>
    /// The timeline of a thing that shows by turns the pictures its blocks step through, in step with such blocks where Samus has come
    /// in by a door. The blocks go on through the fade in and the thing does not (<see cref="BlockUpdatesInPassage"/>), so its first
    /// picture shows for the one update it has then had, and the second, which the blocks have come to as play begins, follows
    /// from the first update of play for what is left of its time.
    /// </summary>
    /// <param name="pictures">The pictures' paths, in turn.</param>
    /// <param name="updates">How many updates the blocks show each.</param>
    /// <exception cref="InvalidDataException">The blocks have not come to just their second picture as play begins.</exception>
    private static TimelineData InStepWithBlocks(IReadOnlyList<string> pictures, int updates)
    {
        if (updates != BlockUpdatesInPassage)
            throw new InvalidDataException($"Blocks that show each picture for {updates} updates are not at the start of their second once a door's passage is over.");
        return new TimelineData
        {
            Steps = [Showing(0, 1), Showing(1, updates - 1), .. Enumerable.Range(2, pictures.Count).Select(at => Showing(at, updates))],
            LoopsTo = 2,
        };

        TimelineStepData Showing(int at, int lasting) => new() { Picture = pictures[at % pictures.Count], Updates = lasting };
    }

    /// <summary>Writes the plants' data: for the one in a floor and the one in a ceiling, its looks, its bites and its timing; and what is seen of them.</summary>
    /// <exception cref="InvalidDataException">A plant's mouth is not the shape this knows how to say.</exception>
    private void WriteSamusEaters()
    {
        var data = new SamusEatersData();
        foreach ((string name, SpecialAirReaction air) in new[] { ("floor", SpecialAirReaction.FloorPlant), ("ceiling", SpecialAirReaction.CeilingPlant) })
        {
            SamusEaterObjectDefinition plant = EngineLayouts.PlantOf(air) ?? throw new InvalidDataException($"The air {air} is no plant.");

            // Its mouth is the block that seizes and the blocks beside it that stand for that block.
            RoomBlockShape waiting = SamusEaterObjectDraws.Family.Shape(plant.Idle);
            if (waiting.Cells.Count(cell => cell.Collision == RoomCollisionType.SpecialAir) != 1
                || waiting.Cells.Single(cell => cell.Collision == RoomCollisionType.SpecialAir).Cell != new Offset16<RoomBlocks>(0, 0))
                throw new InvalidDataException($"The plant {air} does not seize at the one block it is placed by.");
            int reachLeft = 0;
            while (waiting.Cells.Any(cell => cell.Cell == new Offset16<RoomBlocks>(-(reachLeft + 1), 0) && cell.Collision == RoomCollisionType.HorizontalExtension))
                reachLeft++;
            if (waiting.Cells.Count(cell => cell.Collision == RoomCollisionType.HorizontalExtension) != reachLeft)
                throw new InvalidDataException($"The mouth of the plant {air} reaches somewhere other than to the left of its block.");

            var chew = new List<PlantChewData>();
            foreach (SamusEaterChewFrame frame in plant.Chew)
            {
                chew.Add(new PlantChewData
                {
                    Look = frame.Image == plant.Idle ? "" : EngineLayouts.PlantLook(frame.Image),
                    Updates = frame.Updates,
                    Bites = frame.BiteBefore is SamusEaterBite.Damage or SamusEaterBite.SoundAndDamage,
                    Sound = frame.BiteBefore == SamusEaterBite.SoundAndDamage,
                });
            }

            var kind = new PlantKindData
            {
                Block = EngineLayouts.PlantBlockFile(air),
                ReachLeft = reachLeft,

                // She is held a pixel out of the plant from where she was: down from one in a ceiling, up from one in a floor.
                HeldOffset = plant.Side == VerticalDirection.Up ? 1 : -1,
                Chew = chew,
                Chews = plant.Chews,
                Released = plant.Released == plant.Idle ? "" : EngineLayouts.PlantLook(plant.Released),
            };
            if (name == "floor")
                data.Floor = kind;
            else
                data.Ceiling = kind;
        }

        data.WaitingAgain = EngineLayouts.PlantWaitingAgain;
        data.ReleaseUpdates = SamusEaterObjectDefinitions.ReleaseDuration;
        data.DamageHundredths = Hundredths(SamusEaterObjectDefinitions.ChewDamage);
        data.ChewSound = EngineNames.Sound(SamusEaterObjectDefinitions.ChewSound);
        data.HeldInvincibleUpdates = SamusEaterObjectDefinitions.HeldInvincibilityFrames;
        data.ReleasedInvincibleUpdates = SamusEaterObjectDefinitions.ReleaseInvincibilityFrames;
        _tree.WriteData("objects/samus_eater.json", data.Serialize());
        WritePlantsSeen();
    }
}
