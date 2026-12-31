using System.Text.Json;
using Game.Effects;
using Godot;

namespace Game.Tests;

/// <summary>
/// A one-off for #3999: plays each weapon blast's designed 3D effect (<see cref="BlastInDepth"/>) through
/// its life at the game's sixty updates a second (run with --fixed-fps 60), capturing it at the middle of each of the
/// blast's pictures, four times the game's pixels, for the comparison sheet beside those pictures.
/// </summary>
public partial class BlastSheet : Node
{
    /// <summary>The folder of extracted assets the timelines and pictures are read from, in the worktree this was written in.</summary>
    private const string Assets = @"C:\Users\Service Account\SuperMetroidDecomp\.worktrees\v220\Game\assets";

    /// <summary>The folder the captures and their list, <c>manifest.jsonl</c>, are written to, made if it is not there.</summary>
    private const string Out = @"C:\Users\Service Account\SuperMetroidDecomp\.worktrees\v220\Tests\TestTemp\fx\blast_sheet";

    /// <summary>How many pixels of a capture one of the game's takes each way.</summary>
    private const int Scale = 4;

    /// <summary>The blasts played, in order: the name of each one's row on the sheet, and the timeline of its pictures among the assets.</summary>
    private static readonly (string Row, string Timeline)[] Blasts =
    [
        ("power", "samus/shots/power/burst.json"), ("ice", "samus/shots/ice/burst.json"), ("plasma", "samus/shots/plasma/burst.json"),
        ("plasma_ice", "samus/shots/plasma_ice/burst.json"), ("spazer", "samus/shots/spazer/burst.json"), ("spazer_ice", "samus/shots/spazer_ice/burst.json"),
        ("missile", "samus/shots/missile_burst.json"), ("super_missile", "samus/shots/super_missile_burst.json"),
        ("bomb", "samus/shots/bomb_burst_timeline.json"), ("dud", "effects/dud_shot.json"),
        ("enemy_small", "effects/enemy_death_small.json"), ("enemy_normal", "effects/enemy_death_normal.json"),
        ("enemy_contact", "effects/enemy_death_samus_contact.json"), ("small_explosion", "effects/small_explosion.json"),
        ("eye_door_spit_burst", "enemies/eye_door_spit/burst.json"), ("eye_door_spit_shot", "enemies/eye_door_spit/shot.json"),
    ];

    /// <summary>The enemy spits built in 3D (SpitInDepth): each picture shown on its own for a while, as the form the step that shows it names, then captured.</summary>
    private static readonly (string Row, string Picture, string Form)[] Spits =
    [
        ("fune_fireball", "enemies/fune/fireball_left/projectile_fune_namihe_fireball_left_trailing.png", "fireball_left"),
        ("fune_fireball", "enemies/fune/fireball_left/projectile_fune_namihe_fireball_left_round.png", "fireball_left"),
        ("fune_fireball", "enemies/fune/fireball_left/projectile_fune_namihe_fireball_left_dissolving.png", "fireball_left"),
        ("eye_door_spit", "enemies/eye_door_spit/fired/projectile_eye_door_ball_ring_faint.png", "eye_door_ball_ring_faint"),
        ("eye_door_spit", "enemies/eye_door_spit/fired/projectile_eye_door_ball_ring.png", "eye_door_ball_ring"),
        ("eye_door_spit", "enemies/eye_door_spit/fired/projectile_eye_door_ball_ring_cored.png", "eye_door_ball_ring_cored"),
        ("eye_door_spit", "enemies/eye_door_spit/fired/projectile_eye_door_ball_whole.png", "eye_door_ball_whole"),
    ];

    /// <summary>The assets, read as the game reads them: a picture is kept by what it shows, not at its name's path.</summary>
    private static readonly Engine.Content.ContentLibrary Library = new(new Game.DiskAssets(Assets));

    /// <summary>Which of <see cref="Spits"/> is shown or was shown last; -1 before the first.</summary>
    private int _spit = -1;

    /// <summary>The spit shown now; null between one and the next.</summary>
    private SpitInDepth? _spitting;

    /// <summary>The node the spits' lights are put under, made with the first spit; nothing of it is captured.</summary>
    private Node2D? _lights;

    /// <summary>How many updates the spit has been shown for; it is captured at 20.</summary>
    private int _spitAge;

    /// <summary>The world's light the spits' lights are steadied by, flashes not softened, made with the first spit under the node of their lights.</summary>
    private Engine.World.WorldLight? _world;

    /// <summary>What was captured so far, a line of JSON to each: its row, the picture it stands beside, and its own file.</summary>
    private readonly List<string> _manifest = [];

    /// <summary>The picture everything is drawn in and captured from, 64 of the game's pixels each way; null until the scene is ready.</summary>
    private SubViewport? _view;

    /// <summary>Which of <see cref="Blasts"/> is played or was played last; -1 before the first.</summary>
    private int _blast = -1;

    /// <summary>The blast played now; null between one and the next.</summary>
    private BlastInDepth? _playing;

    /// <summary>The pictures of the blast's timeline, each with the update it is captured on, the first being 0.</summary>
    private List<(string Picture, int At)> _captures = [];

    /// <summary>The update of the blast shown next; what is on the view was shown for the one before it.</summary>
    private int _update;

    /// <summary>How many frames to let pass before going on, so that what was just freed is gone from the view.</summary>
    private int _settle;

    /// <summary>Makes the view, black, with a camera that sees it flat on; a failure ends the run.</summary>
    public override void _Ready()
    {
        try
        {
            Directory.CreateDirectory(Out);
            _view = new SubViewport { Size = new Vector2I(64 * Scale, 64 * Scale), OwnWorld3D = true, Msaa3D = Viewport.Msaa.Msaa4X, RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
            var camera = new Camera3D
            {
                Projection = Camera3D.ProjectionType.Orthogonal, Size = 64, Near = 1, Far = 400, Position = new Vector3(0, 0, 100),
                Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = Colors.Black },
            };
            _view.AddChild(camera);
            AddChild(_view);
            camera.Current = true;
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>
    /// Saves the view where the update just drawn is one to be captured, then plays the next: every blast, then every spit,
    /// and at the end writes the list and quits. A failure ends the run.
    /// </summary>
    /// <param name="delta">Not looked at: every frame is taken as a sixtieth of a second.</param>
    public override void _Process(double delta)
    {
        try
        {
            if (_view is null)
                return;
            if (_settle-- > 0)
                return;
            if (_playing is null)
            {
                if (_blast + 1 >= Blasts.Length)
                {
                    if (StepSpits())
                        return;
                    File.WriteAllLines(Path.Combine(Out, "manifest.jsonl"), _manifest);
                    GD.Print("[sheet] done");
                    GetTree().Quit(0);
                    return;
                }

                _blast++;

                // Each picture is captured at the middle of the updates it is shown for.
                _captures = [];
                int at = 0;
                IReadOnlyList<Engine.Shared.TimelineStep> steps = Engine.Shared.FrameTimeline.Read(Library, Blasts[_blast].Timeline).Steps;
                foreach (Engine.Shared.TimelineStep step in steps)
                {
                    _captures.Add((step.Picture, at + step.Updates / 2));
                    at += step.Updates;
                }

                // The blast is the one the form of the timeline's first step begins.
                string first = _captures[0].Picture;
                Rebirth.Values.Game.InDepthData told = Engine.Content.ContentLibrary.ForProject().Data<Rebirth.Values.Game.InDepthData>(ShotsInDepth.DataFile);
                _playing = BlastInDepth.Begin(_view, BlastInDepth.Of(told.Forms.GetValueOrDefault(steps[0].Form), told)
                    ?? throw new InvalidOperationException($"{first} begins no blast."), MostColoured(Library.LoadTexture(first).GetImage()));
                _update = 0;
            }

            // The capture of the update just drawn, then the next update.
            int index = _captures.FindIndex(capture => capture.At == _update - 1);
            if (index >= 0)
            {
                string saved = Path.Combine(Out, $"{_blast:00}_{index}.png");
                _view.GetTexture().GetImage().SavePng(saved);
                _manifest.Add(new System.Text.Json.Nodes.JsonObject { ["row"] = Blasts[_blast].Row, ["picture"] = _captures[index].Picture, ["render"] = saved }.ToJsonString());
            }

            if (_update > _captures[^1].At + 1)
            {
                _playing.Free();
                _playing = null;
                _settle = 3;
                return;
            }

            _playing.Show(Vector3.Zero, 1 / 60f);
            _update++;
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>What the effects in depth are told (<see cref="ShotsInDepth.DataFile"/>).</summary>
    private static Rebirth.Values.Game.InDepthData Told => Engine.Content.ContentLibrary.ForProject().Data<Rebirth.Values.Game.InDepthData>(ShotsInDepth.DataFile);

    /// <summary>What the data says is drawn for the form named <paramref name="form"/>; one it does not tell of throws.</summary>
    /// <param name="form">The form's name, as a timeline's step says it.</param>
    private static Rebirth.Values.Game.InDepthFormData FormOf(string form) =>
        Told.Forms.GetValueOrDefault(form) ?? throw new InvalidOperationException($"The effects in depth are told of no form \"{form}\".");

    /// <summary>Plays the spits one after another, each shown for twenty updates and captured; false once they are all done.</summary>
    private bool StepSpits()
    {
        if (_view is null)
            return false;
        _lights ??= new Node2D();
        if (_lights.GetParent() is null)
            AddChild(_lights);
        _world ??= new Engine.World.WorldLight(_lights);
        if (_spitting is not null && _spitAge >= 20)
        {
            string saved = Path.Combine(Out, $"spit_{_spit:00}.png");
            _view.GetTexture().GetImage().SavePng(saved);
            _manifest.Add(new System.Text.Json.Nodes.JsonObject { ["row"] = Spits[_spit].Row, ["picture"] = Spits[_spit].Picture, ["render"] = saved }.ToJsonString());
            _spitting.Free();
            _spitting = null;
            _settle = 3;
            return true;
        }

        if (_spitting is null)
        {
            if (++_spit >= Spits.Length)
                return false;
            string picture = Spits[_spit].Picture;
            _spitting = new SpitInDepth(_view, _lights, SpitInDepth.Of(FormOf(Spits[_spit].Form)) ?? throw new InvalidOperationException($"{picture} is no spit."), Told.Spits);
            _spitAge = 0;
        }

        Texture2D shown = Library.LoadTexture(Spits[_spit].Picture);
        _spitting.Show(Vector2.Zero, Vector3.Zero, FormOf(Spits[_spit].Form), shown, colour => colour, 1 / 60f, Vector2.Zero, given: 1, _world, _spitAge);
        _spitAge++;
        return true;
    }

    /// <summary>The strongest colour of a blast's first picture, by its saturation times its brightness, which the blast is lit in; white for a picture with no pixel at least half there.</summary>
    /// <param name="image">The picture, which is made four bytes a pixel.</param>
    private static Color MostColoured(Image image)
    {
        image.Convert(Image.Format.Rgba8);
        Color coloured = Colors.White;
        float most = -1;
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                Color colour = image.GetPixel(x, y);
                if (colour.A >= 0.5f && colour.S * colour.V > most)
                    (most, coloured) = (colour.S * colour.V, colour);
            }
        }

        return coloured;
    }

    /// <summary>Writes the whole failure to the standard error and ends the run with the exit code 1.</summary>
    /// <param name="exception">What went wrong in one of Godot's calls, from which it may not escape.</param>
    private void Fail(Exception exception)
    {
        Console.Error.WriteLine(exception.ToString());
        GetTree().Quit(1);
    }
}
