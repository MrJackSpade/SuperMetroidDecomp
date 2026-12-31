using System.Text.Json;
using Engine.Content;
using Game.Effects;
using Godot;

namespace Game.Tests;

/// <summary>
/// A one-off for #3999: renders every beam combination's shot pictures, uncharged and charged, facing
/// right, through ShotsInDepth's own building of a shot's 3D body, at four times the game's pixels, and writes each
/// render with a list of what it is for the contact sheet.
/// </summary>
public partial class ShotSheet : Node
{
    /// <summary>The folder of extracted assets the beam's data and pictures are read from, in the worktree this was written in.</summary>
    private const string Assets = @"C:\Users\Service Account\SuperMetroidDecomp\.worktrees\widescreen\godot\assets";

    /// <summary>The folder the renders and their list, <c>manifest.jsonl</c>, are written to, made if it is not there.</summary>
    private const string Out = @"C:\Users\Service Account\SuperMetroidDecomp\.worktrees\widescreen\test-temp\fx\shot_sheet";

    /// <summary>How many pixels of a render one of the game's takes each way.</summary>
    private const int Scale = 4;

    /// <summary>The pictures rendered, in order, each with the name of its row on the sheet; none twice in a row.</summary>
    private readonly List<(string Row, string Picture)> _cells = [];

    /// <summary>What was rendered so far, a line of JSON to each: its row, its picture and its own file.</summary>
    private readonly List<string> _manifest = [];

    /// <summary>The picture the shots are drawn in, 58 by 48 of the game's pixels; null until the scene is ready.</summary>
    private SubViewport? _view;

    /// <summary>The solid shot in the view, given each picture's shape in turn; null until the scene is ready.</summary>
    private MeshInstance3D? _body;

    /// <summary>Which of <see cref="_cells"/> the view shows; -1 before the first.</summary>
    private int _at = -1;

    /// <summary>How many frames to let pass before the view is saved, so that it shows the new shape.</summary>
    private int _wait;

    /// <summary>Lists every picture of the beam's shots, plain and charged, and makes the view with its camera and light; a failure ends the run.</summary>
    public override void _Ready()
    {
        try
        {
            Directory.CreateDirectory(Out);
            using JsonDocument beam = JsonDocument.Parse(File.ReadAllText(Path.Combine(Assets, "samus/weapons/beam.json")));
            JsonElement root = beam.RootElement;
            Add("power", root.GetProperty("projectile").GetProperty("timeline").GetString()!);
            foreach (JsonElement shot in root.GetProperty("charged_shots").EnumerateArray())
                Add("power charged", shot.GetProperty("projectile").GetProperty("timeline").GetString()!);
            foreach (JsonProperty named in root.GetProperty("variants").EnumerateObject())
            {
                JsonElement variant = named.Value;
                string name = named.Name;
                foreach ((string kind, string label) in new[] { ("shots", name), ("charged_shots", name + " charged") })
                {
                    if (!variant.TryGetProperty(kind, out JsonElement shots) || shots.ValueKind != JsonValueKind.Array)
                        continue;
                    foreach (JsonElement shot in shots.EnumerateArray())
                        Add(label, shot.GetProperty("projectile").GetProperty("timeline").GetString()!);
                }
            }

            _view = new SubViewport { Size = new Vector2I(58 * Scale, 48 * Scale), OwnWorld3D = true, Msaa3D = Viewport.Msaa.Msaa4X, RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
            var camera = new Camera3D
            {
                Projection = Camera3D.ProjectionType.Orthogonal, Size = 48, Near = 1, Far = 400, Position = new Vector3(0, 0, 100),
                Environment = new Godot.Environment
                {
                    BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = Colors.Black,
                    AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 0.75f,
                },
            };
            _view.AddChild(camera);
            _view.AddChild(new DirectionalLight3D { Rotation = new Vector3(Mathf.DegToRad(-40), Mathf.DegToRad(-35), 0), LightEnergy = 0.6f });
            _body = new MeshInstance3D();
            _view.AddChild(_body);
            AddChild(_view);
            camera.Current = true;
            GD.Print($"[sheet] {_cells.Count} pictures");
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Every picture of a shot's timeline facing right, under its row.</summary>
    /// <param name="row">The row's name: the beams it is of, and whether it is charged.</param>
    /// <param name="timeline">The timeline's file among the assets, "{direction}" standing in it for the way the shot flies.</param>
    private void Add(string row, string timeline)
    {
        string file = Path.Combine(Assets, timeline.Replace("{direction}", "right"));
        using JsonDocument steps = JsonDocument.Parse(File.ReadAllText(file));
        foreach (JsonElement step in steps.RootElement.GetProperty("steps").EnumerateArray())
        {
            string picture = step.GetProperty("picture").GetString()!;
            if (!_cells.Contains((row, picture)))
                _cells.Add((row, picture));
        }
    }

    /// <summary>Saves the shot shown and shows the next, once the view has caught up; after the last it writes the list and quits. A failure ends the run.</summary>
    /// <param name="delta">Not looked at: it goes by frames.</param>
    public override void _Process(double delta)
    {
        try
        {
            if (_view is null || _body is null)
                return;
            if (_wait-- > 0)
                return;
            if (_at >= 0)
            {
                string saved = Path.Combine(Out, $"{_at:000}.png");
                _view.GetTexture().GetImage().SavePng(saved);
                _manifest.Add(new System.Text.Json.Nodes.JsonObject { ["row"] = _cells[_at].Row, ["picture"] = _cells[_at].Picture, ["render"] = saved }.ToJsonString());
            }

            _at++;
            if (_at >= _cells.Count)
            {
                File.WriteAllLines(Path.Combine(Out, "manifest.jsonl"), _manifest);
                GD.Print("[sheet] done");
                GetTree().Quit(0);
                return;
            }

            ShotModel.Dress(_body, ShotModel.Build(Image.LoadFromFile(Path.Combine(Assets, _cells[_at].Picture))));
            _wait = 3;
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Writes the whole failure to the standard error and ends the run with the exit code 1.</summary>
    /// <param name="exception">What went wrong in one of Godot's calls, from which it may not escape.</param>
    private void Fail(Exception exception)
    {
        Console.Error.WriteLine(exception.ToString());
        GetTree().Quit(1);
    }
}
