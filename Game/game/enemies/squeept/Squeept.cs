using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Squeept: it leaps straight up out of the lava, trailing flame, flips over at the top, and falls back in, again
/// and again, each leap one of four heights picked by chance. Nothing in the room stops it.
/// </summary>
/// <remarks>
/// Its timelines are "hidden", "jump", whose cue "flipped" marks the end of its flip, and "flame", which its flame
/// plays from its data file: the flame is a thing of the room in its own right, placed after it
/// (<see cref="SqueeptFlame"/>). Its data lists the upward speeds its leaps start with under "launch_speeds".
/// </remarks>
[ModOverridable]
public partial class Squeept : Enemy
{
    /// <inheritdoc/>
    public override SqueeptValues Values => (SqueeptValues)base.Values;

    /// <inheritdoc/>
    protected override SqueeptValues NewValues() => new();

    /// <summary>The four speeds up its leaps may start with, in pixels an update, of which chance picks one.</summary>
    private readonly List<Pixels> _launchSpeeds = [];

    /// <summary>What it is doing, each stage of it a state of its own.</summary>
    private readonly StateMachine<Squeept> _doing;

    /// <summary>A Squeept, down in the lava.</summary>
    public Squeept() => _doing = new StateMachine<Squeept>(this, new BeginLeap());

    /// <summary>Where it was placed, on whole pixels, which each leap ends by putting it back to.</summary>
    private PixelPosition _placed;

    /// <summary>Whether it is on its way up, as it is while its flame shows.</summary>
    public virtual bool IsRising => Velocity.Y.IsNegative;

    /// <summary>The offset its pictures are drawn at, which its flame's are drawn at too.</summary>
    public virtual Vector2I PictureOffset => Visual?.PictureOffset ?? Vector2I.Zero;

    /// <summary>The first picture of its flame, as a flame of it shows it on its own visual, at the offset its pictures are drawn at.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <param name="flame">The flame's visual, which is given that offset.</param>
    /// <returns>The picture.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> FlameAtRest(ContentLibrary content, ActorVisual flame)
    {
        ArgumentNullException.ThrowIfNull(flame);
        ReadDefinition(content);
        flame.PictureOffset = GetNode<ActorVisual>("Visual").PictureOffset;
        return [Rooms.RestPicture.Of(content, flame, Timelines.Get("flame").Steps.First(step => step.Picture.Length > 0))];
    }

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _launchSpeeds.Clear();
        _launchSpeeds.AddRange(Values.LaunchSpeeds);
        if (_launchSpeeds.Count != 4)
            throw new InvalidDataException("A Squeept must be given four launch speeds.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _placed = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        Play("hidden");
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue != "flipped")
        {
            base.OnCue(cue);
            return;
        }

        if (_doing.Current is not Flipping)
            throw new InvalidOperationException($"The Squeept \"{Name}\" finished its flip while it was {_doing.Current.Name}.");
        _doing.ChangeTo(new Flipped());
    }

    /// <summary>The number it drew on this update, as it draws one every update whether or not it is used.</summary>
    private RandomDraw _draw;

    /// <summary>The speed down it gains each update, in pixels an update.</summary>
    protected virtual Pixels Gravity => Pixels.FromNumber(Values.Gravity);

    /// <inheritdoc/>
    protected override void Behave()
    {
        // It draws a number every update, whether or not it is used.
        _draw = Random.Draw();
        _doing.Step();
    }

    /// <summary>It is down in the lava, and leaps on its next turn.</summary>
    private sealed class BeginLeap : State<Squeept>
    {
        /// <inheritdoc/>
        public override State<Squeept> Step(Squeept squeept)
        {
            squeept.Velocity = new PixelVelocity(Pixels.Zero, -squeept._launchSpeeds[squeept._draw.Part(9, 2)]);
            squeept.AlwaysActive = true;
            squeept.Sound(squeept.Values.JumpSound);
            return new Rising();
        }
    }

    /// <summary>It goes up, slowing.</summary>
    private sealed class Rising : State<Squeept>
    {
        /// <inheritdoc/>
        public override State<Squeept> Step(Squeept squeept)
        {
            squeept.Rise(squeept.Gravity);
            if (!squeept.Velocity.Y.IsNegative || squeept.Velocity.Y < -Pixels.FromNumber(squeept.Values.FlipSpeed))
                return this;
            squeept.Play("jump");
            return new Flipping();
        }
    }

    /// <summary>Slow enough near the top, it flips over, until its timeline's cue "flipped".</summary>
    private sealed class Flipping : State<Squeept>
    {
        /// <inheritdoc/>
        public override State<Squeept> Step(Squeept squeept)
        {
            squeept.Rise(squeept.Gravity);
            return this;
        }
    }

    /// <summary>It has flipped over, and falls back from its next turn.</summary>
    private sealed class Flipped : State<Squeept>
    {
        /// <inheritdoc/>
        public override State<Squeept> Step(Squeept squeept)
        {
            squeept.Rise(squeept.Gravity);
            return new FallingBack();
        }
    }

    /// <summary>It falls until it is back in the lava.</summary>
    private sealed class FallingBack : State<Squeept>
    {
        /// <inheritdoc/>
        public override State<Squeept> Step(Squeept squeept)
        {
            squeept.Position += new PixelOffset(Pixels.Zero, squeept.Velocity.Y);
            if (squeept.Position.Y.Whole % squeept.Values.ScreenHeight < squeept.Values.ScreenHeight - squeept.Values.BlockHeight)
            {
                squeept.Velocity = squeept.Velocity.WithY(squeept.Velocity.Y + squeept.Gravity);
                return this;
            }

            // Back where it was placed, keeping where it lay within a pixel for its next leap.
            squeept.Position = new PixelPosition(
                Pixels.FromParts(squeept._placed.X.Whole, squeept.Position.X.Fraction), Pixels.FromParts(squeept._placed.Y.Whole, squeept.Position.Y.Fraction));
            squeept.Play("hidden");
            squeept.AlwaysActive = false;
            return new BeginLeap();
        }
    }

    /// <summary>Moves it by its speed and lets gravity slow or quicken that.</summary>
    /// <param name="gravity">The speed down it gains each update, in pixels an update.</param>
    protected virtual void Rise(Pixels gravity)
    {
        Position += new PixelOffset(Pixels.Zero, Velocity.Y);
        Velocity = Velocity.WithY(Velocity.Y + gravity);
    }
}
