using Engine.Ui;
using Engine.Content;
using Engine.Tests;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The pictures of the pause screen and the menus that are one thing are one picture: what shows one again names it, and what
/// shows it another way round turns it (#5562, #5552, #5563, #5555, #5558).
/// </summary>
public sealed class MenuPictureChecks
{
    /// <summary>A tank of her reserves its last step full is shown by the picture of a full one (#5562).</summary>
    [Check]
    public void ATankItsLastStepFullIsTheFullTank()
    {
        ReserveBarData bar = ContentLibrary.ForProject().Data<PauseData>("pause/pause.json").Equipment.Reserve.Bar;
        Expect.Equal(bar.Full, bar.Fills[^1]);
        Expect.Equal(bar.Fills.Count, bar.Fills.Distinct().Count());
        Expect.Equal(Game.Data.Tank.Energy / bar.EnergyPerStep + 1, bar.Fills.Count);
    }

    /// <summary>
    /// The arrows of the pause screen's map and of a saved game's, each way, show one set of pictures, which the highlight
    /// goes through to its last and comes back through (#5552).
    /// </summary>
    [Check]
    public void TheMapsArrowsAreOneArrow()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        PauseMapData pause = content.Data<PauseData>("pause/pause.json").Map;
        SaveMapRoomData saved = content.Data<SaveMapData>("menus/save_map.json").Room;
        List<string> looks = pause.Arrows["up"].Pictures;
        foreach ((string way, _, _) in ScrollingMap.Ways)
        {
            Expect.True(looks.SequenceEqual(pause.Arrows[way].Pictures), $"the pause screen's arrow {way} shows the one arrow");
            Expect.True(looks.SequenceEqual(saved.Arrows[way].Pictures), $"the saved game's arrow {way} shows the one arrow");
        }

        Expect.Equal(pause.Highlight.Updates.Count, looks.Count);
        for (int look = 1; look < looks.Count; look++)
            Expect.Equal(looks[^look], looks[look]);
    }

    /// <summary>
    /// What differs on the pause screen in its words alone is one picture: every area's backdrop, the buttons of the map and of
    /// Samus, the beams' labels, the other equipment's, and the lines of her reserves; her reserves' arrow pulses up and back
    /// down through the same pictures, and is as dim with none as with some (#5558).
    /// </summary>
    [Check]
    public void WhatDiffersInItsWordsAloneOnThePauseScreenIsOnePicture()
    {
        PauseData pause = ContentLibrary.ForProject().Data<PauseData>("pause/pause.json");
        OnePicture(pause.Backdrops.Values.Select(backdrop => backdrop.Picture), "the areas' backdrops");
        OnePicture([pause.Buttons["map"].Lit, pause.Buttons["samus"].Lit], "the lit buttons of a page");
        OnePicture([pause.Buttons["map"].Dim, pause.Buttons["samus"].Dim], "the dim buttons of a page");
        foreach (bool beam in new[] { true, false })
        {
            OnePicture(pause.Equipment.Controls.Values.Where(control => control.Beam == beam).Select(control => control.On), $"the labels switched on, beams {beam}");
            OnePicture(pause.Equipment.Controls.Values.Where(control => control.Beam == beam).Select(control => control.Off), $"the labels switched off, beams {beam}");
        }

        ReserveData reserve = pause.Equipment.Reserve;
        OnePicture([reserve.Auto.Picture, reserve.Manual.Picture, reserve.Tank.Picture], "the lines of her reserves");
        OnePicture([reserve.Arrow.Picture, reserve.ArrowNone.Picture], "the dim arrow of her reserves");
        List<string> pulse = reserve.ArrowPulse.Pictures;
        Expect.Equal(pulse.Count / 2, pulse.Distinct().Count());
        for (int step = 0; step < pulse.Count; step++)
            Expect.Equal(pulse[^(step + 1)], pulse[step]);
    }

    /// <summary>
    /// The menus show one picture of what is one thing: the missile beside the row chosen, the space behind the choice of saved
    /// game and the options, the page of special settings in each language, the frame of a saved game's map (#5558).
    /// </summary>
    [Check]
    public void TheMenusShowOnePictureOfOneThing()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        FileSelectData fileSelect = content.Data<FileSelectData>("menus/file_select.json");
        OptionsMenuData options = content.Data<OptionsMenuData>("menus/options.json");
        GameOverData gameOver = content.Data<GameOverData>("menus/game_over.json");
        SaveMapData saveMap = content.Data<SaveMapData>("menus/save_map.json");
        foreach (TimelineData cursor in new[] { options.Timelines["cursor"], gameOver.Timelines["cursor"] })
        {
            Expect.True(fileSelect.Timelines["cursor"].Steps.Select(step => step.Picture).SequenceEqual(cursor.Steps.Select(step => step.Picture)),
                "the menus' cursors are one");
        }

        Expect.Equal(fileSelect.Background, options.Background);
        OnePicture(options.Special.Values.Select(page => page.Picture), "the special settings' page in each language");
        OnePicture(saveMap.Room.Frames.Values.Select(frame => frame.Picture), "the frame of each area's map");
        foreach (SaveMapAreaData area in saveMap.World.Areas.Values)
            Expect.Equal(area.Label.Lit, area.Label.Dim);
        Expect.True(content.Data<PauseData>("pause/pause.json").Map.Indicator.Steps.Select(step => step.Picture)
            .SequenceEqual(saveMap.Room.Marker.Pulse.Steps.Select(step => step.Picture)), "the sign of a place is one on both maps");
    }

    /// <summary>
    /// The stations' messages that their work is done are in one box, as are the two questions whether to save, by the answer
    /// chosen; and the icons of the grapple beam and the X-ray scope in their messages are the HUD's (#5558).
    /// </summary>
    [Check]
    public void MessagesThatDifferInTheirWordsAloneAreInOneBox()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        MessageBoxStyleData box = content.Data<MessageBoxStyleData>("messages/box.json");
        OnePicture(new[] { "energy_recharge_completed", "missile_recharge_completed", "map_data_access_completed" }.Select(name => box.Notices[name].Picture), "the stations' boxes");
        foreach (string answer in new[] { "yes", "no" })
            Expect.Equal(box.Notices[$"save_confirmation_{answer}"].Picture, box.Notices[$"gunship_save_confirmation_{answer}"].Picture);
        HudValues hud = content.Data<HudValues>("hud/hud.json");
        foreach (string item in new[] { "grapple_beam", "xray_scope" })
            Expect.Equal(hud.Icons[item].SelectedPicture, box.Written.Icons[item]);
    }

    /// <summary>Checks that <paramref name="pictures"/> are all the same one, and that there is one.</summary>
    /// <param name="pictures">The paths of the pictures.</param>
    /// <param name="what">What shows them, for a failure.</param>
    private static void OnePicture(IEnumerable<string> pictures, string what)
    {
        string[] shown = [.. pictures.Distinct()];
        Expect.True(shown.Length == 1 && shown[0].Length > 0, $"{what} are one picture, and are {string.Join(", ", shown)}");
    }

    /// <summary>
    /// A copy there and a copy back show one arrow at one place, whose pictures lie evenly about it, so that it is flipped
    /// where it lies (#5555).
    /// </summary>
    [Check]
    public void ACopyThereAndBackShowsOneArrow()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        FileSelectData data = content.Data<FileSelectData>("menus/file_select.json");
        foreach ((string there, string back) in new[] { ("1_2", "2_1"), ("2_3", "3_2"), ("1_3", "3_1") })
        {
            Expect.Equal(data.Arrows[there], data.Arrows[back]);
            PlaceData at = data.Places["arrow_" + there], backAt = data.Places["arrow_" + back];
            Expect.Equal((at.X, at.Y), (backAt.X, backAt.Y));
            TimelineData arrow = data.Timelines[data.Arrows[there]];
            Point offset = arrow.Offset ?? throw new InvalidOperationException($"The arrow of the copy {there} says nowhere its pictures lie.");
            foreach (TimelineStepData step in arrow.Steps)
                Expect.Equal(content.LoadTexture(step.Picture ?? throw new InvalidOperationException($"A step of the arrow of the copy {there} shows no picture.")).GetHeight(), -2 * offset.Y);
        }
    }

    /// <summary>
    /// The planet of a saved game's map is its areas: every place of it is one area's alone, drawn lit where that area is lit and
    /// dim where it is not, so that the areas together make the whole planet whichever is lit (#5563).
    /// </summary>
    [Check]
    public void EveryPlaceOfThePlanetIsOneAreasLitAndDim()
    {
        ContentLibrary content = ContentLibrary.ForProject();
        SaveMapWorldData world = content.Data<SaveMapData>("menus/save_map.json").World;
        Expect.Equal(world.Order.Count, world.Areas.Count);
        var owners = new Dictionary<Vector2I, string>();
        foreach ((string name, SaveMapAreaData area) in world.Areas)
        {
            Image lit = ContentLibrary.PixelsOf(content.LoadTexture(area.Lit)), dim = ContentLibrary.PixelsOf(content.LoadTexture(area.Dim));
            Expect.Equal(lit.GetSize(), dim.GetSize());
            for (int y = 0; y < lit.GetHeight(); y++)
            {
                for (int x = 0; x < lit.GetWidth(); x++)
                {
                    bool drawn = lit.GetPixel(x, y).A > 0;
                    Expect.Equal(drawn, dim.GetPixel(x, y).A > 0);
                    if (drawn)
                        Expect.True(owners.TryAdd(new Vector2I(x, y), name), $"the planet at {x}, {y} is {name}'s alone");
                }
            }
        }
    }

    /// <summary>
    /// The arrow, whose picture points up, covers the box its corner and size give it whichever way it is turned, its point
    /// at the middle of the side it points to (#5552).
    /// </summary>
    [Check]
    public void AMapsArrowTurnedLiesFromItsCornerAndPointsItsWay()
    {
        var size = new Vector2(15, 8);
        var corner = new Vector2(12, 112);
        foreach ((string way, _, Vector2I step) in ScrollingMap.Ways)
        {
            Transform2D lies = MapArrow.Pointing(way, size, corner);
            Vector2 turned = step.X == 0 ? size : new Vector2(size.Y, size.X);
            Expect.Equal(new Rect2(corner, turned), lies * new Rect2(Vector2.Zero, size));
            Expect.Equal(corner + turned / 2 + new Vector2(step.X, step.Y) * size.Y / 2, lies * new Vector2(size.X / 2, 0));
        }
    }
}
