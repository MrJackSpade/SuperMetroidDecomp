using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Metroid: it homes in on Samus, clamps onto her head, and drains her energy for as long as it holds. Shots only
/// knock it back; ice freezes it once enough has landed, and only missiles hurt it while it is frozen. A power bomb's
/// blast hurts it frozen or not. A bomb set off while it holds her shakes it loose.
/// </summary>
/// <remarks>
/// Its timelines are "chasing", whose cue "cry" sounds one of its cries, and "draining"; "electricity" and "shell"
/// are for the visuals of those names. Its data lists its eight cries under "cries". Its reactions are what it takes
/// while frozen; unfrozen it takes only a power bomb's.
/// </remarks>
[ModOverridable]
public partial class Metroid : Enemy, Rooms.IShownAtRest
{
    /// <inheritdoc/>
    public override MetroidValues Values => (MetroidValues)base.Values;

    /// <inheritdoc/>
    protected override MetroidValues NewValues() => new();

    /// <summary>How much ice damage freezes it.</summary>
    [Export]
    public virtual int IceDamageToFreeze { get; set; }

    /// <summary>The moves it makes as a bomb shakes it loose, one an update, in pixels: a small square back to where it was.</summary>
    private static readonly (int X, int Y)[] EscapeMoves = [(2, 0), (0, 2), (-2, 0), (0, -2)];

    /// <summary>The sounds of its eight cries, by name, of which its cue "cry" sounds one at random.</summary>
    private readonly List<string> _cries = [];

    /// <summary>How it is moving, each stage of it a state of its own.</summary>
    private readonly StateMachine<Metroid> _moving;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Metroid()
    {
        _moving = new StateMachine<Metroid>(this, new Homing());
    }

    /// <summary>How many of <see cref="EscapeMoves"/> it has yet to make; they count down while it is frozen too.</summary>
    private int _escapeMovesLeft;

    /// <summary>How much more ice damage freezes it; none once it has frozen, so that any ice then freezes it again.</summary>
    private int _iceLeft;

    /// <summary>Whether what emptied its health was a missile or a super missile, which has it scatter more drops.</summary>
    private bool _killedByMissile;

    /// <summary>What steps the timeline of its visual "Electricity"; null until it has entered its room.</summary>
    private TimelinePlayer? _electricity;

    /// <summary>What steps the timeline of its visual "Shell"; null until it has entered its room.</summary>
    private TimelinePlayer? _shell;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _cries.Clear();
        _cries.AddRange(Values.Cries);
        if (_cries.Count != 8)
            throw new InvalidDataException("A Metroid must be given eight cries.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _iceLeft = IceDamageToFreeze;
        Play("chasing");
        _electricity = new TimelinePlayer(Timelines.Get("electricity"));
        _shell = new TimelinePlayer(Timelines.Get("shell"));
        // Its shell shows from its first update in the room, before its first turn (#4276).
        ShowShell();
    }

    /// <summary>What it shows as its room is entered, before anything in it has played: its brain as it begins to chase, and its shell over it, seen through as it is shown.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The pictures, the first beneath the others.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        return [Rooms.RestPicture.Of(content, GetNode<ActorVisual>("Visual"), Timelines.Get("chasing").Steps[0]),
            Rooms.RestPicture.Of(content, GetNode<ActorVisual>("Shell"), Timelines.Get("shell").Steps[0], strength: SeenThrough)];
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "cry")
            Sound(_cries[Random.Draw().Part(0, 3)]);
        else
            base.OnCue(cue);
    }

    /// <inheritdoc/>
    protected override Reaction ReactionTo(Hit hit, Collider part)
    {
        // Unfrozen, nothing hurts it but a power bomb's blast, which hurts it frozen or not; what a shot does to it
        // then is its own affair. A hit that does it no harm, frozen or not, only strikes it, as the cartridge's own
        // answer to a shot marks the shot without an impact: no dud is shown, and a plasma beam flies on.
        Reaction reaction = base.ReactionTo(hit, part) with { Touches = true };
        return IsFrozen || IsPowerBomb(hit) ? reaction : reaction.TakingNothing();
    }

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part) => Struck(hit);

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Collider part) => Struck(hit);

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        _killedByMissile = hit.CarriesAny([new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile)]);
        return true;
    }

    /// <summary>Whether <paramref name="hit"/> is a power bomb's blast.</summary>
    /// <param name="hit">Any hit that landed on it, told by its kinds.</param>
    /// <returns>True for a power bomb's.</returns>
    protected virtual bool IsPowerBomb(Hit hit) => hit.Carries(new HitKind(HitKinds.PowerBomb));

    /// <summary>
    /// What a hit that landed on it does unfrozen, beside any harm: a bomb shakes it loose from Samus, a power bomb's
    /// blast does no more to it, holding on or loose, and anything else knocks it back and may freeze it.
    /// </summary>
    /// <param name="hit">The hit: its kinds say what it does, and its damage how much of its ice counts toward freezing it.</param>
    protected virtual void Struck(Hit hit)
    {
        if (IsFrozen)
            return;
        if (_moving.Current is Attached)
        {
            // Only a bomb's burst shakes it loose, as the cartridge's shot reaction lets go for a bomb alone: a power
            // bomb's blast reaches it by the common reaction, which only harms it.
            if (!hit.Carries(new HitKind(HitKinds.Bomb)))
                return;
            _escapeMovesLeft = EscapeMoves.Length;
            _moving.ChangeTo(new Escaping());
            ((IDrained)Room.Player).SetDrainFlash(false);
            Play("chasing", restart: true);
            return;
        }

        // Loose, the blast only harms it, as the cartridge's blast gives it the common damage alone: it is not thrown
        // back, and its pulse runs on to its cry.
        if (IsPowerBomb(hit))
            return;

        // It is thrown back from what holds the first of her shots' places, whatever struck it, a bomb as much as a
        // shot, and from the room's corner when nothing holds that place; harder the further off that is.
        PixelPosition from = ((IShoots)Room.Player).FirstShotStands;
        Velocity = new PixelVelocity(
            Pixels.FromWhole(Position.X.Whole - from.X.Whole).Share(1, 8),
            Pixels.FromWhole(Position.Y.Whole - from.Y.Whole).Share(1, 8));
        _moving.ChangeTo(new Homing());
        Play("chasing", restart: true);
        if (hit.Carries(new HitKind(HitKinds.Ice)))
        {
            FlashFor(Values.IceFlashUpdates);
            if (hit.Damage >= _iceLeft)
            {
                _iceLeft = 0;
                BeginStatus(Frozen, Values.FrozenUpdates);
                return;
            }

            _iceLeft -= hit.Damage;
        }

        Sound(Values.RecoilSound);
    }

    /// <summary>
    /// The part of an energy it holds over from what it last drained: each of the cartridge's Metroids keeps its own,
    /// apart from Samus's and from the others'.
    /// </summary>
    private readonly Compatibility.EnergyFraction _drained = new();

    /// <summary>
    /// Drains one update's share of an energy from her, lessened by her suit, at once: a part more than it holds over
    /// takes a whole energy, with no hurt, flash or knockback.
    /// </summary>
    /// <param name="samus">The player it touches, whose suit lessens the share and whose energy is lost.</param>
    protected virtual void Drain(Player samus)
    {
        int taken = _drained.Take(Values.DrainHundredths, ((IDrained)samus).SuitDivisor, samus.Inventory.Amount(Inventory.Energy));
        if (taken > 0)
            samus.Drain(taken);
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        Player samus = Room.Player;
        int aimY = samus.Position.Y.Whole - Values.AimAbove;
        if (samus.BodyPowers.Any(power => power.IsActive))
        {
            // Samus's body, when it is a weapon, throws it off rather than hurting it.
            if (_moving.Current is Attached)
                return;
            Velocity = new PixelVelocity(
                Pixels.FromWhole(Position.X.Whole - samus.Position.X.Whole).Share(1, 4),
                Pixels.FromWhole(Position.Y.Whole - aimY).Share(1, 4));
            _moving.ChangeTo(new Homing());
            Play("chasing", restart: true);
            return;
        }

        if (_moving.Current is not Escaping)
        {
            if (Feeding.SoundIsDue(Room, Values.FeedingSoundEvery, Values.FeedingSoundLeastEnergy))
                Sound(Values.FeedingSound);
            Drain(samus);
        }

        if (_moving.Current is Attached or Escaping)
            return;
        _moving.ChangeTo(new ClosingStage());
        if (Math.Abs(Position.X.Whole - samus.Position.X.Whole) >= Values.LatchDistance || Math.Abs(Position.Y.Whole - aimY) >= Values.LatchDistance)
            return;
        _moving.ChangeTo(new Attached());

        // Fastened on, it has her flash for as long as it holds her.
        ((IDrained)Room.Player).SetDrainFlash(true);
        Play("draining", restart: true);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _moving.Step();

        Step(_electricity, "Electricity");
        StepShell();
    }

    /// <summary>It is pulled toward Samus, gathering speed.</summary>
    private sealed class Homing : State<Metroid>
    {
        /// <inheritdoc/>
        public override State<Metroid> Step(Metroid metroid)
        {
            int aimX = metroid.Target.X.Whole, aimY = metroid.Target.Y.Whole - metroid.Values.AimAbove;
            Pixels fastest = Pixels.FromWhole(metroid.Values.FastestChase);
            // It is pulled toward its aim, harder the further off it is.
            metroid.Fly(
                metroid.Limited(metroid.Velocity.X - metroid.Pull(metroid.Position.X.Whole - aimX), fastest),
                metroid.Limited(metroid.Velocity.Y - metroid.Pull(metroid.Position.Y.Whole - aimY), fastest));
            return metroid._moving.Current;
        }
    }

    /// <summary>It touches her, and closes on her head.</summary>
    private sealed class ClosingStage : State<Metroid>
    {
        /// <inheritdoc/>
        public override string Name => "Closing";

        /// <inheritdoc/>
        public override State<Metroid> Step(Metroid metroid)
        {
            int aimX = metroid.Target.X.Whole, aimY = metroid.Target.Y.Whole - metroid.Values.AimAbove;
            metroid.Fly(Pixels.FromWhole(metroid.Closing(aimX, metroid.Position.X.Whole)), Pixels.FromWhole(metroid.Closing(aimY, metroid.Position.Y.Whole)));
            return metroid._moving.Current;
        }
    }

    /// <summary>It is fastened on her head and goes where she goes.</summary>
    private sealed class Attached : State<Metroid>
    {
        /// <inheritdoc/>
        public override State<Metroid> Step(Metroid metroid)
        {
            int aimX = metroid.Target.X.Whole, aimY = metroid.Target.Y.Whole - metroid.Values.AimAbove;
            // Its whole pixels are held on her; the part of a pixel it had stays.
            metroid.Position = new PixelPosition(metroid.Position.X.WithWhole(aimX), metroid.Position.Y.WithWhole(aimY));
            metroid.Velocity = PixelVelocity.Zero;
            return metroid._moving.Current;
        }
    }

    /// <summary>A bomb has shaken it loose, and it makes its few moves away.</summary>
    private sealed class Escaping : State<Metroid>
    {
        /// <inheritdoc/>
        public override State<Metroid> Step(Metroid metroid)
        {
            (int x, int y) = EscapeMoves[^metroid._escapeMovesLeft];
            metroid.Position += PixelOffset.FromWhole(x, y);
            metroid.Velocity = PixelVelocity.Zero;
            if (--metroid._escapeMovesLeft == 0)
            {
                metroid._moving.ChangeTo(new Homing());
                metroid.Play("chasing", restart: true);
            }

            return metroid._moving.Current;
        }
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Frozen, it does not move, but a count of escape moves it was still making goes on, and on each turn it does it
    /// flashes; a count run out changes nothing more.
    /// </remarks>
    protected override void WhileFrozen()
    {
        if (_escapeMovesLeft == 0)
            return;
        _escapeMovesLeft--;
        FlashFor(Values.EscapeFlashUpdates);
    }

    /// <inheritdoc/>
    protected override void OnDied()
    {
        ((IDrained)Room.Player).SetDrainFlash(false);

        // Killed frozen by a missile, beside its death's own drop it leaves its full count more, scattered about, each
        // placed by a fresh random number. Killed by a power bomb's blast it leaves only its death's own.
        if (!_killedByMissile)
            return;
        DropScattered(Drops, Values.DropCount, new Engine.Shared.Scatter(PixelOffset.FromWhole(-16, -16), 0, 5, 8, 5), PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole));
    }

    /// <inheritdoc/>
    protected override void OnStatusBegan(string status)
    {
        // Frozen, its electricity and shell stand still on their first pictures.
        if (status != Frozen)
            return;
        _electricity = Restarted(_electricity, "Electricity");
        _shell = Restarted(_shell, "Shell");
    }

    /// <summary>Flies one update at the given speeds, down and then across, each stopped dead by whatever it meets.</summary>
    /// <param name="across">Its speed right, in pixels an update; left when less than nothing.</param>
    /// <param name="down">Its speed down, in pixels an update; up when less than nothing.</param>
    protected virtual void Fly(Pixels across, Pixels down)
    {
        Velocity = new PixelVelocity(Velocity.X, down);
        if (MoveDownBy(down).Blocked)
            Velocity = Velocity.WithY(Pixels.Zero);
        Velocity = Velocity.WithX(across);
        if (MoveAcrossBy(across).Blocked)
            Velocity = Velocity.WithX(Pixels.Zero);
    }

    /// <summary>One of its outer visuals' timelines started again and shown from its first step.</summary>
    /// <param name="player">What steps the visual's timeline now; null for none, which gives none back.</param>
    /// <param name="visual">The visual that shows it, by its node's name.</param>
    /// <returns>What steps the timeline, from its start; none where the visual has none.</returns>
    protected virtual TimelinePlayer? Restarted(TimelinePlayer? player, string visual)
    {
        if (player is null)
            return null;
        var restarted = new TimelinePlayer(player.Timeline);
        GetNodeOrNull<ActorVisual>(visual)?.Show(restarted.Shown);
        return restarted;
    }

    /// <summary>
    /// The pull toward its aim across a distance: a 1024th of the distance, counted in 256ths of a pixel and rounded
    /// down, as the cartridge's arithmetic rounds it: a distance of 53 pulls by 13 of them, and one of 53 the other
    /// way by 14.
    /// </summary>
    /// <param name="distance">How far past its aim it is along one axis, in whole pixels, right or down; what is given back is taken from its speed.</param>
    /// <returns>The pull, in pixels an update.</returns>
    protected virtual Pixels Pull(int distance) => MetroidPull.Over(distance);

    /// <summary>A speed held within the fastest either way.</summary>
    /// <param name="speed">The speed along one axis, in pixels an update.</param>
    /// <param name="fastest">The most it may be, right or left, down or up; not below nothing.</param>
    /// <returns>The speed, no faster than that either way.</returns>
    internal virtual Pixels Limited(Pixels speed, Pixels fastest) => MetroidPull.Limited(speed, fastest);

    /// <summary>The whole-pixel speed it closes at along one axis: flat out toward its aim, the distance counted round a 256-pixel span.</summary>
    /// <param name="aim">Where in the room its aim is along the axis, in pixels.</param>
    /// <param name="at">Where in the room it is itself along the axis, in pixels.</param>
    /// <returns>The speed, in whole pixels an update; less than nothing for left or up.</returns>
    protected virtual int Closing(int aim, int at)
    {
        int apart = (((aim - at) % 256) + 256) % 256;
        if (apart >= 128)
            apart -= 256;
        return Math.Clamp(32 * apart, -Values.FastestChase, Values.FastestChase);
    }

    /// <summary>Moves one of its outer visuals on by one update.</summary>
    /// <param name="player">What steps the visual's timeline; null for none, which moves nothing.</param>
    /// <param name="visual">The visual that shows it, by its node's name.</param>
    [ModName("step_visual")]
    protected virtual void Step(TimelinePlayer? player, string visual)
    {
        if (player is null || GetNodeOrNull<ActorVisual>(visual) is not { } shown)
            return;
        player.Step();
        shown.Show(player.Shown);
    }

    /// <summary>
    /// Steps its shell, which the cartridge shows every other update so that it is seen through: shown steadily instead,
    /// at half its strength, the picture it last showed held over the updates its timeline shows none, so it does not
    /// flash (the owner's, 2026-12-01). What it shows, and when its picture changes, are the timeline's.
    /// </summary>
    protected virtual void StepShell()
    {
        _shell?.Step();
        ShowShell();
    }

    /// <summary>Shows its shell as its timeline stands, at half its strength, holding the picture it last showed over a step that shows none.</summary>
    protected virtual void ShowShell()
    {
        if (_shell is null || GetNodeOrNull<ActorVisual>("Shell") is not { } shell)
            return;
        if (_shell.Shown.Picture.Length > 0)
            shell.Show(_shell.Shown);
        shell.SelfModulate = shell.SelfModulate with { A = SeenThrough };
    }

    /// <summary>How much of its shell is drawn: half, as the cartridge's every other update shows it.</summary>
    private const float SeenThrough = 0.5f;
}
