using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Tests.Glitches;

namespace Game.Tests;

/// <summary>Checks of Samus as her scene and her data file set her up on the engine's player controller.</summary>
public sealed class SamusChecks
{
    /// <summary>Samus may crawl in the ball only with the Morph Ball, jump in it only with the Spring Ball besides, and may not crawl again once the Morph Ball is switched off.</summary>
    [Check]
    public void TheMorphBallSwitchesOnTheLowFormAndTheSpringBallItsJump()
    {
        using GlitchPlay play = InPlay();
        Samus samus = play.Samus;
        Expect.False(samus.MayCrawl);
        Expect.False(samus.MayJumpWhileCrawling);

        samus.Inventory.Grant(Equipment.MorphBall);
        Expect.True(samus.MayCrawl);
        Expect.False(samus.MayJumpWhileCrawling);

        samus.Inventory.Grant(Equipment.SpringBall);
        Expect.True(samus.MayJumpWhileCrawling);

        samus.Inventory.Switch(Equipment.MorphBall, false);
        Expect.False(samus.MayCrawl);
    }

    /// <summary>Every ability the game names (<see cref="Abilities"/>): what a mechanic of hers needs is an ability, which equipment gives.</summary>
    private static readonly HashSet<string> AbilitiesNamed =
        [Abilities.HeatProtection, Abilities.LavaProtection, Abilities.FreeInLiquid, Abilities.VariaArmour, Abilities.GravityArmour, Abilities.DrainProtection, Abilities.Suited, Abilities.VariaLook, Abilities.GravityLook, Abilities.Morph, Abilities.LayBombs, Abilities.JumpInBall, Abilities.ScrewAttack, Abilities.HighJump, Abilities.SpaceJump, Abilities.SpeedBoost, Abilities.Grapple, Abilities.Xray, Abilities.ChargeShots, Abilities.IceShots, Abilities.WaveShots, Abilities.SpazerShots, Abilities.PlasmaShots, Abilities.HyperShots, Abilities.AutoReserves];

    /// <summary>What Samus's data file says she needs to crawl, and to jump as she does, is either nothing or the name of one of the game's abilities.</summary>
    [Check]
    public void TheAbilitiesHerDataNamesAreAbilitiesTheGameHas()
    {
        using GlitchPlay play = InPlay();
        foreach (string needed in new[] { play.Samus.Values.CrawlNeeds, play.Samus.Values.JumpWhileCrawlingNeeds })
            Expect.True(needed.Length == 0 || AbilitiesNamed.Contains(needed), needed);
    }

    /// <summary>The pictures of her suit breaking up, one set for both sides, are mirrored where she died facing left, on her own picture and on her figure over the cover alike; those of her body are not (#5525).</summary>
    [Check]
    public void HerSuitBreaksUpMirroredWhereSheDiedFacingLeft()
    {
        foreach (Facing facing in new[] { Facing.Right, Facing.Left })
        {
            using GlitchPlay play = InPlay(facing);
            Samus samus = play.Samus;
            samus.Inventory.Spend(Inventory.Energy, samus.Inventory.Amount(Inventory.Energy));
            while (play.Session.Mode is not DeathMode)
                play.Step();
            var picture = samus.GetNode<ActorVisual>("Visual/Picture");
            string side = facing == Facing.Right ? "right" : "left";
            int posed = 0, broken = 0;
            while (play.Session.Mode is DeathMode death)
            {
                var figure = death.GetNode<ActorVisual>("Samus/Figure");
                if (figure.Picture.Length > 0)
                {
                    bool breaking = figure.Picture.StartsWith("samus/death/", StringComparison.Ordinal);
                    Expect.Equal(picture.Picture, figure.Picture);
                    Expect.Equal(breaking && facing == Facing.Left, picture.ShownMirrored, picture.Picture);
                    Expect.Equal(picture.ShownMirrored, figure.ShownMirrored, picture.Picture);
                    if (breaking)
                        broken++;
                    else if (figure.Picture.StartsWith($"samus/body/death_sequence_{side}_", StringComparison.Ordinal))
                        posed++;
                }

                play.Step();
            }

            Expect.True(posed > 0 && broken > 0, $"facing {side}, her pose was shown on {posed} updates and her suit breaking up on {broken}");
        }
    }

    /// <summary>
    /// Swinging on the grapple beam, she is sixteen drawings to a side: each of the other sixteen ways she hangs shows the
    /// picture of the way opposite it turned half round in itself, where that one lies (#5526).
    /// </summary>
    [Check]
    public void HalfTheWaysSheSwingsAreTheOtherHalfTurnedHalfRound()
    {
        using GlitchPlay play = InPlay();
        foreach (string side in new[] { "right", "left" })
        {
            for (int way = 0; way < 16; way++)
            {
                TimelineStep drawn = play.Samus.Timelines.Get($"grappling_{way}_{side}").Steps.Single();
                TimelineStep turned = play.Samus.Timelines.Get($"grappling_{way + 16}_{side}").Steps.Single();
                Expect.Equal($"samus/body/grapple_swing_{side}_pose_main_{way}.png", drawn.Picture);
                Expect.True(drawn.Pieces is null, $"way {way} facing {side} is one picture as it lies");
                Expect.Equal(new TimelinePiece(drawn.Picture, (0, 0), PictureTurn.FlipX | PictureTurn.FlipY), turned.Pieces!.Single());
                Expect.Equal(drawn.Offset, turned.Offset, $"where way {way + 16} facing {side} lies");
            }
        }
    }

    /// <summary>
    /// The pieces of her suit that fly off are sprites the steps of its breaking up move beside her body (#5530): twelve of
    /// them, shown so many together in each step, and each step shows them and her body as the one picture the cartridge
    /// draws, on the canvas all its pictures share and with every pixel that one has.
    /// </summary>
    [Check]
    public void ThePiecesOfHerSuitAreSpritesTheStepsMove()
    {
        using GlitchPlay play = InPlay();
        ContentLibrary content = play.Session.Content;
        IReadOnlyList<TimelineStep> steps = play.Samus.Timelines.Get("death_explosion").Steps;
        Expect.Equal("0 1 5 13 15 15 0 0 0", string.Join(' ', steps.Select(step => step.Pieces is { } pieces ? pieces.Count - 1 : 0)));
        Expect.Equal(12, steps.SelectMany(step => step.Pieces?.Skip(1) ?? []).Select(piece => piece.Picture).Distinct().Count(), "how many sprites the pieces are");

        int[] drawn = [581, 531, 672, 639, 651, 650, 574, 580, 566];
        for (int at = 0; at < steps.Count; at++)
        {
            TimelineStep step = steps[at];
            string shown = step.Pieces is { } pieces
                ? content.Laid([.. pieces.Select(piece => new PicturePart(piece.Picture, new Godot.Vector2I(piece.At.X, piece.At.Y), piece.Turn, null))], PictureTurn.None).Name
                : step.Picture;
            Godot.Image picture = content.ReadPicture(shown);
            Expect.Equal(new Godot.Vector2I(76, 90), picture.GetSize(), $"the size of what step {at} shows");
            Expect.Equal(drawn[at], picture.GetData().Where((_, value) => value % 4 == 3).Count(opaque => opaque > 0), $"how many pixels step {at} draws");
        }
    }

    /// <summary>
    /// The cover of her arm cannon, open as she stands aiming level, is the picture of it aiming straight up turned a quarter
    /// clockwise facing right, and laid over its diagonal facing left: in noughts and ones and at a whole pixel, the place her
    /// data gives it, so that each of its pixels lies on one of the room's (#5507).
    /// </summary>
    [Check]
    public void TheCoverOfHerArmCannonIsOnePictureTurnedTheWaySheAims()
    {
        foreach ((Facing facing, Godot.Vector2 down) in new[] { (Facing.Right, Godot.Vector2.Left), (Facing.Left, Godot.Vector2.Right) })
        {
            using GlitchPlay play = InPlay(facing);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.GrappleBeam);
            samus.Inventory.Switch(Equipment.GrappleBeam, true);
            samus.Arm(Equipment.GrappleBeam);
            for (int update = 0; update < 10; update++)
                play.Step();
            var cover = samus.GetNode<ActorVisual>("Visual/ArmCannon");
            Expect.Equal("samus/arm_cannon/straight_fully_open.png", cover.Picture);
            Expect.Equal(Godot.Vector2.Down, cover.Transform.X, $"facing {facing}, where its picture's right points");
            Expect.Equal(down, cover.Transform.Y, $"facing {facing}, where its picture's down points");
            Expect.Equal(cover.Transform.Origin.Round(), cover.Transform.Origin, $"facing {facing}, where it lies");
        }
    }

    /// <summary>
    /// The line of her grapple beam is one straight drawing, which lies as it is drawn fired level to the left, is turned half
    /// round fired level to the right, and a quarter round fired straight up, its middle where it was whichever way it is
    /// turned (#5506).
    /// </summary>
    [Check]
    public void TheLineOfHerGrappleBeamIsOnePictureTurnedTheWayItLies()
    {
        foreach ((Facing facing, GameAction[] held, PictureTurn turn) in new (Facing, GameAction[], PictureTurn)[]
        {
            (Facing.Left, [], PictureTurn.None),
            (Facing.Right, [], PictureTurn.FlipX | PictureTurn.FlipY),
            (Facing.Right, [GameAction.Up], PictureTurn.SwapAxes | PictureTurn.FlipX),
        })
        {
            using GlitchPlay play = InPlay(facing);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.GrappleBeam);
            samus.Inventory.Switch(Equipment.GrappleBeam, true);
            samus.Arm(Equipment.GrappleBeam);
            for (int update = 0; update < 10; update++)
                play.Step(held);
            SamusGrapple line = samus.Grapple ?? throw new CheckFailedException("Samus has no grapple beam.");
            for (int update = 0; update < 10 && line.ShownLine is null; update++)
                play.Step([.. held, GameAction.Attack]);
            Expect.True(line.ShownLine is not null, "her grapple beam's line is shown");
            var link = line.GetNode<ActorVisual>("Link1");
            Expect.True(link.Picture.StartsWith("samus/grapple/rope_straight_", StringComparison.Ordinal), link.Picture);
            Expect.Equal(turn, link.Turned, $"facing {facing}, how the line's picture is turned");
            Expect.Equal(new Godot.Vector2I(-4, -4), link.ShownOffset, $"facing {facing}, where the picture's corner lies from its middle");
        }
    }

    /// <summary>Samus in play with nothing, her data file read as she entered the room.</summary>
    /// <param name="facing">The way she faces.</param>
    private static GlitchPlay InPlay(Facing facing = Facing.Right) =>
        new(GlitchRoom.Open("samus", 16, 16, (_, row) => row == 14), PixelPosition.FromWhole(128, 203), facing);
}
