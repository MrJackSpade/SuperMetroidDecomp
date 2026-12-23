using Rebirth.Values;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The data file of a room object of the Godot game, given its values, colliders and timelines a part at a time.
/// </summary>
/// <typeparam name="TValues">The class its Godot type reads the file as.</typeparam>
internal sealed partial class EngineObjectFile<TValues>
    where TValues : RoomObjectValues, new()
{
    /// <summary>The tree the file is written into.</summary>
    private readonly EngineAssetTree _tree;
    /// <summary>The file's path in the tree.</summary>
    private readonly string _file;
    /// <summary>Its timelines so far, by the name the Godot game plays each by.</summary>
    private readonly Dictionary<string, TimelineData> _timelines = new(StringComparer.Ordinal);
    /// <summary>The scene's colliders it sizes, by their name in the scene.</summary>
    private readonly Dictionary<string, Box> _colliders = new(StringComparer.Ordinal);

    /// <summary>The data file <paramref name="file"/>.</summary>
    /// <param name="tree">The tree it is written into.</param>
    /// <param name="file">The data file, as the Godot project names it.</param>
    internal EngineObjectFile(EngineAssetTree tree, string file)
    {
        _tree = tree;
        _file = file;
    }

    /// <summary>The file's values so far.</summary>
    internal TValues Data { get; } = new();

    /// <summary>Gives it values of the class its type reads.</summary>
    /// <param name="give">Sets one or more of the values.</param>
    internal EngineObjectFile<TValues> With(Action<TValues> give)
    {
        give(Data);
        return this;
    }

    /// <summary>
    /// Says where its pictures' top-left corner lies from where it stands: the offset of pictures cut from an old
    /// enemy's sheet, which all share it.
    /// </summary>
    /// <param name="pictures">The pictures cut, of which the offset alone is read.</param>
    internal EngineObjectFile<TValues> PictureOffset(EngineSheetPictures pictures)
    {
        Data.PictureOffset = new Point { X = pictures.OffsetX, Y = pictures.OffsetY };
        return this;
    }

    /// <summary>Sizes one of the scene's colliders, from the object's place.</summary>
    /// <param name="name">The collider's name in the scene.</param>
    /// <param name="left">Its left edge, in pixels to the right of the object's place, or left of it below nought.</param>
    /// <param name="top">Its top edge, in pixels below the object's place, or above it below nought.</param>
    /// <param name="width">Its width in pixels.</param>
    /// <param name="height">Its height in pixels.</param>
    internal EngineObjectFile<TValues> Collider(string name, int left, int top, int width, int height)
    {
        _colliders[name] = EngineEnemy.Box(left, top, width, height);
        return this;
    }

    /// <summary>Adds a timeline, under the name the Godot game plays it by.</summary>
    /// <param name="name">The name; a timeline already of that name is replaced.</param>
    /// <param name="timeline">The timeline, which is kept and not copied.</param>
    internal EngineObjectFile<TValues> Timeline(string name, TimelineData timeline)
    {
        _timelines[name] = timeline;
        return this;
    }

    /// <summary>Writes the file.</summary>
    internal void Write()
    {
        if (_colliders.Count > 0)
            Data.Colliders = _colliders;
        if (_timelines.Count > 0)
            Data.Timelines = _timelines;
        _tree.WriteData(_file, Data.Serialize());
    }
}
