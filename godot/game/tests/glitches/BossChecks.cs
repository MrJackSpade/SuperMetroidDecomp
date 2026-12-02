using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Enemies;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// The bosses' fights as the cartridge's go, glitches included: Classic's technique verifications, each against the
/// original CPU's records its capture keeps.
/// </summary>
public sealed class BossChecks
{
    /// <summary>The scene of Phantoon's room.</summary>
    private const string PhantoonRoom = "res://game/rooms/wrecked_ship/phantoon.tscn";

    /// <summary>
    /// Phantoon's fight from his room's start: Up held, a turn right, a jump and two missiles up into his opening, then
    /// from 1640, 1650 or 1660 the way left held and a missile tried every 8 to 12 updates, with a jump held for 20 or
    /// none. Classic's Phantoon Doppler barrage (#400, its native capture <c>phantoon-doppler-native-01.csv</c>, 30
    /// cases); compared as <see cref="RunPhantoonFights"/> says.
    /// </summary>
    [Check]
    public void PhantoonDopplerBarragesMatchTheCartridge() => RunPhantoonFights("phantoon-doppler-native-01.csv", 30);

    /// <summary>
    /// The barrage begun at 1680 or 1710, every 9 to 11 updates, standing, or after a jump held for 20: a fourth hit
    /// after his eye begins to close keeps it open on the cartridge. Classic's Phantoon damage windows (#400,
    /// <c>phantoon-window-native-01.csv</c>, 4 cases).
    /// </summary>
    [Check]
    public void PhantoonDamageWindowsMatchTheCartridge() => RunPhantoonFights("phantoon-window-native-01.csv", 4);

    /// <summary>
    /// With 1,000 or 1,001 health left him, four missiles into his opening and a Super Missile selected and fired at
    /// 1720 or 1721: 600 of it on 600 left kills him in his swoop, on 601 enrages him, and a shot an update late misses
    /// his window. Classic's Phantoon Super Missile finisher (#400, <c>phantoon-finisher-native-01.csv</c>, 4 cases).
    /// </summary>
    [Check]
    public void PhantoonFinishersMatchTheCartridge() =>
        RunPhantoonFights("phantoon-finisher-native-01.csv", 4, (key, samus, phantoon) =>
        {
            samus.Inventory.SetCapacity(Amounts.Missiles, 10);
            samus.Inventory.Fill(Amounts.Missiles);
            samus.Inventory.SetCapacity(Amounts.SuperMissiles, 10);
            samus.Inventory.Fill(Amounts.SuperMissiles);
            phantoon.Health.Take(phantoon.Health.Current - key[1]);
        });

    /// <summary>
    /// The first missile of a spaced pattern at 1640 to 1700, the barrage every 10 or 11 updates from 80 after it, with
    /// the way left held throughout, from the barrage, every other ten updates, or one update only. Classic's Phantoon
    /// spaced-shot movement (#400, <c>phantoon-pattern-native-01.csv</c>, 56 cases).
    /// </summary>
    [Check]
    public void PhantoonSpacedShotMovementMatchesTheCartridge() => RunPhantoonFights("phantoon-pattern-native-01.csv", 56);

    /// <summary>
    /// The barrage from 1680 every 10 or 11 updates, the way left held from 1705 or 1710: a fourth hit moving keeps his
    /// eye open. Classic's Phantoon moving barrage (#400, <c>phantoon-moving-native-01.csv</c>, 4 cases).
    /// </summary>
    [Check]
    public void PhantoonMovingBarragesMatchTheCartridge() => RunPhantoonFights("phantoon-moving-native-01.csv", 4);

    /// <summary>
    /// One missile at 1565 from a jump let go at 1566 or 1574, and nothing after: her height as he steers his swoop
    /// takes him back into the room 19 pixels apart. Classic's Phantoon return (#400,
    /// <c>phantoon-return-native-01.csv</c>, 2 cases).
    /// </summary>
    [Check]
    public void PhantoonReturnsMatchTheCartridge() => RunPhantoonFights("phantoon-return-native-01.csv", 2);

    /// <summary>
    /// The opening's flames cleared with the beam, missiles selected after, two into his tracking eye and two spaced
    /// into his swoop, then the barrage from 1700 standing, walking, or in a two-update stutter, every 9 to 11 updates.
    /// Classic's Phantoon spaced and stuttered barrages (#400, <c>phantoon-spaced-native-a.csv</c>, 5 cases).
    /// </summary>
    [Check]
    public void PhantoonStutteredBarragesMatchTheCartridge() => RunPhantoonFights("phantoon-spaced-native-a.csv", 5);

    /// <summary>
    /// With 500, 700 or 2,500 health left him and the X-ray Scope had, a missile into his opening, the Super Missile
    /// selected, and one fired at 1576, 1577 or 1578: a Super Missile on the update his window opens skips his rage.
    /// Classic's Phantoon enrage skip (#401, <c>phantoon-enrage-native-01.csv</c>, 9 cases).
    /// </summary>
    [Check]
    public void PhantoonEnrageSkipsMatchTheCartridge() =>
        RunPhantoonFights("phantoon-enrage-native-01.csv", 9, (key, samus, phantoon) =>
        {
            samus.Inventory.Grant(Equipment.XrayScope);
            samus.Inventory.SetCapacity(Amounts.Missiles, 10);
            samus.Inventory.Fill(Amounts.Missiles);
            samus.Inventory.SetCapacity(Amounts.SuperMissiles, 10);
            samus.Inventory.Fill(Amounts.SuperMissiles);
            phantoon.Health.Take(phantoon.Health.Current - key[1]);
        });

    /// <summary>
    /// With the X-ray Scope and the Charge Beam, the Plasma Beam or not, a missile into his opening, the beam charged
    /// for 90 updates and let go at one of six updates about his window, and then, but in one case, the scope held up
    /// for 60 of every 64 updates once the shot has hit: the charged Plasma's hits as the scope stops time. Classic's
    /// X-Plasma on Phantoon (#402, <c>phantoon-fired-native-final.csv</c>, 8 cases).
    /// </summary>
    [Check]
    public void PhantoonXPlasmaMatchesTheCartridge() =>
        RunPhantoonFights("phantoon-fired-native-final.csv", 8, (key, samus, phantoon) =>
        {
            samus.Inventory.Grant(Equipment.XrayScope);
            samus.Inventory.Grant(Equipment.ChargeBeam);
            if (key[2] == 1)
                samus.Inventory.Grant(Equipment.PlasmaBeam);
            samus.Inventory.SetCapacity(Amounts.Missiles, 10);
            samus.Inventory.Fill(Amounts.Missiles);
        });

    /// <summary>
    /// Plays each case of one of Classic's Phantoon captures (in <c>phantoon.zip</c>), keyed by its first three
    /// columns: his room from its start as the probe set it up, the random number at $61, Samus at 128,187 facing right
    /// with the Varia Suit, no beams, 100 missiles and 999 energy, or as <paramref name="setUp"/> changes them, and the
    /// input the probe recorded on each update. Her place and energy, his place and health, and the places of what the
    /// enemies launch and leave match the original CPU's on every update.
    /// </summary>
    private static void RunPhantoonFights(string entry, int cases, Action<int[], Samus, Phantoon>? setUp = null)
    {
        const string zip = "phantoon.zip";
        string[] lines = Lines(zip, entry);
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        int[] keys = [0, 1, 2];
        (int Id, int X, int Y)[] flameColumns = [.. Enumerable.Range(0, 18).Select(place => (Column($"p{place}_id"), Column($"p{place}_x"), Column($"p{place}_y")))];
        (int frameColumn, int healthColumn, int xColumn, int yColumn, int samusXColumn, int samusYColumn, int samusHealthColumn) =
            (Column("frame"), Column("health"), Column("x"), Column("y"), Column("samusX"), Column("samusY"), Column("samusHealth"));
        // The probe wrote its input word in decimal, where the captures' readers take it in hexadecimal.
        int inputColumn = Column("input");
        var groups = lines.Skip(1).Select(line => line.Split(','))
            .Select(fields => { fields[inputColumn] = int.Parse(fields[inputColumn], System.Globalization.CultureInfo.InvariantCulture).ToString("X4"); return fields; })
            .GroupBy(fields => string.Join(",", keys.Select(column => fields[column]))).ToList();
        Expect.Equal(cases, groups.Count);
        foreach (var group in groups)
        {
            var recorded = new CaptureCase(header, [.. group]);
            int[] key = [.. group.Key.Split(',').Select(int.Parse)];
            using var play = new GlitchPlay(PhantoonRoom, PixelPosition.FromWhole(128, 187), Facing.Right, viewAt: (32, 21));
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.VariaSuit);
            samus.Inventory.SetCapacity(Amounts.Energy, 999);
            samus.Inventory.Fill(Amounts.Energy);
            samus.Inventory.SetCapacity(Amounts.Missiles, 100);
            samus.Inventory.Fill(Amounts.Missiles);
            // The play's first update enters the room's enemies, which the probe's set-up did before its first row.
            play.Step();
            play.Session.Random.Restart(0x61);
            Phantoon phantoon = play.Room.Enemies.OfType<Phantoon>().Single();
            setUp?.Invoke(key, samus, phantoon);
            foreach (string[] fields in recorded.Rows)
            {
                int frame = int.Parse(fields[frameColumn], System.Globalization.CultureInfo.InvariantCulture);
                play.Step(recorded.Held(frame));
                // The cartridge's enemy projectile places hold his flames, the drops they leave and a drop's empty pause:
                // the game's places of what the enemies launch and leave.
                string held = string.Join(" ", play.Room.PlaceHolders.Select(PlaceHolderAt).Select(at => (X: at.X.Whole & 0xffff, Y: at.Y.Whole & 0xffff)).Order());
                string recordedHeld = string.Join(" ", flameColumns.Where(column => fields[column.Id] != "0")
                    .Select(column => (X: int.Parse(fields[column.X]), Y: int.Parse(fields[column.Y]))).Order());
                // Places are written as the cartridge writes its words: one left of the room is a word near 65536.
                string actual = $"{samus.Position.X.Whole & 0xffff},{samus.Position.Y.Whole & 0xffff},{samus.Inventory.Amount(Amounts.Energy)}," +
                    $"{phantoon.Position.X.Whole & 0xffff},{phantoon.Position.Y.Whole & 0xffff},{phantoon.Health.Current},[{held}]";
                string expected = $"{fields[samusXColumn]},{fields[samusYColumn]},{fields[samusHealthColumn]},{fields[xColumn]},{fields[yColumn]},{fields[healthColumn]},[{recordedHeld}]";
                if (actual != expected)
                {
                    throw new CheckFailedException($"{zip} case {group.Key} frame {frame}: samusX,samusY,samusHealth,x,y,health,[places] expected {expected}, " +
                        $"got {actual}, Samus in {samus.State.GetType().Name}.");
                }
            }
        }
    }

    /// <summary>Where something holding one of the places of what the enemies launch and leave is.</summary>
    private static PixelPosition PlaceHolderAt(IRoomEntity holder) => holder switch
    {
        Projectile projectile => projectile.Position,
        Pickup pickup => pickup.Position,
        Effect effect => effect.Position,
        _ => throw new CheckFailedException($"A {holder.GetType().Name} holds one of the room's places, which the check does not place."),
    };
}
