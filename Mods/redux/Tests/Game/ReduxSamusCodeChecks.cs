using System.Reflection;
using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Tests.Glitches;

namespace Game.Tests.Mods.Redux;

/// <summary>Checks of Redux's own code for Samus and her states (<c>options/physics/code</c>), which no check of the moves themselves reaches.</summary>
public sealed class ReduxSamusCodeChecks
{
    /// <summary>The physics with every Classic option over them.</summary>
    private static ProjectMod Classic => new("redux", "classic_booster", "classic_hits", "classic_moves", "classic_shinespark", "physics");

    /// <summary>A shinespark's windup is launched the way behind her as that is pressed, with no jump held, and its flight costs her nothing; with Classic Shinespark it waits, and costs.</summary>
    [Check]
    public void TheSparkGoesAsSheHoldsAndCostsNothing()
    {
        foreach ((ProjectMod mod, bool redux) in new[] { (ReduxPhysicsChecks.Profile, true), (Classic, false) })
        {
            using GlitchPlay play = Play(mod);
            Samus samus = play.Samus;
            samus.StoreShine();
            play.Until(_ => samus.State is ShinesparkState, GameAction.Jump);
            play.Step(GameAction.Left);
            play.Step();
            Expect.Equal(redux, samus.State is ShinesparkState { IsWindingUp: false } && samus.Facing == Facing.Left, $"{(redux ? "Redux" : "Classic")}: launched across, turned round");
        }

        using GlitchPlay flown = Play(ReduxPhysicsChecks.Profile), paid = Play(Classic);
        Expect.Equal(0, EnergyLostFlying(flown), "Redux: the flight");
        Expect.Equal(-1, EnergyLostFlying(paid), "Classic: each update of it");
    }

    /// <summary>What an update of a shinespark flown straight up makes her energy change by.</summary>
    /// <param name="play">The play she is in.</param>
    internal static int EnergyLostFlying(GlitchPlay play)
    {
        play.Fill(299, Amounts.Energy);
        play.Samus.LaunchShinespark(0, -1);
        play.Step();
        int before = play.Samus.Inventory.Amount(Amounts.Energy);
        play.Step();
        Expect.True(play.Samus.State is ShinesparkState { IsCrashing: false, IsWindingUp: false }, "she flies");
        return play.Samus.Inventory.Amount(Amounts.Energy) - before;
    }

    /// <summary>A damage boost lifts her by its count: five pixels on each of its first four updates and three on each up to the 36th; Draygon's letting go puts her in one; and neither with the Classic options.</summary>
    [Check]
    public void DraygonLetsGoInADamageBoostWhichLiftsHer()
    {
        foreach ((ProjectMod mod, bool redux) in new[] { (ReduxPhysicsChecks.Profile, true), (Classic, false) })
        {
            using GlitchPlay play = Play(mod);
            Samus samus = play.Samus;
            samus.BeReleased();
            Expect.Equal(redux, samus.State is DamageBoostState, $"{(redux ? "Redux" : "Classic")}: a boost, in {samus.State.Name}");
            samus.ChangeState(DamageBoostState.Of(samus, Facing.Left, knockbackLeft: 0));
            var plain = new List<int>();
            for (int update = 0; update < 6; update++)
            {
                int from = samus.Position.Y.Whole;
                play.Step(GameAction.Jump, GameAction.Left);
                plain.Add(from - samus.Position.Y.Whole);
            }

            string rises = string.Join(" ", plain);
            if (redux)
                Expect.True(plain[0] >= 5 && plain.Sum() > 20 && plain[3] - plain[4] >= 2, $"lifted by five four times and then by three: {rises}");
            else
                Expect.True(plain.Sum() <= 20, $"Classic: not lifted: {rises}");
        }
    }

    /// <summary>A Super Missile fired down in the air sends her up at three pixels and her part of a pixel; a wall jump strikes from its first update; a spin is hindered by no liquid; and a flight off the grapple's line spins.</summary>
    [Check]
    public void WhatHerCodeAnswersIsReduxs()
    {
        foreach ((ProjectMod mod, bool redux) in new[] { (ReduxPhysicsChecks.Profile, true), (Classic, false) })
        {
            using GlitchPlay play = Play(mod);
            Samus samus = play.Samus;
            string which = redux ? "Redux" : "Classic";
            samus.Inventory.Grant(Equipment.ScrewAttack);
            samus.ChangeState(FallingState.Of(samus));
            samus.Position = samus.Position with { Y = Pixels.FromWhole(200) };
            samus.Aim = Aim.Down;
            samus.BeGivenSpeed(new PixelVelocity(Pixels.Zero, Pixels.FromNumber(1.25)));
            Call(samus, "Fired", Arsenal.SuperMissile, Array.Empty<Projectile>());
            Expect.Equal(redux ? -3.25 : 1.25, samus.Velocity.Y.ToNumber(), $"{which}: her speed after a Super Missile fired down");

            samus.ChangeState(WallJumpingState.Of(samus));
            play.Step(GameAction.Jump);
            Expect.Equal(redux, samus.Strikes(HitKinds.ScrewAttack), $"{which}: a wall jump strikes at once");

            var flight = GrappleReleasedState.Of(samus, "grappling_up", null);
            samus.ChangeState(flight);
            Expect.Equal(redux ? Samus.Spinning : samus.FormOr(Player.Jumping), (string)Call(flight, "FlightForm", samus)!, $"{which}: the body she flies in");
            Expect.Equal(redux, Call(flight, "Released", samus) is SpinJumpingState, $"{which}: what the flight goes on in");
        }

        using GlitchPlay spun = Play(ReduxPhysicsChecks.Profile);
        Expect.Equal(false, (bool)Call(SpinJumpingState.Of(spun.Samus), "IsSwamped", spun.Samus)!, "a spin is swamped by nothing");
    }

    /// <summary>What a member of a thing's that is its own answers.</summary>
    /// <param name="thing">The thing.</param>
    /// <param name="member">The method's name.</param>
    /// <param name="given">What it is given.</param>
    private static object? Call(object thing, string member, params object[] given)
    {
        for (Type? type = thing.GetType(); type is not null; type = type.BaseType)
        {
            if (type.GetMethod(member, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly) is { } method)
                return method.Invoke(thing, given);
        }

        throw new CheckFailedException($"{thing.GetType().Name} has no {member}.");
    }

    /// <summary>Play with Samus standing in the middle of a wide closed room's floor.</summary>
    /// <param name="mod">Redux, with its options.</param>
    private static GlitchPlay Play(ProjectMod mod)
    {
        GlitchPlay play = ReduxPlays.Play(GlitchRoom.Open("redux_samus_code", 32, 32, (column, row) => column is 0 or 31 || row is 0 or >= 28), PixelPosition.FromWhole(256, 427), mod);
        play.Step();
        return play;
    }
}
