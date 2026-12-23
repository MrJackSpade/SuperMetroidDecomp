using System.Text.Json;
using Engine.Content;
using Engine.Tests;
using Godot;

namespace Game.Tests;

/// <summary>
/// The pictures' tags the extractor writes beside their names for tools (#4755, <see cref="PictureNames.TagsFile"/>), which
/// the game never reads: checked against the names and the data files of the assets made.
/// </summary>
public sealed class PictureTagsChecks
{
    /// <summary>
    /// Every name of the pictures' names stored in a file is tagged under the file its id names, at the size it gives, and one
    /// drawn from others is not tagged, the pictures it is drawn from being drawn by the list of names (#5565); with the sheet's frame
    /// it is cut from or how it was made; a map names the picture it lies beside, whose maps name it again; and every data
    /// file a name is drawn by is one of the assets.
    /// </summary>
    [Check]
    public void EveryNameIsTaggedUnderItsFileWithItsMapsAndWhatDrawsIt()
    {
        string assets = ProjectSettings.GlobalizePath("res://assets");
        using JsonDocument names = JsonDocument.Parse(File.ReadAllText(Path.Combine(assets, PictureNames.File)));
        using JsonDocument tags = JsonDocument.Parse(File.ReadAllText(Path.Combine(assets, PictureNames.TagsFile)));
        var tagged = new Dictionary<string, (string Id, JsonElement Tags)>(StringComparer.Ordinal);
        foreach (JsonProperty file in tags.RootElement.GetProperty("files").EnumerateObject())
        {
            foreach (JsonElement name in file.Value.GetProperty("names").EnumerateArray())
                tagged.Add(name.GetProperty("name").GetString()!, (file.Name, name));
        }

        JsonElement pictures = names.RootElement.GetProperty("pictures");
        JsonProperty[] stored = [.. pictures.EnumerateObject().Where(picture => !picture.Value.TryGetProperty("parts", out _))];
        Expect.Equal(stored.Length, tagged.Count, "every name stored in a file is tagged once");
        foreach (JsonProperty picture in pictures.EnumerateObject().Where(picture => picture.Value.TryGetProperty("parts", out _)))
        {
            foreach (JsonElement part in picture.Value.GetProperty("parts").EnumerateArray())
            {
                string name = part.GetProperty("picture").GetString()!;
                Expect.True(tagged[name].Tags.GetProperty("drawn_by").EnumerateArray().Any(drawer => drawer.GetProperty("data").GetString() == PictureNames.File
                    && drawer.GetProperty("at").GetString()!.StartsWith($"pictures/{picture.Name}/parts/", StringComparison.Ordinal)), $"{name} is drawn by {picture.Name}");
            }
        }

        foreach (JsonProperty picture in stored)
        {
            (string id, JsonElement tag) = tagged[picture.Name];
            Expect.Equal(picture.Value.GetProperty("id").GetString(), id, $"{picture.Name} is tagged under its file");
            Expect.Equal(Numbers(picture.Value.GetProperty("size")), Numbers(tag.GetProperty("size")), $"{picture.Name}'s size");
            JsonElement source = tag.GetProperty("source");
            Expect.True(source.TryGetProperty("made", out _)
                || new[] { "family", "sheet", "frame" }.All(part => source.GetProperty(part).GetString() is { Length: > 0 }), $"{picture.Name} says where it comes from");
            string kind = tag.GetProperty("kind").GetString()!;
            if (kind != "picture" && tag.GetProperty("of").GetString() is { } of)
            {
                Expect.Equal("picture", tagged[of].Tags.GetProperty("kind").GetString(), $"{picture.Name} lies beside a picture");
                Expect.Equal(picture.Name, tagged[of].Tags.GetProperty("maps").GetProperty(tag.GetProperty("map").GetString()!).GetString(), $"{of}'s maps name {picture.Name}");
            }

            foreach (JsonElement drawer in tag.GetProperty("drawn_by").EnumerateArray())
                Expect.True(File.Exists(Path.Combine(assets, drawer.GetProperty("data").GetString()!)), $"{picture.Name} is drawn by a data file of the assets");
        }
    }

    /// <summary>
    /// Every picture in the folders of Samus's shots is drawn by one of the assets' data files: a beam's folder holds only
    /// what that beam shows (#5518), and her missiles' and bombs' lie once, in the folder every beam shares (#5596). The
    /// flare's are left out, whose names the game puts together from the folders given for the beams she has and the step's picture
    /// (<c>SamusFlare</c>), so that no data file names them whole.
    /// </summary>
    [Check]
    public void EveryPictureOfHerShotsIsDrawnBySomething()
    {
        string assets = ProjectSettings.GlobalizePath("res://assets");
        using JsonDocument tags = JsonDocument.Parse(File.ReadAllText(Path.Combine(assets, PictureNames.TagsFile)));
        int drawn = 0;
        foreach (JsonElement tag in tags.RootElement.GetProperty("files").EnumerateObject().SelectMany(file => file.Value.GetProperty("names").EnumerateArray()))
        {
            string name = tag.GetProperty("name").GetString()!;
            if (!name.StartsWith("samus/shots/", StringComparison.Ordinal) || !name.Contains("/pictures/", StringComparison.Ordinal)
                || name.Contains("/flare_", StringComparison.Ordinal) || tag.GetProperty("kind").GetString() != "picture")
                continue;
            Expect.True(tag.GetProperty("drawn_by").GetArrayLength() > 0, $"{name} is drawn by something");
            bool everyBeams = new[] { "missile_", "super_missile_", "bomb_", "power_bomb_" }.Any(begins => name.Contains("/" + begins, StringComparison.Ordinal));
            Expect.Equal(everyBeams, name.StartsWith("samus/shots/shared/", StringComparison.Ordinal), $"{name} is in the folder every beam shares");
            drawn++;
        }

        Expect.True(drawn > 0, "her shots have pictures");
    }

    /// <summary>The numbers of a JSON array, written plainly, however the file spaced them.</summary>
    /// <param name="array">An array of whole numbers, such as a size or a place.</param>
    /// <returns>The numbers with a space between, to be held against another array's.</returns>
    private static string Numbers(JsonElement array) => string.Join(" ", array.EnumerateArray().Select(number => number.GetInt32()));
}
