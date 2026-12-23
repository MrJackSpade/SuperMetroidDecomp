using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Ending;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Ending;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Frontend.Intro.Artwork;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The ending: the climb out through the clouds, the planet blowing apart, the flight away with the mission's result,
/// the credits, and Samus's reward and sign-off.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The shade a sprite of the ending is drawn in: its own colours, as the stage of the ending it appears in has loaded them.</summary>
    /// <param name="colouring">The colours of the sprite's own.</param>
    /// <param name="stage">The stage whose loaded colours they lie over.</param>
    private static PictureShade EndingShade(EndingSpriteColouring colouring, EndingColourLoad stage) =>
        EndingShades.Under(EndingShades.Drawn(colouring), EndingShades.Loaded(stage));

    /// <summary>Writes the ending's data file and everything it names.</summary>
    private void WriteEnding()
    {
        const string folder = EndingFolder;
        var timelines = new Dictionary<string, TimelineData>(StringComparer.Ordinal);

        // A sprite of the ending's scenes: the clouds, the planet and what lies over it, the result's figures, Samus waiting.
        void Scene(string name, EndingSceneAnimation animation, SpriteSheetId sheet, CinematicSpriteFamily family, PictureShade shade) =>
            timelines[name] = SceneTimelines(name, sheet, family, shade, animation)[0];

        // Sprites of the ending's scenes that show the same pictures, which go in the folder named.
        TimelineData[] SceneTimelines(string pictures, SpriteSheetId sheet, CinematicSpriteFamily family, PictureShade shade, params EndingSceneAnimation[] animations) =>
            SpriteTimelines(
                EndingSceneAnimations.Pictures.Segments, [.. animations.Select(animation => EndingSceneAnimations.Pictures.StartingWith(animation))], sheet,
                _ => family, $"{folder}/{pictures}", shade,
                static (EndingSceneCue cue) => cue switch
                {
                    EndingSceneCue.SpawnExplosionSilhouette => "silhouette",
                    EndingSceneCue.StartZebesExplosion => "burst",
                    EndingSceneCue.ExplosionFinale => "finale",
                    EndingSceneCue.EndZebesExplosion => "end",
                    // The Godot ending fades the planet's colours in from the start of its scene, and sets the
                    // stars waiting as the blast ends.
                    EndingSceneCue.FadeExplosionColours or EndingSceneCue.WaitForFlyaway => null,
                    _ => throw new InvalidDataException($"A sprite of the ending raises {cue}, which this does not know."),
                });

        void Explosion(string name, EndingSpriteDefinition sprite) => Scene(
            name, sprite.Animation, EndingSpriteSheets.Explosion, CinematicSpriteFamily.EndingExplosion, EndingShade(sprite.Colouring, EndingColourLoad.Explosion));
        void Cloud(string name, EndingSpriteDefinition sprite) => Scene(
            name, sprite.Animation, EndingSpriteSheets.Clouds, CinematicSpriteFamily.EndingCloud, EndingShade(sprite.Colouring, EndingColourLoad.Escape));

        // The clouds come in pairs of one drawing (#5564): the left side's is the right's mirrored about the sprite's place, and
        // those below are those above turned half round it, which the Godot ending turns them to. One of each is written.
        Cloud("side_cloud", EndingActorDefinitions.SideCloudRightLeading);
        Cloud("cloud_pattern", EndingActorDefinitions.TopCloudPattern);
        Cloud("cloud_edge", EndingActorDefinitions.TopCloudEdge);
        Explosion("exploding_planet", EndingActorDefinitions.ExplodingZebes);
        Explosion("explosion_lava", EndingActorDefinitions.ExplosionLava);
        Explosion("explosion_glow", EndingActorDefinitions.ExplosionGlow);
        Explosion("explosion_silhouette", EndingActorDefinitions.ExplosionSilhouette);
        // The stars behind the planet, and those right of the blast, whose timeline tells the ending how far the blast has
        // come, show one picture (#5567).
        EndingSpriteDefinition stillStars = EndingActorDefinitions.ExplosionStars;
        TimelineData[] starfields = SceneTimelines(
            "stars", EndingSpriteSheets.Explosion, CinematicSpriteFamily.EndingExplosion, EndingShade(stillStars.Colouring, EndingColourLoad.Explosion),
            stillStars.Animation, EndingActorDefinitions.ExplosionStarsRight.Animation);
        (timelines["stars"], timelines["explosion_stars"]) = (starfields[0], starfields[1]);
        // The afterglow is pictured in its sheet's own colours, each of its colours apart, which the colours it is loaded
        // with and the pulsing the old game plays over it from the planet escape's setup show (#4304).
        timelines["explosion_afterglow"] = SpriteTimeline(
            EndingSceneAnimations.Pictures.Segments, EndingSceneAnimations.Pictures.StartingWith(EndingActorDefinitions.ExplosionAfterglow.Animation),
            EndingSpriteSheets.Explosion, CinematicSpriteFamily.EndingExplosion, $"{folder}/explosion_afterglow", null,
            static (EndingSceneCue cue) => throw new InvalidDataException($"The afterglow raises {cue}, which the Godot ending does not know."));
        var afterglowPlaces = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (string picture in timelines["explosion_afterglow"]!.Steps.Select(step => step.Picture).Where(picture => picture.Length > 0))
            afterglowPlaces[picture] = [EngineSheets.SheetOf(EndingSpriteSheets.Explosion)];
        string afterglowDrawn = EndingShades.Drawn(EndingActorDefinitions.ExplosionAfterglow.Colouring).Effect;
        if (EndingActorDefinitions.ExplosionStarsLeft.Animation != EndingSceneAnimation.ExplosionLeftStars
            || EndingSceneAnimations.Pictures.Segments.Beats(EndingSceneAnimation.ExplosionLeftStars) is not [AnimationBeat<CinematicSpritePose, EndingSceneCue>.HeldFrame left]
            || EndingSceneAnimations.Pictures.Segments.Beats(EndingSceneAnimation.ExplosionStars) is not [AnimationBeat<CinematicSpritePose, EndingSceneCue>.HeldFrame still]
            || left.Shown != still.Shown)
            throw new InvalidDataException("The stars left of the blast are not the still stars behind the planet, which the Godot ending shows them as.");

        Scene(
            "animal_escape", EndingAnimalEscapeDefinitions.Animation, EndingSpriteSheets.Explosion, CinematicSpriteFamily.EndingAnimalEscape,
            EndingShade(EndingAnimalEscapeDefinitions.Colouring, EndingColourLoad.Explosion));
        // The clear time's figures are words (#4829): a lettering of the pictures the old game puts up for each figure and
        // the colon, laid a cell apart from where it puts the first, two cells before the colon.
        PictureShade figures = EndingShade(EndingActorDefinitions.ClearTimeDigitColouring, EndingColourLoad.Explosion);
        string FigureFrame(EndingSceneAnimation animation) =>
            EndingSceneAnimations.Pictures.Segments.Beats(animation) is [AnimationBeat<CinematicSpritePose, EndingSceneCue>.HeldFrame held]
                ? CinematicSpriteFrames.FrameName(CinematicSpriteFamily.EndingCompletionText, held.Shown)
                : throw new InvalidDataException($"The clear time's figure {animation} is not one picture held.");
        string[] figureFrames =
        [
            .. Enumerable.Range(0, 10).Select(digit => FigureFrame(Enum.Parse<EndingSceneAnimation>($"{nameof(EndingSceneAnimation.ClearTimeDigit0)[..^1]}{digit}"))),
            FigureFrame(EndingActorDefinitions.ClearTimeColon.Animation),
        ];
        (int _, int _, int figureOriginX, int figureOriginY) = _sheets.SpriteSize(EndingSpriteSheets.Explosion, figureFrames[0]);
        if (figureFrames.Any(frame => _sheets.SpriteSize(EndingSpriteSheets.Explosion, frame) is var (_, _, x, y) && (x, y) != (figureOriginX, figureOriginY)))
            throw new InvalidDataException("The clear time's figures are not all placed alike from their points.");
        var clearTimeFigures = new ClearTimeFiguresData
        {
            Font = CellLettering(EndingSpriteSheets.Explosion, figureFrames, "0123456789:", $"{folder}/clear_time_figures", null, figures.Key),
            X = EndingActorDefinitions.ClearTimeColon.Position.X - 2 * Cell - figureOriginX,
            Y = EndingActorDefinitions.ClearTimeColon.Position.Y - figureOriginY,
            Words = Words("ending_time_to_the_minute", "{play_hours}:{play_minutes}"),
            AccurateWords = Words("ending_time_to_the_second", "{play_hours}:{play_minutes}:{play_seconds}"),
        };

        // Samus as the clear time has earned her being seen: waiting, making her gesture, and leaping.
        SpriteSheetId suitless = EndingSpriteSheets.Reward(EndingReward.Suitless), suited = EndingSpriteSheets.Reward(EndingReward.Armored);
        if (EndingSpriteSheets.Reward(EndingReward.Helmetless) != suited)
            throw new InvalidDataException("Samus in her suit is on two sheets, where the Godot ending's data is written from one.");
        void Idle(string name, EndingSpriteDefinition sprite, SpriteSheetId sheet) => Scene(
            name, sprite.Animation, sheet, CinematicSpriteFamily.EndingReward, EndingShade(sprite.Colouring, EndingColourLoad.PostCredits));
        // Out of her suit she waits in two parts, and with her helmet off in two others: she is faded in there part by part,
        // each showing through the one before it (#5566). In all her armour she is not, and is one picture.
        Idle("suitless_idle", EndingActorDefinitions.SuitlessRewardBody, suitless);
        Idle("suitless_legs_idle", EndingActorDefinitions.SuitlessRewardLegs, suitless);
        timelines["armoured_idle"] = ArmouredWaiting(suited);

        static string? GestureCue(EndingRewardGestureCue cue) =>
            cue == EndingRewardGestureCue.StartJump ? "jump" : throw new InvalidDataException($"Samus's gesture raises {cue}, which this does not know.");
        void Gesture(string name, EndingRewardActor actor, SpriteSheetId sheet)
        {
            EndingRewardActorDefinition gesture = EndingRewardActors.Get(actor);
            timelines[name] = SpriteTimeline(
                EndingRewardAnimations.Gesture.Segments, EndingRewardAnimations.Gesture.StartingWith(gesture.Animation), sheet, CinematicSpriteFamily.EndingReward,
                $"{folder}/{name}", EndingShade(gesture.Start.Colouring, EndingColourLoad.PostCredits), GestureCue);
        }

        // Letting her hair down she is whole in each picture, her legs beneath her upper half until she stands with it down, a
        // picture that has them itself. In her armour she is whole but for her arm, her helmet over her body. With her helmet
        // off her head smiles while her body stands: the two are parts, as her arm is.
        timelines["hair_release"] = WholeGesture(
            "hair_release", suitless, EndingRewardActor.SuitlessUpper, EndingRewardActor.SuitlessLower, stillInFront: false, GestureCue,
            static pose => pose == CinematicSpritePose.SuitlessIdleUpper ? "suitless_resting" : EngineSheets.FileName(RewardFrame(pose)));
        timelines["armoured_gesture"] = WholeGesture(
            "armoured_gesture", suited, EndingRewardActor.SuitedBody, EndingRewardActor.HelmetedHead, stillInFront: true, GestureCue,
            static pose => pose switch
            {
                CinematicSpritePose.SuitedIdleBody => "armoured_resting",
                CinematicSpritePose.SuitedHeadlessBody => "armoured_gesturing",
                _ => throw new InvalidDataException($"Samus's body in her armour is shown as {pose} in her gesture, which this does not know."),
            });
        Gesture("gesture_body", EndingRewardActor.SuitedBody, suited);
        Gesture("gesture_arm", EndingRewardActor.SuitedArm, suited);
        Gesture("gesture_head", EndingRewardActor.HelmetlessHead, suited);
        timelines["suited_idle"] = WaitingAsGesture(EndingActorDefinitions.ArmoredRewardBody, "gesture_body", EndingRewardActor.SuitedBody, timelines["gesture_body"]);
        timelines["head_idle"] = WaitingAsGesture(EndingActorDefinitions.HelmetlessRewardHead, "gesture_head", EndingRewardActor.HelmetlessHead, timelines["gesture_head"]);

        static string? JumpCue(EndingRewardJumpCue cue) => cue switch
        {
            EndingRewardJumpCue.PrepareHead => "ready_head",
            EndingRewardJumpCue.LaunchHead => "launch_head",
            EndingRewardJumpCue.Launch => "launch",
            EndingRewardJumpCue.StartBodyFlight => "fly",
            EndingRewardJumpCue.StartHeadFlight => "head_fly",
            EndingRewardJumpCue.Shoot => "shoot",
            _ => throw new InvalidDataException($"Samus's leap raises {cue}, which this does not know."),
        };
        void Jump(string name, EndingRewardActor actor, SpriteSheetId sheet)
        {
            EndingRewardActorDefinition leap = EndingRewardActors.Get(actor);
            timelines[name] = SpriteTimeline(
                EndingRewardAnimations.Jump.Segments, EndingRewardAnimations.Jump.StartingWith(leap.Animation), sheet, CinematicSpriteFamily.EndingReward,
                $"{folder}/{name}", EndingShade(leap.Start.Colouring, EndingColourLoad.PostCredits), JumpCue);
        }

        Jump("suitless_jump", EndingRewardActor.JumpSuitlessBody, suitless);
        Jump("suited_jump", EndingRewardActor.JumpSuitedBody, suited);
        Jump("helmet_jump", EndingRewardActor.JumpHelmetedHead, suited);
        Jump("head_jump", EndingRewardActor.JumpHelmetlessHead, suited);

        // She falls and lands in one set of colours and fires in another, which she takes as she fires.
        PictureShade falling = EndingShade(EndingRewardJump.FallingColouring, EndingColourLoad.PostCredits);
        PictureShade shooting = EndingShade(EndingRewardJump.ShootingColouring, EndingColourLoad.PostCredits);
        timelines["falling"] = SpriteTimeline(
            EndingRewardAnimations.Jump.Segments, EndingRewardAnimations.Jump.StartingWith(EndingRewardAnimation.Falling), EndingSpriteSheets.FallingSamusAndLogo,
            CinematicSpriteFamily.EndingReward, folder + "/falling", falling, JumpCue);
        TimelineData landing = SpriteTimeline(
            EndingRewardAnimations.Jump.Segments, EndingRewardAnimations.Jump.StartingWith(EndingRewardAnimation.Landing), EndingSpriteSheets.FallingSamusAndLogo,
            CinematicSpriteFamily.EndingReward, folder + "/landing", falling, JumpCue);
        TimelineData landingFiring = SpriteTimeline(
            EndingRewardAnimations.Jump.Segments, EndingRewardAnimations.Jump.StartingWith(EndingRewardAnimation.Landing), EndingSpriteSheets.FallingSamusAndLogo,
            CinematicSpriteFamily.EndingReward, folder + "/landing_firing", shooting, JumpCue);
        bool fired = false;
        List<TimelineStepData> landingSteps = landing.Steps, firingSteps = landingFiring.Steps;
        for (int step = 0; step < landingSteps.Count; step++)
        {
            fired |= landingSteps[step].Cues is { } cues && cues.Contains("shoot");
            if (fired)
                landingSteps[step].Picture = firingSteps[step].Picture;
        }

        if (!fired)
            throw new InvalidDataException("Samus lands without firing, which the Godot ending waits for.");
        timelines["landing"] = landing;

        // Her emblem, its pieces pictured in their sheet's own colours, each of its colours apart, which the colours they
        // are loaded with and the crossfade to the finished emblem show (#4312). The lower S and the lower circle are the upper
        // ones turned half round about their places, pixel for pixel and region for region, which the Godot ending turns them
        // to (#5569): the lower ones' timelines are their own, and name the upper ones' pictures.
        PictureShade emblem = EndingShade(EndingLogoDefinitions.Colouring, EndingColourLoad.LogoInitial);
        var logoPiecePlaces = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        static CinematicSpritePose UpperHalf(CinematicSpritePose pose) => pose switch
        {
            CinematicSpritePose.LogoSLower => CinematicSpritePose.LogoSUpper,
            CinematicSpritePose.LogoLeftCircleTip => CinematicSpritePose.LogoRightCircleTip,
            CinematicSpritePose.LogoLeftCircleTipAndBlade => CinematicSpritePose.LogoRightCircleTipAndBlade,
            CinematicSpritePose.LogoLeftCircleWhole => CinematicSpritePose.LogoRightCircleWhole,
            _ => pose,
        };
        (string Pictures, (string Name, EndingLogoActorDefinition Part) Upper, (string Name, EndingLogoActorDefinition Part) Lower)[] pairs =
        [
            ("logo_s", ("logo_upper_s", EndingLogoDefinitions.UpperS), ("logo_lower_s", EndingLogoDefinitions.LowerS)),
            ("logo_circle", ("logo_upper_circle", EndingLogoDefinitions.UpperCircle), ("logo_lower_circle", EndingLogoDefinitions.LowerCircle)),
        ];
        foreach ((string pictures, (string Name, EndingLogoActorDefinition Part) upper, (string Name, EndingLogoActorDefinition Part) lower) in pairs)
        {
            TimelineData[] halves = SpriteTimelines(
                EndingLogoAnimations.Logo.Segments,
                [EndingLogoAnimations.Logo.StartingWith(upper.Part.Animation), EndingLogoAnimations.Logo.StartingWith(lower.Part.Animation)],
                EndingSpriteSheets.FallingSamusAndLogo, static _ => CinematicSpriteFamily.EndingLogo, $"{folder}/{pictures}", null,
                static (EndingLogoCue cue) => cue == EndingLogoCue.GreyOut ? "grey_out" : throw new InvalidDataException($"The emblem raises {cue}, which this does not know."),
                drawnAs: UpperHalf);
            // A step that shows nothing names no picture.
            foreach (string picture in halves.SelectMany(half => half.Steps).Select(step => step.Picture).OfType<string>().Where(picture => picture.Length > 0))
                logoPiecePlaces[picture] = [EngineSheets.SheetOf(EndingSpriteSheets.FallingSamusAndLogo)];
            (timelines[upper.Name], timelines[lower.Name]) = (halves[0], halves[1]);
        }

        // The shooting stars, from faintest to fullest.
        EngineSheetPictures stars = _sheets.CutSprites(
            _tree, suited, folder + "/shooting_star", EndingShootingStarFrames.Visible.Select(EndingShootingStarFrames.SheetFrameName),
            EndingShade(EndingShootingStarDefinitions.Colouring, EndingColourLoad.PostCredits).Key);
        var starPictures = new List<string>();
        foreach (EndingShootingStarLook look in EndingShootingStarFrames.Visible)
            starPictures.Add(stars.Of(EndingShootingStarFrames.SheetFrameName(look)));

        // The credits: every line's words, written where the roll has them (#4829), in the lettering of its glyphs and
        // its colour, each cut out of the line's own picture.
        var creditsLetterings = new Dictionary<(CreditsLineStyle Style, int Palette), LetteringCells>();
        var creditsWords = new List<PlacedWordsData>();
        foreach ((CreditsRollLine placed, CreditsLine line) in _cartridge.Maps.StaffCredits.RollLines)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(SpriteSheetId.EndingCreditsRows, placed.Picture, EndingShades.Loaded(EndingColourLoad.Credits).Key);
            if (width != 256 || height != placed.Height)
                throw new InvalidDataException($"The credits' line {placed.Picture} is {width} by {height}, not 256 by {placed.Height}.");
            if (!creditsLetterings.TryGetValue((placed.Role.Style, line.Palette), out LetteringCells? lettering))
            {
                lettering = new LetteringCells($"{folder}/credits_{placed.Role.Style.ToString().ToLowerInvariant()}_{line.Palette}", height);
                creditsLetterings[(placed.Role.Style, line.Palette)] = lettering;
            }

            PlacedWordsData words = lettering.Take(pixels, width, line.Column * Cell, 0, line.Text, Words($"credits_{placed.Role.Role.Replace('-', '_')}", line.Text), placed.Picture);
            words.Y = placed.Top;
            creditsWords.Add(words);
            RequireClear(pixels, placed.Picture);
        }

        foreach (LetteringCells lettering in creditsLetterings.Values)
            lettering.Write(_tree);

        // The result's and the copyright's panels are words alone, each line in the lettering of its glyphs and colour.
        string panelShade = EndingShades.Loaded(EndingColourLoad.PostCredits).Key;
        EndingTextPresentation panels = _cartridge.Maps.EndingTextPresentation;
        var panelLetterings = new Dictionary<(bool Large, int Variant), LetteringCells>();
        List<PlacedWordsData> resultWords = PanelWords(EndingPictureNames.ResultPanel, panels.BuildResultPanel(), [(0, false), (2, true), (5, false), (7, true)], panelShade, folder, panelLetterings);
        List<PlacedWordsData> copyrightWords = PanelWords(EndingPictureNames.CopyrightPanel, panels.BuildCopyrightPanel(), [(0, true)], panelShade, folder, panelLetterings);
        foreach (LetteringCells lettering in panelLetterings.Values)
            lettering.Write(_tree);

        string Whole(SpriteSheetId sheet, string frame, string name, EndingColourLoad stage) =>
            _sheets.WriteSprite(_tree, sheet, frame, $"{folder}/{name}.png", EndingShades.Loaded(stage).Key);
        string Floor(EndingFloorShot shot, string name, EndingColourLoad stage) => Whole(EndingFloorDefinitions.Sheets[shot], EndingFloorDefinitions.FrameName, name, stage);
        // A picture the old game's colour effects play over is pictured in its sheet's own colours, each of its colours
        // apart: the colours it is loaded with show many of them alike, which the effects show apart. Each is kept
        // among the places the effects over it change.
        string Recolourable(SpriteSheetId sheet, string frame, string name, Dictionary<string, IReadOnlyList<string>> places)
        {
            string written = _sheets.WriteSpriteWithRegions(_tree, sheet, frame, $"{folder}/{name}.png");
            places[written] = [EngineSheets.SheetOf(sheet)];
            return written;
        }

        var blastPlaces = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var logoPlace = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        string logo = Recolourable(SpriteSheetId.EndingPostCreditsPictures, EndingPictureNames.Logo, "logo", logoPlace);

        // The crossfade from the emblem's pieces to its finished picture ($8B:E58A): a step an update, the picture's
        // colours brought up from black to grey and the pieces' taken down from their own to black.
        ColourStepsData LogoCrossfade()
        {
            var steps = new List<ColourStepData>();
            foreach (EndingLogoCrossfadeStep step in EndingLogoCrossfadeStep.All)
            {
                PictureShade shade = EndingShades.LogoCrossfade(step);
                ColourChangeData colours = ShadeChange(shade.Key, SpriteFamily, logoPlace);
                // Laid over the colours the pieces are loaded with, every colour of theirs is written.
                foreach ((string piece, Dictionary<string, string> pieceColours) in ShadeChange(
                    EndingShades.Under(EndingShades.Drawn(EndingLogoDefinitions.Colouring), shade).Key, SpriteFamily, logoPiecePlaces, keepsUnchanged: true))
                    colours[piece] = new Dictionary<string, string>(pieceColours, StringComparer.Ordinal);
                steps.Add(new ColourStepData { Updates = 1, Colours = colours });
            }

            return new ColourStepsData { Steps = steps };
        }
        string Blast(EndingExplosionPicture picture, string name) =>
            Recolourable(SpriteSheetId.EndingExplosionPictures, EndingPictureNames.ExplosionPicture(picture), name, blastPlaces);

        // The escape's cloud floors (#4296): each in the colours of the escape and, over them, step for step, the
        // effects the old game plays over it, the lava and the crust over the side clouds' and the grey clouds over the
        // top and bottom clouds'.
        var sideCloudPlace = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var topAndBottomCloudPlace = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        string CloudFloor(EndingFloorShot shot, string name, Dictionary<string, IReadOnlyList<string>> place) =>
            Recolourable(EndingFloorDefinitions.Sheets[shot], EndingFloorDefinitions.FrameName, name, place);
        ColourChangeData Escape(Dictionary<string, IReadOnlyList<string>> place) => ShadeChange(EndingShades.Loaded(EndingColourLoad.Escape).Key, SpriteFamily, place);
        ColourStepsData Steps(SuperMetroid.Core.Fx.ColourEffects.ColourEffectId effect, Dictionary<string, IReadOnlyList<string>> place) =>
            ColourSteps(effect, shade => ShadeChange(shade, SpriteFamily, place));
        string After(string frame, string name) => Whole(SpriteSheetId.EndingPostCreditsPictures, frame, name, EndingColourLoad.PostCredits);

        SpriteSheetId gunshipSheet = EndingFloorDefinitions.Sheets[EndingFloorShot.Flyaway];
        string gunshipPicture = $"{folder}/gunship_floor.png";
        var gunshipPlace = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [gunshipPicture] = [EngineSheets.SheetOf(gunshipSheet)] };
        // What plays over the explosion's pictures (#4296): the colours they are loaded with, and over those, step for
        // step, the old game's colour effects of the burst and the finale, and the space behind the planet whitening out,
        // with the colour it shows behind everything at each of its steps.
        ColourStepsData BlastSteps(SuperMetroid.Core.Fx.ColourEffects.ColourEffectId effect) => ColourSteps(effect, shade => ShadeChange(shade, SpriteFamily, blastPlaces));
        List<string> SpaceBackdrops()
        {
            EndingSpaceBackdrops space = EndingBackdropDecoder.Decode(_cartridge.Cartridge).Space;
            var backdrops = new List<string>();
            foreach (PlayedColourStep step in PlayedColourSteps(EndingColourEffectDefinitions.Explosion).Steps)
            {
                RgbColor colour = space.Of(step.Frame);
                backdrops.Add(((colour.Red << 16) | (colour.Green << 8) | colour.Blue).ToString("x6", System.Globalization.CultureInfo.InvariantCulture));
            }

            return backdrops;
        }

        var data = new EndingData
        {
            CloudFloor = CloudFloor(EndingFloorShot.SideCloudEscape, "cloud_floor", sideCloudPlace),
            CloudFloorColours = Escape(sideCloudPlace),
            CloudLava = Steps(EndingColourEffectDefinitions.Lava, sideCloudPlace),
            CloudCrust = Steps(EndingColourEffectDefinitions.Crust, sideCloudPlace),
            TopAndBottomCloudFloor = CloudFloor(EndingFloorShot.TopAndBottomCloudEscape, "top_and_bottom_cloud_floor", topAndBottomCloudPlace),
            TopAndBottomCloudFloorColours = Escape(topAndBottomCloudPlace),
            GreyClouds = Steps(EndingColourEffectDefinitions.GreyClouds, topAndBottomCloudPlace),
            // Zebes' close-up shows in the escape's colours: the explosion loads only its sprites' colours ($8B:D837), and
            // the close-up fades out of the background colours the escape left (#4301).
            PlanetFloor = Floor(EndingFloorShot.PlanetExplosion, "planet_floor", EndingColourLoad.Escape),
            // The gunship is pictured in its sheet's own colours, each of its colours apart: the colours it is loaded
            // with show two of them in one grey, which its flight out of the blast shows apart. It shows the colours of
            // that flight, step for step, from the planet escape's setup (the old game's change of its colours), and
            // the colours it is loaded with once they are loaded again, as the completion text shows.
            GunshipFloor = _sheets.WriteSprite(_tree, gunshipSheet, EndingFloorDefinitions.FrameName, gunshipPicture),
            GunshipEmergence = ColourSteps(EndingColourEffectDefinitions.GunshipEmergence, shade => ShadeChange(shade, SpriteFamily, gunshipPlace)),
            GunshipColours = ShadeChange(EndingShades.Loaded(EndingColourLoad.FinalGunship).Key, SpriteFamily, gunshipPlace),
            ShotFloor = Floor(EndingFloorShot.RewardIcon, "shot_floor", EndingColourLoad.RestoredShot),
            PlanetExplosion = Blast(EndingExplosionDisplayDefinitions.PlanetExplosion, "planet_explosion"),
            BurstGlow = Blast(EndingExplosionDisplayDefinitions.BurstGlow, "burst_glow"),
            FinaleExplosion = Blast(EndingExplosionDisplayDefinitions.FinaleExplosion, "finale_explosion"),
            FinaleGlow = Blast(EndingExplosionDisplayDefinitions.FinaleGlow, "finale_glow"),
            BlastColours = ShadeChange(EndingShades.Loaded(EndingColourLoad.ExplosionBackgrounds).Key, SpriteFamily, blastPlaces),
            BlastSupernova = BlastSteps(EndingColourEffectDefinitions.Supernova),
            BlastWide = BlastSteps(EndingColourEffectDefinitions.WideExplosion),
            BlastSpace = BlastSteps(EndingColourEffectDefinitions.Explosion),
            BlastSpaceBackdrops = SpaceBackdrops(),
            BlastFinale = BlastSteps(EndingColourEffectDefinitions.SupernovaFinale),
            ExplosionAfterglowColours = ShadeChange(
                EndingShade(EndingActorDefinitions.ExplosionAfterglow.Colouring, EndingColourLoad.Explosion).Key, SpriteFamily, afterglowPlaces),
            ExplosionAfterglowPulse = ColourSteps(EndingColourEffectDefinitions.PlanetAfterglow,
                shade => ShadeChange($"{afterglowDrawn}.{shade}", SpriteFamily, afterglowPlaces, keepsUnchanged: true)),
            CreditsWords = creditsWords,
            CreditsScroll = CreditsRollLines.FinishingScroll,
            WaitingBackdrop = After(EndingPictureNames.WaitingBackdrop, "waiting_backdrop"),
            WavySamus = Whole(SpriteSheetId.EndingWavySamusPicture, EndingPictureNames.WavySamus, "wavy_samus", EndingColourLoad.PostCredits),
            ResultPanelWords = resultWords,
            CopyrightPanelWords = copyrightWords,
            Logo = logo,
            LogoPieceColours = ShadeChange(emblem.Key, SpriteFamily, logoPiecePlaces),
            LogoCrossfade = LogoCrossfade(),
            ShootingStar = starPictures,
            ShootingStarOffset = Place(stars.OffsetX, stars.OffsetY),
            ShotSound = EngineNames.Sound(EndingPostShotDefinitions.ShotSound),
            ResultTexts = EndingResultTexts(folder),
            ClearTimeFigures = clearTimeFigures,
            LastWords = EndingLastWords(folder),
            Timelines = timelines,
        };
        _tree.WriteData("cinematics/ending.json", data.Serialize());
    }

    /// <summary>
    /// The three lines of the mission's result: each one's words, the font they are typed in and where its first
    /// character's cell lies. The old game keeps each letter as a sprite set off from one place; they lie cell by
    /// cell, so the letters are a font and the place of the first is the line's.
    /// </summary>
    /// <param name="folder">The folder of the tree the two fonts go in.</param>
    private Dictionary<string, PlacedFontData> EndingResultTexts(string folder)
    {
        (EndingTextDefinition Text, string Font)[] lines =
        [
            (EndingActorDefinitions.OperationWasText, "completion_font"), (EndingActorDefinitions.CompletedSuccessfullyText, "completion_font"),
            (EndingActorDefinitions.ClearTimeText, "clear_time_font"),
        ];
        var texts = new Dictionary<string, PlacedFontData>(StringComparer.Ordinal);
        foreach (IGrouping<string, (EndingTextDefinition Text, string Font)> font in lines.GroupBy(line => line.Font))
        {
            EndingSpriteColouring colouring = font.Select(line => line.Text.Colouring).Distinct().Single();
            var characters = new List<(char, string)>();
            foreach ((EndingTextDefinition text, _) in font)
            {
                foreach ((char character, string frame) in ResultLetters(text.Text))
                {
                    if (characters.All(listed => listed.Item1 != character) && _sheets.SpriteShows(EndingSpriteSheets.Explosion, frame))
                        characters.Add((character, frame));
                }
            }

            _sheets.WriteFont(_tree, $"{folder}/{font.Key}.json", EndingSpriteSheets.Explosion, characters, null, EndingShade(colouring, EndingColourLoad.Explosion).Key);
        }

        foreach ((EndingTextDefinition text, string font) in lines)
        {
            string spelling = EndingTypedTextDefinitions.Spellings[text.Text];
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(EndingSpriteSheets.Explosion, ResultLetters(text.Text)[0].Frame);
            (int cell, int _, int _, int _) = _sheets.SpriteSize(EndingSpriteSheets.Explosion, ResultLetters(text.Text)[0].Frame);
            int first = spelling.TakeWhile(character => character == ' ').Count();
            texts[Words("ending_" + Named(text.Text), spelling)] = new PlacedFontData
            {
                Font = $"{folder}/{font}.json", X = text.Position.X - originX - first * cell, Y = text.Position.Y - originY,
            };
        }

        return texts;
    }

    /// <summary>Each letter of one of the result's lines, in order, with the frame that shows it.</summary>
    /// <param name="text">The line, whose spaces have no frame and are left out.</param>
    private static List<(char Character, string Frame)> ResultLetters(EndingTypedText text)
    {
        var letters = new List<(char, string)>();
        foreach (char character in EndingTypedTextDefinitions.Spellings[text].Where(character => character != ' '))
            letters.Add((character, EndingTypedTextDrawing.LetterFrameName(new EndingTextTyping(text, letters.Count + 1))));
        return letters;
    }

    /// <summary>
    /// Samus's last words, typed in the middle of the screen: the share of items found, with its figures' font and
    /// place, and her sign-off. Each gives its words, their font and the row of its first line.
    /// </summary>
    /// <param name="folder">The folder of the tree the fonts and the Japanese subtitle's lettering go in.</param>
    private LastWordsData EndingLastWords(string folder)
    {
        EndingTypewriterText typed = _cartridge.Maps.Game.EndingText;
        const int cell = EndingResultTextLayout.GlyphPixels;
        string after = EndingShades.Loaded(EndingColourLoad.PostCredits).Key;
        var words = new LastWordsData();
        foreach ((EndingTextSequence sequence, string name) in new[] { (EndingTextSequence.ItemPercentage, "ending_item_percentage"), (EndingTextSequence.FinalMessage, "ending_final_message") })
        {
            EndingTextCharacter[] characters = typed.CharactersOf(sequence).ToArray();
            EndingTextStyle style = characters.Select(character => character.Style).Distinct().Single();
            var text = new System.Text.StringBuilder();
            int row = characters[0].Row, column = -1;
            foreach (EndingTextCharacter character in characters)
            {
                if (character.Row != row)
                {
                    text.Append((char)10, character.Row - row);
                    (row, column) = (character.Row, -1);
                }
                else if (column >= 0 && character.Column != column + 1)
                {
                    throw new InvalidDataException($"The ending's words {sequence} skip from column {column} to {character.Column} in one line.");
                }

                column = character.Column;
                text.Append(character.Character);
            }

            // The Godot ending lays each line in the middle of the screen by whole cells, as the old game laid them.
            foreach (IGrouping<int, EndingTextCharacter> line in characters.GroupBy(character => character.Row))
            {
                int width = line.Count();
                if (line.Min(character => character.Column) != (256 / cell - width) / 2)
                    throw new InvalidDataException($"A line of the ending's words {sequence} is not in the middle of the screen.");
            }

            var glyphs = new List<(char, string)>();
            foreach (char character in text.ToString().Where(character => character != ' ' && character != (char)10).Distinct())
                glyphs.Add((character, EndingPictureNames.Glyph(style, character)));
            string font = $"{folder}/{EngineSheets.FileName(style.ToString())}_font.json";
            (int _, int glyphHeight, int _, int _) = _sheets.SpriteSize(SpriteSheetId.EndingPostCreditsPictures, glyphs[0].Item2);
            // Rows are counted in cells, whatever the height of the glyphs on them.
            // The sign-off's large letters are in the colours the credits' large letters are, light over a dark shade: in
            // the colours loaded after the credits both of theirs are white, and each letter was drawn a solid block.
            string shade = sequence == EndingTextSequence.FinalMessage ? EndingShades.Loaded(EndingColourLoad.Credits).Key : after;
            _sheets.WriteFont(_tree, font, SpriteSheetId.EndingPostCreditsPictures, glyphs, glyphHeight == cell ? null : cell, shade);
            var shown = new LastWordsLineData { Font = font, Y = characters[0].Row * cell };
            if (Words(name, text.ToString()) != name)
                throw new InvalidDataException($"The ending's words {sequence} are named {name} and kept under another name.");
            if (sequence == EndingTextSequence.ItemPercentage)
                words.EndingItemPercentage = shown;
            else
                words.EndingFinalMessage = shown;
        }

        var figures = new List<(char, string)>();
        for (int digit = 0; digit <= 9; digit++)
            figures.Add(((char)('0' + digit), EndingPictureNames.PercentDigit(digit)));
        figures.Add(('%', EndingPictureNames.PercentSign));
        _sheets.WriteFont(_tree, folder + "/percent_font.json", SpriteSheetId.EndingPostCreditsPictures, figures, null, after);
        words.Percentage = new PlacedFontData
        {
            Font = folder + "/percent_font.json",
            X = EndingResultTextLayout.PercentageHundredsCorner.X,
            Y = EndingResultTextLayout.PercentageHundredsCorner.Y,
        };
        // In Japanese a line is shown under the share of items found while it is held: words alone (#4829).
        (RgbaPixel[] subtitlePixels, int subtitleWidth, int _) = _sheets.SpritePixels(SpriteSheetId.EndingPostCreditsPictures, EndingPictureNames.JapaneseSubtitle, after);
        var subtitleLetters = new LetteringCells(folder + "/japanese_subtitle_letters", 2 * cell);
        List<PlacedWordsData> subtitle = CellWordsOnly(subtitlePixels, subtitleWidth, subtitleLetters,
            [("\u30A2\u30A4\u30C6\u30E0\u767A\u898B\u30D1\u30FC\u30BB\u30F3\u30C6\u30FC\u30B8", "ending_item_percentage_japanese", 0)],
            EndingPictureNames.JapaneseSubtitle);
        subtitleLetters.Write(_tree);
        foreach (PlacedWordsData line in subtitle)
            (line.X, line.Y) = (line.X + EndingResultTextLayout.JapaneseSubtitleCorner.X, line.Y + EndingResultTextLayout.JapaneseSubtitleCorner.Y);
        words.JapaneseSubtitle = new EndingSubtitleData { Words = subtitle, Languages = [CartridgeLanguages[1]] };
        return words;
    }

    /// <summary>
    /// The words of one of the ending's panels (#4829), which shows nothing else: each of <paramref name="lines"/>, a row of
    /// small or large glyphs, read from the panel's tiles where its picture shows anything, and taken out of its picture
    /// into the lettering of its glyphs and colour.
    /// </summary>
    /// <param name="frame">The panel's picture on the sheet of what follows the credits.</param>
    /// <param name="tiles">The panel's tiles, row by row, which tell what character each glyph is.</param>
    /// <param name="lines">The cell row each line's top is on, and whether its glyphs are large (two cells high).</param>
    /// <param name="shade">The colours the panel is shown in.</param>
    /// <param name="folder">The folder of the tree the letterings go in.</param>
    /// <param name="letterings">The letterings of every panel by size and colour, which new ones are added to.</param>
    /// <exception cref="InvalidDataException">A line is in more than one colour, or the panel shows more than its lines.</exception>
    private List<PlacedWordsData> PanelWords(string frame, BackgroundTile[] tiles, IReadOnlyList<(int Row, bool Large)> lines, string shade, string folder,
        Dictionary<(bool Large, int Variant), LetteringCells> letterings)
    {
        (RgbaPixel[] pixels, int width, int _) = _sheets.SpritePixels(SpriteSheetId.EndingPostCreditsPictures, frame, shade);
        const int columns = EndingTextDefinitions.TilemapWidth;
        var words = new List<PlacedWordsData>();
        foreach ((int row, bool large) in lines)
        {
            int tall = large ? 2 * Cell : Cell;
            var read = new System.Text.StringBuilder();
            var variants = new HashSet<int>();
            for (int column = 0; column < columns; column++)
            {
                if (!CellShows(pixels, width, column * Cell, row * Cell, tall))
                {
                    read.Append(' ');
                    continue;
                }

                BackgroundTile top = tiles[row * columns + column];
                char shown = large
                    ? CreditsGlyphs.DecodeGlyph(top, CreditsLineStyle.Large)
                    : EndingTextGlyphs.DecodeGlyph(new BackgroundTile(top.Tile, 0, highPriority: false), EndingTextStyle.ResultSmall);
                if (large && CreditsGlyphs.DecodeGlyph(tiles[(row + 1) * columns + column], CreditsLineStyle.Large, bottom: true) != shown)
                    throw new InvalidDataException($"The halves of the large glyph at column {column}, row {row} of {frame} disagree.");
                read.Append(shown);
                variants.Add(top.ColourVariant);
            }

            string whole = read.ToString(), text = whole.Trim();
            if (text.Length == 0 || variants.Count != 1)
                throw new InvalidDataException($"The line at row {row} of {frame} shows {(text.Length == 0 ? "nothing" : $"{variants.Count} colours")}.");
            int variant = variants.Single();
            if (!letterings.TryGetValue((large, variant), out LetteringCells? lettering))
            {
                lettering = new LetteringCells($"{folder}/panel_{(large ? "large" : "small")}_{variant}", tall);
                letterings[(large, variant)] = lettering;
            }

            words.Add(lettering.Take(pixels, width, (whole.Length - whole.TrimStart().Length) * Cell, row * Cell, text, Words($"ending_{Slug(text)}", text), frame));
        }

        RequireClear(pixels, frame);
        return words;
    }
}
