using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its body as something Samus stands against: its left edge, and pushing her out of it.
/// </content>
public partial class Kraid
{
    /// <summary>
    /// Where its body's left edge lies from its place, in pixels: each is so for heights at or below "From" of its place
    /// that none before it takes, the lowest down the room first.
    /// </summary>
    private readonly List<(int From, int Left)> _bodyEdge = [];

    /// <summary>
    /// How high Samus can be pushed up out of its body: no higher than this, in the room's pixels. It is its values' for
    /// it sunk from when they are read, and theirs for it grown once it has risen.
    /// </summary>
    public virtual int EjectionLimitY { get; private set; }

    /// <summary>The left edge of its body, in the room's pixels, at a height in the room.</summary>
    /// <param name="y">The height, in the room's pixels.</param>
    /// <returns>How far across the room the edge is, in pixels.</returns>
    public virtual int LeftEdgeAt(int y)
    {
        int relative = y - Position.Y.Whole;
        foreach ((int from, int left) in _bodyEdge)
        {
            if (relative >= from)
                return Position.X.Whole + left;
        }

        return Position.X.Whole + _bodyEdge[^1].Left;
    }

    /// <summary>Pushes Samus out of its body, up and to the left, and hurts her.</summary>
    /// <param name="samus">The player, left alone while no part of her is past its left edge at her height.</param>
    protected virtual void PushSamusOut(Player samus)
    {
        if (LeftEdgeAt(samus.Position.Y.Whole) >= samus.BodyRect.Right)
            return;
        int x = samus.Position.X.Whole >= Values.PushedOutPastX ? samus.Position.X.Whole - Values.PushOutAcross : samus.Position.X.Whole;
        samus.BeMovedTo(PixelPosition.FromWhole(x, Math.Max(samus.Position.Y.Whole - Values.PushOutUp, EjectionLimitY)));
        ShiftPlayer(PixelOffset.FromWhole(Values.SamusKnock.X, Values.SamusKnock.Y));
        if (!samus.IsInvincible)
            samus.TakeHit(new Hit(Values.ContactDamage, HitSide.Enemies, HitKind.Contact) { Direction = PixelOffset.FromWhole(-1, 0), Source = this }, samus.Hurtbox);
    }
}
