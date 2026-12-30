using Engine.Configuration;
using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.Tests;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The weapon readout (<see cref="WeaponReadout"/>): its parts centre in its column, its meter's sections fill the
/// column, a count climbs and empties as it should, and the last shot's nought shows before the beam does.
/// </summary>
public sealed class WeaponReadoutChecks
{
    /// <summary>What Select steps through, in its order, the beam first as an empty name.</summary>
    private static readonly string[] Ring = ["", Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs, Equipment.GrappleBeam, Equipment.XrayScope];

    /// <summary>What the readout is told on an update, with five of ten Super Missiles besides.</summary>
    /// <param name="selected">What is in her hand; empty for the beam.</param>
    /// <param name="missiles">How many Missiles she has.</param>
    /// <param name="capacity">How many she can hold.</param>
    /// <param name="firings">How many times she has fired so far, a Missile each time; one more than the update before is a shot.</param>
    /// <param name="powerBombs">How many Power Bombs she has, of five.</param>
    private static ReadoutInput Input(string selected, int missiles, int capacity = 50, int firings = 0, int powerBombs = 0) => new(
        selected, Ring, new Dictionary<string, (int, int)> { [Amounts.Missiles] = (missiles, capacity), [Amounts.SuperMissiles] = (5, 10), [Amounts.PowerBombs] = (powerBombs, 5) },
        new Dictionary<string, string> { [Amounts.Missiles] = Arsenal.Missile }, (firings, Arsenal.Missile), -1, false);

    /// <summary>What <paramref name="draw"/> draws, with the look the game's assets give the readouts.</summary>
    /// <param name="draw">Draws a readout, given what to draw on and the look.</param>
    /// <returns>Everything drawn, in order, each with its picture or none, its place and its colour.</returns>
    private static List<HudDrawing.Drawn> DrawnBy(Action<HudDrawing, ReadoutLook> draw)
    {
        var drawing = new HudDrawing { Edge = Colors.Black };
        draw(drawing, Look());
        return drawing.All;
    }

    /// <summary>The readouts' look, read afresh from the game's own assets.</summary>
    private static ReadoutLook Look() => ReadoutLook.Read(Engine.Content.ContentLibrary.ForProject());

    /// <summary>The readout's column as the game's own assets have it: its sizes, its meter's sections and its times.</summary>
    private static ReadoutColumnData Column() => Look().Data.Column;

    /// <summary>Whether the last rectangle drawn over a pixel, pictures and words left out, is of a colour.</summary>
    /// <param name="drawn">Everything drawn, in order.</param>
    /// <param name="x">The pixel's place across the readout.</param>
    /// <param name="y">Its place down it.</param>
    /// <param name="colour">The colour, before it is brought to five bits a channel as the readout's are.</param>
    private static bool Fills(List<HudDrawing.Drawn> drawn, int x, int y, Color colour) =>
        drawn.FindLast(each => each.Picture is null && each.Text is null && each.Area.HasPoint(new Vector2I(x, y))).Colour == WeaponReadoutRules.Snap(colour);

    /// <summary>
    /// For a player who asked for less motion a count neither kicks at a shot nor shakes as it reaches nought: everything is
    /// drawn where it is at rest (#5152). Where the HUD moves it does.
    /// </summary>
    [Check]
    public void WithReducedMotionACountNeitherKicksNorShakes()
    {
        ReadoutLook look = Look();
        var calm = new WeaponReadout(Column());
        calm.Step(Input(Amounts.Missiles, 0));
        calm.Step(Input(Amounts.Missiles, 0));
        var emptied = new WeaponReadout(Column());
        emptied.Step(Input(Amounts.Missiles, 1));
        emptied.Step(Input(Amounts.Missiles, 0, firings: 1));
        Expect.Equal(Places(calm, moves: false), Places(emptied, moves: false), "drawn where it rests");
        Expect.False(Places(calm, moves: true).SequenceEqual(Places(emptied, moves: true)), "where the HUD moves, it kicks and shakes");

        string Places(WeaponReadout readout, bool moves) =>
            string.Join(" ", DrawnBy((on, _) => readout.Draw(on, look, Vector2I.Zero, 1, _ => false, moves)).Where(drawn => drawn.Picture is not null || drawn.Text is not null).Select(drawn => drawn.Area));
    }

    /// <summary>An item's meter shows it in use as its data says: from the left as the grapple beam's line runs out, from the middle as the X-ray's cone opens (#5160).</summary>
    [Check]
    public void AnItemsMeterLightsAsItsDataSays()
    {
        ReadoutLook look = Look();
        Expect.Equal(ReadoutMeterData.Left, look.MeterOf(Equipment.GrappleBeam)?.From, "the grapple beam's meter lights from the left");
        Expect.Equal(ReadoutMeterData.Middle, look.MeterOf(Equipment.XrayScope)?.From, "the X-ray scope's meter lights from the middle");
        foreach ((string item, int lit) in new[] { (Equipment.GrappleBeam, 0), (Equipment.XrayScope, look.Data.Column.Wide / 2) })
        {
            var readout = new WeaponReadout(Column());
            ReadoutInput resting = Input(item, 10) with { InUse = false };
            readout.Step(resting);
            readout.Step(resting with { InUse = true });
            readout.Step(resting with { InUse = true });
            List<HudDrawing.Drawn> drawn = DrawnBy((on, _) => readout.Draw(on, look, Vector2I.Zero, 1, _ => false, moves: true));
            int top = look.Data.Column.Tall - 8;
            Expect.True(Fills(drawn, lit, top, WeaponReadoutRules.Mix(look.ColourOf(item, _ => false), Colors.White, 0.45f)), $"{item}'s meter is lit from where its data says");
            Expect.False(Fills(drawn, look.Data.Column.Wide - 1, top, WeaponReadoutRules.Mix(look.ColourOf(item, _ => false), Colors.White, 0.45f)), $"{item}'s meter is not yet lit to its right edge");
        }
    }

    /// <summary>A count of one, two or three figures leaves as much of the column on either side, and has as many figures as the most she can hold, but never more than three.</summary>
    [Check]
    public void EveryCountCentresInTheColumn()
    {
        ReadoutColumnData column = Column();
        for (int slots = 1; slots <= 3; slots++)
            Expect.Equal(column.Wide, 2 * WeaponReadoutRules.FiguresFrom(column, slots) + slots * column.FigurePitch - 1);
        Expect.Equal(3, WeaponReadoutRules.Slots(column, 7, 230));
        Expect.Equal(2, WeaponReadoutRules.Slots(column, 7, 50));
        Expect.Equal(3, WeaponReadoutRules.Slots(column, 1500, 5000));
    }

    /// <summary>For capacities from 5 to 5000 the meter's sections run from one edge of the column to the other a pixel apart, and stand for 5, 10 or 50 shots each at 40, 45 and 230.</summary>
    [Check]
    public void TheMeterHasAtMostEightSectionsAndFillsTheColumn()
    {
        ReadoutColumnData column = Column();
        foreach (int capacity in new[] { 5, 10, 40, 45, 100, 230, 400, 401, 999, 5000 })
        {
            (int From, int Width)[] sections = WeaponReadoutRules.Sections(column, capacity);
            Expect.True(sections.Length >= 1 && sections.Length <= column.MostSections);
            Expect.True(sections.All(section => section.Width > 0));
            Expect.Equal(0, sections[0].From);
            Expect.Equal(column.Wide, sections[^1].From + sections[^1].Width);
            for (int index = 1; index < sections.Length; index++)
                Expect.Equal(sections[index - 1].From + sections[index - 1].Width + 1, sections[index].From);
        }
        Expect.Equal(5, WeaponReadoutRules.PerSection(column, 40));
        Expect.Equal(10, WeaponReadoutRules.PerSection(column, 45));
        Expect.Equal(50, WeaponReadoutRules.PerSection(column, 230));
    }

    /// <summary>Of fifty, 13 counts as full, 12 as low and 0 as empty.</summary>
    [Check]
    public void ACountIsLowAtAQuarterAndEmptyAtNought()
    {
        Expect.Equal(WeaponReadoutRules.Level.Full, WeaponReadoutRules.LevelOf(13, 50));
        Expect.Equal(WeaponReadoutRules.Level.Low, WeaponReadoutRules.LevelOf(12, 50));
        Expect.Equal(WeaponReadoutRules.Level.Empty, WeaponReadoutRules.LevelOf(0, 50));
    }

    /// <summary>A colour of eight bits a channel is brought to the nearest the SNES could show, FF5C6C to FF5A6B.</summary>
    [Check]
    public void ColoursKeepToFiveBitsAChannel()
    {
        Color snapped = WeaponReadoutRules.Snap(Color.Color8(0xff, 0x5c, 0x6c));
        Expect.Equal(Color.Color8(0xff, 0x5a, 0x6b), snapped);
    }

    /// <summary>After a pickup of five the count shown is still short of the new one at first, never goes down, and has reached it within twenty updates.</summary>
    [Check]
    public void APickupClimbsToTheNewCount()
    {
        var readout = new WeaponReadout(Column());
        readout.Step(Input(Amounts.Missiles, 10));
        readout.Step(Input(Amounts.Missiles, 15, 55));
        var shown = new List<int>();
        for (int update = 0; update < 20; update++)
        {
            readout.Step(Input(Amounts.Missiles, 15, 55));
            shown.Add(readout.ShownCount(Amounts.Missiles));
        }
        Expect.True(shown[0] < 15);
        Expect.True(shown.Zip(shown.Skip(1)).All(pair => pair.First <= pair.Second));
        Expect.Equal(15, shown[^1]);
    }

    /// <summary>When the last Missile's firing puts the beam back in her hand, the readout goes on showing the Missiles for its set number of updates, and only then the beam.</summary>
    [Check]
    public void TheLastShotsNoughtShowsBeforeTheBeam()
    {
        var readout = new WeaponReadout(Column());
        readout.Step(Input(Amounts.Missiles, 1));
        // The last missile fires and the game puts missiles away at once.
        readout.Step(Input("", 0, firings: 1));
        Expect.Equal(Amounts.Missiles, readout.Shown);
        for (int update = 1; update < Column().PutAwayUpdates; update++)
            readout.Step(Input("", 0, firings: 1));
        Expect.Equal(Amounts.Missiles, readout.Shown);
        readout.Step(Input("", 0, firings: 1));
        Expect.Equal("", readout.Shown);
    }

    /// <summary>Super Missiles chosen in that time are shown on the same update.</summary>
    [Check]
    public void ASelectWhileTheNoughtShowsIsShownAtOnce()
    {
        var readout = new WeaponReadout(Column());
        readout.Step(Input(Amounts.Missiles, 1));
        readout.Step(Input("", 0, firings: 1));
        readout.Step(Input("", 0, firings: 1));
        Expect.Equal(Amounts.Missiles, readout.Shown);
        readout.Step(Input(Amounts.SuperMissiles, 0, firings: 1));
        Expect.Equal(Amounts.SuperMissiles, readout.Shown);
    }

    /// <summary>Of the row of dots, the one of the Missiles shown is filled in their colour, and the Power Bombs', of which she has none, is an empty one's outline with a pixel left open.</summary>
    [Check]
    public void AnEmptyItemsDotIsHollowAndTheShownOneLit()
    {
        var readout = new WeaponReadout(Column());
        readout.Step(Input(Amounts.Missiles, 20));
        ReadoutLook look = Look();
        List<HudDrawing.Drawn> drawn = DrawnBy((on, _) => readout.Draw(on, look, Vector2I.Zero, 1, _ => false, moves: true));
        int left = WeaponReadoutRules.DotsFrom(look.Data.Column, Ring.Length), bottom = look.Data.Column.Tall;
        Expect.True(Fills(drawn, left + 3, bottom - 1, look.ColourOf(Amounts.Missiles, _ => false)), "the missiles' dot is lit");
        // Power bombs, the fourth, have none: their dot is hollow at its bottom right.
        Expect.True(Fills(drawn, left + 9, bottom - 2, new Color(look.Data.EmptyDot)), "the power bombs' dot is an empty one's");
        Expect.False(drawn.Exists(each => each.Area.HasPoint(new Vector2I(left + 10, bottom - 1))), "and hollow");
    }

    /// <summary>At LARGE the same things are drawn as at SMALL, each twice as large and twice as far from the readout's corner.</summary>
    [Check]
    public void LargeIsDrawnTwiceTheSizeOfSmall()
    {
        var readout = new WeaponReadout(Column());
        readout.Step(Input(Amounts.Missiles, 20));
        List<HudDrawing.Drawn> Sized(ReadoutSize weapon) => DrawnBy((on, look) => readout.Draw(on, look, Vector2I.Zero, weapon == ReadoutSize.Large ? 2 : 1, _ => false, moves: true));
        List<HudDrawing.Drawn> small = Sized(ReadoutSize.Small), large = Sized(ReadoutSize.Large);
        Expect.Equal(small.Count, large.Count);
        Expect.True(small.Zip(large).All(pair => pair.Second.Area == new Rect2I(pair.First.Area.Position * 2, pair.First.Area.Size * 2)), "each thing drawn is twice as large and twice as far");
    }

    /// <summary>
    /// In FLOATING the HUD shows the readout at the size WEAPON sets, LARGE twice SMALL and inside the screen, and with
    /// WEAPON OFF no readout but the strip's own items; in CLASSIC no readout whatever WEAPON is.
    /// </summary>
    [Check]
    public void TheHudShowsTheReadoutAsWeaponIsSetAndTheStripsItemsWhileItIsOff()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("readout", 32, 16, (_, row) => row == 12), PixelPosition.FromWhole(256, 171), Engine.Shared.Facing.Right);
        play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        GameHud hud = (play.Session.Mode as PlayingMode ?? throw new CheckFailedException("The game is not in play.")).Hud
            ?? throw new CheckFailedException("Play shows no HUD.");
        (bool Readout, Vector2 Size, bool Items) Shown(string style, ReadoutSize weapon, WeaponSelectStyle select = WeaponSelectStyle.Modern)
        {
            new PlayerChoices(play.Session.Configuration).HudStyle = style;
            new PlayerChoices(play.Session.Configuration).WeaponReadout = weapon;
            new PlayerChoices(play.Session.Configuration).WeaponSelect = select;
            play.Steps(2);
            var readout = hud.GetNode<Control>("ReadoutControl");
            if (readout.Visible)
                Expect.True(readout.Position.X >= 0 && readout.Position.Y >= 0 && readout.Position.X + readout.Size.X <= play.Session.Shown.Size.X
                    && readout.Position.Y + readout.Size.Y <= play.Session.Shown.Size.Y, $"the readout at {readout.Position} is inside the screen");
            return (readout.Visible, readout.Size, hud.GetNode<Control>($"{Amounts.Missiles}Control").Visible);
        }

        (bool Readout, Vector2 Size, bool Items) small = Shown(HudStyles.Floating, ReadoutSize.Small);
        Expect.True(small.Readout && !small.Items, "SMALL shows the readout and not the strip's items");
        Expect.Equal(new Vector2(Column().Wide, Column().Tall), small.Size);
        (bool Readout, Vector2 Size, bool Items) large = Shown(HudStyles.Floating, ReadoutSize.Large);
        Expect.True(large.Readout && !large.Items, "LARGE shows the readout and not the strip's items");
        Expect.Equal(small.Size * 2, large.Size);
        (bool Readout, Vector2 _, bool Items) off = Shown(HudStyles.Floating, ReadoutSize.Small, WeaponSelectStyle.Classic);
        Expect.True(!off.Readout && off.Items, "WEAPON SELECT CLASSIC shows the strip's items and no readout");
        (bool Readout, Vector2 _, bool Items) classic = Shown(HudStyles.Classic, ReadoutSize.Large);
        Expect.True(!classic.Readout && classic.Items, "CLASSIC shows the strip's items and no readout");
    }

    /// <summary>
    /// A pause's buttons are not covered by the readout: on a display too narrow for it to stand beside them it is gone while
    /// the room is dark, and back in play; on a wide one it stays.
    /// </summary>
    [Check]
    public void TheReadoutIsNotOverAPausesButtons()
    {
        foreach ((int width, ReadoutSize weapon, bool stays) in new[] { (256, ReadoutSize.Small, false), (398, ReadoutSize.Small, true), (398, ReadoutSize.Large, true) })
        {
            using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
            _ = new PlayerChoices(play.Session.Configuration) { TasSync = false, HudStyle = HudStyles.Floating, WeaponSelect = WeaponSelectStyle.Modern, WeaponReadout = weapon };
            play.Enter("rooms/brinstar/skree_boost.room", "ToRedTower");
            play.Session.Shown.Resize(new Vector2I(width, 224));
            play.Run(2);
            var readout = play.Hud.GetNode<Control>("ReadoutControl");
            string where = $"{width} wide, {weapon}";
            Expect.True(readout.Visible, $"{where}: it shows in play");
            play.Session.Step(new GameInput([GameAction.Pause], [GameAction.Pause]));
            play.Run(120);
            Expect.True(play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, $"{where}: the pause is on");
            Expect.Equal(stays, readout.Visible, $"{where}: under the pause");
            var pause = (PauseScreen)play.Session.Mode;
            pause.ShowRoom(shown: true);
            Expect.True(readout.Visible, $"{where}: with the room shown for a setting");
            pause.ShowRoom(shown: false);
            Expect.Equal(stays, readout.Visible, $"{where}: under the pause again");
            // Held long enough it leaves the screen.
            play.Session.Step(new GameInput([GameAction.Pause], [GameAction.Pause]));
            for (int update = 0; update < 60 && play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }; update++)
                play.Session.Step(new GameInput([GameAction.Pause], []));
            play.Run(400);
            Expect.True(play.Session.Mode is PlayingMode && readout.Visible, $"{where}: back in play");
        }
    }

    /// <summary>The energy's figures are white with no hit, another colour on the update of one, and white again within thirty updates.</summary>
    [Check]
    public void TheEnergyFiguresFlashAtAHitAlone()
    {
        ReadoutLook look = Look();
        var readout = new EnergyReadout();
        readout.Step(hit: false);
        Expect.Equal(Colors.White, readout.FiguresColour(look));
        readout.Step(hit: true);
        Expect.True(readout.FiguresColour(look) != Colors.White, "a hit flashes the figures");
        for (int update = 0; update < 30; update++)
            readout.Step(hit: false);
        Expect.Equal(Colors.White, readout.FiguresColour(look));
    }

    /// <summary>Her energy's leading nought is dimmed, as a count's is; at nought (200 of 299) both noughts are lit.</summary>
    [Check]
    public void OnlyALeadingNoughtOfTheEnergyIsDimmed()
    {
        ReadoutLook look = Look();
        var readout = new EnergyReadout();
        readout.Step(hit: false);
        Color Tens(int energy) => DrawnBy((on, _) => readout.Draw(on, look, Vector2I.Zero, energy, 2, 0, 0, null))
            // Tanks are filled squares; the first thing written is the tens figure.
            .Find(each => each.Text is not null).Colour;
        Color white = WeaponReadoutRules.Snap(Colors.White);
        Expect.True(Tens(205) != white, "205 dims its leading nought");
        Expect.Equal(white, Tens(200));
        Expect.Equal(white, Tens(250));
    }

    /// <summary>The readout steps through what Select does, in the game's own order, and draws every one of them.</summary>
    [Check]
    public void EverythingSelectStepsThroughHasALook()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("looks", 32, 16, (_, row) => row == 12), PixelPosition.FromWhole(256, 171), Engine.Shared.Facing.Right);
        ReadoutLook look = Look();
        foreach (string item in play.Samus.HandItems.Keys)
            Expect.True(look.PictureOf(item, true, _ => false).GetWidth() > 0 && look.ColourOf(item, _ => false).A == 1, $"{item} has its pictures and colour");
    }

    /// <summary>
    /// WEAPON SELECT MODERN, the default, shows the weapon readout in place of the strip's items on the FLOATING HUD;
    /// CLASSIC shows the strip's items in the top row and no readout, whatever WEAPON's size (#5308, #5324).
    /// </summary>
    [Check]
    public void WeaponSelectClassicShowsTheStripsItemsInPlaceOfTheReadout()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("selector", 32, 16, (_, row) => row == 12), PixelPosition.FromWhole(256, 171), Engine.Shared.Facing.Right);
        play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        GameHud hud = (play.Session.Mode as PlayingMode ?? throw new CheckFailedException("The game is not in play.")).Hud
            ?? throw new CheckFailedException("Play shows no HUD.");
        Expect.Equal(WeaponSelectStyle.Modern, new PlayerChoices(play.Session.Configuration).WeaponSelect);
        bool ItemsShown(bool modern)
        {
            new PlayerChoices(play.Session.Configuration).HudStyle = HudStyles.Floating;
            new PlayerChoices(play.Session.Configuration).WeaponReadout = ReadoutSize.Large;
            new PlayerChoices(play.Session.Configuration).WeaponSelect = modern ? WeaponSelectStyle.Modern : WeaponSelectStyle.Classic;
            play.Steps(2);
            return hud.GetNode<Control>($"{Amounts.Missiles}Control").Visible;
        }

        Expect.False(ItemsShown(modern: true), "with WEAPON SELECT MODERN the readout shows the items, not the strip");
        Expect.True(ItemsShown(modern: false), "with CLASSIC the strip's items show");
        Expect.False(new Game.Settings.PlayerSettings(play.Session.Configuration).ShowsReadout, "with CLASSIC no readout is shown");
    }

    /// <summary>
    /// With 250 in three reserve tanks, two squares are full and the third half full from its foot; AUTO is beside them while
    /// they refill by themselves, dimmed when they are empty and gone when they do not; with no tanks nothing is drawn there.
    /// </summary>
    [Check]
    public void TheReservesStandBesideTheEnergyFillingFromTheBottomWithAutoWhileTheyRefill()
    {
        var readout = new EnergyReadout();
        ReadoutLook look = Look();
        Color amber = new(look.Data.Reserve);
        const string auto = "AUTO";
        List<HudDrawing.Drawn> Drawn(int reserve, int tanks, bool refills) => DrawnBy((on, _) => readout.Draw(on, look, Vector2I.Zero, 99, 2, reserve, tanks, refills ? auto : null));
        ReadoutEnergyData at = look.Data.Energy;
        int x = at.ReservesX + 2, foot = at.ReservesY + 4;
        // 250 of 300: two squares full, the third half full, from its bottom, hollow above.
        List<HudDrawing.Drawn> drawn = Drawn(250, 3, refills: true);
        Expect.True(Fills(drawn, x, foot - 2, amber) && Fills(drawn, x + at.Pitch, foot - 2, amber), "two squares are full");
        Expect.True(Fills(drawn, x + 2 * at.Pitch, foot - 2, amber) && !Fills(drawn, x + 2 * at.Pitch, foot - 3, amber), "the third is half full from its foot");
        // AUTO follows the last square while they refill by themselves, dimmed while they are empty, and is gone while they do not.
        Expect.Equal(WeaponReadoutRules.Snap(amber), drawn.Find(each => each.Text?.Words == auto).Colour);
        Expect.True(Drawn(0, 3, refills: true).Find(each => each.Text?.Words == auto).Colour != WeaponReadoutRules.Snap(amber), "empty, AUTO is dimmed");
        Expect.False(Drawn(250, 3, refills: false).Exists(each => each.Text?.Words == auto), "AUTO is gone while they do not refill");
        Expect.False(Drawn(0, 0, refills: false).Exists(each => each.Area.HasPoint(new Vector2I(x, at.ReservesY))), "with no reserve tanks nothing stands there");
    }
}
