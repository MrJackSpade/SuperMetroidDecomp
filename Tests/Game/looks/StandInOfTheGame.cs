using Engine.Tests.Core;
using Game.Data;

namespace Game.Tests.Looks;

/// <summary>
/// The engine's stand-in player as a look of this game's sees it (#5669): it answers this game's names for what the player
/// is doing (<see cref="PlayerDoings"/>), doing none of what only Samus does.
/// </summary>
public partial class StandInOfTheGame : StandInPlayer
{
    /// <inheritdoc/>
    public override bool IsSeenDoing(string doing) => doing switch
    {
        PlayerDoings.SpinJumping or PlayerDoings.Boosting or PlayerDoings.Shinesparking or PlayerDoings.ScrewAttacking or PlayerDoings.CrystalFlashing => false,
        _ => base.IsSeenDoing(doing),
    };
}
