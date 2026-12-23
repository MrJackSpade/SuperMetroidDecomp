using Rebirth.Values;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What a thing launches whose pictures are kept apart from its own, and shots written as files of their own.</summary>
internal sealed partial class EngineEnemy<TValues>
    where TValues : EnemyValues, new()
{
    /// <summary>
    /// Writes the timeline of something it launches, as <c>SpawnedTimeline</c> does, with pictures cut from the
    /// sheets of what another of the old game's things spawns: the old game drew some of what a boss throws from a
    /// sheet named for the thing thrown from. One that <paramref name="rests"/> holds its last picture instead of
    /// ending.
    /// </summary>
    /// <typeparam name="TSegment">What names a segment of the animations.</typeparam>
    /// <typeparam name="TEvent">What the animations raise beside their frames.</typeparam>
    /// <typeparam name="TBeat">The kind of beat the segments are made of.</typeparam>
    /// <typeparam name="TShown">The kind of beat that shows a frame.</typeparam>
    /// <param name="spawner">The name the assets keep what the other thing spawns under.</param>
    /// <param name="name">The timeline's name, which its file and its pictures' folder have, under this enemy's folder.</param>
    /// <param name="segments">The beats of every segment of the old animations.</param>
    /// <param name="animation">The animation, by the segments it plays.</param>
    /// <param name="cue">The cue an event becomes, or null for one the Godot game does not hear.</param>
    /// <param name="rests">Whether it holds its last picture; one that goes round then throws.</param>
    /// <returns>The timeline's data file.</returns>
    internal string SpawnedTimelineFrom<TSegment, TEvent, TBeat, TShown>(
        string spawner, string name, AnimationSegmentPlay<TSegment, EnemyProjectileFrameId, TEvent, TBeat, TShown> segments, Animation<TSegment> animation,
        Func<TEvent, string?> cue, bool rests = false)
        where TSegment : struct
        where TEvent : notnull
        where TBeat : class, IAnimationBeat<EnemyProjectileFrameId, TEvent>
        where TShown : class
    {
        (List<IAnimationBeat<EnemyProjectileFrameId, TEvent>> lead, List<IAnimationBeat<EnemyProjectileFrameId, TEvent>>? cycle) =
            EngineTimelines.Played(segments, animation);
        string file = $"{Folder}/{name}.json";
        IEnumerable<string> frames = lead.Concat(cycle ?? []).Select(beat => beat.ShownFrame).Where(frame => frame.HasValue)
            .Select(frame => EnemySheetDefinitions.ProjectileFrameName(frame!.Value));
        EngineSheetPictures pictures = _sheets.CutSpawned(_tree, $"{Folder}/{name}", spawner, frames);
        TimelineData timeline = EngineTimelines.Of(lead, cycle, frame => pictures.Of(EnemySheetDefinitions.ProjectileFrameName(frame)), cue);
        timeline.Offset = new Point { X = pictures.OffsetX, Y = pictures.OffsetY };
        if (rests)
            EngineEnemy.Resting(timeline);
        _tree.WriteData(file, timeline.Serialize());
        return file;
    }

    /// <summary>The name the assets keep what the old enemy spawns under.</summary>
    internal string Spawner => SuperMetroid.Core.Enemies.EnemyDefinitionIdKeys.Written.Of(_id);

    /// <summary>
    /// Writes one of its shots to a file of its own, under its folder, and takes it out of its own list: a shot that
    /// something it launches fires in its turn, and names by its file.
    /// </summary>
    /// <param name="name">The name the shot was added by, which the file has too.</param>
    /// <returns>The shot's data file.</returns>
    /// <exception cref="InvalidDataException">It has no shot of that name.</exception>
    internal string ShotFile(string name)
    {
        if (!_shots.Remove(name, out ShotData? shot))
            throw new InvalidDataException($"The file {_file} has no shot named {name} to write to a file of its own.");
        string file = $"{Folder}/{name}.json";
        _tree.WriteData(file, shot.Serialize());
        return file;
    }

    /// <summary>The projectile one of its shots is, to change it once the shot has been added.</summary>
    /// <param name="name">The name the shot was added by; one there is no shot of throws.</param>
    internal ProjectileData ShotProjectile(string name) =>
        (_shots.TryGetValue(name, out ShotData? shot) ? shot.Projectile : null)
        ?? throw new InvalidDataException($"The file {_file} has no shot named {name}, or it has no projectile.");
}

/// <summary>What a thing launches whose pictures are kept apart from its own.</summary>
internal static partial class EngineEnemy
{
    /// <summary>
    /// Makes a timeline that ends one that rests on its last picture instead. The old game's thrown things hold their
    /// last picture for as long as they fly; the Godot game's are over when their timeline is.
    /// </summary>
    /// <param name="timeline">The timeline, which is changed in place.</param>
    /// <returns>The same timeline.</returns>
    /// <exception cref="InvalidDataException">The timeline already goes round.</exception>
    internal static TimelineData Resting(TimelineData timeline)
    {
        if (timeline.LoopsTo is not null)
            throw new InvalidDataException("A timeline that goes round is asked to rest on its last picture.");
        timeline.LoopsTo = timeline.Steps.Count - 1;
        return timeline;
    }
}
