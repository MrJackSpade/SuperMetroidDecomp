using Engine.Content;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// Her grapple beam: its bolt, the burst at her cannon and the lights along the line.
/// </content>
public partial class ShotsInDepth
{
    /// <summary>Her grapple beam's bolt, the burst at her cannon it leaves from, and its lights, made the first time it is shown.</summary>
    private BoltInDepth? _grappleBolt;

    /// <summary>The burst at her cannon her grapple beam leaves from; null until it is first shown.</summary>
    private FlareInDepth? _grappleBurst;

    /// <summary>The lights along her grapple beam, three of them once it has been shown.</summary>
    private readonly List<PointLight2D> _grappleLights = [];

    /// <summary>Her grapple beam: a bolt from her cannon to the line's end, its pictures made clear, and lights along it.</summary>
    /// <param name="frame">The frame being settled.</param>
    private void SettleGrapple(Settling frame)
    {
        Samus samus = frame.Samus;
        Room room = frame.Room;
        float delta = frame.Delta;
        float given = frame.Given;
        if (samus.Grapple is not { } grapple)
            return;
        Texture2D? linkPicture = null;
        foreach (ActorVisual part in ChildrenOf<ActorVisual>(grapple))
            linkPicture ??= part.Visible ? part.ShownPicture : null;

        // For each line shot, as it first shows, the game's own bolt and burst are made through the room's looks, or a
        // look takes the place of either; where one takes the bolt's, the line's own pictures show.
        if (grapple.ShownLine is null || linkPicture is null)
            (_grappleBoltIsGames, _grappleBurstIsGames) = (null, null);
        else if (_grappleBoltIsGames is null)
        {
            (_grappleBoltIsGames, _grappleBurstIsGames) = (false, false);
            room.LoadLook(BoltLookName, (Shots: this, Room: room), static of => new Engine.Looks.SeenPlayer(of.Room),
                static of => (of.Shots._grappleBoltIsGames, of.Shots._grappleBolt) = (true, of.Shots._grappleBolt ?? new BoltInDepth(of.Shots._blastsLayer.Scene, BoltInDepth.Crackling)));
            room.LoadLook(FlareLookName, (Shots: this, Room: room), static of => new Engine.Looks.SeenPlayer(of.Room),
                static of => (of.Shots._grappleBurstIsGames, of.Shots._grappleBurst) = (true, of.Shots._grappleBurst ?? new FlareInDepth(of.Shots._blastsLayer.Scene, of.Shots, of.Shots.Told.Flare)));
            if (_grappleBoltIsGames is false)
            {
                _grappleBolt?.Hide();
                foreach (PointLight2D light in _grappleLights)
                    light.Enabled = false;
                foreach (ActorVisual part in ChildrenOf<ActorVisual>(grapple))
                    ShowOwn(part);
            }

            if (_grappleBurstIsGames is false)
                _grappleBurst?.Hide();
        }

        if (_grappleBoltIsGames is not false)
        {
            foreach (ActorVisual part in ChildrenOf<ActorVisual>(grapple))
                part.Modulate = new Color(1, 1, 1, 0);
        }

        if (grapple.ShownLine is not { } line || linkPicture is null)
        {
            _grappleBolt?.Hide();
            _grappleBurst?.Hide();
            foreach (PointLight2D light in _grappleLights)
                light.Enabled = false;
            return;
        }

        Vector2 from = room.ToGlobal(new Vector2(line.From.X.Whole, line.From.Y.Whole));
        Vector2 to = room.ToGlobal(new Vector2(line.To.X.Whole, line.To.Y.Whole));
        Color colour = MostColoured(linkPicture);
        // The burst at her cannon it leaves from: the charge flare's starburst, in the beam's colour.
        if (_grappleBurstIsGames is true)
            _grappleBurst!.ShowBurst(from, frame.InScene(from), colour, given, room.Light, frame.Played);
        if (_grappleBoltIsGames is not true)
            return;
        _grappleBolt!.Show(frame.InScene(from), frame.InScene(to), 1.3f, colour, 1f, 8, delta);
        while (_grappleLights.Count < 3)
            _grappleLights.Add(MakeLight());
        for (int i = 0; i < _grappleLights.Count; i++)
        {
            PointLight2D light = _grappleLights[i];
            light.Enabled = true;
            light.GlobalPosition = from.Lerp(to, (i + 1) / 3f);
            light.Color = colour;
            light.Energy = 1.6f * given;
            light.TextureScale = 0.45f;
        }
    }
}
