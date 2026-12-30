using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>Mother Brain's seeming death in her tank, the fall of its pipes, and the rising of her body.</summary>
/// <remarks>
/// Her data lists "tube_drops", the pipes that fall in turn: each the "effect" that shows it falling, or for one from
/// the "top", which hangs above the tank, the "shot" she launches it as; where it starts ("x", "y"); for one that falls
/// as an enemy how far down it falls ("floor") and its "half_width" and "half_height", by which it is solid to Samus
/// as it falls; the terrain "patch" that clears where it stood; how many updates pass before the next ("wait"); and
/// whether it is the "main" one, which carries her brain down with it and waits a "delay" before it falls. It also
/// lists "fake_death_explosions", "ascent_dust" and "sealed_wall_dust", the places of the blasts of her fall, the
/// dust of her rising and the dust of the wall shut behind Samus, and "sealed_wall_patches", "ceiling_patch" and
/// "mural_patches", which it names. What is listed in <see cref="ToldWhenLocked"/> is told "close" as Samus is held
/// still, after the pause that follows the wall's shutting. What changes her room for her is listed in
/// <see cref="ToldOfRoom"/>, and is told a word as each thing happens to her.
/// </remarks>
public partial class MotherBrain
{
    /// <summary>
    /// What is told "close" as Samus is held still once the wall has been shut behind her and a pause has passed: the
    /// part of the room the view is then kept out of. The cartridge shuts the view in with that hold, not with the wall.
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldWhenLocked { get; set; } = [];

    /// <summary>What is told "stop" as she seems to die: her Rinkas' sources.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> StoppedAsSheFalls { get; set; } = [];

    /// <summary>
    /// What changes her room for her. It is told "set_up" as her room is set up: the acid is sent on its rise. It is
    /// told "wall_off" as her seeming death begins: the way back is
    /// walled off, and her way out too where it stands open. It is told "flash_begins" as her room begins to flash: the
    /// ceiling's patch is laid and the acid drains. It is told "pipe_falls_" and a pipe's number, counted from none in
    /// the order they let go, the update after that pipe lets go: where it stood is cleared. It is told "brain_lands"
    /// as her brain comes to rest on the floor: the acid lies still. It is told "mural_shows_" and a row's number,
    /// counted from none, as that row of the wall behind her shows through. It is told "escape_begins" as the dust
    /// at her way out ends, after her death: the escape is recorded as started. It is told "way_out_opens" as she
    /// blows her way out open: the way out's patch is laid. It is told "flash_" and an image's number, counted from none,
    /// each update her room flashes: the room is shown in that image's colours, and "brain_lands" has it keep its steady
    /// grey. It is told "lights_out" as the giant Metroid is struck its last, and "lights_back_" and a step's number,
    /// counted from none, as the room's lights come back a step at a time.
    /// </summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldOfRoom { get; set; } = [];

    /// <summary>One of the pipes of her tank that let go, as her data gives it.</summary>
    /// <param name="Effect">The effect that shows it falling, by the data file of its timeline; null for a pipe from the top.</param>
    /// <param name="Shot">The name of the shot a pipe from the top is launched as; null for one that falls as an enemy.</param>
    /// <param name="X">How far across the room it starts, in pixels.</param>
    /// <param name="Y">How far down the room it starts, in pixels.</param>
    /// <param name="Floor">How far down the room it bursts, in pixels; nothing for the main one and for one from the top, which go by other rules.</param>
    /// <param name="Patch">The terrain patch that clears where it stood, which what she tells lays (<see cref="ToldOfRoom"/>).</param>
    /// <param name="Wait">How many updates pass before the next lets go.</param>
    /// <param name="Main">Whether it is the one that carries her brain down.</param>
    /// <param name="Delay">How many updates it hangs before it falls, once it has let go.</param>
    /// <param name="HalfSize">Half its width and height, by which it is solid to Samus, in pixels; null for one that is not.</param>
    protected internal sealed record TubeDrop(string? Effect, string? Shot, int X, int Y, int Floor, string Patch, int Wait, bool Main, int Delay, Vector2I? HalfSize);

    /// <summary>A pipe on its way down, of those that fall as the cartridge's enemies do.</summary>
    /// <param name="sprite">The effect that shows it.</param>
    /// <param name="drop">Which of her pipes it is.</param>
    protected internal sealed class FallingTube(Effect sprite, TubeDrop drop)
    {
        /// <summary>The effect that shows it, whose place is where it is.</summary>
        public Effect Sprite { get; } = sprite;

        /// <summary>What Samus stands on as it falls, for a pipe solid to her: one of her own colliders, kept on the pipe.</summary>
        public Collider? Solid { get; init; }

        /// <summary>
        /// Whether it waits for the next update to take its first step, as it does once made: it falls as one of the
        /// cartridge's enemies, and an enemy made on an update runs from the next.
        /// </summary>
        public bool WaitsForNextUpdate { get; set; } = true;

        /// <summary>Which of her pipes it is, with where it lands.</summary>
        public TubeDrop Drop { get; } = drop;

        /// <summary>How fast it falls, a little faster each update.</summary>
        public Pixels Speed { get; set; }

        /// <summary>How many more updates it hangs before it falls.</summary>
        public int Delay { get; set; }

        /// <summary>How many more updates until it next trails dust.</summary>
        public int SmokeWait { get; set; }

        /// <summary>The number in <see cref="MotherBrainValues.TubeSmokeAcross"/> of the place its last dust was left at.</summary>
        public int SmokePuff { get; set; }
    }

    /// <summary>The pipes of her tank that let go, in order.</summary>
    private readonly List<TubeDrop> _tubeDrops = [];

    /// <summary>The pipes on their way down now, those from the top, which are her shots, left out.</summary>
    private readonly List<FallingTube> _fallingTubes = [];

    /// <summary>One of the cartridge's enemy places after her own that her falling pipes take.</summary>
    protected internal sealed class PipePlace
    {
        /// <summary>The pipe that holds it, if one does.</summary>
        public FallingTube? Holder { get; set; }

        /// <summary>The part of a pixel, down, that what last held it left there.</summary>
        public int PartLeft { get; set; }
    }

    /// <summary>
    /// The enemy places her falling pipes take, in the cartridge's order: each pipe that falls as an enemy takes the
    /// first one free as it is made, and with her Zebetites gone those are the same few places each time. A place is
    /// given only whole pixels by what takes it, and a pipe that bursts is removed and not killed, so each pipe that
    /// takes a place starts with the part of a pixel the last one left there.
    /// </summary>
    private readonly List<PipePlace> _pipePlaces = [];

    /// <summary>
    /// The part of a pixel, down, left in the first of those places, which the giant Metroid takes last of all and
    /// arrives with: none where no pipe has held it since her fall began.
    /// </summary>
    internal virtual int PartOfAPixelLeftInFirstPlace
    {
        get => _pipePlaces.Count == 0 ? 0 : _pipePlaces[0].PartLeft;
        set
        {
            if (_pipePlaces.Count == 0)
                _pipePlaces.Add(new PipePlace());
            _pipePlaces[0].PartLeft = value;
        }
    }

    /// <summary>Where the blasts of her seeming death go off in the room, taken in turn over and over.</summary>
    private readonly List<PixelPosition> _fakeDeathExplosions = [];
    /// <summary>What sets off the blasts of her fake death, one every few updates at each of its places in turn.</summary>
    /// <remarks>Until her values are read it is one with no places, which sets nothing off; the one her values give takes its place.</remarks>
    private Emitter<PixelPosition> _fakeDeathBlasts = new(1, []);

    /// <summary>Where the dust of her rising is left in the room, taken in turn over and over.</summary>
    private readonly List<PixelPosition> _ascentDust = [];

    /// <summary>Where the wall shut behind Samus raises dust, all at once.</summary>
    private readonly List<PixelPosition> _sealedWallDust = [];

    /// <summary>The terrain patches that shut the wall behind Samus, which what she tells lays (<see cref="ToldOfRoom"/>).</summary>
    private readonly List<string> _sealedWallPatches = [];

    /// <summary>
    /// The terrain patches that have the wall behind her show through, a row each, in order, which what she tells lays
    /// (<see cref="ToldOfRoom"/>): she goes through as many rows as there are of them.
    /// </summary>
    private readonly List<string> _muralPatches = [];

    /// <summary>The terrain patch of the ceiling, which what she tells lays as the room begins to flash (<see cref="ToldOfRoom"/>).</summary>
    private string _ceilingPatch = "";

    /// <summary>The step of her seeming death she is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _descent;
    /// <summary>The hold her tubes' falling has on Samus, who can do nothing meanwhile.</summary>
    private readonly Hold _lock;

    /// <summary>A Mother Brain, with the hold that stops Samus as its tank comes down.</summary>
    public MotherBrain()
    {
        _thirdNeck = new StateMachine<MotherBrain>(this, new ThirdNeckInactive());
        _thirdWalk = new StateMachine<MotherBrain>(this, new Inactive());
        _descent = new StateMachine<MotherBrain>(this, new InitialPause());
        _ascent = new StateMachine<MotherBrain>(this, new DrawMural());
        _handBeam = new StateMachine<MotherBrain>(this, new BackUp());
        _attack = new StateMachine<MotherBrain>(this, new Choose());
        _fight = new StateMachine<MotherBrain>(this, new StretchingShakeHead());
        _death = new StateMachine<MotherBrain>(this, new DeathMoveToBackOfRoom());
        _third = new StateMachine<MotherBrain>(this, new RecoverMakeSomeDistance());
        _revival = new StateMachine<MotherBrain>(this, new InanimateGrey());
        _drain = new StateMachine<MotherBrain>(this, new TakenAback());
        _finishOff = new StateMachine<MotherBrain>(this, new AttackUntilSamusIsLow());
        _lock = NewHold(new Hold());
    }


    /// <summary>The step of her rising she is at, each stage of it a state of its own.</summary>
    private readonly StateMachine<MotherBrain> _ascent;

    /// <summary>The number in <see cref="_tubeDrops"/> of the pipe that lets go next, or has and is yet to be cleared from the terrain.</summary>
    private int _nextTube;

    /// <summary>The number in <see cref="_ascentDust"/> of the place the next dust is left at.</summary>
    private int _nextDust;

    /// <summary>Whether that pipe has let go, so that where it stood is cleared on the next update.</summary>
    private bool _tubeFallen;

    /// <summary>How many more updates until the next pipe lets go.</summary>
    private int _tubeWait;

    /// <summary>The number in <see cref="_muralPatches"/> of the next row to show through.</summary>
    private int _nextMural;

    /// <summary>The step of her greying that comes next, and as her colours return how many steps of that are left.</summary>
    private int _greyStep;

    /// <summary>How many more updates until that step.</summary>
    private int _greyWait;

    /// <summary>Whether the room flashes, from after the pauses until her brain lands.</summary>
    private bool _flashing;

    /// <summary>
    /// Her room's colours at each image of the flash her false death starts, each shown for
    /// <see cref="_roomFlashImageUpdates"/> updates, over and over, and the steady grey the room keeps once her brain
    /// lands ("room_flash": "images", "image_updates" and "grey").
    /// </summary>
    private readonly List<Engine.Ui.ColourChange> _roomFlash = [];

    /// <summary>How many updates each image of the room's flash is shown for.</summary>
    private int _roomFlashImageUpdates;

    /// <summary>The steady grey the room keeps once her brain has landed.</summary>
    private Engine.Ui.ColourChange _roomGrey = Engine.Ui.ColourChange.None;

    /// <summary>How many updates her room has flashed.</summary>
    private int _roomFlashed;

    /// <summary>The word that has her room shown in each image of its flash, by the image's number (<see cref="ToldOfRoom"/>).</summary>
    private string[] _roomFlashWords = [];

    /// <summary>
    /// Shows her room's flash one update further on, by telling what changes her room the image it has come to
    /// (<see cref="ToldOfRoom"/>). Its images are counted from the update it starts, which shows none, so the first is
    /// seen one update less than the rest.
    /// </summary>
    protected virtual void StepRoomFlash()
    {
        _roomFlashed++;
        this.Tell(ToldOfRoom, _roomFlashWords[_roomFlashed / _roomFlashImageUpdates % _roomFlashWords.Length]);
    }

    /// <summary>Takes what her values give of her seeming death and her rising, and then of the fights after them.</summary>
    /// <exception cref="InvalidDataException">A pipe is given half its width and not half its height.</exception>
    protected virtual void ReadFakeDeathValues()
    {
        _tubeDrops.Clear();
        _tubeDrops.AddRange(Values.TubeDrops.Select(drop => new TubeDrop(
            drop.Effect, drop.Shot, drop.X, drop.Y, drop.Floor ?? 0, drop.Patch, drop.Wait, drop.Main ?? false, drop.Delay ?? 0,
            drop.HalfWidth is { } halfWidth
                ? new Vector2I(halfWidth, drop.HalfHeight ?? throw new InvalidDataException("A drop of Mother Brain's tubes gives its half width and not its half height."))
                : null)));
        foreach ((List<PixelPosition> places, List<Point> given) in new[]
                 {
                     (_fakeDeathExplosions, Values.FakeDeathExplosions), (_ascentDust, Values.AscentDust), (_sealedWallDust, Values.SealedWallDust),
                 })
        {
            places.Clear();
            places.AddRange(given.Select(place => PixelPosition.FromWhole(place.X, place.Y)));
        }

        _fakeDeathBlasts = new Emitter<PixelPosition>(Values.FakeDeathBlastEvery, _fakeDeathExplosions);

        foreach ((List<string> patches, List<string> given) in new[] { (_sealedWallPatches, Values.SealedWallPatches), (_muralPatches, Values.MuralPatches) })
        {
            patches.Clear();
            patches.AddRange(given);
        }

        _ceilingPatch = Values.CeilingPatch;
        MotherBrainFlashData flash = Values.RoomFlash;
        _roomFlash.Clear();
        _roomFlash.AddRange(flash.Images.Select(Engine.Ui.ColourChange.From));
        _roomFlashWords = [.. Enumerable.Range(0, flash.Images.Count).Select(image => $"flash_{image}")];
        _roomFlashImageUpdates = flash.ImageUpdates;
        _roomGrey = Engine.Ui.ColourChange.From(flash.Grey);
        ReadLateFightValues();
    }

    /// <summary>
    /// Begins her seeming death: the way back is walled off, and so is her way out again where a randomizer's world has it
    /// stand open before her death opens it (#5058, Map Rando's <c>fix_mb_escape_door</c>).
    /// </summary>
    protected virtual void BeginDescent()
    {
        // What she tells takes her way out back where it stands open, and then lays the wall, each at the terrain's own turn.
        this.Tell(ToldOfRoom, "wall_off");
        foreach (PixelPosition dust in _sealedWallDust)
            Leave(Values.DustEffect, dust);
        CurrentStage = Stage.Descent;
        _descent.ChangeTo(new InitialPause());
    }

    /// <summary>Moves her seeming death on by one update; a pause that is set counts its first update at once.</summary>
    /// <param name="samus">The player, held still for a part of it.</param>
    protected virtual void StepDescent(Player samus)
    {
        // The room flashes, and she does not; she only greys.
        if (_flashing)
            StepRoomFlash();

        _descent.Step();
    }

    /// <summary>The wall behind Samus has just been shut, and the first pause is set.</summary>
    private sealed class InitialPause : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.PhaseTimer = motherBrain.Values.SealedPauseUpdates;
            motherBrain._descent.ChangeTo(new PauseBeforeLock());
            return new PauseBeforeLock().Step(motherBrain);
        }
    }

    /// <summary>A pause, at the end of which Samus is held as she is and the view is shut in.</summary>
    private sealed class PauseBeforeLock : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            Player samus = motherBrain.Room.Player;
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._descent.Current;

            // The cartridge's lock here stops her as she is, in the air or mid-stride, and letting go has her go on.
            motherBrain._lock.TakeAsTheyAre(samus, shownStill: true);
            // The view is shut in with the hold.
            motherBrain.Tell(motherBrain.ToldWhenLocked, "close");
            motherBrain.PhaseTimer = motherBrain.Values.LockedPauseUpdates;
            motherBrain._descent.ChangeTo(new PauseBeforeMusic());
            return new PauseBeforeMusic().Step(motherBrain);
        }
    }

    /// <summary>A pause, at the end of which the music stops and her own is loaded.</summary>
    private sealed class PauseBeforeMusic : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._descent.Current;
            motherBrain.Room.Sounds.RequestMusic("");
            Compatibility.CartridgeSounds.Of(motherBrain.Room.Session).AskMusicSet(Game.Data.MusicSets.MotherBrain);
            motherBrain.PhaseTimer = motherBrain.Values.MusicPauseUpdates;
            motherBrain._descent.ChangeTo(new PauseBeforeUnlock());
            return new PauseBeforeUnlock().Step(motherBrain);
        }
    }

    /// <summary>A pause, at the end of which Samus is let go.</summary>
    private sealed class PauseBeforeUnlock : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._descent.Current;
            motherBrain._lock.LetGo();
            motherBrain.PhaseTimer = motherBrain.Values.UnlockedPauseUpdates;
            motherBrain._descent.ChangeTo(new PauseBeforeFlash());
            return new PauseBeforeFlash().Step(motherBrain);
        }
    }

    /// <summary>A pause, at the end of which the room begins to flash and the acid to drain.</summary>
    private sealed class PauseBeforeFlash : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._descent.Current;
            (motherBrain._flashing, motherBrain._roomFlashed) = (true, 0);
            // What she tells sets the acid draining, and lays the ceiling's patch at the terrain's own turn.
            motherBrain.Tell(motherBrain.ToldOfRoom, "flash_begins");
            (motherBrain._nextTube, motherBrain._tubeFallen, motherBrain._tubeWait) = (0, false, 1);
            motherBrain._pipePlaces.Clear();
            (motherBrain._greyStep, motherBrain._greyWait) = (0, 1);
            motherBrain._descent.ChangeTo(new DescentFadeToGrey());
            return motherBrain._descent.Current;
        }
    }

    /// <summary>Her brain greys a step at a time as her tank's pipes begin to fall.</summary>
    private sealed class DescentFadeToGrey : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override string Name => "FadeToGrey";

        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            // Each step of her brain's grey shows from the update it is reached on.
            if (--motherBrain._greyWait <= 0)
            {
                motherBrain._greyWait = motherBrain.Values.FakeDeathGreyStepUpdates;
                motherBrain.Colours.ShowFakeDeathGrey(motherBrain._greyStep);
                if (++motherBrain._greyStep >= motherBrain.Colours.FakeDeathSteps)
                    motherBrain._descent.ChangeTo(new CollapseTubes());
            }

            motherBrain.StepTubeCollapse();
            motherBrain.StepFakeDeathExplosions();
            return motherBrain._descent.Current;
        }
    }

    /// <summary>Her brain is grey, and the rest of the pipes fall, the last carrying it down.</summary>
    private sealed class CollapseTubes : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.StepTubeCollapse();
            motherBrain.StepFakeDeathExplosions();
            return motherBrain._descent.Current;
        }
    }

    /// <summary>A blast goes off every few updates, at places that come round in turn; as often as not it is only smoke.</summary>
    protected virtual void StepFakeDeathExplosions()
    {
        if (_fakeDeathBlasts.Step() is not { } at)
            return;
        Leave((Random.Last.Number & 0xFFFF) < Values.FakeDeathSmokeChance ? Values.SmokeEffect : Values.ExplosionEffect, at);
        Sound(Values.ExplosionSound);
    }

    /// <summary>The pipes of her tank let go one after another; where each stood is cleared the update after it falls.</summary>
    protected virtual void StepTubeCollapse()
    {
        if (_nextTube >= _tubeDrops.Count)
            return;
        TubeDrop drop = _tubeDrops[_nextTube];
        if (!_tubeFallen)
        {
            if (_nextTube > 0 && --_tubeWait > 0)
                return;
            _tubeFallen = true;

            // A pipe about the top of her tank is one of her shots, as on the cartridge: it falls itself, and one the
            // room has no place for is not launched, nor raises its dust.
            PixelPosition from = PixelPosition.FromWhole(drop.X, drop.Y);
            if (drop.Shot is { } shot)
            {
                if (!Room.HasFreePlace)
                    return;
                Fire(shot, from, PixelVelocity.Zero);
                Leave(Values.DustEffect, PixelPosition.FromWhole(drop.X, drop.Y + Values.TopTubeDustBelow));
                return;
            }

            if (LeaveEffect(drop.Effect ?? throw new InvalidOperationException("A pipe of Mother Brain's tank that is not launched has no effect to show it."), from) is not { } sprite)
                return;
            var tube = new FallingTube(sprite, drop) { Delay = drop.Delay, Solid = SolidFor(drop) };
            KeepSolidOn(tube);

            // The pipe takes the first of her pipes' places that is free, and starts with what was left there.
            PipePlace place = _pipePlaces.FirstOrDefault(free => free.Holder is null) ?? new PipePlace();
            if (!_pipePlaces.Contains(place))
                _pipePlaces.Add(place);
            place.Holder = tube;
            tube.Sprite.Position = new PixelPosition(tube.Sprite.Position.X, tube.Sprite.Position.Y.WithFraction(place.PartLeft));

            _fallingTubes.Add(tube);
            return;
        }

        // What she tells clears where the pipe stood, at the terrain's own turn.
        this.Tell(ToldOfRoom, $"pipe_falls_{_nextTube}");
        _tubeWait = drop.Wait;
        _tubeFallen = false;
        _nextTube++;
    }

    /// <summary>
    /// Lets the falling pipes fall, once her own step and her push are over: on the cartridge each is an enemy of its
    /// own, taking its turn after hers. The main one carries her brain down; where it lands, her body is waiting.
    /// </summary>
    protected virtual void StepFallingTubes()
    {
        Pixels gravity = Values.TubeGravity;
        foreach (FallingTube tube in _fallingTubes.ToList())
        {
            if (tube.WaitsForNextUpdate)
            {
                tube.WaitsForNextUpdate = false;
                continue;
            }

            if (tube.Delay > 0 && --tube.Delay > 0)
                continue;
            tube.Speed += gravity;
            tube.Sprite.Position += new PixelOffset(Pixels.Zero, tube.Speed);
            int y = tube.Sprite.Position.Y.Whole;
            KeepSolidOn(tube);
            bool landed;
            if (tube.Drop.Main)
            {
                tube.Sprite.Visible = y < Values.MainTubeHiddenBelow;
                HeadPosition = new PixelPosition(HeadPosition.X, Pixels.FromWhole(y - Values.BrainAboveMainTube));
                landed = HeadPosition.Y.Whole >= Values.BrainFloor;
            }
            else
            {
                landed = y >= tube.Drop.Floor;
            }

            if (!landed)
            {
                // Only the pipes that stood about the tank trail dust as they fall.
                if (tube.SmokeWait > 0 && --tube.SmokeWait > 0)
                    continue;
                tube.SmokeWait = Values.TubeSmokeEvery;
                tube.SmokePuff = (tube.SmokePuff + 1) % Values.TubeSmokeAcross.Length;
                Leave(Values.DustEffect, PixelPosition.FromWhole(tube.Sprite.Position.X.Whole + Values.TubeSmokeAcross[tube.SmokePuff], Values.TubeSmokeY));
                continue;
            }

            if (tube.Drop.Main)
                LandBrain();

            // It is gone before what it ends in is left.
            Room.Remove(tube.Sprite);
            _fallingTubes.Remove(tube);
            if (tube.Solid is { } solid)
            {
                Room.Collision.Unregister(solid);
                solid.QueueFree();
            }

            // It bursts.
            Leave(Values.ExplosionEffect, tube.Sprite.Position);
            Sound(Values.ExplosionSound);
            PipePlace held = _pipePlaces.Single(place => ReferenceEquals(place.Holder, tube));
            (held.Holder, held.PartLeft) = (null, tube.Sprite.Position.Y.Fraction);
        }
    }

    /// <summary>
    /// The solid a pipe that falls as one of the cartridge's enemies stands as, solid to Samus by its radius about
    /// where it starts; none for a pipe from the top, which is one of the cartridge's shots.
    /// </summary>
    /// <param name="drop">The pipe, whose half size is the solid's.</param>
    /// <returns>The solid; none for a pipe that stands as nothing.</returns>
    protected virtual Collider? SolidFor(TubeDrop drop)
    {
        if (drop.HalfSize is not { } half)
            return null;
        var solid = new Collider { Name = $"TubeSolid{_nextTube}", Role = ColliderRole.Solid, Size = new Vector2I(half.X * 2, half.Y * 2) };
        AddChild(solid);
        Room.Collision.Register(solid);
        return solid;
    }

    /// <summary>Keeps a falling pipe's solid about the pipe, wherever she herself is.</summary>
    /// <param name="tube">The pipe; one with no solid is left as it is.</param>
    protected virtual void KeepSolidOn(FallingTube tube)
    {
        if (tube.Solid is not { } solid || tube.Drop.HalfSize is not { } half)
            return;
        PixelPosition at = tube.Sprite.Position;
        solid.Rect = new PixelRect(at.X.Whole - half.X - Position.X.Whole, at.Y.Whole - half.Y - Position.Y.Whole, half.X * 2, half.Y * 2);
    }

    /// <summary>Her brain comes to rest on the floor, and the room is still.</summary>
    protected virtual void LandBrain()
    {
        // The room's flash stops, and it keeps its steady grey; the acid lies still from the next update on. What she
        // tells does both, the acid first.
        _flashing = false;
        this.Tell(ToldOfRoom, "brain_lands");
        Room.Shake(Values.BrainLandsShakeStrength, Values.BrainLandsShakeUpdates, ShakeWay.Down, ShakeReach.Everything);
        HeadPosition = new PixelPosition(HeadPosition.X, Pixels.FromWhole(Values.BrainFloor));
        Position = PixelPosition.FromWhole(StandingPlace.X, StandingPlace.Y);
        (LowerNeck, UpperNeck, NeckTurn) = (Values.LandedLowerNeck * 256, Values.LandedUpperNeck * 256, Values.NeckSteady);
        CurrentStage = Stage.Ascent;
        _ascent.ChangeTo(new DrawMural());
        _nextMural = 0;
    }

    /// <summary>Moves her rising on by one update, at the end of which her second fight begins.</summary>
    protected virtual void StepAscent()
    {
        _ascent.Step();
    }

    /// <summary>The wall behind her shows through, a few rows an update.</summary>
    private sealed class DrawMural : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            // The wall behind her shows through, two rows an update. Each is a room object of hers on the
            // cartridge, which changes the room once Samus has moved: here what she tells lays it, at the terrain's
            // own turn.
            for (int row = 0; row < motherBrain.Values.MuralRowsAnUpdate && motherBrain._nextMural < motherBrain._muralPatches.Count; row++)
                motherBrain.Tell(motherBrain.ToldOfRoom, $"mural_shows_{motherBrain._nextMural++}");
            if (motherBrain._nextMural >= motherBrain._muralPatches.Count)
                motherBrain._ascent.ChangeTo(new SetUpBody());
            return motherBrain._ascent.Current;
        }
    }

    /// <summary>The colours of her second phase are shown.</summary>
    private sealed class SetUpBody : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            // Her second phase's colours are loaded as her body is set up.
            motherBrain.Colours.ShowSecondPhase();
            motherBrain._ascent.ChangeTo(new SetUpBrain());
            return motherBrain._ascent.Current;
        }
    }

    /// <summary>Her brain is set on her neck with the health of her second phase.</summary>
    private sealed class SetUpBrain : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.BrainOnNeck = true;
            motherBrain.BodyTouches = false;
            motherBrain.HeadHealth = motherBrain.Values.SecondPhaseHealth;
            motherBrain.PhaseTimer = motherBrain.Values.SuspenseUpdates;
            motherBrain._ascent.ChangeTo(new PauseForSuspense());
            return new PauseForSuspense().Step(motherBrain);
        }
    }

    /// <summary>A pause in which nothing stirs.</summary>
    private sealed class PauseForSuspense : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._ascent.Current;
            motherBrain.PhaseTimer = motherBrain.Values.BeforeHeadShowsUpdates;
            motherBrain._ascent.ChangeTo(new PrepareForRising());
            return new PrepareForRising().Step(motherBrain);
        }
    }

    /// <summary>A pause, at the end of which her brain shows as a whole head.</summary>
    private sealed class PrepareForRising : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._ascent.Current;
            motherBrain.PlayHead("whole_head_mouth_closed");
            motherBrain.PhaseTimer = motherBrain.Values.HeadShownUpdates;
            motherBrain._ascent.ChangeTo(new WaitBeforePause());
            return new WaitBeforePause().Step(motherBrain);
        }
    }

    /// <summary>A short pause before the long one.</summary>
    private sealed class WaitBeforePause : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._ascent.Current;
            motherBrain.PhaseTimer = motherBrain.Values.BeforeRisingUpdates;
            motherBrain._ascent.ChangeTo(new ContinuePausing());
            return new ContinuePausing().Step(motherBrain);
        }
    }

    /// <summary>A long pause, at the end of which her body is under the floor and can be met.</summary>
    private sealed class ContinuePausing : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (--motherBrain.PhaseTimer > 0)
                return motherBrain._ascent.Current;
            motherBrain.Position = PixelPosition.FromWhole(motherBrain.StandingPlace.X, motherBrain.StandingPlace.Y);
            (motherBrain.BodyTouches, motherBrain.BrainTouches, motherBrain.NeckTouches) = (true, true, true);
            motherBrain._ascent.ChangeTo(new StartRising());
            return motherBrain._ascent.Current;
        }
    }

    /// <summary>Her body is shown crouched, the fight's music is asked for and the room begins to shake.</summary>
    private sealed class StartRising : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            motherBrain.Play("crouched", restart: true);
            motherBrain.Visual?.SetShown(true);
            motherBrain.Position = PixelPosition.FromWhole(motherBrain.StandingPlace.X, motherBrain.StandingPlace.Y);
            motherBrain.AskFightMusic();
            motherBrain.Room.Shake(motherBrain.Values.RisingShakeStrength, motherBrain.Values.RisingShakeUpdates, ShakeWay.Both, ShakeReach.Tiles);
            (motherBrain.NeckTurn, motherBrain.NeckMoves, motherBrain.LowerNeckMove, motherBrain.UpperNeckMove) = (motherBrain.Values.NeckRising, true, NeckMove.Raise, NeckMove.Lower);
            motherBrain._ascent.ChangeTo(new Rise());
            return motherBrain._ascent.Current;
        }
    }

    /// <summary>She rises two pixels every fourth update, among dust.</summary>
    private sealed class Rise : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.Room.Clock.Updates % motherBrain.Values.RiseEvery != 0)
                return motherBrain._ascent.Current;
            if (motherBrain._ascentDust.Count > 0)
            {
                motherBrain.Leave(motherBrain.Random.Last.Part(8, 1) == 1 ? motherBrain.Values.BigDustEffect : motherBrain.Values.DustEffect, motherBrain._ascentDust[motherBrain._nextDust]);
                motherBrain._nextDust = (motherBrain._nextDust + 1) % motherBrain._ascentDust.Count;
                motherBrain.Sound(motherBrain.Values.AscentDustSound);
            }

            motherBrain.Position -= PixelOffset.FromWhole(0, motherBrain.Values.RiseStep);
            if (motherBrain.Position.Y.Whole > motherBrain.RisenY)
                return motherBrain._ascent.Current;
            motherBrain.Position = new PixelPosition(motherBrain.Position.X, Pixels.FromWhole(motherBrain.RisenY));
            motherBrain.Room.RunShake(0);
            motherBrain.Play("stand_after_crouch_slow", restart: true);
            motherBrain._ascent.ChangeTo(new WaitUntilStanding());
            return motherBrain._ascent.Current;
        }
    }

    /// <summary>She stands up from her crouch.</summary>
    private sealed class WaitUntilStanding : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            if (motherBrain.CurrentPose != Pose.Standing)
                return motherBrain._ascent.Current;
            (motherBrain._greyStep, motherBrain._greyWait) = (motherBrain.Colours.FakeDeathSteps, 1);
            motherBrain._ascent.ChangeTo(new ColoursReturn());
            return motherBrain._ascent.Current;
        }
    }

    /// <summary>Her colours come back out of the grey, after which the second fight begins.</summary>
    private sealed class ColoursReturn : State<MotherBrain>
    {
        /// <inheritdoc/>
        public override State<MotherBrain> Step(MotherBrain motherBrain)
        {
            // Each step of her colours' return shows for its updates, the last as well: the fight goes on only
            // on the update after the last has had them.
            if (--motherBrain._greyWait > 0)
                return motherBrain._ascent.Current;
            if (motherBrain._greyStep > 0)
            {
                motherBrain._greyWait = motherBrain.Values.FromGreyStepUpdates;
                motherBrain.Colours.ShowFakeDeathReturn(motherBrain.Colours.FakeDeathSteps - motherBrain._greyStep--);
                return motherBrain._ascent.Current;
            }

            motherBrain.CurrentForm = Form.SecondPhase;
            motherBrain.Drools = true;
            (motherBrain.LowerNeckMove, motherBrain.UpperNeckMove, motherBrain.NeckTurn) = (NeckMove.Lower, NeckMove.Lower, motherBrain.Values.NeckFast);
            motherBrain.CurrentStage = Stage.SecondPhase;
            motherBrain.PhaseTimer = motherBrain.Values.RisenPauseUpdates;
            motherBrain._fight.ChangeTo(new StretchingShakeHead());
            return motherBrain._ascent.Current;
        }
    }
}
