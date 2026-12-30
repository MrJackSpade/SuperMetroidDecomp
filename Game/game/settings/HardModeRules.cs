using Engine.Configuration;
using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Game.Data;

namespace Game.Settings;

/// <summary>
/// What hard mode does (#3038) beyond what the game's difficulty scales in data (<c>difficulties.json</c>: the damage
/// she takes doubled ahead of the suits' division, $A0:A45E, spikes among it; her beams', Missiles', Super Missiles' and
/// bombs' damage halved and rounded up, $A0:A6E4; no energy dropped, and a Missile drop of half, $86:F0EB). All of it
/// together is everything VARIA's hard mode does (RandomMetroidSolver at 5ce97e1,
/// <c>patches/common/src/hard_mode.asm</c> and <c>HardMode/</c>), its refill at save stations
/// (<c>refill_before_save.asm</c>), and no energy dropped at all, which the owner asked for beyond VARIA. It is chosen as
/// a file is made and recorded as a fact of the game, kept with its save (<see cref="Fact"/>), and like every option that
/// changes play it is set aside while play is held to the cartridge's (<see cref="CartridgePlay"/>): then the game is the
/// cartridge's.
/// </summary>
public static class HardModeRules
{
    /// <summary>The data file of what hard mode does that is this game's own to read (<see cref="HardModeData"/>).</summary>
    public const string DataFile = "difficulties_hard.json";

    /// <summary>
    /// What a save station fills in hard mode before it asks to save, as VARIA's refill does
    /// (<see cref="SaveRefill"/>): her energy and her reserve by five an update, her Missiles, Super Missiles and Power
    /// Bombs by two, as <see cref="DataFile"/> has them.
    /// </summary>
    /// <param name="session">The game, whose content the data file is read from.</param>
    public static IReadOnlyList<SaveRefillData> SaveRefills(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Content.Data<HardModeData>(DataFile).SaveRefills;
    }

    /// <summary>How many 65536ths of a point of energy one point is: the cartridge keeps parts of a point so.</summary>
    private const int PartsPerPoint = 0x10000;

    /// <summary>The fact a game on Hard records as it begins (#3038).</summary>
    public const string Fact = "hard mode";

    /// <summary>Whether hard mode holds in <paramref name="session"/> now: the game is on Hard, and play is not held to the cartridge's.</summary>
    /// <param name="session">The game, by the facts it has recorded.</param>
    public static bool Holds(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Progress.Has(Fact) && !CartridgePlay.Holds(session);
    }

    /// <summary>Whether the game saved as <paramref name="save"/> is on Hard: it recorded so.</summary>
    public static bool IsOn(SaveData save)
    {
        ArgumentNullException.ThrowIfNull(save);
        return save.Facts.Contains(Fact);
    }

    /// <summary>
    /// What a liquid that does <paramref name="hundredths"/> adds to the update's ongoing damage, which has gathered
    /// <paramref name="gathered"/> before it. In hard mode VARIA doubles the part of a point the cartridge holds once the
    /// liquid's part is added ($90:81FE for lava, $90:8240 for acid): the part is shifted up a place, what is shifted out
    /// of it is a point added to the whole, and the whole the liquid adds is not doubled. Lava alone does a point an
    /// update in place of half a point; acid two in place of one and a half.
    /// </summary>
    /// <param name="session">The game, by whether hard mode holds in it.</param>
    /// <param name="gathered">The update's ongoing damage so far, in hundredths of a point; not less than nothing.</param>
    /// <param name="hundredths">The liquid's own damage an update, in hundredths of a point; not less than nothing.</param>
    /// <returns>What is added, in hundredths of a point, and not the total.</returns>
    public static int LiquidAdds(GameSession session, int gathered, int hundredths)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gathered);
        ArgumentOutOfRangeException.ThrowIfNegative(hundredths);
        if (!Holds(session))
            return hundredths;
        long before = PartsOf(gathered), liquid = PartsOf(hundredths);

        // The parts are added as one word: a point carried out of the addition is lost to the shift that follows it.
        long part = ((before % PartsPerPoint) + (liquid % PartsPerPoint)) % PartsPerPoint;
        long shifted = part << 1;
        long whole = (before / PartsPerPoint) + (liquid / PartsPerPoint) + (shifted / PartsPerPoint);
        long after = whole * PartsPerPoint + (shifted % PartsPerPoint);
        return HundredthsOf(after) - gathered;
    }

    private static long PartsOf(int hundredths)
    {
        long scaled = (long)hundredths * PartsPerPoint;
        if (scaled % 100 != 0)
            throw new ArgumentOutOfRangeException(nameof(hundredths), hundredths, "Ongoing damage is a whole number of 65536ths of a point.");
        return scaled / 100;
    }

    /// <summary>The cartridge's 65536ths of a point as hundredths; a number that is no whole number of those throws.</summary>
    /// <param name="parts">The damage, in 65536ths of a point.</param>
    private static int HundredthsOf(long parts)
    {
        long scaled = parts * 100;
        if (scaled % PartsPerPoint != 0)
            throw new InvalidOperationException($"{parts} 65536ths of a point is no whole number of hundredths.");
        return checked((int)(scaled / PartsPerPoint));
    }
}
