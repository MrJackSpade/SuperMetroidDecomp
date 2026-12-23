using System.IO.Compression;
using Engine.Content;
using Engine.Ui;
using Godot;

namespace Engine.Core;

/// <summary>
/// The Android diagnostic's run (#4942): it says what it does, and plays nothing until any button is pressed; the device
/// is recorded while the demos play (<see cref="DeviceRecording"/>); once they are over the player is told what the report
/// holds and that any button saves it, and Android's own screen asks them where, which lets the app write that one file.
/// The report is one zip of the summary, every frame and the device's recording.
/// </summary>
public sealed partial class FrameTimes
{
    /// <summary>What the run shows before its play and after it, over everything.</summary>
    private CanvasLayer? _status;

    /// <summary>The words shown there: how to begin, that the report is ready, and that it is saved.</summary>
    private StatusScreen? _screen;

    /// <summary>The device's recording while the demos play.</summary>
    private DeviceRecording? _device;

    /// <summary>The folder of the run written whole, whose report is to be saved; and whether Android's screen is asking where.</summary>
    private string? _report;

    /// <summary>Whether Android's screen is asking where the report goes, when a press asks for nothing more.</summary>
    private bool _asking;

    partial void Begun()
    {
        _playing = false;
        Waits = true;
        _screen = new StatusScreen("Screen");
        _status = new CanvasLayer { Name = "DiagnosticStatus", Layer = 128 };
        _status.AddChild(_screen);
        AddChild(_status);
        _screen.Say(Words(DiagnosticWords.Intro));
    }

    /// <summary>
    /// The window takes presses while the run waits to begin and once its report is ready (<see cref="TakesPresses"/>):
    /// the run's own start shuts it to every press, which would leave nothing to begin the run with.
    /// </summary>
    public override void _EnterTree() => TakesPresses(true);

    /// <summary>Whether the window takes presses: never while the demos play, so that none reaches what is played.</summary>
    /// <param name="takes">True before the run and after it; false while it plays.</param>
    private void TakesPresses(bool takes) => GetWindow().GuiDisableInput = !takes;

    /// <summary>Any button starts the run before it, and saves its report after it.</summary>
    /// <param name="event">What the player did: a key, a pad's button, the screen or a pointer's button pressed counts, and nothing else.</param>
    public override void _Input(InputEvent @event)
    {
        bool pressed = @event is InputEventKey { Pressed: true, Echo: false } or InputEventJoypadButton { Pressed: true }
            or InputEventScreenTouch { Pressed: true } or InputEventMouseButton { Pressed: true };
        if (!pressed || _asking)
            return;
        if (Waits)
            Begin();
        else if (_report is { } folder)
            AskWhere(folder);
    }

    /// <summary>The run begins: the device is recorded, and the demos play.</summary>
    private void Begin()
    {
        _device = new DeviceRecording();
        AddChild(_device);
        TakesPresses(false);
        Waits = false;
        _playing = true;
        (_gcPaused, _gcs) = (GC.GetTotalPauseDuration(), GC.CollectionCount(0));
        _status!.Visible = false;
    }

    private partial void Finished(string folder)
    {
        StopRecording(folder);
        _report = folder;
        TakesPresses(true);
        _status!.Visible = true;
        _screen!.Say(Words(DiagnosticWords.Ready));
    }

    private partial void Left(string folder) => StopRecording(folder);

    /// <summary>The device's recording, ended and written beside the frame times.</summary>
    /// <param name="folder">The run's own folder.</param>
    private void StopRecording(string folder)
    {
        if (_device is null)
            return;
        _device.WriteInto(folder);
        _device.QueueFree();
        _device = null;
    }

    /// <summary>Android's own screen for where a file goes: it lets this app write that one file.</summary>
    /// <param name="folder">The run's own folder, whose name the report is offered under.</param>
    private void AskWhere(string folder)
    {
        _asking = true;
        string name = $"diagnostic-{Path.GetFileName(folder)}.zip";
        Error shown = DisplayServer.FileDialogShow("", OS.GetSystemDir(OS.SystemDir.Downloads, sharedStorage: true),
            name, false, DisplayServer.FileDialogMode.SaveFile, ["*.zip"], Callable.From<bool, string[], int>((chose, files, _) => Chosen(folder, chose, files)));
        if (shown != Error.Ok)
            Fail(new InvalidOperationException($"Android's screen for where the report goes could not be shown: {shown}."));
    }

    /// <summary>Writes the report where the player chose; leaving Android's screen without a place leaves it to be saved.</summary>
    /// <param name="folder">The run's own folder, whose three files the report holds.</param>
    /// <param name="chose">Whether the player chose a place, and did not leave the screen.</param>
    /// <param name="files">The place as Android names it, the first alone being used.</param>
    private void Chosen(string folder, bool chose, string[] files)
    {
        _asking = false;
        if (!chose || files.Length == 0)
            return;
        try
        {
            var zip = new MemoryStream();
            using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (string file in (string[])[SummaryFile, FramesFile, DeviceRecording.File])
                    archive.CreateEntryFromFile(Path.Combine(folder, file), file);
            }

            // Android's screen names the place by an address only the engine's own file access can write.
            using Godot.FileAccess saved = Godot.FileAccess.Open(files[0], Godot.FileAccess.ModeFlags.Write)
                ?? throw new IOException($"{files[0]} could not be opened: {Godot.FileAccess.GetOpenError()}");
            if (!saved.StoreBuffer(zip.ToArray()))
                throw new IOException($"{files[0]} could not be written: {saved.GetError()}");
            _report = null;
            _screen!.Say(Words(DiagnosticWords.Saved));
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }
}
