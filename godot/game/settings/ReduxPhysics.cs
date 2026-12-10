using Engine.Actors;
using Engine.Collision;
using Engine.Core;
using Engine.Shared;
using Engine.World;
using Game.Data;

namespace Game.Settings;

/// <summary>
/// Super Metroid Redux's physics (#4291), the REDUX page's PHYSICS: what the Redux patch's default build
/// (ShadowOne333/Super-Metroid-Redux, its <c>code/main.asm</c>) changes about how Samus moves, each value here with
/// the address the patch writes it at. Off by default, and set aside under TAS SYNC (<see cref="CartridgePlay"/>), with
/// which she moves as on the cartridge. The optional Heavy Physics is the page's WEIGHT (<see cref="ReduxWeight"/>), and
/// the patch's cooldowns its WEAPON COOLDOWN (<see cref="ReduxCooldown"/>).
/// </summary>
/// <remarks>
/// The rules Redux changes are asked about where Samus does each thing; the values it changes are these, and the
/// mediums she moves in are the cartridge's with Redux's changes (<see cref="MediumsFrom"/>).
/// </remarks>
public static class ReduxPhysics
{
    /// <summary>The name of the option, and of the rule a block of the room may hurt under only while Redux's physics hold.</summary>
    public const string Rule = "redux_physics";

    /// <summary>Whether Redux's physics hold in <paramref name="session"/>: the option is on and TAS SYNC is not.</summary>
    public static bool Holds(GameSession session) => CartridgePlay.Allows(session, PlayerSettings.ReduxPhysics);

    /// <summary>How near a wall must be for a wall jump: ten pixels in place of eight ($90:9E9F).</summary>
    public const int WallJumpReach = 10;

    /// <summary>How many updates a knockback from an enemy or its shot lasts: eight in place of five ($A0:9929, $A0:A57B).</summary>
    public const int EnemyKnockbackUpdates = 8;

    /// <summary>How long a shinespark's windup lasts: 58 updates in place of 30 ($90:D036).</summary>
    public const int ShinesparkWindupUpdates = 0x3A;

    /// <summary>How many stages one done stage of the speed booster's boost climbs: two in place of one ($90:8592).</summary>
    public const int BoostStageStep = 2;

    /// <summary>The pictures of her landing out of a plain jump or a fall, by how many updates each is held ($91:B22D).</summary>
    public static readonly int[] LandingPictures = [10, 10];

    /// <summary>The pictures of her landing out of a spin ($91:B235).</summary>
    public static readonly int[] SpinLandingPictures = [3, 10, 10];

    /// <summary>The pictures of her turn standing, aiming ahead ($91:B3BB, poses 25 and 26).</summary>
    public static readonly int[] StandingTurnPictures = [2, 1, 1];

    /// <summary>The pictures of every other turn: crouched, aiming, and in the air ($91:B3C3-$91:B47F).</summary>
    public static readonly int[] OtherTurnPictures = [1, 1, 1];

    /// <summary>
    /// How far a backflip lifts her on the update she goes into it: six pixels ($A0:FF00, the call of $90:F780 with
    /// -6), as every damage boost lifts her under Redux.
    /// </summary>
    public const int BackflipFirstLift = 6;

    /// <summary>
    /// How far she is lifted on an update of a damage boost after its first, by the count of its updates, which the
    /// patch keeps at $05D5 ($A0:FF00): five pixels on the first four, three on each up to the 36th, and none after.
    /// </summary>
    public static int BackflipLift(int count) => count switch
    {
        <= 0 => 0,
        >= 0x25 => 0,
        >= 5 => 3,
        _ => 5,
    };

    /// <summary>The run's speed a horizontal shinespark leaves her with when a slope turns it into a run ($94:B1F0).</summary>
    public const int SparkRestartDash = 9;

    /// <summary>How far up a horizontal shinespark that turns into a run is put ($94:B1F0, a move of -2).</summary>
    public const int SparkRestartLift = 2;

    /// <summary>The fuse of a bomb laid on the ground with down held: it goes off on the next update ($90:F750).</summary>
    public const int InstantBombFuse = 1;

    /// <summary>The whole pixels of upward speed a Super Missile fired straight down in the air gives her ($90:FAA0).</summary>
    public const int SuperMissileRecoil = 3;

    /// <summary>How long each picture of a spring ball's roll on the ground is held, out of liquid ($90:F6DA).</summary>
    private const int RollPictureUpdates = 3;

    /// <summary>How long each picture of the roll is held under water without the gravity suit ($90:F6DA).</summary>
    private const int SubmergedRollPictureUpdates = 7;

    /// <summary>How many pictures a ball's roll on the ground has before it starts again (the cartridge's $91:B378, eight and then its end).</summary>
    public const int RollPictures = 8;

    /// <summary>
    /// How long a picture of the spring ball's roll on the ground is held at <paramref name="runWhole"/> whole pixels of
    /// the run's speed: three updates less that speed, or seven under water without the gravity suit, at least one.
    /// </summary>
    public static int RollPictureLength(int runWhole, bool submerged) =>
        Math.Max(1, (submerged ? SubmergedRollPictureUpdates : RollPictureUpdates) - runWhole);

    /// <summary>The block whose surface is quicksand's, which Redux lets hold her in the air no longer.</summary>
    public const string QuicksandSurfaceBlock = "blocks/air_quicksand_surface.json";

    /// <summary>The block of a fast sandfall, which Redux lets pull her down no longer ($84:B4B6).</summary>
    public const string FastSandfallBlock = "blocks/air_fast_sandfall.json";

    /// <summary>
    /// What a sand block pulls her by, and the most it lets her rise at, under Redux: quicksand's surface pulls her
    /// nothing in the air, a 256th of a pixel with the gravity suit, and lets her rise at up to six pixels an update
    /// ($84:B48B, $84:B493); a fast sandfall pulls her nothing ($84:B4B6). Any other pull is as the cartridge's.
    /// </summary>
    public static (Pixels Pull, Pixels RiseLimit) SandPull(string block, bool moving, bool eased, Pixels pull, Pixels riseLimit) => block switch
    {
        QuicksandSurfaceBlock => (moving ? (eased ? Pixels.FromParts(0, Pixels.FractionsPerPixel / 256) : Pixels.Zero) : pull, Pixels.FromWhole(6)),
        FastSandfallBlock => (Pixels.Zero, riseLimit),
        _ => (pull, riseLimit),
    };

    /// <summary>
    /// Whether her move passes through <paramref name="solid"/> under Redux ($A0:FFD0): a frozen enemy, one solid only
    /// while frozen, met by a move that does not go down while her body attacks as the speed booster's boost, the
    /// shinespark or the screw attack. Its freeze runs out as she passes. A platform, and a frozen enemy landed on
    /// from above, stop her as on the cartridge.
    /// </summary>
    public static bool PassesFrozenEnemy(Collider solid, bool downward)
    {
        if (downward || solid.CollisionOwner is not Enemy enemy || !enemy.IsFrozen || enemy.IsSolidWhenNotFrozen || enemy.Room.Player is not Samus samus)
            return false;
        if (!new[] { HitKinds.SpeedBoost, HitKinds.Shinespark, HitKinds.ScrewAttack }.Any(kind => samus.Power(kind) is { IsActive: true }))
            return false;
        enemy.Thaw();
        return true;
    }

    /// <summary>The name, in each medium's speeds, of the speed a bomb throws her up at.</summary>
    private const string BombJumpSpeed = "bomb_jump";

    /// <summary>The names, in each medium's speeds, of the space jump's window of falling speed.</summary>
    private const string SpaceJumpLeastFall = "space_jump_least_fall", SpaceJumpMostFall = "space_jump_most_fall";

    /// <summary>
    /// The mediums she moves in under Redux: the cartridge's <paramref name="cartridge"/>, with what the patch writes
    /// into its table of physics ($90:9E8B) and its tables of speed across ($90:9F55, $90:A08D).
    /// </summary>
    public static Godot.Collections.Array<PlayerMedium> MediumsFrom(IEnumerable<PlayerMedium> cartridge)
    {
        var mediums = new Godot.Collections.Array<PlayerMedium>();
        foreach (PlayerMedium original in cartridge)
        {
            PlayerMedium medium = original.Copied();

            // The space jump works falling at from one to just under eight pixels an update, in air and in every
            // liquid alike ($90:9E97-$90:9E9D).
            medium.Speeds[SpaceJumpLeastFall] = 1;
            medium.Speeds[SpaceJumpMostFall] = 8;

            // The diagonal bomb jump gains twice as fast, up to four pixels an update ($90:9F27, $90:9F29).
            Move(medium, "bomb_jumping", acceleration: 0x6000 / 65536.0, top: 4);
            switch (medium.MediumName)
            {
                case PlayerMedium.Air:
                    // The spring ball in the air goes up to two and a quarter pixels across ($90:A031).
                    Move(medium, "crawling_jumping", top: 2.25);
                    break;

                case "water":
                    // Her pictures are held four updates longer in water in place of three ($90:9E93).
                    medium.PictureHold = 4;

                    // Her wall jumps leave the floor ($90:9ED3, $90:9EDF), and a bomb throws her up ($90:9EF7).
                    medium.WallJumpSpeed = 2.25;
                    medium.BoostedWallJumpSpeed = 2.5;
                    medium.Speeds[BombJumpSpeed] = 1.0625;

                    // A run in water gains four times as fast to a top of a pixel and three quarters, and stops
                    // almost at once; her jumps and the ball gain almost as in air ($90:A09B-$90:A173).
                    Move(medium, "running", acceleration: 0x1000 / 65536.0, top: 1.75, deceleration: 1 + 0x0800 / 65536.0);
                    Move(medium, "jumping", acceleration: 0xC700 / 65536.0);
                    Move(medium, "spin_jumping", acceleration: 0xFF00 / 65536.0);
                    Move(medium, "crawling", acceleration: 0x0600 / 65536.0);
                    Move(medium, "crawling_in_air", acceleration: 0xF000 / 65536.0);
                    Move(medium, "crawling_jumping", acceleration: 0xF000 / 65536.0);
                    break;

                case "lava" or "acid":
                    // Her jumps in lava and acid start a pixel faster ($90:9EBD, $90:9EC9), and a bomb throws her up
                    // two pixels more ($90:9EF9).
                    medium.JumpSpeed = 3.75;
                    medium.BoostedJumpSpeed = 4.5;
                    medium.Speeds[BombJumpSpeed] = 2.0625;
                    break;
            }

            mediums.Add(medium);
        }

        return mediums;
    }

    /// <summary>Changes what Redux changes of one set of a medium's move values, leaving the rest as they were.</summary>
    private static void Move(PlayerMedium medium, string state, double? acceleration = null, double? top = null, double? deceleration = null)
    {
        MoveValues values = medium.MovesFor(state);
        values.Acceleration = acceleration ?? values.Acceleration;
        values.TopSpeed = top ?? values.TopSpeed;
        values.Deceleration = deceleration ?? values.Deceleration;
    }
}
