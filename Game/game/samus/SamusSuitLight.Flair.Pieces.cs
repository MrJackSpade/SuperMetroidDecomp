using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;
using Engine.Values;

namespace Game;

/// <content>
/// The pieces of the suit that come to her, each her picture cut to its part of her.
/// </content>
public partial class SamusSuitLight
{
    /// <summary>How far a piece leaving the item bows out from a straight line to its place, in pixels.</summary>
    private const float Bow = 18;

    /// <summary>Draws <paramref name="pose"/> on <paramref name="on"/> with the middle of her picture at its own place.</summary>
    private void DrawPoseAboutMiddle(Node2D on, Texture2D? pose)
    {
        if (_herPicture is { } picture && pose is not null && _flairShowing)
            picture.DrawOverPicture(on, pose, new Transform2D(0, -picture.ShownMiddle));
    }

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
