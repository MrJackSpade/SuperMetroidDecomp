using Engine.Actors;
using Engine.Mods;
using Engine.Shared;

namespace Game;

/// <summary>
/// Collecting a suit: she is put at a fixed place of the screen and held there, bathed in light, while the suit
/// is put on, and then let go from there, still facing the screen (<see cref="StandingForwardState"/>). Laid over a state
/// whose movement goes on (<see cref="IGoesOnBeneathASuit"/>), it lets her go in that movement. It lasts as
/// long as the light (<see cref="SamusSuitLight"/>), as the cartridge's pickup does, and the suit is first seen on her
/// on the update the light shows it. Nothing can hurt her meanwhile, and everything else in the room waits.
/// </summary>
[ModOverridable]
public partial class CollectingSuitState : PlayerState, IUntouchable, IPlayerLook
{
    /// <summary>The look the player is shown in, by its name.</summary>
    public virtual string Look => "collecting_suit";

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <inheritdoc/>
    public override bool InControl => false;

    /// <summary>The taking of a suit is not paused.</summary>
    public override bool LetsPause => false;

    /// <inheritdoc/>
    public override bool InAnothersHands => true;

    /// <summary>
    /// She takes the front view's body with no feeling for room and at once, as the cartridge sets the front pose and its
    /// size outright as the pickup begins, and is put at her place of the screen. The body is taken here and not as the
    /// state is admitted (<see cref="PlayerState.EntersIn"/>), as one laid over another state is not.
    /// </summary>
    public override void Enter(Player owner)
    {
        owner.TakeFormOutright(Samus.FacingForward, atOnce: true);
        owner.StopAcross();
        owner.BeGivenSpeed(PixelVelocity.Zero);

        // She is put at a fixed place of the screen, by her whole pixels alone, and the view is told she stood there:
        // it follows none of the move.
        Engine.World.Camera view = owner.Room.Camera;
        SamusValues values = ((Samus)owner).Values;
        int across = view.View.Left + values.SuitCollectScreenPlace.X, down = view.View.Top + values.SuitCollectScreenPlace.Y;
        owner.Position = new PixelPosition(owner.Position.X.WithWhole(across), owner.Position.Y.WithWhole(down));
        view.TakePlayerToHaveStoodAtX(across);
        view.TakePlayerToHaveStoodAtY(down);

        // The suit's own sound is asked for as she is put there.
        owner.Room.Sounds.Request(Game.Data.Sounds.SuitAcquired, channel: "samus");
        var samus = (Samus)owner;
        samus.SuitLight.Begin(samus.SuitBeingPutOn);
        samus.SuitLight.PlaceFlair(samus);
        samus._drainCount.TakeSuitLightStage(samus.SuitLight.StageNumber);
    }

    /// <summary>
    /// Moves the light on, which keeps its stage in the count a crystal flash drains on, and once it has gone out lets her
    /// go as the update ends: as the state it was laid over goes on (<see cref="IGoesOnBeneathASuit.GoOnFromSuit"/>), and
    /// otherwise standing in the front view in her own hands until she is turned, as an elevator leaves her.
    /// </summary>
    /// <param name="owner">Samus, whose suit light it is, and who may have a flash or a windup covered beneath this.</param>
    /// <returns>Standing in the front view once the light is out; null until then, or where the flash has her back.</returns>
    public override PlayerState? Move(Player owner)
    {
        var samus = (Samus)owner;
        bool wasOut = samus.SuitLight.IsDone;
        if (samus.SuitLight.Step())
            samus.ShowSuitPutOn();
        // As the light goes out the music its suit's light asks for is asked for again, behind whatever music waits: the
        // Varia suit's asks for the item room's ($88:E258), the Gravity suit's for none ($88:E25F).
        if (!wasOut && samus.SuitLight.IsDone && samus.SuitLight.MusicAsItEnds is { } music)
            owner.Room.Session.Sounds.RequestMusic(music);
        samus._drainCount.TakeSuitLightStage(samus.SuitLight.StageNumber);
        if (!samus.SuitLight.IsDone || samus.WaitsToAnnounceSuit())
            return null;
        return owner.Covered is IGoesOnBeneathASuit goesOn ? goesOn.GoOnFromSuit(samus) : StandingForwardState.Of(owner);
    }

    /// <summary>However she leaves it, the suit is seen on her from then, and its item announced if that waited for it.</summary>
    /// <param name="owner">Samus, who is shown in the suit she put on.</param>
    public override void Exit(Player owner)
    {
        var samus = (Samus)owner;
        samus.ShowSuitPutOn();
        samus.AnnounceSuitNow();
        if (!samus.SuitLight.IsDone)
            samus.SuitLight.EndFlair();
    }
}
