using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.World;
using Game.Menus;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The map of a saved game as a page in the style of the HUD (<see cref="VisorSaveMap"/>), with the project's mod Visor HUD, whose
/// look draws it: how it moves (<see cref="VisorSaveMapMotion"/>), and that a game is taken up from it with one answer, while the
/// game's own styles of the HUD show the cartridge's map.
/// </summary>
public sealed class VisorSaveMapChecks
{
    /// <summary>The style of the project's mod Visor HUD.</summary>
    private const string Visor = Looks.VisorModChecks.Visor;

    /// <summary>What the checks play with: the project's mod Visor HUD alone.</summary>
    private static readonly ProjectMod[] Mods = [new("visor")];

    /// <summary>What of the screen the area's map shows through, as a wide display may have it, and where the HUD's map lies.</summary>
    private static readonly Rect2I Window = new(-16, 24, 288, 144), HudWindow = new(287, 9, 40, 24);

    /// <summary>Wherever the map was moved to before it closes, her cell far past a side of it too, it has a cell for all the window shows on its way.</summary>
    [Check]
    public void TheMapHasCellsForAllItShowsAsItCloses()
    {
        Vector2I onto = new(303, 17);
        foreach (Vector2I from in new Vector2I[] { new(104, 64), new(-240, 64), new(400, -80), new(-16, 160) })
        {
            Vector2I cells = VisorSaveMapMotion.CellsAbout(Window, HudWindow, from, 8);
            for (int update = 0; update <= VisorSaveMapMotion.ClosesOntoFor; update++)
            {
                (Rect2I window, Vector2I cell) = VisorSaveMapMotion.Closing(update, Window, HudWindow, from, onto, 8);
                Rect2I laid = new(cell - cells / 2 * 8, cells * 8);
                Expect.True(laid.Encloses(window), $"from {from} at {update} the window {window} shows past the cells {laid}");
            }
        }
    }

    /// <summary>The map's window begins where it is and ends as the HUD's map's, closing all the way, with no cell of it cut at a side.</summary>
    [Check]
    public void TheMapClosesFromWhereItIsOntoTheHudsMap()
    {
        Vector2I from = new(104, 64), onto = new(303, 17);
        Expect.Equal((Window, from), VisorSaveMapMotion.Closing(0, Window, HudWindow, from, onto, 8));
        Expect.Equal((HudWindow, onto), VisorSaveMapMotion.Closing(VisorSaveMapMotion.ClosesOntoFor, Window, HudWindow, from, onto, 8));
        int across = Window.Size.X;
        for (int update = 1; update <= VisorSaveMapMotion.ClosesOntoFor; update++)
        {
            (Rect2I now, Vector2I cell) = VisorSaveMapMotion.Closing(update, Window, HudWindow, from, onto, 8);
            Expect.Equal(Vector2I.Zero, (cell - now.Position) % 8);
            Expect.Equal(Vector2I.Zero, now.Size % 8);
            Expect.True(now.Size.X <= across, $"the window only closes, and is {now.Size.X} wide after {across}");
            across = now.Size.X;
        }
    }

    /// <summary>The HUD has taken the map's place before play is its own.</summary>
    [Check]
    public void TheMapHasClosedBeforeTheRoomIsFullyUp() =>
        // The arrival comes up in fifteen levels of two updates and then goes, the map with it.
        Expect.True(VisorSaveMapMotion.ClosesOntoFor + 1 < 30);

    /// <summary>The map is the HUD's own as it gets there, so that nothing changes as the HUD takes its place; and until the HUD's cells are up its own hide that they come.</summary>
    [Check]
    public void TheMapHasTurnedIntoTheHudsByTheTimeItIsThere()
    {
        Expect.Equal((0f, 1f, 0f, 1f, 1f), VisorSaveMapMotion.Becoming(VisorSaveMapMotion.ClosesOntoFor));
        for (int update = 0; update <= VisorSaveMapMotion.ClosesOntoFor; update++)
        {
            (_, float hud, float own, _, _) = VisorSaveMapMotion.Becoming(update);
            Expect.True(Math.Max(hud, own) == 1, $"the map does not dim on the way, as it does at {update}");
        }
    }

    /// <summary>The view has not moved before it begins to close in, and is all but there, its labels lit, when the area's map takes an answer.</summary>
    [Check]
    public void TheViewHasClosedInWhenTheAreasMapTakesAnAnswer()
    {
        Expect.Equal(0f, VisorSaveMapMotion.ClosedIn(-5));
        Expect.True(VisorSaveMapMotion.ClosedIn(VisorSaveMapMotion.AnswersAfter) > 0.98f, "the view is still far off as an answer is taken");
        Expect.Equal(1f, VisorSaveMapMotion.ClosedIn(VisorSaveMapMotion.ClosesInFor));
        Expect.Equal(0f, VisorSaveMapMotion.LabelsLit(0));
        Expect.Equal(1f, VisorSaveMapMotion.MapsLit(VisorSaveMapMotion.ClosesInFrom - VisorSaveMapMotion.MapsFrom));
        Expect.Equal(1f, VisorSaveMapMotion.AreaMapLit(VisorSaveMapMotion.AnswersAfter));
    }

    /// <summary>The answers' keys are those the buttons are on: a keyboard's as they are bound, and a controller's as it prints them.</summary>
    [Check]
    public void AnAnswersKeyIsTheOneItIsGivenWith()
    {
        using GlitchPlay play = Play(Visor, tasSync: false);
        GameSession session = play.Session;
        LetterFont letters = LetterFont.Read(session.Content, Hud.StylesOf(session.Content).SaveMap.Letters);
        int? played = Controllers.Played;
        try
        {
            Controllers.Played = null;
            int letter = Key(GameAction.Confirm).GetWidth();
            session.Options.Bindings[GameAction.Confirm.Name] = ["key:Enter"];
            Expect.True(Key(GameAction.Confirm).GetWidth() > letter, "the key is the one confirming was put on, its name longer than a letter");

            Controllers.Played = 0;
            session.Options.Label(ControllerInput.IdOf(0), FaceLabels.PlayStation);
            Dictionary<string, string> keys = VisorBand.DataOf(session.Content).Keys;
            Expect.True(Key(GameAction.Confirm) == session.Content.LoadTexture(keys["messages/lettering/button_cross.png"]), "a PlayStation's controller confirms with its cross");
            Expect.True(Key(GameAction.Cancel) == session.Content.LoadTexture(keys["messages/lettering/button_circle.png"]), "and goes back with its circle");
        }
        finally
        {
            Controllers.Played = played;
        }

        Texture2D Key(GameAction action)
        {
            using TextureRect key = ItemMessages.KeyOf(session, action.Name, letters) ?? throw new InvalidOperationException($"{action.Name} has no key.");
            return key.Texture;
        }
    }

    /// <summary>Every area a game can be saved in has its map on the planet, and no cell of one lies on another's.</summary>
    [Check]
    public void NoAreasMapLiesOnAnothersOnThePlanet()
    {
        using GlitchPlay play = Play(Visor, tasSync: false);
        GameSession session = play.Session;
        SaveMapData data = SaveMapFile.Read(session.Content);
        Dictionary<string, HudSaveMapAreaData> places = Hud.StylesOf(session.Content).SaveMap.Areas;
        var taken = new Dictionary<Vector2I, string>();
        foreach (string area in data.World.Order)
        {
            Expect.True(places.ContainsKey(area), $"{area} has no place on the planet");
            foreach (AreaCell cell in AreaMaps.Of(session, data.Room.AreaFolder, area).Cells)
            {
                Vector2I at = cell.Place + new Vector2I(places[area].X, places[area].Y);
                Expect.True(taken.TryAdd(at, area), $"{area} lies on {taken[at]} at {at}");
            }
        }
    }

    /// <summary>With REDUCED MOTION on the planet has faded out before the area's map fades in, so the change between them is never seen.</summary>
    [Check]
    public void WithReducedMotionOnePictureFadesBeforeTheNext()
    {
        Expect.Equal(1f, VisorSaveMapMotion.Faded(60, -1));
        Expect.Equal(0f, VisorSaveMapMotion.Faded(60, VisorSaveMapMotion.FadesFor));
        Expect.Equal(1f, VisorSaveMapMotion.Faded(60, 2 * VisorSaveMapMotion.FadesFor));
    }

    /// <summary>
    /// With the mod's style one answer takes the game up: held from the planet it does nothing but close the view in, and
    /// pressed anew on the area's map it loads the game, whose HUD shows again once the map has closed onto it. The
    /// game's own styles, and TAS SYNC, show the cartridge's map.
    /// </summary>
    [Check]
    public void OneAnswerTakesTheGameUpFromTheVisorsMapAlone()
    {
        Expect.True(MapWith(HudStyles.Floating, tasSync: false) is SaveMapMode, "the floating HUD has the cartridge's map");
        Expect.True(MapWith(Visor, tasSync: true) is SaveMapMode, "TAS SYNC has the cartridge's map with the visor too");

        using GlitchPlay play = Play(Visor, tasSync: false);
        GameSession session = play.Session;
        play.Step();
        Expect.True(session.Mode is VisorSaveMapMode, $"the visor has its own map, not {session.Mode.GetType().Name}");
        play.Steps(10);
        play.Step(GameAction.Confirm);
        play.Steps(VisorSaveMapMotion.AnswersAfter + 2);
        Expect.True(session.Mode is VisorSaveMapMode, "confirm on the planet only closes the view in");
        play.Step(GameAction.Confirm);
        bool hidden = false;
        for (int update = 0; update < 120 && session.Mode is not PlayingMode; update++)
        {
            play.Step();
            hidden |= session.Mode is Arrival { Keeps: PlayingMode { Hud.Visible: false } };
        }

        Expect.True(session.Mode is PlayingMode, $"the game is taken up, not left in {session.Mode.GetType().Name}");
        Expect.True(hidden, "the HUD shows nothing while the map closes onto it");
        Expect.True(((PlayingMode)session.Mode).Hud is { Visible: true }, "the HUD shows once the map has closed");
    }

    /// <summary>Cancel on the planet goes back once all of it is gone.</summary>
    [Check]
    public void CancelGoesBackToTheChoiceOfSavedGame()
    {
        using GlitchPlay play = Play(Visor, tasSync: false);
        play.Steps(10);
        play.Step(GameAction.Cancel);
        play.Steps(VisorSaveMapMotion.AllOffFor + 1);
        Expect.True(play.Session.Mode is FileSelectMode, $"cancel leads to the saved games, not {play.Session.Mode.GetType().Name}");
    }

    /// <summary>A press on the words that go back goes back, where one anywhere else takes the game up.</summary>
    [Check]
    public void APressOnCancelGoesBackAndOneBesideItDoesNot()
    {
        Expect.True(PressedAt(map => map.Cancels.GetCenter()) is FileSelectMode, "a press on CANCEL goes back");
        Expect.False(PressedAt(map => map.Cancels.Position - new Vector2I(20, 0)) is FileSelectMode, "one on CONTINUE beside it does not");

        static GameMode PressedAt(Func<VisorSaveMap, Vector2I> place)
        {
            using GlitchPlay play = Play(Visor, tasSync: false);
            play.Steps(VisorSaveMapMotion.ClosesInFrom + VisorSaveMapMotion.AnswersAfter + 5);
            VisorSaveMap map = play.Session.Mode.GetChildren().OfType<VisorSaveMap>().Single();
            Vector2 at = map.GetChildren().OfType<HudStage>().Single().GetGlobalTransformWithCanvas() * (Vector2)place(map);
            play.Session.Step(new GameInput([], [], pointer: new Pointer((Vector2I)at, Moved: true, Pressed: true, Back: false, Wheel: 0)));
            play.Steps(VisorSaveMapMotion.AllOffFor + 1);
            return play.Session.Mode;
        }
    }

    /// <summary>The view is heard to close in once, by itself or as confirm has it, and not at all once the map is left.</summary>
    [Check]
    public void TheViewIsHeardToCloseInOnce()
    {
        Expect.Equal(1, Heard(10, GameAction.Confirm), "with confirm");
        Expect.Equal(1, Heard(10, GameAction.Up), "by itself");
        Expect.Equal(0, Heard(VisorSaveMapMotion.ClosesInFrom - 4, GameAction.Cancel), "left just before");

        static int Heard(int after, GameAction pressed)
        {
            using GlitchPlay play = Play(Visor, tasSync: false);
            string expand = SaveMapFile.Read(play.Session.Content).Sounds.Expand;
            int heard = 0;
            for (int update = 0; update < VisorSaveMapMotion.ClosesInFrom + 20; update++)
            {
                play.Step(update == after ? [pressed] : []);
                heard += play.Session.Sounds.TakeAccepted().Count(sound => sound.Sound == expand);
            }

            return heard;
        }
    }

    /// <summary>The planet, words and the maps lighting up are heard as they come, those the view closes in before are not, and nothing is once the map is left.</summary>
    [Check]
    public void WhatComesUpIsHeardAsItDoes()
    {
        int lights = VisorSaveMapMotion.MapsFor / VisorSaveMapMotion.LightsHeardEvery;
        Expect.Equal((1, 3, lights), Heard(10, GameAction.Up), "by itself");
        Expect.Equal((1, 1, lights), Heard(10, GameAction.Confirm), "with confirm on the planet");
        Expect.Equal((1, 1, 0), Heard(VisorSaveMapMotion.NamesOn - 4, GameAction.Cancel), "left before the name");

        static (int Opens, int Words, int Lights) Heard(int after, GameAction pressed)
        {
            using GlitchPlay play = Play(Visor, tasSync: false);
            int opens = 0, words = 0, lit = 0;
            for (int update = 0; update < VisorSaveMapMotion.ClosesInFrom + VisorSaveMapMotion.ClosesInFor + 10; update++)
            {
                play.Step(update == after ? [pressed] : []);
                foreach ((string channel, _, _, _, _, _) in play.Session.Sounds.TakeMade())
                {
                    opens += channel == "save_map_opens" ? 1 : 0;
                    words += channel == "save_map_words" ? 1 : 0;
                    lit += channel == "save_map_lights" ? 1 : 0;
                }
            }

            return (opens, words, lit);
        }
    }

    /// <summary>The map is heard to close onto the HUD's once, and the HUD to take its place once, that many updates later.</summary>
    [Check]
    public void TheMapIsHeardToCloseAndToLand()
    {
        using GlitchPlay play = Play(Visor, tasSync: false);
        play.Steps(VisorSaveMapMotion.ClosesInFrom + VisorSaveMapMotion.ClosesInFor + 10);
        play.Session.Sounds.TakeMade();
        play.Step([GameAction.Confirm]);
        List<int> closes = [], lands = [];
        for (int update = 0; update < 600; update++)
        {
            play.Step();
            foreach ((string channel, _, _, _, _, _) in play.Session.Sounds.TakeMade())
            {
                if (channel == "save_map_closes")
                    closes.Add(update);
                if (channel == "save_map_lands")
                    lands.Add(update);
            }
        }

        Expect.Equal((1, 1), (closes.Count, lands.Count));
        Expect.Equal(VisorSaveMapMotion.ClosesOntoFor, lands[0] - closes[0]);
    }

    /// <summary>On a wide display, where more of the map shows either side, the arrows at its sides go out with it.</summary>
    [Check]
    public void TheArrowsAtTheSidesGoOutWithAWiderMap()
    {
        (float left, float right) = SidesAt(new Vector2I(256, 224));
        int beside = 8 * Math.Clamp((400 - 256) / 2 / 8 - 2, 0, 5);
        Expect.True(beside > 0);
        Expect.Equal((left - beside, right + beside), SidesAt(new Vector2I(400, 224)));

        static (float Left, float Right) SidesAt(Vector2I display)
        {
            using GlitchPlay play = Play(Visor, tasSync: false);
            play.Session.Shown.Resize(display);
            play.Step();
            return (Arrow("Arrowleft"), Arrow("Arrowright"));

            float Arrow(string name) => ((Sprite2D)play.Session.Mode.FindChild(name, recursive: true, owned: false)).Position.X;
        }
    }

    /// <summary>The planet's title does not show at all where the view closes in before it has come up.</summary>
    [Check]
    public void ATitleTheViewClosesInBeforeDoesNotShow()
    {
        Expect.True(Shows(GameAction.Up), "it comes up by itself");
        Expect.False(Shows(GameAction.Confirm), "confirm just before it keeps it from coming");

        static bool Shows(GameAction pressed)
        {
            using GlitchPlay play = Play(Visor, tasSync: false);
            bool shown = false;
            for (int update = 0; update < VisorSaveMapMotion.TitleOn + 10; update++)
            {
                play.Step(update == VisorSaveMapMotion.TitleOn - 3 ? [pressed] : []);
                shown |= play.Session.Mode.FindChild("Title", recursive: true, owned: false) is Sprite2D { Visible: true };
            }

            return shown;
        }
    }

    /// <summary>A game saved in an area the visor has no place for on its planet has the cartridge's map.</summary>
    [Check]
    public void AnAreaTheVisorHasNoPlaceForHasTheCartridgesMap()
    {
        using GlitchPlay play = Play(Visor, tasSync: false);
        play.Step();
        Dictionary<string, HudSaveMapAreaData> places = Hud.StylesOf(play.Session.Content).SaveMap.Areas;
        Expect.True(places.Remove("crateria", out HudSaveMapAreaData? place), "the look places the gunship's area");
        try
        {
            Expect.True(SaveMapMode.Of(play.Session) is SaveMapMode, "with no place for it the map is the cartridge's");
        }
        finally
        {
            places["crateria"] = place!;
        }
    }

    /// <summary>What the game chosen first shows with a style of the HUD.</summary>
    /// <param name="style">The style, a mod's or one of the game's own.</param>
    /// <param name="tasSync">Whether TAS SYNC is on.</param>
    private static GameMode MapWith(string style, bool tasSync)
    {
        using GlitchPlay play = Play(style, tasSync);
        play.Step();
        return play.Session.Mode;
    }

    /// <summary>
    /// The visor's map follows what changes while it waits for an answer: a display set to another shape has it laid out as one
    /// opened there, still waiting, and its answers' keys are those of what is played with now.
    /// </summary>
    [Check]
    public void TheVisorsMapFollowsTheDisplayAndTheController()
    {
        int? played = Controllers.Played;
        try
        {
            Controllers.Played = null;
            Vector2I own = new(256, 224), wide = new(398, 224);
            using GlitchPlay opened = Waiting(wide), changed = Waiting(own);
            Expect.True(Laid(opened) != Laid(changed), "a wider display has it laid out wider");
            changed.Session.Shown.Resize(wide);
            changed.Step();
            Expect.Equal(Laid(opened), Laid(changed));

            Texture2D key = Key(changed);
            Controllers.Played = 0;
            changed.Step();
            Expect.True(Key(changed) != key, "a controller taken up has its own button beside the answer");

            changed.Step(GameAction.Confirm);
            changed.Steps(VisorSaveMapMotion.WordsOffFor + 2);
            Expect.True(changed.Session.Mode is not VisorSaveMapMode, "it still waited, so the one answer took the game up");
        }
        finally
        {
            Controllers.Played = played;
        }

        static GlitchPlay Waiting(Vector2I display)
        {
            GlitchPlay play = Play(Visor, tasSync: false);
            play.Session.Shown.Resize(display);
            play.Step();
            play.Step(GameAction.Confirm);
            play.Steps(VisorSaveMapMotion.AnswersAfter + 2);
            return play;
        }

        static T Of<T>(GlitchPlay play, string name) where T : Node => (T)play.Session.Mode.FindChild(name, owned: false);
        static Texture2D Key(GlitchPlay play) => Of<TextureRect>(play, "menu_continueKey").Texture;
        static string Laid(GlitchPlay play) =>
            $"left {Of<Sprite2D>(play, "Arrowleft").Position} right {Of<Sprite2D>(play, "Arrowright").Position} continue {Of<PixelText>(play, "menu_continue").Position} above {Of<PixelText>(play, "Above").Position}";
    }

    /// <summary>
    /// The look draws the page on a stage of its own in each mode it is shown in, the choice, the load and the arrival, and is told its
    /// lines in each: the display's whole, the area's name, the words beside it and those under the map while it waits for an answer,
    /// and one alone once the words have gone.
    /// </summary>
    [Check]
    public void TheLookDrawsItOnAStageOfItsOwnInEachMode()
    {
        using GlitchPlay play = Play(Visor, tasSync: false);
        play.Step();
        play.Step(GameAction.Confirm);
        play.Steps(VisorSaveMapMotion.AnswersOn + 2);
        HudStage chosen = Stage();
        Expect.Equal(4f, Lines(chosen));
        play.Step(GameAction.Confirm);
        HudStage loading = Next<GameLoad>();
        Expect.False(ReferenceEquals(chosen, loading), "the load has a stage of its own");
        Expect.Equal(1f, Lines(loading));
        HudStage arriving = Next<Arrival>();
        Expect.False(ReferenceEquals(loading, arriving), "the arrival has a stage of its own");
        play.Step();
        Expect.Equal(1f, Lines(arriving));

        HudStage Next<T>() where T : GameMode
        {
            for (int update = 0; update < 20 && play.Session.Mode is not T; update++)
                play.Step();
            Expect.True(play.Session.Mode is T, $"the map goes on into {typeof(T).Name}, not {play.Session.Mode.GetType().Name}");
            return Stage();
        }

        HudStage Stage() => play.Session.Mode.FindChild("Stage", recursive: true, owned: false) as HudStage ?? throw new CheckFailedException("The look draws no map of a saved game.");

        float Lines(HudStage stage)
        {
            play.Session.DrawLooks();
            return (float)((ShaderMaterial)stage.FindChild("glass", recursive: true, owned: false).Get("material")).GetShaderParameter("part_count");
        }
    }

    /// <summary>The game begun by saving one in the gunship and showing its map.</summary>
    /// <param name="style">The HUD's style, a mod's or one of the game's own.</param>
    /// <param name="tasSync">Whether TAS SYNC is on.</param>
    private static GlitchPlay Play(string style, bool tasSync) =>
        new(Data.Gunship.Room, PixelPosition.FromWhole(1152, 900), Facing.Right, projectMods: Mods, tasSync: tasSync, first: () => new SavedThenMap(style));
}

/// <summary>Saves a game in the gunship, sets the HUD's style and shows the map of where it was saved.</summary>
/// <param name="style">The style, a mod's or one of the game's own.</param>
public partial class SavedThenMap(string style) : GameMode
{
    /// <summary>With the style of the project's mod Visor HUD.</summary>
    public SavedThenMap() : this(Looks.VisorModChecks.Visor) { }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        Session.Configuration.Update<DisplaySettings>(display => display with { HudStyle = style });
        Session.Saves.Write(Session.Slot, SaveData.Capture(Session, Data.Gunship.Room, Data.Gunship.EntryPoint));
        return SaveMapMode.Of(Session) ?? throw new InvalidOperationException("The game just saved has no map.");
    }
}
