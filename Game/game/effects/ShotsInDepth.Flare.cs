using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The flare at her cannon while she charges.
/// </content>
public partial class ShotsInDepth
{
    /// <summary>The flare at her cannon while she charges; null until it is first shown.</summary>
    private FlareInDepth? _flare;

    /// <summary>How strongly the light of the flare's own picture falls about it, about as the flare in depth's does as it swells.</summary>
    private const float FlareStrength = 1.4f;

    /// <summary>
    /// Shows every picture of <paramref name="flare"/> as it is. It lights the room once, from the ball at its middle, as the
    /// flare in depth does: its rings of sparks shine and light nothing. A light is as strong however small its picture, so
    /// each ring lit the room as a whole shot does, and the three lights together turned the air about her white. The glow her
    /// grapple beam leaves from is the same ball, and as strong.
    /// </summary>
    /// <param name="flare">The flare at Samus's cannon, whose pictures may have been made clear before.</param>
    private static void ShowOwnFlare(SamusFlare flare)
    {
        foreach (ActorVisual part in ChildrenOf<ActorVisual>(flare))
        {
            part.Modulate = Colors.White;
            InPlaceGlow.Give(part, flare.IsSparks(part) ? 0 : FlareStrength);
        }
    }

    /// <summary>
    /// The flare at her cannon while she charges: for each charge, as its glow first shows, the game's own is made
    /// through the room's looks, or a look takes its place and the flare's own pictures show.
    /// </summary>
    /// <param name="frame">The frame being settled.</param>
    private void SettleFlare(Settling frame)
    {
        Samus samus = frame.Samus;
        Room room = frame.Room;
        float given = frame.Given;
        if (samus.Flare is not { GlowShown: true } flare)
            _flareIsGames = null;
        else if (_flareIsGames is null)
        {
            _flareIsGames = false;
            room.LoadLook(FlareLookName, (Shots: this, Room: room), static of => new Engine.Looks.SeenPlayer(of.Room),
                static of => (of.Shots._flareIsGames, of.Shots._flare) = (true, of.Shots._flare ?? new FlareInDepth(of.Shots._shotsLayer.Scene, of.Shots, of.Shots.Told.Flare)));
            if (_flareIsGames is false)
            {
                _flare?.Hide();
                ShowOwnFlare(flare);
            }
        }

        if (_flareIsGames is not false)
            _flare?.Show(samus, frame.InScene, given);
    }
}
