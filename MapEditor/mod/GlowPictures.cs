using Engine.Content;
using Engine.Json;
using Godot;

namespace MapEditor;

/// <summary>
/// The pictures of what glows in a room, which lie beside its layout: a room whose rock pulses with heat, or whose lamps flash, is not
/// played without them. The game's are worked out for its own layouts; those of a layout the mod changes or makes are put together here,
/// each tile glowing as it does in the game's rooms of the same graphics.
/// </summary>
internal sealed class GlowPictures
{
    /// <summary>The endings of an effect's two pictures: what glows behind the things of a room, and what does in front.</summary>
    private static readonly string[] Endings = [".glow.png", ".glow_front.png"];

    /// <summary>The game's files.</summary>
    private readonly ContentLibrary _game;

    /// <summary>The effects each layout of the game's has pictures for, by the layout's path without its ending.</summary>
    private readonly Dictionary<string, List<string>> _effects = new(StringComparer.Ordinal);

    /// <summary>Reads which layouts of the game's glow, and by what.</summary>
    public GlowPictures(ContentLibrary game)
    {
        _game = game;
        var pictures = (JsonObject)((JsonObject)JsonValue.Parse(game.ReadText(PictureNames.File)))["pictures"]!;
        foreach ((string name, _) in pictures.Members)
        {
            if (!name.StartsWith("rooms/", StringComparison.Ordinal) || !name.EndsWith(Endings[0], StringComparison.Ordinal))
                continue;
            string[] parts = name[..^Endings[0].Length].Split('.');
            if (!_effects.TryGetValue(parts[0], out List<string>? of))
                _effects[parts[0]] = of = [];
            of.Add(parts[1]);
        }
    }

    /// <summary>The pictures a layout needs, by their paths: for each effect the game's own layout glows by, or for a new one, for each that any of the game's rooms of its graphics does.</summary>
    /// <param name="path">The layout's file.</param>
    /// <param name="layout">The layout.</param>
    /// <param name="isNew">Whether the game has none of its path.</param>
    public IEnumerable<(string Path, Image Picture)> For(string path, RoomLayout layout, bool isNew)
    {
        List<string> own = _effects.GetValueOrDefault(path[..^".json".Length]) ?? [];
        if (!isNew && own.Count == 0)
            yield break;
        (string Path, RoomLayout Layout)[] alike = [.. _effects.Keys.Where(each => each.EndsWith("_in_" + layout.Graphics, StringComparison.Ordinal))
            .Select(each => (each, RoomLayout.Read(_game.Read(each + ".json", static text => text))))];
        foreach (string effect in isNew ? alike.SelectMany(each => _effects[each.Path]).Distinct() : own)
        {
            foreach (string ending in Endings)
            {
                // A tile glows as the same tile does, or where the rooms have none that behaves as it does, as one that looks the same.
                var glows = new Dictionary<Tile, (Image Picture, Vector2I At)>();
                var looks = new Dictionary<Tile, (Image Picture, Vector2I At)>();
                foreach ((string from, RoomLayout known) in alike.Where(each => _effects[each.Path].Contains(effect)))
                {
                    Image picture = _game.ReadPicture($"{from}.{effect}{ending}");
                    foreach (Vector2I at in Stamp.Places(new Rect2I(0, 0, known.Columns, known.Rows)))
                    {
                        glows.TryAdd(known[at.X, at.Y].Written, (picture, at));
                        looks.TryAdd(LookOf(known[at.X, at.Y]), (picture, at));
                    }
                }

                Image made = Image.CreateEmpty(layout.Columns * Tile.Size, layout.Rows * Tile.Size, false, Image.Format.Rgba8);
                foreach (Vector2I at in Stamp.Places(new Rect2I(0, 0, layout.Columns, layout.Rows)))
                {
                    if (glows.TryGetValue(layout[at.X, at.Y].Written, out (Image Picture, Vector2I At) glow) || looks.TryGetValue(LookOf(layout[at.X, at.Y]), out glow))
                        made.BlitRect(glow.Picture, new Rect2I(glow.At * Tile.Size, Tile.Size, Tile.Size), at * Tile.Size);
                }

                yield return ($"{path[..^".json".Length]}.{effect}{ending}", made);
            }
        }
    }

    /// <summary>A tile's pictures and how they are turned, whatever it behaves as.</summary>
    private static Tile LookOf(Tile tile) => Tile.Of(new Engine.Values.TileData { Kind = Engine.Shared.TileKind.Empty, Picture = tile.Data.Picture, Pictures = tile.Data.Pictures, Updates = tile.Data.Updates, Turn = tile.Data.Turn });
}
