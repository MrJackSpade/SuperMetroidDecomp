using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;
using Engine.Values;

namespace Game;

/// <summary>
/// The light's flair, by her data ("flair" in "suit_light"), which the cartridge has not: in place of the
/// light's look, she walks to where the light puts her and turns to face the screen; the item she took comes back out
/// of her and rises over her, glowing, and comes apart as the suit leaves it piece by piece for her, its last pieces
/// closing the suit on her in a burst of light; once she is let go her outline pulses in the suit's colour. It changes nothing of play: the light runs on unseen and lets her go as ever.
/// </summary>
/// <remarks>
/// <para>
/// Each piece is her picture cut to its part of her. Until the light shows the suit on her she is drawn in the old
/// suit, and a piece that has come is drawn over her in the new one; from then she is drawn in the new suit, and a
/// piece yet to come is drawn over her in the old one. So the pieces go on at their own pace, whenever the light
/// changes her colours.
/// </para>
/// <para>Every step of it is counted in her updates, so it plays the same however fast the screen is drawn.</para>
/// </remarks>
public partial class SamusSuitLight
{
    /// <summary>A piece's picture drawn wholly in one colour, as strong as <c>strength</c>.</summary>
    private const string FlashCode = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform vec3 tint = vec3(1.0);
        uniform float strength = 0.0;
        void fragment() {
            COLOR = vec4(tint, texture(TEXTURE, UV).a * strength);
        }
        """;

    /// <summary>
    /// The item's picture, washed in <c>tint</c> as much as <c>glow</c>, its pixels gone in a scattered order as far
    /// as <c>gone</c>, those about to go lit in the tint.
    /// </summary>
    private const string ItemCode = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform vec3 tint = vec3(1.0);
        uniform float glow = 0.0;
        uniform float gone = 0.0;
        float hash(vec2 p) {
            return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
        }
        void fragment() {
            float order = hash(floor(UV / TEXTURE_PIXEL_SIZE));
            if (order < gone) {
                discard;
            }
            vec4 shown = texture(TEXTURE, UV);
            float edge = gone > 0.0 ? 1.0 - smoothstep(0.0, 0.15, order - gone) : 0.0;
            COLOR = vec4(mix(shown.rgb, tint, glow) + (tint * edge), shown.a);
        }
        """;

    /// <summary>Her picture again, added over her: a line of <c>outline</c>'s colour about her.</summary>
    private const string OutlineCode = """
        shader_type canvas_item;
        render_mode blend_add, unshaded;
        uniform vec3 outline = vec3(0.0);
        void fragment() {
            vec2 px = TEXTURE_PIXEL_SIZE;
            float here = step(0.5, texture(TEXTURE, UV).a);
            float near = step(0.5, max(
                max(texture(TEXTURE, UV + vec2(px.x, 0.0)).a, texture(TEXTURE, UV - vec2(px.x, 0.0)).a),
                max(texture(TEXTURE, UV + vec2(0.0, px.y)).a, texture(TEXTURE, UV - vec2(0.0, px.y)).a)));
            COLOR = vec4(outline * (1.0 - here) * near, 1.0);
        }
        """;

    /// <summary>
    /// The depth the flair is drawn at while the room is dimmed: in front of the room, as a pickup lies, so no tile
    /// hides the item or her, and the dim lies over every tile.
    /// </summary>
    private const int Over = RoomDepth.InFrontOfRoom;

    /// <summary>How far a piece leaving the item bows out from a straight line to its place, in pixels.</summary>
    private const float Bow = 18;

    private SuitFlairData? _flair;
    private readonly List<SuitPiece> _pieces = [];
    private Node2D? _sparks, _outline, _finale, _item, _halo, _dim;
    private ShaderMaterial? _outlineLook, _finaleLook, _itemLook;
    private Texture2D? _dot;
    private ActorVisual? _herPicture;
    private Texture2D? _itemPicture;

    /// <summary>Whether the flair is showing, from the light's beginning to its afterglow's end.</summary>
    private bool _flairShowing;

    /// <summary>Updates since the light began, and the update it went out on (-1 before).</summary>
    private int _flairUpdate, _wentOutAt = -1;

    /// <summary>The suit being put on, and the one she wore before; none before the flair first shows.</summary>
    private string _newSuit = "", _oldSuit = "";

    /// <summary>The middle of her picture where the light lies.</summary>
    private Vector2 _middle;

    /// <summary>Where she stood on her last update before the light, and how far from there she was put for it, in pixels.</summary>
    private Vector2 _stoodAt, _putBy;

    /// <summary>Whether she faced right on her last update before the light.</summary>
    private bool _facedRight;

    /// <summary>
    /// How many updates she is shown walking to where the light put her, hopping up at its end (none where she is put
    /// no higher than she stood), and walking, hopping and turning there.
    /// </summary>
    private int _walkFor, _hopFor, _arriving;

    /// <summary>What draws her, moved as she is shown walking; none before.</summary>
    private Node2D? _visual;

    /// <summary>The flair's suits' own colours, read from its data.</summary>
    private readonly Dictionary<string, Color> _glows = new(StringComparer.Ordinal);

    /// <summary>How many updates pass after the light goes out before an item's announcement held for the suit comes; none without a flair.</summary>
    public int MessageAfter => Math.Max(_flair?.MessageAfter ?? 0, 0);

    /// <summary>The flair's sounds, loaded as first heard.</summary>
    private readonly Dictionary<string, AudioStream> _flairSounds = new(StringComparer.Ordinal);

    /// <summary>Updates since she stood facing the screen where the light put her; nought or below before.</summary>
    private int Clock => _flairUpdate - _arriving;

    /// <summary>Her front view's picture in the old suit and in the new: the suits other than the power suit show her in another.</summary>
    private Texture2D? _oldPose, _newPose;

    /// <summary>Her whole picture in the old suit, laid over her until the last piece is on.</summary>
    private Node2D? _before;

    private PieceColours? _beforeColours;

    /// <summary>The new suit's colour.</summary>
    private Vector3 _newTint;

    /// <summary>
    /// Puts the flair away at once, where she leaves the light before it goes out: her picture shown where she is, and
    /// nothing of the flair left showing.
    /// </summary>
    public void EndFlair()
    {
        if (!_flairShowing)
            return;
        _flairShowing = false;
        if (_herPicture is { } hidden)
            hidden.Modulate = hidden.Modulate with { A = 1 };
        if (_visual is not null)
            _visual.Position = Vector2.Zero;
        foreach (SuitPiece piece in _pieces)
            piece.Hide();
        foreach (Node2D? layer in (Node2D?[])[_sparks, _outline, _finale, _item, _halo, _before, _dim])
        {
            if (layer is not null)
                layer.Visible = false;
        }
    }

    /// <summary>Reads the flair from the light's data; none leaves the cartridge's light alone.</summary>
    private void ReadFlair(SuitFlairData? flair)
    {
        _flair = flair;
        // Read again mid-light, as a mod's option is switched, she is given back as the light shows her.
        if (_herPicture is { } hidden)
            hidden.Modulate = hidden.Modulate with { A = 1 };
        if (_visual is not null)
            _visual.Position = Vector2.Zero;
        (_flairShowing, _oldSuit, _newSuit) = (false, "", "");
        _glows.Clear();
        _flairSounds.Clear();
        foreach (SuitPiece piece in _pieces)
            piece.Free();
        _pieces.Clear();
        foreach (Node2D? layer in (Node2D?[])[_sparks, _outline, _finale, _item, _halo, _before, _dim])
            layer?.QueueFree();
        (_sparks, _outline, _finale, _item, _halo, _before, _dim) = (null, null, null, null, null, null, null);
        if (flair is null)
            return;

        // The room is dimmed under all of it, its tiles in front of her too; her old suit is laid over her first, so
        // the pieces are drawn over it.
        _dim = Layer("Dim", Over, null);
        _dim.Draw += () => _dim.DrawRect(new Rect2(_middle - new Vector2(1024, 1024), new Vector2(2048, 2048)), Colors.Black);
        _before = Layer("Before", Over + 1, null);
        _before.Draw += () => DrawPose(_before, _oldPose);
        _beforeColours = new PieceColours(_before, () => _herPicture);

        for (int step = 0; step < flair.Order.Count; step++)
        {
            foreach (string name in flair.Order[step])
            {
                if (!flair.Pieces.TryGetValue(name, out List<int>? part) || part is not { Count: 4 })
                    throw new InvalidOperationException($"The suit's flair names a piece \"{name}\" it gives no [left, top, width, height] for.");
                _pieces.Add(new SuitPiece(this, step, new Rect2(part[0], part[1], part[2], part[3]), Look(FlashCode)));
            }
        }

        if (flair.HangsAt.Count is not (0 or 2))
            throw new InvalidOperationException("The suit's flair gives hangs_at as [across, down], or not at all.");
        foreach ((string suit, string glow) in flair.Glows)
        {
            _glows[suit] = Color.HtmlIsValid(glow)
                ? Color.FromHtml(glow)
                : throw new InvalidOperationException($"The suit's flair gives the suit \"{suit}\" the glow \"{glow}\", which is no colour.");
        }

        _dot ??= Soft([0, 0.2f, 1], [1, 0.45f, 0]);
        _sparks = Layer("Sparks", Over + 1, new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add });
        _sparks.Draw += DrawSparks;
        _halo = Layer("Halo", Over + 2, new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add });
        _halo.Draw += DrawHalo;
        _itemLook = Look(ItemCode);
        _item = Layer("Item", Over + 2, _itemLook);
        _item.Draw += DrawItem;
        _outlineLook = Look(OutlineCode);
        _outline = Layer("Outline", RoomDepth.Player + 1, _outlineLook);
        _outline.Draw += () => DrawHer(_outline);
        _finaleLook = Look(FlashCode);
        _finale = Layer("Finale", Over + 1, _finaleLook);
        _finale.Draw += () => DrawHer(_finale);
    }

    private Node2D Layer(string name, int depth, Material? look)
    {
        var layer = new Node2D { Name = name, LightMask = 0, ZAsRelative = false, ZIndex = depth, Material = look, Visible = false };
        AddChild(layer);
        return layer;
    }

    private static ShaderMaterial Look(string code) => new() { Shader = KeptShaders.Of(code) };

    /// <summary>A round picture of white fading out from its middle to its edge, as strong as <paramref name="strengths"/> at <paramref name="at"/>.</summary>
    private static GradientTexture2D Soft(float[] at, float[] strengths) => new()
    {
        Width = 64,
        Height = 64,
        Fill = GradientTexture2D.FillEnum.Radial,
        FillFrom = new Vector2(0.5f, 0.5f),
        FillTo = new Vector2(0.5f, 0),
        Gradient = new Gradient { Offsets = at, Colors = [.. strengths.Select(strength => new Color(1, 1, 1, strength))] },
    };

    /// <summary>Begins the flair with the light.</summary>
    private void BeginFlair() =>
        (_flairShowing, _flairUpdate, _wentOutAt, _newSuit, _oldSuit) = (_flair is not null, 0, -1, "", "");

    /// <summary>
    /// Shows her where she stood as the light begins, on the update she is put where it shows her: that update's own
    /// drawing of her is already past, so without this she is seen for one frame where she was put, before she sets out.
    /// </summary>
    public void PlaceFlair(Samus samus)
    {
        if (_flair is not { } flair || !_flairShowing || _flairUpdate != 0)
            return;
        _herPicture = samus.GetNodeOrNull<ActorVisual>("Visual/Picture");
        BeginWalk(samus, flair);
        Walk(samus, flair);
    }

    /// <summary>Moves the flair on by one of her updates, as the light was left by it, and has it drawn.</summary>
    private void ShowFlair(Samus samus, bool stepped)
    {
        if (_flair is not { } flair || !_flairShowing)
            return;
        if (!stepped && _stage.Current is not Done)
            return;

        _flairUpdate++;
        _herPicture = samus.GetNodeOrNull<ActorVisual>("Visual/Picture");
        if (_oldSuit.Length == 0)
            BeginWalk(samus, flair);
        Walk(samus, flair);
        _middle = _herPicture is { } picture ? ToLocal(picture.GetGlobalTransform() * picture.ShownMiddle) : Vector2.Zero;
        if (_oldSuit.Length == 0)
        {
            // She still shows the suit she wore as the light begins: the pieces are given both suits' colours, and the
            // item she took is found, to be drawn coming out of her.
            (_oldSuit, _newSuit) = (samus.SuitWorn, samus.SuitOnceShown);
            foreach (SuitPiece piece in _pieces)
                samus.Colours.ShowColouringOn(samus.Colours.SuitOf(_newSuit), piece.Colours);
            samus.Colours.ShowColouringOn(samus.Colours.SuitOf(_oldSuit), _beforeColours!);
            (_oldPose, _newPose) = (Pose(samus, _oldSuit), Pose(samus, _newSuit));
            _newTint = Tint(_glows.TryGetValue(_newSuit, out Color glow) ? glow : samus.Colours.Tint(samus.Colours.SuitOf(_newSuit)) ?? Colors.White);
            _itemPicture = samus.SuitItemPicture;
        }

        if (_stage.Current is Done && _wentOutAt < 0)
            _wentOutAt = _flairUpdate;
        if (_wentOutAt >= 0 && _flairUpdate - _wentOutAt >= flair.Afterglow.Count * flair.AfterglowEvery)
            _flairShowing = false;

        int lightMask = _herPicture?.LightMask ?? 0;
        foreach (SuitPiece piece in _pieces)
            piece.Show(flair, Progress(flair, piece.Step), lightMask);
        _before!.Visible = _flairShowing && Clock > 0 && !Closed(flair) && FinaleAt(flair) < 0;
        _before.LightMask = lightMask;

        // While her old suit is laid over her, her own picture is hidden: the light changes it to the new suit's
        // shape partway, whose shoulders reach past the old suit's and would show around it before their pieces come.
        if (_herPicture is { } herPicture)
            herPicture.Modulate = herPicture.Modulate with { A = _before.Visible ? 0 : 1 };
        _before.QueueRedraw();
        ShowItem(flair);
        _sparks!.Visible = _flairShowing && Clock > 0;
        _sparks.QueueRedraw();
        _halo!.Visible = _sparks.Visible && !Closed(flair);
        _halo.QueueRedraw();
        ShowDim(flair);
        ShowFinale(flair);
        ShowAfterglow(flair);
        Sound(samus, flair);
    }

    /// <summary>
    /// The flair's sounds, heard by no flow of play: one as the item rises, and one as each step's pieces come on her,
    /// each step's higher than the one before, the last step's its own.
    /// </summary>
    private void Sound(Samus samus, SuitFlairData flair)
    {
        if (Closed(flair))
            return;
        if (Clock == 1)
            Play(samus, "suit_light_rise", flair.RiseSound, 1);
        for (int step = 0; step < flair.Order.Count; step++)
        {
            if (Progress(flair, step).On != 0)
                continue;
            bool last = step == flair.Order.Count - 1;
            string sound = last && flair.FinaleSound.Length > 0 ? flair.FinaleSound : flair.PieceSound;
            Play(samus, last ? "suit_light_finale" : "suit_light_piece_" + (step % 2), sound, 1 + (step * flair.PieceRise));
        }
    }

    private void Play(Samus samus, string channel, string sound, float pitch)
    {
        if (sound.Length == 0)
            return;
        GameSession session = samus.Room.Session;
        if (!_flairSounds.TryGetValue(sound, out AudioStream? stream))
            _flairSounds[sound] = stream = session.Content.LoadSound($"{session.Definition.SoundFolder}/{sound}.ogg");
        session.Sounds.PlayMade(channel, stream, pitch: Math.Max(pitch, 0.1f));
    }

    private static Vector3 Tint(Color colour) => new(colour.R, colour.G, colour.B);

    /// <summary>Where she is, in whole pixels.</summary>
    private static Vector2 Place(Samus samus) => new(samus.Position.X.Whole, samus.Position.Y.Whole);

    /// <summary>Keeps where she stands and the way she faces while no light is showing, to walk her from there once one begins.</summary>
    private void Watch(Samus samus)
    {
        if (_flair is not null && !_flairShowing)
            (_stoodAt, _facedRight) = (Place(samus), samus.Facing == Facing.Right);
    }

    /// <summary>How far she is to be shown walking, and for how long: at her pace, quicker from further away.</summary>
    private void BeginWalk(Samus samus, SuitFlairData flair)
    {
        // Laid over another state (a crystal flash) she is not shown walking: she is put there as the cartridge puts her.
        _putBy = _stoodAt == default || samus.Covered is not null ? Vector2.Zero : _stoodAt - Place(samus);
        float far = MathF.Abs(_putBy.X);
        _walkFor = far < 1 ? 0 : Math.Min((int)MathF.Ceiling(far / Math.Max(flair.WalkSpeed, 0.1f)), Math.Max(flair.WalkMost, 1));
        _hopFor = _putBy.Y > 2 ? flair.Hop : 0;
        _arriving = _walkFor + _hopFor + (_walkFor + _hopFor > 0 ? flair.Turn : 0);
        if (_putBy.X <= -1 || _putBy.X >= 1)
            _facedRight = _putBy.X < 0;
    }

    /// <summary>
    /// Shows her walking from where she stood to where the light put her, which the cartridge does at once, then
    /// turning to face the screen: her picture alone is moved and changed, she being where she was put all along.
    /// </summary>
    private void Walk(Samus samus, SuitFlairData flair)
    {
        // She walks across on the ground she stood on, and hops up the rest of the way where she is put higher.
        int moving = _walkFor + _hopFor;
        float across = moving == 0 ? 1 : Math.Min(1, _flairUpdate / (float)moving);
        float hopped = _hopFor == 0 ? 1 : Math.Clamp((_flairUpdate - _walkFor) / (float)_hopFor, 0, 1);
        float lift = _hopFor == 0 ? 0 : flair.HopHeight * MathF.Sin(MathF.PI * hopped);
        _visual ??= samus.GetNodeOrNull<Node2D>("Visual");
        if (_visual is not null && _flairUpdate <= moving + 1)
            _visual.Position = _flairUpdate < moving ? new Vector2(_putBy.X * (1 - across), (_putBy.Y * (1 - Ease(hopped))) - lift) : Vector2.Zero;
        if (_herPicture is not { } picture || _flairUpdate > _arriving)
            return;

        // Walking she shows her stride's pictures in turn; hopping, her jump's first picture; turning, the picture
        // halfway through her turn about.
        string side = _facedRight ? "right" : "left";
        TimelineStep? shown = null;
        if (_flairUpdate <= _walkFor && samus.Timelines.Has("running_" + side))
        {
            IReadOnlyList<TimelineStep> strides = samus.Timelines.Get("running_" + side).Steps;
            shown = strides[(_flairUpdate / Math.Max(flair.Stride, 1)) % strides.Count];
        }
        else if (_flairUpdate <= moving && samus.Timelines.Has("jumping_" + side))
        {
            shown = samus.Timelines.Get("jumping_" + side).Steps[0];
        }
        else if (_flairUpdate > moving && samus.Timelines.Has("turning_" + (_facedRight ? "left" : "right")))
        {
            IReadOnlyList<TimelineStep> turn = samus.Timelines.Get("turning_" + (_facedRight ? "left" : "right")).Steps;
            shown = turn[turn.Count / 2];
        }

        if (shown is not null)
        {
            picture.Show(shown);
            samus.Colours.ShowOn(picture);
        }
    }

    /// <summary>The picture of her front view in <paramref name="suit"/>, as her look while she takes it up shows it; none where she has no such look.</summary>
    private static Texture2D? Pose(Samus samus, string suit)
    {
        string look = SamusLooks.Of(samus), suited = look + "_suited";
        string name = suit != "power" && samus.Timelines.Has(suited) ? suited : look;
        return samus.Timelines.Has(name) && samus.Timelines.Get(name).Steps is [{ } first, ..]
            ? samus.Room.PlainContent.LoadTexture(first.Picture)
            : null;
    }

    /// <summary>Draws <paramref name="pose"/> on <paramref name="on"/> where her picture lies, at the place of <paramref name="on"/>.</summary>
    private void DrawPose(Node2D on, Texture2D? pose)
    {
        if (_herPicture is { } picture && pose is not null && _flairShowing)
            picture.DrawOverPicture(on, pose, on.GetGlobalTransform().AffineInverse() * picture.GetGlobalTransform());
    }

    /// <summary>Draws <paramref name="pose"/> on <paramref name="on"/> with the middle of her picture at its own place.</summary>
    private void DrawPoseAboutMiddle(Node2D on, Texture2D? pose)
    {
        if (_herPicture is { } picture && pose is not null && _flairShowing)
            picture.DrawOverPicture(on, pose, new Transform2D(0, -picture.ShownMiddle));
    }

    /// <summary>
    /// How far the pieces of <paramref name="step"/> have come, nought before they set out and one once they are on her,
    /// and how many updates they have been on her (below nought before).
    /// </summary>
    private (float Come, int On) Progress(SuitFlairData flair, int step)
    {
        bool last = step == flair.Order.Count - 1;
        int setOut = flair.Lead + (step * flair.Every) + (last ? flair.FinalePause : 0), travel = last ? flair.FinaleTravel : flair.Travel;
        return (Math.Clamp((Clock - setOut) / (float)Math.Max(travel, 1), 0, 1), Clock - setOut - travel);
    }

    /// <summary>How much of the item has come apart, nought to one: each step's share goes as its pieces set out.</summary>
    private float Gone(SuitFlairData flair)
    {
        int steps = flair.Order.Count;
        float gone = 0;
        for (int step = 0; step < steps; step++)
            gone += Math.Min(1, Progress(flair, step).Come * 3);
        return steps == 0 ? 0 : gone / steps;
    }

    /// <summary>How far the item has risen out of her, nought to one.</summary>
    private float Risen(SuitFlairData flair) => Math.Clamp(Clock / (float)Math.Max(flair.Rise, 1), 0, 1);

    /// <summary>Where the item is now: rising out of her middle to its place over her, bobbing once there.</summary>
    private Vector2 ItemAt(SuitFlairData flair)
    {
        float risen = Ease(Risen(flair));
        return _middle + (HangsAt(flair) * risen) + new Vector2(0, risen * 1.5f * MathF.Sin(Clock * 0.12f));
    }

    /// <summary>How large the item is drawn: growing out of her from nothing as it rises.</summary>
    private float ItemSize(SuitFlairData flair) => Ease(Math.Min(1, Risen(flair) * 1.6f));

    private void ShowItem(SuitFlairData flair)
    {
        float gone = Gone(flair);
        Vector3 tint = _newTint;
        float risen = Risen(flair);
        _itemLook!.SetShaderParameter("tint", tint);
        _itemLook.SetShaderParameter("glow", 0.5f * risen * (0.8f + (0.2f * MathF.Sin(Clock * 0.3f))));
        _itemLook.SetShaderParameter("gone", gone);
        _item!.Visible = _flairShowing && Clock > 0 && !Closed(flair) && _itemPicture is not null && gone < 1;
        _item.QueueRedraw();
    }

    /// <summary>Draws the item's picture with its middle where the item is now, at its size now.</summary>
    private void DrawItem()
    {
        if (_flair is { } flair && _itemPicture is { } item)
        {
            Vector2 size = item.GetSize() * ItemSize(flair);
            _item!.DrawTextureRect(item, new Rect2(ItemAt(flair) - (size / 2), size), tile: false);
        }
    }

    /// <summary>
    /// Whether the suit is on her: the last pieces' burst over, or the light gone out first, which lets her go and so
    /// ends whatever of the pieces is still to come.
    /// </summary>
    private bool Closed(SuitFlairData flair) => _wentOutAt >= 0 || FinaleAt(flair) >= 1;

    /// <summary>How far the burst as the last pieces come on has gone, nought to one; below nought before it and from one after.</summary>
    private float FinaleAt(SuitFlairData flair) => flair.Order.Count == 0
        ? -1
        : Progress(flair, flair.Order.Count - 1).On / (float)Math.Max(flair.FinaleUpdates, 1);

    /// <summary>The room dimmed as the item rises out of her, and lit again as the last pieces close the suit on her.</summary>
    private void ShowDim(SuitFlairData flair)
    {
        float finale = FinaleAt(flair), dim = flair.Dim * Ease(Risen(flair)) * (finale < 0 ? 1 : Math.Max(0, 1 - finale));
        _dim!.Modulate = Colors.White with { A = dim };
        _dim.Visible = _flairShowing && Clock > 0 && !Closed(flair) && dim > 0;
        _dim.QueueRedraw();
    }

    /// <summary>Her whole picture flashing white into the suit's colour as the last pieces come on.</summary>
    private void ShowFinale(SuitFlairData flair)
    {
        float at = FinaleAt(flair);
        bool shows = _flairShowing && at is >= 0 and < 1;
        _finaleLook!.SetShaderParameter("tint", Vector3.One.Lerp(_newTint, Math.Clamp(at * 2, 0, 1)));
        _finaleLook.SetShaderParameter("strength", shows ? (1 - at) * (1 - at) : 0);
        _finale!.Visible = shows;
        _finale.QueueRedraw();
    }

    /// <summary>
    /// Her outline: lit white as the last pieces close the suit on her, fading into the new suit's colour, then pulsing
    /// in it once she is let go.
    /// </summary>
    private void ShowAfterglow(SuitFlairData flair)
    {
        int sinceOut = _wentOutAt < 0 ? -1 : _flairUpdate - _wentOutAt;
        int pulse = sinceOut < 0 || flair.AfterglowEvery <= 0 ? -1 : sinceOut / flair.AfterglowEvery;
        bool pulses = _flairShowing && pulse >= 0 && pulse < flair.Afterglow.Count && sinceOut % flair.AfterglowEvery < flair.AfterglowEvery / 2;
        float finale = FinaleAt(flair);
        bool closing = _flairShowing && sinceOut < 0 && finale >= 0;
        Vector3 outline = pulses
            ? _newTint * Level(flair.Afterglow[pulse])
            : closing ? Vector3.One.Lerp(_newTint, Math.Clamp(finale, 0, 1)) * Math.Max(0.5f, 1 - (finale * 0.5f)) : Vector3.Zero;
        _outlineLook!.SetShaderParameter("outline", outline);
        _outline!.Visible = pulses || closing;
        _outline.QueueRedraw();
    }

    /// <summary>The item's halo, in its colour, dimming as it comes apart.</summary>
    private void DrawHalo()
    {
        if (_flair is not { } flair || _halo is not { } halo)
            return;
        float left = 1 - Gone(flair), risen = ItemSize(flair);
        if (left <= 0)
            return;
        Vector3 glow = _newTint;
        var colour = new Color(glow.X, glow.Y, glow.Z);
        float size = (34 + (4 * MathF.Sin(Clock * 0.25f))) * (0.4f + (0.6f * left)) * (0.3f + (0.7f * risen));
        Vector2 at = ItemAt(flair);
        Soft(size * 1.8f, colour with { A = 0.7f * left });
        Soft(size * 0.8f, colour.Lerp(Colors.White, 0.1f) with { A = 0.8f * left });

        void Soft(float across, Color shade) =>
            halo.DrawTextureRect(_dot!, new Rect2(at - new Vector2(across / 2, across / 2), new Vector2(across, across)), false, shade);
    }

    /// <summary>The glow about each piece coming, and the bloom as the last pieces come on.</summary>
    private void DrawSparks()
    {
        if (_flair is not { } flair || _sparks is not { } sparks)
            return;
        var tint = new Color(_newTint.X, _newTint.Y, _newTint.Z);
        Color hot = tint.Lerp(Colors.White, 0.5f);

        foreach (SuitPiece piece in _pieces)
        {
            float come = Progress(flair, piece.Step).Come;
            Vector2 at = _middle + piece.Middle + Offset(flair, piece, come);
            if (come is > 0 and < 1)
                Soft(_dot!, at, Math.Max(piece.Part.Size.X, piece.Part.Size.Y) * 2.2f, tint with { A = 0.5f + (0.5f * (1 - Ease(come))) });
        }

        // The last pieces close the suit on her: a bloom of light and a streak across her.
        float finale = FinaleAt(flair);
        if (finale is >= 0 and < 1)
        {
            float fade = (1 - finale) * (1 - finale), reach = flair.FinaleReach;
            Soft(_dot!, _middle, reach * (0.8f + (0.6f * Ease(finale))), tint with { A = fade });
            Soft(_dot!, _middle, reach * 0.35f, Colors.White with { A = fade });
            float streak = reach * 3 * Ease(Math.Min(1, finale * 2));
            sparks.DrawTextureRect(_dot!, new Rect2(_middle.X - (streak / 2), _middle.Y - 2, streak, 4), false, hot with { A = fade });
        }

        void Soft(Texture2D look, Vector2 at, float size, Color colour) =>
            sparks.DrawTextureRect(look, new Rect2(at - new Vector2(size / 2, size / 2), new Vector2(size, size)), false, colour);
    }

    private static Vector2 HangsAt(SuitFlairData flair) => flair.HangsAt.Count == 2 ? new Vector2(flair.HangsAt[0], flair.HangsAt[1]) : Vector2.Zero;

    /// <summary>
    /// Where <paramref name="piece"/> is, <paramref name="come"/> of the way from the item over her to its place on her,
    /// from that place: on a curve bowed out to its own side, or for one in her middle to the left and right by turns.
    /// </summary>
    private static Vector2 Offset(SuitFlairData flair, SuitPiece piece, float come)
    {
        float side = piece.Middle.X < -2 ? -1 : piece.Middle.X > 2 ? 1 : piece.Step % 2 == 0 ? -1 : 1;
        float eased = Ease(come), rest = 1 - eased;
        Vector2 from = HangsAt(flair) - piece.Middle, bow = (from / 2) + new Vector2(side * Bow, 0);
        return (rest * rest * from) + (2 * rest * eased * bow);
    }

    /// <summary>Eases in and out: slow from nought, quick through the middle, slow to one.</summary>
    private static float Ease(float at) => at < 0.5f ? 4 * at * at * at : 1 - (MathF.Pow((-2 * at) + 2, 3) / 2);

    /// <summary>Draws her picture again on <paramref name="on"/>, where she is.</summary>
    private void DrawHer(Node2D on)
    {
        if (_herPicture is { } picture && _flairShowing)
            picture.DrawShownOn(on, on.GetGlobalTransform().AffineInverse() * picture.GetGlobalTransform());
    }

    private float Level(int level) => Math.Clamp(level, 0, _fullLevel) / (float)_fullLevel;

    /// <summary>
    /// One piece of the suit: her picture in the new suit cut to its part of her, coming to her glowing, and lying at
    /// its place once on, over her old suit.
    /// </summary>
    private sealed class SuitPiece
    {
        private readonly SamusSuitLight _light;
        private readonly Node2D _coming, _new, _flash;
        private readonly ShaderMaterial _flashLook;

        public SuitPiece(SamusSuitLight light, int step, Rect2 part, ShaderMaterial flashLook)
        {
            (_light, Step, Part, _flashLook) = (light, step, part, flashLook);
            _coming = new Node2D { LightMask = 0, ZAsRelative = false, ZIndex = Over + 1, ClipChildren = CanvasItem.ClipChildrenMode.Only, Visible = false };
            _coming.Draw += () => _coming.DrawRect(Part, Colors.White);
            light.AddChild(_coming);
            _new = Her(null);
            _flash = Her(flashLook);
            Colours = new PieceColours(_new, () => light._herPicture);
        }

        /// <summary>The step it comes to her in.</summary>
        public int Step { get; }

        /// <summary>Its part of her, in her pixels from the middle of her picture.</summary>
        public Rect2 Part { get; }

        /// <summary>The middle of its part of her.</summary>
        public Vector2 Middle => Part.GetCenter();

        /// <summary>Its picture's colours, to be given the new suit's.</summary>
        public IRecoloured Colours { get; }

        /// <summary>Shows it <paramref name="progress"/> of the way to her.</summary>
        public void Show(SuitFlairData flair, (float Come, int On) progress, int lightMask)
        {
            (float come, int on) = progress;

            // It leaves the item small and grows to its size on the way; the last step's pieces swell past it and settle.
            bool last = Step == flair.Order.Count - 1;
            float size = last ? 0.2f + (0.8f * Overshoot(come)) : 0.3f + (0.7f * Ease(come));
            Vector2 at = _light._middle + Middle + Offset(flair, this, come);
            _coming.Transform = new Transform2D(0, new Vector2(size, size), 0, at) * new Transform2D(0, -Middle);

            float flash = come < 1 ? 0.45f : on < flair.Settle ? 0.7f * MathF.Pow(1 - (on / (float)flair.Settle), 2) : 0;
            _flashLook.SetShaderParameter("tint", _light._newTint.Lerp(Vector3.One, 0.35f));
            _flashLook.SetShaderParameter("strength", flash);

            _coming.Visible = _light._flairShowing && come > 0 && !_light.Closed(flair);
            foreach (Node2D drawn in (Node2D[])[_new, _flash])
            {
                drawn.LightMask = lightMask;
                drawn.QueueRedraw();
            }

            _coming.QueueRedraw();
        }

        /// <summary>Takes its nodes away.</summary>
        public void Free() => _coming.QueueFree();

        public void Hide() => _coming.Visible = false;

        /// <summary>Her picture in the new suit, drawn on its cut with her middle where it lies, as <paramref name="look"/> draws it.</summary>
        private Node2D Her(Material? look)
        {
            var her = new Node2D { Material = look };
            her.Draw += () => _light.DrawPoseAboutMiddle(her, _light._newPose);
            _coming.AddChild(her);
            return her;
        }
    }

    /// <summary>Rises past one and settles back to it: quick out of nought, a little beyond one, then one.</summary>
    private static float Overshoot(float at)
    {
        const float Pull = 2.2f;
        float back = at - 1;
        return 1 + ((Pull + 1) * back * back * back) + (Pull * back * back);
    }

    /// <summary>A piece's picture of her, its colours changed as hers are, from the same place of the pictures.</summary>
    private sealed class PieceColours(CanvasItem drawn, Func<ActorVisual?> her) : IRecoloured
    {
        private readonly Recolouring _recolouring = new(drawn);

        /// <inheritdoc/>
        public void Recolour(string source, IReadOnlyList<ColourSwap> swaps) => _recolouring.Recolour(source, swaps);

        /// <inheritdoc/>
        public bool ShowsPicturesIn(string place) => her() is { } picture && picture.ShowsPicturesIn(place);
    }
}
