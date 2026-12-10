using Engine.Actors;
using Engine.Core;

namespace Game.Settings;

/// <summary>
/// Super Metroid Redux's Heavy Physics (#4820), the REDUX page's WEIGHT: what the patch's optional Heavy Physics
/// (ShadowOne333/Super-Metroid-Redux, <c>code/Optional/HeavyPhysicsRedux.asm</c>) changes of how Samus moves and of
/// her bombs' fuse, each value here with the address the patch writes it at. Its changes to the title's demos are none
/// of this: the demos play as the cartridge's. Off by default, and set aside under TAS SYNC (<see cref="CartridgePlay"/>).
/// </summary>
/// <remarks>
/// It holds with or without Redux's physics (<see cref="ReduxPhysics"/>). With both, its values are written over
/// theirs, as the patch is laid over Redux: where both write a value, its value holds. The patch writes a speed's
/// whole pixels and leaves its part of a pixel as it was, and so do these.
/// </remarks>
public static class ReduxWeight
{
    /// <summary>Whether Redux's Heavy Physics holds in <paramref name="session"/>: the option is on and TAS SYNC is not.</summary>
    public static bool Holds(GameSession session) => CartridgePlay.Allows(session, PlayerSettings.ReduxWeight);

    /// <summary>The whole pixels her fall stops gaining speed at, in air and every liquid alike: seven in place of five ($90:910F).</summary>
    public const int FallSpeedLimit = 7;

    /// <summary>How long the fuse of a bomb or a power bomb she lays lasts: fifty updates in place of sixty ($90:BF9B).</summary>
    public const int BombFuse = 0x32;

    /// <summary>The name, in each medium's speeds, of the speed a bomb throws her up at.</summary>
    private const string BombJumpSpeed = "bomb_jump";

    /// <summary>
    /// The mediums she moves in under Heavy Physics: <paramref name="mediums"/> with what the patch writes into the table
    /// of physics ($90:9E93-$90:9EF5), the table of speed across in air ($90:9F71-$90:A049), and the limit of her fall.
    /// </summary>
    public static Godot.Collections.Array<PlayerMedium> MediumsFrom(IEnumerable<PlayerMedium> mediums)
    {
        var heavy = new Godot.Collections.Array<PlayerMedium>();
        foreach (PlayerMedium original in mediums)
        {
            PlayerMedium medium = original.Copied();
            medium.FallSpeedLimit = FallSpeedLimit;
            switch (medium.MediumName)
            {
                case PlayerMedium.Air:
                    // Gravity pulls her almost twice as hard: a part of a pixel of $3400 an update in place of $1C00
                    // ($90:9EA1).
                    medium.Gravity = Math.Floor(medium.Gravity) + 0x3400 / 65536.0;

                    // Her jumps start faster: six whole pixels in place of four, nine with the Hi-Jump Boots in place
                    // of six ($90:9EB9, $90:9EC5); her wall jumps seven in place of four, eight with the boots in place
                    // of five ($90:9ED1, $90:9EDD); and a bomb throws her up at three in place of two ($90:9EF5).
                    medium.JumpSpeed = WithWhole(medium.JumpSpeed, 6);
                    medium.BoostedJumpSpeed = WithWhole(medium.BoostedJumpSpeed, 9);
                    medium.WallJumpSpeed = WithWhole(medium.WallJumpSpeed, 7);
                    medium.BoostedWallJumpSpeed = WithWhole(medium.BoostedWallJumpSpeed, 8);
                    medium.Speeds[BombJumpSpeed] = WithWhole(medium.Speeds[BombJumpSpeed], 3);

                    // She goes faster across in the air: two whole pixels at most in place of one in a jump, a spin, a
                    // fall and the ball's fall, the spring ball's among them; three in the spring ball's jump and a
                    // wall jump ($90:9F71, $90:9F7D, $90:9FA1, $90:9FB9, $90:A031, $90:A03D, $90:A049).
                    MostAcross(medium, "jumping", 2);
                    MostAcross(medium, "spin_jumping", 2);
                    MostAcross(medium, "falling", 2);
                    MostAcross(medium, "crawling_in_air", 2);
                    MostAcross(medium, "crawling_jumping", 3);
                    MostAcross(medium, "wall_jumping", 3);
                    break;

                case "water":
                    // Her pictures are held two updates longer in water in place of three ($90:9E93).
                    medium.PictureHold = 2;
                    break;
            }

            heavy.Add(medium);
        }

        return heavy;
    }

    /// <summary>Sets the whole pixels of the most speed across a state's move values give, leaving its part of a pixel.</summary>
    private static void MostAcross(PlayerMedium medium, string state, int whole)
    {
        MoveValues values = medium.MovesFor(state);
        values.TopSpeed = WithWhole(values.TopSpeed, whole);
    }

    /// <summary><paramref name="speed"/> with <paramref name="whole"/> whole pixels and its own part of a pixel.</summary>
    private static double WithWhole(double speed, int whole) => whole + (speed - Math.Floor(speed));
}
