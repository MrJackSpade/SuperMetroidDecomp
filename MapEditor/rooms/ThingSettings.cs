using Engine.Content;
using Engine.Json;
using Engine.World;
using Godot;

namespace MapEditor;

/// <summary>What kind of value a setting takes, and so how it is shown.</summary>
internal enum SettingForm
{
    /// <summary>Yes or no.</summary>
    Flag,

    /// <summary>One of several words.</summary>
    Choice,

    /// <summary>A number.</summary>
    Number,

    /// <summary>Two or four whole numbers: a place, a size or an area.</summary>
    Numbers,

    /// <summary>Words, a name or a file's path.</summary>
    Text,

    /// <summary>Another thing of the room, by its name.</summary>
    Thing,

    /// <summary>A question about the game.</summary>
    Condition,

    /// <summary>Anything else, as its JSON.</summary>
    Json,
}

/// <summary>A setting a thing of a room may be given.</summary>
/// <param name="Name">What a room's file calls it.</param>
/// <param name="Form">What it takes.</param>
/// <param name="Without">What it is where the file does not give it.</param>
/// <param name="Choices">The words of a choice; none for any other.</param>
internal sealed record ThingSetting(string Name, SettingForm Form, JsonValue Without, IReadOnlyList<string> Choices);

/// <summary>
/// What each thing of a room is: its settings, which are the properties its class shows, and the picture it is seen by. It is asked of one
/// made as the game makes it, and let go of; nothing of it is taken into a room or played.
/// </summary>
internal sealed class ThingSettings(ModProject project)
{
    /// <summary>Settings no one gives by hand: what the thing is, and what only a look or code of a mod's goes by.</summary>
    private static readonly HashSet<string> LeftOut = new(StringComparer.Ordinal) { "type_file", "data_file", "code", "picture", "pictures" };

    /// <summary>The settings of each thing asked about so far, by what it is.</summary>
    private readonly Dictionary<string, IReadOnlyList<ThingSetting>> _settings = new(StringComparer.Ordinal);

    /// <summary>The pictures found so far, by what a thing is, the graphics of its room, and its look.</summary>
    private readonly Dictionary<(string What, string Graphics, string Look), (Texture2D Picture, Vector2I At)?> _pictures = [];

    /// <summary>How many times other files had been laid as those were found (<see cref="ContentLibrary.Layings"/>).</summary>
    private int _layings;

    /// <summary>Lets go of what was found where other files are laid since.</summary>
    private void KeepTrue()
    {
        if (_layings == project.Content.Layings)
            return;
        _pictures.Clear();
        _settings.Clear();
        _layings = project.Content.Layings;
    }

    /// <summary>The settings a thing may be given, in the order its class has them.</summary>
    /// <param name="what">What the thing is: its definition's file, or its kind.</param>
    public IReadOnlyList<ThingSetting> Of(string what)
    {
        KeepTrue();
        if (_settings.TryGetValue(what, out IReadOnlyList<ThingSetting>? known))
            return known;
        Node made = Made(what);
        try
        {
            var settings = new List<ThingSetting>();
            foreach (Godot.Collections.Dictionary property in made.GetPropertyList())
            {
                const PropertyUsageFlags given = PropertyUsageFlags.ScriptVariable | PropertyUsageFlags.Storage;
                if (((PropertyUsageFlags)property["usage"].AsInt64() & given) != given)
                    continue;
                StringName name = property["name"].AsStringName();
                if (Written(made, name) is not { } written || LeftOut.Contains(written.Name))
                    continue;
                var hint = (PropertyHint)property["hint"].AsInt64();
                string words = property["hint_string"].AsString();
                bool isChoice = (Variant.Type)property["type"].AsInt64() == Variant.Type.Int && hint == PropertyHint.Enum;
                settings.Add(new ThingSetting(written.Name, isChoice ? SettingForm.Choice : FormOf((Variant.Type)property["type"].AsInt64(), property["class_name"].AsString() + words),
                    written.Value, isChoice ? [.. words.Split(',').Select(word => PlacedKind.SnakeCase(word.Split(':')[0].Replace(" ", "", StringComparison.Ordinal)))] : []));
            }

            return _settings[what] = settings;
        }
        finally
        {
            made.Free();
        }
    }

    /// <summary>A setting as a file writes it with the value a new thing has; null for one a file cannot hold.</summary>
    private static (string Name, JsonValue Value)? Written(Node made, StringName property)
    {
        if (!PlacedSettings.Has(made, PlacedKind.SnakeCase(property.ToString())))
            return null;
        try
        {
            return PlacedSettings.Written(made, property, made.Get(property));
        }
        catch (InvalidDataException)
        {
            // A property a room's file has no form for is no setting of a room's: the engine says so by this, and it is not offered.
            return null;
        }
    }

    /// <summary>What a property of a type takes.</summary>
    private static SettingForm FormOf(Variant.Type type, string of) => type switch
    {
        Variant.Type.Bool => SettingForm.Flag,
        Variant.Type.Int or Variant.Type.Float => SettingForm.Number,
        Variant.Type.Vector2 or Variant.Type.Vector2I or Variant.Type.Rect2I => SettingForm.Numbers,
        Variant.Type.String or Variant.Type.StringName => SettingForm.Text,
        Variant.Type.NodePath => SettingForm.Thing,
        Variant.Type.Object when of.Contains(nameof(Condition), StringComparison.Ordinal) => SettingForm.Condition,
        _ => SettingForm.Json,
    };

    /// <summary>A new thing: of a definition, or of a kind.</summary>
    private Node Made(string what)
    {
        if (!what.EndsWith(".json", StringComparison.Ordinal))
            return project.Definition.AllPlacedKinds.First(kind => kind.Name == what).Make();
        Node made = project.Content.MakeFrom(what);
        foreach (string setting in RoomBuilder.DefinedBy)
        {
            if (!PlacedSettings.Has(made, setting))
                continue;
            made.Set(PlacedKind.PascalCase(setting), what);
            break;
        }

        return made;
    }

    /// <summary>Whether a thing of a kind has a place in its room, and not only its own look of all of it.</summary>
    public bool HasPlace(string what)
    {
        Node made = Made(what);
        try
        {
            return made is Node2D && (what.EndsWith(".json", StringComparison.Ordinal) || SizeOf(made).X > 0);
        }
        finally
        {
            made.Free();
        }
    }

    /// <summary>How large a thing is that has a size of its own and no picture: a screen of the view, a trigger; nothing for any other.</summary>
    private static Vector2I SizeOf(Node made) => made switch
    {
        CameraZone => new(RoomEdits.Screen, RoomEdits.Screen),
        Trigger trigger => trigger.Size,
        EntryPoint => new(Tile.Size, Tile.Size),
        Engine.World.Objects.HiddenArea => new(Tile.Size, Tile.Size),
        _ => Vector2I.Zero,
    };

    /// <summary>The picture a thing is seen by, and where its corner lies from the thing's place; null for one with none.</summary>
    /// <param name="thing">The thing as its room's file says it.</param>
    /// <param name="graphics">The set of graphics its room is drawn with.</param>
    public (Texture2D Picture, Vector2I At)? PictureOf(JsonObject thing, string graphics)
    {
        string what = thing.Text("definition"), look = thing.Text("look");
        if (what.Length == 0)
            return null;
        KeepTrue();
        if (_pictures.TryGetValue((what, graphics, look), out var known))
            return known;
        Node made = Made(what);
        try
        {
            if (look.Length > 0)
                made.Set("Look", look);
            return _pictures[(what, graphics, look)] = Seen(made, what, graphics);
        }
        finally
        {
            made.Free();
        }
    }

    /// <summary>The first picture of a thing's first visual, as its definition gives it, or its scene.</summary>
    private (Texture2D, Vector2I)? Seen(Node made, string what, string graphics)
    {
        ContentLibrary content = graphics.Length > 0 ? project.Content.DrawnWith(graphics) : project.Content;
        Engine.Actors.Components.ActorVisual? visual = made.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().FirstOrDefault();
        FirstSeen first = FirstSeen.Of(content, what);
        // What is seen by a timeline of its scene's, as a station at rest is.
        if (first.Picture.Length == 0 && Written(made, "RestTimeline")?.Value is JsonText { Value.Length: > 0 } rest)
            first = FirstSeen.OfTimelineFile(content, rest.Value);
        string picture = first.Picture.Replace(Engine.Actors.Enemy.LookPlaceholder, made.Get("Look").AsString(), StringComparison.Ordinal);
        if (picture.Length == 0)
            picture = visual?.Picture ?? "";
        // A picture drawn for a set of graphics that has none is one its rooms have no such thing in: it is shown by its name.
        if (picture.Length == 0 || !Known(content, picture))
            return null;
        PictureTurn turn = PictureTurns.Then(first.Turn, visual?.Turned ?? PictureTurn.None);
        // An item has no visual until it is in its room, where it is given one about its place.
        Vector2I own = visual?.PictureOffset ?? (made is Engine.World.Objects.Item item ? -item.Size / 2 : Vector2I.Zero);
        Vector2I at = own + first.At;
        if (turn == PictureTurn.None)
            return (content.LoadPicture(picture), at);
        (string turned, Vector2I corner) = content.Laid([new PicturePart(picture, at, PictureTurn.None, null)], turn);
        return (content.LoadPicture(turned), corner);
    }

    /// <summary>Whether a set of graphics has a picture, its colouring among those the set says.</summary>
    private static bool Known(ContentLibrary content, string picture)
    {
        try
        {
            return content.Has(picture);
        }
        catch (ContentException)
        {
            // The set names no colouring for the thing, as Ceres's do none for a door of Zebes.
            return false;
        }
    }
}
