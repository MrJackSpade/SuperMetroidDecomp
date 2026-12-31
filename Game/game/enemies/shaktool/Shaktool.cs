using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Shaktool: a digging machine, a chain of seven parts with a saw at each end and its head in the middle. One saw
/// stays put while the rest of the chain curls round it and straightens out ahead; when the far saw meets a wall the
/// chain pauses, each part nodding in its turn, and either turns end for end or curls back the other way. Its far saw
/// cuts through what it is made to cut as it moves, and so it digs its way along. Only its saws can be shot, each with
/// health of its own: its arms and its head take no notice of Samus or her shots, as the cartridge's do. The first saw
/// destroyed takes the whole machine with it.
/// <para>It has an attack, which the cartridge holds and cut off from ever beginning ($AA:DAE4, $AA:D99F), and which it makes
/// only where <see cref="Attacks"/> says so, for mods (#5472): now and then as it curls, the chain stops, its head recoils and
/// fires three orbs the way it points, and its arms recoil after it, before it goes on.</para>
/// </summary>
/// <remarks>
/// <code>
/// "parts": [ { "angle": 0, "turn": 0, "look": "saw", "bob": "saw_bob", "attack": "saw_attack" }, ... ],
/// "orbit": [ 0, 0.29, ... ]
/// </code>
/// "parts" lists its seven parts in order: the angle each starts at about the part before it and how fast it turns,
/// both in 256ths of an angle step, the timeline it shows, the timeline it plays when the chain stops at a wall, and the
/// one it plays when the chain stops to attack.
/// A part's timeline may hold steps with no picture, which leave the part as it was shown; its cues are "lower" and
/// "raise", which nudge the part a pixel away from the way the chain will go and back, "recoil" and "recover", which
/// nudge it a pixel away from the way the head points and back, "fire_orbs", which fires "orb_lead", "orb_middle" and
/// "orb_last" from the head, and "resume", which sets the chain moving again. "orbit" is how far across a part sits
/// from the one before it at each of the 256 angle steps, straight up at nothing and turning clockwise; how far down is
/// the same a quarter turn behind. Its head plays "head_up", "head_up_right" and so on round the eight ways it can
/// point. The visuals named "Part1" through "Part7" are its parts in order, the hurtboxes "Hurtbox1" and "Hurtbox7"
/// what a shot lands on, its first part and its last, and the hitboxes "Saw1" and "Saw2" its saws.
/// </remarks>
[ModOverridable]
public partial class Shaktool : Enemy, Rooms.IShownAtRest
{
    /// <inheritdoc/>
    public override ShaktoolValues Values => (ShaktoolValues)base.Values;

    /// <inheritdoc/>
    protected override ShaktoolValues NewValues() => new();

    /// <summary>Whether its chain curls clockwise to start with.</summary>
    [Export]
    public virtual bool StartsClockwise { get; set; } = true;

    /// <summary>Whether it now and then stops as it curls and fires three orbs from its head. The game's own does not.</summary>
    [Export]
    public virtual bool Attacks { get; set; }

    /// <summary>How many parts its chain has.</summary>
    private const int Parts = 7;

    /// <summary>Which of its parts, counted from nought, is its head: the middle one.</summary>
    private const int Head = Parts / 2;
    private const int PartsPerStep = 256;
    private const int TurnParts = Turns.PerTurn * PartsPerStep;

    /// <summary>The angle each part starts at about the part before it, from its data, in 256ths of an angle step.</summary>
    private readonly int[] _startAngle = new int[Parts];

    /// <summary>How far each part's angle turns an update as the chain curls at first, from its data, in 256ths of an angle step.</summary>
    private readonly int[] _startTurn = new int[Parts];

    /// <summary>The timeline each part shows, by name, from its data.</summary>
    private readonly string[] _look = new string[Parts];

    /// <summary>The timeline each part nods by when the chain stops at a wall, by name, from its data.</summary>
    private readonly string[] _bob = new string[Parts];

    /// <summary>The timeline each part plays when the chain stops to attack, by name, from its data.</summary>
    private readonly string[] _attack = new string[Parts];

    /// <summary>How far across a part sits from the one before it at each of the 256 angle steps, from its data.</summary>
    private readonly Pixels[] _orbit = new Pixels[Turns.PerTurn];

    /// <summary>The angle each part is at about the part before it, clockwise from straight up, in 256ths of an angle step.</summary>
    private readonly int[] _angle = new int[Parts];

    /// <summary>How far each part's angle turns an update while the chain curls, in 256ths of an angle step; set anew at every wall.</summary>
    private readonly int[] _turn = new int[Parts];

    /// <summary>Where in the room each part is.</summary>
    private readonly PixelPosition[] _at = new PixelPosition[Parts];

    /// <summary>What steps each part's timeline; null for the head, whose timeline is the enemy's own.</summary>
    private readonly TimelinePlayer?[] _players = new TimelinePlayer?[Parts];

    /// <summary>The health of each part, its own and full as it enters its room.</summary>
    private readonly Health[] _healthOfParts = new Health[Parts];

    /// <summary>Whether the chain is stopped, at a wall or to attack, until the cue "resume" of a part's timeline.</summary>
    private bool _paused;

    /// <summary>Whether the chain has curled far enough and straightens out ahead, every part turning alike.</summary>
    private bool _straightening;

    /// <summary>Whether the chain turns end for end at the next wall its far saw meets, and does not curl back the other way.</summary>
    private bool _turnsEndForEndNext = true;

    /// <summary>Whether its chain curls clockwise now.</summary>
    private bool _clockwise;

    /// <summary>Whether its head points the opposite way along the chain, as it does each other time the chain has turned end for end.</summary>
    private bool _headReversed;

    /// <summary>The timeline its head starts on its next turn, the chain having stopped; none otherwise.</summary>
    private string? _headPlaysNext;

    /// <summary>The way its head was last turned, of the eight clockwise from straight up.</summary>
    private int _headWay;

    /// <summary>The angle the chain curls toward from the last wall, at which every part comes to point alike, in 256ths of an angle step.</summary>
    private int _target;

    /// <summary>How far the far saw has turned in this curl, in 256ths of an angle step, by which the chain knows when to straighten.</summary>
    private int _curled;

    /// <summary>The picture its head was last shown in, kept over the steps of its timeline that show none.</summary>
    private string _headPicture = "";

    /// <summary>The part the latest hit landed on.</summary>
    private int _struck;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        List<ShaktoolPartData> parts = Values.Parts;
        if (parts.Count != Parts)
            throw new InvalidDataException($"Shaktool's data lists {parts.Count} parts where Shaktool has {Parts}.");
        for (int part = 0; part < Parts; part++)
        {
            _startAngle[part] = parts[part].Angle;
            _startTurn[part] = parts[part].Turn;
            _look[part] = parts[part].Look;
            _bob[part] = parts[part].Bob;
            _attack[part] = parts[part].Attack;
        }

        List<Pixels> orbit = Values.Orbit;
        if (orbit.Count != Turns.PerTurn)
            throw new InvalidDataException($"Shaktool's data gives its orbit at {orbit.Count} angle steps where a turn has {Turns.PerTurn}.");
        for (int step = 0; step < Turns.PerTurn; step++)
            _orbit[step] = orbit[step];
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _clockwise = StartsClockwise;
        StartingPlaces(PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole)).CopyTo(_at);
        for (int part = 0; part < Parts; part++)
        {
            _angle[part] = _startAngle[part];
            _turn[part] = _startTurn[part];
            _healthOfParts[part] = new Health(Values.MaxHealth);
            if (part != Head)
                _players[part] = new TimelinePlayer(Timelines.Get(_look[part]));
        }

        AlwaysActive = true;
        // Its saws and head stand in front of Samus, its arms just behind her.
        Standing = Standing.InFront;
        for (int part = 1; part < Parts - 1; part++)
        {
            if (part != Head && GetNodeOrNull<ActorVisual>($"Part{part + 1}") is { } arm)
                RoomDepth.Stand(arm, Standing.JustBehind);
        }

        Play(_look[Head]);
        // Its parts' timelines first move on in its first update, as the head's does.
        PlaceParts();
    }

    /// <summary>Where in the room each part is as it enters its room: each at its starting angle about the part before it.</summary>
    /// <param name="first">Where its first part is: where its room's file places it.</param>
    /// <returns>Each part's place, the first first.</returns>
    protected virtual PixelPosition[] StartingPlaces(PixelPosition first)
    {
        var at = new PixelPosition[Parts];
        at[0] = first;
        for (int part = 1; part < Parts; part++)
            at[part] = at[part - 1] + Reach(_startAngle[part]);
        return at;
    }

    /// <summary>What it shows as its room is entered, before anything in it has played: its chain as it lies when it enters its room: its head, where it stands then, and each other part about it.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>The pictures, the first beneath the others.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        PixelPosition[] at = StartingPlaces(PixelPosition.FromWhole(0, 0));
        var shown = new List<Rooms.RestPicture>();
        for (int part = 0; part < Parts; part++)
        {
            TimelineStep step = Timelines.Get(_look[part]).Steps[0];
            if (step.Picture.Length == 0 || GetNodeOrNull<ActorVisual>(part == Head ? "Visual" : $"Part{part + 1}") is not { } visual)
                continue;
            Rooms.RestPicture picture = Rooms.RestPicture.Of(content, visual, step);
            shown.Add(picture with { At = picture.At + new Vector2I(at[part].X.Whole, at[part].Y.Whole) });
        }

        return shown;
    }

    /// <summary>
    /// Its touch strikes from the part that touches: each part of the cartridge's Shaktool is an enemy of its own, so Samus is knocked
    /// away from where that part stands.
    /// </summary>
    /// <param name="part">What of a part touches her: its hurtbox, or the saw of the first part or the last.</param>
    protected override void Touch(Collider part)
    {
        int touching = part.Name == "Saw1" ? 0 : part.Name == "Saw2" ? Parts - 1 : PartOf(part);
        if (Values.ContactDamage > 0 || TouchesWithoutDamage)
            StrikePlayerFrom(Values.ContactDamage, _at[touching]);
    }

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        _struck = PartOf(part);
        return base.TakeHit(hit, part);
    }

    /// <inheritdoc/>
    protected override Health HealthOf(Collider part) => _healthOfParts[PartOf(part)];

    /// <summary>
    /// The machine dies where the part that was struck lies, as the cartridge's struck part died where it was and
    /// the rest were taken away: its death and what it leaves are there, not at its head.
    /// </summary>
    /// <param name="hit">The hit that emptied that part's health, which makes no difference here.</param>
    protected override bool DiesAtOnce(Hit hit)
    {
        Position = _at[_struck];
        return true;
    }

    /// <summary>Which of its parts, counted from nought, <paramref name="hurtbox"/> is.</summary>
    /// <param name="hurtbox">The collider a hit landed on, named "Hurtbox" and the part's number from one; any other is an error.</param>
    /// <returns>The part's number, from 0.</returns>
    protected virtual int PartOf(Collider hurtbox)
    {
        for (int index = 0; index < Parts; index++)
        {
            if (hurtbox.Name == $"Hurtbox{index + 1}")
                return index;
        }

        throw new InvalidOperationException($"A hit landed on \"{hurtbox.Name}\" of Shaktool \"{Name}\", which is none of its parts.");
    }

    /// <inheritdoc/>
    protected override string PictureOf(TimelineStep step)
    {
        // A step with no picture leaves the head as it was shown.
        if (step.Picture.Length > 0)
            _headPicture = step.Picture;
        return _headPicture;
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        OnPartCue(Head, cue);
        // The head's nudge is where it is shot on the update it is made.
        PlaceParts();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // Part by part along the chain, as the cartridge takes them: each part moves and then its picture moves on,
        // before the next part moves. The head's own timeline moves on after its behaviour, with the enemy's.
        for (int part = 0; part < Parts; part++)
        {
            if (part == Head)
            {
                if (_headPlaysNext is { } stopped)
                {
                    Play(stopped, restart: true);
                    _headPlaysNext = null;
                }

                if (!_paused)
                {
                    Orbit(Head);
                    FaceHead();
                }

                continue;
            }

            if (!_paused && part == Parts - 1)
                DriveTail();
            else if (!_paused && part > 0)
                Orbit(part);
            StepPart(part);
        }

        PlaceParts();
    }

    /// <summary>
    /// Points the head midway between the way it hangs from the chain and the way the chain goes on from it, the part
    /// after it not yet turned this update.
    /// </summary>
    protected virtual void FaceHead()
    {
        int back = Wrapped(_angle[Head] + TurnParts / 2);
        int midway = Wrapped(back + Wrapped(_angle[Head + 1] - back) / 2 + (_headReversed ? TurnParts / 2 : 0));
        _headWay = Turns.Wrap(midway / PartsPerStep + 8) * CartridgeAngles.EightWays.Count / Turns.PerTurn;
        Play($"head_{CartridgeAngles.EightWays[_headWay]}");
    }

    /// <summary>An angle in 256ths of a step brought into one turn.</summary>
    /// <param name="angle">The angle, any number of turns either way.</param>
    /// <returns>The same angle within one turn.</returns>
    protected virtual int Wrapped(int angle) => ((angle % TurnParts) + TurnParts) % TurnParts;

    /// <summary>How far a part sits from the one before it at an angle: straight up at nothing, turning clockwise.</summary>
    /// <param name="angle">The angle, in 256ths of an angle step, of which only whole steps count.</param>
    /// <returns>How far across and down it sits.</returns>
    protected virtual PixelOffset Reach(int angle)
    {
        int steps = angle / PartsPerStep;
        return new PixelOffset(_orbit[Turns.Wrap(steps)], _orbit[Turns.Wrap(steps - Turns.PerTurn / 4)]);
    }

    /// <summary>The room a part takes up when it is at <paramref name="at"/>.</summary>
    /// <param name="at">Where in the room the part's middle is.</param>
    /// <returns>The rectangle, in the room's pixels.</returns>
    protected virtual PixelRect PartRect(PixelPosition at) =>
        new(at.X.Whole - Values.PartHalfSize, at.Y.Whole - Values.PartHalfSize, Values.PartHalfSize * 2, Values.PartHalfSize * 2);

    /// <summary>Puts a part where its angle has it about the part before, and turns its angle on.</summary>
    /// <param name="part">Which part, counted from nought; never the first, which has none before it.</param>
    protected virtual void Orbit(int part)
    {
        _at[part] = _at[part - 1] + Reach(_angle[part]);
        int by = _straightening ? Values.StraighteningTurn : _turn[part];
        _angle[part] = Wrapped(_angle[part] + (_clockwise ? by : -by));
    }

    /// <summary>Moves the far saw on; a wall in its way pauses the chain and turns it about.</summary>
    protected virtual void DriveTail()
    {
        const int tail = Parts - 1;
        PixelPosition before = _at[tail];
        Orbit(tail);
        PixelPosition orbited = _at[tail];
        // As the old game does, it moves across and then down through the terrain by the whole pixels the orbit took
        // it, each stopping against a wall: only its whole pixels go back before the move, and its parts of a pixel
        // stay where the orbit left them.
        PixelPosition stopped = new(orbited.X.WithWhole(before.X.Whole), orbited.Y.WithWhole(before.Y.Whole));
        (stopped, bool blocked) = MovePart(stopped, orbited.X.Whole - before.X.Whole, 0, SlopeTreatment.Ignore);
        if (!blocked)
            (stopped, blocked) = MovePart(stopped, 0, orbited.Y.Whole - before.Y.Whole, SlopeTreatment.Wall);
        if (blocked)
        {
            // Turning end for end puts its whole pixels back where they were; turning its orbit about leaves it where
            // the wall stopped it. Either way its parts of a pixel are as the move left them.
            _at[tail] = _turnsEndForEndNext ? new PixelPosition(stopped.X.WithWhole(before.X.Whole), stopped.Y.WithWhole(before.Y.Whole)) : stopped;
            MeetWall();
            return;
        }

        _at[tail] = orbited;
        if (_straightening)
            return;
        if (_target / PartsPerStep == _angle[tail] / PartsPerStep)
        {
            // Every part now points the way the chain was aiming: it turns as one, and the count of its curl starts over.
            for (int part = 0; part < Parts; part++)
            {
                _angle[part] = _target;
                _turn[part] = _startTurn[part];
            }

            _curled = Values.StraightenRestart * PartsPerStep;
            _turnsEndForEndNext = true;
        }

        _curled += _turn[tail];
        if (_curled >= Values.StraightenAt * PartsPerStep)
            _straightening = true;

        // One number is drawn on every update that comes to here, and settles whether the chain stops to attack.
        if (Attacks && (Random.Draw().Number & (uint)Values.AttackChanceBits) == 0)
            StopFor(_attack);
    }

    /// <summary>
    /// Stops the chain for each part to play a timeline of its own, until one's cue sets it moving again: the far saw from
    /// this update, the parts before it, whose turns this update are over, from the next.
    /// </summary>
    /// <param name="timelines">Each part's timeline, by name.</param>
    protected virtual void StopFor(string[] timelines)
    {
        _headPlaysNext = timelines[Head];
        for (int part = 0; part < Parts; part++)
        {
            if (part != Head)
                _players[part] = new TimelinePlayer(Timelines.Get(timelines[part]));
        }

        _paused = true;
    }

    /// <summary>
    /// Moves the far saw at <paramref name="at"/> a pixel at a time, stopping short of terrain and of what stands as part
    /// of the room. Before each pixel it cuts what it is about to run into (<see cref="CutAhead"/>), and passes through
    /// what it has broken. Returns whether it was stopped.
    /// </summary>
    /// <param name="at">Where the saw is, which is moved as far as it gets.</param>
    /// <param name="across">How far right it goes, in whole pixels, left when less than nothing; nothing when it goes down.</param>
    /// <param name="down">How far down it goes, in whole pixels, up when less than nothing; nothing when it goes across.</param>
    /// <param name="slopes">Whether sloped ground stops it, as it does going down, or is passed over, as it is going across.</param>
    /// <returns>Where it ended, and whether anything stopped it.</returns>
    protected virtual (PixelPosition At, bool Blocked) MovePart(PixelPosition at, int across, int down, SlopeTreatment slopes)
    {
        for (int moved = 0; moved < Math.Abs(across) + Math.Abs(down); moved++)
        {
            PixelPosition next = at + PixelOffset.FromWhole(Math.Sign(across), Math.Sign(down));
            PixelRect body = PartRect(next);
            CutAhead(body, Math.Sign(across), Math.Sign(down), slopes);
            // What stands as part of the room, as a door's cap does, stops it as the blocks it is on the cartridge do.
            if (Room.Terrain.IsSolidIn(body, slopes) || Room.HasStandingSolidOver(body, except: this))
            {
                // Stopped against a wall, its part of a pixel the way it was going is none going left or up and the
                // most there is going right or down, as the cartridge's move of an enemy against a wall leaves it.
                int fraction = across + down > 0 ? Pixels.FractionsPerPixel - 1 : 0;
                at = across != 0 ? new PixelPosition(at.X.WithFraction(fraction), at.Y) : new PixelPosition(at.X, at.Y.WithFraction(fraction));
                return (at, true);
            }

            at = next;
        }

        return (at, false);
    }

    /// <summary>
    /// Cuts the blocks along the edge the far saw's square leads with, moved a pixel the way given: tile by tile, from
    /// the top of an edge it leads with across or from the left of one it leads with up or down, up to the first tile
    /// that stops it and is not cut. So the cartridge's far saw breaks the blocks its move reaches, and only those.
    /// </summary>
    /// <param name="body">The square the saw takes up once it is moved that pixel.</param>
    /// <param name="across">1 when it goes right, -1 when left, 0 when it goes up or down.</param>
    /// <param name="down">1 when it goes down, -1 when up, 0 when it goes across.</param>
    /// <param name="slopes">What sloped ground is to the move, by which a tile stops it or not.</param>
    protected virtual void CutAhead(PixelRect body, int across, int down, SlopeTreatment slopes)
    {
        Hit cut = new(1, HitSide.Enemies, new HitKind(HitKinds.Saw)) { Source = this };
        int size = Room.Terrain.TileSize;
        bool leadsAcross = across != 0;
        int edge = leadsAcross ? (across > 0 ? body.Right - 1 : body.Left) : (down > 0 ? body.Bottom - 1 : body.Top);
        int from = leadsAcross ? body.Top : body.Left;
        int to = leadsAcross ? body.Bottom : body.Right;
        for (int tile = TileOf(from, size); tile <= TileOf(to - 1, size); tile++)
        {
            int start = Math.Max(from, tile * size), end = Math.Min(to, (tile + 1) * size);
            PixelRect cell = leadsAcross ? new PixelRect(edge, start, 1, end - start) : new PixelRect(start, edge, end - start, 1);
            // What it cuts is out of its way at once, as the cartridge clears the collision of a block an enemy breaks
            // as its move reaches it.
            if (Room.Terrain.TakeHit(cut, cell, atOnce: true).Count == 0 && Room.Terrain.IsSolidIn(cell, slopes))
                return;
        }
    }

    /// <summary>The tile a pixel lies in, counted from the room's top left, below nought too.</summary>
    /// <param name="pixel">How far right or down the room the pixel is, less than nothing for one outside it to the left or above.</param>
    /// <param name="size">How many pixels a tile is along it.</param>
    /// <returns>The tile's number, less than nothing for one left of or above the room.</returns>
    protected virtual int TileOf(int pixel, int size) => pixel >= 0 ? pixel / size : (pixel - size + 1) / size;

    /// <summary>Answers the far saw meeting a wall: the chain turns end for end, or the next time curls back the other way.</summary>
    protected virtual void MeetWall()
    {
        if (_turnsEndForEndNext)
        {
            TurnEndForEnd();
            _turnsEndForEndNext = false;
        }
        else
        {
            _clockwise = !_clockwise;
            _turnsEndForEndNext = true;
        }

        // It curls again, its count of the curl started over, as the cartridge's far saw's is at every wall.
        (_straightening, _curled) = (false, 0);
        // The chain now aims a quarter turn on from where its far saw lies from the near one: the cartridge's aim
        // between their whole pixels, which counts up from right, turned to count clockwise from up.
        int aim = CartridgeAngles.AimAngle(_at[Parts - 1].X.Whole - _at[0].X.Whole, _at[Parts - 1].Y.Whole - _at[0].Y.Whole);
        int bearing = Turns.Wrap(Turns.PerTurn / 4 - aim) * PartsPerStep;
        _target = Wrapped(bearing + (_clockwise ? TurnParts / 4 : -TurnParts / 4));
        for (int part = Parts - 1; part >= 0; part--)
        {
            int left = Wrapped(_clockwise ? _target - _angle[part] : _angle[part] - _target);
            _turn[part] = left / PartsPerStep * PartsPerStep / Values.ConvergenceShares;
        }

        // Every part stops and nods.
        StopFor(_bob);
    }

    /// <summary>Turns the chain end for end: the saws change places, and each part takes the mirrored angle of its opposite number.</summary>
    protected virtual void TurnEndForEnd()
    {
        _headReversed = !_headReversed;
        for (int right = 1; right <= Head; right++)
        {
            int left = Parts - right;
            int saved = _angle[left];
            _angle[left] = Opposite(_angle[right]);
            _angle[right] = Opposite(saved);
        }

        (_at[0], _at[Parts - 1]) = (_at[Parts - 1], _at[0]);

        // Every part between the two saws takes half a pixel each way, as the cartridge's swap leaves them.
        for (int part = 1; part < Parts - 1; part++)
            _at[part] = new PixelPosition(_at[part].X.WithFraction(Pixels.FractionsPerPixel / 2), _at[part].Y.WithFraction(Pixels.FractionsPerPixel / 2));
    }

    /// <summary>The angle straight opposite, in whole steps.</summary>
    /// <param name="angle">The angle, in 256ths of a step.</param>
    /// <returns>The angle half a turn on.</returns>
    protected virtual int Opposite(int angle) => Wrapped(angle + TurnParts / 2) / PartsPerStep * PartsPerStep;

    /// <summary>Acts on a cue of one part's timeline.</summary>
    /// <param name="part">Which part, counted from nought.</param>
    /// <param name="cue">The cue, "lower", "raise", "recoil", "recover", "fire_orbs" or "resume"; any other is an error.</param>
    [ModName("on_link_cue")]
    protected virtual void OnPartCue(int part, string cue)
    {
        switch (cue)
        {
            case "lower":
                Nudge(part, _target / PartsPerStep + Turns.PerTurn / 2);
                break;
            case "raise":
                Nudge(part, _target / PartsPerStep);
                break;
            case "recoil":
                Nudge(part, HeadAngle + Turns.PerTurn / 2);
                break;
            case "recover":
                Nudge(part, HeadAngle);
                break;
            case "fire_orbs":
                FireOrbs();
                break;
            case "resume":
                _paused = false;
                break;
            default:
                throw new InvalidOperationException($"Shaktool \"{Name}\" does not know the cue \"{cue}\".");
        }
    }

    /// <summary>The way its head was last turned, in angle steps clockwise from straight up.</summary>
    protected virtual int HeadAngle => _headWay * Turns.PerTurn / CartridgeAngles.EightWays.Count;

    /// <summary>
    /// Fires the three orbs of its attack from its head, the way that points: the first flies at once and the others set off
    /// after it. Each needs a place among what the room's enemies launch, and is not fired without one.
    /// </summary>
    protected virtual void FireOrbs()
    {
        int across = Math.Sign(CartridgeAngles.SignedSine(HeadAngle)), down = Math.Sign(CartridgeAngles.SignedSine(HeadAngle - Turns.PerTurn / 4));
        int reach = across != 0 && down != 0 ? Values.OrbReachAslant : Values.OrbReach;
        PixelPosition from = _at[Head] + PixelOffset.FromWhole(across * reach, down * reach);
        Pixels speed = Shot("orb_lead").Speed;
        PixelVelocity velocity = CartridgeAngles.AlongHeadingFromUp(CartridgeAngles.In256ths(speed), HeadAngle);
        ShaktoolOrb lead = Orb("orb_lead");
        Orb("orb_middle").Follow(lead);
        Orb("orb_last").Follow(lead);

        ShaktoolOrb Orb(string shot) => Fire(shot, from, velocity) as ShaktoolOrb
            ?? throw new InvalidOperationException($"The shot \"{shot}\" of Shaktool \"{Name}\" is no orb.");
    }

    /// <summary>
    /// Moves a part a pixel the way an angle points: straight up at nothing, turning clockwise. As on the cartridge, a
    /// pixel along the sine across and along the sine a quarter turn behind down, in 256ths of a pixel.
    /// </summary>
    /// <param name="part">Which part, counted from nought.</param>
    /// <param name="angle">The angle, in whole angle steps, 256 to a turn.</param>
    protected virtual void Nudge(int part, int angle)
    {
        _at[part] += CartridgeAngles.AlongHeadingFromUp(256, angle).OverOneUpdate;
    }

    /// <summary>Moves a part's picture on, acting on its cues.</summary>
    /// <param name="part">Which part, counted from nought; the head has no player of its own, and is not moved.</param>
    [ModName("step_link")]
    protected virtual void StepPart(int part)
    {
        if (_players[part] is not { } player)
            return;
        foreach (string cue in player.Step())
            OnPartCue(part, cue);
    }

    /// <summary>Puts the parts, their pictures, their colliders and the enemy itself where they are.</summary>
    protected virtual void PlaceParts()
    {
        Position = _at[Head];
        for (int part = 0; part < Parts; part++)
        {
            var offset = new Vector2I(_at[part].X.Whole - Position.X.Whole, _at[part].Y.Whole - Position.Y.Whole);
            // A step with no picture leaves the part as it was shown.
            if (_players[part] is { } player && GetNodeOrNull<ActorVisual>($"Part{part + 1}") is { } visual)
            {
                visual.Position = offset;
                if (player.Shown.Picture.Length > 0)
                    visual.Show(player.Shown);
            }

            var rect = new PixelRect(offset.X - Values.PartHalfSize, offset.Y - Values.PartHalfSize, Values.PartHalfSize * 2, Values.PartHalfSize * 2);
            if (GetNodeOrNull<Collider>($"Hurtbox{part + 1}") is { } hurtbox)
                hurtbox.Rect = rect;
            if (part is 0 or Parts - 1 && GetNodeOrNull<Collider>(part == 0 ? "Saw1" : "Saw2") is { } hitbox)
                hitbox.Rect = rect;
        }
    }
}
