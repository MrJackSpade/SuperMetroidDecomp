using Engine.Actors.Components;
using Engine.Content;
using Engine.Json;
using Engine.Shared;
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

/// <summary>How a picture behind a room lies in it (<see cref="ThingSettings.BehindOf"/>).</summary>
/// <param name="Repeats">Whether it repeats over all of the room.</param>
/// <param name="At">Where its corner lies in the room, in pixels, where it does not repeat.</param>
/// <param name="IsRock">Whether it is the room's rock, a turning floor's, which is shown as the tiles are, and not behind them.</param>
internal sealed record Behind(bool Repeats, Vector2I At, bool IsRock);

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

    /// <summary>The pictures found so far, by the thing as its room's file says it, and the graphics of its room.</summary>
    private readonly Dictionary<(string Thing, string Graphics), (Texture2D Picture, Vector2I At)?> _pictures = [];

    /// <summary>The timeline each thing moves by as it is shown, by the thing as its room's file says it and its room's graphics; null for one that does not move.</summary>
    private readonly Dictionary<(string Thing, string Graphics), FrameTimeline?> _moving = [];

    /// <summary>The pictures found so far of each step of a thing that moves, by the thing, its room's graphics and the step.</summary>
    private readonly Dictionary<(string Thing, string Graphics, int Step), (Texture2D Picture, Vector2I At)?> _steps = [];

    /// <summary>The patches of its room's tiles each thing lays as its room is entered, by the thing as its room's file says it.</summary>
    private readonly Dictionary<string, IReadOnlyList<string>> _patches = new(StringComparer.Ordinal);

    /// <summary>How each thing that is a picture behind its room lies, by the thing as its room's file says it; null for any other.</summary>
    private readonly Dictionary<string, Behind?> _behind = new(StringComparer.Ordinal);

    /// <summary>The region each thing covers that has one of its own and no picture, by the thing as its room's file says it; null for one with none.</summary>
    private readonly Dictionary<string, Rect2I?> _regions = new(StringComparer.Ordinal);

    /// <summary>The depth each thing is drawn at, by the thing as its room's file says it.</summary>
    private readonly Dictionary<string, int> _depths = new(StringComparer.Ordinal);

    /// <summary>How many times other files had been laid as those were found (<see cref="ContentLibrary.Layings"/>).</summary>
    private int _layings;

    /// <summary>Lets go of what was found where other files are laid since.</summary>
    private void KeepTrue()
    {
        if (_layings == project.Content.Layings)
            return;
        _pictures.Clear();
        _moving.Clear();
        _steps.Clear();
        _patches.Clear();
        _behind.Clear();
        _depths.Clear();
        _regions.Clear();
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

    /// <summary>Whether a thing of a kind may be given code of its own where it is placed (<see cref="PlacedCode"/>).</summary>
    /// <param name="what">What the thing is: its definition's file, or its kind.</param>
    public bool TakesCode(string what)
    {
        Node made = Made(what);
        try
        {
            return PlacedSettings.Has(made, PlacedCode.Setting);
        }
        finally
        {
            made.Free();
        }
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

    /// <summary>
    /// The part of its room a thing covers that its class gives a size of its own, as the game places it from its place: a way out, as a
    /// door or a sand fall's foot, a trigger, a screen of the view; null for one with none, or of no size, which is a point.
    /// </summary>
    /// <param name="thing">The thing as its room's file says it.</param>
    public Rect2I? RegionOf(JsonObject thing)
    {
        if (RoomEdits.PlaceOf(thing) is not { } at)
            return null;
        KeepTrue();
        string key = thing.ToString();
        if (_regions.TryGetValue(key, out Rect2I? known))
            return known;
        Node made = MadeAs(thing);
        try
        {
            Vector2I size = made is RoomExit exit ? exit.Size : SizeOf(made);
            return _regions[key] = size.X > 0 && size.Y > 0 ? new Rect2I(at, size) : null;
        }
        finally
        {
            made.Free();
        }
    }

    /// <summary>A thing as its room's file says it: made as the game makes it, its settings given, and where it is placed.</summary>
    private Node MadeAs(JsonObject thing)
    {
        Node made = Made(RoomEdits.WhatIs(thing));
        foreach ((string name, JsonValue value) in thing.Members)
        {
            if (name is "definition" or "kind" or "at" or "parts" || !PlacedSettings.Has(made, name))
                continue;
            (StringName property, Variant given) = PlacedSettings.Read(made, name, value, RoomEdits.WhatIs(thing));
            made.Set(property, given);
        }

        if (made is Node2D placed && RoomEdits.PlaceOf(thing) is { } at)
            placed.Position = at;
        return made;
    }

    /// <summary>The picture a thing is seen by as its room is entered, and where its corner lies from the thing's place; null for one with none.</summary>
    /// <param name="thing">The thing as its room's file says it.</param>
    /// <param name="graphics">The set of graphics its room is drawn with.</param>
    public (Texture2D Picture, Vector2I At)? PictureOf(JsonObject thing, string graphics)
    {
        string what = thing.Text("definition");
        if (what.Length == 0)
            return null;
        KeepTrue();
        string key = thing.ToString();
        if (_pictures.TryGetValue((key, graphics), out var known))
            return known;
        Node made = MadeAs(thing);
        try
        {
            return _pictures[(key, graphics)] = Seen(made, what, graphics);
        }
        finally
        {
            made.Free();
        }
    }

    /// <summary>
    /// The picture a thing shows some updates after its room is entered, as an animated view shows it: the step its first timeline
    /// shows then, played as a visual plays it. One that says what it shows (<see cref="Game.Rooms.IShownAtRest"/>), or whose timeline
    /// shows one picture, is shown as it is entered.
    /// </summary>
    /// <param name="thing">The thing as its room's file says it.</param>
    /// <param name="graphics">The set of graphics its room is drawn with.</param>
    /// <param name="update">How many updates since its room was entered.</param>
    public (Texture2D Picture, Vector2I At)? PictureOf(JsonObject thing, string graphics, int update)
    {
        string what = thing.Text("definition");
        if (update <= 0 || what.Length == 0)
            return PictureOf(thing, graphics);
        KeepTrue();
        string key = thing.ToString();
        if (!_moving.TryGetValue((key, graphics), out FrameTimeline? timeline))
        {
            Node made = MadeAs(thing);
            try
            {
                ContentLibrary content = graphics.Length > 0 ? project.Content.DrawnWith(graphics) : project.Content;
                _moving[(key, graphics)] = timeline = made is Game.Rooms.IShownAtRest || made is CanvasItem { Visible: false } ? null : FirstSeen.TimelineOf(content, what, FacingOf(made));
            }
            finally
            {
                made.Free();
            }
        }

        if (timeline is null || FirstSeen.StepAt(timeline, update) is not { } step)
            return PictureOf(thing, graphics);
        if (_steps.TryGetValue((key, graphics, step), out var known))
            return known;
        Node shown = MadeAs(thing);
        try
        {
            return _steps[(key, graphics, step)] = Seen(shown, what, graphics, timeline.Steps[step]);
        }
        finally
        {
            shown.Free();
        }
    }

    /// <summary>The way a thing faces as it starts, as the game names a way; empty for one that faces no way.</summary>
    private static string FacingOf(Node made) => made is Engine.Actors.Enemy enemy ? enemy.StartsFacing.ToString().ToLowerInvariant() : "";

    /// <summary>The patches of its room's tiles a thing lays as its room is entered, by their names; none for most.</summary>
    /// <param name="thing">The thing as its room's file says it.</param>
    public IReadOnlyList<string> PatchesOf(JsonObject thing)
    {
        if (thing.Text("definition").Length == 0)
            return [];
        KeepTrue();
        string key = thing.ToString();
        if (_patches.TryGetValue(key, out IReadOnlyList<string>? known))
            return known;
        Node made = MadeAs(thing);
        try
        {
            return _patches[key] = made is Game.Rooms.IShownAtRest shown ? shown.PatchesAtRest(project.Content) : [];
        }
        finally
        {
            made.Free();
        }
    }

    /// <summary>
    /// The depth a thing is drawn at against the room's tiles and its other things (<see cref="RoomDepth"/>): where its first visual is
    /// drawn, or the thing itself where it has none.
    /// </summary>
    /// <param name="thing">The thing as its room's file says it.</param>
    public int DepthOf(JsonObject thing)
    {
        if (thing.Text("definition").Length == 0)
            return RoomDepth.Things;
        KeepTrue();
        string key = thing.ToString();
        if (_depths.TryGetValue(key, out int known))
            return known;
        Node made = MadeAs(thing);
        try
        {
            int own = made is CanvasItem item ? item.ZIndex : RoomDepth.Things;
            return _depths[key] = made.GetChildren().OfType<ActorVisual>().FirstOrDefault() is { } visual ? visual.ZAsRelative ? own + visual.ZIndex : visual.ZIndex : own;
        }
        finally
        {
            made.Free();
        }
    }

    /// <summary>How a thing that is a picture behind its room lies (<see cref="Backdrop"/>); null for a thing that is none.</summary>
    /// <param name="thing">The thing as its room's file says it.</param>
    public Behind? BehindOf(JsonObject thing)
    {
        if (thing.Text("kind").Length == 0 || thing.Text("picture").Length == 0)
            return null;
        KeepTrue();
        string key = thing.ToString();
        if (_behind.TryGetValue(key, out Behind? known))
            return known;
        Node made = MadeAs(thing);
        try
        {
            return _behind[key] = made switch
            {
                TurningFloor floor => new Behind(floor.Repeats, floor.LiesAt + floor.PictureCorner, IsRock: true),
                Backdrop backdrop => new Behind(backdrop.Repeats, backdrop.LiesAt, IsRock: false),
                _ => null,
            };
        }
        finally
        {
            made.Free();
        }
    }

    /// <summary>
    /// What a thing shows as its room is entered, all of it together: what its class says it shows then, or else the first step its
    /// definition shows on its first visual. Null where the graphics have none of it.
    /// </summary>
    /// <param name="made">The thing, made as its room's file says it.</param>
    /// <param name="what">Its definition's path.</param>
    /// <param name="graphics">The set of graphics its room is drawn with.</param>
    /// <param name="step">The step of its first timeline it is shown at; null for the first it shows.</param>
    private (Texture2D, Vector2I)? Seen(Node made, string what, string graphics, TimelineStep? step = null)
    {
        // What its room's file has unseen, as a wall that only holds Samus back, shows nothing.
        if (made is CanvasItem { Visible: false })
            return null;
        ContentLibrary content = graphics.Length > 0 ? project.Content.DrawnWith(graphics) : project.Content;
        IReadOnlyList<Game.Rooms.RestPicture> shown;
        try
        {
            shown = made is Game.Rooms.IShownAtRest rest ? rest.ShownAtRest(content) : FirstShown(made, what, content, step);
        }
        catch (ContentException)
        {
            // The set names no colouring for the thing, as Ceres's do none for a door of Zebes: its rooms have no such thing in, and
            // it is shown by its name.
            return null;
        }

        // A picture drawn for a set of graphics that has none is one its rooms have no such thing in: it is shown by its name.
        if (shown.Count == 0 || !shown.All(each => Known(content, each.Picture)))
            return null;
        return Together(content, shown);
    }

    /// <summary>The first step a thing's definition shows, on its first visual, where that visual puts it.</summary>
    private static IReadOnlyList<Game.Rooms.RestPicture> FirstShown(Node made, string what, ContentLibrary content, TimelineStep? at)
    {
        ActorVisual? own = made.GetChildren().OfType<ActorVisual>().FirstOrDefault();
        string rest = Written(made, "RestTimeline")?.Value is JsonText { Value.Length: > 0 } timeline ? timeline.Value : "";
        TimelineStep? step = at ?? FirstSeen.StepOf(content, what, rest, FacingOf(made));
        if (step is null && own?.Picture is { Length: > 0 } picture)
            step = new TimelineStep(picture, 1, []);
        if (step is null)
            return [];
        string look = made.Get("Look").AsString();
        step = step with
        {
            Picture = step.Picture.Replace(Engine.Actors.Enemy.LookPlaceholder, look, StringComparison.Ordinal),
            Pieces = step.Pieces?.Select(piece => piece with { Picture = piece.Picture.Replace(Engine.Actors.Enemy.LookPlaceholder, look, StringComparison.Ordinal) }).ToList(),
        };

        // Its definition's offset is its visuals' offset, as the game gives it them; an item has no visual until it is in its room,
        // where it is given one about its place.
        Vector2I? offset = FirstSeen.OffsetOf(content, what);
        ActorVisual visual = own ?? new ActorVisual { PictureOffset = made is Engine.World.Objects.Item item ? -item.Size / 2 : Vector2I.Zero };
        try
        {
            if (offset is { } definition)
                visual.PictureOffset = own is null ? visual.PictureOffset + definition : definition;
            return [Game.Rooms.RestPicture.Of(content, visual, step)];
        }
        finally
        {
            if (own is null)
                visual.Free();
        }
    }

    /// <summary>Pictures laid together into one, and where its corner lies from the thing's place.</summary>
    private static (Texture2D, Vector2I) Together(ContentLibrary content, IReadOnlyList<Game.Rooms.RestPicture> shown)
    {
        if (shown is [{ Turn: PictureTurn.None, Strength: 1 } alone])
            return (content.LoadPicture(alone.Picture), alone.At);
        var images = shown.Select(each => (Each: each, Image: Pixels(content, each))).ToList();
        Rect2I all = images.Select(each => new Rect2I(each.Each.At, each.Image.GetSize())).Aggregate((whole, each) => whole.Merge(each));
        Image together = Image.CreateEmpty(all.Size.X, all.Size.Y, false, Image.Format.Rgba8);
        foreach ((Game.Rooms.RestPicture each, Image image) in images)
            together.BlendRect(image, new Rect2I(Vector2I.Zero, image.GetSize()), each.At - all.Position);
        return (ImageTexture.CreateFromImage(together), all.Position);
    }

    /// <summary>A picture's pixels as a thing shows it: turned, and as much of it seen as it shows.</summary>
    private static Image Pixels(ContentLibrary content, Game.Rooms.RestPicture shown)
    {
        var image = (Image)ContentLibrary.PixelsOf(content.LoadPicture(shown.Picture)).Duplicate();
        image.Convert(Image.Format.Rgba8);
        PictureTurns.Turn(image, shown.Turn);
        if (shown.Strength < 1)
        {
            for (int y = 0; y < image.GetHeight(); y++)
            {
                for (int x = 0; x < image.GetWidth(); x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    image.SetPixel(x, y, pixel with { A = pixel.A * shown.Strength });
                }
            }
        }

        return image;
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
