using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// A scene of the game played for real within the page (<see cref="LiveScene"/>), as the settings have it now: a second game
/// beside the one the menus are of, begun once the cursor has rested on a setting it shows. With REDUCED MOTION on, one
/// that tells it standing still is shown so (<see cref="LiveScene.TellsStill"/>), and any other told in words
/// (<see cref="Plays"/>). Nothing pressed reaches it, nothing of it is heard and it saves nothing. It stays, still, while the
/// cursor is on other settings, and is let go some seconds after. The page it is on steps it, in the update of the mode in
/// control, and its looks are drawn with the game's (<see cref="GameSession.Within"/>): so a failure of a mod is told in its
/// place, the mod, the file and the line, and any other failure ends the program as one of the game's does.
/// </summary>
internal sealed partial class ModernLiveRoom : Control, Engine.Core.ITakes<ShownSettings>, Engine.Core.ITakes<SceneLibrary>
{
    /// <summary>The session's looks shown as the player's settings have them, handed as this is made.</summary>
    private ShownSettings _shownSettings = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ShownSettings>.Take(ShownSettings service) => _shownSettings = service;

    /// <summary>The session's library the menus' scenes are played from, handed as this is made.</summary>
    private SceneLibrary _scenes = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<SceneLibrary>.Take(SceneLibrary service) => _scenes = service;

    /// <summary>The updates the cursor rests before the scene is begun, those it takes to show or go, and those it is kept unseen.</summary>
    private const int Rests = 10, Shows = 12, Kept = 600;

    /// <summary>The updates a message of it is up for before it is put away.</summary>
    private const int MessageStays = 150;

    private readonly GameSession _session;
    private readonly ShaderMaterial _drawn;
    /// <summary>The scenes a mod's failure stopped, with what is wrong; forgotten as the mods change.</summary>
    private readonly Dictionary<LiveScene, ModFailure> _failed = [];

    /// <summary>What is wrong with the mod of the scene shown, in its place.</summary>
    private readonly Label _told;
    private LiveScene? _scene;
    private DemoGame? _game;
    private GamePicture? _picture;
    private GameSession? _played;
    private Vector2 _corner;
    private int _rested, _unseen, _shown, _message;
    private bool _mayFlash;

    /// <summary>The changes of the player's mods, and of what is laid over the assets, that what is played was begun after.</summary>
    private (int Changes, int Layings) _begunAfter;

    /// <summary>Whether it is played behind a page's words, over the whole display and darkened for them, and not in a frame on it.</summary>
    private readonly bool _behind;

    /// <summary>How long the cursor rests first behind a page, where it may be only passing.</summary>
    private const int RestsBehind = 20;

    /// <summary>For one played behind a page: how far across the display Samus is shown, as a share of its width.</summary>
    public float StandsAt { get; set; } = 0.5f;

    /// <summary>For one played behind a page: how far across the display the page's words reach, as a share of its width, dark up to there.</summary>
    public float WordsEnd { get; set; }

    /// <summary>Whether it tells of a mod's failure in the scene's place.</summary>
    public bool Tells => _told.Visible;

    /// <summary>How far it has come up: 0 not at all, 1 wholly.</summary>
    public float Shown => _shown / (float)Shows;

    /// <summary>How far to the right of its place on the display the picture is drawn, for Samus to be where she is to stand.</summary>
    private float _aside;

    /// <summary>
    /// How far one played behind a page has come to be all that is seen, as a saved game is gone into: 0 not at all, 1
    /// wholly, no darkness on it and Samus where play has her.
    /// </summary>
    public float Cleared
    {
        get => _cleared;
        set
        {
            if (_cleared == value)
                return;
            _cleared = value;
            QueueRedraw();
        }
    }

    private float _cleared;

    /// <summary>What of the game played within is told whether a mod is shown, handed by that game's session as it is made.</summary>
    private sealed class PlayedServices : Engine.Core.ITakes<HudStyles>, Engine.Core.ITakes<Schemes.SamusSchemes>
    {
        /// <summary>The styles of the HUD of the game played within.</summary>
        public HudStyles Styles { get; private set; } = null!;

        /// <summary>The control schemes of the game played within.</summary>
        public Schemes.SamusSchemes Schemes { get; private set; } = null!;

        /// <inheritdoc/>
        public void Take(HudStyles service) => Styles = service;

        /// <inheritdoc/>
        public void Take(Schemes.SamusSchemes service) => Schemes = service;
    }

    public ModernLiveRoom(GameSession session, bool behind = false)
    {
        _behind = behind;
        Name = "LiveRoom";
        _session = session;
        session.Hand(this);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = behind;
        _drawn = new ShaderMaterial { Shader = KeptShaders.Of(behind ? Darkened : Framed) };
        Material = _drawn;
        ModernTheme theme = ModernTheme.Now;
        _told = new Label
        {
            Name = "Told", Visible = false, MouseFilter = MouseFilterEnum.Ignore, ClipText = true, AutowrapMode = TextServer.AutowrapMode.WordSmart,
            VerticalAlignment = VerticalAlignment.Center, TextureFilter = TextureFilterEnum.Linear,
            LabelSettings = new LabelSettings { Font = theme.Regular, FontSize = ToldSize, FontColor = theme.Warning, LineSpacing = -3 },
        };
        AddChild(_told);
    }

    /// <summary>The size of the words that tell of a failure, and how far they stand in from the frame's edge.</summary>
    private const int ToldSize = 7, ToldInset = 5;

    /// <summary>The scene it plays. Another is begun in its place once the cursor has rested again.</summary>
    public LiveScene? Scene
    {
        get => _scene;
        set
        {
            if (ReferenceEquals(_scene, value))
                return;
            (_scene, _rested, _shown, _mayFlash) = (value, 0, _behind ? _shown : 0, false);
            TextureFilter = _behind || value?.ShowsHud == true ? TextureFilterEnum.Linear : TextureFilterEnum.Nearest;
        }
    }

    /// <summary>The preset of the filter it is shown through, at the size of the player's own game's pixels, so that it looks as it does over that; none for as it is.</summary>
    public string? Filter
    {
        get => _filter;
        set
        {
            if (_filter == value)
                return;
            (_filter, _filterRested) = (value, 0);
            LetFilterGo();
        }
    }

    private string? _filter;

    /// <summary>For how many updates that filter has been asked for, up to when it is made: one passed on the way down a list is not.</summary>
    private int _filterRested;

    /// <summary>How long that is.</summary>
    private const int FilterRests = 20;

    /// <summary>What draws the picture through the filter, once it is made, with what the filter was last fitted to; none until then, and for one that cannot be used.</summary>
    private SubViewport? _filtered;
    private Engine.Filters.RetroArchFilter? _drawnThrough;
    private (Vector2I Size, int Scale) _filterFitted;

    /// <summary>Whether the filter asked for cannot be used, which is said in the scene's place.</summary>
    private bool _unusable;

    private void LetFilterGo()
    {
        if (_filtered is not null || _unusable)
            QueueRedraw();
        if (_filtered is not null)
            _shownSettings.Previewed = null;
        _filtered?.QueueFree();
        (_filtered, _drawnThrough, _filterFitted, _unusable) = (null, null, default, false);
    }

    /// <summary>Makes the filter asked for, once it has been for long enough, and fits it to the picture, <paramref name="size"/> of the game's pixels at <paramref name="scale"/>.</summary>
    private void DrawThroughFilter(GamePicture picture, Vector2I size, int scale)
    {
        if (_filter is not { } preset || _unusable || (_drawnThrough is null && ++_filterRested < FilterRests))
            return;
        if (_drawnThrough is null)
        {
            ShownSettings settings = _shownSettings;
            _drawnThrough = settings.Read(_session, preset, out _);
            _unusable = _drawnThrough is null;
            QueueRedraw();
            if (_drawnThrough is null)
                return;
            settings.Previewed = preset;
            _filtered = new SubViewport { Name = "Filtered", Disable3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
            _filtered.AddChild(_drawnThrough);
            AddChild(_filtered);
        }

        // As many of the display's pixels as it is shown in, each one of the filter's own.
        _filtered!.Size = (Vector2I)Pixels.Round();
        if (_filterFitted == (size, scale))
            return;
        _filterFitted = (size, scale);
        _drawnThrough.Scale = new Vector2(scale, scale);
        _drawnThrough.Show(picture.GetTexture(), size, scale);
    }

    /// <summary>Whether <paramref name="scene"/> is shown here now: played, or told of where its mod failed.</summary>
    public bool Plays(LiveScene? scene) => scene is not null && (FailureOf(scene) is not null || Allowed || scene.TellsStill);

    /// <summary>What went wrong in a mod that stopped <paramref name="scene"/>, or keeps it from being played at all; null for none.</summary>
    internal ModFailure? FailureOf(LiveScene scene) => scene.Failure ?? _failed.GetValueOrDefault(scene);

    /// <summary>Whether every scene can be played: not with REDUCED MOTION on.</summary>
    public bool Allowed => !new PlayerSettings(_session.Configuration).ReducedMotion;

    /// <summary>The game played in it; none before the cursor has rested, or once it is let go.</summary>
    internal GameSession? Played => _played;

    /// <summary>What is played ends with it: its player, if in no room, is freed with it, as the game's own is with its loop.</summary>
    public override void _Notification(int what)
    {
        if (what == NotificationPredelete && _filtered is not null)
            _shownSettings.Previewed = null;
        if (what == NotificationPredelete && _played is { } played)
        {
            _session.Within.Remove(played);
            played.LetPlayerGo();
        }
    }

    /// <summary>Plays one update of it, for the page it is on.</summary>
    public void Step()
    {
        StepScene();
        if (_played is not { } played)
            return;
        // Its looks are drawn while it is seen.
        _session.Within.Remove(played);
        if (_shown > 0 && IsVisibleInTree())
            _session.Within.Add(played);
    }

    private void StepScene()
    {
        TakeUpChanges();
        ModFailure? failure = _scene is { } shown ? FailureOf(shown) : null;
        Tell(failure);
        if (failure is null && _unusable)
            TellUnusable();
        if (failure is not null)
        {
            End();
            return;
        }

        if (_behind && _shown > 0 && !ReferenceEquals(_game?.Scene, _scene))
        {
            // The one left goes before another is begun.
            _shown = Math.Max(0, _shown - 2);
            return;
        }

        bool plays = Plays(_scene);
        if (!plays || _scene is not { } scene || !IsVisibleInTree() || Size.Y <= 0)
        {
            (_rested, _mayFlash) = (0, false);
            // With nothing chosen that is played, what was is kept a while too, as the cursor may come straight back.
            if ((_scene is not null && !plays) || ++_unseen > Kept)
                End();
            else if (_picture is not null)
                _picture.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
            return;
        }

        _unseen = 0;
        if (!ReferenceEquals(_game?.Scene, scene) && ++_rested < (_behind ? RestsBehind : Rests))
            return;
        try
        {
            Turn(scene);
            Play(scene, _played!, _picture!);
        }
        catch (ContentException exception) when (FailureIn(scene, exception) is { } wrong)
        {
            GD.PrintErr($"The scene \"{scene.Name}\" stops at a failure of the mod \"{wrong.Mod}\": {exception}");
            Fail(scene, wrong);
            return;
        }

        if (_played is { Mode: SceneFailed stopped })
            Fail(scene, stopped.Failure);
    }

    /// <summary>The failure of the mod whose scene <paramref name="scene"/> is that <paramref name="exception"/> is, where it is of the scene's own data; null for one of anything else.</summary>
    private ModFailure? FailureIn(LiveScene scene, ContentException exception) =>
        scene.Mod is { } mod && exception.File == scene.Name ? new ModFailure(mod, (scene.Among ?? _session.Mods).Find(mod).Manifest.Name, ModPreviews.File, 0, exception.Problem) : null;

    /// <summary>Plays <paramref name="scene"/> no more, for <paramref name="failure"/>, which is told in its place.</summary>
    private void Fail(LiveScene scene, ModFailure failure)
    {
        _failed[scene] = failure;
        End();
        Tell(failure);
    }

    /// <summary>Says what <paramref name="failure"/> is in the scene's place, or beside the page's words for one played behind them; nothing for none.</summary>
    private void Tell(ModFailure? failure)
    {
        _told.Visible = failure is not null;
        if (failure is null)
            return;
        _told.Text = string.Join('\n', ModFailureMode.Wrong(_session.Text, failure, static words => words, "menus_mod_failed_line"));
        Rect2 place = _behind ? new Rect2(Size.X * (WordsEnd + 0.08f), Size.Y * 0.3f, Size.X * (0.92f - WordsEnd), Size.Y * 0.4f) : new Rect2(Vector2.Zero, Size);
        (_told.Position, _told.Size) = (place.Position + new Vector2(ToldInset, ToldInset), place.Size - 2 * new Vector2(ToldInset, ToldInset));
    }

    /// <summary>Says in the scene's place that the filter cannot be used, as the Filter page says it of the one chosen.</summary>
    private void TellUnusable()
    {
        (_told.Visible, _told.Text) = (true, ModernWords.Cased(_session.Text.Get("menu_cant_use")));
        (_told.Position, _told.Size) = (new Vector2(ToldInset, ToldInset), Size - 2 * new Vector2(ToldInset, ToldInset));
    }

    /// <summary>
    /// Where the player's mods or what is laid over the assets have changed, a setting's scene is begun again, as it is played
    /// with both, and one that failed may be played now. A mod's own scene has neither, and goes on.
    /// </summary>
    private void TakeUpChanges()
    {
        (int, int) now = (_session.Mods.Changes, _session.Content.Layings);
        if (_begunAfter == now)
            return;
        _begunAfter = now;
        _failed.Clear();
        if (_game?.Scene is not { Mod: null })
            return;
        _rested = 0;
        End();
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (!IsVisibleInTree())
            return;
        _drawn.SetShaderParameter("shown", _unusable ? 0 : _shown / (float)Shows);
        if (_behind)
        {
            _drawn.SetShaderParameter("cleared", Cleared);
            _drawn.SetShaderParameter("words", WordsEnd);
            _drawn.SetShaderParameter("size", Size);
            return;
        }

        _drawn.SetShaderParameter("size", Size);

        // Every HUD but the cartridge's is a picture of its own, laid over the game's.
        Texture2D? hud = _played is { } played && _scene?.ShowsHud == true ? played.Definition.ShownOverPicture(played) : null;
        _drawn.SetShaderParameter("over", hud!);
        _drawn.SetShaderParameter("has_over", hud is not null);
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        var all = new Rect2(Vector2.Zero, Size);
        if (_picture is null && _behind)
            return;
        if (_picture is null)
            DrawRect(all, Colors.Black);
        else if (_filtered is not null)
            DrawTextureRect(_filtered.GetTexture(), all, tile: false);
        else
            DrawTextureRect(_picture.GetTexture(), all with { Position = new Vector2(_aside * (1 - Mathf.SmoothStep(0, 1, Cleared)), 0) }, tile: false);
    }

    /// <summary>Has <paramref name="scene"/> be what is played: in the game begun already where it can take it up, or in one begun now.</summary>
    private void Turn(LiveScene scene)
    {
        if (ReferenceEquals(_game?.Scene, scene))
            return;
        if (_played?.Mode is AttractDemoMode playing && scene.Mod is null && _game?.Scene?.Mod is null)
        {
            _game!.Scene = scene;
            playing.StartAgain();
            return;
        }

        End();
        ContentLibrary content = scene.Mod is null ? _scenes.For(_session) : _session.Content.WithNothingLaid();
        _game = DemoGame.Of(_session, content, scene);
        _picture = new GamePicture { Name = "LivePicture" };
        AddChild(_picture);

        // Nothing is written to its saves: a scene saves no game. They are not the player's all the same.
        var saves = new SaveFile(Path.Combine(OS.GetTempDir(), "rebirth-live-room"), _game.SaveSlots);
        _played = scene.Mod is { } mod
            ? new GameSession(_game, _picture, content, (scene.Among ?? _session.Mods).Alone(mod), saves, _session.Options)
            : new GameSession(_game, _picture, content, _session.Mods, saves, _session.Options, _session.WorldIndex);
        var played = new PlayedServices();
        _played.Hand(played);
        played.Styles.ShowsMods = played.Schemes.ShowsMods = scene.Mod is not null;
        QueueRedraw();
    }

    private void End()
    {
        LetFilterGo();
        if (_picture is null)
            return;
        if (_played is { } played)
        {
            _session.Within.Remove(played);
            played.LetPlayerGo();
        }

        _picture.QueueFree();
        (_played, _picture, _game, _shown) = (null, null, null, 0);
        QueueRedraw();
    }

    /// <summary>
    /// Plays an update of it, with the settings as they are, which a scene's held last picture would not take up. It goes
    /// dark between one showing and the next. One that would flash keeps still at its first picture
    /// (<see cref="LiveScene.Flashes"/>), and so does any with REDUCED MOTION on.
    /// </summary>
    private void Play(LiveScene scene, GameSession played, GamePicture picture)
    {
        _mayFlash |= !scene.Flashes(_session.Configuration);
        AttractDemoMode? demo = played.Mode as AttractDemoMode ?? played.Mode.Keeps as AttractDemoMode;
        if ((_mayFlash && Allowed) || _shown == 0 || demo is not { Shows: true })
        {
            _message = played.Mode is MessageBoxMode ? _message + 1 : 0;
            played.Step(_message > MessageStays ? new GameInput([GameAction.Confirm], []) : GameInput.None);
        }

        ShownSettings.Apply(played);
        _ = played.Sounds.TakeAccepted();
        demo = played.Mode as AttractDemoMode ?? played.Mode.Keeps as AttractDemoMode;
        if (demo is not { Shows: true })
        {
            _shown = 0;
            picture.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
            return;
        }

        if (_behind || scene.ShowsHud)
            ShowWhole(played, picture);
        if (_behind && _shown == 0)
        {
            float stands = (played.Player.GlobalPosition.X + played.Shown.Margin.X) / played.Shown.Size.X;
            _aside = Math.Clamp(StandsAt - stands, 0, 0.4f) * Size.X;
            QueueRedraw();
        }
        if (!_behind && !scene.ShowsHud)
            Follow(scene, played, picture);
        _shown = Math.Clamp(_shown + (demo.IsLeftFor(Shows) ? -1 : 1), 1, Shows);
    }

    /// <summary>The pixels of the display its picture is shown in.</summary>
    private Vector2 Pixels => (ModernMap.ToPixels(this) * new Rect2(Vector2.Zero, Size)).Size;

    /// <summary>Shows the whole of the game's display, as wide as there is room for, drawn no smaller than it is shown.</summary>
    private void ShowWhole(GameSession played, GamePicture picture)
    {
        Vector2I standard = GameSession.StandardScreen;
        Vector2 pixels = Pixels;
        var size = new Vector2I(Math.Max(standard.X, Mathf.RoundToInt(standard.Y * pixels.X / pixels.Y / 2) * 2), standard.Y);
        if (played.Shown.Size != size)
            played.Shown.Resize(size);
        picture.Fit(size, Math.Max(1, Mathf.CeilToInt(pixels.Y / size.Y)), played.Shown.Margin);
    }

    /// <summary>
    /// Fits the picture to where it shows, each of the game's pixels a whole number of the display's and smaller than the
    /// page's own, and keeps Samus in it.
    /// </summary>
    private void Follow(LiveScene scene, GameSession played, GamePicture picture)
    {
        Vector2 pixels = Pixels;
        int scale = _filter is null ? Math.Max(1, Mathf.RoundToInt(pixels.Y / Size.Y * scene.Near)) : GameLoop.ScaleFor(GetWindow().Size, GameSession.StandardScreen);
        var size = new Vector2I(Mathf.CeilToInt(pixels.X / scale), Mathf.CeilToInt(pixels.Y / scale));
        if (played.Shown.Size != GameSession.StandardScreen)
            played.Shown.Resize(GameSession.StandardScreen);
        Vector2 to = (played.Player.GlobalPosition - (Vector2)size / 2).Clamp(Vector2.Zero, (GameSession.StandardScreen - size).Max(Vector2I.Zero));
        _corner = _shown == 0 || _corner.DistanceTo(to) > 64 ? to : _corner.Lerp(to, 0.2f);
        picture.Fit(size, scale, -(_corner * scale).Round() / scale);
        DrawThroughFilter(picture, size, scale);
    }

    /// <summary>Behind a page: darkest under the words at its left, its top and its foot.</summary>
    private const string Darkened = """
        shader_type canvas_item;
        uniform float shown = 0.0;
        uniform float cleared = 0.0;
        uniform float words = 0.5;
        uniform vec2 size = vec2(398.0, 224.0);
        varying vec2 at;

        void vertex() {
            at = VERTEX / size;
        }

        void fragment() {
            // As dark as it gets behind the whole of the words at the top and at the foot, for them to be read over snow.
            float edge = min(smoothstep(0.11, 0.32, at.y), smoothstep(0.9, 0.7, at.y));
            float light = mix(0.0, 1.0, smoothstep(words - 0.07, words + 0.2, at.x)) * mix(0.25, 1.0, edge);
            // The side it is still away from as it comes to fill the display, which would cross it as a hard line.
            float side = mix(1.0, smoothstep(0.0, 0.35, UV.x), clamp((at.x - UV.x) / 0.04, 0.0, 1.0));
            COLOR = vec4(texture(TEXTURE, UV).rgb * mix(light, side, cleared), COLOR.a * shown);
        }
        """;

    private const string Framed = """
        shader_type canvas_item;
        uniform vec2 size = vec2(117.0, 39.0);
        uniform float shown = 0.0;
        uniform sampler2D over : filter_linear;
        uniform bool has_over = false;
        // The frame's own: a game just begun has no picture yet, and is clear.
        varying float solid;

        void vertex() {
            solid = COLOR.a;
        }

        void fragment() {
            vec2 q = abs((UV - 0.5) * size) - size * 0.5 + 4.0;
            float frame = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - 4.0, line = fwidth(UV.y) * size.y;
            vec3 game = texture(TEXTURE, UV).rgb;
            if (has_over) {
                vec4 laid = texture(over, UV);
                game = mix(game, laid.rgb, laid.a);
            }
            vec3 c = mix(mix(vec3(0.02, 0.02, 0.03), game, shown), vec3(0.48, 0.40, 0.36), 0.55 * smoothstep(-0.6 - line, -0.6, frame));
            COLOR = vec4(c, solid * smoothstep(line * 0.5, -line * 0.5, frame));
        }
        """;
}
