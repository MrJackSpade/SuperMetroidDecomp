using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Godot;
using Engine.Values;

namespace Game;

/// <content>
/// The item she took, risen over her: its picture, its halo and the sparks that leave it for her.
/// </content>
public partial class SamusSuitLight
{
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
}
