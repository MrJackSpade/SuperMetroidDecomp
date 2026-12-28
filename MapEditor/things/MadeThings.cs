using Engine.Actors;
using Engine.Content;
using Engine.Json;
using Engine.Mods;
using Engine.Scripting;
using Engine.World.Objects;
using Godot;

namespace MapEditor;

/// <summary>
/// The items and enemies a mod makes of the game's. Each is a data file that names the one it is made from and says only what it has
/// otherwise, beside which an item has its message's words, what it lets Samus do and what it is seen by, and an enemy its code. What is
/// known of one is read from those files, so one another mod's maker wrote by hand is opened as well.
/// </summary>
internal static class MadeThings
{
    /// <summary>The folders of the definitions of items and of enemies.</summary>
    public const string Items = "items", Enemies = "enemies";

    /// <summary>The key by which a data file names the one it is made from, and those of an item and of an enemy.</summary>
    private const string MadeFrom = "made_from", Grants = "grants_equipment", Code = "code", Scene = "scene";

    /// <summary>The file of what each piece of equipment lets Samus do.</summary>
    private const string Equipment = "equipment.json";

    /// <summary>The scene of an enemy that is all its code's.</summary>
    private const string Scripted = "res://engine/mods/scripted_enemy.tscn";

    /// <summary>
    /// What an enemy that is all its code's has of the data of the one it is made from: what every enemy has. What a kind of enemy has beside
    /// is of its own behaviour, and the poses are of its own colliders.
    /// </summary>
    private static readonly HashSet<string> OfEveryEnemy = new(StringComparer.Ordinal)
    {
        Scene, Code, "health", "contact_damage", "reactions", "answers", "drops", "timelines", "colliders", "hurt_flash_updates", "hurt_colours", "frozen_colours", "in_front_of_tiles", "standing",
        "stunned_while_hurt", "hurt_sound", "dud", "death", "status_sounds", "shots", "picture_offset",
    };

    /// <summary>What the mod makes of a kind, by the files that define them, in order.</summary>
    public static IReadOnlyList<string> In(ModProject project, ModState state, string folder) =>
        [.. state.OwnIn(project, folder).Where(path => !path.EndsWith("_looks.json", StringComparison.Ordinal) && project.Beneath(path) is null && state.Own(project, path).Text(MadeFrom).Length > 0)];

    /// <summary>What a thing is known by in the game's files.</summary>
    public static string IdOf(string path) => Path.GetFileNameWithoutExtension(path);

    /// <summary>What a thing is made from.</summary>
    public static string FromOf(ModProject project, string path) => project.State.Own(project, path).Text(MadeFrom);

    /// <summary>All a definition says, with what it is made from beneath it.</summary>
    public static JsonObject Whole(ModProject project, ModState state, string path) => (JsonObject)JsonValue.Parse(WholeText(project, state, path));

    /// <summary>The text of <see cref="Whole"/>.</summary>
    private static string WholeText(ModProject project, ModState state, string path) =>
        project.Beneath(path) is null && state.TextOf(project, path) is { } own && ((JsonObject)JsonValue.Parse(own)).Text(MadeFrom) is { Length: > 0 } from
            ? JsonLayers.MadeFrom(own, WholeText(project, state, from), MadeFrom) : project.Content.Read(path, static text => text);

    /// <summary>What a new item or enemy may be made from: every one the game places.</summary>
    public static IReadOnlyList<string> ToMakeFrom(ModProject project, string folder) => [.. project.Game.DataNamesIn(folder).Select(name => $"{folder}/{name}.json")
        .Where(path => project.Beneath(path) is { } said && said.Text(Scene).Length > 0 && (folder == Items || said["health"] is not null))];

    /// <summary>The state with an item or an enemy made of one of the game's.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="folder">Whether it is an item or an enemy, by its folder.</param>
    /// <param name="name">What it is called.</param>
    /// <param name="from">What it is made from.</param>
    /// <param name="made">The file that defines it.</param>
    /// <exception cref="InvalidDataException">Its name has no letter or figure, or is another's.</exception>
    public static ModState Make(ModProject project, ModState state, string folder, string name, string from, out string made)
    {
        string id = Words.FileNameOf(name);
        if (id.Length == 0)
            throw new InvalidDataException(Words.Of("thing_needs_name"));
        made = $"{folder}/{id}.json";
        if (project.Game.Has(made) || state.TextOf(project, made) is not null || (folder == Items && project.Beneath(Equipment)!.At("equipment", id) is not null))
            throw new InvalidDataException(Words.Of("thing_exists", Words.Named(made)));
        JsonObject said = new JsonObject().Add(MadeFrom, new JsonText(from));
        if (folder == Enemies)
            return state.WithText(made, said + "\n");

        JsonObject whole = Whole(project, state, from);
        said = said.With("name", new JsonText(id)).With("message", new JsonText(id));
        if (whole["first_message"] is not null)
            said = said.With("first_message", new JsonNull());
        if (whole.Text(Grants) is { Length: > 0 } granted)
        {
            // What it is made from lets Samus do so much: this one begins with the same, and may be told otherwise.
            said = said.With(Grants, new JsonText(id));
            JsonObject grants = project.Beneath(Equipment)!.At("equipment", granted, "grants") as JsonObject ?? new JsonObject();
            state = state.EditOwn(project, Equipment, all => all.WithAt(["equipment", id], new JsonObject().Add("grants", grants)));
        }

        state = state.WithText(made, said + "\n").WithWords(project, $"{id}_title", name.Trim().ToUpperInvariant());
        foreach (string language in Languages(project))
        {
            // Its words are the same as those of the one it is made from until it is given others.
            if (project.Beneath(language)?[whole.Text("message") + "_description"] is { } description)
                state = state.EditOwn(project, language, words => words.With($"{id}_description", description));
        }

        return state;
    }

    /// <summary>The state without a thing the mod makes, and with nothing of its own left.</summary>
    public static ModState Deleted(ModProject project, ModState state, string path)
    {
        string id = IdOf(path);
        if (path.StartsWith(Items, StringComparison.Ordinal))
        {
            state = WithPicture(project, state, path, null).EditOwn(project, Equipment, all => all.WithAt(["equipment", id], null));
            state = state.WithWords(project, $"{id}_title", null).WithWords(project, $"{id}_description", null);
        }
        else if (state.Own(project, path).Text(Code) is { Length: > 0 } code)
            state = state.WithText(code, null);
        return state.WithText(path, null);
    }

    /// <summary>A room that has a thing in it; null where none does.</summary>
    public static string? RoomWith(ModProject project, string path) => project.Rooms.FirstOrDefault(room => UsedIn(project.Room(room).ThingsOf()).Contains(path));

    /// <summary>The definitions some things of a room are made by, those of their parts among them.</summary>
    public static IEnumerable<string> UsedIn(JsonObject things) => things.Members.Select(each => each.Value).OfType<JsonObject>()
        .SelectMany(thing => thing["parts"] is JsonObject parts ? UsedIn(parts).Prepend(thing.Text("definition")) : [thing.Text("definition")]).Where(path => path.Length > 0);

    /// <summary>The files of the game's languages.</summary>
    private static IEnumerable<string> Languages(ModProject project) => project.Game.DataNamesIn("languages").Select(name => $"languages/{name}.json");

    /// <summary>The words of an item's message in English, by their part of it: its title or its description.</summary>
    public static string WordsOf(ModProject project, string path, string part) => project.State.Own(project, "languages/english.json").Text($"{IdOf(path)}_{part}");

    /// <summary>The state with a part of an item's message, in every language.</summary>
    public static ModState WithWordsOf(ModProject project, ModState state, string path, string part, string words) =>
        state.WithWords(project, $"{IdOf(path)}_{part}", words.Trim().ToUpperInvariant() is { Length: > 0 } said ? said : null);

    /// <summary>Everything a piece of equipment may let Samus do, as the game's own say it, in their order.</summary>
    public static IReadOnlyList<string> Abilities(ModProject project) => [.. ((JsonObject)project.Beneath(Equipment)!["equipment"]!).Members
        .SelectMany(piece => ((piece.Value as JsonObject)?["grants"] as JsonObject)?.Members.Select(grant => grant.Key) ?? []).Distinct()];

    /// <summary>What an item lets Samus do.</summary>
    public static IReadOnlySet<string> AbilitiesOf(ModProject project, string path) =>
        ((project.State.Own(project, Equipment).At("equipment", IdOf(path), "grants") as JsonObject)?.Members.Where(grant => grant.Value is JsonBoolean { Value: true }).Select(grant => grant.Key) ?? []).ToHashSet(StringComparer.Ordinal);

    /// <summary>The state with an item letting Samus do something, or no longer.</summary>
    public static ModState WithAbility(ModProject project, ModState state, string path, string ability, bool on)
    {
        string id = IdOf(path);
        state = state.EditOwn(project, path, said => said.With(Grants, new JsonText(id)));
        return state.EditOwn(project, Equipment, all =>
        {
            JsonObject grants = all.At("equipment", id, "grants") as JsonObject ?? new JsonObject();
            return all.WithAt(["equipment", id], new JsonObject().Add("grants", on ? grants.With(ability, new JsonBoolean(true)) : grants.Without(ability)));
        });
    }

    /// <summary>The file of what an item is seen by, where it has a picture of the mod's.</summary>
    private static string LooksOf(string path) => $"{path[..^".json".Length]}_looks.json";

    /// <summary>The mod's tile an item is seen by; empty where it is seen as what it is made from is.</summary>
    public static string PictureOf(ModProject project, ModState state, string path) =>
        (state.Own(project, LooksOf(path))["steps"] as JsonArray)?.Items.OfType<JsonObject>().FirstOrDefault()?.Text("picture") ?? "";

    /// <summary>The state with an item seen by one of the mod's tiles; null as what it is made from is.</summary>
    public static ModState WithPicture(ModProject project, ModState state, string path, CustomTile? tile)
    {
        string looks = LooksOf(path);
        if (tile is null)
            return state.WithText(looks, null).EditOwn(project, path, said => said.Without("timeline"));
        JsonArray steps = new([.. tile.Pictures.Select(picture => new JsonObject().Add("picture", new JsonText(picture)).Add("updates", new JsonNumber(tile.Updates)))]);
        return state.WithText(looks, new JsonObject().Add("steps", steps).Add("loops_to", new JsonNumber(0)) + "\n").EditOwn(project, path, said => said.With("timeline", new JsonText(looks)));
    }

    /// <summary>The items seen by a tile of the mod's.</summary>
    public static IEnumerable<string> ShownBy(ModProject project, ModState state, string tile) => In(project, state, Items).Where(item => PictureOf(project, state, item) == tile);

    /// <summary>The state with a value of a thing's data changed: left out of its file where it is what the one it is made from has.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="path">The thing.</param>
    /// <param name="names">The names that lead to the value.</param>
    /// <param name="value">The value.</param>
    public static ModState WithValue(ModProject project, ModState state, string path, string[] names, JsonValue value)
    {
        JsonValue? without = Whole(project, state, state.Own(project, path).Text(MadeFrom)).At(names);
        return state.EditOwn(project, path, said => said.WithAt(names, without?.Same(value) == true ? null : value));
    }

    /// <summary>The state with one chance of what an enemy leaves changed, all of them being out of their sum.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="path">The enemy.</param>
    /// <param name="names">The names that lead to the chance within its drops.</param>
    /// <param name="chance">The chance.</param>
    public static ModState WithDrop(ModProject project, ModState state, string path, string[] names, int chance)
    {
        state = WithValue(project, state, path, ["drops", .. names], new JsonNumber(chance));
        var drops = (JsonObject)Whole(project, state, path)["drops"]!;
        double all = new[] { drops["nothing"] }.Concat(new[] { "minor", "major" }.SelectMany(kind => (drops[kind] as JsonObject)?.Members.Select(each => (JsonValue?)each.Value) ?? [])).OfType<JsonNumber>().Sum(each => each.Value);
        return WithValue(project, state, path, ["drops", "out_of"], new JsonNumber(all));
    }

    /// <summary>The path of an enemy's code; empty for one that goes on as what it is made from.</summary>
    public static string CodeOf(ModProject project, string path) => project.State.Own(project, path).Text(Code);

    /// <summary>The state with an enemy given code that does all it does already, to be added to.</summary>
    public static ModState WithOwnCode(ModProject project, ModState state, string path)
    {
        string code = $"code/{IdOf(path)}.luau";
        return state.WithText(code, """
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

            """.ReplaceLineEndings("\n")).EditOwn(project, path, said => said.With(Code, new JsonText(code)));
    }

    /// <summary>
    /// Whether an enemy's behaviour may be all its code's: one made from an enemy with colliders of its own kind's names keeps them, as a file
    /// cannot take away what lies within the one it is made from, and they are none that such an enemy has.
    /// </summary>
    public static bool MayBeAllCode(ModProject project, ModState state, string path) =>
        (Whole(project, state, path)["colliders"] as JsonObject)?.Members.All(each => Enum.TryParse<Engine.Collision.ColliderRole>(each.Key, out _)) ?? true;

    /// <summary>The state with an enemy's behaviour all its code's: a walk toward Samus with a leap now and then.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="path">The enemy.</param>
    /// <param name="seen">The part of its picture that is not clear, which it is as large as and stands by.</param>
    public static ModState WithWalkersCode(ModProject project, ModState state, string path, Rect2I seen)
    {
        string code = $"code/{IdOf(path)}.luau";
        JsonObject whole = Whole(project, state, path);
        string[] timelines = [.. (whole["timelines"] as JsonObject)?.Members.Select(each => each.Key) ?? []];
        string left = timelines.FirstOrDefault(name => name.EndsWith("left", StringComparison.Ordinal)) ?? timelines.FirstOrDefault() ?? "";
        string right = timelines.FirstOrDefault(name => name.EndsWith("right", StringComparison.Ordinal)) ?? left;
        JsonObject box = new JsonObject().Add("left", new JsonNumber(-(seen.Size.X / 2))).Add("top", new JsonNumber(-(seen.Size.Y / 2))).Add("width", new JsonNumber(seen.Size.X)).Add("height", new JsonNumber(seen.Size.Y));
        return state.WithText(code, $$"""
            --!strict
            -- It walks toward Samus, and leaps every so often. Its numbers are in its data, beside this code.
            local Enemy = {}

            function Enemy.on_enter_room(self)
            	self.count = 0
            	self.down = 0
            	self.leaping = false
            end

            function Enemy.behave(self)
            	self:set_facing(self:toward_player())
            	local way = if self:facing() == "left" then -1 else 1
            	self:play(if way < 0 then "{{left}}" else "{{right}}")

            	-- On the ground it walks, until it is time to leap.
            	if self:is_on_ground() and not self.leaping then
            		self.down = 0
            		self.count += 1
            		if self.count >= self:number("updates_between_leaps") then
            			self.count = 0
            			self.leaping = true
            			self.down = -self:number("leap_speed")
            		else
            			self:walk(way * self:number("walk_speed"))
            			return
            		end
            	end

            	-- In the air it goes on across, and falls faster until it lands.
            	self.down = math.min(self.down + self:number("gravity"), 4)
            	self:move_across(way * self:number("walk_speed"))
            	if self:move_down(self.down) and self.down > 0 then
            		self.leaping = false
            	end
            end

            return Enemy

            """.ReplaceLineEndings("\n")).EditOwn(project, path, said => whole.Members.Select(each => each.Key).Where(name => !OfEveryEnemy.Contains(name)).Aggregate(said, static (all, name) => all.With(name, new JsonNull()))
                .With(Scene, new JsonText(Scripted)).With(Code, new JsonText(code))
                .With("colliders", new JsonObject().Add("Body", box).Add("Hurtbox", box))
                .With("picture_offset", new JsonObject().Add("x", new JsonNumber(-(seen.Position.X + seen.Size.X / 2))).Add("y", new JsonNumber(-(seen.Position.Y + seen.Size.Y / 2))))
                .With("numbers", new JsonObject().Add("walk_speed", new JsonNumber(0.75)).Add("leap_speed", new JsonNumber(4)).Add("gravity", new JsonNumber(0.1875)).Add("updates_between_leaps", new JsonNumber(120))));
    }

    /// <summary>The state with an enemy doing again as what it is made from does, its code gone.</summary>
    public static ModState WithoutCode(ModProject project, ModState state, string path)
    {
        if (state.Own(project, path).Text(Code) is not { Length: > 0 } code)
            return state;
        return state.WithText(code, null).EditOwn(project, path, said => said.Text(Scene) == Scripted
            ? new[] { Code, Scene, "colliders", "picture_offset", "numbers" }.Aggregate(said, static (all, gone) => all.Without(gone)).WithoutNulls() : said.Without(Code));
    }

    /// <summary>The state with every one of a thing in the mod's rooms told no more than it may be, as what it is is another now.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="state">The mod's state.</param>
    /// <param name="path">The thing.</param>
    /// <param name="settings">The settings it may be given.</param>
    public static ModState Fitted(ModProject project, ModState state, string path, IEnumerable<string> settings)
    {
        HashSet<string> known = [.. settings, "definition", "at", "parts"];
        foreach (string room in project.Rooms.Where(room => UsedIn(project.Room(room).ThingsOf()).Contains(path)))
        {
            state = state.EditRoom(project, room, file => file.Within("things", things => things.Members.Where(each => each.Value is JsonObject thing && thing.Text("definition") == path)
                .Aggregate(things, (all, each) => all.With(each.Key, ((JsonObject)each.Value).Members.Select(member => member.Key).Where(name => !known.Contains(name))
                    .Aggregate((JsonObject)each.Value, static (thing, name) => thing.Without(name))))));
        }

        return state;
    }

    /// <summary>What is wrong with some code; null where it can be run.</summary>
    /// <param name="project">The mod, whose other files the code may ask for.</param>
    /// <param name="path">The code's file.</param>
    /// <param name="text">What it says.</param>
    public static string? WrongWith(ModProject project, string path, string text)
    {
        try
        {
            string Source(string file) => file == path ? text : project.State.TextOf(project, file) ?? throw new ContentException(file, Words.Of("no_such_code"));
            new ModThings(project.Manifest.Id, Source, static _ => true).Code.Require(path);
            return null;
        }
        catch (ModCodeException wrong)
        {
            return wrong.Problem;
        }
    }

    /// <summary>What is wrong with the items and enemies the mod makes, as the game reads each; null for nothing.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="tried">The game's files with the mod's laid over them.</param>
    public static string? WrongIn(ModProject project, ContentLibrary tried) =>
        In(project, project.State, Items).Concat(In(project, project.State, Enemies)).Select(path => WrongWith(project, tried, path)).FirstOrDefault(wrong => wrong is not null);

    /// <summary>What is wrong with one of them; null for nothing.</summary>
    /// <param name="project">The mod.</param>
    /// <param name="tried">The game's files with the mod's laid over them.</param>
    /// <param name="path">The thing.</param>
    /// <exception cref="ContentException">Its data cannot be read.</exception>
    public static string? WrongWith(ModProject project, ContentLibrary tried, string path)
    {
        if (path.StartsWith(Items, StringComparison.Ordinal))
        {
            ItemType.Read(tried, path);
            return null;
        }

        if (CodeOf(project, path) is { Length: > 0 } code && project.State.TextOf(project, code) is { } text && WrongWith(project, code, text) is { } wrong)
            return wrong;
        Enemy enemy = tried.MakeEnemy(path);
        try
        {
            enemy.TryValues(tried);
            return null;
        }
        finally
        {
            enemy.Free();
        }
    }

    /// <summary>The state with a thing as another mod has it, with all that is its own.</summary>
    public static ModState Copied(ModProject project, ModState state, ModProject from, string path)
    {
        string id = IdOf(path);
        if (state.TextOf(project, path) is not null)
            state = Deleted(project, state, path);
        JsonObject said = from.State.Own(from, path);
        state = state.WithText(path, said + "\n");
        foreach (string file in new[] { said.Text(Code), LooksOf(path) }.Where(file => file.Length > 0))
        {
            if (from.State.TextOf(from, file) is { } text)
                state = state.WithText(file, text);
        }

        if (from.State.Own(from, Equipment).At("equipment", id) is { } equipment)
            state = state.EditOwn(project, Equipment, all => all.WithAt(["equipment", id], equipment));
        foreach (string language in Languages(project))
        {
            foreach (string name in new[] { $"{id}_title", $"{id}_description" })
            {
                if (from.State.Own(from, language)[name] is { } words)
                    state = state.EditOwn(project, language, all => all.With(name, words));
            }
        }

        return state;
    }

    /// <summary>Whether two mods have a thing the same.</summary>
    public static bool AreSame(ModProject one, ModProject other, string path)
    {
        return Said(one) == Said(other);

        string Said(ModProject mod)
        {
            JsonObject said = mod.State.Own(mod, path);
            return string.Join('\n', new[] { said.ToString(), mod.State.TextOf(mod, said.Text(Code) is { Length: > 0 } code ? code : LooksOf(path)) ?? "",
                mod.State.Own(mod, Equipment).At("equipment", IdOf(path))?.ToString() ?? "", WordsOf(mod, path, "title"), WordsOf(mod, path, "description") });
        }
    }
}
