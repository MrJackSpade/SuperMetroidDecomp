using Engine.Mods;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The bridge that crumbles under its steps and falls into the acid.
/// </content>
public partial class Crocomire
{
    /// <summary>How far across the room each piece of the fallen bridge starts, in pixels, in the order they fall.</summary>
    private readonly List<int> _fragmentXs = [];

    /// <summary>The height in the room the pieces of the fallen bridge start at, in pixels.</summary>
    private int _fragmentY;

    /// <summary>The least speed a piece of the fallen bridge falls at.</summary>
    private Pixels _fragmentSlowestFall;

    /// <summary>How many places along the bridge have crumbled under it since it last stepped onto it; none again once it is off it.</summary>
    private int _approachStages;

    /// <summary>How many pieces of the fallen bridge have been let fall.</summary>
    private int _fragmentsFallen;

    /// <summary>Crumbles the bridge as it steps onto it, and drops it into the acid once it is far enough out.</summary>
    protected virtual void WatchBridge()
    {
        int x = Position.X.Whole;
        if (x < Values.BridgeApproachX)
        {
            _approachStages = 0;
        }
        else
        {
            int stage = (x - Values.BridgeApproachX) / Values.BridgeStageWidth;
            if (stage >= _approachStages && stage <= BridgeCrumbles)
            {
                _approachStages = stage + 1;
                PixelPosition dustAt = PixelPosition.FromWhole(Values.BridgeApproachX + Values.BridgeStageWidth * (stage + (stage > 0 ? 1 : 0)), Values.BridgeDustY);
                Room.Shows("crocomire_bridge_crumbling", dustAt);
                if (stage > 0)
                    this.Tell(ToldOfArena, $"bridge_crumbles_{stage}");
                if (Values.DustEffect.Length > 0)
                    LeaveHoldingPlace(Values.DustEffect, dustAt);
            }
        }

        if (x < Values.BridgeCollapseX)
            return;
        _dying.ChangeTo(new InAcid());
        _acidStep = 0;
        _acidBody = "whole";
        _fragmentsFallen = 0;
        // The acid smokes and burns on its first update in the acid.
        (_acidSmokeIn, _acidSoundIn) = (1, 1);
        _hold = 0;
        Play("bridge_collapsed", restart: true);
        _downSpeed = Pixels.Zero;
        _downQuickening = Values.SinkQuickeningFromRest;
        Sound(Values.BridgeSound);
        // The bridge goes, and Samus is walled in on its side until its skeleton is carried off.
        this.Tell(ToldOfArena, "bridge_fell");
        for (int puff = 0; puff < Values.BridgeCollapsePuffYs.Count; puff++)
        {
            PixelPosition dustAt = PixelPosition.FromWhole(Values.BridgeApproachX + Values.BridgeCollapsePuffSpacing * puff, Values.BridgeCollapsePuffYs[puff]);
            Room.Shows("crocomire_bridge_collapsing", dustAt);
            if (Values.DustEffect.Length > 0)
                LeaveHoldingPlace(Values.DustEffect, dustAt);
        }
    }
}
