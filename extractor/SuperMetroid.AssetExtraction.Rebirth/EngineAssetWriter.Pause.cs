using System.Text.Json.Nodes;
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
    private static bool IsPausePicture(string path) => path.StartsWith("pause/", StringComparison.Ordinal);

    /// <summary>The Godot game's name for one of the things Samus carries that the old game keeps as a flag.</summary>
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
    private static string BeamName(SamusBeamFlags beam) => beam switch
    {
        SamusBeamFlags.Charge => "charge_beam",
        SamusBeamFlags.Ice => "ice_beam",
        SamusBeamFlags.Wave => "wave_beam",
        SamusBeamFlags.Spazer => "spazer",
        SamusBeamFlags.Plasma => "plasma_beam",
        _ => throw new InvalidDataException($"The Godot game has no one name for {beam}."),
    };

    /// <summary>Writes the pause screen's data file and pictures.</summary>
    private void WritePause()
    {
        const string folder = "pause";
        const SpriteSheetId sheet = SpriteSheetId.PausePictures;
        ScreenContent screens = _cartridge.Maps.Game;

        // A picture of the screen lies with the point the old game keeps for it at the screen's corner. One the
        // extraction lists as showing nothing has no picture.
        JsonObject Placed(string frame)
        {
            if (_sheets.SpriteIsBlank(sheet, frame))
                return new JsonObject { ["picture"] = "", ["x"] = 0, ["y"] = 0 };
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(sheet, frame);
            JsonObject at = At(-originX, -originY);
            at["picture"] = _sheets.WriteSprite(_tree, sheet, frame, $"{folder}/{EngineSheets.FileName(frame)}.png");
            return at;
        }

        // A picture of the screen in one of the shades the assets colour it in, placed the same way.
        JsonObject Shaded(string frame, PictureShade shade)
        {
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(sheet, frame);
            JsonObject at = At(-originX, -originY);
            at["picture"] = _sheets.WriteSprite(
                _tree, sheet, frame, $"{folder}/{EngineSheets.FileName(frame)}_{EngineSheets.FileName(shade.Effect)}_{shade.Step}.png", shade.Key);
            return at;
        }

        // The selector lies with its own point at the anchor of what it selects: a control gives the anchor, and each
        // look of the selector where its picture's corner lies from there.
        JsonObject Selector(PauseEquipmentControl control) => At(screens.PauseSelectors.Anchor(control).X, screens.PauseSelectors.Anchor(control).Y);
        PauseSelectorPresentation selectors = screens.PauseSelectors;
        var selectorSteps = selectors.Segments.Beats(PauseSelectorSegment.Cycle)
            .Select(beat => beat as SuperMetroid.Core.Animation.AnimationBeat<PauseSelectorLook, SuperMetroid.Core.Animation.NoAnimationCue>.Frame
                ?? throw new InvalidDataException("The pause screen's selector does something other than show a look, which this does not know."))
            .ToList();
        var selectorLooks = new JsonObject();
        foreach (PauseEquipmentCategory category in Enum.GetValues<PauseEquipmentCategory>())
        {
            var looks = new JsonArray();
            foreach (var step in selectorSteps)
            {
                string frame = PauseSelectorAnchors.SheetFrameName(step.Shown.FrameOf(category));
                (int _, int _, int originX, int originY) = _sheets.SpriteSize(SpriteSheetId.PauseSprites, frame);
                JsonObject look = At(-originX, -originY);
                look["picture"] = _sheets.WriteSprite(_tree, SpriteSheetId.PauseSprites, frame, $"{folder}/{EngineSheets.FileName(frame)}.png");
                looks.Add(look);
            }

            selectorLooks[Named(category)] = looks;
        }

        var backdrops = new JsonObject();
        foreach (AreaId area in AreaIds.All)
            backdrops[Named(area)] = Placed(PauseFramePictures.BackdropFrame(area));

        var buttons = new JsonObject();
        foreach (PauseButtonLabel label in Enum.GetValues<PauseButtonLabel>())
        {
            JsonObject lit = Placed(PauseFramePictures.ButtonFrame(label, PauseButtonLabelShade.Lit));
            JsonObject dim = Placed(PauseFramePictures.ButtonFrame(label, PauseButtonLabelShade.Dim));
            if (lit["x"]!.GetValue<int>() != dim["x"]!.GetValue<int>() || lit["y"]!.GetValue<int>() != dim["y"]!.GetValue<int>())
                throw new InvalidDataException($"The pause screen's {label} button lies in two places, lit and dim.");
            buttons[Named(label)] = new JsonObject
            {
                ["lit"] = lit["picture"]!.GetValue<string>(), ["dim"] = dim["picture"]!.GetValue<string>(), ["x"] = lit["x"]!.GetValue<int>(),
                ["y"] = lit["y"]!.GetValue<int>(),
            };
        }

        // The things she can switch: the beams on the left of the page, under her reserves; her suits and boots on the right.
        var controls = new JsonArray();
        foreach (PauseUpgradeControl control in PauseEquipmentControls.Upgrades)
        {
            JsonObject on = Placed(PauseEquipmentPictures.LabelFrame(control.Label, PauseEquipmentLabelState.Enabled));
            JsonObject off = Placed(PauseEquipmentPictures.LabelFrame(control.Label, PauseEquipmentLabelState.Disabled));
            bool beam = control.Category == PauseEquipmentCategory.Beams;
            controls.Add(new JsonObject
            {
                ["equipment"] = control.Upgrade switch
                {
                    BeamPauseUpgrade beamUpgrade => BeamName(beamUpgrade.Beam),
                    ItemPauseUpgrade item => EquipmentName(item.Item),
                    _ => throw new InvalidDataException($"The pause screen switches {control.Upgrade}, which this does not know."),
                },
                ["side"] = beam ? "left" : "right",
                ["beam"] = beam,
                // The column of the page it is in, which the selector moves along and between.
                ["group"] = Named(control.Category),
                ["on"] = on["picture"]!.GetValue<string>(),
                ["off"] = off["picture"]!.GetValue<string>(),
                ["x"] = on["x"]!.GetValue<int>(),
                ["y"] = on["y"]!.GetValue<int>(),
                ["selector"] = Selector(control),
            });
        }

        var digits = new JsonArray();
        for (int place = 0; place < new ShownReserveDisplay(ReserveTankMode.Auto, 0).Digits().Length; place++)
        {
            JsonObject at = Placed(PauseEquipmentPictures.ReserveDigitFrame(place, 0));
            var pictures = new JsonArray();
            for (int digit = 0; digit < GameplayHudDefinitions.Numerals; digit++)
                pictures.Add(Placed(PauseEquipmentPictures.ReserveDigitFrame(place, digit))["picture"]!.GetValue<string>());
            digits.Add(new JsonObject { ["x"] = at["x"]!.GetValue<int>(), ["y"] = at["y"]!.GetValue<int>(), ["pictures"] = pictures });
        }

        var wireframes = new JsonObject();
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
        }

        // The bar of her reserves: a little tank for each she has, full, empty or part filled, and a cap after the last.
        string Bar(PauseReserveTankVisual visual) => _sheets.WriteSprite(
            _tree, SpriteSheetId.PauseSprites, PauseReserveTankParts.SheetFrameName(PauseReserveTankDefinitions.WrittenNames.Of(visual)),
            $"pause/reserve_bar_{Named(visual)}.png");
        var barPlaces = new JsonArray();
        for (int place = 0; place < PauseReserveTankDefinitions.AnchorCount; place++)
        {
            var anchor = screens.PauseReserveTanks.Anchor(place);
            barPlaces.Add(At(anchor.X, anchor.Y));
        }

        var bar = new JsonObject
        {
            ["full"] = Bar(PauseReserveTankVisual.Full),
            ["end_cap"] = Bar(PauseReserveTankVisual.EndCap),
            // A tank by how many steps full it is, from none.
            ["fills"] = new JsonArray([.. PauseReserveTankDefinitions.FillLevels.Select(level => (JsonNode)Bar(level))]),
            ["places"] = barPlaces,
            ["energy_per_tank"] = SamusEnergyDefinitions.EnergyPerTank,
            ["energy_per_step"] = PauseReserveEnergyDefinitions.EnergyPerFillStep,
            ["flicker_below_steps"] = PauseReserveEnergyDefinitions.FlickerFillStepLimit,
            ["flicker_updates"] = PauseCadenceDefinitions.ReserveFlickerStepHidden.CountsEachWay,
        };

        // The arrow of her reserves while they refill by themselves and the selector is on that line: one picture
        // for each count of the old game's clock, round and round.
        string litArrow = PauseEquipmentPictures.ReserveArrowFrame(ShownReserveArrow.Lit);
        JsonObject arrowPulse = Shaded(litArrow, PauseReserveArrowShades.Solid);
        arrowPulse.Remove("picture");
        arrowPulse["updates_each"] = PauseCadenceDefinitions.ReserveArrowPulseFrame.CountsPerStep;
        arrowPulse["pictures"] = new JsonArray(
            [.. PauseReserveArrowPulseFrame.All.Select(pulseFrame => (JsonNode)Shaded(litArrow, PauseReserveArrowShades.Pulse(pulseFrame))["picture"]!.GetValue<string>())]);
        if (PauseReserveArrowPulseFrame.All.Count != PauseCadenceDefinitions.ReserveArrowPulseFrame.Steps)
            throw new InvalidDataException("The pause screen's reserve arrow has other than one picture for each step of its pulse.");

        // The map is a plane behind the page, moved under it; over it lie the arrows that say which ways it can be
        // moved, their colours going round as the old highlight does, and the sign of where Samus is.
        JsonObject map = MapFramingData(MapFramingDefinitions.Pause);
        map["highlight"] = MapHighlightData(screens);
        map["arrows"] = MapArrowData(screens, MapFramingDefinitions.Pause, folder);
        map["indicator"] = MapIndicatorPulse(MapSpriteScreen.Pause, folder, null);

        // The options page's pieces, cut from the frame of the first area's backdrop (the areas' differ in their names
        // alone), the equipment page's base, the first control's labels and the reserves' mode line, and named with the
        // selector of the suits (#4692).
        JsonObject equipmentBase = Placed(PauseEquipmentPictures.BaseFrame);
        JsonObject autoMode = Placed(PauseEquipmentPictures.ReserveModeFrame(ReserveTankMode.Auto));
        JsonObject optionsPage = OptionsPagePieces(
            backdrops[Named(AreaIds.All.First())]!["picture"]!.GetValue<string>(), equipmentBase["picture"]!.GetValue<string>(),
            controls[0]!["on"]!.GetValue<string>(), controls[0]!["off"]!.GetValue<string>(), autoMode["picture"]!.GetValue<string>(),
            selectorLooks[Named(PauseEquipmentCategory.Suits)]![0]!["picture"]!.GetValue<string>());
        _tree.WriteData("pause/pause.json", new JsonObject
        {
            ["backdrop"] = Colour(screens.Backdrops.Pause),
            ["backdrops"] = backdrops,
            ["frame"] = new JsonArray(Placed(PauseFramePictures.ButtonRowsFrame)),
            ["buttons"] = buttons,
            ["options_page"] = optionsPage,
            ["fade"] = new JsonObject
            {
                ["levels"] = SuperMetroid.Core.Rendering.DisplayBrightness.StepsFromBlackToFull,
                ["wait"] = PauseFadeTiming.WaitBeforeEachStep,
                // The page being left darkens a level every update: the old game restarts its fade with no wait.
                ["page_out_wait"] = 0,
            },
            ["held_repeat_delay"] = PauseCadenceDefinitions.HeldInputRepeatDelay,
            ["map"] = map,
            ["area_folder"] = "areas",
            // The areas the map page switches between (#3032): Zebes's, in the cartridge's order; not Ceres, left at the
            // start never to be come back to (#4521).
            ["switched_areas"] = new JsonArray([.. AreaIds.Zebes.Select(area => (JsonNode)Named(area))]),
            ["sounds"] = new JsonObject
            {
                ["move"] = EngineNames.Sound(SamusSound.MenuCursor),
                ["scroll"] = EngineNames.Sound(SamusSound.MapScroll),
                ["switch"] = EngineNames.Sound(SamusSound.MenuConfirm),
                // Changing how her reserves refill sounds as the selector moving does.
                ["mode"] = EngineNames.Sound(SamusSound.MenuCursor),
                ["page"] = EngineNames.Sound(SamusSound.MenuConfirm),
                ["leave"] = EngineNames.Sound(SamusSound.MenuConfirm),
                ["highlight"] = EngineNames.Sound(RoomSound.PauseBeep),
                ["pour"] = EngineNames.Sound(PauseReserveEnergyDefinitions.RefillSound),
                ["pour_every"] = PauseReserveEnergyDefinitions.RefillSoundInterval,
            },
            ["equipment"] = new JsonObject
            {
                ["base"] = equipmentBase,
                ["hyper"] = Placed(PauseEquipmentPictures.HyperBeamsFrame),
                ["hyper_side"] = "left",
                // The suit the selector goes to from the beams when it is sent right.
                ["beams_right_enters"] = EquipmentName(((ItemPauseUpgrade)PauseEquipmentControls.BeamsRightSuitEntry.Upgrade).Item),
                ["controls"] = controls,
                ["selector"] = new JsonObject
                {
                    ["first_updates"] = selectors.InitialDurationTicks,
                    ["updates"] = new JsonArray([.. selectorSteps.Select(step => (JsonNode)step.Duration)]),
                    ["looks"] = selectorLooks,
                },
                ["wireframes"] = wireframes,
                ["reserve"] = new JsonObject
                {
                    ["absent"] = Placed(PauseEquipmentPictures.ReserveAbsentFrame),
                    ["arrow_none"] = Placed(PauseEquipmentPictures.ReserveArrowFrame(ShownReserveArrow.NoReserves)),
                    ["tank"] = Placed(PauseEquipmentPictures.ReserveTankFrame),
                    ["arrow"] = Shaded(PauseEquipmentPictures.ReserveArrowFrame(ShownReserveArrow.Dim), PauseReserveArrowShades.Solid),
                    ["arrow_lit"] = Shaded(litArrow, PauseReserveArrowShades.Solid),
                    ["arrow_pulse"] = arrowPulse,
                    ["pour_per_update"] = PauseEquipmentRules.ReserveEnergyPerFrame,
                    ["bar"] = bar,
                    ["auto"] = autoMode,
                    ["manual"] = Placed(PauseEquipmentPictures.ReserveModeFrame(ReserveTankMode.Manual)),
                    ["digits"] = digits,
                    ["mode_selector"] = Selector(PauseEquipmentControls.ReserveMode),
                    ["transfer_selector"] = Selector(PauseEquipmentControls.ReserveTransfer),
                },
            },
        });
    }
}
