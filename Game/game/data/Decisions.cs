using Engine.World;

namespace Game.Data;

/// <summary>
/// The decisions of play that are this game's own (<see cref="Decision"/>), beside those of any player's
/// (<see cref="Engine.Actors.PlayerDecisions"/>). Each is answered no by the game itself, which is the cartridge's way.
/// What Samus or a state of hers does another way is none of these: a mod's code takes the place of the member that does it.
/// </summary>
[Engine.Mods.ModNames("Decisions")]
public static class Decisions
{
    /// <summary>A heavy spike of an area without power hurts, as the Wrecked Ship's do before Phantoon is beaten.</summary>
    public static Decision HeavySpikesHurtUnpowered { get; } = new("heavy_spikes_hurt_unpowered");

    /// <summary>
    /// Whether the grapple beam takes hold of what its end meets, asked about each thing it meets: the room's terrain, an enemy, or one of
    /// the room's things. Code answers by <c>grapple_attaches(room, met, beneath)</c>, given a <c>GrappleMet</c> and the game's own answer,
    /// which is yes for the blocks and enemies made to be grappled. A yes has the line hold where it met the thing, moving with it, until it is
    /// gone, in place of whatever the line would have done to it; a no has the line do what it does to a thing it cannot hold.
    /// </summary>
    public static Decision GrappleAttaches { get; } = new("grapple_attaches");

    /// <summary>Her reserves keep what is left once she is full: a refill, by itself or poured on the pause screen, takes from them only what she needed and ends on the update after the last it gave, the first to give her nothing. The cartridge's empties them of the rest as she becomes full ($82:DC31, $82:AF4F).</summary>
    public static Decision ReservesKeepTheRest { get; } = new("reserves_keep_the_rest");

    /// <summary>The pouring of her reserves on the pause screen can be stopped: it stops as the selector leaves its line, not to go on by itself when the selector comes back, and at a press of confirm while it pours, the selector going back to the line above. The cartridge's goes on where it left off, and a press does nothing to it ($82:AF4F).</summary>
    public static Decision PouringCanStop { get; } = new("pouring_can_stop");

    /// <summary>Looking down the pause screen's suits for something she has can find the last of them, the Screw Attack. The cartridge's search gives up before it once it passes one she has not got ($82:B4C4).</summary>
    public static Decision SuitSearchReachesLast { get; } = new("suit_search_reaches_last");

    /// <summary>The X-ray scope shows in its cone, under the room's tiles, the backdrops that scroll with the room, the rock a room draws behind itself, in any room whose blocks it sees. The cartridge's shows none.</summary>
    public static Decision ScopeShowsRockBehind { get; } = new("scope_shows_rock_behind");

    /// <summary>The X-ray scope sees the blocks of a room its Firefleas darken as of any other, lifting their dark while it looks. The cartridge's sees none there ($91:D143). Such a room draws its rock behind itself, which the scope hides in a room it sees through unless it shows the rock behind too.</summary>
    public static Decision ScopeSeesThroughDarkenedRooms { get; } = new("scope_sees_through_darkened_rooms");

    /// <summary>A station's message that its work is done goes unsaid where the HUD's style tells of it (a look of the HUD's <c>tells_done</c>), and play goes on without waiting for it. Asked only with such a style.</summary>
    public static Decision HudTellsWorkDone { get; } = new("hud_tells_work_done");

    /// <summary>Ridley flying off from Ceres passes Samus by and throws her not aside. The cartridge's throws her toward the nearer side of the screen as he passes ($A6:AAD7).</summary>
    public static Decision RidleyGetawayLeavesSamusBe { get; } = new("ridley_getaway_leaves_samus_be");

    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<Decision> All { get; } =
    [
        HeavySpikesHurtUnpowered, GrappleAttaches, ReservesKeepTheRest, PouringCanStop, SuitSearchReachesLast,
        ScopeShowsRockBehind, ScopeSeesThroughDarkenedRooms, HudTellsWorkDone, RidleyGetawayLeavesSamusBe,
    ];
}
