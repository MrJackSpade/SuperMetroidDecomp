using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its eye, which looks toward Samus.
/// </content>
public partial class Draygon
{
    /// <summary>The aim its eye last looked along, the cartridge's angle: straight up before its first look.</summary>
    private int _eyeAim;

    /// <summary>
    /// The side its eye looks out to as it follows Samus, which its timelines name; null while it does not follow her,
    /// before its body's first step and once it is dying.
    /// </summary>
    private Facing? _eyeFollows;

    /// <summary>
    /// Turns its eye toward Samus, looking out to <paramref name="side"/>: the cartridge's aim from its eye to her,
    /// between whole pixels. Only when that aim changes does the eye start over on a look, the one of up, right, down
    /// and left nearest the aim, an aim halfway between two taking the later clockwise; until then it goes on with what
    /// it shows, its blink among them.
    /// </summary>
    /// <param name="samus">The player it watches.</param>
    /// <param name="side">The side its eye looks out to, which says where the eye is and which of its looks are shown.</param>
    protected virtual void LookAt(Player samus, Facing side)
    {
        PixelPosition gaze = Position + PixelOffset.FromWhole(side == Facing.Right ? Values.EyeOffset.X : -Values.EyeOffset.X, Values.EyeOffset.Y);
        // Bubbles rise from by its eye all the while it watches her: one of the enemies' shots on the cartridge, which
        // holds one of the room's places while it rises and is not made with none free. It is of the cartridge's kind
        // for dust and explosions, which is gone as soon as it lies outside the view its enemies count: one breathed
        // while the eye is off the screen's edge holds its place for no time at all.
        if (Updates % Values.EyeBubbleEvery == 0 && Values.EyeBubbleEffect.Length > 0)
        {
            Compatibility.EnemyEffects.Leave(Room, Values.EyeBubbleEffect, gaze);
        }
        int aim = CartridgeAngles.AimAngle(samus.Position.X.Whole - gaze.X.Whole, samus.Position.Y.Whole - gaze.Y.Whole);
        if (aim == _eyeAim)
            return;
        _eyeAim = aim;
        int clockwiseFromUp = Turns.Wrap(Turns.PerTurn / 4 - aim + Turns.PerTurn / 8);
        string way = EyeWays[clockwiseFromUp / (Turns.PerTurn / 4)];
        PlayPart("Eye", $"eye_{side.Word()}_looking_{way}", restart: true);
    }

    /// <summary>
    /// Acts on a cue "track_eye:" with a side, which sets its eye following Samus looking out to that side: its body's
    /// as it turns, and always the left as its eye's blink ends, whichever way it faces, as on the cartridge. Returns
    /// whether the cue was one.
    /// </summary>
    /// <param name="cue">Any cue of its body's timelines or its parts'.</param>
    /// <returns>True for a cue that was one of those, which is acted on.</returns>
    protected virtual bool EyeFollowsFrom(string cue)
    {
        if (Cue.Of(cue) is not { Name: "track_eye" } follows)
            return false;
        _eyeFollows = follows.Side(1);
        return true;
    }
}
