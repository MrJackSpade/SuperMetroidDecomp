using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;
using Game.Demos;

namespace Game.Menus;

public partial class TitleMode
{
    /// <summary>
    /// The title lit, the lighting on and play not held to the cartridge's: its own opening (<see cref="TitleCloseUps"/>),
    /// each move across the lab a close look at one part of it out of the dark; the entrance that lights the lab
    /// (<see cref="TitleEntrance"/>), to its theme or its own sound; the lab breathing at rest; and its powering down as
    /// the title is left.
    /// </summary>
    private sealed class LitStaging : Staging
    {
        private readonly TitleMode title;

        /// <summary>The entrance that lights the lab, by its numbers as the game's data has them.</summary>
        private readonly TitleEntrance _entrance;

        /// <summary>The opening's scenes between its cards, by their numbers as the game's data has them.</summary>
        private readonly TitleCloseUps _closeUps;

        /// <summary>The title lit, the lab's light laid on <paramref name="floor"/>.</summary>
        public LitStaging(TitleMode title, TurningFloor floor)
        {
            this.title = title;
            _entrance = new TitleEntrance(title.Session.Content.Data<TitleEntranceData>(TitleEntrance.DataFile));
            _closeUps = new TitleCloseUps(title.Session.Content.Data<TitleCloseUpsData>(TitleCloseUps.DataFile), _entrance);
            _entranceLight = TitleEntranceLight.Of(floor, title.Session.Content);
            floor.AddChild(_entranceLight);
        }

        /// <summary>
        /// The larva's rim, in the lit title alone: its shape again a pixel to each side behind it, drawn flat in the tank's
        /// cold light, so that while it is unlit its outline catches the light about it.
        /// </summary>
        private CinematicSprite[] _babyRim = [];

        /// <summary>What the larva's rim is drawn with: its shape flat in one colour (<see cref="TintUniform"/>).</summary>
        private ShaderMaterial? _babyRimLook;

        /// <summary>The uniform of <see cref="FlatCode"/> that gives the colour the rim is drawn in, and how much of it shows.</summary>
        private static readonly StringName TintUniform = "tint";

        /// <summary>The larva's rim drawn flat in one colour: its shape, in the tint.</summary>
        private const string FlatCode = """
            shader_type canvas_item;
            uniform vec4 tint;
            void fragment() { COLOR = vec4(tint.rgb, tint.a * texture(TEXTURE, UV).a); }
            """;

        /// <summary>
        /// The lab as the lit entrance lights it, the lighting on and play not held to the cartridge's: brought in by a skip
        /// where the title comes in from its opening, shown lit at once where it comes back to its rest
        /// (<see cref="TitleEntrance.LightingOf"/>); and what holds the logo, opening it from the middle as the entrance
        /// has it. None where the lab shows unlit.
        /// </summary>
        private TitleEntranceLight? _entranceLight;

        /// <summary>What holds the logo where the lab shows lit, as wide as the entrance has opened it; null where it shows unlit.</summary>
        private Control? _logoClip;

        /// <summary>How many updates of the lit entrance have played, which goes on counting at rest as its lights do; whether the lab shows lit.</summary>
        private int _entered;

        /// <summary>Whether the lab shows lit now, the haze and the screens' own lights hidden for it.</summary>
        private bool _lit;

        /// <summary>
        /// The lit entrance's sound without its theme, whole from its first update to its last echo: the project's own, as the
        /// title's other sounds are.
        /// </summary>
        internal const string EntranceSound = TitleEntrance.Sounds + "title_entrance.ogg", EntranceChannel = "entrance", BuzzChannel = "entrance_buzz", LampsChannel = "entrance_lamps", VentChannel = "entrance_vent", CryChannel = "entrance_cry", LogoChannel = "entrance_logo", StirChannel = "entrance_stir", LeftMonitorChannel = "monitor_left", RevealDarkChannel = "entrance_reveal_dark", RevealSwellChannel = "entrance_reveal_swell";

        /// <summary>
        /// How many updates of the opening have played; and whether the entrance's theme has begun under it, so that the
        /// entrance the opening runs into goes on with it rather than starting it again.
        /// </summary>
        private int _openingAge;

        /// <summary>Whether the entrance's theme has begun, so that the entrance does not begin it again.</summary>
        private bool _themePlaying;

        /// <summary>The lit opening's scene under way (<see cref="TitleCloseUps"/>) and how many updates it lasts.</summary>
        private int _closeUp, _closeUpLasting;

        /// <summary>How far into the theme its music is, in seconds, while it plays (<see cref="TitleEntrance.ThemeAfterUpdate"/>); below none while it doesn't.</summary>
        private double _themeAt = -1;

        /// <summary>How many updates the lab has been powering down since the title was left lit; below none until it is.</summary>
        private int _leaving = -1;

        /// <summary>How far into the theme its music is, while it plays.</summary>
        private double? Music => _themeAt >= 0 ? _themeAt : null;

        /// <summary>The intro's typewriter, heard as a card's letters are typed where the theme is the opening's music, which has none of its own.</summary>
        private string? _typingSound;

        /// <summary>Whether the opening plays to the entrance's theme in place of its own music.</summary>
        private bool OnTheTheme => EntranceHasMusic;

        /// <summary>
        /// Whether the lit title plays to the entrance's theme (<see cref="TitleEntrance.ThemeMusic"/>), the cartridge's music
        /// for the title's opening, on a channel of its own, REBIRTH striking in on its beat. Where a player's own track is
        /// played in its place, whose bars and loop are not the cartridge's, the title is not timed to it, and the entrance
        /// plays its own sound.
        /// </summary>
        private bool EntranceHasMusic => _entranceHasMusic ??= !title.Session.Content.HasPlayersTrack(ThemeFile);

        /// <summary>What <see cref="EntranceHasMusic"/> found, looked for once; null until it is first asked.</summary>
        private bool? _entranceHasMusic;

        /// <summary>The file of the entrance's theme in the music folder.</summary>
        private string ThemeFile => $"{title.Session.Definition.MusicFolder}/{TitleEntrance.ThemeMusic}.ogg";

        /// <summary>
        /// Plays the title's own sound at <paramref name="path"/> in the assets, one of the project's, on
        /// <paramref name="channel"/>: read once and kept, so that no update of the opening reads a file again.
        /// </summary>
        /// <param name="channel">What plays on it already is cut off.</param>
        /// <param name="path">Where the sound lies in the assets tree, within <see cref="TitleEntrance.Sounds"/>.</param>
        private void PlayOwn(string channel, string path)
        {
            if (!_ownSounds.TryGetValue(path, out AudioStream? sound))
                _ownSounds[path] = sound = title.Session.Content.LoadSound(path);
            title.Session.Sounds.PlayMade(channel, sound);
        }

        /// <summary>The title's own sounds read so far, by their paths.</summary>
        private readonly Dictionary<string, AudioStream> _ownSounds = new(StringComparer.Ordinal);

        /// <summary>Stops the sounds of the lit opening's scenes, which a press cuts short.</summary>
        private void StopOpeningSounds()
        {
            foreach (string channel in (string[])[StirChannel, VentChannel, BuzzChannel, LeftMonitorChannel])
                title.Session.Sounds.StopMade(channel);
        }

        /// <summary>Stops the lit entrance's own sounds, but its theme, which a press cuts short.</summary>
        private void StopEntranceSounds()
        {
            foreach (string channel in (string[])[LampsChannel, BuzzChannel, CryChannel, LogoChannel, RevealDarkChannel, RevealSwellChannel])
                title.Session.Sounds.StopMade(channel);
        }

        /// <summary>
        /// Plays the entrance's theme from <paramref name="from"/> seconds into it, looping on its own loop, as the
        /// music: a player's own recording of it in its place, if they have one.
        /// </summary>
        /// <param name="from">0 as the opening begins, and <see cref="TitleEntrance.ThemeEntranceCut"/> where the entrance begins without it.</param>
        private void PlayTheme(double from)
        {
            _theme ??= title.Session.Content.LoadMusic(ThemeFile, loops: true);
            title.Session.Sounds.PlayMade(EntranceChannel, _theme, music: true, gain: _entrance.ThemeGain, from: from);
            _themeAt = from;
        }

        /// <summary>The entrance's theme, read once; null until it is first played.</summary>
        private AudioStream? _theme;

        /// <summary>Updates since the lit opening's first scene began, the cards between going on: how long its capsule's cold has been pouring (<see cref="TitleCloseUps.VentsAt"/>).</summary>
        private int _opened;

        /// <summary>
        /// Begins the lit entrance, the title just put at its rest: the skip's black is taken away at once, the entrance
        /// coming up from its own dark; the haze and the screens' own light give way to the lab lit as it lights it, the
        /// screens' lights flickering on beneath it.
        /// </summary>
        private void BeginEntrance()
        {
            ScreenFade fade = title._fade ?? throw NotShown();
            fade.FadeIn(1);
            fade.Step();
            title._doing = Doing.Entering;
            _entered = 0;
            _lit = true;
            (_entranceLight ?? throw NotShown()).Visible = true;
            if (title._haze is { } haze)
                haze.Visible = false;
            foreach (TitleScreenLight light in title._screenLights)
                light.Visible = false;
            ShowLit(_entrance.At(0, EntranceHasMusic, Music), whole: true);
        }

        /// <summary>
        /// Shows the lab lit as the lit entrance ends, without playing it, the title come back to at its rest: the haze and
        /// the screens' own light give way to it, as the entrance has them, and its lights breathe on from there.
        /// </summary>
        private void RestLit()
        {
            _lit = true;
            _entered = TitleEntrance.Updates;
            if (title._haze is { } haze)
                haze.Visible = false;
            foreach (TitleScreenLight light in title._screenLights)
                light.Visible = false;
            ShowLit(_entrance.At(_entered, EntranceHasMusic, Music, title.Still), whole: false);
        }

        /// <summary>
        /// Ends the lit entrance, at its end or cut short by a press (<paramref name="cut"/>), which stops its sounds: the
        /// title rests as the entrance ends, and asks for its music.
        /// </summary>
        /// <param name="cut">False where it has played to its end, whose sounds are left to ring out.</param>
        private void EndEntrance(bool cut)
        {
            // The theme plays on into the title at rest, and the music waits until it is left.
            if (cut && !EntranceHasMusic)
                title.Session.Sounds.StopMade(EntranceChannel);
            if (cut)
                StopEntranceSounds();
            // Cut before its first update, the theme had not begun: it begins here, from where the entrance's cut of it does.
            // Cut as the larva shows, the theme comes back from its dip.
            if (EntranceHasMusic)
                title.Session.Sounds.ChangeMadeGain(EntranceChannel, _entrance.ThemeGain);
            if (EntranceHasMusic && !_themePlaying && _entered < 1)
            {
                PlayTheme(TitleEntrance.ThemeEntranceCut);
                _themePlaying = true;
            }

            _entered = Math.Max(_entered, TitleEntrance.Updates);
            ShowLit(_entrance.At(_entered, EntranceHasMusic, Music, title.Still), whole: true);
            (title._logo ?? throw NotShown()).Modulate = Colors.White;
            if (title._rebirth is { } rebirth)
                rebirth.Modulate = Colors.White;
            (title._copyright ?? throw NotShown()).Modulate = Colors.White;
            OpenLogo(1);
            title._look?.Entered();
            title.Session.Sounds.RequestMusic(EntranceHasMusic ? "" : title.Data().Music);
            title._doing = Doing.Resting;
            title._idle = 0;
        }

        /// <summary>
        /// Shows the lab lit as <paramref name="look"/> has it, the larva coming up by its own glow, the screens flickering
        /// as their own lights do; and, for the <paramref name="whole"/> entrance, the logo opening and burning, REBIRTH
        /// striking in, and PRESS START, the copyright and the corner coming in.
        /// </summary>
        /// <param name="look">The entrance's, one of the opening's scenes' or the power-down's, on this update.</param>
        /// <param name="whole">False to light the lab alone, what lies over it left as it is.</param>
        private void ShowLit(TitleEntranceLook look, bool whole)
        {
            float Flicker(int screen) => !title.Still && screen < title._screenLights.Length ? title._screenLights[screen].Flicker : 1;
            (_entranceLight ?? throw NotShown()).Show(look, (Flicker(0), Flicker(1)), title.Session.Light, title.Session.PlayedUpdates);
            // Unlit, the larva is only a dark shape in the glass; lit, it comes up by its own glow over it.
            float glow = 0.8f + 0.4f * look.Glow, shown = Math.Max(look.Larva, look.Shape), lit = shown > 0 ? look.Larva / shown : 0;
            float shade = _entrance.LarvaShapeShade;
            var shape = new Color(shade, shade, shade * 1.3f);
            (title._baby ?? throw NotShown()).Modulate = shape.Lerp(new Color(glow, glow, glow), lit) with { A = shown * (lit > 0 ? 1 : _entrance.LarvaShapeShown) };
            // Its rim catches the tank's light while it is a shape alone, and gives way to its own glow as it comes up.
            _babyRimLook?.SetShaderParameter(TintUniform, _entrance.LarvaRim with { A = _entrance.LarvaRim.A * look.Shape * (1 - lit) });
            if (!whole)
                return;
            OpenLogo(look.LogoOpen);
            (title._logo ?? throw NotShown()).Modulate = new Color(look.LogoBright, look.LogoBright, look.LogoBright, look.LogoShown);
            if (title._rebirth is { } rebirth)
                rebirth.Modulate = new Color(look.RebirthBright, look.RebirthBright, look.RebirthBright, look.RebirthShown);
            Strike(_entrance.RebirthStrikeAt(look.Time, EntranceHasMusic, title.Still));
            (title._copyright ?? throw NotShown()).Modulate = new Color(1, 1, 1, look.Copyright);
            title._look?.Entering(look);
        }

        /// <summary>
        /// Stands REBIRTH <paramref name="strike"/>'s scale about its own middle, and knocks it and the logo as far as it
        /// says, from where each lies.
        /// </summary>
        /// <param name="strike">REBIRTH's size, 1 its own, and how far both are knocked, in pixels (<see cref="TitleEntrance.RebirthStrikeAt"/>).</param>
        private void Strike((float Scale, Vector2I Knock) strike)
        {
            (title._logo ?? throw NotShown()).Position = title._logoAt + strike.Knock;
            if (title._rebirth is not { } rebirth || rebirth.Texture is not { } lettering)
                return;
            rebirth.Scale = new Vector2(strike.Scale, strike.Scale);
            rebirth.Position = title._rebirthAt + strike.Knock + lettering.GetSize() * (1 - strike.Scale) / 2;
        }

        /// <summary>
        /// Opens the logo from the middle of the standard screen out, <paramref name="open"/> of the way: none of it at
        /// none, the width of a display 320 wide at all, and the whole of it on the widest display beyond.
        /// </summary>
        /// <param name="open">From 0 to 1; where the lab shows unlit nothing holds the logo, and it does nothing.</param>
        private void OpenLogo(float open)
        {
            if (_logoClip is not { } clip)
                return;
            float far = _entrance.LogoFar;
            float half = open >= 1 ? far : _entrance.LogoHalfWidest * open;
            clip.Position = new Vector2(_entrance.LogoMiddle - half, -far);
            clip.Size = new Vector2(2 * half, 2 * far);
            ((Node2D)clip.GetChild(0)).Position = -clip.Position;
        }

        /// <summary>Plays the lit entrance's theme, or else its own sound (<see cref="EntranceHasMusic"/>), as the entrance begins, on its first update; and the larva's cry as it comes up.</summary>
        private void PlayEntranceSounds()
        {
            if (EntranceHasMusic && _entered == _entrance.LampsUpdate)
                PlayOwn(LampsChannel, TitleEntrance.LampsPath);
            if (EntranceHasMusic && _entered == TitleEntrance.RevealDarkUpdate)
                PlayOwn(RevealDarkChannel, TitleEntrance.RevealDarkPath);
            if (EntranceHasMusic && _entered == TitleEntrance.RevealSwellUpdate)
                PlayOwn(RevealSwellChannel, TitleEntrance.RevealSwellPath);
            if (EntranceHasMusic && _themeAt >= 0 && _entrance.ThemeGainAt(_entered) != _entrance.ThemeGainAt(_entered - 1))
                title.Session.Sounds.ChangeMadeGain(EntranceChannel, _entrance.ThemeGainAt(_entered));
            // The entrance's own sound, played without the theme, has a cry of its own.
            if (EntranceHasMusic && _entered == TitleEntrance.CryUpdate)
                title.Session.Sounds.PlayMade(CryChannel, title.Session.Content.LoadSound($"{title.Session.Definition.SoundFolder}/{_entrance.CrySound}.ogg"), gain: _entrance.CryGain);
            if (EntranceHasMusic && _entered == _entrance.BuzzUpdate)
                PlayOwn(BuzzChannel, TitleEntrance.BuzzPath);
            if (EntranceHasMusic && _entered == TitleEntrance.LogoSoundUpdate)
                PlayOwn(LogoChannel, TitleEntrance.LogoPath);
            if (_entered != 1 || _themePlaying)
                return;
            if (EntranceHasMusic)
                PlayTheme(TitleEntrance.ThemeEntranceCut);
            else
                PlayOwn(EntranceChannel, EntranceSound);
        }

        /// <summary>The card's glow: its words blurred, three fifths as bright.</summary>
        private const string CardGlowCode = """
            shader_type canvas_item;
            uniform sampler2D words : hint_screen_texture, filter_linear;
            void fragment() {
                // Steps of half a game pixel, the game being 224 pixels high, so it reaches as far at any size.
                vec2 step = SCREEN_PIXEL_SIZE / (224.0 * SCREEN_PIXEL_SIZE.y) * 0.5;
                vec4 sum = vec4(0.0);
                float weights = 0.0;
                for (int x = -5; x <= 5; x++) {
                    for (int y = -5; y <= 5; y++) {
                        float w = exp(-float(x * x + y * y) / 9.0);
                        sum += texture(words, SCREEN_UV + vec2(float(x), float(y)) * step) * w;
                        weights += w;
                    }
                }
                float a = sum.a / weights;
                COLOR = vec4(sum.rgb / max(sum.a, 0.0001), a * 0.6);
            }
            """;

        /// <summary>The material of <see cref="CardGlowCode"/>, one for every card.</summary>
        private static readonly ShaderMaterial CardGlowMaterial = new() { Shader = KeptShaders.Of(CardGlowCode) };

        /// <summary>
        /// The sound the monitors' scene plays on its update <paramref name="age"/>, with its channel, if any: each monitor's
        /// buzz as it first stutters on and its dying as the scene ends, the left's on a channel of its own so the right's
        /// cuts none of it off.
        /// </summary>
        /// <param name="age">Counted from the scene's first update.</param>
        private static (string Channel, string Sound)? MonitorSoundAt(int age) => age switch
        {
            TitleCloseUps.MonitorsBuzzUpdate => (BuzzChannel, TitleEntrance.BuzzPath),
            TitleCloseUps.LeftMonitorBuzzUpdate => (LeftMonitorChannel, TitleEntrance.LeftBuzzPath),
            TitleCloseUps.LeftMonitorDiesUpdate => (LeftMonitorChannel, TitleEntrance.LeftDiesPath),
            TitleCloseUps.RightMonitorDiesUpdate => (BuzzChannel, TitleEntrance.RightDiesPath),
            _ => null,
        };

        /// <summary>
        /// Plays an update of the lab powering down as the title is left lit: it starts the screen's fade partway through,
        /// and says whether the fade is still to start.
        /// </summary>
        /// <param name="opening">The opening's data, which says how long the title's fade as it is left takes and in how many levels.</param>
        public override bool PowersDown(TitleOpeningData opening)
        {
            if (_leaving < 0)
                return false;
            _leaving++;
            // PRESS START and the corner die with the screens, leaving the logo alone in the dark.
            if (_leaving == _entrance.PowerDownPromptOut)
                title._look?.PutOut();
            // Powered down it stays so, however long the screen's fade still takes.
            ShowLit(TitleEntrance.PoweredDown(_entrance.At(_entered, EntranceHasMusic, Music, title.Still), Math.Min(_leaving, _entrance.PowerDownUpdates)), whole: false);
            if (_leaving == _entrance.PowerDownFadeFrom)
            {
                ScreenFade fade = title._fade ?? throw NotShown();
                fade.Levels = opening.LeaveFadeLevels;
                fade.FadeOut(opening.LeaveFadeUpdates);
            }

            return _leaving < _entrance.PowerDownFadeFrom;
        }

        /// <summary>Shows the lit opening's scene under way as it is now: the floor laid to look at its part, and lit.</summary>
        private void ShowCloseUp()
        {
            TitleCloseUp shot = _closeUps.At(_closeUp, title._age, _closeUpLasting, _opened);
            title._perPixel = shot.PerPixel;
            // The scene's point of the floor at the middle of the standard screen.
            float size = (float)(1 / shot.PerPixel);
            Vector2 centre = Place(title.Data().FloorCentre);
            title._pan = centre * (1 - size) + shot.Middle * size - _closeUps.ScreenMiddle;
            title.TurnFloor();
            ShowLit(shot.Look, whole: false);
        }

        /// <summary>
        /// How long <paramref name="card"/>, step <paramref name="step"/> of the opening, waits in the dark before typing: lit,
        /// the first types almost at once, so the opening does not begin on a second of black.
        /// </summary>
        /// <param name="card">The card, whose own wait is the most it waits.</param>
        /// <param name="step">The first being 0.</param>
        public override int OpeningUpdatesOf(TitleCardData card, int step) =>
            step == 0 ? Math.Min(card.OpeningUpdates, _closeUps.FirstCardWait) : card.OpeningUpdates;

        /// <summary>How long <paramref name="card"/> stays once typed: lit, no card longer than <see cref="TitleCloseUps.CardHold"/>, so the last does not leave the screen black.</summary>
        /// <param name="card">The card, whose own hold is the most it stays, in updates.</param>
        public override int HoldUpdatesOf(TitleCardData card) => Math.Min(card.HoldUpdates, _closeUps.CardHold);

        /// <summary>How many updates the opening's cards last together, each from its first update to its last, in the words they are typed in.</summary>
        /// <param name="opening">The opening's data, of whose steps only the cards are counted.</param>
        private int CardUpdates(TitleOpeningData opening) => opening.Steps.Select((step, at) => step.Card is { } card
            ? OpeningUpdatesOf(card, at) + (title.Session.Text.Get(card.Words.Words).Length - 1) * opening.LetterUpdates + HoldUpdatesOf(card) + 1
            : 0).Sum();

        /// <summary>The intro's typewriter sound, read from its data the first time.</summary>
        private string TypingSound()
        {
            if (_typingSound is null)
            {
                IntroData intro = title.Session.Content.Data<IntroData>("cinematics/intro.json");
                _typingSound = intro.TypingSound;
            }

            return _typingSound;
        }

        /// <summary>Stops the entrance's sound or theme as the title is left, which plays on past the entrance's end.</summary>
        /// <inheritdoc/>
        public override void Leave()
        {
            if (!_lit)
                return;
            // Left for the settings or the mods, the theme plays on under them and is picked up where it is on coming back.
            title._carried.Theme = title._doing is Doing.ToSettings or Doing.ToMods && EntranceHasMusic && _themeAt >= 0 ? (_themeAt, title.Session.PlayedUpdates) : null;
            if (title._carried.Theme is null)
                title.Session.Sounds.StopMade(EntranceChannel);
            StopOpeningSounds();
            StopEntranceSounds();
        }

        /// <inheritdoc/>
        public override void LayRims(FrameTimeline timeline, TitleBabyData baby)
        {
            var flat = _babyRimLook = new ShaderMaterial { Shader = KeptShaders.Of(FlatCode) };
            flat.SetShaderParameter(TintUniform, Colors.Transparent);
            _babyRim = [.. new[] { (-1, 0), (1, 0), (0, -1), (0, 1) }.Select(side =>
            {
                CinematicSprite rim = CinematicSprite.Of(title.Session.Content, timeline, PixelPosition.FromWhole(baby.X + side.Item1, baby.Y + side.Item2));
                rim.Name = "BabyRim";
                rim.DrawWith(flat);
                (title._floor ?? throw NotShown()).AddChild(rim);
                return rim;
            })];
        }

        /// <summary>The entrance opens the logo from the middle out: it is drawn only within what holds it, which shows the whole of it but as the entrance opens it.</summary>
        /// <inheritdoc/>
        public override void LayLogo(ScreenLayer layer, CinematicSprite logo)
        {
            _logoClip = new Control { Name = "LogoClip", ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore };
            var within = new Node2D { Name = "Within" };
            _logoClip.AddChild(within);
            within.AddChild(logo);
            title._logoAt = logo.Position;
            layer.AddChild(_logoClip);
            OpenLogo(1);
        }

        /// <inheritdoc/>
        public override bool PlaysTheme => OnTheTheme;

        /// <summary>The lab shows lit as the entrance ends, and the title plays its theme again from where the entrance's cut of it begins, or goes on with the one carried.</summary>
        /// <inheritdoc/>
        public override void ComeBackToRest()
        {
            RestLit();
            if (OnTheTheme && title._carried.Theme is { } carried)
                _themeAt = _entrance.ThemeAfter(carried.At, (title.Session.PlayedUpdates - carried.LeftAt) / (double)TitleEntrance.UpdatesPerSecond);
            else if (OnTheTheme)
                PlayTheme(TitleEntrance.ThemeEntranceCut);
        }

        /// <summary>The opening shows the lab lit as the entrance leaves it, its lights breathing, until the entrance cuts them.</summary>
        /// <inheritdoc/>
        public override void OpeningBegun() => RestLit();

        /// <summary>Once the entrance has played, the lab rests lit as it ended, its lights breathing on; and the theme goes on, begun as the opening reaches it.</summary>
        /// <inheritdoc/>
        public override void StepLab()
        {
            if (_lit && _leaving < 0 && title._doing is not (Doing.Entering or Doing.Card or Doing.Pan or Doing.Zoom))
                ShowLit(_entrance.At(++_entered, EntranceHasMusic, Music, title.Still), whole: false);
            if (_themeAt >= 0)
                _themeAt = _entrance.ThemeAfterUpdate(_themeAt);
            if (title._doing is Doing.Card or Doing.Pan or Doing.Zoom && ++_openingAge == _entrance.OpeningThemeStart
                && OnTheTheme)
            {
                PlayTheme(0);
                _themePlaying = true;
            }
        }

        /// <summary>A press takes the entrance straight to its end, the title at rest as it ends.</summary>
        /// <inheritdoc/>
        public override GameMode StepEntrance(bool pressed)
        {
            if (pressed)
            {
                EndEntrance(cut: true);
                return title;
            }

            _entered++;
            PlayEntranceSounds();
            ShowLit(_entrance.At(_entered, EntranceHasMusic, Music, title.Still), whole: true);
            if (_entered >= TitleEntrance.Updates)
                EndEntrance(cut: false);
            return title;
        }

        /// <summary>Now and then something happens of itself, heard as it starts.</summary>
        /// <inheritdoc/>
        public override void StepAtRest()
        {
            if (_lit && _entrance.RestEventStartingOn(_entered) is { } happening && (!title.Still || happening == RestEventKind.Heave))
                PlayOwn(BuzzChannel, happening == RestEventKind.Heave ? TitleEntrance.HeavePath : TitleEntrance.BuzzPath);
        }

        /// <inheritdoc/>
        public override double? Bars => Music is { } music ? TitleEntrance.BarsAt(music) : null;

        /// <summary>The lab powers down first, its screens buzzing as they die, and the screen darkens as it does (<see cref="PowersDown"/>).</summary>
        /// <inheritdoc/>
        public override bool BeginsLeaving()
        {
            if (!_lit)
                return false;
            _leaving = 0;
            PlayOwn(BuzzChannel, TitleEntrance.BuzzPath);
            return true;
        }

        /// <summary>A press cuts every light at once, as the opening's end does, and the entrance lights the lab again from the dark, its theme jumping to where its own cut begins.</summary>
        /// <inheritdoc/>
        public override bool CutsOpening()
        {
            title.Session.Sounds.RequestMusic("");
            StopOpeningSounds();
            _themePlaying = false;
            title.Rest(rebuilt: true);
            BeginEntrance();
            return true;
        }

        /// <inheritdoc/>
        public override void StepRims()
        {
            foreach (CinematicSprite rim in _babyRim)
                rim.Step();
        }

        /// <summary>Through the opening and the entrance, which have a cry of their own, the larva only pulses: its timeline begins again where it would cry.</summary>
        /// <inheritdoc/>
        public override bool QuietsBaby(CinematicSprite baby)
        {
            if (title._doing is not (Doing.Card or Doing.Pan or Doing.Zoom or Doing.Rebuilding or Doing.Entering))
                return false;
            foreach (CinematicSprite shape in (CinematicSprite[])[baby, .. _babyRim])
            {
                shape.Play(title._babyTimeline ?? throw NotShown());
                shape.Step();
            }

            return true;
        }

        /// <summary>
        /// The last card gives way to the entrance, which lights the lab from the dark, to the theme going on beneath, or to
        /// its own sound with the opening's music stopped. There is no drawing back.
        /// </summary>
        /// <inheritdoc/>
        public override bool EndsOpening(int step, List<TitleStepData> steps)
        {
            if (step < steps.Count && steps[step].Zoom is null)
                return false;
            if (!_themePlaying)
                title.Session.Sounds.RequestMusic("");
            title.Rest(rebuilt: true);
            BeginEntrance();
            return true;
        }

        /// <summary>Each move across the lab gives way to a close look at one part of it, out of the dark.</summary>
        /// <inheritdoc/>
        public override bool BeginsCloseUp(int step, TitleOpeningData opening)
        {
            title._doing = Doing.Pan;
            _closeUp = Math.Min(opening.Steps.Take(step).Count(each => each.Pan is not null), TitleCloseUps.Count - 1);
            _closeUpLasting = _closeUps.LastingOf(_closeUp, CardUpdates(opening));
            if (_closeUp == 0)
                _opened = 0;
            (title._floor ?? throw NotShown()).Visible = true;
            ShowCloseUp();
            return true;
        }

        /// <inheritdoc/>
        public override void StepCard() => _opened++;

        /// <summary>The card's words glow faintly and flicker, as on a screen in the dark lab.</summary>
        /// <inheritdoc/>
        public override void FlickerCard() =>
            (title._card ?? throw NotShown()).Modulate = new Color(1, 1, 1, title.Still ? 1 : _closeUps.CardFlickerLeast + _closeUps.CardFlickerSwing * CardFlicker(title._age));

        /// <summary>The intro's typewriter is heard where the theme is the opening's music, which has none of its own.</summary>
        /// <inheritdoc/>
        public override void LetterTyped()
        {
            if (OnTheTheme)
                title.Session.Sounds.Request(TypingSound(), channel: "text");
        }

        /// <summary>The glow: the words again behind them, blurred soft and dim, so it lies about the letters as light and leaves them sharp.</summary>
        /// <inheritdoc/>
        public override void GlowCard(Node2D shown, LetterFont font, string text, int typed, Vector2 at)
        {
            var glow = new CanvasGroup { Name = "Glow", FitMargin = _closeUps.CardGlowReach, Material = CardGlowMaterial };
            glow.AddChild(new PixelText { Font = font, Text = text, VisibleCharacters = typed, Position = at });
            shown.AddChild(glow);
        }

        /// <inheritdoc/>
        public override bool StepCloseUp()
        {
            _opened++;
            if (_closeUp == 0 && _opened == 1)
                PlayOwn(StirChannel, TitleEntrance.StirPath);
            if (_closeUp == 0 && _opened == (int)(_closeUps.VentsAt * TitleEntrance.UpdatesPerSecond))
                PlayOwn(VentChannel, TitleEntrance.VentPath);
            if (++title._age >= _closeUpLasting)
                title.Begin(title._step + 1);
            else if (_closeUp == 1 && MonitorSoundAt(title._age) is (string channel, string sound))
            {
                PlayOwn(channel, sound);
                ShowCloseUp();
            }
            else
                ShowCloseUp();
            return true;
        }
    }
}
