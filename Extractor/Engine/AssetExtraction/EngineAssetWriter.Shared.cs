using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Deaths;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Samus.Drawing;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What many things share: the curve of speeds, the lesser effects, the deaths of enemies and what they drop.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The data file of the curve of speeds that hops, lunges and swings follow.</summary>
    internal const string SpeedCurveFile = "curves/quadratic.json";

    /// <summary>The lesser effects that are drawn alike in every room, which a death or a dud shot leaves; one whose pictures another shows comes before it.</summary>
    private static readonly RoomEffectActorKind[] SharedEffects =
    [
        RoomEffectActorKind.SmallExplosion, RoomEffectActorKind.Smoke, RoomEffectActorKind.DudShot, RoomEffectActorKind.SmokePuff,
        RoomEffectActorKind.BigDustCloud, RoomEffectActorKind.ShortBigDustCloud,
    ];

    /// <summary>
    /// The timelines that show another effect's pictures, each with that effect's own file (#5528). The old game kept a drawing
    /// of each explosion, cloud and splash for every kind of thing that leaves one; each is one set of pictures here, and what
    /// is each timeline's own is how long it shows them, where, and with what sounds.
    /// </summary>
    private static readonly Dictionary<string, string> ShowsPicturesOf = new(StringComparer.Ordinal)
    {
        [EffectFile(RoomEffectActorKind.ShortBigDustCloud)] = EffectFile(RoomEffectActorKind.BigDustCloud),
        [DustFile(DustExplosionAnimation.BigDustCloud)] = EffectFile(RoomEffectActorKind.BigDustCloud),
        [DustFile(DustExplosionAnimation.ShortBigDustCloud)] = EffectFile(RoomEffectActorKind.BigDustCloud),
        [DustFile(DustExplosionAnimation.DudShotTinyExplosion)] = EffectFile(RoomEffectActorKind.DudShot),
        [DustFile(DustExplosionAnimation.SmallExplosion)] = EffectFile(RoomEffectActorKind.SmallExplosion),
        [DeathFile(EnemyDeathExplosion.Small)] = EffectFile(RoomEffectActorKind.SmallExplosion),
        [DeathFile(EnemyDeathExplosion.Normal)] = DustFile(DustExplosionAnimation.BigExplosion),
        [DustFile(DustExplosionAnimation.Smoke)] = EffectFile(RoomEffectActorKind.Smoke),
        [DustFile(DustExplosionAnimation.SmallDustCloud)] = EffectFile(RoomEffectActorKind.SmokePuff),
        [DustFile(DustExplosionAnimation.CorpseDustCloud)] = SamusParticleFile(SamusParticleKind.Dust),
        [DustFile(DustExplosionAnimation.EyeDoorSmokePuff)] = SamusParticleFile(SamusParticleKind.SurfaceSplash),
        [DustFile(DustExplosionAnimation.MotherBrainRainbowBeamExplosion)] = BombBurstTimelineFile,
        [MissileBurstFile] = EffectFile(RoomEffectActorKind.SmallExplosion),
        [SuperMissileBurstFile] = DustFile(DustExplosionAnimation.BigExplosion),
        [MissileSmokeFile] = SamusParticleFile(SamusParticleKind.Dust),
    };

    /// <summary>
    /// The pickups' timelines some of whose frames show another thing's picture, each with that thing's own file and those
    /// frames (#5535): the energy scattered is one picture, whichever size of energy it is, a Power Bomb to be taken
    /// shows the pictures of one laid, and a Missile and a Super Missile to be taken, but as they flash, the picture of one
    /// fired, turned as it is fired straight up. The map a missile fired shines by, beside that picture, is none of the
    /// pickup's, which flashes by a map of another name.
    /// </summary>
    private static readonly Dictionary<string, (string Of, EnemyProjectileFrameId[] Frames)> ShowsSomePicturesOf = new(StringComparer.Ordinal)
    {
        [PickupTimelineFile(EnemyPickupKind.BigEnergy)] = (PickupTimelineFile(EnemyPickupKind.SmallEnergy), [EnemyProjectileFrameId.EnemyPickupEnergyScattered]),
        [PickupTimelineFile(EnemyPickupKind.PowerBomb)] = (PowerBombFuseFile,
            [EnemyProjectileFrameId.EnemyPickupPowerBombBright, EnemyProjectileFrameId.EnemyPickupPowerBombFading, EnemyProjectileFrameId.EnemyPickupPowerBombDim]),
        [PickupTimelineFile(EnemyPickupKind.Missile)] = (MissileUpFile, [EnemyProjectileFrameId.EnemyPickupMissile]),
        [PickupTimelineFile(EnemyPickupKind.SuperMissile)] = (SuperMissileUpFile, [EnemyProjectileFrameId.EnemyPickupSuperMissile]),
    };

    /// <summary>
    /// The pictures written of each thing whose pictures others show (<see cref="ShowsPicturesOf"/>,
    /// <see cref="ShowsSomePicturesOf"/>), and of each shown in sprites (<see cref="InSprites"/>), by the thing's file.
    /// </summary>
    private readonly Dictionary<string, List<PictureOfAShownDrawing>> _picturesShared = new(StringComparer.Ordinal);

    /// <summary>Keeps the pictures cut of a thing for the others that show them; does nothing for one whose pictures no other shows.</summary>
    /// <param name="file">The thing's own file.</param>
    /// <param name="pictures">Its pictures, as they were cut.</param>
    /// <param name="frames">The names of its frames, each of which shows something.</param>
    /// <param name="drawing">Gives what a frame draws.</param>
    private void KeepForOthers(string file, EngineSheetPictures pictures, IEnumerable<string> frames, Func<string, Drawing> drawing)
    {
        if (ShowsPicturesOf.ContainsValue(file) || ShowsSomePicturesOf.Values.Any(shown => shown.Of == file))
            _picturesShared[file] = [.. frames.Select(frame => new PictureOfAShownDrawing(
                pictures.Of(frame), pictures.OffsetX, pictures.OffsetY, pictures.Width, pictures.Height, drawing(frame)))];
    }

    /// <summary>A picture written of an effect whose pictures others show.</summary>
    /// <param name="Path">Its path in the asset tree.</param>
    /// <param name="OffsetX">Where its canvas's left edge lies from the place of what it shows.</param>
    /// <param name="OffsetY">Where its canvas's top edge lies from that place.</param>
    /// <param name="Width">Its canvas's width in pixels.</param>
    /// <param name="Height">Its canvas's height.</param>
    /// <param name="Shows">What is drawn on it.</param>
    private sealed partial record PictureOfAShownDrawing(string Path, int OffsetX, int OffsetY, int Width, int Height, Drawing Shows)
    {
        /// <summary>How many of its columns and rows lie clear before what is drawn on it, once the picture is turned in itself.</summary>
        /// <param name="turn">How it is turned.</param>
        internal (int Left, int Top) ClearBefore(PictureTurn turn)
        {
            int left = Shows.X - OffsetX, top = Shows.Y - OffsetY;
            int right = Width - left - Shows.Width, bottom = Height - top - Shows.Height;
            if (turn.HasFlag(PictureTurn.SwapAxes))
                (left, top, right, bottom) = (top, left, bottom, right);
            return (turn.HasFlag(PictureTurn.FlipX) ? right : left, turn.HasFlag(PictureTurn.FlipY) ? bottom : top);
        }
    }

    /// <summary>What a frame draws, cut to the pixels that show, and where it lies from the place of what the frame shows.</summary>
    /// <param name="X">Where its left edge lies.</param>
    /// <param name="Y">Where its top edge lies.</param>
    /// <param name="Width">Its width in pixels.</param>
    /// <param name="Height">Its height in pixels.</param>
    /// <param name="Pixels">Its pixels row by row, every clear one alike.</param>
    private sealed partial record Drawing(int X, int Y, int Width, int Height, RgbaPixel[] Pixels)
    {
        /// <summary>What is drawn on a frame's pixels.</summary>
        /// <param name="pixels">The frame's pixels, row by row.</param>
        /// <param name="width">The frame's width.</param>
        /// <param name="height">The frame's height.</param>
        /// <param name="originX">The place of what it shows, from the frame's left edge.</param>
        /// <param name="originY">That place, from the frame's top edge.</param>
        /// <exception cref="InvalidDataException">Every pixel is clear.</exception>
        internal static Drawing Of(RgbaPixel[] pixels, int width, int height, int originX, int originY)
        {
            int left = width, top = height, right = 0, bottom = 0;
            for (int pixel = 0; pixel < pixels.Length; pixel++)
            {
                if (pixels[pixel].A == 0)
                    continue;
                (int x, int y) = (pixel % width, pixel / width);
                (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x + 1), Math.Max(bottom, y + 1));
            }

            if (right == 0)
                throw new InvalidDataException("A frame cut to the pixels that show draws nothing.");
            var drawn = new RgbaPixel[(right - left) * (bottom - top)];
            for (int y = top; y < bottom; y++)
            {
                for (int x = left; x < right; x++)
                {
                    RgbaPixel shown = pixels[y * width + x];
                    drawn[(y - top) * (right - left) + x - left] = shown.A == 0 ? default : shown;
                }
            }

            return new Drawing(left - originX, top - originY, right - left, bottom - top, drawn);
        }

        /// <summary>Whether another frame draws the same, pixel for pixel, wherever each of them lies.</summary>
        /// <param name="other">What the other frame draws.</param>
        internal bool IsDrawnAs(Drawing other) => (Width, Height) == (other.Width, other.Height) && Pixels.AsSpan().SequenceEqual(other.Pixels);

        /// <summary>It mirrored left to right about the place of what the frame shows.</summary>
        internal Drawing Mirrored()
        {
            var turned = (RgbaPixel[])Pixels.Clone();
            for (int y = 0; y < Height; y++)
                Array.Reverse(turned, y * Width, Width);
            return this with { X = -(X + Width), Pixels = turned };
        }

        /// <summary>What of it lies to the left of the place of what the frame shows, which must be something.</summary>
        internal Drawing LeftOfPlace() => Of([.. Pixels.Select((pixel, at) => X + at % Width < 0 ? pixel : default)], Width, Height, -X, -Y);

        /// <summary>It turned in itself, its top left corner staying where it lies.</summary>
        /// <param name="turn">How it is turned.</param>
        internal Drawing Turned(PictureTurn turn)
        {
            var turned = new RgbaPixel[Pixels.Length];
            (int width, int height) = PictureTurns.Turn<RgbaPixel>(Pixels, Width, Height, turn, turned);
            return this with { Width = width, Height = height, Pixels = turned };
        }

        /// <summary>It turned about the place of what the frame shows, as a timeline's step turns what it shows.</summary>
        /// <param name="turn">How it is turned.</param>
        internal Drawing TurnedAboutPlace(PictureTurn turn)
        {
            Drawing turned = Turned(turn);
            (int x, int y) = turn.HasFlag(PictureTurn.SwapAxes) ? (Y, X) : (X, Y);
            return turned with
            {
                X = turn.HasFlag(PictureTurn.FlipX) ? -(x + turned.Width) : x,
                Y = turn.HasFlag(PictureTurn.FlipY) ? -(y + turned.Height) : y,
            };
        }

        /// <summary>Whether every pixel it draws is drawn alike on other pixels, with its corner at a place of theirs.</summary>
        /// <param name="pixels">The other pixels, row by row.</param>
        /// <param name="width">How many of them are in a row.</param>
        /// <param name="left">The column its left edge lies at, which may be off them.</param>
        /// <param name="top">The row its top edge lies at.</param>
        internal bool LiesOn(RgbaPixel[] pixels, int width, int left, int top)
        {
            if (left < 0 || top < 0 || left + Width > width || (top + Height) * width > pixels.Length)
                return false;
            for (int at = 0; at < Pixels.Length; at++)
            {
                if (Pixels[at].A != 0 && Pixels[at] != pixels[(top + at / Width) * width + left + at % Width])
                    return false;
            }

            return true;
        }

        /// <summary>Clears from other pixels every pixel it draws, with its corner at a place of theirs.</summary>
        /// <param name="pixels">The other pixels, row by row, on which it lies (<see cref="LiesOn"/>).</param>
        /// <param name="width">How many of them are in a row.</param>
        /// <param name="left">The column its left edge lies at.</param>
        /// <param name="top">The row its top edge lies at.</param>
        internal void TakeFrom(RgbaPixel[] pixels, int width, int left, int top)
        {
            for (int at = 0; at < Pixels.Length; at++)
            {
                if (Pixels[at].A != 0)
                    pixels[(top + at / Width) * width + left + at % Width] = default;
            }
        }

        /// <summary>The pieces of it that do not touch one another, not even at a corner, each where it lies in the whole.</summary>
        internal List<Drawing> Pieces()
        {
            var pieces = new List<Drawing>();
            var taken = new bool[Pixels.Length];
            for (int start = 0; start < Pixels.Length; start++)
            {
                if (taken[start] || Pixels[start].A == 0)
                    continue;
                var piece = new RgbaPixel[Pixels.Length];
                var next = new Stack<int>([start]);
                taken[start] = true;
                while (next.TryPop(out int pixel))
                {
                    piece[pixel] = Pixels[pixel];
                    (int across, int down) = (pixel % Width, pixel / Width);
                    for (int y = Math.Max(down - 1, 0); y <= Math.Min(down + 1, Height - 1); y++)
                    {
                        for (int x = Math.Max(across - 1, 0); x <= Math.Min(across + 1, Width - 1); x++)
                        {
                            int beside = y * Width + x;
                            if (taken[beside] || Pixels[beside].A == 0)
                                continue;
                            taken[beside] = true;
                            next.Push(beside);
                        }
                    }
                }

                pieces.Add(Of(piece, Width, Height, -X, -Y));
            }

            return pieces;
        }
    }

    /// <summary>The data file of the timeline of one of the old game's lesser effects.</summary>
    /// <param name="kind">Which effect, whose name the file takes.</param>
    internal static string EffectFile(RoomEffectActorKind kind) => $"effects/{EngineSheets.FileName(kind.ToString())}.json";

    /// <summary>The data file of the timeline of one of the old game's clouds of dust and bursts, which many things leave.</summary>
    /// <param name="animation">Which cloud or burst, whose name the file takes.</param>
    internal static string DustFile(DustExplosionAnimation animation) => $"effects/dust_{EngineSheets.FileName(animation.ToString())}.json";

    /// <summary>The data file of the timeline of one of the old game's deaths of an enemy.</summary>
    /// <param name="explosion">Which explosion the enemy goes in, whose name the file takes.</param>
    internal static string DeathFile(EnemyDeathExplosion explosion) => $"effects/enemy_death_{EngineSheets.FileName(explosion.ToString())}.json";

    /// <summary>The data file of one of the old game's pickups.</summary>
    /// <param name="kind">The energy or ammunition it gives, whose name the file takes.</param>
    internal static string PickupFile(EnemyPickupKind kind) => $"pickups/{EngineSheets.FileName(kind.ToString())}.json";

    /// <summary>The data file of the timeline that shows one of the old game's pickups.</summary>
    /// <param name="kind">The energy or ammunition it gives, whose name the file takes.</param>
    private static string PickupTimelineFile(EnemyPickupKind kind) => $"pickups/{EngineSheets.FileName(kind.ToString())}_timeline.json";

    /// <summary>Writes what many things share.</summary>
    private void WriteShared()
    {
        var speeds = new List<Pixels>();
        foreach (QuadraticCurveSpeed mark in QuadraticSpeedCurveDefinitions.Speeds)
            speeds.Add(EngineNames.Distance(mark.Speed));
        _tree.WriteData(SpeedCurveFile, new SpeedCurveData { Speeds = speeds }.Serialize());

        foreach (RoomEffectActorKind kind in SharedEffects)
        {
            (List<IAnimationBeat<RoomEffectActorPicture, NoAnimationCue>> lead, List<IAnimationBeat<RoomEffectActorPicture, NoAnimationCue>>? cycle) =
                EngineTimelines.Played(RoomEffectActorAnimations.Segments, RoomEffectActorAnimations.StartingWith(kind));
            if (cycle is not null)
                throw new InvalidDataException($"The lesser effect {kind} never ends, which an effect left in a room must.");
            string file = EffectFile(kind);
            _tree.WriteData(file, SharedTimeline(file, lead, null, EngineEnemy.EffectFrame, static (NoAnimationCue _) => null).Serialize());
        }

        // Two of the clouds show the pictures of Samus's dust and of what she throws up at a liquid's surface, and the
        // rainbow beam's explosion those of her bomb's burst.
        _ = SamusParticlePictures(SamusParticleKind.Dust);
        _ = SamusParticlePictures(SamusParticleKind.SurfaceSplash);
        _ = SharedShotPictures;
        foreach (DustExplosionAnimation animation in Enum.GetValues<DustExplosionAnimation>())
        {
            (List<IAnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>> lead, List<IAnimationBeat<EnemyProjectileFrameId, EnemyProjectileCommonCue>>? cycle) =
                EngineTimelines.Played(DustExplosionProjectileAnimations.Segments, DustExplosionProjectileAnimations.StartingAt[animation]);
            string file = DustFile(animation);
            // Each ends by taking itself away, which a timeline does by ending.
            _tree.WriteData(file, SharedTimeline(file, lead, cycle, EnemySheetDefinitions.ProjectileFrameName,
                static (EnemyProjectileCommonCue cue) => cue is EnemyProjectileCommonCue.Signal { Kind: EnemyProjectileCommonCueKind.Delete }
                    ? null
                    : throw new InvalidDataException($"A cloud of dust raises {cue}, which this does not know.")).Serialize());
        }

        foreach (EnemyDeathExplosion explosion in Enum.GetValues<EnemyDeathExplosion>())
        {
            (List<IAnimationBeat<EnemyProjectileFrameId, EnemyDeathAndDropCue>> lead, List<IAnimationBeat<EnemyProjectileFrameId, EnemyDeathAndDropCue>>? cycle) =
                EngineTimelines.Played(EnemyDeathAndDropAnimations.Segments, EnemyDeathAndDropAnimations.Explosions[explosion]);
            if (cycle is not null)
                throw new InvalidDataException($"The death {explosion} never ends.");
            string file = DeathFile(explosion);
            _tree.WriteData(file, SharedTimeline(file, lead, null, EnemySheetDefinitions.ProjectileFrameName, DeathCue).Serialize());
        }

        // A Power Bomb to be taken shows the pictures of one laid; the missiles' are cut above, with those every beam shares.
        _ = PowerBombPictures;
        WritePickup(EnemyPickupKind.SmallEnergy, "small energy", "energy", "reserve_energy", EnemyPickupDefinitions.SmallEnergyAmount, EnemySound.SmallEnergyPickup);
        WritePickup(EnemyPickupKind.BigEnergy, "big energy", "energy", "reserve_energy", EnemyPickupDefinitions.BigEnergyAmount, EnemySound.BigEnergyPickup);
        WritePickup(EnemyPickupKind.Missile, "missiles", "missiles", null, EnemyPickupDefinitions.MissileAmount, EnemySound.AmmoPickup);
        WritePickup(EnemyPickupKind.SuperMissile, "super missile", "super_missiles", null, EnemyPickupDefinitions.SuperMissileAmount, EnemySound.AmmoPickup);
        WritePickup(EnemyPickupKind.PowerBomb, "power bomb", "power_bombs", null, EnemyPickupDefinitions.PowerBombAmount, EnemySound.AmmoPickup);
    }

    /// <summary>What an event of a death becomes in the timeline its remains play. A death's sound joins only an empty queue.</summary>
    /// <param name="cue">An effect scattered, the drop, or one of a death's three sounds; any other throws.</param>
    private static string? DeathCue(EnemyDeathAndDropCue cue) => cue switch
    {
        EnemyDeathAndDropCue.SpawnEffectActor spawn => Scatter(spawn),
        EnemyDeathAndDropCue.Signal { Kind: EnemyDeathAndDropCueKind.BecomePickup } => "drop",
        EnemyDeathAndDropCue.Signal { Kind: EnemyDeathAndDropCueKind.PlayEnemyKilledSound } =>
            EngineNames.SoundCue(EnemyDeathsAndDrops.EnemyKilledSound, SoundRequestPriority.WhenIdle),
        EnemyDeathAndDropCue.Signal { Kind: EnemyDeathAndDropCueKind.PlaySmallExplosionSound } =>
            EngineNames.SoundCue(EnemySoundEffectDefinitions.DeathSmallExplosionSound, SoundRequestPriority.WhenIdle),
        EnemyDeathAndDropCue.Signal { Kind: EnemyDeathAndDropCueKind.PlayContactKilledSound } =>
            EngineNames.SoundCue(EnemySoundEffectDefinitions.DeathContactKilledSound, SoundRequestPriority.WhenIdle),
        _ => throw new InvalidDataException($"A death raises {cue}, which this does not know."),
    };

    /// <summary>
    /// The cue that scatters a lesser effect about a death. The Godot game settles the place as the old one does: across
    /// by the lowest digits of the number drawn and down by its second eight, over a span twice the reach.
    /// </summary>
    /// <param name="spawn">The effect, which must be one every room shares, and how far about the death it may fall.</param>
    /// <returns><c>scatter:</c>, the effect's file and the reach in pixels.</returns>
    private static string Scatter(EnemyDeathAndDropCue.SpawnEffectActor spawn)
    {
        int reach = spawn.Spread.Radius;
        if (!SharedEffects.Contains(spawn.EffectActor))
            throw new InvalidDataException($"A death scatters {spawn.EffectActor}, which is not written as an effect every room shares.");
        if (spawn.Spread.HorizontalScatter != RandomSampleField.OneOf(reach * 2) || spawn.Spread.VerticalScatter != RandomSampleField.SecondOf(reach * 2))
            throw new InvalidDataException($"A death scatters {spawn.EffectActor} over a span the Godot game's cue cannot say.");
        return $"scatter:{EffectFile(spawn.EffectActor)}:{reach}";
    }

    /// <summary>
    /// A timeline of pictures every room shares, cut into a folder named as the timeline's file is, with where those
    /// pictures lie from the place of what they show; or, of one that shows another effect's (<see cref="ShowsPicturesOf"/>),
    /// a timeline of that effect's pictures; or, of one shown in sprites, one of those (<see cref="InSprites"/>). The frames
    /// that show another thing's picture (<see cref="ShowsSomePicturesOf"/>) are not cut, and name that picture
    /// (<see cref="ShowAnothers"/>).
    /// </summary>
    /// <typeparam name="TFrame">What names a frame of the animation.</typeparam>
    /// <typeparam name="TEvent">What the animation raises beside its frames.</typeparam>
    /// <param name="file">The timeline's own file, whose path without its ending is the pictures' folder.</param>
    /// <param name="lead">The beats played once.</param>
    /// <param name="cycle">The beats played over and over after them, or null where it ends.</param>
    /// <param name="frameName">Gives a frame's name on the shared sheet.</param>
    /// <param name="cue">The cue an event becomes, or null for one the Godot game does not hear.</param>
    private TimelineData SharedTimeline<TFrame, TEvent>(
        string file, IReadOnlyList<IAnimationBeat<TFrame, TEvent>> lead, IReadOnlyList<IAnimationBeat<TFrame, TEvent>>? cycle, Func<TFrame, string> frameName,
        Func<TEvent, string?> cue)
        where TFrame : struct
        where TEvent : notnull
    {
        if (ShowsPicturesOf.TryGetValue(file, out string? shown))
            return ShowingPicturesOf(shown, file, EngineTimelines.Of(lead, cycle, frameName, cue), SpawnedDrawing);
        if (InSprites.TryGetValue(file, out ShownSprites? sprites))
            return ShownInSprites(file, sprites, EngineTimelines.Of(lead, cycle, frameName, cue));
        HashSet<string> others = ShowsSomePicturesOf.TryGetValue(file, out (string Of, EnemyProjectileFrameId[] Frames) some)
            ? [.. some.Frames.Select(EnemySheetDefinitions.ProjectileFrameName)]
            : [];
        IEnumerable<string> frames = lead.Concat(cycle ?? []).Select(beat => beat.ShownFrame).Where(frame => frame.HasValue).Select(frame => frameName(frame!.Value))
            .Where(frame => !others.Contains(frame));
        EngineSheetPictures pictures = _sheets.CutSpawned(_tree, file[..file.LastIndexOf('.')], EngineSheets.SharedSpawner, frames);
        KeepForOthers(file, pictures, pictures.Paths.Keys, SpawnedDrawing);

        // A frame that shows another thing's picture is left named as it is, and given that picture below.
        string PictureOf(TFrame frame)
        {
            string named = frameName(frame);
            return others.Contains(named) ? named : pictures.Of(named);
        }

        TimelineData timeline = EngineTimelines.Of(lead, cycle, PictureOf, cue);
        timeline.Offset = new() { X = pictures.OffsetX, Y = pictures.OffsetY };
        foreach (TimelineStepData step in timeline.Steps)
        {
            if (step.Picture is not { } named || !others.Contains(named))
                continue;
            ShowAnothers(step, some.Of, file, named, pictures);
        }

        return timeline;
    }

    /// <summary>
    /// Has a step of a timeline show the picture of another thing that draws exactly what the step's frame does, every pixel
    /// where the frame has it. A picture that draws it as it is, is the step's. One that draws it turned is shown as a piece of
    /// it, turned: as much of it as lies on the canvas of the timeline's own pictures, so that what is lit of it, and what a
    /// mod's look is handed, is a picture of the size the timeline's others are.
    /// </summary>
    /// <param name="step">The step, whose picture, pieces and offset are written.</param>
    /// <param name="shown">The file of the thing whose pictures are shown, already cut.</param>
    /// <param name="file">The timeline's own file, for the errors.</param>
    /// <param name="frame">The frame's name on the shared sheet.</param>
    /// <param name="own">The timeline's own pictures, whose corner is the timeline's offset.</param>
    /// <exception cref="InvalidDataException">
    /// The thing's pictures are not cut yet, none of them draws what the frame does, or one draws it turned and has not all of
    /// the canvas about it.
    /// </exception>
    private void ShowAnothers(TimelineStepData step, string shown, string file, string frame, EngineSheetPictures own)
    {
        Drawing drawn = SpawnedDrawing(frame);
        (PictureOfAShownDrawing picture, PictureTurn turn) = PictureThatDraws(shown, file, frame, drawn, PictureTurns.All);
        if (turn == PictureTurn.None)
        {
            (step.Picture, int x, int y) = PictureDrawn(shown, file, frame, drawn);
            if ((x, y) != (own.OffsetX, own.OffsetY))
                step.Offset = new() { X = x - own.OffsetX, Y = y - own.OffsetY };
            return;
        }

        // The canvas turned back to the way the picture lies, and from there the part of the picture it covers.
        (int clearLeft, int clearTop) = new PictureOfAShownDrawing(frame, own.OffsetX, own.OffsetY, own.Width, own.Height, drawn).ClearBefore(PictureTurns.Undoing(turn));
        (int width, int height) = turn.HasFlag(PictureTurn.SwapAxes) ? (own.Height, own.Width) : (own.Width, own.Height);
        int left = picture.Shows.X - picture.OffsetX - clearLeft, top = picture.Shows.Y - picture.OffsetY - clearTop;
        if (left < 0 || top < 0 || left + width > picture.Width || top + height > picture.Height)
            throw new InvalidDataException($"The timeline {file} shows {frame} as {picture.Path} turned, which has not all of the timeline's canvas about it.");
        (step.Picture, step.Pieces) = (null, [new TimelinePieceData { Picture = picture.Path, From = [left, top, width, height], Turn = (int)turn }]);
    }

    /// <summary>
    /// The picture of a thing's that draws exactly what a frame of another does, and where its canvas's corner must lie from
    /// the other's place for every pixel of it to lie where the frame's does.
    /// </summary>
    /// <param name="shown">The file of the thing whose pictures are shown, already cut.</param>
    /// <param name="file">The file of what shows them, for the errors.</param>
    /// <param name="frame">The frame's name, for the errors.</param>
    /// <param name="drawn">What the frame draws.</param>
    /// <exception cref="InvalidDataException">The thing's pictures are not cut yet, or none of them draws what the frame does.</exception>
    private (string Picture, int X, int Y) PictureDrawn(string shown, string file, string frame, Drawing drawn)
    {
        (PictureOfAShownDrawing picture, _) = PictureThatDraws(shown, file, frame, drawn, [PictureTurn.None]);
        return (picture.Path, picture.OffsetX + drawn.X - picture.Shows.X, picture.OffsetY + drawn.Y - picture.Shows.Y);
    }

    /// <summary>The picture of a thing's that, turned one of the ways given, draws exactly what a frame of another does, and that way.</summary>
    /// <param name="shown">The file of the thing whose pictures are shown, already cut.</param>
    /// <param name="file">The file of what shows them, for the errors.</param>
    /// <param name="frame">The frame's name, for the errors.</param>
    /// <param name="drawn">What the frame draws.</param>
    /// <param name="turns">The ways a picture may be turned in itself, the first that serves being taken.</param>
    /// <exception cref="InvalidDataException">The thing's pictures are not cut yet, or none of them draws what the frame does.</exception>
    private (PictureOfAShownDrawing Picture, PictureTurn Turn) PictureThatDraws(string shown, string file, string frame, Drawing drawn, IEnumerable<PictureTurn> turns)
    {
        if (!_picturesShared.TryGetValue(shown, out List<PictureOfAShownDrawing>? pictures))
            throw new InvalidDataException($"The timeline {file} shows the pictures of {shown}, which are not cut yet.");
        foreach (PictureTurn turn in turns)
        {
            if (pictures.Find(cut => cut.Shows.Turned(turn).IsDrawnAs(drawn)) is { } picture)
                return (picture, turn);
        }

        throw new InvalidDataException($"The timeline {file} shows {frame}, which no picture of {shown} draws pixel for pixel.");
    }

    /// <summary>What one of the pictures every room shares draws.</summary>
    /// <param name="frame">The picture's name on its sheet; one that shows nothing throws.</param>
    private Drawing SpawnedDrawing(string frame)
    {
        (RgbaPixel[] pixels, int width, int height) = _sheets.SpawnedFrame(EngineSheets.SharedSpawner, frame);
        (int x, int y) = _sheets.SpawnedOrigin(EngineSheets.SharedSpawner, frame);
        return Drawing.Of(pixels, width, height, x, y);
    }

    /// <summary>What a frame of one of the sheets of sprites draws.</summary>
    /// <param name="sheet">The sheet's name.</param>
    /// <param name="frame">The frame's name on it; one that shows nothing throws.</param>
    private Drawing SpriteDrawing(string sheet, string frame)
    {
        (int originX, int originY, int width, int height) = _sheets.FramePlace(SpriteFamily, sheet, frame);
        RgbaPixel[] pixels = _sheets.FramePixels(SpriteFamily, sheet, frame, width, height)
            ?? throw new InvalidDataException($"The frame {frame} of the sheet {sheet}, whose picture another thing shows, shows nothing.");
        return Drawing.Of(pixels, width, height, originX, originY);
    }

    /// <summary>
    /// A timeline as it shows another effect's pictures: at each step the one that draws exactly what the step's own frame
    /// does, laid so that every pixel of it lies where the frame's does. Where that is not one place for every step, those
    /// that lie elsewhere than the first have an offset of their own.
    /// </summary>
    /// <param name="shown">The file of the effect whose pictures it shows, already cut.</param>
    /// <param name="file">The timeline's own file, for the errors.</param>
    /// <param name="timeline">The timeline, each step's picture the name of its frame, and no step with an offset of its own; it is changed and given back.</param>
    /// <param name="drawing">Gives what the frame a step names draws.</param>
    /// <exception cref="InvalidDataException">The effect's pictures are not cut yet, or none of them draws what a step's frame does.</exception>
    private TimelineData ShowingPicturesOf(string shown, string file, TimelineData timeline, Func<string, Drawing> drawing)
    {
        (int X, int Y)? first = null;
        foreach (TimelineStepData step in timeline.Steps)
        {
            if (step.Picture is not { Length: > 0 } frame)
                continue;
            (step.Picture, int x, int y) = PictureDrawn(shown, file, frame, drawing(frame));
            (int X, int Y) at = (x, y);
            (int X, int Y) from = first ??= at;
            if (at != from)
                step.Offset = new() { X = at.X - from.X, Y = at.Y - from.Y };
        }

        (int X, int Y) placed = first ?? throw new InvalidDataException($"The timeline {file} shows no picture.");
        timeline.Offset = new() { X = placed.X, Y = placed.Y };
        return timeline;
    }

    /// <summary>Writes one of the pickups an enemy drops, and the timeline that shows it.</summary>
    /// <param name="kind">The old game's pickup.</param>
    /// <param name="name">What it is called in its data.</param>
    /// <param name="addsTo">The amount of Samus's it adds to, by the Godot game's name.</param>
    /// <param name="thenTo">The amount what is left over goes to once that is full, or null for none.</param>
    /// <param name="quantity">How much it gives.</param>
    /// <param name="sound">The sound of its being taken.</param>
    private void WritePickup(EnemyPickupKind kind, string name, string addsTo, string? thenTo, int quantity, SuperMetroid.Core.Audio.SoundEffectId sound)
    {
        string file = PickupFile(kind);
        string timelineFile = PickupTimelineFile(kind);
        (List<IAnimationBeat<EnemyProjectileFrameId, EnemyDeathAndDropCue>> lead, List<IAnimationBeat<EnemyProjectileFrameId, EnemyDeathAndDropCue>>? cycle) =
            EngineTimelines.Played(EnemyDeathAndDropAnimations.Segments, EnemyDeathAndDropAnimations.StartingAt[EnemyPickupDefinitions.Animations[kind].Animation]);
        _tree.WriteData(timelineFile, SharedTimeline(timelineFile, lead, cycle, EnemySheetDefinitions.ProjectileFrameName, DeathCue).Serialize());

        // A pickup is touched as far from its middle each way as the old game's drop is.
        EnemyProjectileDefinition drop = EnemyProjectileDefinitionCatalog.Definitions[RoomEnemyProjectileKind.EnemyDeathPickup];
        if (drop.Radius.X != drop.Radius.Y)
            throw new InvalidDataException("The old game's drop is not as wide as it is tall, which a pickup's one size cannot say.");
        var data = new PickupTypeData
        {
            Name = name,
            AddsTo = addsTo,
            Quantity = quantity,
            LastsUpdates = EnemyPickupDefinitions.Lifetime,
            Size = drop.Radius.X * 2,
            Timeline = timelineFile,
            // A pickup's sound joins only an empty queue.
            Sound = EngineNames.Sound(sound, SoundRequestPriority.WhenIdle),
        };
        if (thenTo is not null)
            data.ThenTo = thenTo;
        _tree.WriteData(file, data.Serialize());
    }

    /// <summary>What an enemy drops, as its data file says it; null for one that drops nothing.</summary>
    /// <param name="drops">The old enemy's drops: the chance of each pickup, or none.</param>
    internal static DropTableData? Drops(EnemyDrops drops)
    {
        if (drops is not EnemyDrops.Rolled { Chances: var chances })
            return null;
        return new()
        {
            OutOf = EnemyDropSelectionDefinitions.FullWeightBudget,
            Nothing = chances.Nothing,
            Minor = new(StringComparer.Ordinal)
            {
                [PickupFile(EnemyPickupKind.SmallEnergy)] = chances.SmallEnergy, [PickupFile(EnemyPickupKind.BigEnergy)] = chances.BigEnergy,
                [PickupFile(EnemyPickupKind.Missile)] = chances.Missile,
            },
            Major = new(StringComparer.Ordinal) { [PickupFile(EnemyPickupKind.SuperMissile)] = chances.SuperMissile, [PickupFile(EnemyPickupKind.PowerBomb)] = chances.PowerBomb },
            // While Samus is short of energy, only energy is offered.
            Need = new()
            {
                Name = "energy",
                Amounts = ["energy", "reserve_energy"],
                Below = EnemyDropSelectionDefinitions.CriticalEnergy,
                Until = EnemyDropSelectionDefinitions.RecoveredEnergy,
                Only = [PickupFile(EnemyPickupKind.SmallEnergy), PickupFile(EnemyPickupKind.BigEnergy)],
            },
        };
    }

    /// <summary>
    /// How an enemy dies, as its data file says it: the death the old game gives it when a shot destroys it, and the
    /// others the old game plays whatever the enemy: the small one for a power bomb or the grapple beam, and the one for
    /// Samus's own body. A Super Missile's kill raises the smaller explosions to the normal one
    /// (<see cref="EnemyDeathExplosions.RaisedBySuperMissile"/>), for an enemy that dies by the common shot death.
    /// </summary>
    /// <param name="explosion">The explosion a shot's kill gives it.</param>
    /// <param name="raisedBySuperMissile">Whether a Super Missile's kill raises it: not so for one whose death names its own explosion whatever killed it.</param>
    internal static EnemyEffectData Death(EnemyDeathExplosion explosion, bool raisedBySuperMissile = true)
    {
        var byKind = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["power_bomb"] = DeathFile(EnemyDeathExplosion.Small),
            ["grapple"] = DeathFile(EnemyDeathExplosion.Small),
            ["screw_attack"] = DeathFile(EnemyDeathExplosion.SamusContact),
            ["speed_boost"] = DeathFile(EnemyDeathExplosion.SamusContact),
            ["shinespark"] = DeathFile(EnemyDeathExplosion.SamusContact),
            ["charged_spin"] = DeathFile(EnemyDeathExplosion.SamusContact),
        };
        if (raisedBySuperMissile)
            byKind["super_missile"] = DeathFile(EnemyDeathExplosions.RaisedBySuperMissile(explosion));
        return new() { Effect = DeathFile(explosion), ByKind = byKind };
    }

    /// <summary>
    /// How an enemy dies whatever destroys it, by a shot, a power bomb, the grapple or Samus's own body: the one
    /// explosion of a death of its own, as the Rinka's removal always raises the small one.
    /// </summary>
    /// <param name="explosion">The explosion it always goes in.</param>
    internal static EnemyEffectData DeathWhateverDestroysIt(EnemyDeathExplosion explosion) => new() { Effect = DeathFile(explosion) };
}
