using Engine.World;
using Game.Data;
using Godot;

namespace Game.Rooms.Norfair;

/// <summary>
/// The lava that chases Samus out once she has the Speed Booster (<see cref="ChasingLiquid"/>). Entering the hall from
/// the Speed Booster's room with it, the lava will rise once its wait is over; once she has run far enough left it
/// waits no longer, and at each of three lines she passes it is brought up to a height and made faster. When she has
/// passed them all the lava has been outrun, and it never comes again.
/// </summary>
public partial class SpeedBoosterLavaquake : ChasingLiquid
{
    /// <summary>The chase, as the hall has it until its room says otherwise.</summary>
    public SpeedBoosterLavaquake()
    {
        Needs = Equipment.SpeedBooster;
        StartsMovingAt = 2784;
        StartSpeed = 0.5;
        Rises = [new Vector3I(1835, 447, 176), new Vector3I(1290, 359, 224), new Vector3I(580, 256, 224)];
    }
}
