using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;

namespace Game.Tests.Mods.Dawn;

/// <summary>Checks of the imp the Dawn mod puts beside the gunship, played in the game itself.</summary>
public sealed class ImpChecks
{
    /// <summary>Where she stands, and how high Samus's middle is standing on the same ground.</summary>
    private const int Hers = 1520, Standing = 1211;

    private static ModPlaying Begun(int x)
    {
        var play = new ModPlaying(ModPlaying.NewGame, new ProjectMod("dawn", "monster_girls"));
        play.UntilInPlay();
        play.Steps(30);
        play.Samus.Position = PixelPosition.FromWhole(x, Standing);
        Imp(play).AlwaysActive = true;      // off the screen an enemy stands still, as the game has it
        play.Steps(20);
        return play;
    }

    private static Enemy Imp(ModPlaying play) => play.Room.Enemies.Single(static one => one.Name == "ImpWoman");

    private static int Energy(ModPlaying play) => play.Samus.Inventory.Amount(Data.Amounts.Energy);

    private static (int Pens, int Lost, int First) Played(int x, int updates, params GameAction[] held)
    {
        using ModPlaying play = Begun(x);
        int before = Energy(play), pens = 0, first = -1;
        var seen = new HashSet<Projectile>();
        for (int update = 0; update < updates; update++)
        {
            play.Step(held);
            foreach (Projectile pen in play.Room.Projectiles.Where(static shot => shot.Side == HitSide.Enemies))
                pens += seen.Add(pen) ? 1 : 0;
            if (first < 0 && Energy(play) < before)
                first = update;
        }

        return (pens, before - Energy(play), first);
    }

    [Check]
    public void HerPenHitsOneWhoStandsLevelWithHer() => PenHits(Hers - 80);

    [Check]
    public void HerPenHitsOneOnHerOtherSide() => PenHits(Hers + 80);

    private static void PenHits(int x)
    {
        (int pens, int lost, _) = Played(x, 200);
        Expect.True(pens > 0, "she throws");
        Expect.True(lost > 0, "the pen hurts");
    }

    [Check]
    public void KneelingIsUnderThePen() => Expect.Equal(0, Played(Hers - 80, 200, GameAction.Down).Lost);

    [Check]
    public void HerTailHitsOneWhoIsClose() => TailHits(Hers - 24);

    [Check]
    public void HerTailHitsOneCloseOnHerOtherSide() => TailHits(Hers + 24);

    [Check]
    public void KneelingCloseIsUnderTheTail() => Expect.Equal(0, Played(Hers - 24, 150, GameAction.Down).Lost);

    private static void TailHits(int x)
    {
        (int pens, int lost, _) = Played(x, 150);
        Expect.Equal(0, pens, "close by she throws nothing");
        Expect.True(lost > 0, "the tail hurts");
    }

    [Check]
    public void SheLeavesOneFarOffAlone() => Expect.Equal((0, 0, -1), Played(Hers - 260, 300));

    [Check]
    public void ShePacesBackAndForthOnHerStretch()
    {
        using ModPlaying play = Begun(Hers - 260);
        int least = Hers, most = Hers, turns = 0;
        Facing was = Imp(play).Facing;
        for (int update = 0; update < 1300; update++)
        {
            play.Step();
            Enemy imp = Imp(play);
            (least, most) = (Math.Min(least, imp.Position.X.Whole), Math.Max(most, imp.Position.X.Whole));
            turns += imp.Facing != was ? 1 : 0;
            was = imp.Facing;
            Expect.Equal(1207, imp.Position.Y.Whole, "she keeps to the ground");
        }

        Expect.True(least - Hers is >= -58 and <= -54 && most - Hers is >= 54 and <= 58 && turns >= 3, "her whole stretch and no more");
    }

    [Check]
    public void SheIsShotDown()
    {
        using ModPlaying play = Begun(Hers - 90);
        int shots = 0;
        play.Run(4, GameAction.Right);
        for (; shots < 40 && play.Room.Enemies.Any(static one => one.Name == "ImpWoman" && !one.Health.IsEmpty); shots++)
        {
            play.Step(Data.Actions.UseInHand);
            play.Steps(14);
        }

        Expect.True(shots is > 1 and < 40, $"{shots} shots");
    }
}
