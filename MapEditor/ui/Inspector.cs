using System.Globalization;
using System.Text.RegularExpressions;
using Engine.Json;
using Engine.World;
using Game.Rooms;
using Godot;

namespace MapEditor;

/// <summary>
/// What is chosen in the room, and all that may be told of it: a door, a thing, tiles marked out, or, with none of them, the room itself.
/// </summary>
internal sealed partial class Inspector : VBoxContainer
{
    /// <summary>What the window shares.</summary>
    private readonly Editor _editor;

    /// <summary>The window, whose dialogs are opened.</summary>
    private readonly EditorWindow _window;

    /// <summary>What it was made of, so that a field being typed in is not made again under the words.</summary>
    private object? _of;

    /// <summary>Whether the settings a thing leaves as they are are shown too.</summary>
    private bool _more;

    /// <summary>The code of the thing or the rule chosen, kept as the panel is made again so that what is typed in it stays.</summary>
    private readonly CodePane _code;

    /// <summary>For Godot, which makes its classes with nothing given.</summary>
    public Inspector() => (_editor, _window, _code) = (null!, null!, null!);

    /// <summary>The panel of an editor's window.</summary>
    public Inspector(Editor editor, EditorWindow window)
    {
        (_editor, _window) = (editor, window);
        _code = new CodePane(editor, window);
        AddThemeConstantOverride("separation", 12);
    }

    /// <summary>Shows what is chosen now.</summary>
    public void Refresh()
    {
        var of = (_editor.Room, _editor.State, _editor.Thing, _editor.Region, _editor.RoomFile, _more, _editor.Region is null ? null : _editor.Layout, _editor.Project.Rooms.Count, _editor.Rule, _editor.Project.State.Texts);
        if (of.Equals(_of))
            return;
        _of = of;
        if (_code.GetParent() == this)
            RemoveChild(_code);
        this.Clear();
        if (_editor.Region is { } region)
            ShowTiles(region);
        else if (_editor.Rule.Length > 0 && RoomRules.RuleOf(_editor.RoomFile, _editor.Rule) is { } rule)
            ShowRule(_editor.Rule, rule);
        else if (_editor.Door is { } door)
            ShowDoor(door);
        else if (_editor.Thing.Length > 0)
            ShowThing(_editor.Thing, _editor.RoomFile.ThingOf(_editor.Thing)!);
        else
            ShowRoom();
    }

    /// <summary>What is chosen, by its name, with a button to delete it, under one that goes back to the room.</summary>
    private void Heading(string words, bool deletes)
    {
        if (_editor.Region is not null || _editor.Thing.Length > 0 || _editor.Rule.Length > 0)
        {
            Button back = Look.Choice("←  " + Words.Named(_editor.Room), false, _editor.ChooseRoom, tip: "Esc");
            back.Alignment = HorizontalAlignment.Left;
            AddChild(back);
        }

        Label name = Look.Label(words, null, 16).Wide();
        name.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        HBoxContainer heading = new HBoxContainer { CustomMinimumSize = new Vector2(0, 32) }.Holding(name);
        if (deletes)
            heading.AddChild(Look.Button(Words.Of("delete"), _editor.Delete, "Delete"));
        AddChild(heading);
    }

    /// <summary>Tiles marked out: how they behave, and that they may be the brush; on the second layer, the part of the picture behind the room, to be copied or cleared.</summary>
    private void ShowTiles(Rect2I region)
    {
        Heading(Words.Of("tiles_by", region.Size.X, region.Size.Y), deletes: true);
        if (_editor.Editing == Editing.Backdrop)
        {
            AddChild(Look.Button(Words.Of("copy_backdrop"), UseAsBrush, "Ctrl+C"));
            return;
        }

        Stamp marked = Stamp.Cut(_editor.Layout, region);
        string[] behaviours = [.. marked.Tiles.Values.Select(TileSets.BehaviourOf).Distinct()];
        AddChild(Look.Named(Words.Of("behaves_as"), RoomScreen.BehaviourList(_editor, behaviours.Length == 1 ? behaviours[0] : "mixed", behaviour =>
        {
            if (behaviour != "mixed")
                _editor.EditLayout(layout => layout.With(Stamp.Cut(layout, region).Each(tile => _editor.Sets.Behaving(tile, behaviour, layout.Graphics)).At(region.Position)));
        })));
        AddChild(Look.Button(Words.Of("use_as_brush"), UseAsBrush, "Ctrl+C"));
        AddChild(Look.Button(Words.Of("save_pattern"), () => _window.Open(new SavePatternDialog(_editor, marked))));
        if (marked.Single is { Picture.Length: > 0 } tile)
            AddChild(_window.EditTileButton(tile));
    }

    /// <summary>Takes what is marked out for the brush.</summary>
    public void UseAsBrush() => _editor.Copy();

    /// <summary>A door: its cap, where it leads, and what else its cap goes by.</summary>
    private void ShowDoor(Door door)
    {
        ModProject project = _editor.Project;
        Heading(Words.Of("door"), deletes: true);
        var caps = new GridContainer { Columns = 3 }.Wide();
        foreach (DoorCap.Colours? cap in new DoorCap.Colours?[] { DoorCap.Colours.Blue, DoorCap.Colours.Red, DoorCap.Colours.Green, DoorCap.Colours.Yellow, DoorCap.Colours.Grey, null })
        {
            Button button = Look.Button(cap is { } colour ? Words.Of("cap:" + colour) : Words.Of("no_cap"), () => project.Edit(state => Doors.WithCap(project, state, door, cap))).Wide();
            button.AddThemeStyleboxOverride("normal", Look.Box(Look.Field, cap == door.Cap ? Look.Accent : Look.Chosen, 8));
            button.AddThemeColorOverride("font_color", cap is null ? Look.Text : RoomCanvas.ColourOf(cap));
            caps.AddChild(button);
        }

        AddChild(Look.Named(Words.Of("cap"), caps));
        Label leads = Look.Label(door.Leads ? Words.Named(door.ToRoom) : Words.Of("nowhere"), door.Leads ? Look.Text : Look.Wrong);
        AddChild(Look.Named(Words.Of("leads_to"), new VBoxContainer().Wide().Holding(leads, Look.Main(Words.Of(door.Leads ? "change" : "link_door"), () => _window.Open(new LinkDoorDialog(_editor, _window, door))))));
        if (Doors.From(project, door) is { } other)
            AddChild(Look.Button(Words.Of("go_to_door"), () => _editor.Follow(other.Room, other.Name), Words.Of("ctrl_click")));

        // What the cap itself is told, as the condition that holds a grey one shut.
        JsonObject thing = _editor.RoomFile.ThingOf(door.Name)!;
        if (thing["parts"] is JsonObject { Members.Count: > 0 } parts)
        {
            foreach ((string name, JsonValue value) in parts.Members)
            {
                Settings("door_cap", (JsonObject)value, ["colour"], (setting, given) => _editor.EditRoom(room => room.EditThing(door.Name, each =>
                    each.Within("parts", all => all.Within(name, part => given is null ? RoomEdits.Unset(project, _editor.Room, door.Name, part, setting.Name, setting.Without) : part.With(setting.Name, given))))));
            }
        }
    }

    /// <summary>A thing of the room: where it is, and its settings.</summary>
    private void ShowThing(string name, JsonObject thing)
    {
        Heading(RoomEdits.CalledFor(thing), deletes: thing.Text("kind") != "terrain");
        if (RoomEdits.PlaceOf(thing) is { } at)
        {
            AddChild(Look.Named(Words.Of("at"), Look.Entry($"{at.X}, {at.Y}", words =>
            {
                if (NumbersIn(words) is { Length: 2 } to)
                    _editor.EditRoom(room => room.EditThing(name, each => each.With("at", JsonEdit.List((int)to[0], (int)to[1]))));
                else
                    Again();
            })));
        }

        if (Backdrops.IsBackdrop(_editor.Project, thing))
            AddChild(Look.Named(Words.Of("picture"), BackdropPicture(name, thing)));
        Settings(RoomEdits.WhatIs(thing), thing, [], (setting, given) => _editor.EditRoom(room => room.EditThing(name, each =>
            given is null ? RoomEdits.Unset(_editor.Project, _editor.Room, name, each, setting.Name, setting.Without) : each.With(setting.Name, given))));
        if (_editor.Things.TakesCode(RoomEdits.WhatIs(thing)))
        {
            ModProject project = _editor.Project;
            string room = _editor.Room;
            Code(thing.Text(PlacedCode.Setting), state => PlacedCode.Given(project, state, room, name, out _), state => PlacedCode.Removed(project, state, room, name));
        }
    }

    /// <summary>
    /// The code of the thing or the rule chosen, under a line: to be read and changed where it is the mod's, with a button that takes
    /// it away; or a button that gives it code of its own.
    /// </summary>
    /// <param name="file">Its code's file; empty for none.</param>
    /// <param name="given">Gives it code of its own.</param>
    /// <param name="removed">Takes its code away.</param>
    private void Code(string file, Func<ModState, ModState> given, Func<ModState, ModState> removed)
    {
        ModProject project = _editor.Project;
        this.Holding(new HSeparator(), Look.Label(Words.Of("code"), null, 15));
        if (file.Length > 0 && project.State.TextOf(project, file) is not null)
        {
            _code.Show(file);
            this.Holding(_code, Look.Button(Words.Of("remove_code"), () => project.Edit(removed)));
        }
        else
            AddChild(Look.Button(Words.Of("give_own_code"), () => project.Edit(given)));
    }

    /// <summary>
    /// A rule of the room: the moment it follows, by whom, when, and what it does: the facts it records, the patch of tiles it lays, the
    /// enemy it brings in and where, the thing it tells a word, the sound it plays, the message it shows, and its code.
    /// </summary>
    private void ShowRule(string name, JsonObject rule)
    {
        ModProject project = _editor.Project;
        string room = _editor.Room;
        Heading(Words.Setting(name), deletes: true);
        void Give(string setting, JsonValue? value) => project.Edit(state => RoomRules.With(project, state, room, name, setting, value));
        Control Choose(IReadOnlyList<string> names, Func<string, string> called, string setting) =>
            Look.List(names.Select(called).Prepend(Words.Of("none")), names.ToList().IndexOf(rule.Text(setting)) + 1, at => Give(setting, at == 0 ? null : new JsonText(names[at - 1])));
        Control Typed(string setting) => Look.Entry(rule.Text(setting), words => Give(setting, new JsonText(words.Trim())));

        string[] moments = [.. RoomMoments.All.Concat(project.Definition.Moments).Select(moment => moment.Name)];
        AddChild(Look.Named(Words.Of("rule_on"), Look.List(moments.Select(Words.Setting), Array.IndexOf(moments, rule.Text("on")), at => Give("on", new JsonText(moments[at])))));
        AddChild(Look.Named(Words.Of("rule_by"), Typed("by")));
        AddChild(Look.Named(Words.Of("rule_when"), ConditionFields(rule["when"] ?? new JsonObject(), "always", when => Give("when", when))));
        string records = string.Join(", ", (rule["records"] as JsonArray)?.Items.OfType<JsonText>().Select(each => each.Value) ?? []);
        AddChild(Look.Named(Words.Of("rule_records"), Look.Entry(records, words =>
            Give("records", new JsonArray([.. words.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(fact => new JsonText(fact))])))));
        AddChild(Look.Named(Words.Of("rule_applies_patch"), Choose(_editor.Layout.PatchNames, Words.Setting, "applies_patch")));
        AddChild(Look.Named(Words.Of("rule_spawns"), Choose([.. project.Content.DataNamesIn(MadeThings.Enemies).Select(each => $"{MadeThings.Enemies}/{each}.json")], Words.Named, "spawns")));
        if (rule.Text("spawns").Length > 0)
        {
            int[] at = rule.Numbers("spawns_at") ?? [0, 0];
            AddChild(Look.Named(Words.Of("rule_spawns_at"), Look.Entry($"{at[0]}, {at[1]}", words =>
            {
                if (NumbersIn(words) is { Length: 2 } to)
                    Give("spawns_at", JsonEdit.List((int)to[0], (int)to[1]));
                else
                    Again();
            })));
        }

        AddChild(Look.Named(Words.Of("rule_tells"), Choose(RoomEditsThings(), each => $"{RoomEdits.CalledFor(_editor.RoomFile.ThingOf(each)!)} ({each})", "tells")));
        if (rule.Text("tells").Length > 0)
            AddChild(Look.Named(Words.Of("rule_what"), Typed("what")));
        AddChild(Look.Named(Words.Of("rule_plays"), Typed("plays")));
        AddChild(Look.Named(Words.Of("rule_shows"), Typed("shows")));
        Code(rule.Text("runs"), state => RoomRules.WithCode(project, state, room, name, out _), state => RoomRules.WithoutCode(project, state, room, name));

        string[] RoomEditsThings() => [.. _editor.RoomFile.ThingsOf().Members.Select(each => each.Key)];
    }

    /// <summary>
    /// The picture of a backdrop of the room: any of the game's backdrop pictures, or the mod's, or a PNG chosen to be the mod's own. One it
    /// names that is not there is listed as it is, and told of among the room's problems.
    /// </summary>
    private Control BackdropPicture(string name, JsonObject thing)
    {
        ModProject project = _editor.Project;
        string now = thing.Text("picture");
        List<string> pictures = [.. Backdrops.PicturesOf(project)];
        if (!pictures.Contains(now))
            pictures.Insert(0, now);
        OptionButton list = Look.List(pictures.Select(Backdrops.Called), pictures.IndexOf(now),
            at => _editor.EditRoom(room => room.EditThing(name, each => each.With("picture", new JsonText(pictures[at])))));
        list.TooltipText = now;
        return new VBoxContainer().Wide().Holding(list, Look.Button(Words.Of("png_of_own"), () =>
            _window.ChooseFile(Words.Of("png_of_own"), "*.png", saves: false, "", file => project.Edit(state => Backdrops.WithOwnPicture(project, state, _editor.Room, name, file)))));
    }

    /// <summary>The room: its size, what it is drawn with and plays, and what of it has no place.</summary>
    private void ShowRoom()
    {
        ModProject project = _editor.Project;
        JsonObject room = _editor.RoomFile;
        RoomLayout layout = _editor.Layout;
        string path = _editor.Room;
        Heading(Words.Named(path), deletes: false);
        var screens = new Vector2I(layout.Columns, layout.Rows) / RoomEdits.ScreenTiles;
        AddChild(Look.Named(Words.Of("screens"), Look.Entry($"{screens.X} × {screens.Y}", words =>
        {
            if (NumbersIn(words) is { Length: 2 } to && to[0] is >= 1 and <= 32 && to[1] is >= 1 and <= 32)
                _window.Try(() => project.Edit(state => RoomEdits.Resized(project, state, path, new Vector2I((int)to[0], (int)to[1]))));
            Again();
        })));

        IReadOnlyList<string> states = RoomSight.StatesOf(room);
        if (states.Count > 1)
            AddChild(Look.Named(Words.Of("state"), Look.List(states.Select(Words.Setting), states.ToList().IndexOf(_editor.State), at => _editor.ShowState(states[at]))));
        IReadOnlyList<string> graphics = _editor.Sets.Graphics;
        AddChild(Look.Named(Words.Of("graphics"), Look.List(graphics.Select(Words.Named), graphics.ToList().IndexOf(layout.Graphics), at =>
        {
            _editor.Set = graphics[at];
            _editor.EditLayout(tiles => tiles.DrawnWith(graphics[at]));
        })));

        string state = _editor.State;
        if (state.Length > 0)
        {
            var said = (JsonObject)((JsonObject)room["versions"]!)[state]!;
            AddChild(Look.Named(Words.Of("state_when"), ConditionFields(said["when"] ?? new JsonObject(), "always",
                when => project.Edit(each => RoomStates.WithCondition(project, each, path, state, when)))));
            HBoxContainer changes = new HBoxContainer().Holding(Look.Button(Words.Of("add_state"), () => _window.Open(new NewStateDialog(_editor, path, state))));
            if (states.Count > 1)
            {
                changes.AddChild(Look.Button(Words.Of("delete_state"), () => _window.Ask(Words.Of("delete_state_sure", Words.Setting(state)), Words.Of("delete_state"),
                    () => _window.Try(() => project.Edit(each => RoomStates.Deleted(project, each, path, state))))));
            }

            AddChild(changes);
            string[] music = [.. project.Rooms.SelectMany(each => (project.Room(each)["versions"] as JsonObject)?.Members.Select(one => ((JsonObject)one.Value).Text("music")) ?? []).Where(name => name.Length > 0).Distinct().Order(StringComparer.Ordinal)];
            AddChild(Look.Named(Words.Of("music"), Look.List(music.Select(Words.Named).Prepend(Words.Of("no_music")), Array.IndexOf(music, said.Text("music")) + 1, at =>
                _editor.EditRoom(file => file.Within("versions", all => all.Within(state, each => each.With("music", new JsonText(at == 0 ? "" : music[at - 1]))))))));
        }

        if (_editor.Editing == Editing.Effects)
            ShowEffects(room, path);
        (string Name, JsonObject Thing)[] without = [.. room.ThingsOf().Members.Select(each => (each.Key, (JsonObject)each.Value)).Where(each => RoomEdits.PlaceOf(each.Item2) is null && each.Item2.Text("kind") != "terrain")];
        if (without.Length > 0)
        {
            VBoxContainer list = new VBoxContainer().Wide();
            list.AddThemeConstantOverride("separation", 2);
            foreach ((string name, JsonObject thing) in without)
            {
                Button line = Look.Choice(RoomEdits.CalledFor(thing), false, () =>
                {
                    (_editor.Thing, _editor.Tool) = (name, Tool.Select);
                    _editor.Show();
                });
                line.Alignment = HorizontalAlignment.Left;
                list.AddChild(line);
            }

            AddChild(Look.Named(Words.Of("in_all_of_it"), list));
        }

        VBoxContainer rules = new VBoxContainer().Wide();
        rules.AddThemeConstantOverride("separation", 2);
        foreach (string name in RoomRules.Of(room))
        {
            Button line = Look.Choice($"{Words.Setting(name)}  ({Words.Setting(RoomRules.RuleOf(room, name)!.Text("on"))})", false, () =>
            {
                (_editor.Rule, _editor.Thing, _editor.Region) = (name, "", null);
                _editor.Show();
            });
            line.Alignment = HorizontalAlignment.Left;
            rules.AddChild(line);
        }

        rules.AddChild(Look.Button(Words.Of("add_rule"), () =>
        {
            string added = "";
            project.Edit(state => RoomRules.Added(project, state, path, RoomMoments.RoomEntered.Name, out added));
            (_editor.Rule, _editor.Thing, _editor.Region) = (added, "", null);
            _editor.Show();
        }));
        AddChild(Look.Named(Words.Of("rules"), rules));

        if (project.IsNew(path))
            AddChild(Look.Button(Words.Of("delete_room"), () => _window.Ask(Words.Of("delete_room_sure", Words.Named(path)), Words.Of("delete_room"), () => project.Edit(state => RoomEdits.Deleted(project, state, path)))));
    }

    /// <summary>The effects laid over the room, its third layer: each to be chosen, and one of any kind to be added.</summary>
    private void ShowEffects(JsonObject room, string path)
    {
        VBoxContainer list = new VBoxContainer().Wide();
        list.AddThemeConstantOverride("separation", 2);
        foreach ((string name, JsonValue value) in room.ThingsOf().Members.Where(each => each.Value is JsonObject thing && RoomEdits.IsEffect(thing)))
        {
            Button line = Look.Choice(RoomEdits.CalledFor((JsonObject)value), false, () =>
            {
                (_editor.Thing, _editor.Rule) = (name, "");
                _editor.Show();
            });
            line.Alignment = HorizontalAlignment.Left;
            list.AddChild(line);
        }

        string[] kinds = [.. RoomEdits.EffectKinds.Where(kind => _editor.Project.Definition.AllPlacedKinds.Any(each => each.Name == kind)).Order(StringComparer.Ordinal)];
        list.AddChild(Look.List(kinds.Select(kind => Words.Named(kind)).Prepend(Words.Of("add_effect")), 0, at =>
        {
            if (at == 0)
                return;
            string kind = kinds[at - 1], named = room.FreeName(PlacedKind.PascalCase(kind));
            _editor.EditRoom(json => json.Within("things", things => things.With(named, _editor.Project.Usual.New(kind, path, _editor.Layout.Graphics))));
            (_editor.Thing, _editor.Rule) = (named, "");
            _editor.Show();
        }));
        AddChild(Look.Named(Words.Of("effects"), list));
    }

    /// <summary>Makes the panel again, as what was typed was not taken.</summary>
    private void Again()
    {
        _of = null;
        Callable.From(Refresh).CallDeferred();
    }

    /// <summary>The settings of a thing: those it is given, and after a button those it leaves as they are.</summary>
    /// <param name="what">What the thing is.</param>
    /// <param name="given">What the room's file says of it.</param>
    /// <param name="apart">Settings shown elsewhere.</param>
    /// <param name="changed">Gives a setting a value; null to leave it as it is without one.</param>
    private void Settings(string what, JsonObject given, IReadOnlyList<string> apart, Action<ThingSetting, JsonValue?> changed)
    {
        ThingSetting[] settings = [.. _editor.Things.Of(what).Where(setting => !apart.Contains(setting.Name))];
        // Those nearly every thing is told are always shown.
        string[] usual = ["present_when", "starts_facing", "held_shut_by"];
        foreach (ThingSetting setting in settings.Where(setting => given[setting.Name] is not null || usual.Contains(setting.Name)))
            AddChild(Shown(setting));
        ThingSetting[] rest = [.. settings.Where(setting => given[setting.Name] is null && !usual.Contains(setting.Name))];
        if (rest.Length == 0)
            return;
        AddChild(Look.Button(Words.Of(_more ? "less" : "more"), () =>
        {
            _more = !_more;
            Refresh();
        }));
        if (_more)
        {
            foreach (ThingSetting setting in rest)
                AddChild(Shown(setting));
        }

        Control Shown(ThingSetting setting)
        {
            JsonValue value = given[setting.Name] ?? setting.Without;
            string name = Words.Setting(setting.Name);
            void Give(JsonValue made) => changed(setting, made.Same(setting.Without) ? null : made);
            switch (setting.Form)
            {
                case SettingForm.Flag:
                    return Look.Tick(name, value is JsonBoolean { Value: true }, on => Give(new JsonBoolean(on)));
                case SettingForm.Choice:
                    return Look.Named(name, Look.List(setting.Choices.Select(Words.Setting), setting.Choices.ToList().IndexOf(((JsonText)value).Value), at => Give(new JsonText(setting.Choices[at]))));
                case SettingForm.Thing:
                    string[] things = [.. _editor.RoomFile.ThingsOf().Members.Select(each => each.Key)];
                    return Look.Named(name, Look.List(things.Select(each => $"{RoomEdits.CalledFor(_editor.RoomFile.ThingOf(each)!)} ({each})").Prepend(Words.Of("none")),
                        Array.IndexOf(things, (value as JsonText)?.Value) + 1, at => Give(new JsonText(at == 0 ? "" : things[at - 1]))));
                case SettingForm.Condition:
                    return Look.Named(name, ConditionFields(value, setting.Name == "present_when" ? "always" : "none", made => changed(setting, made)));
                case SettingForm.Number:
                    return Look.Named(name, Look.Entry(value.ToString(), words =>
                    {
                        if (NumbersIn(words) is { Length: 1 } to)
                            Give(new JsonNumber(to[0]));
                        else
                            Again();
                    }));
                case SettingForm.Numbers:
                    int count = ((JsonArray)value).Items.Count;
                    return Look.Named(name, Look.Entry(string.Join(", ", ((JsonArray)value).Items), words =>
                    {
                        if (NumbersIn(words) is { } to && to.Length == count)
                            Give(new JsonArray([.. to.Select(number => new JsonNumber(number))]));
                        else
                            Again();
                    }));
                case SettingForm.Text:
                    return Look.Named(name, Look.Entry(((JsonText)value).Value, words => Give(new JsonText(words))));
                default:
                    return Look.Named(name, Look.Entry(value.ToString().ReplaceLineEndings(" "), words => ReadJson(words, Give)));
            }
        }

    }

    /// <summary>A question about the game: what is asked, and of what. One that joins others is written as its file writes it.</summary>
    /// <param name="value">The question as its file says it; an empty object for none.</param>
    /// <param name="none">The words of asking none, by their name.</param>
    /// <param name="changed">Told the question asked now; null for none.</param>
    private VBoxContainer ConditionFields(JsonValue value, string none, Action<JsonValue?> changed)
    {
        string[] kinds = [.. Enum.GetValues<ConditionKind>().Select(kind => PlacedKind.SnakeCase(kind.ToString()))];
        KeyValuePair<string, JsonValue>? asked = value is JsonObject { Members.Count: 1 } question ? question.Members[0] : null;
        VBoxContainer fields = new VBoxContainer().Wide().Holding(Look.List(kinds.Select(Words.Setting).Prepend(Words.Of(none)), asked is { } now ? Array.IndexOf(kinds, now.Key) + 1 : 0, at =>
            changed(at == 0 ? null : new JsonObject().Add(kinds[at - 1], kinds[at - 1] is "all" or "any" or "none" ? new JsonArray([]) : TakesNothing(kinds[at - 1]) ? new JsonBoolean(true) : new JsonText("")))));
        if (asked is { } of && of.Value is JsonText about)
            fields.AddChild(Look.Entry(about.Value, words => changed(new JsonObject().Add(of.Key, new JsonText(words)))));
        else if (asked is { Value: JsonArray parts } joined)
            fields.AddChild(Look.Entry(parts.ToString().ReplaceLineEndings(" "), words => ReadJson(words, made => changed(new JsonObject().Add(joined.Key, made)))));
        return fields;

        static bool TakesNothing(string kind) => kind == PlacedKind.SnakeCase(nameof(ConditionKind.RoomHasNoEnemies));
    }

    /// <summary>Reads what is typed as JSON; what is not is told, and what was there stays.</summary>
    private void ReadJson(string words, Action<JsonValue> then)
    {
        try
        {
            then(JsonValue.Parse(words));
        }
        catch (JsonReadException wrong)
        {
            _window.Tell(wrong.Message);
            Again();
        }
    }

    /// <summary>The numbers in some words, whatever parts them; null where there are none.</summary>
    private static double[]? NumbersIn(string words)
    {
        double[] numbers = [.. Number().Matches(words).Select(match => double.Parse(match.Value, CultureInfo.InvariantCulture))];
        return numbers.Length > 0 ? numbers : null;
    }

    /// <summary>A number.</summary>
    [GeneratedRegex(@"-?\d+(\.\d+)?")]
    private static partial Regex Number();
}
