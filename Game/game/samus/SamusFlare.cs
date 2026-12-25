using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The flare at the end of Samus's arm cannon. While she holds a charge: a glow that swells, and two rings of sparks
/// that close in on it, one slower than the other. While her grapple beam is out: the glow alone, where the line
/// leaves her. With the hyper beam: the three counted back from where they stand, after each hyper shot. It is drawn
/// in front of her, from the pictures of the beams she has switched on, in her colours.
/// </summary>
/// <remarks>
/// <para>Its three parts each keep their own place in their own timeline. All three start as the charge starts, on
/// the first update it is held. Nothing of it shows or moves on until the charge has been held "shows_from" updates:
/// from then the glow moves on a step an update and shows; from "sparks_from" both rings do too. It moves on by her
/// updates, not by the charge's count, so it goes on through an update on which the charge stands still. It shows
/// only while her pose holds her arm out; hidden, it still moves on. A charge let go, fired or lost ends it.</para>
/// <para>The grapple's glow is on a count of its own. It is taken up where the glow's timeline loops, on the update
/// the line is fired, and moves on a step an update for as long as the line is out; the charge's flare neither shows
/// nor moves on meanwhile.</para>
/// <para>A part moves on before it is shown, so the first picture of each shows an update less than its step says,
/// as the cartridge's does.</para>
/// <para>With the hyper beam on, while she holds a charge or a hyper shot's count runs (<see cref="Samus.ChargeReaches"/>),
/// every part counts its timeline's steps back, through its loop as written and no further than its first step, each
/// step for "hyper_picture_updates" and the first for "hyper_first_picture_updates", and once past its first it shows
/// nothing. A hyper shot starts each part on its last step (<see cref="CountBackFromLast"/>); otherwise, as with a
/// charge kept through the gift of the hyper beam, each part is taken over where it stands, its step keeping one update
/// less of what it had left, and at least one. The fast ring stepping back onto its first picture ends the count and
/// whatever charge she held (<see cref="Samus.FlareCountedBack"/>); every part still shows on that update. Counted back,
/// the fast ring is in front of the slow one, in front of the glow.</para>
/// <para>Its data, "charge_flare" in hers: "shows_from" and "sparks_from"; "hyper_picture_updates" and
/// "hyper_first_picture_updates"; the timelines "main", "slow_right", "slow_left", "fast_right" and "fast_left", whose
/// steps name pictures by their names alone, a ring's as its "pieces", one spark at three places about the flare's
/// (#5519): a ring has a spark of its own for each way she faces, since facing left its sparks are in the colours of her
/// beams and facing right in the same colours whatever her beams (the glow is the same either way);
/// and "pictures", by the name of her beams, the "folder" those pictures are in for them and where a picture's corner lies
/// from the flare's place ("x", "y"), and in "sparks_right" the same of the sparks facing right, which one folder holds for
/// every beam: a ring of them is cut to have the middle the beams' own pictures have (<see cref="InPicturesOf"/>, #5596).</para>
/// </remarks>
public partial class SamusFlare : Node2D
{
    /// <summary>
    /// One part of the flare: its picture, its timeline as she faces each way, and how far along it is, which is the same
    /// whichever way she faces.
    /// </summary>
    /// <param name="picture">What draws it, a child of the flare.</param>
    /// <param name="right">Its timeline, whose steps name its pictures as she faces right.</param>
    /// <param name="left">The timeline whose steps name its pictures as she faces left, step for step as long as the other.</param>
    private sealed class Part(ActorVisual picture, FrameTimeline right, FrameTimeline left)
    {
        /// <summary>What draws it, unseen while it shows nothing.</summary>
        public ActorVisual Picture { get; } = picture;

        /// <summary>What plays its timeline forward; null while it has not started, or has ended.</summary>
        public TimelinePlayer? Playing { get; private set; }

        /// <summary>The updates the step it is on has left as it plays forward, as its player counts them: what a count back takes over.</summary>
        private int _stepLeft;

        /// <summary>
        /// Its count back, while it counts back: the step it shows, or -1 once it has stepped back past its first and
        /// shows nothing, and the updates that step has left. Null while it plays forward.
        /// </summary>
        private (int Step, int Left)? _back;

        /// <summary>Whether it counts its steps back.</summary>
        public bool CountsBack => _back is not null;

        /// <summary>Starts it from its first step, as a charge starts.</summary>
        public void Start() => Begin(new TimelinePlayer(right), 0);

        /// <summary>Starts it part of the way along, as the grapple's glow is taken up where the timeline loops.</summary>
        /// <param name="step">The step it starts on, from 0, with all of its updates to come.</param>
        public void StartAt(int step) => Begin(TimelinePlayer.Resuming(right, step, 0), step);

        /// <summary>Has it play forward from a step, counting back no more.</summary>
        /// <param name="playing">What plays it from there.</param>
        /// <param name="step">The step it stands on, by whose length its updates are counted.</param>
        private void Begin(TimelinePlayer playing, int step)
        {
            Playing = playing;
            _stepLeft = right.Steps[step].Updates;
            _back = null;
        }

        /// <summary>Moves it on by an update, forward.</summary>
        public void Step()
        {
            TimelinePlayer playing = Playing ?? throw new InvalidOperationException("A part of the flare that has not started does not move on.");
            playing.Step();
            if (--_stepLeft == 0)
                _stepLeft = right.Steps[playing.StepIndex].Updates;
        }

        /// <summary>Ends it, whichever way it was going: it shows nothing until it is started again.</summary>
        public void End()
        {
            Playing = null;
            _back = null;
            Picture.SetShown(false);
        }

        /// <summary>Starts counting back from its last step, which it shows for <paramref name="updates"/>.</summary>
        /// <param name="updates">How many updates the last step is shown for.</param>
        public void CountBackFromLast(int updates) => _back = (right.Steps.Count - 1, updates);

        /// <summary>Starts counting back from the step it stands on, which keeps one update less of what it had left, and at least one.</summary>
        public void CountBackFromHere()
        {
            if (Playing is null)
                Start();
            _back = (Playing!.StepIndex, Math.Max(_stepLeft - 1, 1));
        }

        /// <summary>
        /// Counts back by an update: once its step's updates run out it steps back to the step before, shown for
        /// <paramref name="stepUpdates"/>, or for <paramref name="firstStepUpdates"/> when that is the first. Returns
        /// whether it stepped back onto its first step.
        /// </summary>
        /// <param name="stepUpdates">How many updates each step but the first is shown for.</param>
        /// <param name="firstStepUpdates">How many updates the first step is shown for, before it shows nothing.</param>
        public bool StepBack(int stepUpdates, int firstStepUpdates)
        {
            (int Step, int Left) back = _back ?? throw new InvalidOperationException("A part of the flare that is not counting back does not step back.");
            if (back.Step < 0)
                return false;
            if (--back.Left > 0)
            {
                _back = back;
                return false;
            }

            int before = back.Step - 1;
            _back = (before, before == 0 ? firstStepUpdates : stepUpdates);
            return before == 0;
        }

        /// <summary>The step it is on as it plays forward, its pictures by their names alone.</summary>
        /// <param name="facingRight">Whether its step as she faces right is given, rather than left.</param>
        public TimelineStep Shown(bool facingRight) =>
            (facingRight ? right : left).Steps[(Playing ?? throw new InvalidOperationException("A part of the flare that has not started shows nothing.")).StepIndex];

        /// <summary>The step it is on as it counts back, its pictures by their names alone; null once it has stepped back past its first.</summary>
        /// <param name="facingRight">Whether its step as she faces right is given, rather than left.</param>
        public TimelineStep? ShownBack(bool facingRight)
        {
            (int Step, int Left) back = _back ?? throw new InvalidOperationException("A part of the flare that is not counting back shows nothing of a count back.");
            return back.Step < 0 ? null : (facingRight ? right : left).Steps[back.Step];
        }
    }

    /// <summary>The charge's glow, its slow and its fast ring of sparks, and the grapple beam's glow; null until its data is read.</summary>
    private Part? _main, _slow, _fast, _grapple;

    /// <summary>The picture of the glow's first step, by its name alone: one of those whose middle the sparks' rings are given.</summary>
    private string _glowPicture = "";

    /// <summary>The step of the glow's timeline the grapple's glow is taken up at: the one it loops to.</summary>
    private int _grappleFrom;

    /// <summary>Whether its pictures have been given the content they are loaded from, as they are once she is in a room.</summary>
    private bool _bound;

    /// <summary>How many updates a charge must have been held for the glow to show, and for the rings of sparks to.</summary>
    private int _showsFrom, _sparksFrom;

    /// <summary>How many updates each step lasts as a part counts back with the hyper beam, and how many its first does.</summary>
    private int _backStepUpdates, _backFirstStepUpdates;

    /// <summary>Some of the flare's pictures: the folder they are in and where a picture's corner lies from the flare's place.</summary>
    /// <param name="Folder">The folder, by its path within the assets tree.</param>
    /// <param name="Offset">Where the corner lies, in whole pixels.</param>
    private readonly record struct Placed(string Folder, Vector2I Offset);

    /// <summary>The flare's pictures by the beams switched on: those of its glow and its sparks facing left, and those of its sparks facing right.</summary>
    private readonly Dictionary<string, (Placed Own, Placed SparksRight)> _pictures = new(StringComparer.Ordinal);

    /// <summary>Each step shown so far in the pictures of a folder (<see cref="InPicturesOf"/>), made the first time it shows.</summary>
    private readonly Dictionary<(Placed From, Placed Own, TimelineStep Step), TimelineStep> _shown = [];

    /// <summary>
    /// A step in the pictures of a folder, each named by its path. A spark's picture is as large as the folder's others, the
    /// spark at the flare's place in it: moved to its place in the ring, the part of it that lies on the others' canvas is
    /// shown, or on the largest piece of that canvas whose middle is the glow's, where the glow is of another folder and has
    /// another. So the three together are one picture with the glow's middle, where a mod lays the flare's light: with the
    /// Spazer, the pictures of the glow have it half a pixel left of the flare's place.
    /// </summary>
    /// <param name="from">The folder.</param>
    /// <param name="own">The folder of the glow's pictures, for the same beams.</param>
    /// <param name="step">The step, its pictures by their names alone.</param>
    /// <param name="content">The library the pictures are loaded from.</param>
    private TimelineStep InPicturesOf(Placed from, Placed own, TimelineStep step, ContentLibrary content)
    {
        if (_shown.TryGetValue((from, own, step), out TimelineStep? known))
            return known;
        string PathOf(string picture) => $"{from.Folder}/{picture}.png";
        Vector2I SizeOf(string picture) => (Vector2I)content.LoadTexture(picture).GetSize();
        List<TimelinePiece>? pieces = null;
        if (step.Pieces is { } sparks)
        {
            Vector2I size = SizeOf(PathOf(step.Picture));
            // The glow's middle from the corner of the sparks' canvas, counted twice, since it may lie at half a pixel; and as
            // far to either side of it as the canvas reaches on both.
            Vector2I middle = 2 * (own.Offset - from.Offset) + SizeOf($"{own.Folder}/{_glowPicture}.png");
            Vector2I reach = middle.Min(2 * size - middle);
            var canvas = new Rect2I((middle - reach) / 2, reach);
            pieces = [.. sparks.Select(spark =>
            {
                Rect2I shows = new Rect2I(spark.At.X, spark.At.Y, size).Intersection(canvas);
                return spark with
                {
                    Picture = PathOf(spark.Picture),
                    At = (shows.Position.X, shows.Position.Y),
                    From = (shows.Position.X - spark.At.X, shows.Position.Y - spark.At.Y, shows.Size.X, shows.Size.Y),
                };
            })];
        }

        return _shown[(from, own, step)] = step with { Picture = PathOf(step.Picture), Pieces = pieces };
    }

    /// <summary>Reads the flare's data, and makes its pictures: the glow in front of the slow ring, in front of the fast one.</summary>
    /// <param name="data">"charge_flare" in her data; read again, it takes the place of what was read before.</param>
    public void ReadValues(ChargeFlareData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        _bound = false;
        (_showsFrom, _sparksFrom) = (data.ShowsFrom, data.SparksFrom);
        (_backStepUpdates, _backFirstStepUpdates) = (data.HyperPictureUpdates, data.HyperFirstPictureUpdates);
        if (_backStepUpdates < 1 || _backFirstStepUpdates < 1)
            throw new InvalidDataException("Samus's charge flare gives a step of the hyper beam's count back fewer than one update.");
        _pictures.Clear();
        _shown.Clear();
        foreach ((string beams, FlarePicturesData pictures) in data.Pictures)
        {
            FlareSparksData sparks = pictures.SparksRight;
            _pictures[beams] = (new Placed(pictures.Folder, new Vector2I(pictures.X, pictures.Y)), new Placed(sparks.Folder, new Vector2I(sparks.X, sparks.Y)));
        }

        foreach (Node old in GetChildren())
        {
            RemoveChild(old);
            old.QueueFree();
        }

        Part Made(string name, TimelineData facingRight, TimelineData facingLeft)
        {
            FrameTimeline right = FrameTimeline.From(facingRight), left = FrameTimeline.From(facingLeft);
            if (left.LoopsTo != right.LoopsTo || !left.Steps.Select(step => step.Updates).SequenceEqual(right.Steps.Select(step => step.Updates)))
                throw new InvalidDataException($"Samus's charge flare plays its \"{name}\" otherwise facing left than facing right, which it does not follow.");
            var picture = new ActorVisual { Name = name, Visible = false };
            AddChild(picture);
            return new Part(picture, right, left);
        }

        // What is added later is drawn in front.
        _fast = Made("FastSparks", data.FastRight, data.FastLeft);
        _slow = Made("SlowSparks", data.SlowRight, data.SlowLeft);
        _main = Made("Glow", data.Main, data.Main);
        _grapple = Made("GrappleGlow", data.Main, data.Main);
        FrameTimeline glow = FrameTimeline.From(data.Main);
        _glowPicture = glow.Steps[0].Picture;
        _grappleFrom = glow.LoopsTo
            ?? throw new InvalidDataException("Samus's charge flare gives \"main\" no step it loops to, which is where the grapple's glow takes it up.");
    }

    /// <summary>A hyper shot: every part of the flare counts back from its last step.</summary>
    public void CountBackFromLast()
    {
        if (_main is not { } main || _slow is not { } slow || _fast is not { } fast)
            throw new InvalidOperationException("Samus's flare counts a hyper shot back before it has read its data.");
        foreach (Part part in (Part[])[fast, slow, main])
            part.CountBackFromLast(_backStepUpdates);
    }

    /// <summary>Whether the charge's glow was shown at the end of her arm cannon by the update last played.</summary>
    public bool GlowShown { get; private set; }

    /// <summary>The part of the charge's flare in front of those shown now; none while its glow is not (<see cref="GlowShown"/>), as while the grapple's shows.</summary>
    internal ActorVisual? GlowInFront
    {
        get
        {
            for (int at = GlowShown ? GetChildCount() - 1 : -1; at >= 0; at--)
            {
                if (GetChild(at) is ActorVisual { Visible: true } part && part != _grapple?.Picture)
                    return part;
            }

            return null;
        }
    }

    /// <summary>Whether <paramref name="part"/> is one of the two rings of sparks that close in on the glow.</summary>
    /// <param name="part">One of the flare's pictures.</param>
    internal bool IsSparks(ActorVisual part) => part == _slow?.Picture || part == _fast?.Picture;

    /// <summary>Plays one update of the flare, once her weapons have counted the charge and she is where the update leaves her.</summary>
    /// <param name="samus">Samus, by her charge, her beams, her grapple beam and where her arm's end is.</param>
    public void Step(Samus samus)
    {
        ArgumentNullException.ThrowIfNull(samus);
        GlowShown = false;
        if (_main is not { } main || _slow is not { } slow || _fast is not { } fast || _grapple is not { } grapple)
            return;
        if (!_bound)
        {
            // Its pictures come from the room's content, which it first has once she is in a room.
            foreach (Part part in (Part[])[main, slow, fast, grapple])
                part.Picture.Bind(samus.Room.Content);
            _bound = true;
        }

        string beams = samus.BeamsSwitchedOn;
        if (!_pictures.TryGetValue(beams, out (Placed Own, Placed SparksRight) pictures))
            throw new InvalidOperationException($"Samus's data has no flare for the beams \"{beams}\".");
        if (samus.Grapple is { ShowsFlare: true })
        {
            // The charge's flare stands as it is, unseen, while the grapple's shows.
            main.Picture.SetShown(false);
            slow.Picture.SetShown(false);
            fast.Picture.SetShown(false);
            if (grapple.Playing is null)
                grapple.StartAt(_grappleFrom);
            grapple.Step();
            PixelPosition lies = samus.GrappleFlarePoint;
            grapple.Picture.SetShown(true);
            grapple.Picture.PictureOffset = pictures.Own.Offset;
            grapple.Picture.Position = new Vector2(lies.X.Whole - samus.Position.X.Whole, lies.Y.Whole - samus.Position.Y.Whole);
            grapple.Picture.Show(InPicturesOf(pictures.Own, pictures.Own, grapple.Shown(facingRight: true), samus.Room.Content));
            samus.Colours.ShowOn(grapple.Picture);
            return;
        }

        grapple.End();
        if (!samus.ChargeReaches(1))
        {
            main.End();
            slow.End();
            fast.End();
            return;
        }

        Vector2 at = new(samus.FlarePoint.X.Whole - samus.Position.X.Whole, samus.FlarePoint.Y.Whole - samus.Position.Y.Whole);
        // Moonwalking, the sparks are the other side's: the cartridge's moonwalk poses are set down as facing away
        // from the way she aims, and its flare takes its sparks by the pose's facing.
        bool armOut = samus.HoldsArmOut, facingRight = (samus.Facing == Facing.Right) != (samus.State is MoonwalkingState);
        void Show(Part part, TimelineStep? step)
        {
            part.Picture.SetShown(armOut && step is not null);
            if (!armOut || step is null)
                return;
            if (part == main)
                GlowShown = true;
            Placed from = part != main && facingRight ? pictures.SparksRight : pictures.Own;
            part.Picture.PictureOffset = from.Offset;
            part.Picture.Position = at;
            part.Picture.Show(InPicturesOf(from, pictures.Own, step, samus.Room.Content));
            samus.Colours.ShowOn(part.Picture);
        }

        if (samus.Inventory.Can(Abilities.HyperShots))
        {
            // Every part counts back, the fast ring first; the gift of the hyper beam takes each over where it stands.
            foreach (Part part in (Part[])[fast, slow, main])
            {
                if (!part.CountsBack)
                    part.CountBackFromHere();
            }

            bool ended = fast.StepBack(_backStepUpdates, _backFirstStepUpdates);
            slow.StepBack(_backStepUpdates, _backFirstStepUpdates);
            main.StepBack(_backStepUpdates, _backFirstStepUpdates);
            Stack(main, slow, fast);
            foreach (Part part in (Part[])[fast, slow, main])
                Show(part, part.ShownBack(facingRight));
            if (ended)
                samus.FlareCountedBack();
            return;
        }

        int held = samus.Weapons.ChargedFor;
        if (held == 1 || main.Playing is null)
        {
            main.Start();
            slow.Start();
            fast.Start();
        }

        void Play(Part part, int from)
        {
            if (held < from)
            {
                part.Picture.SetShown(false);
                return;
            }

            part.Step();
            Show(part, armOut ? part.Shown(facingRight) : null);
        }

        Stack(fast, slow, main);
        Play(main, _showsFrom);
        Play(slow, _sparksFrom);
        Play(fast, _sparksFrom);
    }

    /// <summary>Puts the three parts' pictures in the order given, from the one furthest back to the one in front.</summary>
    /// <param name="back">The part drawn behind the other two.</param>
    /// <param name="middle">The part drawn between them.</param>
    /// <param name="front">The part drawn in front, but for the grapple's glow.</param>
    private void Stack(Part back, Part middle, Part front)
    {
        MoveChild(back.Picture, 0);
        MoveChild(middle.Picture, 1);
        MoveChild(front.Picture, 2);
    }
}
