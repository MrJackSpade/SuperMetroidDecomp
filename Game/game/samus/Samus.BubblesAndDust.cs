using Engine.Configuration;
using System.Collections.ObjectModel;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <content>The bubbles of her breath and of her steps under water, and the dust a wall jump kicks up.</content>
public partial class Samus
{
    /// <summary>The bubbles that rise where she steps running under water (#4411); none in the editor.</summary>
    private StepBubbles? _stepBubbles;

    /// <summary>The updates left before another bubble may rise.</summary>
    private Countdown _bubbleWait = Countdown.Over;

    /// <summary>
    /// Lets a bubble out, on the clock's cadence, while her mouth is under water and no bubble holds it off: the bubble
    /// rises from by her head, and a number is drawn for which of its two sounds is heard. In a room with no water her
    /// mouth is under unless it is above the room, as the cartridge reads the water's line there.
    /// </summary>
    protected virtual void Breathe()
    {
        int top = Head.Y.Whole, mouth = top - Values.BreathMouthAboveTop;
        bool under = Room.Liquid is { } liquid && liquid.Type.Name == Game.Data.Liquids.Water ? mouth >= liquid.Surface.Whole : mouth >= -1;
        if (!under || Room.Clock.Updates % Values.BreathBubbleEvery != 0 || _bubbleWait.IsRunning)
            return;
        if (Values.BreathBubbleEffect.Length > 0)
            Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, Values.BreathBubbleEffect), PixelPosition.FromWhole(Position.X.Whole, top + Values.BreathBubbleBelowTop)));
        _bubbleWait = Countdown.Of(Values.BreathBubbleHoldUpdates);
        string sound = Room.Random.Draw().Part(0, 1) == 1 ? Values.BreathLowSound : Values.BreathHighSound;
        if (sound.Length > 0)
            Room.Sounds.Request(sound, channel: "samus");
    }

    /// <summary>
    /// Leaves a wall jump's dust at the bottom row of her body, behind the way she now faces, as the cartridge does;
    /// none with her feet in a liquid, whatever her suit.
    /// </summary>
    protected virtual void KickUpWallJumpDust()
    {
        if (Values.WallJumpEffect.Length == 0 || FeetAreInLiquid)
            return;
        int x = Position.X.Whole + Facing.Opposite().Toward(Pixels.FromWhole(Values.WallJumpEffectBehind)).Whole;
        Effect dust = Effect.Of(FrameTimeline.Read(Room.Content, Values.WallJumpEffect), PixelPosition.FromWhole(x, Feet.Y.Whole));
        dust.PictureOffset += new Vector2I(0, -Values.WallJumpEffectRaised);
        Room.Spawn(dust);
    }

    /// <inheritdoc/>
    /// <remarks>Her effects animate as she is drawn, so the wait a bubble of her breath holds the next one off for counts down.</remarks>
    protected override void WhileShownUnplayed() => _bubbleWait = _bubbleWait.Stepped();
}
