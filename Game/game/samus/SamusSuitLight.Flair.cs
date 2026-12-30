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
    /// <summary>
    /// The depth the flair is drawn at while the room is dimmed: in front of the room, as a pickup lies, so no tile
    /// hides the item or her, and the dim lies over every tile.
    /// </summary>
    private const int Over = RoomDepth.InFrontOfRoom;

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

    /// <summary>What draws her, moved as she is shown walking; none before.</summary>
    private Node2D? _visual;

    /// <summary>The flair's suits' own colours, read from its data.</summary>
    private readonly Dictionary<string, Color> _glows = new(StringComparer.Ordinal);

    /// <summary>How many updates pass after the light goes out before an item's announcement held for the suit comes; none without a flair.</summary>
    public int MessageAfter => Math.Max(_flair?.MessageAfter ?? 0, 0);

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

    private static Vector3 Tint(Color colour) => new(colour.R, colour.G, colour.B);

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

    private static Vector2 HangsAt(SuitFlairData flair) => flair.HangsAt.Count == 2 ? new Vector2(flair.HangsAt[0], flair.HangsAt[1]) : Vector2.Zero;

    /// <summary>Eases in and out: slow from nought, quick through the middle, slow to one.</summary>
    private static float Ease(float at) => at < 0.5f ? 4 * at * at * at : 1 - (MathF.Pow((-2 * at) + 2, 3) / 2);

    /// <summary>Draws her picture again on <paramref name="on"/>, where she is.</summary>
    private void DrawHer(Node2D on)
    {
        if (_herPicture is { } picture && _flairShowing)
            picture.DrawShownOn(on, on.GetGlobalTransform().AffineInverse() * picture.GetGlobalTransform());
    }
}
