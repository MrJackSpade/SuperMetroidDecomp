using Rebirth.Values;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What an enemy launches: its shots, and the timelines that show them.</summary>
internal static partial class EngineEnemy
{
    /// <summary>
    /// Where something an enemy launches stands against Samus, as the Godot game names it: the old game draws each
    /// kind behind her and behind every enemy, or in front of her and of every enemy.
    /// </summary>
    /// <param name="old">The old game's definition of the projectile, of which the depth is read.</param>
    internal static Standing StandingOf(EnemyProjectileDefinition old) => old.Depth switch
    {
        EnemyProjectileDepth.BehindSamus => Standing.Hindmost,
        EnemyProjectileDepth.InFrontOfSamus => Standing.Foremost,
        _ => throw new InvalidDataException($"The old game draws something it launches at {old.Depth}, which has no name here."),
    };

    /// <summary>The name of the picture of a lesser effect's frame on the extracted sheets.</summary>
    /// <param name="picture">What the effect shows; one that is no enemy's frame throws.</param>
    internal static string EffectFrame(RoomEffectActorPicture picture) => picture.EnemyFrame is { } frame
        ? EnemySheetDefinitions.EffectActorFrameName(frame)
        : throw new InvalidDataException("A lesser effect shows a picture that is not on the enemies' sheets.");

    /// <summary>
    /// The offset of a projectile's pictures that leaves them where its timeline puts them: without one a projectile
    /// centres its pictures on itself.
    /// </summary>
    internal static Point NoOffset() => new() { X = 0, Y = 0 };

    /// <summary>The height of the view, in pixels.</summary>
    private const int ViewHeight = 224;

    /// <summary>
    /// Makes a projectile one the old game takes away once it is out of the enemies' view of the room, which is the
    /// screen and as far again below it as that view is taller than the screen.
    /// </summary>
    /// <param name="projectile">The projectile, whose margins about the view are set.</param>
    internal static void GoneOutOfView(ProjectileData projectile)
    {
        projectile.ViewMargin = 0;
        projectile.ViewMarginBelow = EnemyView.Extent - ViewHeight;
    }

    /// <summary>Makes a projectile one the old game takes away only once it has fallen its limit below the top of the view.</summary>
    /// <param name="projectile">The projectile, which no other side of the view then takes away.</param>
    internal static void GoneFarBelowView(ProjectileData projectile)
    {
        projectile.ViewMargin = -1;
        projectile.ViewMarginBelow = EnemyProjectileOffScreenDefinitions.VerticalDeletionDepth - ViewHeight;
    }

    /// <summary>The cue of something launched that only ever takes itself away, which a timeline does by ending.</summary>
    /// <param name="cue">The event raised; any but its taking itself away throws.</param>
    /// <returns>Always null: the timeline raises nothing.</returns>
    internal static string? EndsOnly(EnemyProjectileCommonCue cue) => cue is EnemyProjectileCommonCue.Signal { Kind: EnemyProjectileCommonCueKind.Delete }
        ? null
        : throw new InvalidDataException($"Something launched raises {cue}, which this does not know.");
}

/// <summary>What an enemy launches: its shots, and the timelines that show them.</summary>
internal sealed partial class EngineEnemy<TValues>
    where TValues : EnemyValues, new()
{
    /// <summary>Its shots so far, by the name the Godot enemy fires each by.</summary>
    private readonly Dictionary<string, ShotData> _shots = new(StringComparer.Ordinal);

    /// <summary>The folder its pictures and the timelines of what it launches are written under: its file's name without the ending.</summary>
    internal string Folder => _file[.._file.LastIndexOf('.')];

    /// <summary>
    /// Adds one of its shots, by the name the Godot enemy fires it by: the hit and the size the old game gives the
    /// projectile of <paramref name="kind"/>, whether it lives on after hurting Samus, and whether her shots meet it.
    /// One her shots meet is destroyed by them, as the old game's is unless its own code makes it a dud.
    /// It is not taken away for leaving the view, since the old game's is not. <paramref name="more"/> adds whatever
    /// else the shot and its projectile are given.
    /// </summary>
    /// <param name="name">The name; a shot already of that name is replaced.</param>
    /// <param name="kind">The old game's projectile.</param>
    /// <param name="more">Given this enemy, the shot and its projectile, to change either; null for a shot left as it is.</param>
    internal EngineEnemy<TValues> Shot(string name, RoomEnemyProjectileKind kind, Action<EngineEnemy<TValues>, ShotData, ProjectileData>? more = null)
    {
        EnemyProjectileDefinition old = EnemyProjectileDefinitionCatalog.Definitions[kind];
        var projectile = new ProjectileData
        {
            // Something of no size still lies somewhere: one pixel.
            Width = Math.Max(1, old.Radius.X * 2),
            Height = Math.Max(1, old.Radius.Y * 2),
            MeetingTarget = old.Properties.HasFlag(EnemyProjectilePropertyFlags.PersistsOnContact) ? ProjectileTarget.PassesThroughAndRehits : ProjectileTarget.Ends,
            MetByShot = old.Properties.HasFlag(EnemyProjectilePropertyFlags.BlocksShots) ? ProjectileMetBy.Destroyed : ProjectileMetBy.Ignored,
            ViewMargin = -1,
            Standing = EngineEnemy.StandingOf(old),
        };
        if (old.Properties.HasFlag(EnemyProjectilePropertyFlags.HarmlessToSamus))
            projectile.DeliversHit = false;
        var shot = new ShotData { Damage = old.Damage, Projectile = projectile };
        more?.Invoke(this, shot, projectile);
        _shots[name] = shot;
        return this;
    }

    /// <summary>
    /// Writes the timeline of something it launches, under its own folder, with pictures cut from the sheets of what
    /// it spawns, and returns the timeline's data file.
    /// </summary>
    /// <typeparam name="TSegment">What names a segment of the animations.</typeparam>
    /// <typeparam name="TEvent">What the animations raise beside their frames.</typeparam>
    /// <typeparam name="TBeat">The kind of beat the segments are made of.</typeparam>
    /// <typeparam name="TShown">The kind of beat that shows a frame.</typeparam>
    /// <param name="name">The timeline's name, which its file and its pictures' folder have.</param>
    /// <param name="segments">The beats of every segment of the old animations.</param>
    /// <param name="animation">The animation, by the segments it plays.</param>
    /// <param name="cue">The cue an event becomes, or null for one the Godot game does not hear.</param>
    /// <param name="shade">The key of the shade the pictures are cut in, or null for the sheet's own colours.</param>
    internal string SpawnedTimeline<TSegment, TEvent, TBeat, TShown>(
        string name, AnimationSegmentPlay<TSegment, EnemyProjectileFrameId, TEvent, TBeat, TShown> segments, Animation<TSegment> animation,
        Func<TEvent, string?> cue, string? shade = null)
        where TSegment : struct
        where TEvent : notnull
        where TBeat : class, IAnimationBeat<EnemyProjectileFrameId, TEvent>
        where TShown : class
    {
        (List<IAnimationBeat<EnemyProjectileFrameId, TEvent>> lead, List<IAnimationBeat<EnemyProjectileFrameId, TEvent>>? cycle) =
            EngineTimelines.Played(segments, animation);
        return SpawnedTimeline(name, lead, cycle, cue, shade);
    }

    /// <summary>Writes the timeline of something it launches from the beats it plays once and then, where it does, over and over.</summary>
    /// <typeparam name="TEvent">What the animation raises beside its frames.</typeparam>
    /// <param name="name">The timeline's name, which its file and its pictures' folder have.</param>
    /// <param name="lead">The beats played once.</param>
    /// <param name="cycle">The beats played over and over after them, or null where it ends.</param>
    /// <param name="cue">The cue an event becomes, or null for one the Godot game does not hear.</param>
    /// <param name="shade">The key of the shade the pictures are cut in, or null for the sheet's own colours.</param>
    /// <returns>The timeline's data file.</returns>
    internal string SpawnedTimeline<TEvent>(
        string name, IReadOnlyList<IAnimationBeat<EnemyProjectileFrameId, TEvent>> lead, IReadOnlyList<IAnimationBeat<EnemyProjectileFrameId, TEvent>>? cycle,
        Func<TEvent, string?> cue, string? shade = null)
        where TEvent : notnull =>
        SpawnedTimelineAt($"{Folder}/{name}.json", lead, cycle, EnemySheetDefinitions.ProjectileFrameName, cue, shade);

    /// <summary>
    /// Writes a timeline of pictures from the sheets of what it spawns to a data file of any name, cutting the
    /// pictures into a folder named as the file is, and returns the file. With a <paramref name="shade"/> the
    /// pictures are cut as that shade of their sheet shows them: what the old game draws in a look of its own, as the
    /// projectiles' shared colours, and not in its sheet's own. With a <paramref name="pictureFolder"/> they are cut
    /// into that folder instead: the same pictures another of its timelines cut there and shows.
    /// </summary>
    /// <typeparam name="TFrame">What names a frame of the animation.</typeparam>
    /// <typeparam name="TEvent">What the animation raises beside its frames.</typeparam>
    /// <param name="file">The timeline's data file.</param>
    /// <param name="lead">The beats played once.</param>
    /// <param name="cycle">The beats played over and over after them, or null where it ends.</param>
    /// <param name="frameName">Gives a frame's name on the sheets.</param>
    /// <param name="cue">The cue an event becomes, or null for one the Godot game does not hear.</param>
    /// <param name="shade">The key of the shade the pictures are cut in, or null for the sheet's own colours.</param>
    /// <param name="pictureFolder">The folder the pictures are cut into, or null for the one named as the file is.</param>
    internal string SpawnedTimelineAt<TFrame, TEvent>(
        string file, IReadOnlyList<IAnimationBeat<TFrame, TEvent>> lead, IReadOnlyList<IAnimationBeat<TFrame, TEvent>>? cycle, Func<TFrame, string> frameName,
        Func<TEvent, string?> cue, string? shade = null, string? pictureFolder = null)
        where TFrame : struct
        where TEvent : notnull
    {
        IEnumerable<string> frames = lead.Concat(cycle ?? []).Select(beat => beat.ShownFrame).Where(frame => frame.HasValue)
            .Select(frame => frameName(frame!.Value));
        string folder = pictureFolder ?? file[..file.LastIndexOf('.')], spawner = EnemyDefinitionIdKeys.Written.Of(_id);
        EngineSheetPictures pictures = shade is null
            ? _sheets.CutSpawned(_tree, folder, spawner, frames)
            : _sheets.CutSpawnedShade(_tree, folder, spawner, frames, shade);
        TimelineData timeline = EngineTimelines.Of(lead, cycle, frame => pictures.Of(frameName(frame)), cue);
        timeline.Offset = new Point { X = pictures.OffsetX, Y = pictures.OffsetY };
        _tree.WriteData(file, timeline.Serialize());
        return file;
    }

    /// <summary>
    /// Writes the timeline of one of the old game's lesser effects as this enemy's rooms draw it, under its own
    /// folder, and returns the timeline's data file.
    /// </summary>
    /// <param name="name">The timeline's name, which its file and its pictures' folder have.</param>
    /// <param name="kind">The lesser effect.</param>
    internal string SpawnedEffect(string name, RoomEffectActorKind kind)
    {
        (List<IAnimationBeat<RoomEffectActorPicture, NoAnimationCue>> lead, List<IAnimationBeat<RoomEffectActorPicture, NoAnimationCue>>? cycle) =
            EngineTimelines.Played(RoomEffectActorAnimations.Segments, RoomEffectActorAnimations.StartingWith(kind));
        return SpawnedTimelineAt($"{Folder}/{name}.json", lead, cycle, EngineEnemy.EffectFrame, static (NoAnimationCue _) => null);
    }

    /// <summary>
    /// Adds a timeline of its own that is one of the old game's lesser effects: something drawn with the enemy as a
    /// part of it. Its pictures are on the sheets of what the enemy spawns and are cut to a size of their own, so the
    /// timeline says where they lie beyond where the enemy's own pictures do.
    /// </summary>
    /// <param name="name">The name the Godot enemy plays it by.</param>
    /// <param name="kind">The lesser effect.</param>
    internal EngineEnemy<TValues> SpawnedLook(string name, RoomEffectActorKind kind)
    {
        (List<IAnimationBeat<RoomEffectActorPicture, NoAnimationCue>> lead, List<IAnimationBeat<RoomEffectActorPicture, NoAnimationCue>>? cycle) =
            EngineTimelines.Played(RoomEffectActorAnimations.Segments, RoomEffectActorAnimations.StartingWith(kind));
        return SpawnedLook(name, lead, cycle, EngineEnemy.EffectFrame, static (NoAnimationCue _) => null);
    }

    /// <summary>
    /// Adds a timeline of its own that the old game drew as something the enemy launched and kept by it: a part of
    /// it, shown by pictures on the sheets of what it spawns.
    /// </summary>
    /// <typeparam name="TSegment">What names a segment of the animations.</typeparam>
    /// <typeparam name="TEvent">What the animations raise beside their frames.</typeparam>
    /// <typeparam name="TBeat">The kind of beat the segments are made of.</typeparam>
    /// <typeparam name="TShown">The kind of beat that shows a frame.</typeparam>
    /// <param name="name">The name the Godot enemy plays it by.</param>
    /// <param name="segments">The beats of every segment of the old animations.</param>
    /// <param name="animation">The animation, by the segments it plays.</param>
    /// <param name="cue">The cue an event becomes, or null for one the Godot game does not hear.</param>
    internal EngineEnemy<TValues> SpawnedLook<TSegment, TEvent, TBeat, TShown>(
        string name, AnimationSegmentPlay<TSegment, EnemyProjectileFrameId, TEvent, TBeat, TShown> segments, Animation<TSegment> animation,
        Func<TEvent, string?> cue)
        where TSegment : struct
        where TEvent : notnull
        where TBeat : class, IAnimationBeat<EnemyProjectileFrameId, TEvent>
        where TShown : class
    {
        (List<IAnimationBeat<EnemyProjectileFrameId, TEvent>> lead, List<IAnimationBeat<EnemyProjectileFrameId, TEvent>>? cycle) =
            EngineTimelines.Played(segments, animation);
        return SpawnedLook(name, lead, cycle, EnemySheetDefinitions.ProjectileFrameName, cue);
    }

    /// <summary>
    /// Adds a timeline of its own whose pictures are on the sheets of what it spawns. They are cut to a size of their
    /// own, so the timeline says where they lie beyond where the enemy's own pictures do.
    /// </summary>
    /// <typeparam name="TFrame">What names a frame of the animation.</typeparam>
    /// <typeparam name="TEvent">What the animation raises beside its frames.</typeparam>
    /// <param name="name">The name the Godot enemy plays it by, which its pictures' folder has too.</param>
    /// <param name="lead">The beats played once.</param>
    /// <param name="cycle">The beats played over and over after them, or null where it ends.</param>
    /// <param name="frameName">Gives a frame's name on the sheets.</param>
    /// <param name="cue">The cue an event becomes, or null for one the Godot game does not hear.</param>
    internal EngineEnemy<TValues> SpawnedLook<TFrame, TEvent>(
        string name, IReadOnlyList<IAnimationBeat<TFrame, TEvent>> lead, IReadOnlyList<IAnimationBeat<TFrame, TEvent>>? cycle, Func<TFrame, string> frameName,
        Func<TEvent, string?> cue)
        where TFrame : struct
        where TEvent : notnull
    {
        IEnumerable<string> frames = lead.Concat(cycle ?? []).Select(beat => beat.ShownFrame).Where(frame => frame.HasValue).Select(frame => frameName(frame!.Value));
        EngineSheetPictures pictures = _sheets.CutSpawned(_tree, $"{Folder}/{name}", EnemyDefinitionIdKeys.Written.Of(_id), frames);
        TimelineData timeline = EngineTimelines.Of(lead, cycle, frame => pictures.Of(frameName(frame)), cue);
        timeline.Offset = new Point { X = pictures.OffsetX - Pictures.OffsetX, Y = pictures.OffsetY - Pictures.OffsetY };
        return Timeline(name, timeline);
    }

    /// <summary>
    /// Writes the timeline of something it launches that is one picture and never changes, under its own folder, and
    /// returns the timeline's data file.
    /// </summary>
    /// <param name="name">The timeline's name, which its file and its picture's folder have.</param>
    /// <param name="frame">The one frame it shows.</param>
    internal string SpawnedPicture(string name, EnemyProjectileFrameId frame) =>
        SpawnedTimeline<NoAnimationCue>(name, [new AnimationBeat<EnemyProjectileFrameId, NoAnimationCue>.HeldFrame(frame)], null, static _ => null);

    /// <summary>
    /// Writes the data file of a projectile that is a scene of its own in the Godot project: <paramref name="json"/>,
    /// the class its type reads, serialized.
    /// </summary>
    /// <param name="file">The projectile's data file, as its scene names it.</param>
    /// <param name="json">What the file is to hold.</param>
    internal EngineEnemy<TValues> ProjectileData(string file, string json)
    {
        _tree.WriteData(file, json);
        return this;
    }
}
