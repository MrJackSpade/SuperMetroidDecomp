using System.Reflection;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;

namespace Game.Tests;

/// <summary>Checks of Mother Brain's colours as her great beam starts and ends, against the cartridge's.</summary>
public sealed class MotherBrainRainbowChecks
{
    /// <summary>
    /// The rainbow's turn, in updates: it steps on half of them. Samus stands one update's throw further from the wall
    /// each time, this many times, so that the beam ends on each of them.
    /// </summary>
    private const int Turn = 4;

    /// <summary>How far the beam throws Samus toward the wall each update, in pixels.</summary>
    private const int Throw = 16;

    /// <summary>Where Samus stands across as the beam is charged, nearest the wall, in the room's pixels.</summary>
    private const int Nearest = 200;

    /// <summary>The beams played in each fight: the second starts after one has ended.</summary>
    private const int Beams = 2;

    /// <summary>The most updates played to reach each step of her fight before the check fails.</summary>
    private const int LongestStep = 6000;

    private const BindingFlags Inside = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    /// <summary>
    /// Every beam she fires starts her rainbow from its first colour ($A9:B98B, #5892), and as each ends her colours are
    /// restored and stay so, whichever update it ends on ($A9:BA9F, #5891).
    /// </summary>
    [Check]
    public void EachBeamStartsHerRainbowFromItsFirstColourAndEndsWithHerColoursRestored()
    {
        for (int further = 0; further < Turn; further++)
            Fight(further);
    }

    /// <summary>Plays her fight through <see cref="Beams"/> beams, Samus standing <paramref name="further"/> throws further from the wall than nearest.</summary>
    /// <param name="further">The throws more than the nearest place's that Samus is from the wall.</param>
    private static void Fight(int further)
    {
        using var play = new ModPlaying(ModPlaying.NewGame, static _ => { });
        play.Until(static session => session.Mode is PlayingMode);
        Room room = play.Enter("rooms/tourian/mother_brain.room", "ToRinkaShaft");
        play.Run(1);
        MotherBrain mother = room.Enemies.OfType<MotherBrain>().Single();
        foreach (MotherBrainGlass glass in room.Enemies.OfType<MotherBrainGlass>().ToList())
            typeof(MotherBrainGlass).GetMethod("Vanish", Inside)!.Invoke(glass, null);
        typeof(MotherBrain).GetMethod("SeemToDie", Inside)!.Invoke(mother, null);
        // Energy enough that she fires her beam again after each, as she does while Samus has as much as she lets stand.
        play.Samus.Inventory.SetCapacity(Amounts.Energy, 1499);

        MotherBrainColours colours = (MotherBrainColours)typeof(MotherBrain).GetProperty("Colours", Inside)!.GetValue(mother)!;
        object restored = typeof(MotherBrainColours).GetField("_restored", Inside)!.GetValue(colours)!;
        FieldInfo beamLayer = typeof(MotherBrainColours).GetField("_beam", Inside)!;
        FieldInfo rainbowColour = typeof(MotherBrain).GetField("_rainbowColour", Inside)!;
        for (int beam = 1; beam <= Beams; beam++)
        {
            string which = $"beam {beam}, Samus {further} throws further than nearest";
            play.Samus.Inventory.Fill(Amounts.Energy);
            RunUntil(play, mother, () => mother.LateStage == MotherBrain.Late.RainbowBeam && mother.RainbowStage == MotherBrain.Rainbow.WaitForCharge, $"{which} to be charged");
            play.Samus.Position = new PixelPosition(Pixels.FromWhole(Nearest - Throw * further), play.Samus.Position.Y);
            RunUntil(play, mother, () => mother.LateStage == MotherBrain.Late.RainbowBeam && mother.RainbowStage == MotherBrain.Rainbow.MoveSamusTowardWall, $"{which} to take hold of Samus");
            Expect.Equal(0, (int)rainbowColour.GetValue(mother)!, $"the rainbow's colour {which} starts from");

            RunUntil(play, mother, () => mother.RainbowStage == MotherBrain.Rainbow.LetSamusFall, $"{which} to end");
            Expect.True(ReferenceEquals(restored, beamLayer.GetValue(colours)), $"her colours are restored on the update {which} ends, her update {mother.Updates}");
            play.Run(8);
            Expect.True(ReferenceEquals(restored, beamLayer.GetValue(colours)), $"her colours stay restored after {which}, her update {mother.Updates}");
        }
    }

    /// <summary>Plays until <paramref name="holds"/>, ending her second phase at once so that her late fight begins.</summary>
    /// <param name="play">The game.</param>
    /// <param name="mother">Mother Brain.</param>
    /// <param name="holds">What is waited for, asked after each update.</param>
    /// <param name="what">What is waited for, in words, for a failure.</param>
    private static void RunUntil(ModPlaying play, MotherBrain mother, Func<bool> holds, string what)
    {
        for (int update = 0; update < LongestStep; update++)
        {
            if (mother.CurrentStage == MotherBrain.Stage.SecondPhase)
                mother.HeadHealth = 0;
            play.Run(1);
            if (holds())
                return;
        }

        throw new CheckFailedException($"Mother Brain was not ready for {what} in {LongestStep} updates: stage {mother.CurrentStage}, late {mother.LateStage}, beam {mother.RainbowStage}.");
    }
}
