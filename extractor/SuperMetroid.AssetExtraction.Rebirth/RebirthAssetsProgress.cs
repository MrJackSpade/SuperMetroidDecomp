namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// How far the making of the Godot game's assets has come (<see cref="RebirthAssets.Make"/>): the assets are written
/// from the ROM in a fixed number of parts, and file by file.
/// </summary>
/// <param name="Doing">What is being done, in words to show.</param>
/// <param name="Part">How many parts of the writing have started.</param>
/// <param name="Parts">How many parts the writing has.</param>
/// <param name="Files">How many files have been written.</param>
public readonly partial record struct RebirthAssetsProgress(string Doing, int Part, int Parts, int Files);
