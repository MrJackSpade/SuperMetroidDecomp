using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// Effects in depth switched off: every picture shown as it is.
/// </content>
public partial class ShotsInDepth
{
    /// <summary>
    /// Effects in depth switched off: nothing of them drawn or lit, and every picture they would be drawn in place of
    /// shown as it is: her beam shots, the blasts, the pirates' eye beams, what enemies spit, her grapple beam and the
    /// flare at her cannon; each giving off light as its effect would (<see cref="InPlaceGlow"/>, #4633 to #4637).
    /// </summary>
    /// <param name="samus">Samus, whose grapple beam and flare are among them.</param>
    /// <param name="room">The room she is in, whose things' pictures are shown.</param>
    private void ShowPictures(Samus samus, Room room)
    {
        _shotsLayer.Shown.Visible = false;
        _blastsLayer.Shown.Visible = false;
        _spitsLayer.Shown.Visible = false;
        foreach (Layer standing in _standingLayers.Values)
            standing.Shown.Visible = false;
        foreach (Solid solid in _shots.Values)
        {
            solid.Body.QueueFree();
            solid.Light.QueueFree();
        }

        foreach (Burning burning in _blasts.Values)
        {
            burning.Blast.Free();
            burning.Light.QueueFree();
        }

        foreach (Zapping zapping in _beams.Values)
        {
            zapping.Bolt.Free();
            zapping.Light.QueueFree();
        }

        foreach (Spitting spitting in _spits.Values)
            spitting.Spit.Free();
        _shots.Clear();
        _blasts.Clear();
        _beams.Clear();
        _spits.Clear();
        foreach (Sparking sparking in _sparks.Values)
            sparking.Spark.Free();
        _sparks.Clear();
        _grappleBolt?.Hide();
        _grappleBurst?.Hide();
        foreach (PointLight2D light in _grappleLights)
            light.Enabled = false;
        _flare?.Hide();
        _taken.Clear();
        (_flareIsGames, _grappleBoltIsGames, _grappleBurstIsGames) = (null, null, null);

        foreach (Node2D thing in ChildrenOf<Node2D>(room))
        {
            if (thing is not (Effect or Projectile or Remains or Enemy or Pickup) || Showing(thing) is not { } visual)
                continue;
            InDepthFormData? form = FormOf(visual);
            bool drawnInDepth = (thing is not (Enemy or Pickup) && ShowsBlast(visual)) || form is { EyeBeam: true } || SpitInDepth.Of(form) is not null
                || SparkInDepth.Of(form) is not null
                || (thing is Projectile shot && IsBeamShotInDepth(shot, visual, samus));
            if (drawnInDepth)
            {
                visual.Modulate = Colors.White;
                InPlaceGlow.Give(visual);
            }
        }

        if (samus.Grapple is { } grapple)
        {
            foreach (ActorVisual part in ChildrenOf<ActorVisual>(grapple))
            {
                part.Modulate = Colors.White;
                InPlaceGlow.Give(part);
            }
        }

        if (samus.Flare is { } flare)
            ShowOwnFlare(flare);
    }
}
