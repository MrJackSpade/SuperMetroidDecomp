using Engine.Actors;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Mods.BetterShinespark;

/// <summary>The rooms and the beginnings the checks of the project's mod <c>better_shinespark</c> are played in.</summary>
internal static class SparkPlays
{
    /// <summary>The mod with its option Hold to Aim on, and no other.</summary>
    public static readonly ProjectMod Aiming = new("better_shinespark", "hold_to_aim");

    /// <summary>The middle of a hall's floor, and of the air over it.</summary>
    public static readonly PixelPosition Aloft = PixelPosition.FromWhole(512, 280);

    /// <summary>A hall 64 blocks by 32 with walls all round, with full energy.</summary>
    public static GlitchPlay InHall(PixelPosition at, params ProjectMod[] mods) => In(Hall(slope: false), at, mods);

    /// <summary>Samus wound up in the middle of a hall, facing right: the windup has had one update, with nothing held.</summary>
    public static GlitchPlay WoundUp(params ProjectMod[] mods) => WoundUpIn(Hall(slope: false), Aloft, mods);

    /// <summary>Samus wound up in a hall whose floor rises to a ledge on the right, at the height of the slope.</summary>
    public static GlitchPlay WoundUpBeforeASlope(params ProjectMod[] mods) => WoundUpIn(Hall(slope: true), PixelPosition.FromWhole(400, 280), mods);

    /// <summary>Samus wound up at <paramref name="at"/> in a hall, facing right.</summary>
    public static GlitchPlay WoundUpAt(PixelPosition at, params ProjectMod[] mods) => WoundUpIn(Hall(slope: false), at, mods);

    /// <summary>Samus wound up as <see cref="WoundUp"/> has her, with TAS SYNC on.</summary>
    public static GlitchPlay WoundUpUnderTasSync(params ProjectMod[] mods) => WoundUpIn(Hall(slope: false), Aloft, mods, tasSync: true);

    /// <summary>Whether she is waiting to be launched.</summary>
    public static bool Waits(GlitchPlay play) => play.Samus.State is ShinesparkState { IsWindingUp: true };

    /// <summary>Whether she flies in a shinespark.</summary>
    public static bool Flies(GlitchPlay play) => play.Samus.State is ShinesparkState { IsWindingUp: false, IsCrashing: false };

    /// <summary>Whether a shinespark's crash holds her.</summary>
    public static bool Crashes(GlitchPlay play) => play.Samus.State is ShinesparkState { IsCrashing: true };

    /// <summary>What she does and how she is shown, for a check that fails.</summary>
    public static string Doing(GlitchPlay play) => $"{play.Samus.State.Name} {(play.Samus.State as IPlayerLook)?.Look}";

    /// <summary>Flies her from where she is wound up, <paramref name="way"/> held as she aims, until she strikes something.</summary>
    public static GlitchPlay Struck(PixelPosition at, GameAction[] way, params ProjectMod[] mods)
    {
        GlitchPlay play = WoundUpAt(at, mods);
        play.Run(10, [GameAction.Jump, .. way]);
        play.Until(_ => Crashes(play));
        return play;
    }

    private static GlitchPlay WoundUpIn(GlitchRoom room, PixelPosition at, ProjectMod[] mods, bool tasSync = false)
    {
        GlitchPlay play = In(room, at, mods, tasSync);
        play.Samus.ChangeState(ShinesparkState.Of(play.Samus, lifted: false));
        play.Step();
        return play;
    }

    private static GlitchPlay In(GlitchRoom room, PixelPosition at, ProjectMod[] mods, bool tasSync = false)
    {
        var play = new GlitchPlay(room, at, Facing.Right, projectMods: mods, tasSync: tasSync);
        play.Fill(299, Amounts.Energy);
        return play;
    }

    /// <summary>A hall 64 blocks by 32 with walls all round, open or with a rise to the right of its middle.</summary>
    private static GlitchRoom Hall(bool slope)
    {
        // A slope that rises a pixel a column, from block 32, and the ground under it and past it, a slope's whole tiles as
        // the cartridge's rooms have them.
        int[] unitRise = [16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1];
        char At(int column, int row)
        {
            if (column is 0 or 63 || row is 0 or >= 30)
                return '#';
            if (!slope || column < 32)
                return '.';
            int surface = Math.Max(18 - (column - 32), 12);
            return row < surface ? '.' : row == surface && column <= 38 ? 's' : 'g';
        }

        return new GlitchRoom(slope ? "spark_hall_slope" : "spark_hall", [.. Enumerable.Range(0, 32).Select(row => string.Concat(Enumerable.Range(0, 64).Select(column => At(column, row))))])
        {
            Tiles = new Dictionary<char, Dictionary<string, object>>
            {
                ['s'] = GlitchRoom.Slope(unitRise, 192, mirrored: false),
                ['g'] = GlitchRoom.Slope([.. Enumerable.Repeat(0, 16)], 256, mirrored: false),
            },
        };
    }
}
