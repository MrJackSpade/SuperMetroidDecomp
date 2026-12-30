using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;
using Engine.Values;

namespace Game;

/// <content>
/// The flair's end: the room dimmed, the burst of light that closes the suit on her, and her outline's pulse after.
/// </content>
public partial class SamusSuitLight
{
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

    private float Level(int level) => Math.Clamp(level, 0, _fullLevel) / (float)_fullLevel;
}
