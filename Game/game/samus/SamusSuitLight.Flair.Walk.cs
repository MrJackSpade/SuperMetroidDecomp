using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;
using Engine.Values;

namespace Game;

/// <content>
/// Her walk to where the light puts her, and her turn to face the screen.
/// </content>
public partial class SamusSuitLight
{
    /// <summary>Where she stood on her last update before the light, and how far from there she was put for it, in pixels.</summary>
    private Vector2 _stoodAt, _putBy;

    /// <summary>Whether she faced right on her last update before the light.</summary>
    private bool _facedRight;

    /// <summary>
    /// How many updates she is shown walking to where the light put her, hopping up at its end (none where she is put
    /// no higher than she stood), and walking, hopping and turning there.
    /// </summary>
    private int _walkFor, _hopFor, _arriving;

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
}
