using Engine.Content;
using Engine.Shared;
using Engine.Tests;
using Engine.Values;
using Engine.World;
using Godot;

namespace Game.Tests.Mods.Redux;

/// <summary>
/// The Super Metroid Redux mod's Map Item Circles, as Redux draws its item circles ($82:B8AA, $82:FBC7, its spritemaps
/// $82:C3B4 and $82:C3BB) on the pause map and the saved game's map ($82:B6DD): in the pause screen's sprites' white,
/// sprite palette 7 colour 14 ($B6:F1FC), a circle while one is still to be taken, a dot once all are, and only on a cell
/// Samus has explored ($07F7); and none on the HUD's map, whose tiles Redux draws no items on.
/// </summary>
public sealed class ReduxMapItemCirclesChecks
{
    /// <summary>With the option on, each mark is the game's own shape in white, and the HUD's marks are clear.</summary>
    [Check]
    public void TheMapsMarksAreWhiteAndTheHudsClear()
    {
        using GlitchPlay plain = Play(), circles = Play(new ProjectMod("redux", "map_item_circles"));
        foreach (string mark in new[] { "remaining", "found" })
        {
            Image game = plain.Session.Content.ReadPicture($"areas/marks/{mark}.png"), white = circles.Session.Content.ReadPicture($"areas/marks/{mark}.png");
            Expect.Equal(game.GetSize(), white.GetSize());
            Color[] shown = [.. PixelsOf(white)];
            Expect.True(shown.Contains(Colors.White) && shown.All(pixel => pixel.A == 0 || pixel == Colors.White), $"the {mark} mark is white alone, and is {string.Join(" ", shown.Distinct())}");
            Expect.True(PixelsOf(game).Any(pixel => pixel.A > 0 && pixel != Colors.White), $"the game's {mark} mark is not");
            Expect.True(PixelsOf(circles.Session.Content.ReadPicture($"hud/hud_varia_minimap_mark_{mark}.png")).All(pixel => pixel.A == 0), $"the HUD's {mark} mark is clear");
        }
    }

    /// <summary>
    /// With the option on every item's mark, on the pause map and the saved game's, shows only once its cell is explored; and every
    /// marker is otherwise the game's own, which the option holds a copy of: where this fails for a change to the game's maps,
    /// <c>Tools/map-item-circles.cs</c> writes them again.
    /// </summary>
    [Check]
    public void ItemsAreMarkedOnlyOnExploredCellsAndAllElseIsTheGames()
    {
        using GlitchPlay plain = Play(), circles = Play(new ProjectMod("redux", "map_item_circles"));
        foreach (string folder in new[] { "areas", "menus/save_map/areas" })
        {
            foreach (string area in new[] { "brinstar", "ceres", "crateria", "maridia", "norfair", "tourian", "wrecked_ship" })
            {
                string file = $"{folder}/{area}.json";
                List<AreaMarkerData> game = plain.Session.Content.Data<AreaData>(file).Markers ?? [], given = circles.Session.Content.Data<AreaData>(file).Markers ?? [];
                Expect.Equal(string.Join("\n", game.Select(marker => Told(marker, marker.Facts is null ? marker.When : AreaMarkerShows.Explored))),
                    string.Join("\n", given.Select(marker => Told(marker, marker.When))), file);
                Expect.True(game.All(marker => marker.Facts is null || marker.When is null), $"{file}: the game's show with their cells");
            }
        }
    }

    /// <summary>A marker as words, showing when it is given to.</summary>
    /// <param name="marker">The marker.</param>
    /// <param name="when">When it is taken to show.</param>
    private static string Told(AreaMarkerData marker, AreaMarkerShows? when) =>
        $"{marker.Column},{marker.Row} {when} {marker.Shows} {marker.Picture} {marker.Turn} {marker.X},{marker.Y} {string.Join("+", marker.Facts ?? [])} {marker.ChangedPicture} {marker.Unless} {marker.Edge}";

    /// <summary>Every pixel of a picture, row by row.</summary>
    /// <param name="picture">The picture.</param>
    private static IEnumerable<Color> PixelsOf(Image picture) =>
        Enumerable.Range(0, picture.GetHeight()).SelectMany(y => Enumerable.Range(0, picture.GetWidth()).Select(x => picture.GetPixel(x, y)));

    /// <summary>Play with <paramref name="mods"/>, in a room of no account.</summary>
    /// <param name="mods">The mods; none for the game alone.</param>
    private static GlitchPlay Play(params ProjectMod[] mods) =>
        new(GlitchRoom.Open("redux_map_item_circles", 16, 16, (_, row) => row == 12), PixelPosition.FromWhole(128, 171), Facing.Right, projectMods: mods, tasSync: false);
}
