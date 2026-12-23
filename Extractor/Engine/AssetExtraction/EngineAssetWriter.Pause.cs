using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Hud.Artwork;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The pause screen: its backdrop and buttons, where its map shows, and the equipment page with everything Samus can switch.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Whether <paramref name="path"/> is a picture of the pause screen, which its options field and page are cut from.</summary>
    /// <param name="path">A path in the tree, of any picture.</param>
    private static bool IsPausePicture(string path) => path.StartsWith("pause/", StringComparison.Ordinal);

    /// <summary>The Godot game's name for one of the things Samus carries that the old game keeps as a flag.</summary>
    /// <param name="item">One flag alone; several at once have no one name and throw.</param>
    private static string EquipmentName(SamusEquipmentFlags item) => item switch
    {
        SamusEquipmentFlags.VariaSuit => "varia_suit",
        SamusEquipmentFlags.SpringBall => "spring_ball",
        SamusEquipmentFlags.MorphBall => "morph_ball",
        SamusEquipmentFlags.ScrewAttack => "screw_attack",
        SamusEquipmentFlags.GravitySuit => "gravity_suit",
        SamusEquipmentFlags.HiJumpBoots => "hi_jump_boots",
        SamusEquipmentFlags.SpaceJump => "space_jump",
        SamusEquipmentFlags.Bombs => "bombs",
        SamusEquipmentFlags.SpeedBooster => "speed_booster",
        SamusEquipmentFlags.GrappleBeam => "grapple_beam",
        SamusEquipmentFlags.XrayScope => "xray_scope",
        _ => throw new InvalidDataException($"The Godot game has no one name for {item}."),
    };

    /// <summary>The Godot game's name for one of Samus's beams.</summary>
    /// <param name="beam">One beam alone; several at once have no one name and throw.</param>
    private static string BeamName(SamusBeamFlags beam) => beam switch
    {
        SamusBeamFlags.Charge => "charge_beam",
        SamusBeamFlags.Ice => "ice_beam",
        SamusBeamFlags.Wave => "wave_beam",
        SamusBeamFlags.Spazer => "spazer",
        SamusBeamFlags.Plasma => "plasma_beam",
        _ => throw new InvalidDataException($"The Godot game has no one name for {beam}."),
    };

    /// <summary>The Godot game's name for what one of the equipment page's controls switches.</summary>
    /// <param name="control">The control, which switches one beam or one piece of equipment.</param>
    private static string UpgradeName(PauseUpgradeControl control) => control.Upgrade switch
    {
        BeamPauseUpgrade beamUpgrade => BeamName(beamUpgrade.Beam),
        ItemPauseUpgrade item => EquipmentName(item.Item),
        _ => throw new InvalidDataException($"The pause screen switches {control.Upgrade}, which this does not know."),
    };

    /// <summary>Writes the pause screen's data file and pictures.</summary>
    private void WritePause()
    {
        const string folder = "pause";
        const SpriteSheetId sheet = SpriteSheetId.PausePictures;
        ScreenContent screens = _cartridge.Maps.Game;

        // A picture of the screen lies with the point the old game keeps for it at the screen's corner. One the
        // extraction lists as showing nothing has no picture.
        PlacedPictureData Placed(string frame) => PlacedAs(frame, EngineSheets.FileName(frame));

        // The same, its picture under a name of its own: one name for all the frames that draw the same, and nothing more (#5558).
        PlacedPictureData PlacedAs(string frame, string name)
        {
            if (_sheets.SpriteIsBlank(sheet, frame))
                return new PlacedPictureData { Picture = "", X = 0, Y = 0 };
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(sheet, frame);
            return new PlacedPictureData { X = -originX, Y = -originY, Picture = SharedSprite(sheet, frame, $"{folder}/{name}.png") };
        }

        // A picture of the screen in one of the shades the assets colour it in, placed the same way.
        PlacedPictureData Shaded(string frame, string name, PictureShade shade)
        {
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(sheet, frame);
            return new PlacedPictureData { X = -originX, Y = -originY, Picture = SharedSprite(sheet, frame, $"{folder}/{name}.png", shade.Key) };
        }

        // The selector lies with its own point at the anchor of what it selects: a control gives the anchor, and each
        // look of the selector where its picture's corner lies from there.
        PlaceData Selector(PauseEquipmentControl control) => Place(screens.PauseSelectors.Anchor(control).X, screens.PauseSelectors.Anchor(control).Y);
        PauseSelectorPresentation selectors = screens.PauseSelectors;
        var selectorSteps = selectors.Segments.Beats(PauseSelectorSegment.Cycle)
            .Select(beat => beat as SuperMetroid.Core.Animation.AnimationBeat<PauseSelectorLook, SuperMetroid.Core.Animation.NoAnimationCue>.Frame
                ?? throw new InvalidDataException("The pause screen's selector does something other than show a look, which this does not know."))
            .ToList();
        var selectorLooks = new Dictionary<string, List<PlacedPictureData>>(StringComparer.Ordinal);
        foreach (PauseEquipmentCategory category in Enum.GetValues<PauseEquipmentCategory>())
        {
            var looks = new List<PlacedPictureData>();
            foreach (var step in selectorSteps)
            {
                string frame = PauseSelectorAnchors.SheetFrameName(step.Shown.FrameOf(category));
                (int _, int _, int originX, int originY) = _sheets.SpriteSize(SpriteSheetId.PauseSprites, frame);
                var look = new PlacedPictureData { X = -originX, Y = -originY };
                look.Picture = _sheets.WriteSprite(_tree, SpriteSheetId.PauseSprites, frame, $"{folder}/{EngineSheets.FileName(frame)}.png");
                looks.Add(look);
            }

            selectorLooks[Named(category)] = looks;
        }

        // A picture with words on it is written without them, its words placed from its corner (#4829).
        PlacedPictureData Worded(string frame, params WordArt[] words) => WordedAs(frame, EngineSheets.FileName(frame), words);

        // The same under a name of its own: one name for all that differ in their words alone (#5558).
        PlacedPictureData WordedAs(string frame, string name, params WordArt[] words) => Lettered(frame, name, words, []);

        // The same, with letters told from the picture by where they stand after its words (#5395).
        PlacedPictureData Lettered(string frame, string name, WordArt[] words, PlacedLetters[] letters)
        {
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(sheet, frame);
            (string picture, List<PlacedWordsData> placed) = CutWords(sheet, frame, $"{folder}/{name}.png", words, letters);
            return new PlacedPictureData { Picture = picture, X = -originX, Y = -originY, Words = placed };
        }

        var backdrops = new Dictionary<string, PlacedPictureData>(StringComparer.Ordinal);
        foreach (AreaId area in AreaIds.All)
            backdrops[Named(area)] = WordedAs(PauseFramePictures.BackdropFrame(area), "pause_backdrop", AreaNameOf(area));

        var buttons = new Dictionary<string, PauseButtonData>(StringComparer.Ordinal);
        foreach (PauseButtonLabel label in Enum.GetValues<PauseButtonLabel>())
        {
            // EXIT's narrower button has letters of its own, shorter than MAP's and SAMUS's: a hand of its own (#4834).
            string family = label == PauseButtonLabel.Exit ? "pause_button_exit" : "pause_button";
            // MAP's and SAMUS's are one button, that of a page, under their words.
            string button = label == PauseButtonLabel.Exit ? "pause_button_exit" : "pause_button_page";
            PlacedPictureData lit = WordedAs(
                PauseFramePictures.ButtonFrame(label, PauseButtonLabelShade.Lit), button + "_lit", WholeWord(sheet, PauseFramePictures.ButtonFrame(label, PauseButtonLabelShade.Lit), ButtonWords[label], LetterInk.Darkest, "pause_" + Named(label), family));
            PlacedPictureData dim = PlacedAs(PauseFramePictures.ButtonFrame(label, PauseButtonLabelShade.Dim), button + "_dim");
            if (lit.X != dim.X || lit.Y != dim.Y)
                throw new InvalidDataException($"The pause screen's {label} button lies in two places, lit and dim.");
            buttons[Named(label)] = new PauseButtonData
            {
                Lit = lit.Picture, LitWords = lit.Words, Dim = dim.Picture, X = lit.X,
                Y = lit.Y,
            };
        }

        // The things she can switch: the beams on the left of the page, under her reserves; her suits and boots on the right.
        var controls = new Dictionary<string, EquipmentControlData>(StringComparer.Ordinal);
        foreach (PauseUpgradeControl control in PauseEquipmentControls.Upgrades)
        {
            bool beam = control.Category == PauseEquipmentCategory.Beams;
            // The beams' labels are one under their words, and those of the rest another, longer.
            string label = beam ? "pause_equipment_label_beam" : "pause_equipment_label_item";
            PlacedPictureData on = WordedAs(PauseEquipmentPictures.LabelFrame(control.Label, PauseEquipmentLabelState.Enabled), label + "_enabled", LabelWord(control.Label, 0));
            PlacedPictureData off = WordedAs(PauseEquipmentPictures.LabelFrame(control.Label, PauseEquipmentLabelState.Disabled), label + "_disabled", LabelWord(control.Label, 0));
            controls.Add(UpgradeName(control), new EquipmentControlData
            {
                Side = beam ? "left" : "right",
                Beam = beam,
                // The column of the page it is in, which the selector moves along and between.
                Group = Named(control.Category),
                On = on.Picture,
                OnWords = on.Words,
                Off = off.Picture,
                OffWords = off.Words,
                X = on.X,
                Y = on.Y,
                Selector = Selector(control),
            });
            if (controls.Count == 1)
                _optionsPageLetterings.Add(on.Words[0].Lettering);
        }

        // The figures of the reserves are a cell each: a lettering of the ten (#4829).
        var figurePlaces = new List<PlaceData>();
        for (int place = 0; place < new ShownReserveDisplay(ReserveTankMode.Auto, 0).Digits().Length; place++)
        {
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(sheet, PauseEquipmentPictures.ReserveDigitFrame(place, 0));
            figurePlaces.Add(Place(-originX, -originY));
        }

        string figures = CellLettering(sheet, [.. Enumerable.Range(0, GameplayHudDefinitions.Numerals).Select(digit => PauseEquipmentPictures.ReserveDigitFrame(0, digit))],
            "0123456789", $"{folder}/reserve_figures");

        var wireframes = new Dictionary<string, PlacedPictureData>(StringComparer.Ordinal);
        foreach (PauseWireframe wireframe in PauseWireframe.All)
        {
            string name = (wireframe.Suit, wireframe.Boots) switch
            {
                (PauseWireframeSuit.PowerSuit, PauseWireframeBoots.RegularBoots) => "plain",
                (PauseWireframeSuit.PowerSuit, PauseWireframeBoots.HiJumpBoots) => "hi_jump",
                (PauseWireframeSuit.VariaSuit, PauseWireframeBoots.RegularBoots) => "varia",
                (PauseWireframeSuit.VariaSuit, PauseWireframeBoots.HiJumpBoots) => "varia_hi_jump",
                _ => throw new InvalidDataException($"The pause screen draws her as {wireframe}, which this does not know."),
            };
            wireframes[name] = Placed(PauseEquipmentPictures.WireframeFrame(wireframe));
            WriteSamusInColour(wireframes[name].Picture, folder);
        }

        // The bar of her reserves: a little tank for each she has, full, empty or part filled, and a cap after the last.
        // The cartridge draws a tank its last step full as it draws a full one: that is the one picture of a full tank (#5562).
        string Bar(PauseReserveTankVisual visual) => SharedSprite(
            SpriteSheetId.PauseSprites, PauseReserveTankParts.SheetFrameName(PauseReserveTankDefinitions.WrittenNames.Of(visual)),
            $"pause/reserve_bar_{Named(visual == PauseReserveTankVisual.Fill7 ? PauseReserveTankVisual.Full : visual)}.png");
        var barPlaces = new List<PlaceData>();
        for (int place = 0; place < PauseReserveTankDefinitions.AnchorCount; place++)
        {
            var anchor = screens.PauseReserveTanks.Anchor(place);
            barPlaces.Add(Place(anchor.X, anchor.Y));
        }

        var bar = new ReserveBarData
        {
            Full = Bar(PauseReserveTankVisual.Full),
            EndCap = Bar(PauseReserveTankVisual.EndCap),
            // A tank by how many steps full it is, from none.
            Fills = [.. PauseReserveTankDefinitions.FillLevels.Select(level => Bar(level))],
            Places = barPlaces,
            EnergyPerTank = SamusEnergyDefinitions.EnergyPerTank,
            EnergyPerStep = PauseReserveEnergyDefinitions.EnergyPerFillStep,
            FlickerBelowSteps = PauseReserveEnergyDefinitions.FlickerFillStepLimit,
            FlickerUpdates = PauseCadenceDefinitions.ReserveFlickerStepHidden.CountsEachWay,
        };

        // The arrow of her reserves while they refill by themselves and the selector is on that line: one picture
        // for each count of the old game's clock, round and round, its colours running up and back down through the same.
        string litArrow = PauseEquipmentPictures.ReserveArrowFrame(ShownReserveArrow.Lit);
        string PulsePicture(PauseReserveArrowPulseFrame pulseFrame)
        {
            PictureShade shade = PauseReserveArrowShades.Pulse(pulseFrame);
            int step = Math.Min(pulseFrame.Frame, PauseReserveArrowPulseFrame.All.Count - 1 - pulseFrame.Frame);
            return Shaded(litArrow, $"{EngineSheets.FileName(litArrow)}_{EngineSheets.FileName(shade.Effect)}_{step}", shade).Picture;
        }

        const string dimArrow = "pause_equipment_reserve_arrow_dim";
        PictureShade solid = PauseReserveArrowShades.Solid;
        PlacedPictureData solidArrow = Shaded(litArrow, $"{EngineSheets.FileName(litArrow)}_{EngineSheets.FileName(solid.Effect)}_{solid.Step}", solid);
        var arrowPulse = new ReserveArrowPulseData
        {
            X = solidArrow.X,
            Y = solidArrow.Y,
            UpdatesEach = PauseCadenceDefinitions.ReserveArrowPulseFrame.CountsPerStep,
            Pictures = [.. PauseReserveArrowPulseFrame.All.Select(PulsePicture)],
        };
        if (PauseReserveArrowPulseFrame.All.Count != PauseCadenceDefinitions.ReserveArrowPulseFrame.Steps)
            throw new InvalidDataException("The pause screen's reserve arrow has other than one picture for each step of its pulse.");

        // The map is a plane behind the page, moved under it; over it lie the arrows that say which ways it can be
        // moved, their colours going round as the old highlight does, and the sign of where Samus is.
        PauseMapData map = ScrollingMap<PauseMapData>(MapFramingDefinitions.Pause);
        map.Highlight = MapHighlight(screens);
        map.Arrows = MapArrows(screens, MapFramingDefinitions.Pause);
        map.Indicator = MapIndicatorPulse(MapSpriteScreen.Pause, null);

        // The options page's pieces, cut from the frame of the first area's backdrop (the areas' differ in their names
        // alone), the equipment page's base, the first control's labels and the reserves' mode line, and named with the
        // selector of the suits (#4692).
        PauseUpgradeControl firstControl = PauseEquipmentControls.Upgrades.First();
        OptionsPageData optionsPage = OptionsPagePieces(
            PauseFramePictures.BackdropFrame(AreaIds.All.First()), PauseEquipmentPictures.BaseFrame,
            PauseEquipmentPictures.LabelFrame(firstControl.Label, PauseEquipmentLabelState.Enabled),
            PauseEquipmentPictures.LabelFrame(firstControl.Label, PauseEquipmentLabelState.Disabled),
            PauseEquipmentPictures.ReserveModeFrame(ReserveTankMode.Auto), selectorLooks[Named(PauseEquipmentCategory.Suits)][0].Picture);
        PlacedPictureData equipmentBase = Lettered(PauseEquipmentPictures.BaseFrame, EngineSheets.FileName(PauseEquipmentPictures.BaseFrame), [.. BaseHeadings], [EquipmentTitle()]);
        _optionsPageLetterings.Add(equipmentBase.Words[0].Lettering);
        WriteFiguresLettering();
        PlacedPictureData buttonRows = Lettered(PauseFramePictures.ButtonRowsFrame, EngineSheets.FileName(PauseFramePictures.ButtonRowsFrame), [], ButtonRowLetters());
        WritePauseLetterings();
        // The lines of her reserves, how they refill and RESERVE TANK, are one line under their words.
        const string reserveLine = "pause_equipment_reserve_line";
        PlacedPictureData autoMode = WordedAs(PauseEquipmentPictures.ReserveModeFrame(ReserveTankMode.Auto), reserveLine, ModeWord("MODE [ AUTO ]"));
        // The options page's button, the game's own (game/pause), writes this on its plate (#4746, #4829).
        Words("pause_config", "CONFIG");
        _tree.WriteData("pause/pause.json", new PauseData
        {
            Backdrop = Colour(screens.Backdrops.Pause),
            Backdrops = backdrops,
            Frame = [buttonRows],
            Buttons = buttons,
            OptionsPage = optionsPage,
            Fade = new PauseFadeData
            {
                Levels = SuperMetroid.Core.Rendering.DisplayBrightness.StepsFromBlackToFull,
                Wait = PauseFadeTiming.WaitBeforeEachStep,
                // The page being left darkens a level every update: the old game restarts its fade with no wait.
                PageOutWait = 0,
            },
            HeldRepeatDelay = PauseCadenceDefinitions.HeldInputRepeatDelay,
            Map = map,
            AreaFolder = "areas",
            // The areas the map page switches between (#3032): Zebes's, in the cartridge's order; not Ceres, left at the
            // start never to be come back to (#4521).
            SwitchedAreas = [.. AreaIds.Zebes.Select(area => Named(area))],
            Sounds = new PauseSoundsData
            {
                Move = EngineNames.Sound(SamusSound.MenuCursor),
                Scroll = EngineNames.Sound(SamusSound.MapScroll),
                Switch = EngineNames.Sound(SamusSound.MenuConfirm),
                // Changing how her reserves refill sounds as the selector moving does.
                Mode = EngineNames.Sound(SamusSound.MenuCursor),
                Page = EngineNames.Sound(SamusSound.MenuConfirm),
                Leave = EngineNames.Sound(SamusSound.MenuConfirm),
                Highlight = EngineNames.Sound(RoomSound.PauseBeep),
                Pour = EngineNames.Sound(PauseReserveEnergyDefinitions.RefillSound),
                PourEvery = PauseReserveEnergyDefinitions.RefillSoundInterval,
            },
            Equipment = new PauseEquipmentData
            {
                Base = equipmentBase,
                Hyper = Worded(PauseEquipmentPictures.HyperBeamsFrame, LabelWord(PauseEquipmentLabelId.Hyper, 2)),
                HyperSide = "left",
                // The suit the selector goes to from the beams when it is sent right.
                BeamsRightEnters = EquipmentName(((ItemPauseUpgrade)PauseEquipmentControls.BeamsRightSuitEntry.Upgrade).Item),
                Apart = [.. PauseEquipmentControls.Apart.Select(group => group.Select(UpgradeName).ToList())],
                Controls = controls,
                Selector = new EquipmentSelectorData
                {
                    FirstUpdates = selectors.InitialDurationTicks,
                    Updates = [.. selectorSteps.Select(step => step.Duration)],
                    Looks = selectorLooks,
                },
                Wireframes = wireframes,
                Reserve = new ReserveData
                {
                    Absent = Placed(PauseEquipmentPictures.ReserveAbsentFrame),
                    // With no reserves, the arrow is as dim as with some and the selector elsewhere.
                    ArrowNone = PlacedAs(PauseEquipmentPictures.ReserveArrowFrame(ShownReserveArrow.NoReserves), dimArrow),
                    Tank = WordedAs(PauseEquipmentPictures.ReserveTankFrame, reserveLine,
                        WholeWord(sheet, PauseEquipmentPictures.ReserveTankFrame, "RESERVE TANK", LetterInk.AllButDarkest, "pause_reserve_tank", "pause_reserve_tank")),
                    Arrow = Shaded(PauseEquipmentPictures.ReserveArrowFrame(ShownReserveArrow.Dim), dimArrow, solid),
                    ArrowLit = solidArrow,
                    ArrowPulse = arrowPulse,
                    PourPerUpdate = PauseEquipmentRules.ReserveEnergyPerFrame,
                    Bar = bar,
                    Auto = autoMode,
                    Manual = WordedAs(PauseEquipmentPictures.ReserveModeFrame(ReserveTankMode.Manual), reserveLine, ModeWord("MODE [MANUAL]")),
                    Figures = figures,
                    FigurePlaces = figurePlaces,
                    ModeSelector = Selector(PauseEquipmentControls.ReserveMode),
                    TransferSelector = Selector(PauseEquipmentControls.ReserveTransfer),
                },
            },
        }.Serialize());
    }
}
