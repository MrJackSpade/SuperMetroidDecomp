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
/// Lit (the experiment of #3999): its visor and its band of lights shine on its hull ("HullGlow", which
/// throws no light), the band in the red its glow shows; and the band throws its light down, red, black to full as strong
/// as it is bright, so it pulses with the glow: from every pixel of the band light falls downward, widening as it goes
/// and fading with distance, so the light spreads down from the band's whole length as a soft fan below the hull (a
/// picture of it made once from the band's pixels in its glow's map). Presentation alone: nothing of play reads it.
/// </para>
/// </remarks>
[ModOverridable]
public partial class Gunship : RoomObject, IShowsWork, ITriggerTarget, ICarriesGround, Engine.Core.ITakes<Escape>, Engine.Core.ITakes<ElevatorJourney>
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

    /// <summary>The name its visor's colours are changed under.</summary>
    private const string VisorColours = "GunshipVisor";

    /// <summary>
    /// Its visor's greens, shown greener: the cartridge's lean to teal (much blue in them), and the owner found the visor
    /// too teal (2026-11-30). Each keeps its brightness; its blue is mostly taken out.
    /// </summary>
    private static readonly ColourSwap[] VisorGreener =
    [
        new(Color.Color8(0x00, 0xff, 0x73), Color.Color8(0x1a, 0xff, 0x3a)),
        new(Color.Color8(0x00, 0xa5, 0x4a), Color.Color8(0x10, 0xa5, 0x2a)),
        new(Color.Color8(0x00, 0x63, 0x29), Color.Color8(0x00, 0x63, 0x18)),
    ];

    /// <summary>The colour its band of lights is pictured in, and the region of its hull's picture it lies in.</summary>
    private static readonly Color BandPictured = Colors.Black;

    /// <summary>The region of its hull's picture the band lies in, by which it is told from others in the same colour.</summary>
    private const int BandRegion = 1;

    /// <summary>The red of the band's light: the owner's, "the original was just black to red", not the band's pink.</summary>
    private static readonly Color Red = new(1f, 0.06f, 0.02f);

    /// <summary>How many rows at the foot of its hull's picture the band's light is made about: its middle is theirs.</summary>
    private const int BandRows = 48;

    /// <summary>How strongly the band's light falls at its brightest.</summary>
    private const float BandStrength = 4f;

    /// <summary>
    /// How far below the band its light reaches and past the hull's sides, in pixels; how much wider it spreads for each
    /// pixel it falls; and over how many pixels it fades to a third.
    /// </summary>
    private const int BandFall = 120, BandSide = 72;

    /// <summary>How much wider the band's light spreads for each pixel it falls, and over how many pixels it fades to a third.</summary>
    private const float BandSpread = 0.6f, BandFade = 42;

    /// <summary>
    /// For each picture's glow map, the picture of the light its band throws down; and that picture for each band, by
    /// where its pixels lie. The light is made once a band, and the maps whose band lies the same share it, as all the
    /// gunship's do: made again for each map, it held the frame 20 ms each time the band first showed in a
    /// map, and each new picture had Godot build its atlas of lights' pictures again (#4326).
    /// </summary>
    private static readonly PerPicture<ImageTexture> BandFans = new();

    /// <summary>
    /// The pictures of the light thrown down made so far, by the size of the part of the map the light is made about and
    /// where the band's pixels lie in it.
    /// </summary>
    private static readonly Dictionary<string, ImageTexture> FansByBand = new(StringComparer.Ordinal);

    /// <summary>Where its hull's visual is, named once and not made from its text each frame.</summary>
    private static readonly NodePath HullPath = "Hull";

    /// <summary>The band's light, made once.</summary>
    private readonly PointLight2D _bandLight = new() { Name = "BandLight", Height = 40, ShadowEnabled = false, Enabled = false };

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

    /// <summary>How far each update of its settling moves it, and how far each beat of its bobbing does.</summary>
    private static readonly int[] LandingBrakes = [1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, -1, -1, -1, -1, -1, -1];

    /// <summary>How far down each beat of its bobbing moves it, in pixels, over and over.</summary>
    private static readonly int[] Bobs = [1, -1, -1, 1];

    /// <summary>How far across from Samus the clouds of dust rise to each side, in pixels, in the order of its data's dust effects.</summary>
    private static readonly int[] DustAcross = [64, 72, 80];

    /// <summary>How many updates its hatch takes to open or close, and each beat of its bobbing lasts.</summary>
    private const int HatchUpdates = 144, BobUpdates = 16;

    /// <summary>How far above her middle its place sits while she is aboard.</summary>
    private const int TopAboveSamus = 17;

    /// <summary>How much of each thing she carries the ship gives her each update she is aboard.</summary>
    private const int RefillEach = 2;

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

    /// <summary>Which beat of its bobbing comes next, of <see cref="Bobs"/>.</summary>
    private int _bob;

    /// <summary>How many updates there are until that beat.</summary>
    private int _bobWait;

    /// <summary>How many updates there are until its hover is heard again.</summary>
    private int _hoverWait;

    /// <summary>Which update of its settling comes next, of <see cref="LandingBrakes"/>.</summary>
    private int _brake;

    /// <summary>How many updates it has shaken for as its engines catch.</summary>
    private int _rumble;

    /// <summary>How fast it rises as it leaves, in pixels an update, once it gathers speed.</summary>
    private Pixels _escapeSpeed;

    /// <summary>The hatch's timeline as it plays; null for a hatch whose data names none.</summary>
    private TimelinePlayer? _pad;

    /// <summary>The effects of the dust its engines raise to its right, one for each place of <see cref="DustAcross"/>.</summary>
    private readonly List<string> _dustEffects = [];

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _dustEffects.Clear();
        _dustEffects.AddRange(Values.DustEffects);
        if (_dustEffects.Count != DustAcross.Length)
            throw new InvalidDataException($"The gunship must name {DustAcross.Length} dust effects, one for each place its engines raise dust to a side.");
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

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (GetNodeOrNull<ActorVisual>(HullPath) is not { } hull)
            return;
        if (_bandLight.GetParent() is null)
        {
            AirLight.ShowIn(_bandLight);
            AddChild(_bandLight);
        }

        // The band's red as its glow shows it now, its light as strong as that is bright.
        Color red = hull.ShownAs(BandPictured, BandRegion);
        float level = Math.Max(red.R, Math.Max(red.G, red.B));
        _bandLight.Enabled = hull.IsVisibleInTree() && hull.ShownEmission is not null && level > 0 && Room.Light.Shows(Look.Lighting);
        if (!_bandLight.Enabled || hull.ShownEmission is not { } map)
            return;
        _bandLight.Texture = BandFan(map);
        // The light thrown down is red, black to full as the band pulses: the band's own reds lean to pink (their blue).
        _bandLight.Color = Red;
        _bandLight.Energy = BandStrength * level * Room.Light.Given;
        // At the middle of the rows it is made about, at the foot of the hull's picture.
        _bandLight.GlobalPosition = hull.ToGlobal(hull.ShownMiddle + new Vector2(0, (map.GetSize().Y - BandRows) / 2));
    }

    /// <summary>
    /// The light the band throws down, as a picture centred on the middle of the last <see cref="BandRows"/> rows of its
    /// hull's picture: from each pixel of the band (its pictured colour in the glow's map) light falls straight down,
    /// spreading wider as it goes and fading with distance, against its brightest place and lifted (its square root), so it reads well below the band. Made
    /// once a band (<see cref="BandFans"/>).
    /// </summary>
    /// <param name="map">The glow's map of the picture its hull shows, in which the band is black.</param>
    /// <returns>The picture of the light, made once for each picture of the hull.</returns>
    /// <exception cref="InvalidOperationException">The map shows no band.</exception>
    protected virtual ImageTexture BandFan(Texture2D map)
    {
        if (BandFans.TryGetValue(map, out ImageTexture? made))
            return made;
        Image image = ContentLibrary.PixelsOf(map);
        image.Convert(Image.Format.Rgba8);
        int mapWidth = image.GetWidth(), mapHeight = image.GetHeight();
        byte[] mapPixels = image.GetData();
        var band = new List<(int X, int Y)>();
        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                int at = 4 * (y * mapWidth + x);
                if (mapPixels[at + 3] > 0 && mapPixels[at] == BandPictured.R8 && mapPixels[at + 1] == BandPictured.G8 && mapPixels[at + 2] == BandPictured.B8)
                    band.Add((x, y - (mapHeight - BandRows)));
            }
        }

        if (band.Count == 0)
            throw new InvalidOperationException("The gunship's glow map shows no band of lights to throw light down from.");
        string lies = $"{mapWidth}x{BandRows}:{string.Join(';', band)}";
        if (!FansByBand.TryGetValue(lies, out ImageTexture? fan))
            FansByBand[lies] = fan = FanOf(band, mapWidth);
        return BandFans[map] = fan;
    }

    /// <summary>The light a band of pixels lying in the last <see cref="BandRows"/> rows of a map so wide throws down (<see cref="BandFan"/>).</summary>
    /// <param name="band">Where each of the band's pixels lies in those rows, one at least.</param>
    /// <param name="mapWidth">How many pixels wide the map is.</param>
    /// <returns>The picture of the light.</returns>
    protected virtual ImageTexture FanOf(List<(int X, int Y)> band, int mapWidth)
    {
        // Centred on the middle of those rows: as far above it as below, so the light's middle is theirs.
        int width = mapWidth + 2 * BandSide, half = BandRows / 2 + BandFall, height = 2 * half;
        int left = BandSide, top = half - BandRows / 2;
        // How much each pixel of the band throws on each pixel it falls by and lies across from it, the same for every
        // pixel of the band: worked out once, not again for each (that held the frame 21 ms as the gunship was first
        // seen leaving, #4326).
        var reaches = new int[BandFall];
        var weights = new float[BandFall][];
        for (int fall = 0; fall < BandFall; fall++)
        {
            float spread = 1.5f + fall * BandSpread;
            float fading = MathF.Exp(-fall / BandFade) / spread;
            int reach = reaches[fall] = (int)MathF.Ceiling(spread * 3);
            weights[fall] = new float[2 * reach + 1];
            for (int dx = -reach; dx <= reach; dx++)
            {
                float across = dx / spread;
                weights[fall][dx + reach] = fading * MathF.Exp(-across * across);
            }
        }

        var strength = new float[width * height];
        foreach ((int bx, int by) in band)
        {
            for (int fall = 0; fall < BandFall; fall++)
            {
                int y = top + by + fall;
                int reach = reaches[fall];
                float[] thrown = weights[fall];
                for (int dx = -reach; dx <= reach; dx++)
                {
                    int x = left + bx + dx;
                    if (x < 0 || x >= width)
                        continue;
                    strength[y * width + x] += thrown[dx + reach];
                }
            }
        }

        float brightest = strength.Max();
        var pixels = new byte[strength.Length * 4];
        for (int i = 0; i < strength.Length; i++)
        {
            // Its spread lifted, so the light reads well below the band and not only at it; grey, as clear as bright.
            float s = MathF.Sqrt(strength[i] / brightest);
            byte level = (byte)Math.Clamp(s * 255.0, 0, 255);
            pixels[4 * i] = pixels[4 * i + 1] = pixels[4 * i + 2] = pixels[4 * i + 3] = level;
        }

        return ImageTexture.CreateFromImage(Image.CreateFromData(width, height, false, Image.Format.Rgba8, pixels));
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

    /// <summary>Coming down out of the sky with her aboard.</summary>
    private sealed class DescendToLand : State<Gunship>
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            ship.MoveWithSamus(samus, Pixels.FromNumber(ship.Position.Y.Whole < ship._restY - ship.Values.DescentSlowsAbove ? 4.5 : 2.5));
            if (ship.Position.Y.Whole < ship._restY)
                return ship._phase.Current;

            // The ship alone is set at its landing height, keeping its part of a pixel; Samus stays as far down
            // as the last of the descent took her.
            ship.Position = new PixelPosition(ship.Position.X, ship.Position.Y.WithWhole(ship._restY));
            ship._brake = 0;
            ship._phase.ChangeTo(new LandingBrakesStage());
            return ship._phase.Current;
        }
    }

    /// <summary>Settling at its landing height, sinking a little and rising again.</summary>
    private sealed class LandingBrakesStage : State<Gunship>
    {
        /// <inheritdoc/>
        public override string Name => "LandingBrakes";

        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            ship.MoveWithSamus(samus, Pixels.FromWhole(LandingBrakes[ship._brake]));
            if (++ship._brake < LandingBrakes.Length)
                return ship._phase.Current;
            (ship._bob, ship._bobWait) = (0, 1);

            // She is put a pixel right of the ship's middle, which the view does not follow as a move of hers.
            samus.BeMovedAcrossUnfollowed(new PixelPosition(samus.Position.X.WithWhole(ship.Position.X.Whole + 1), samus.Position.Y));
            ship.OpenHatch();
            ship._phase.ChangeTo(new WaitForLandingHatch());
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch opening for her to arrive by.</summary>
    private sealed class WaitForLandingHatch : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (--ship._timer <= 0)
                ship._phase.ChangeTo(new RaiseArrival());
            return ship._phase.Current;
        }
    }

    /// <summary>Raising her out onto the hull.</summary>
    private sealed class RaiseArrival : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            samus.BeMovedBy(PixelOffset.FromWhole(0, -1));
            if (samus.Position.Y.Whole >= ship._restY - 30)
                return ship._phase.Current;
            ship.CloseHatch();
            ship._phase.ChangeTo(new FinishLanding());
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch closing behind her, after which she is let go and the game is saved.</summary>
    private sealed class FinishLanding : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            if (--ship._timer > 0)
                return ship._phase.Current;
            ship._phase.ChangeTo(new Idle());

            // She is let go still in the front view.
            samus.ChangeState(StandingForwardState.Of(samus));
            // Having landed, the game is saved.
            ship.Save();
            return ship._phase.Current;
        }
    }

    /// <summary>Hovering, until she asks to be taken in.</summary>
    private sealed class Idle : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            ship.TakeSamusIn(samus);
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch opening to take her in.</summary>
    private sealed class WaitForHatchToOpen : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (--ship._timer <= 0)
                ship._phase.ChangeTo(new LowerSamus());
            return ship._phase.Current;
        }
    }

    /// <summary>Lowering her in.</summary>
    private sealed class LowerSamus : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            samus.BeMovedBy(PixelOffset.FromWhole(0, 2));
            if (samus.Position.Y.Whole < ship._restY + 18)
                return ship._phase.Current;
            ship.CloseHatch();
            ship._phase.ChangeTo(new WaitForHatchToClose());
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch closing over her.</summary>
    private sealed class WaitForHatchToClose : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (--ship._timer <= 0)
                ship._phase.ChangeTo(new RefillOrLeave());
            return ship._phase.Current;
        }
    }

    /// <summary>Refilling her; or, once the escape has begun, stopping the countdown to leave.</summary>
    private sealed class RefillOrLeave : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            if (ship.Room.Progress.Has(StoryEvents.EscapeStarted))
            {
                // She has made it: the countdown stops.
                ship._escape.Stop();
                ship._timer = 5;
                ship._phase.ChangeTo(new WaitForEngines());
                return ship._phase.Current;
            }

            if (!ship.Refill(samus))
                ship._phase.ChangeTo(new AskToSave());
            return ship._phase.Current;
        }
    }

    /// <summary>Asking her whether to save.</summary>
    private sealed class AskToSave : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            // The saving is heard and told of before the answer comes back: play stays stopped through both,
            // and the answer is back before the ship's next turn. Where the HUD tells that the game is saved in place of
            // the message, the question alone stops play, and the ship saves in a step of its own.
            if (ship.SaveQuestion.Length == 0)
                ship.Answered(yes: false);
            else if (ship.SavedMessage.Length > 0 && !ship.Room.Definition.ShowsDoneMessage(ship.Room.Session, ship.SavedMessage))
                ship.Room.RequestQuestion(ship.SaveQuestion, ship.BeginSaving);
            else
                ship.Room.RequestQuestion(ship.SaveQuestion, ship.Answered, ship.SavedMessage.Length == 0 ? null
                    : new MessageAfterYes(ship.Values.SavingSound, ship.Values.SavingUpdates, ship.SavedMessage, ship.Values.SavedMessageHoldUpdates, ship.Values.SavedMessageBeforeOpeningUpdates));
            return ship._phase.Current;
        }
    }

    /// <summary>Saving, where the HUD tells of it in place of a message.</summary>
    private sealed class Saving : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (ship._timer == 0)
                ship.LetHerOut();
            else
                ship._timer--;
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch opening to let her out.</summary>
    private sealed class WaitForExitHatch : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (--ship._timer <= 0)
                ship._phase.ChangeTo(new RaiseSamus());
            return ship._phase.Current;
        }
    }

    /// <summary>Raising her out onto the hull again.</summary>
    private sealed class RaiseSamus : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            samus.BeMovedBy(PixelOffset.FromWhole(0, -2));
            if (samus.Position.Y.Whole >= ship._restY - 30)
                return ship._phase.Current;
            ship.CloseHatch();
            ship._phase.ChangeTo(new FinishExit());
            return ship._phase.Current;
        }
    }

    /// <summary>Its hatch closing behind her, after which she is let go.</summary>
    private sealed class FinishExit : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            if (--ship._timer > 0)
                return ship._phase.Current;
            ship._phase.ChangeTo(new Idle());
            samus.ChangeState(StandingForwardState.Of(samus));
            return ship._phase.Current;
        }
    }

    /// <summary>A moment before its engines catch.</summary>
    private sealed class WaitForEngines : Landed
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            if (--ship._timer <= 0)
            {
                ship._rumble = 0;
                ship._phase.ChangeTo(new FireUpEngines());
            }
            return ship._phase.Current;
        }
    }

    /// <summary>Shaking on the ground as they catch, raising dust.</summary>
    private sealed class FireUpEngines : State<Gunship>
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            // It shakes on the ground, harder as its engines catch, and raises dust.
            int shake = (ship._rumble >= 64 ? 2 : 1) * (ship._rumble % 2 == 1 ? 1 : -1);
            samus.BeMovedBy(PixelOffset.FromWhole(0, shake));
            ship.PlaceAbout(samus);
            if (++ship._rumble == 64)
            {
                // Each cloud is one of the enemies' shots on the cartridge: it holds one of the room's places while
                // it plays, and is not made with none free. Those to the right come first.
                ship.RaiseDust(samus, toLeft: false);
                ship.RaiseDust(samus, toLeft: true);
            }

            if (ship._rumble >= 128)
                ship._phase.ChangeTo(new SteadyLiftoff());
            return ship._phase.Current;
        }
    }

    /// <summary>Rising at one speed.</summary>
    private sealed class SteadyLiftoff : State<Gunship>
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            samus.BeMovedBy(PixelOffset.FromWhole(0, -2));
            ship.PlaceAbout(samus);
            if (ship.Position.Y.Whole < ship._restY - 223)
            {
                ship._escapeSpeed = Pixels.FromWhole(2);
                ship._phase.ChangeTo(new AcceleratingLiftoff());
            }
            return ship._phase.Current;
        }
    }

    /// <summary>Rising faster and faster.</summary>
    private sealed class AcceleratingLiftoff : State<Gunship>
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            ship.Accelerate(samus);
            if (ship.Position.Y.Whole >= ship._restY - 863)
                return ship._phase.Current;
            ship._phase.ChangeTo(new Away());
            ship.Tell(ship.ToldWhenAway, "start");
            return ship._phase.Current;
        }
    }

    /// <summary>Gone from the planet, what follows it told to start; it still rises.</summary>
    private sealed class Away : State<Gunship>
    {
        /// <inheritdoc/>
        public override State<Gunship> Step(Gunship ship)
        {
            Player samus = ship.Room.Player;
            ship.Accelerate(samus);
            return ship._phase.Current;
        }
    }

    /// <summary>With Samus standing on its hatch, a press of down takes her in.</summary>
    /// <param name="samus">Samus, who must be standing within 8 pixels of the ship's middle; she is turned to face forward.</param>
    protected virtual void TakeSamusIn(Player samus)
    {
        if (!samus.Input.WasPressed(GameAction.Down) || samus.State is not (StandingState or StandingForwardState))
            return;
        PixelOffset from = samus.Position - Position;
        if (from.X.Whole <= -8 || from.X.Whole > 8 || from.Y.Whole <= -64 || from.Y.Whole > 0)
            return;
        samus.ChangeState(FacingForwardState.Of(samus, turned: true));

        // Going aboard ends an elevator's ride and disarms its door.
        _journey.End();

        // She is put over the ship's middle, keeping her part of a pixel, and the view does not follow that.
        if (samus.Position.X.Whole != Position.X.Whole)
        {
            samus.BeMovedAcrossUnfollowed(new PixelPosition(samus.Position.X.WithWhole(Position.X.Whole), samus.Position.Y));
        }

        OpenHatch();
        _phase.ChangeTo(new WaitForHatchToOpen());
    }

    /// <summary>
    /// Her answer has come back: a yes saves, and either way the pad opens to let her out, with its sound. It is
    /// acted on as it comes back, on the turn that asked, and the pad's wait counts from the ship's next turn: the
    /// cartridge's ship asks, saves and opens its pad in one turn (<c>$A2:AB1F</c>).
    /// </summary>
    /// <param name="yes">What she answered; no where the ship has no question to ask.</param>
    protected virtual void Answered(bool yes)
    {
        if (yes)
            Save();
        LetHerOut();
    }

    /// <summary>The pad opens to let her out.</summary>
    protected virtual void LetHerOut()
    {
        OpenHatch();
        _phase.ChangeTo(new WaitForExitHatch());
    }

    /// <summary>Her answer has come back, where the HUD tells of the saving: a yes saves, as a station does as its work begins, with its sound, and she waits it out.</summary>
    /// <param name="yes">What she answered; a no lets her out at once.</param>
    protected virtual void BeginSaving(bool yes)
    {
        if (!yes)
        {
            Answered(yes: false);
            return;
        }

        Save();
        if (Values.SavingSound.Length > 0)
            Room.Sounds.Request(Values.SavingSound, channel: "menu");
        _timer = Values.SavingUpdates;
        _phase.ChangeTo(new Saving());
    }

    /// <summary>Saves the game, to resume at the entry point it names.</summary>
    protected virtual void Save()
    {
        if (SavesAt.Length == 0)
            throw new InvalidOperationException($"The gunship \"{Name}\" names no entry point for a game saved in it to resume at.");
        Room.RequestSave(Room.SceneFilePath, SavesAt);
    }

    /// <summary>Gives her <see cref="RefillEach"/> of her energy and of each kind of ammunition, her reserves taking the energy she has no room for.</summary>
    /// <param name="samus">Samus, whose inventory is filled, no further than full.</param>
    /// <returns>Whether she is still short of anything.</returns>
    protected virtual bool Refill(Player samus)
    {
        Inventory inventory = samus.Inventory;

        // Her energy takes its two; what of them it has no room for goes to her reserves, on the same update.
        EnergyRestore.Give(inventory, RefillEach);
        bool shortOfAny = !inventory.IsFull(Inventory.Energy) || !inventory.IsFull(Amounts.ReserveEnergy);
        foreach (string amount in new[] { Amounts.Missiles, Amounts.SuperMissiles, Amounts.PowerBombs })
        {
            inventory.Add(amount, RefillEach);
            shortOfAny |= !inventory.IsFull(amount);
        }

        return shortOfAny;
    }

    /// <summary>
    /// Raises the clouds of dust of one side of the ship, from the nearest out. They are drawn to its right: to its left
    /// each is the one of its right mirrored.
    /// </summary>
    /// <param name="samus">Samus, aboard, whom the clouds rise about.</param>
    /// <param name="toLeft">Whether they rise to the ship's left.</param>
    protected virtual void RaiseDust(Player samus, bool toLeft)
    {
        for (int cloud = 0; cloud < DustAcross.Length; cloud++)
        {
            int across = toLeft ? -DustAcross[cloud] : DustAcross[cloud];
            var dust = Effect.Of(FrameTimeline.Read(Room.Content, _dustEffects[cloud]), samus.Position + PixelOffset.FromWhole(across, 80), holdsPlace: true);
            if (!Room.Spawn(dust))
                continue;
            foreach (ActorVisual visual in EntityNode.ChildrenOf<ActorVisual>(dust))
                visual.Mirror(toLeft);
        }
    }

    /// <summary>Rises with her a little faster than on the update before, up to nearly ten pixels an update, where its speed drops back to nine and grows again.</summary>
    /// <param name="samus">Samus, who is moved, the ship being set about her.</param>
    protected virtual void Accelerate(Player samus)
    {
        _escapeSpeed += Pixels.FromNumber(0.25);
        if (_escapeSpeed >= Pixels.FromWhole(10))
            _escapeSpeed = Pixels.FromWhole(9);
        samus.BeMovedBy(new PixelOffset(Pixels.Zero, -_escapeSpeed));
        PlaceAbout(samus);
    }

    /// <summary>Sets the ship about Samus: its place a set height above her whole place, keeping its own part of a pixel.</summary>
    /// <param name="samus">Samus, aboard, whose height alone the ship is set by.</param>
    protected virtual void PlaceAbout(Player samus) =>
        Position = new PixelPosition(Position.X, Position.Y.WithWhole(samus.Position.Y.Whole - TopAboveSamus));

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
        _bobWait = BobUpdates;
        Position += PixelOffset.FromWhole(0, Bobs[_bob]);
        _bob = (_bob + 1) % Bobs.Length;
    }

    /// <summary>Its hatch opens, with its sound, <see cref="_timer"/> counting it open.</summary>
    protected virtual void OpenHatch()
    {
        ShowPad(Values.PadOpening);
        _timer = HatchUpdates;
        Sound(Values.PadOpeningSound);
    }

    /// <summary>
    /// Its hatch closes, with its sound, each time: behind Samus landed (<c>$A2:A982</c>), over her going in
    /// (<c>$A2:AA8F</c>) and behind her coming out (<c>$A2:ABA0</c>).
    /// </summary>
    protected virtual void CloseHatch()
    {
        ShowPad(Values.PadClosing);
        _timer = HatchUpdates;
        Sound(Values.PadClosingSound);
    }

    /// <summary>Starts a timeline of its hatch, shown from its next update.</summary>
    /// <param name="timeline">Where it lies in the assets tree; empty to leave the hatch as it is.</param>
    protected virtual void ShowPad(string timeline)
    {
        if (timeline.Length > 0)
            _pad = new TimelinePlayer(FrameTimeline.Read(Room.Content, timeline));
    }
}
