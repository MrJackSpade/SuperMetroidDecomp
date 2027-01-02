using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Game.Data;
using Godot;

namespace Game.Objects;

/// <summary>
/// Samus's gunship. It hovers where it landed, bobbing. When she stands on its hatch and presses down it takes her
/// in, refills everything she carries, asks whether to save, and lets her out again. Told to "land", it comes down
/// out of the sky with her aboard. Once the escape has begun, taking her in is the end: it fires its engines and
/// leaves the planet.
/// </summary>
/// <remarks>
/// Its visuals are "Hull", which shows the picture its data names "hull", and "Pad", its hatch behind that, which plays
/// the timelines its data names "pad_closed", "pad_opening" and "pad_closing". Its data also says how far its hatch lies
/// above its hull, and lists the "dust_effects" its engines raise, one for each place they rise from to its right, which are mirrored to its
/// left. Its lights glow for as long as its room is there: its data names the steps of that change of colours ("glow"), which it adds to the room's effects as it is
/// set up and shows on its two visuals. The hull she stands on is the room's own
/// terrain, laid where it rests (<see cref="ICarriesGround"/>), so that rain falls on the hull where it is seen as it lands;
/// where the gunship stands is the place of its hull's upper half at rest.
/// <para>
/// Lit (#3999): its visor and its band of lights shine on its hull ("HullGlow", which
/// throws no light), the band in the red its glow shows; and the band throws its light down, red, black to full as strong
/// as it is bright, so it pulses with the glow: from every pixel of the band light falls downward, widening as it goes
/// and fading with distance, so the light spreads down from the band's whole length as a soft fan below the hull (a
/// picture of it made once from the band's pixels in its glow's map). Presentation alone: nothing of play reads it.
/// </para>
/// </remarks>
[ModOverridable]
public partial class Gunship : RoomObject, Rooms.IShownAtRest, IShowsWork, ITriggerTarget, ICarriesGround, ICarriesHerInside, Engine.Core.ITakes<Escape>, Engine.Core.ITakes<ElevatorJourney>
{
    /// <summary>The session's escape's countdown, handed as this is made.</summary>
    private Escape _escape = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<Escape>.Take(Escape service) => _escape = service;

    /// <summary>The session's elevator's journey, handed as this is made.</summary>
    private ElevatorJourney _journey = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ElevatorJourney>.Take(ElevatorJourney service) => _journey = service;

    /// <inheritdoc/>
    public override GunshipValues Values => (GunshipValues)base.Values;

    /// <inheritdoc/>
    protected override GunshipValues NewValues() => new();

    /// <summary>What is told to "start" once it has left the planet: the departure that follows it.</summary>
    [Export]
    public virtual Godot.Collections.Array<NodePath> ToldWhenAway { get; set; } = [];

    /// <summary>The question it asks once it has refilled her, by name, answered yes or no.</summary>
    [Export]
    public virtual string SaveQuestion { get; set; } = "";

    /// <summary>The message shown once the game is saved, by name.</summary>
    [Export]
    public virtual string SavedMessage { get; set; } = "";

    /// <summary>
    /// The entry point a game saved in it resumes at: on the ship, with the view where the cartridge puts both as it
    /// loads a game saved there.
    /// </summary>
    [Export]
    public virtual string SavesAt { get; set; } = "";

    /// <summary>What it is doing now, each stage of it a state of its own.</summary>
    private readonly StateMachine<Gunship> _phase;

    /// <summary>Makes it, in the first of its stages.</summary>
    public Gunship()
    {
        _phase = new StateMachine<Gunship>(this, new DescendToLand());
    }

    /// <summary>
    /// Whether she is inside it now: coming down with it and rising out of it, taken in, refilled, asked and let out
    /// again, or leaving the planet. Her visor gives off no light while she is (#4381): it showed through the hull.
    /// </summary>
    public virtual bool HasHerAboard => _phase.Current is not (Idle or FinishLanding or FinishExit or WaitForHatchToOpen);

    /// <summary>How much of its saving it has done, from 0 to 1; none while it is not saving.</summary>
    public virtual float? WorkDone => _phase.Current is not Saving ? null : _timer == 0 ? 1 : 1 - _timer / (float)Values.SavingUpdates;

    /// <summary>The message that says its work is done.</summary>
    public virtual string DoneMessage => SavedMessage;

    /// <summary>How many updates are left of the hatch's opening or closing, of the saving, or of the wait before the engines.</summary>
    private int _timer;

    /// <summary>The height in the room at which it rests, in whole pixels: where the room's scene has it.</summary>
    private int _restY;

    /// <summary>
    /// The terrain that is its hull: how far to each side of its place it reaches, how far above it, and how tall it is, in
    /// pixels. They are whole tiles, with only open air about them.
    /// </summary>
    private const int HullHalfWidth = 96, HullAbove = 15, HullHeight = 80;

    /// <summary>The part of the room, in its pixels, whose terrain is the ship's hull, where it rests. Only what is seen reads it: rain, which falls on the hull where the ship is.</summary>
    public virtual PixelRect GroundAtRest => new(Position.X.Whole - HullHalfWidth, _restY - HullAbove, 2 * HullHalfWidth, HullHeight);

    /// <summary>How far the ship is now from where it rests, in whole pixels right and down.</summary>
    public virtual (int Right, int Down) FromRest => (0, Position.Y.Whole - _restY);

    /// <summary>Which beat of its bobbing comes next, of <see cref="GunshipValues.Bobs"/>.</summary>
    private int _bob;

    /// <summary>How many updates there are until that beat.</summary>
    private int _bobWait;

    /// <summary>How many updates there are until its hover is heard again.</summary>
    private int _hoverWait;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _dustEffects.Clear();
        _dustEffects.AddRange(Values.DustEffects);
        if (_dustEffects.Count != Values.DustAcross.Length)
            throw new InvalidDataException($"The gunship must name {Values.DustAcross.Length} dust effects, one for each place its engines raise dust to a side.");
    }

    /// <summary>What it shows as its room is entered: its hatch shut, and its hull over it.</summary>
    /// <param name="content">The library its definition is read from, drawn with its room's graphics.</param>
    /// <returns>Its hatch and its hull.</returns>
    public virtual IReadOnlyList<Rooms.RestPicture> ShownAtRest(ContentLibrary content)
    {
        ReadDefinition(content);
        ActorVisual pad = GetNode<ActorVisual>("Pad");
        pad.Position = new Vector2(0, -Values.PadAboveTop);
        return [Rooms.RestPicture.Of(content, pad, FrameTimeline.Read(content, Values.PadClosed).Steps[0]),
            Rooms.RestPicture.Of(content, GetNode<ActorVisual>("Hull"), new TimelineStep(Values.HullPicture, 1, []))];
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _restY = Position.Y.Whole;
        (_bob, _bobWait, _hoverWait) = (0, 1, 71);
        _phase.ChangeTo(new Idle());
        GetNodeOrNull<ActorVisual>("Hull")?.Show(Values.HullPicture);
        if (GetNodeOrNull<ActorVisual>("Pad") is { } pad)
            pad.Position = new Vector2(0, -Values.PadAboveTop);
        ShowPad(Values.PadClosed);

        // Its lights glow from the room's first update on, among the room's changes of colours.
        var glow = new ColourEffect { Name = "GunshipGlow", StepsFile = Values.GlowFile, OnTerrain = false, OnBackdrops = false };
        Room.AddEffect(glow);
        foreach (ActorVisual piece in GetChildren().OfType<ActorVisual>())
        {
            glow.ShowOn(piece);
            // Its visor greener than the cartridge's, which leans to teal (the owner's, 2026-11-30, #3999).
            piece.Recolour(VisorColours, VisorGreener);
        }
    }

    /// <summary>Told a word by a trigger of the room, a rule or another thing of it.</summary>
    /// <param name="what">The word; one it does not know is an error.</param>
    public virtual void Triggered(string what)
    {
        if (what != "land")
            throw new ArgumentException($"The gunship can be told to \"land\", not \"{what}\".", nameof(what));
        // It starts about Samus, where she arrives high over the landing site, with her aboard.
        Player samus = Room.Player;
        samus.ChangeState(FacingForwardState.Of(samus));
        PlaceAbout(samus);
        _hoverWait = 1;
        _phase.ChangeTo(new DescendToLand());
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        if (--_hoverWait <= 0)
        {
            _hoverWait = 70;
            Sound(Values.HoverSound);
        }

        if (_phase.Current is Landed)
            Bob();
        _pad?.Step();
        if (_pad is not null)
            GetNodeOrNull<ActorVisual>("Pad")?.Show(_pad.Shown);

        _phase.Step();
    }

    /// <summary>A stage it is landed in, from its settling until its engines fire: it bobs through every one.</summary>
    private abstract class Landed : State<Gunship>;

    /// <summary>Sets the ship about Samus: its place a set height above her whole place, keeping its own part of a pixel.</summary>
    /// <param name="samus">Samus, aboard, whose height alone the ship is set by.</param>
    protected virtual void PlaceAbout(Player samus) =>
        Position = new PixelPosition(Position.X, Position.Y.WithWhole(samus.Position.Y.Whole - Values.TopAboveSamus));

    /// <summary>Moves the ship, and Samus with it.</summary>
    /// <param name="samus">Samus, aboard, moved as far as the ship is.</param>
    /// <param name="down">How far, less than nothing for up.</param>
    protected virtual void MoveWithSamus(Player samus, Pixels down)
    {
        Position += new PixelOffset(Pixels.Zero, down);
        samus.BeMovedBy(new PixelOffset(Pixels.Zero, down));
    }

    /// <summary>It bobs where it hovers.</summary>
    protected virtual void Bob()
    {
        if (--_bobWait > 0)
            return;
        _bobWait = Values.BobUpdates;
        Position += PixelOffset.FromWhole(0, Values.Bobs[_bob]);
        _bob = (_bob + 1) % Values.Bobs.Length;
    }
}
