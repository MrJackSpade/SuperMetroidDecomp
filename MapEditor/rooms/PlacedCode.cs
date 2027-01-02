using Engine.Json;

namespace MapEditor;

/// <summary>
/// Code of a thing placed in a room, for that one alone: the file its room's file names as its <c>code</c>, whose functions take the place
/// of its class's. It begins as what its definition's code is, or, where that names none, as code that does all it does already, to be
/// added to.
/// </summary>
internal static class PlacedCode
{
    /// <summary>What a thing's room's file calls its code.</summary>
    public const string Setting = "code";

    /// <summary>The code an enemy's begins as where its definition names none: each of the functions a mod's enemy is asked for, doing what it did.</summary>
    private const string EnemyCode = """
        --!strict
        local Enemy = {}

        -- Called once as it enters the room.
        function Enemy.on_enter_room(self)
        	self:base_on_enter_room()
        end

        -- Called on each update it takes its turn.
        function Enemy.behave(self)
        	self:base_behave()
        end

        -- Called as a hit hurts it.
        function Enemy.on_hurt(self, _damage, _kinds, _from_x, _from_y, _part)
        	self:base_on_hurt()
        end

        return Enemy

        """;

    /// <summary>The code anything else's begins as where its definition names none: nothing taken the place of yet.</summary>
    private const string ThingCode = """
        --!strict
        -- Each function given here takes the place of the one of its name of this thing's class, for this one alone.
        local Thing = {}

        return Thing

        """;

    /// <summary>The mod with a thing of a room given code of its own.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="thing">The thing, by its name in the room.</param>
    /// <param name="file">The code's file.</param>
    public static ModState Given(ModProject project, ModState state, string room, string thing, out string file)
    {
        JsonObject placed = project.Room(room).ThingOf(thing) ?? throw new InvalidDataException(Words.Of("no_thing", thing));
        string definition = placed.Text("definition");
        string named = $"code/{Path.GetFileNameWithoutExtension(room)}_{Words.FileNameOf(thing)}";
        string made = JsonEdit.Free(named, taken => state.TextOf(project, taken + ".luau") is not null) + ".luau";
        string? own = definition.Length > 0 && project.Content.Read(definition, static text => (JsonObject)JsonValue.Parse(text)).Text(Setting) is { Length: > 0 } code
            ? state.TextOf(project, code) ?? (project.Content.Has(code) ? project.Content.Read(code, static text => text) : null) : null;
        string begun = own ?? (definition.StartsWith(MadeThings.Enemies + "/", StringComparison.Ordinal) ? EnemyCode : ThingCode);
        file = made;
        return state.WithText(made, begun.ReplaceLineEndings("\n")).EditRoom(project, room, json => json.EditThing(thing, each => each.With(Setting, new JsonText(made))));
    }

    /// <summary>The mod with a thing of a room doing again as its definition says, its own code gone.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="room">The room's file.</param>
    /// <param name="thing">The thing, by its name in the room.</param>
    public static ModState Removed(ModProject project, ModState state, string room, string thing)
    {
        if (project.Room(room).ThingOf(thing)?.Text(Setting) is not { Length: > 0 } code)
            return state;
        return state.WithText(code, null).EditRoom(project, room, json => json.EditThing(thing, each => each.Without(Setting)));
    }
}
