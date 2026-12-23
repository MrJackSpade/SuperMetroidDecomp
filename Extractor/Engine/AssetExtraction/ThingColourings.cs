namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The colourings of a thing drawn with the rooms' own blocks (#5515, #5504), each with the sets of graphics that draw every picture
/// of the thing, and every map beside it, alike. The writing of the thing's pictures holds each set to it
/// (<see cref="EngineRoomObjects.InColourings"/>, <c>EngineAssetWriter.WriteFixturePicture</c>).
/// </summary>
/// <param name="Thing">The thing's name, as paths and the sets' files name it.</param>
/// <param name="Colourings">Each colouring's name, a folder's, and the sets that show it, as the game's files name them. A set is in one of them at most.</param>
internal sealed partial record ThingColourings(string Thing, (string Colouring, string[] Sets)[] Colourings)
{
    /// <summary>The colouring the set <paramref name="graphics"/> shows the thing in.</summary>
    /// <param name="graphics">The set's name as the game's files write it (<see cref="EngineRoomObjects.GraphicsName"/>).</param>
    /// <exception cref="InvalidDataException">The set is in none of the colourings.</exception>
    internal string In(string graphics)
    {
        foreach ((string colouring, string[] sets) in Colourings)
        {
            if (sets.Contains(graphics))
                return colouring;
        }

        throw new InvalidDataException($"The set of graphics {graphics} can show {Thing}, and no colouring of it is given for the set.");
    }
}
