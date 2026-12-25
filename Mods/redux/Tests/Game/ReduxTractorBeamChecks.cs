using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Compatibility;
using Game.Data;

namespace Game.Tests.Mods.Redux;

/// <summary>
/// Super Metroid Redux's tractor beam (#4798) as an option of the project's mod <c>redux</c>, TRACTOR BEAM: a beam
/// charge held 60 updates draws drops toward Samus, a pixel of reach more every two updates of charge, up to 8, along
/// the cartridge's aim and its short sine product, as Redux's TractorBeam.asm does at $86:EFE2; nothing of it but the
/// mod's own code.
/// </summary>
public sealed class ReduxTractorBeamChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its tractor beam on and its other options off.</summary>
    private static readonly ProjectMod Tractor = new("redux", "tractor_beam");

    /// <summary>The project's mod of Super Metroid Redux, with its quicker charge on and its tractor beam off.</summary>
    private static readonly ProjectMod Without = new("redux", "weapon_tuning");

    /// <summary>
    /// Held long past 60 updates, the charge draws a drop lying level with her 7 pixels an update toward her, the
    /// most reach of 8 times the cartridge's sine peak of 255, in 256ths, whole pixels only.
    /// </summary>
    [Check]
    public void AFullPullDrawsALevelDropSevenPixelsAnUpdate() =>
        Expect.Equal("7,0 7,0 7,0", Moves(Tractor, across: -110, down: 0, updates: 3));

    /// <summary>Without the option the same charge leaves the drop where it lies, as the cartridge does.</summary>
    [Check]
    public void WithoutTheOptionADropNeverMoves() =>
        Expect.Equal("0,0 0,0 0,0", Moves(Without, across: -110, down: 0, updates: 3));

    /// <summary>
    /// A drop up and to the right of her at a slope of one is drawn down and to the left by 5 pixels each way: the
    /// cartridge's aim comes to an eighth of a turn, and its sine there, 181 in 256ths, times the reach of 8 is 5 and a
    /// part, the part dropped.
    /// </summary>
    [Check]
    public void ADiagonalDropIsDrawnAlongTheCartridgesAim() =>
        Expect.Equal("-5,5", Moves(Tractor, across: 40, down: -40, updates: 1));

    /// <summary>
    /// The pull begins at 60 updates of charge, even though Redux's charge is full at 44: Redux's patch reads the
    /// charge's own count against 60 ($0CD0, <c>CMP #$003C</c>). From there the reach grows by one every two updates, so
    /// the drop's steps grow from nothing to 7: a reach of 1 rounds to nothing, 2 gives a pixel, 8 gives 7.
    /// </summary>
    [Check]
    public void ThePullBeginsAtSixtyUpdatesAndGrowsWithTheCharge()
    {
        using GlitchPlay play = Charging(new ProjectMod("redux", "tractor_beam", "weapon_tuning"), 40);
        Pickup drop = Drop(play, -110, 0);
        for (int charge = play.Samus.Weapons.ChargedFor + 1; charge <= 79; charge++)
        {
            int before = drop.Position.X.Whole;
            play.Step(GameAction.Attack);
            Expect.Equal(charge, play.Samus.Weapons.ChargedFor, "how long she has charged");
            int reach = Math.Clamp((charge - 60) / 2, 0, 8);
            Expect.Equal(Math.Max(reach - 1, 0), drop.Position.X.Whole - before, $"the drop's step at a charge of {charge}");
        }
    }

    /// <summary>
    /// The mod's code reckons the cartridge's own arithmetic: a drop laid all round her, near and far, moves in one update
    /// as the game's own aim ($A0:C0AE) and short sine product ($A0:B0B2, $A0:B0C6) have it, 256 pixels or more away
    /// along the aim that bends there too.
    /// </summary>
    [Check]
    public void ADropAllRoundHerMovesByTheCartridgesOwnArithmetic()
    {
        using GlitchPlay play = Charging(Tractor, 100);
        PixelPosition stood = play.Samus.Position;
        Pickup drop = Drop(play, 97, 0);
        int[] offsets = [-300, -256, -97, -47, 0, 47, 97, 256, 300];
        foreach (int across in offsets)
        {
            foreach (int down in offsets)
            {
                // One that touches her is taken.
                if (across == 0 && down == 0)
                    continue;
                PixelPosition lay = PixelPosition.FromWhole(stood.X.Whole + across, stood.Y.Whole + down);
                drop.Position = lay;
                play.Step(GameAction.Attack);
                Expect.Equal(stood, play.Samus.Position, "where she stands");
                int angle = CartridgeAngles.AimAngle(across, down);
                PixelOffset pull = PixelOffset.FromWhole(CartridgeAngles.CircleSine(192 - angle, 8).Whole, CartridgeAngles.CircleSine(128 - angle, 8).Whole);
                Expect.Equal(lay + pull, drop.Position, $"a drop {across} across and {down} down from her");
            }
        }
    }

    /// <summary>
    /// How a drop lying <paramref name="across"/> and <paramref name="down"/> from her middle moves each of
    /// <paramref name="updates"/> updates, with <paramref name="mod"/> laid and her beam fully drawing and held on.
    /// </summary>
    private static string Moves(ProjectMod mod, int across, int down, int updates)
    {
        using GlitchPlay play = Charging(mod, 100);
        Pickup drop = Drop(play, across, down);
        var moves = new List<string>();
        for (int update = 0; update < updates; update++)
        {
            PixelPosition before = drop.Position;
            play.Step(GameAction.Attack);
            moves.Add($"{drop.Position.X.Whole - before.X.Whole},{drop.Position.Y.Whole - before.Y.Whole}");
        }

        return string.Join(" ", moves);
    }

    /// <summary>Samus standing with the Charge Beam, <paramref name="mod"/> laid, having held her beam's charge <paramref name="held"/> updates.</summary>
    private static GlitchPlay Charging(ProjectMod mod, int held)
    {
        GlitchPlay play = ReduxPlays.Play("redux_tractor_beam", mod);
        play.Samus.Inventory.Grant(Equipment.ChargeBeam);
        play.Until(_ => play.Samus.Weapons.ChargedFor >= held, GameAction.Attack);
        return play;
    }

    /// <summary>A power bomb drop lying <paramref name="across"/> and <paramref name="down"/> pixels from her middle.</summary>
    private static Pickup Drop(GlitchPlay play, int across, int down)
    {
        PixelPosition middle = play.Samus.Position;
        return play.PlacePickup("pickups/power_bomb.json",
            PixelPosition.FromWhole(middle.X.Whole + across, middle.Y.Whole + down));
    }
}
