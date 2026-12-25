using Engine.Looks;
using Engine.Tests;
using Engine.World;
using Game.Effects;
using Godot;

namespace Game.Tests.Mods.PixelEffects;

/// <summary>The project's mod Pixel Effects' look of the Murder Beam's charged shot (<c>looks/murder_beam</c>).</summary>
public sealed class PixelEffectsMurderBeamChecks
{
    /// <summary>How many updates the shot is watched for, which is still where it struck for as long as the room lasts.</summary>
    private const int Lasting = 20;

    /// <summary>
    /// With Pixel Effects on, the game's void is not made and the mod's is drawn in the same places over 20 frames as the game's
    /// was with no mod, with the same reach of 22 pixels and the same seed; once the shot is gone it is drawn no more.
    /// </summary>
    [Check]
    public void TheVoidIsDrawnInTheGamesPlaceToTheGamesOwnValuesWhileItsShotIsThere()
    {
        // The game's own, with no mod on: where its void stands as each update is drawn, and the number it starts from.
        var wanted = new List<Vector2>();
        float seed;
        using (var off = new ModPlaying(ModPlaying.NewGame))
        {
            (_, MurderBeamLook? own) = BeamShooting.Fire<MurderBeamLook>(off, charged: true, BeamShooting.MurderBeam);
            var area = own!.GetNode<Node2D>("Void");
            seed = (float)((ShaderMaterial)area.Material).GetShaderParameter("seed");
            Expect.Equal(22f, (float)((ShaderMaterial)area.Material).GetShaderParameter("reach"));
            for (int frame = 0; frame < Lasting; frame++)
            {
                off.Session.DrawLooks();
                wanted.Add(own.GlobalPosition);
                off.Frames(1);
            }
        }

        using var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("pixel_effects"));
        (Room room, MurderBeamLook? look) = BeamShooting.Fire<MurderBeamLook>(play, charged: true, BeamShooting.MurderBeam);
        Expect.Equal(0, look!.GetChildCount());
        Node2D mine = (Node2D)ShownLook.In(room, "looks/murder_beam/look.json").Node;
        LookPen pen = mine.GetNode<LookPen>("void");
        Expect.Equal(RoomDepth.Overlay, pen.ZIndex);
        Expect.True(mine.GetNodeOrNull<BackBufferCopy>("voidBeneath") is { ZIndex: RoomDepth.Overlay }, "the picture beneath is copied for it");
        Expect.Equal(22f, (float)((ShaderMaterial)pen.Material).GetShaderParameter("reach"));
        Expect.Equal(seed, (float)((ShaderMaterial)pen.Material).GetShaderParameter("seed"));
        var fired = look.GetParent<Engine.Actors.Projectile>();
        for (int frame = 0; frame < Lasting; frame++)
        {
            play.Session.DrawLooks();
            Vector2 at = wanted[frame];
            Expect.Equal(1, pen.Drawn().Count);
            Node2D part = pen.GetNode<Node2D>("Part0");
            Expect.Equal(at, (Vector2)part.GetInstanceShaderParameter("centre"));
            Expect.Equal(new Rect2(at - new Vector2(22, 22), new Vector2(44, 44)), pen.Drawn()[0].To);
            play.Frames(1);
        }

        // Taken out of the room, the shot is gone, and its void is drawn no more.
        room.Remove(fired);
        play.Frames(1);
        Expect.False(GodotObject.IsInstanceValid(fired), "the shot is gone");
        Expect.Equal(0, pen.Drawn().Count);
    }
}
