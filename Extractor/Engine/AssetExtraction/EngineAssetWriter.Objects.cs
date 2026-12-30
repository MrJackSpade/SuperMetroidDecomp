using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Elevator;
using SuperMetroid.Core.Enemies.FaceBlocks;
using SuperMetroid.Core.Enemies.Gunship;
using SuperMetroid.Core.Enemies.MorphBallEye;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The things of the Godot game that are not enemies there but were enemies of the old game: their pictures are on
/// the old enemies' sheets, and their data is begun as a room object's.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// Cuts the pictures of old enemies' sheets into <paramref name="folder"/>, for a thing that is not an enemy of
    /// the Godot game. Each sheet is named as the old enemy is.
    /// </summary>
    /// <param name="folder">The folder of the tree they go in.</param>
    /// <param name="enemies">The written keys of the old enemies.</param>
    private EngineSheetPictures EnemyPictures(string folder, params ReadOnlySpan<string> enemies)
    {
        var named = new List<string>();
        foreach (string enemy in enemies)
            named.Add(_sheets.EnemySheet(enemy));
        return _sheets.Cut(_tree, AssetFamilyNames.EnemySheetDirectoryName, folder, [.. named]);
    }

    /// <summary>
    /// The colours one shade of an old enemy's sheet shows changed, as the engine reads one place's change of colours:
    /// every colour the shade changes as the sheet's pictures have it, with the colour the shade shows for it, each as
    /// six hexadecimal digits.
    /// </summary>
    /// <param name="sheet">The old enemy's sheet.</param>
    /// <param name="shade">The shade, or several with a plus sign between them.</param>
    /// <exception cref="InvalidDataException">
    /// The shade changes more colours than a thing shows changed at once, or changes a colour in one region of the
    /// pictures only, which pictures cut from an enemy's sheet have no map of.
    /// </exception>
    private Dictionary<string, string> EnemySheetSwaps(string sheet, string shade)
    {
        static string Written(int colour) => colour.ToString("x6", System.Globalization.CultureInfo.InvariantCulture);
        IReadOnlyList<ShadeSwap> swaps = _sheets.ShadeSwaps(AssetFamilyNames.EnemySheetDirectoryName, sheet, shade);
        if (swaps.Count > MostSwapsShown)
            throw new InvalidDataException($"The shade {shade} changes {swaps.Count} colours of {sheet}; a thing shows at most {MostSwapsShown} changed at once.");
        var written = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (ShadeSwap swap in swaps)
        {
            if (swap.Region != ShadeSwap.Everywhere)
                throw new InvalidDataException($"The shade {shade} changes a colour of {sheet} in one region of its pictures only, and pictures cut from an enemy's sheet have no map of regions.");
            written[Written(swap.From)] = Written(swap.To);
        }

        return written;
    }

    /// <summary>The picture of one frame among pictures cut from old enemies' sheets; none for the frame that shows nothing.</summary>
    /// <param name="pictures">The pictures cut.</param>
    /// <param name="frame">The old enemy's frame.</param>
    /// <returns>The picture's path in the tree, or an empty string for nothing.</returns>
    private static string PictureOf(EngineSheetPictures pictures, EnemyFrameId frame) =>
        frame == EnemyFrameId.PointAtOrigin ? "" : pictures.Of(EnemySheetDefinitions.FrameName(frame));

    /// <summary>A timeline of frames shown one after another, each for its updates, played once or over and over.</summary>
    /// <param name="pictures">The pictures cut, which the frames are found among.</param>
    /// <param name="frames">Each frame with the updates it shows.</param>
    /// <param name="loops">Whether it goes back to the first frame after the last, rather than being over.</param>
    private static TimelineData FramesTimeline(EngineSheetPictures pictures, IEnumerable<(EnemyFrameId Frame, int Updates)> frames, bool loops)
    {
        var steps = new List<TimelineStepData>();
        foreach ((EnemyFrameId frame, int updates) in frames)
            steps.Add(new TimelineStepData { Picture = PictureOf(pictures, frame), Updates = updates });
        var timeline = new TimelineData { Steps = steps };
        if (loops)
            timeline.LoopsTo = 0;
        return timeline;
    }

    /// <summary>The pictures of Ceres steam that are its jet, bursting, lengthening or full: their steps tell the vent that it jets ("jet").</summary>
    private static readonly HashSet<EnemyFrameId> SteamJets =
    [
        EnemyFrameId.CeresSteamUpJetBursting, EnemyFrameId.CeresSteamUpJetLengthening, EnemyFrameId.CeresSteamUpJetFull,
        EnemyFrameId.CeresSteamLeftJetBursting, EnemyFrameId.CeresSteamLeftJetLengthening, EnemyFrameId.CeresSteamLeftJetFull,
        EnemyFrameId.CeresSteamDownJetBursting, EnemyFrameId.CeresSteamDownJetLengthening, EnemyFrameId.CeresSteamDownJetFull,
        EnemyFrameId.CeresSteamRightJetBursting, EnemyFrameId.CeresSteamRightJetLengthening, EnemyFrameId.CeresSteamRightJetFull,
    ];

    /// <summary>A timeline that shows nothing for so many updates, and then is over.</summary>
    /// <param name="updates">How long it lasts, in updates.</param>
    private static TimelineData NothingShownFor(int updates) =>
        new() { Steps = [new TimelineStepData { Picture = "", Updates = updates }] };

    /// <summary>A timeline that shows nothing.</summary>
    private static TimelineData NothingShown() =>
        new() { Steps = [new TimelineStepData { Picture = "", Updates = 1 }], LoopsTo = 0 };

    /// <summary>The frames a run of beats shows, each with how long it shows.</summary>
    /// <typeparam name="TEvent">What the animation raises between its frames.</typeparam>
    /// <param name="beats">The beats in order; those that show no frame for a time are left out.</param>
    private static List<(EnemyFrameId Frame, int Updates)> FramesOf<TEvent>(IEnumerable<IAnimationBeat<EnemyFrameId, TEvent>> beats)
        where TEvent : notnull =>
        [.. beats.OfType<AnimationBeat<EnemyFrameId, TEvent>.Frame>().Select(frame => (frame.Shown, frame.Duration))];

    /// <summary>An elevator's pad, lit and unlit, cut once for the elevators and for the pad that sets Samus down in Ceres.</summary>
    private EngineSheetPictures ElevatorPad() => EnemyPictures("objects/elevator", EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.Elevator));

    /// <summary>Writes the things that were enemies of the old game and are room objects of the Godot game.</summary>
    private void WriteObjects()
    {
        // The elevator's pad blinks whether it is at rest or carrying her.
        EngineSheetPictures pad = ElevatorPad();
        new EngineObjectFile<RoomObjectValues>(_tree, "objects/elevator.json")
            .PictureOffset(pad)
            .Timeline("rest", EngineTimelines.Of(
                ElevatorAnimations.Segments, ElevatorAnimations.StartingWith(ElevatorSegment.Idle), frame => PictureOf(pad, frame), static (NoAnimationCue _) => null))
            .Write();

        WriteCeresDoors();
        WriteCeresSteam();
        WriteMorphBallEye();
        WriteGunship();
    }

    /// <summary>
    /// The gunship: its hull, which the old game keeps as a top and a bottom that never move apart and is one picture here
    /// (#5577), its hatch opening and closing (<see cref="WriteGunshipHatch"/>), and the dust its engines raise.
    /// </summary>
    private void WriteGunship()
    {
        const string folder = "objects/gunship";
        const string family = AssetFamilyNames.EnemySheetDirectoryName;
        string[] shipSheets =
        [
            _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.ShipTop)),
            _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.ShipBottomEntrance)),
        ];
        // Its hull and its hatch are placed alike: each picture has the corner the old frames would share.
        EngineSheetPictures pictures = _sheets.LayOut(family, folder, shipSheets);
        (string Sheet, string Frame, int Lowered) Placed(EnemyFrameId frame, int lowered = 0)
        {
            string name = EnemySheetDefinitions.FrameName(frame);
            return (shipSheets.First(sheet => _sheets.HasFrame(family, sheet, name)), name, lowered);
        }

        Func<string, GunshipSegment, string> hatch = WriteGunshipHatch(folder, pictures, shipSheets);
        static EnemyFrameId Held(GunshipSegment segment) =>
            GunshipAnimations.Segments.Beats(segment).Select(beat => beat.ShownFrame).FirstOrDefault(frame => frame.HasValue)
            ?? throw new InvalidDataException($"The gunship's {segment} shows nothing.");
        string hull = $"{folder}/gunship_hull.png";
        _sheets.WriteTogether(_tree, family, hull, pictures, Placed(Held(GunshipSegment.TopHull)),
            Placed(Held(GunshipSegment.BottomHull), GunshipMotionDefinitions.TopHullAboveSamus + GunshipMotionDefinitions.BottomHullBelowSamus));

        // The dust clouds to the ship's right, in the order of the places they rise from: inner, middle and outer. Those
        // the old game raises to its left, after them, are the same drawings mirrored, which the game does (#5529).
        var dust = new List<string>();
        string ship = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.ShipTop);
        IReadOnlyList<GunshipDustPlacement> raisedClouds = GunshipDustDefinitions.LiftoffClouds;
        int onEachSide = raisedClouds.Count / 2;
        foreach ((GunshipDustPlacement cloud, GunshipDustPlacement mirrored) in raisedClouds.Take(onEachSide).Zip(raisedClouds.Skip(onEachSide)))
        {
            (List<IAnimationBeat<EnemyProjectileFrameId, GunshipDustCue>> lead, List<IAnimationBeat<EnemyProjectileFrameId, GunshipDustCue>>? cycle) =
                EngineTimelines.Played(GunshipDustAnimations.Segments, GunshipDustAnimations.StartingWith(cloud.Animation));
            RequireMirrored(cloud, mirrored);
            string file = $"{folder}/dust_{OfNoSide(EngineSheets.FileName(cloud.Animation.ToString()))}.json";
            IEnumerable<string> frames = lead.Concat(cycle ?? []).Select(beat => beat.ShownFrame).Where(frame => frame.HasValue)
                .Select(frame => EnemySheetDefinitions.ProjectileFrameName(frame!.Value));
            EngineSheetPictures clouds = _sheets.CutSpawned(_tree, file[..file.LastIndexOf('.')], ship, frames, name => OfNoSide(EngineSheets.FileName(name)));
            TimelineData timeline = EngineTimelines.Of(lead, cycle, frame => clouds.Of(EnemySheetDefinitions.ProjectileFrameName(frame)), static (GunshipDustCue _) => null);
            timeline.Offset = new() { X = clouds.OffsetX, Y = clouds.OffsetY };
            _tree.WriteData(file, timeline.Serialize());
            dust.Add(file);
        }

        // A cloud's name without the side of the ship the drawing is of.
        static string OfNoSide(string name) => name.Replace("right_", "", StringComparison.Ordinal);

        // That one cloud is another mirrored: as far to the other side, its pictures the other's mirrored, each as long.
        void RequireMirrored(GunshipDustPlacement cloud, GunshipDustPlacement mirrored)
        {
            static List<(EnemyProjectileFrameId Frame, int Updates)> Shown(GunshipDustPlacement placed) =>
                [.. GunshipDustAnimations.Segments.Beats(placed.Animation).OfType<AnimationBeat<EnemyProjectileFrameId, GunshipDustCue>.Frame>()
                    .Select(frame => (frame.Shown, frame.Duration))];
            (string Sheet, string Frame) Drawn(EnemyProjectileFrameId frame)
            {
                string name = EnemySheetDefinitions.ProjectileFrameName(frame);
                return (_sheets.SheetHolding(ship, name), name);
            }

            List<(EnemyProjectileFrameId Frame, int Updates)> its = Shown(cloud), others = Shown(mirrored);
            if (mirrored.XOffset != -cloud.XOffset || its.Count != others.Count
                || its.Zip(others).Any(pair => pair.First.Updates != pair.Second.Updates
                    || _sheets.TurnedOver(family, Drawn(pair.First.Frame), Drawn(pair.Second.Frame), across: true, down: false) != (0, 0)))
                throw new InvalidDataException($"The gunship's dust {mirrored.Animation} is not its dust {cloud.Animation} mirrored.");
        }

        // Its lights' glow: one of the room's changes of colours, on the pictures of both its sheets.
        string glow = $"{folder}/glow.json";
        ColourStepsData glowing = ColourSteps(GunshipLightDefinitions.Glow, shade => ShadeChange(
            shade, family, new Dictionary<string, IReadOnlyList<string>> { [folder] = shipSheets }));
        // Its band of lights pulses black to red, as the owner sees the cartridge's (2026-11-30): its reds lean to pink by
        // their blue, which is mostly taken out (the experiment of #3999).
        foreach (ColourStepData step in glowing.Steps)
        {
            foreach ((string _, Dictionary<string, string> changed) in step.Colours)
            {
                foreach (string from in changed.Select(swap => swap.Key).ToList())
                {
                    int colour = Convert.ToInt32(changed[from], 16);
                    changed[from] = $"{colour >> 16 & 0xff:x2}{colour >> 8 & 0xff:x2}{(colour & 0xff) / 5:x2}";
                }
            }
        }

        _tree.WriteData(glow, glowing.Serialize());

        new EngineObjectFile<GunshipValues>(_tree, "objects/gunship.json")
            .PictureOffset(pictures)
            .With(v => v.GlowFile = glow)
            .With(v => v.HullPicture = hull)
            .With(v => v.PadAboveTop = GunshipMotionDefinitions.PadAboveTopHull)
            .With(v => v.DescentSlowsAbove = GunshipMotionDefinitions.LandingRestY - GunshipMotionDefinitions.LandingSlowsFromY)
            .With(v => v.LandingBrakes = [1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, -1, -1, -1, -1, -1, -1])
            .With(v => v.Bobs = [1, -1, -1, 1])
            .With(v => v.DustAcross = [64, 72, 80])
            .With(v => v.HatchUpdates = 144)
            .With(v => v.BobUpdates = 16)
            .With(v => v.TopAboveSamus = 17)
            .With(v => v.RefillEach = 2)
            .With(v => v.PadClosed = hatch("pad_closed", GunshipSegment.BottomEntrancePad))
            .With(v => v.PadOpening = hatch("pad_opening", GunshipSegment.EntrancePadOpening))
            .With(v => v.PadClosing = hatch("pad_closing", GunshipSegment.EntrancePadClosing))
            .With(v => v.HoverSound = EngineNames.SoundOrStop(EnemySound.GunshipHover))
            .With(v => v.PadOpeningSound = EngineNames.SoundOrStop(RoomSound.GunshipPadOpening))
            .With(v => v.PadClosingSound = EngineNames.SoundOrStop(RoomSound.GunshipPadClosing))
            .With(v => v.SavingSound = EngineNames.Sound(SamusSound.Saving))
            .With(v => v.SavingUpdates = MessageBoxPauses.UpdatesBeforeGunshipSavingWait + GameplayMessageBoxDefinitions.Timing.GunshipSavingSoundFrames)
            .With(v => v.SavedMessageHoldUpdates = MessageHold(GameplayMessageId.SaveCompleted))
            .With(v => v.SavedMessageBeforeOpeningUpdates = UpdatesOf(pauses => pauses.BeginBeforeCompletionNotice()))
            .With(v => v.DustEffects = dust)
            .Write();
    }

    /// <summary>
    /// The eye in the wall by the Morph Ball: shut, opening, closing and its looks, each drawn to its left alone, and its
    /// socket, drawn below it alone. The cartridge's pictures of it to its right are those mirrored, and its sockets on
    /// the other sides that one turned, which the game does itself (#5508). The cartridge draws it in one room's colours in
    /// some rooms and another's in others, so a set of its pictures is cut for each look, its data names them by
    /// <see cref="LookPlaceholder"/>, and the room places it with the look it is drawn in there.
    /// </summary>
    /// <exception cref="InvalidDataException">Its looks do not go evenly round to either side, or two of the rooms' looks differ in more than their colours.</exception>
    private void WriteMorphBallEye()
    {
        const string folder = "objects/morph_ball_eye";
        string eye = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.MorphBallEye);
        IReadOnlyList<EngineEnemyLook> drawnIn = _sheets.EnemyLooks(eye);

        // The old game's looks go round from straight up, clockwise: those of the second half turn, from straight down
        // on, are to its left.
        IReadOnlyList<EnemyFrameId> looks = MorphBallEyeAnimations.AimFrames.InTurnOrder;
        if (looks.Count % 4 != 0)
            throw new InvalidDataException("The Morph Ball eye's looks do not divide a quarter turn evenly.");
        EnemyFrameId[] toLeft = [.. looks.Skip(looks.Count / 2)];
        const EnemyFrameId socket = EnemyFrameId.MorphEyeMountDown;
        string[] drawn = [.. new[] { EnemyFrameId.MorphBallEyeFacingLeftClosed, EnemyFrameId.MorphBallEyeFacingLeftHalfOpen, socket }
            .Concat(toLeft).Distinct().Select(EnemySheetDefinitions.FrameName)];
        EngineSheetPictures CutIn(EngineEnemyLook look) => _sheets.CutNamed(
            _tree, AssetFamilyNames.EnemySheetDirectoryName, $"{folder}_{look.Word}", look.Sheet, drawn, null, EngineSheets.FileName, regionMaps: true);

        string firstSet = $"{folder}_{drawnIn[0].Word}";
        EngineSheetPictures pictures = CutIn(drawnIn[0]);
        foreach (EngineEnemyLook look in drawnIn)
            NoteRoomLooks(eye, look);
        foreach (EngineEnemyLook look in drawnIn.Skip(1))
        {
            if (!CutIn(look).LaidOutAs(pictures))
                throw new InvalidDataException($"The look {look.Word} of {eye} ({look.Sheet}) differs from its look {drawnIn[0].Word} ({drawnIn[0].Sheet}) in more than its colours.");
        }

        string Shown(EnemyFrameId frame)
        {
            // Closing, it glances to its right, which is its look to its left mirrored; the game mirrors any look a
            // timeline shows.
            string picture = PictureOf(pictures, frame == EnemyFrameId.MorphBallEyeLookingRight ? EnemyFrameId.MorphBallEyeLookingLeft : frame);
            return picture.Length == 0 ? picture : folder + LookPlaceholder + picture[firstSet.Length..];
        }

        TimelineData Look(MorphBallEyeSegment segment) => EngineTimelines.Of(
            MorphBallEyeAnimations.Segments, MorphBallEyeAnimations.StartingWith(segment), Shown, static (NoAnimationCue _) => null);

        var mounts = new Dictionary<string, MorphBallEyeMountData>(StringComparer.Ordinal);
        foreach ((string side, MorphBallEyeMountSide mounted) in new[]
                 {
                     ("left", MorphBallEyeMountSide.Left), ("right", MorphBallEyeMountSide.Right),
                     ("above", MorphBallEyeMountSide.Above), ("below", MorphBallEyeMountSide.Below),
                 })
        {
            MorphBallEyeMountDefinition mount = MorphBallEyeGeometry.Mount(mounted);
            mounts[side] = new MorphBallEyeMountData { X = mount.Offset.X, Y = mount.Offset.Y };
        }

        // Where its look shares the face blocks' colours, as the Morph Ball rooms' look does, the cartridge's eye changes
        // with their glow; here it glows by a glow of its own, counted as theirs is, for the looks whose sheets have the
        // glow's shades. Another look is named by none of its levels and shows no change.
        const string glowFamily = AssetFamilyNames.EnemySheetDirectoryName;
        var glow = new List<ColourChangeData>();
        foreach (FaceBlockGlowLevel level in FaceBlockGlowAnimations.Cycle)
        {
            string shade = $"face-block-glow-{level}/0";
            Dictionary<string, IReadOnlyList<string>> places = drawnIn
                .Where(look => _sheets.HasShade(glowFamily, look.Sheet, shade))
                .ToDictionary(look => $"{folder}_{look.Word}", look => (IReadOnlyList<string>)[look.Sheet], StringComparer.Ordinal);
            if (places.Count == 0)
                throw new InvalidDataException($"None of the Morph Ball eye's looks has the face blocks' shade {shade}.");
            glow.Add(ShadeChange(shade, glowFamily, places));
        }

        new EngineObjectFile<MorphBallEyeValues>(_tree, "objects/morph_ball_eye.json")
            .PictureOffset(pictures)
            .With(v => v.TransitionUpdates = MorphBallEyeWatchDefinitions.TransitionDuration)
            .With(v => v.BeamFullHalfWidth = 4 * 256)
            .With(v => v.BeamWidthGrowth = 64)
            .With(v => v.LightShades = 16)
            .With(v => v.GlowUpdates = FaceBlockGlowDefinitions.FrameDuration)
            .With(v => v.Glow = glow)
            .With(v => v.ActivationSound = EngineNames.SoundOrStop(EnemySoundEffectDefinitions.EyeActivationSound))
            .With(v => v.BeamStopSound = EngineNames.SoundOrStop(EnemySoundEffectDefinitions.EyeRaySoundStop))
            .With(v => v.Aims = [.. toLeft.Select(Shown)])
            .With(v => v.MountPicture = Shown(socket))
            .With(v => v.Mounts = mounts)
            .Timeline("closed", Look(MorphBallEyeSegment.FacingLeftClosed))
            .Timeline("opening", Look(MorphBallEyeSegment.FacingLeftActivating))
            .Timeline("closing", Look(MorphBallEyeSegment.FacingLeftDeactivating))
            .Write();
    }

    /// <summary>
    /// The doors of the Ceres station, which slide open as Samus comes near and shut behind her, and the door of
    /// Ridley's room, which shuts as she comes in and is an ordinary door once he has gone.
    /// </summary>
    /// <remarks>
    /// A door that faces left is one that faces right mirrored, which its scene does: the pictures are written once, as they
    /// face right (#5511). The door of Ridley's room is drawn alike and shows the same ones. The frames about the doors, which
    /// the cartridge draws with its rooms' blocks, are things of their own (<see cref="EngineLayouts.ThingsInBlocks"/>).
    /// </remarks>
    /// <exception cref="InvalidDataException">The old game's doors that face left are not those that face right mirrored, or Ridley's room's door is not one that faces right.</exception>
    private void WriteCeresDoors()
    {
        RoomEnemyDefinition definition = RoomEnemyDefinitionCatalog.ById[EnemyDefinitionId.CeresDoor];
        (int halfWidth, int halfHeight) = (definition.Radius.X, definition.Radius.Y);

        EngineObjectFile<BarrierValues> Door(string file, EngineSheetPictures pictures, HorizontalDirection facing)
        {
            AnimationSegments<CeresDoorSegment, EnemyFrameId, CeresDoorCue> segments = CeresDoorAnimations.Segments(facing);
            // It slides shut a picture at a time, and open the same way backwards; shut, it shows its last picture.
            List<(EnemyFrameId Frame, int Updates)> closing = FramesOf(segments.Beats(CeresDoorSegment.Close));
            List<(EnemyFrameId Frame, int Updates)> shut = FramesOf(segments.Beats(CeresDoorSegment.ClosedWait));
            if (closing.Count == 0 || shut.Count == 0)
                throw new InvalidDataException("A Ceres door has no pictures of itself shutting, or of itself shut.");

            // Open, and as its room is set up, it waits unseen the same while before it looks how near she is.
            int[] waits = [.. new[] { CeresDoorSegment.Open, CeresDoorSegment.Door }.Select(segment =>
                segments.Beats(segment).OfType<AnimationBeat<EnemyFrameId, CeresDoorCue>.Pause>().Single().Duration)];
            if (waits[0] != waits[1])
                throw new InvalidDataException("A Ceres door waits one while open and another as its room is set up, and the Godot door rests in one look for both.");
            int open = waits[0];
            return new EngineObjectFile<BarrierValues>(_tree, file)
                .PictureOffset(pictures)
                // Nothing wears it down: it opens only by itself.
                .With(v => v.MaxHealth = 1)
                .With(v => v.AnyHit = 0)
                .With(v => v.OpenSound = EngineNames.Sound(RoomSound.CeresDoorOpening))
                .Collider("Solid", -halfWidth, -halfHeight, 2 * halfWidth, 2 * halfHeight)
                // It was an enemy that ignores shots, solid to Samus alone: shut, a shot is spent on its size unseen
                // and a plasma beam flies on, by the reactions its old definition comes to.
                .Collider("Hurtbox", -halfWidth, -halfHeight, 2 * halfWidth, 2 * halfHeight)
                .With(v => v.Reactions = EngineReactions.Of(RoomEnemyDefinitionCatalog.CeresDoorAndWall))
                // Shut or open it rests the cartridge's wait between two looks at how near Samus is, and looks again
                // each time that has played through.
                .Timeline("closed", FramesTimeline(pictures, [shut[0]], loops: false))
                .Timeline("opening", FramesTimeline(pictures, Enumerable.Reverse(closing), loops: false))
                .Timeline("open", NothingShownFor(open))
                .Timeline("closing", FramesTimeline(pictures, closing, loops: false));
        }

        // The pictures of the doors that face right, written, and the same named for those that face left and for Ridley's room's.
        EngineSheetPictures DoorPictures()
        {
            const string folder = "objects/ceres_door";
            const string family = AssetFamilyNames.EnemySheetDirectoryName;
            string sheet = _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresDoor));
            string ridleys = _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresRidleyRoomDoor));
            static List<string> Poses(HorizontalDirection facing)
            {
                AnimationSegments<CeresDoorSegment, EnemyFrameId, CeresDoorCue> segments = CeresDoorAnimations.Segments(facing);
                return [.. FramesOf(segments.Beats(CeresDoorSegment.Close)).Concat(FramesOf(segments.Beats(CeresDoorSegment.ClosedWait)))
                    .Select(pose => EnemySheetDefinitions.FrameName(pose.Frame)).Distinct(StringComparer.Ordinal)];
            }

            List<string> toRight = Poses(HorizontalDirection.Right), toLeft = Poses(HorizontalDirection.Left);
            if (toRight.Count != toLeft.Count)
                throw new InvalidDataException("A Ceres door has more poses facing one way than the other.");
            EngineSheetPictures laidOut = _sheets.LayOut(family, folder, sheet);
            var paths = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach ((string right, string left) in toRight.Zip(toLeft))
            {
                if (_sheets.TurnedOver(family, (sheet, right), (sheet, left), across: true, down: false) != (0, 0))
                    throw new InvalidDataException($"The Ceres door's {left} is not its {right} mirrored.");
                if (_sheets.TurnedOver(family, (sheet, right), (ridleys, right), across: false, down: false) != (0, 0))
                    throw new InvalidDataException($"The door of Ridley's room is not drawn as the Ceres door's {right}.");
                string path = $"{folder}/{EngineSheets.FileName(right).Replace("_facing_right", "", StringComparison.Ordinal)}.png";
                _sheets.WriteTogether(_tree, family, path, laidOut, (sheet, right, 0));
                (paths[right], paths[left]) = (path, path);
            }

            return laidOut with { Paths = paths };
        }

        EngineSheetPictures door = DoorPictures();
        foreach (HorizontalDirection facing in new[] { HorizontalDirection.Left, HorizontalDirection.Right })
            Door($"objects/ceres_door_{EngineNames.Side(facing)}.json", door, facing).Write();

        // The door of Ridley's room faces right. Held shut, it first shows itself sliding shut and then stays so.
        List<(EnemyFrameId Frame, int Updates)> sealing =
            FramesOf(CeresDoorAnimations.Segments(HorizontalDirection.Right).Beats(CeresDoorSegment.RidleyRoomDoor));
        if (sealing.Count == 0)
            throw new InvalidDataException("The door of Ridley's room has no pictures of itself shutting.");
        Door("objects/ceres_ridley_room_door.json", door, HorizontalDirection.Right)
            .Timeline("sealing", FramesTimeline(door, sealing, loops: false))
            // Held shut, it looks whether Ridley has gone each time the cartridge's wait has played through.
            .Timeline("sealed", FramesTimeline(door, [(sealing[^1].Frame, CeresDoorAnimations.Segments(HorizontalDirection.Right)
                .Beats(CeresDoorSegment.RidleyRoomDoorWait).OfType<AnimationBeat<EnemyFrameId, CeresDoorCue>.Pause>().Single().Duration)], loops: false))
            .Write();

        // The blocked way to the elevator, which the station's self-destruct blows apart.
        EngineSheetPictures blocked = EnemyPictures("objects/ceres_elevator_door", EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresElevatorDoor));
        new EngineObjectFile<CeresElevatorDoorValues>(_tree, "objects/ceres_elevator_door.json")
            .PictureOffset(blocked)
            .With(v => v.BlockedPicture = PictureOf(blocked, EnemyFrameId.CeresElevatorDoorBlocked))
            .With(v => v.ExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion))
            .With(v => v.SmokeEffect = DustFile(DustExplosionAnimation.Smoke))
            .With(v => v.ExplosionSound = EngineNames.Sound(EnemySound.BigExplosion))
            .With(v => v.Glow = CeresElevatorRoomGlow())
            .Write();

        // Once Ridley has escaped the old game draws the station's doors in other colours. The pictures are written
        // once, in their sheets' own; the change of colours is written beside them, place by place, and the rooms'
        // doors are shown it where they are drawn.
        var doorSheets = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["objects/ceres_door"] =
            [
                _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresDoor)),
                _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresRidleyRoomDoor)),
            ],
            ["objects/ceres_elevator_door"] = [_sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresElevatorDoor))],
        };
        _tree.WriteData("objects/ceres_doors_escaping.json", new DoorColoursData
        {
            Colours = ShadeChange(SuperMetroid.Core.Areas.Ceres.Artwork.CeresDoorShades.Escaping.Key, AssetFamilyNames.EnemySheetDirectoryName, doorSheets),
        }.Serialize());
    }

    /// <summary>
    /// The steam of the Ceres station: a vent puffs, its plume reaching farther with each picture, and then rests.
    /// What it covers follows the plume; touching it is a hit that does no damage.
    /// </summary>
    /// <remarks>
    /// The old game's four ways are 28 pictures of 15 drawings (#5512). A vent that puffs right is one that puffs left turned over
    /// left for right, and one that puffs down is turned over top for bottom, which the game does to all such a vent shows
    /// (its scene says so). So its pictures are written as they lie before that: those of a vent to the right are the ones to
    /// the left; the first puff and the last wisp are each one picture in all four ways; and up and down share two more, the
    /// three they do not share being drawings of their own. The wisp is written as it lies for a vent up, where no pixel that
    /// touches another lies against the edge of its canvas, which would have that pixel lit otherwise.
    /// </remarks>
    /// <exception cref="InvalidDataException">Two of the old game's pictures written as one are not one drawing.</exception>
    private void WriteCeresSteam()
    {
        const string folder = "objects/ceres_steam";
        const string family = AssetFamilyNames.EnemySheetDirectoryName;
        string sheet = _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.SteamVent));
        EngineSheetPictures pictures = _sheets.LayOut(family, folder, sheet);
        (string Sheet, string Frame) Placed(EnemyFrameId frame) => (sheet, EnemySheetDefinitions.FrameName(frame));

        // The frames shown by another frame's picture, each with that frame.
        var drawnAs = new Dictionary<EnemyFrameId, EnemyFrameId>
        {
            [EnemyFrameId.CeresSteamRight] = EnemyFrameId.CeresSteamLeft,
            [EnemyFrameId.CeresSteamRightJetBursting] = EnemyFrameId.CeresSteamLeftJetBursting,
            [EnemyFrameId.CeresSteamRightJetLengthening] = EnemyFrameId.CeresSteamLeftJetLengthening,
            [EnemyFrameId.CeresSteamRightJetFull] = EnemyFrameId.CeresSteamLeftJetFull,
            [EnemyFrameId.CeresSteamRightPlumeDrifting] = EnemyFrameId.CeresSteamLeftPlumeDrifting,
            [EnemyFrameId.CeresSteamRightPlumeScattering] = EnemyFrameId.CeresSteamLeftPlumeScattering,
            [EnemyFrameId.CeresSteamLeftPlumeFading] = EnemyFrameId.CeresSteamUpPlumeFading,
            [EnemyFrameId.CeresSteamRightPlumeFading] = EnemyFrameId.CeresSteamUpPlumeFading,
            [EnemyFrameId.CeresSteamUp] = EnemyFrameId.CeresSteamLeft,
            [EnemyFrameId.CeresSteamDown] = EnemyFrameId.CeresSteamLeft,
            [EnemyFrameId.CeresSteamDownJetBursting] = EnemyFrameId.CeresSteamUpJetBursting,
            [EnemyFrameId.CeresSteamDownJetLengthening] = EnemyFrameId.CeresSteamUpJetLengthening,
            [EnemyFrameId.CeresSteamDownPlumeFading] = EnemyFrameId.CeresSteamUpPlumeFading,
        };

        // A picture is named for the ways that show it.
        string PathOf(EnemyFrameId frame)
        {
            string name = EngineSheets.FileName(EnemySheetDefinitions.FrameName(frame));
            if (frame == EnemyFrameId.CeresSteamLeft)
                name = "ceres_steam_puff";
            else if (frame == EnemyFrameId.CeresSteamUpPlumeFading)
                name = "ceres_steam_plume_fading";
            else if (drawnAs.ContainsValue(frame))
                name = name.Replace("_left_", "_sideways_", StringComparison.Ordinal).Replace("_up_", "_upright_", StringComparison.Ordinal);
            return $"{folder}/{name}.png";
        }

        // What a frame is shown as by a vent turned over as told: its picture, and how far from the pictures' own offset that lies
        // before the turn. One no other frame's picture shows has its own written, turned back.
        (string Picture, int X, int Y) Shown(EnemyFrameId frame, bool across, bool down)
        {
            if (drawnAs.TryGetValue(frame, out EnemyFrameId drawn))
            {
                (int x, int y) = _sheets.TurnedOver(family, Placed(drawn), Placed(frame), across, down)
                    ?? throw new InvalidDataException($"The steam picture {frame} is not the picture {drawn} turned over.");
                return (PathOf(drawn), across ? -x : x, down ? -y : y);
            }

            (int left, int top) = _sheets.WriteTurnedOver(_tree, family, PathOf(frame), pictures, Placed(frame), across, down);
            return (PathOf(frame), left - pictures.OffsetX, top - pictures.OffsetY);
        }

        RoomEnemyDefinition definition = RoomEnemyDefinitionCatalog.ById[EnemyDefinitionId.SteamVent];
        foreach ((string name, CeresSteamWay way, bool across, bool down) in new[]
                 {
                     ("up", CeresSteamWay.Up, false, false), ("down", CeresSteamWay.Down, false, true),
                     ("left", CeresSteamWay.Left, false, false), ("right", CeresSteamWay.Right, true, false),
                 })
        {
            var steps = new List<TimelineStepData>();
            foreach (IAnimationBeat<EnemyFrameId, CeresSteamCueKind> beat in way.Segments.Beats(CeresSteamSegment.Puffing))
            {
                if (beat is not AnimationBeat<EnemyFrameId, CeresSteamCueKind>.Frame frame)
                    throw new InvalidDataException("A puff of Ceres steam has a beat that is not a picture.");
                if (!CeresSteamCollisionDefinitions.Plumes.TryGetValue(frame.Shown, out EnemyHitboxRectangle? plume))
                    throw new InvalidDataException($"The steam picture {frame.Shown} has no plume given for it.");
                // The old rectangle names its last column and row; the Godot game's region is a width and a height.
                string reach = plume is { } covers
                    ? $"area:{covers.Left}:{covers.Top}:{covers.Right - covers.Left + 1}:{covers.Bottom - covers.Top + 1}"
                    : "safe";
                (string picture, int x, int y) = Shown(frame.Shown, across, down);
                var step = new TimelineStepData { Picture = picture, Updates = frame.Duration, Cues = SteamJets.Contains(frame.Shown) ? [reach, "jet"] : [reach] };
                if ((x, y) != (0, 0))
                    step.Offset = At(x, y);
                steps.Add(step);
            }

            // Between puffs it shows nothing and covers nothing.
            steps.Add(new TimelineStepData { Picture = "", Updates = CeresSteamAnimations.RestUpdates, Cues = ["safe"] });
            var steam = new EngineObjectFile<HazardValues>(_tree, $"objects/ceres_steam_{name}.json")
                .PictureOffset(pictures)
                .With(v => v.HitDamage = definition.Damage)
                .Timeline("rest", new TimelineData { Steps = steps, LoopsTo = 0 });
            if (definition.Damage == 0)
                steam.With(v => v.HitsWithoutDamage = true);
            steam.Write();
        }
    }
}
