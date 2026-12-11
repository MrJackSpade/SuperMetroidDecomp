using System.Reflection;
using System.Runtime.InteropServices;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Tests;

/// <summary>A one-off for #3999: screenshots of rooms with the lighting and effects. Not committed.</summary>
public partial class FxShotsDefinition : SuperMetroid
{
    public Func<GameMode>? First { get; set; }

    public override GameMode CreateFirstMode() => (First ?? throw new InvalidOperationException("No first mode."))();
}

/// <summary>Input that taps actions on given updates, each for two updates.</summary>
public sealed class TapsInput(Dictionary<int, GameAction> taps) : IInputSource
{
    private int _calls;

    public IReadOnlySet<GameAction> TakeActionsDown()
    {
        _calls++;
        return taps.Where(tap => _calls >= tap.Key && _calls < tap.Key + 2).Select(tap => tap.Value).ToHashSet();
    }

    public IReadOnlyList<string> TakeButtonsPressed() => [];
}

/// <summary>
/// The player's devices, read as the game reads them (#4627, #4814), with mouse events given to the window on the updates
/// a row names ("_mouse<update>x<x>y<y>", where the display's pixel x, y is, and after it "p" for a press, "b" for the
/// right button, "u" and "d" for the wheel up and down), and fingers on a touch screen ("_touch<from>to<until>x<x>y<y>",
/// a finger down at x, y on the first update and up on the second), as the system gives them, in the window's own pixels.
/// </summary>
public sealed class MouseInput(DeviceInputSource devices, IReadOnlyList<(int Update, Vector2I At, string Does)> script,
    IReadOnlyList<(int From, int Until, Vector2I At)> fingers) : IInputSource
{
    private int _calls;

    public IReadOnlySet<GameAction> TakeActionsDown()
    {
        _calls++;
        Window window = devices.GetWindow();
        float scale = (float)window.Size.X / window.ContentScaleSize.X;
        Vector2 offset = (window.Size - (Vector2)window.ContentScaleSize * scale) / 2;
        for (int finger = 0; finger < fingers.Count; finger++)
        {
            (int from, int until, Vector2I at) = fingers[finger];
            Vector2 place = offset + ((Vector2)at + new Vector2(0.5f, 0.5f)) * scale;
            if (_calls == from || _calls == until)
                Input.ParseInputEvent(new InputEventScreenTouch { Index = finger, Position = place, Pressed = _calls == from });
        }

        foreach ((int update, Vector2I at, string does) in script.Where(step => step.Update == _calls))
        {
            Vector2 place = offset + ((Vector2)at + new Vector2(0.5f, 0.5f)) * scale;
            Input.ParseInputEvent(new InputEventMouseMotion { Position = place, GlobalPosition = place });
            MouseButton? button = does switch { "p" => MouseButton.Left, "b" => MouseButton.Right, "u" => MouseButton.WheelUp, "d" => MouseButton.WheelDown, _ => null };
            if (button is { } pressed)
            {
                Input.ParseInputEvent(new InputEventMouseButton { Position = place, GlobalPosition = place, ButtonIndex = pressed, Pressed = true });
                Input.ParseInputEvent(new InputEventMouseButton { Position = place, GlobalPosition = place, ButtonIndex = pressed, Pressed = false });
            }
        }

        return devices.TakeActionsDown();
    }

    public IReadOnlyList<string> TakeButtonsPressed() => devices.TakeButtonsPressed();

    public Engine.Input.Pointer TakePointer() => devices.TakePointer();

    public IReadOnlyList<Vector2I> TakeTouches() => devices.TakeTouches();

    /// <summary>The fingers a row's name gives.</summary>
    public static IReadOnlyList<(int From, int Until, Vector2I At)> FingersOf(string name) =>
        [.. System.Text.RegularExpressions.Regex.Matches(name, "_touch([0-9]+)to([0-9]+)x([0-9]+)y([0-9]+)")
            .Select(step => (int.Parse(step.Groups[1].Value), int.Parse(step.Groups[2].Value), new Vector2I(int.Parse(step.Groups[3].Value), int.Parse(step.Groups[4].Value))))];

    /// <summary>The mouse's script a row's name gives.</summary>
    public static IReadOnlyList<(int Update, Vector2I At, string Does)> ScriptOf(string name) =>
        [.. System.Text.RegularExpressions.Regex.Matches(name, "_mouse([0-9]+)x([0-9]+)y([0-9]+)([pbud]?)")
            .Select(step => (int.Parse(step.Groups[1].Value), new Vector2I(int.Parse(step.Groups[2].Value), int.Parse(step.Groups[3].Value)), step.Groups[4].Value))];
}

/// <summary>Input for a spin jump to the right: right held from the fifth update, jump held from the sixtieth, once she has landed and is running.</summary>
public sealed class SpinInput : IInputSource
{
    private int _calls;

    public IReadOnlySet<GameAction> TakeActionsDown()
    {
        var down = new HashSet<GameAction>();
        if (++_calls >= 5)
            down.Add(GameAction.Right);
        if (_calls >= 60)
            down.Add(GameAction.Jump);
        return down;
    }

    public IReadOnlyList<string> TakeButtonsPressed() => [];
}

/// <summary>Input holding every one of a set of actions from an update on.</summary>
public sealed class HoldsInput(int from, params GameAction[] held) : IInputSource
{
    private int _calls;

    public IReadOnlySet<GameAction> TakeActionsDown() => ++_calls >= from ? new HashSet<GameAction>(held) : [];

    public IReadOnlyList<string> TakeButtonsPressed() => [];
}

/// <summary>Input for a shot: nothing, or the weapon held down to charge.</summary>
public sealed class FxInput(bool charge, GameAction? hold = null, bool fires = false, int firesUntil = int.MaxValue) : IInputSource
{
    private int _calls;

    // Charging holds the weapon from the tenth update on; a capture about shots (fires) taps it every eight updates from
    // the tenth; any other fires nothing, so no shot's light is in it.
    // A held action is held from the fifth.
    public IReadOnlySet<GameAction> TakeActionsDown()
    {
        var down = new HashSet<GameAction>();
        if (++_calls >= 5 && hold is { } held)
            down.Add(held);
        if (_calls >= 10 && ((charge && _calls < firesUntil) || (fires && _calls % 8 < 2 && _calls < firesUntil)))
            down.Add(GameAction.Attack);
        return down;
    }

    public IReadOnlyList<string> TakeButtonsPressed() => [];
}

/// <summary>For a probe: records a fact on its first update, then hands over to the mode it is given.</summary>
public partial class FactThen(string fact, Func<GameMode> next) : GameMode
{
    public FactThen() : this("", () => throw new InvalidOperationException("No next mode.")) { }

    public override GameMode Step(GameInput input)
    {
        Session.Progress.Record(fact);
        if (fact == Game.Data.StoryEvents.CeresRidleyEscaped)
        {
            Session.Progress.Record(Game.Data.Bosses.Defeated(Game.Data.Bosses.CeresRidley));
            Session.Progress.Record(Game.Data.StoryEvents.CeresSelfDestructStarted);
            Session.Service<Game.Escape>().Begin(Game.Escape.CeresTime);
        }

        return next();
    }
}

/// <summary>For a probe: grants every piece of equipment on its first update, then hands over to the mode it is given.</summary>
/// <summary>Shows the map of the saved game in the session's slot.</summary>
public partial class SaveMapThen : GameMode
{
    public override GameMode Step(GameInput input) =>
        Game.Menus.SaveMapMode.Of(Session, new Dictionary<string, string>()) ?? throw new InvalidOperationException("The first slot holds no game the map marks.");
}

public partial class EquipThen(Func<GameMode> next) : GameMode
{
    public EquipThen() : this(() => throw new InvalidOperationException("No next mode.")) { }

    public override GameMode Step(GameInput input)
    {
        Game.Assists.TesterAssists.GrantEquipment(Session);
        return next();
    }
}

public partial class HyperThen(Func<GameMode> next) : GameMode
{
    public HyperThen() : this(() => throw new InvalidOperationException("No next mode.")) { }

    public override GameMode Step(GameInput input)
    {
        Game.Assists.TesterAssists.GrantEquipment(Session);
        Game.DrainedState.GiveHyperBeam(Session.Player);
        return next();
    }
}

public partial class FxShots : Node
{
    /// <summary>
    /// Hands the focus back to the window it was taken from as the shots' window opened, and sends the shots' window
    /// below every other, where it goes on drawing: a run of shots does not take over the desktop.
    /// </summary>
    private static void StepAside(Vector2I size)
    {
        if (!OperatingSystem.IsWindows())
            return;
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.NoFocus, true);
        // Without a border the window is as large as the shots, whatever the desktop's taskbar leaves free.
        DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
        DisplayServer.WindowSetSize(size);
        var own = (nint)DisplayServer.WindowGetNativeHandle(DisplayServer.HandleType.WindowHandle);
        nint before = own;
        do
            before = GetWindow(before, NextBelow);
        while (before != 0 && (!IsWindowVisible(before) || IsIconic(before) || GetWindowTextLength(before) == 0));
        if (!SetWindowPos(own, Bottom, 0, 0, 0, 0, KeepPlaceAndSize | KeepFocus))
            throw new InvalidOperationException($"The shots' window could not be sent below the others (error {Marshal.GetLastWin32Error()}).");
        if (before != 0)
            SetForegroundWindow(before);
    }

    private const uint NextBelow = 2;
    private const uint KeepPlaceAndSize = 0x0001 | 0x0002;
    private const uint KeepFocus = 0x0010;
    private static readonly nint Bottom = 1;

    [DllImport("user32.dll")]
    private static extern nint GetWindow(nint window, uint relation);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(nint window);

    [DllImport("user32.dll")]
    private static extern bool IsIconic(nint window);

    [DllImport("user32.dll")]
    private static extern int GetWindowTextLength(nint window);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(nint window, nint after, int x, int y, int width, int height, uint flags);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(nint window);

    /// <summary>The assets the checkout it runs in extracted, beside its scenes, so each checkout shows its own; or the folder "--assets=" names.</summary>
    private static readonly string Assets = ContentLibrary.ProjectFolder;
    // Where the shots go: "--out=<folder>" after "--" on the command line, or the looks folder.
    private static string Out = @"C:/Users/Service Account/Videos/ticket-shots/looks";

    private static readonly (string Name, string Scene, string Entry, int X, int Y, Facing Facing, bool Charge, int Frames)[] Rooms =
    [
        // #4627: the mouse, on a 1920 by 1080 window (480 by 270 of the game's pixels, the standard screen 112 across and 23
        // down in it). Each "_key" row moves by the buttons where its "_mouse" row moves by the pointer, to shoot the same.
        ("title_t4627_mouse40x232y155_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("titledown_t4627_key_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("difficulty_t4627_mouse40x182y91_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("fileselect_t4627_hardsave_mouse70x172y111_at90", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 91),
        ("gameover_t4627_mouse200x172y215_at240", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 241),
        ("options_t4627_mouse40x172y167_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("optionsmenuhome_t4627_mouse30x192y91_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("hud_t4627_equip_mouse20x20y10p_mouse150x302y109_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 201),
        ("hud_t4627_equip_mouse20x196y20p_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("hud_t4627_reserve_equip_mouse20x20y10p_mouse150x302y109_mouse170x172y106_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 201),
        // #4814: the controls over play on a touch screen. MODERN's stick stands at 52, 218 of the 480 by 270 display, its
        // inner zone to 13 from it, its middle to 28; SHOT at 380, 240 and JUMP at 446, 218. CLASSIC's d-pad at 42, 228.
        ("touch_t4814_modern_set-touch_controls=true+touch_scheme=MODERN_at30", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 31),
        ("touch_t4814_classic_set-touch_controls=true+touch_scheme=CLASSIC_at30", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 31),
        ("touch_t4814_innerleft_touch20to80x44y218_set-touch_controls=true+touch_scheme=MODERN_at15.40.70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("touch_t4814_innerupright_touch20to80x58y212_set-touch_controls=true+touch_scheme=MODERN_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("touch_t4814_innerup_touch20to80x52y209_set-touch_controls=true+touch_scheme=MODERN_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("touch_t4814_innerdown_touch20to80x52y227_set-touch_controls=true+touch_scheme=MODERN_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("touch_t4814_middleleft_touch20to80x32y218_set-touch_controls=true+touch_scheme=MODERN_at15.40.70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("touch_t4814_outerleft_touch20to80x14y218_set-touch_controls=true+touch_scheme=MODERN_at15.40.70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("touch_t4814_jump_touch20to40x446y218_set-touch_controls=true+touch_scheme=MODERN_at15.30.45", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 46),
        ("touch_t4814_classicleft_touch20to80x18y228_set-touch_controls=true+touch_scheme=CLASSIC_at40.70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("savequestion_t4627_mouse80x272y159_at70.85.120", "res://game/rooms/crateria/crateria_save.tscn", "-", 96, 148, Facing.Right, false, 121),
        ("savequestion_t4627_click_mouse80x272y159p_at70.85.150", "res://game/rooms/crateria/crateria_save.tscn", "-", 96, 148, Facing.Right, false, 151),
        ("optionsmenuhome_t4627_audio_mouse30x192y131p_at80", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 81),
        ("optionsmenuhome_t4627_audiowheel_mouse30x192y131p_mouse60x192y71u_at80", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 81),
        ("optionsmenuhome_t4627_audioback_mouse30x192y131p_mouse60x192y71b_at80", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 81),
        ("options_t4829m_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("options_t4829m_set-language=japanese_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("options_t4829m_optpage-special_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("options_t4829m_optpage-special_set-language=japanese_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("options_t4829m_optpage-buttons_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("options_t4829m_optpage-buttons_set-language=japanese_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("gameover_t4829m_at120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 121),
        ("fileselect_t4829m_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("fileselect_t4829m_hardsave_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("pauseequip_t4829p_powerbombs_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 201),
        ("pauseequip_t4829p_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 201),
        ("pausemap_t4829p_at120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 121),
        ("pauseopts_t4829p_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 201),
        ("savemap_t4829s_every60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 481),
        ("savemap_t4829s_confirmat200_at400", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 401),
        ("pausemap_t4829s_mapped_at120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 121),
        ("t4829s_escapetimer_at120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 121),
        ("msgbox_t4829n_msg-save_completed_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4829n_ask-save_confirmation_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4829n_msg-energy_recharge_completed_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4829n_msg-map_data_access_completed_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4829n_msg-missile_recharge_completed_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4829n_ask-gunship_save_confirmation_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("t4829w_startseq-Getaway_every60", "res://game/rooms/ceres/ceres_ridley.tscn", "-", 200, 160, Facing.Right, false, 1201),
        ("t4829w_startseq-Getaway_set-language=japanese_at300.600.900.1200", "res://game/rooms/ceres/ceres_ridley.tscn", "-", 200, 160, Facing.Right, false, 1201),
        ("t4829w_startseq-EscapeWarning_set-language=japanese_at300.600.900", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 901),
        ("ending_t4829c_every40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 2681),
        ("ending_t4829e_every300", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 12001),
        ("ending_t4829e_set-language=japanese_at9000.9250.9500.9750.10000.10250.10500.10750.11000.11250.11500.11750.12000.12250.12500.12750.13000.13250.13500.13750.14000", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 14001),
        ("titleopening_t4829t_every30", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 1801),
        ("ceresdestruction_t4829t_every100", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 1201),
        ("ceresdestruction_t4829t_set-language=japanese_at700.800.900", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 901),
        ("intro_t4829t_every120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 3601),
        ("intro_t4829a_every120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 3601),
        ("ending_t4829a_every300", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 12001),
        ("msgbox_t4829a_msg-morph_ball_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("options_t4829a_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("intro_t4829b_every120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 3601),
        ("ceresdestruction_t4829b_every100", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 1201),
        ("ending_t4829b_every300", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 12001),
        ("msgbox_t4829b_msg-morph_ball_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("options_t4829b_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("optionsmenuhome_page2_t4825_set-tas_sync=true+auto_run=true+control_style=MODERN_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page2_t4825_set-tas_sync=false+auto_run=true+control_style=MODERN_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page3_t4825_set-tas_sync=true+fast_doors=true_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page8_t4825_set-tas_sync=true+redux_physics=true_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_t4819_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page2_t4819_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page3_row11_t4819_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page8_t4819_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page8_row2_t4819_set-redux_physics=true+redux_weight=true_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("pauseopts_page0_row32_t4819_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseopts_page3_t4819_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("optionsmenuhome_page5_t4787_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("pauseopts_t4787_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("msgbox_t4787_msg-morph_ball_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4787_msg-morph_ball_set-item_descriptions=false_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4787_msg-missile_tank_set-item_descriptions=false_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4787_msg-grapple_beam_set-item_descriptions=false_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4787_msg-xray_scope_set-item_descriptions=false_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4787_msg-speed_booster_set-item_descriptions=false_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4787_msg-bombs_set-item_descriptions=false_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("faceblock_t4786_eye_nolights_at60.90.120", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1067, 660, Facing.Left, false, 121),
        ("faceblock_t4786_eye_at60.90.120", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1067, 660, Facing.Left, false, 121),
        ("kraidalign_entry_at2.60.300.600.900", "res://game/rooms/brinstar/kraid.tscn", "ToKraidEyeDoor", -1, -1, Facing.Right, false, 901),
        ("kraidalign_late_at1200.1600.2000.2400", "res://game/rooms/brinstar/kraid.tscn", "ToKraidEyeDoor", -1, -1, Facing.Right, false, 2401),
        ("optionsmenuhome_page1_row3_tvisor_set-visor_light=0_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_row3_tvisor_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_row3_tvisor_set-visor_light=100_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("pauseopts_tvisor_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseopts_tvisor_set-lights=false_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseopts_t4772_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("optionsmenuhome_page5_t4772_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("t4759_samus_at60", "res://game/rooms/brinstar/kraid_eye_door.tscn", "-", 444, 360, Facing.Right, false, 61),
        ("optionsmenuhome_page1_t4757_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page9_t4757_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page7_t4753_tapconfirm_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page7_t4753_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("pauseopts_page2_t4753_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("optionsmenuhome_page2_row4_t4745", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 21),
        ("pausemap_t4746_at120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 120),
        ("pauseequip_t4746_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseopts_t4746_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseoptsdown_t4745_at150.158.162.166.170.176", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("t4739_aqueduct_speedbreak10_at8.40", "res://game/rooms/maridia/aqueduct.tscn", "-", 1100, 190, Facing.Right, false, 140),
        ("walk_left_t4740_waterway_noenemies_at150.160.170.180.190", "res://game/rooms/brinstar/waterway_energy_tank.tscn", "ToBigPink", -1, -1, Facing.Left, false, 191),
        ("t4741_pants_left", "res://game/rooms/maridia/pants.tscn", "-", 200, 900, Facing.Right, false, 60),
        ("t4741_pants_rightleg", "res://game/rooms/maridia/pants.tscn", "-", 400, 300, Facing.Right, false, 60),
        ("t4741_pants_ledge_at90", "res://game/rooms/maridia/pants.tscn", "-", 380, 560, Facing.Left, false, 91),
        ("t4709_phantoon_swoop_every20", "res://game/rooms/wrecked_ship/phantoon.tscn", "ToBasement", -1, -1, Facing.Right, false, 1801),
        ("t4705_rinka_freezeat150_killat170_at165.180.200", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 201),
        ("t4710_rinka_freezeat150_at60.120.160.200", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 201),
        ("t4710_rinka_freezeat150_no3d_at60.120.160.200", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 201),
        ("pauseoptsturn_t4699_from96", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 300),
        ("pauseoptsdown_t4698_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseopts_t4692_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseoptsup_t4692_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseopts_t4692_set-lights=false_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseoptsmap_t4692_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseopts_t4692_window1024x896_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseoptsup_t4692_window1024x896_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("blast_missile_t4642g_ceres_powerbombs_shootonce_dark100_no3d_at24.28.32.36.40.44.48.52.56.60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 61),
        ("blast_missile_t4642g_ceres_powerbombs_shootonce_dark100_nolights_at24.28.32.36.40.44.48.52.56.60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 61),
        ("bomb_power_t4639_flyway_powerbombs_no3d_at170.176.184.196", "res://game/rooms/crateria/flyway.tscn", "ToParlor", -1, -1, Facing.Right, false, 230),
        ("t4648_ceres_ridley_spitleft_fireballlog_at24.30.36.44", "res://game/rooms/ceres/ceres_ridley.tscn", "-", 200, 160, Facing.Right, false, 60),
        ("t4658_mother_brain_mbfake_at100.200.300.400.500.600.700.800.900.1000.1100.1200.1300.1400", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 1401),
        ("t4658_mother_brain_mbfake_nolights_at100.200.300.400.500.600.700.800.900.1000.1100.1200.1300.1400", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 1401),
        ("x3d_draygon_equip_xray_at100", "res://game/rooms/maridia/draygon.tscn", "-", 300, 400, Facing.Left, false, 101),
        ("x3d_draygon_equip_xray_no3d_at100", "res://game/rooms/maridia/draygon.tscn", "-", 300, 400, Facing.Left, false, 101),
        ("x3d_phantoon_equip_xray_at100", "res://game/rooms/wrecked_ship/phantoon.tscn", "-", -1, -1, Facing.Left, false, 101),
        ("x3d_phantoon_equip_xray_no3d_at100", "res://game/rooms/wrecked_ship/phantoon.tscn", "-", -1, -1, Facing.Left, false, 101),
        ("x3d_glasstunnel_equip_xray_at100", "res://game/rooms/maridia/glass_tunnel.tscn", "-", -1, -1, Facing.Left, false, 101),
        ("x3d_glasstunnel_equip_xray_no3d_at100", "res://game/rooms/maridia/glass_tunnel.tscn", "-", -1, -1, Facing.Left, false, 101),
        ("x3d_crateriapb_equip_xray_at100", "res://game/rooms/crateria/crateria_power_bombs.tscn", "-", -1, -1, Facing.Left, false, 101),
        ("x3d_crateriapb_equip_xray_no3d_at100", "res://game/rooms/crateria/crateria_power_bombs.tscn", "-", -1, -1, Facing.Left, false, 101),
        ("x3d_phantoon_plain_at100", "res://game/rooms/wrecked_ship/phantoon.tscn", "-", -1, -1, Facing.Left, false, 101),
        ("x3d_crateriapb_plain_at100", "res://game/rooms/crateria/crateria_power_bombs.tscn", "-", -1, -1, Facing.Left, false, 101),
        ("t4688_ceres_elevator_equip_xray_at100", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 101),
        ("t4688_ceres_elevator_plain_at100", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 101),
        ("t4690_landing_rain_at60", "res://game/rooms/crateria/landing_site.tscn", "-", 900, 1000, Facing.Left, false, 61),
        ("t4682_phantoon_flames_at200.300.400.500.600.700.800", "res://game/rooms/wrecked_ship/phantoon.tscn", "ToBasement", -1, -1, Facing.Right, false, 801),
        ("x3d_parlor_equip_xray_at100", "res://game/rooms/crateria/parlor.tscn", "-", 300, 650, Facing.Left, false, 101),
        ("x3d_parlor_equip_xray_no3d_at100", "res://game/rooms/crateria/parlor.tscn", "-", 300, 650, Facing.Left, false, 101),
        ("x3d_xrayroom_equip_xray_at100", "res://game/rooms/brinstar/xray_scope.tscn", "-", 440, 140, Facing.Left, false, 101),
        ("x3d_xrayroom_equip_xray_no3d_at100", "res://game/rooms/brinstar/xray_scope.tscn", "-", 440, 140, Facing.Left, false, 101),
        ("x3d_wsetank_equip_xray_at100", "res://game/rooms/wrecked_ship/wrecked_ship_energy_tank.tscn", "-", -1, -1, Facing.Right, false, 101),
        ("x3d_wsetank_equip_xray_no3d_at100", "res://game/rooms/wrecked_ship/wrecked_ship_energy_tank.tscn", "-", -1, -1, Facing.Right, false, 101),
        ("t4652_wsetank_equip_xray_nolights_at100","res://game/rooms/wrecked_ship/wrecked_ship_energy_tank.tscn", "-", -1, -1, Facing.Right, false, 101),
        ("t4652_parlor_equip_xray_at100", "res://game/rooms/crateria/parlor.tscn", "-", 300, 650, Facing.Left, false, 101),
        ("t4652_parlor_equip_xray_nolights_at100", "res://game/rooms/crateria/parlor.tscn", "-", 300, 650, Facing.Left, false, 101),
        ("t4652_xrayroom_equip_xray_nolights_at100", "res://game/rooms/brinstar/xray_scope.tscn", "-", 440, 140, Facing.Left, false, 101),
        ("t4651_colosseum_nolights_at30", "res://game/rooms/maridia/colosseum.tscn", "-", 400, 300, Facing.Right, false, 31),
        ("t4651_colosseum_nolights_mid_at30", "res://game/rooms/maridia/colosseum.tscn", "-", 900, 300, Facing.Right, false, 31),
        ("t4662_flyway_givehyper_no3d_holdfire40from10_at30.32.34.36.38.40", "res://game/rooms/crateria/flyway.tscn", "ToParlor", -1, -1, Facing.Right, false, 41),
        ("t4711v_mblate_from2080", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 2701),
        ("t4711_mblate_every30", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 2401),
        ("t4660_mblate_hold100_equip_tapfire_shootfrom1300to2100_nolights_at1600.1800.2000", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 2101),
        ("t4660_mblate_hold130_equip_tapfire_shootfrom1300to2100_nolights_at1600.1800.2000", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 2101),
        ("t4660_mblate_shootfrom1500to4000_nolights_at1800.1900.2000.2900.3000.3100.3300", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 4001),
        ("t4660_mblate_nolights_at1500.2000.2500.3000.3500.4000.4500.5000.5500.6000", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 6001),
        ("t4667_mblate_nolights_at6500.7000.7500.8000.8500.9000.9500.10000.10500.11000.11500.12000", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 12001),
        ("t4657_mbglass_hold90_equip_nolights_tapfire_at60.90.120.150.180.210.240.270.300.330.360", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 361),
        ("t4656_mbglass_hold110_equip_nolights_tapfire_at36.40.44.48", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 121),
        ("t4656_mbglass_hold74_equip_nolights_tapfire_at36.40.44.48", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 121),
        ("t4656_mbglass_hold90_equip_nolights_tapfire_at36.40.44.48", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 121),
        ("t4655_kraideye_equip_nolights_tapfire_at60.120.180.240.300.360.420.480", "res://game/rooms/brinstar/kraid_eye_door.tscn", "-", 444, 360, Facing.Right, false, 481),
        ("t4655_tourian_kraideye_equip_nolights_tapfire_at60.120.180.240.300.360.420.480", "res://game/rooms/tourian/tourian_eye_door.tscn", "-", 950, 104, Facing.Right, false, 481),
        ("t4655_tourian_eyedead_kraideye_equip_nolights_tapfire_at60.120", "res://game/rooms/tourian/tourian_eye_door.tscn", "-", 950, 104, Facing.Right, false, 121),
        ("t4655_tourian_eyedead_kraideye_nolights_at10.60", "res://game/rooms/tourian/tourian_eye_door.tscn", "-", 950, 104, Facing.Right, false, 61),
        ("t4655_tourian_eyedead_kraideye_nolights_fromrinka_at10.60", "res://game/rooms/tourian/tourian_eye_door.tscn", "ToRinkaShaft", -1, -1, Facing.Left, false, 61),
        ("t4662_flyway_givehyper_nolights_holdfire40from10_at30.32.34.36.38.40", "res://game/rooms/crateria/flyway.tscn", "ToParlor", -1, -1, Facing.Right, false, 41),
        ("t4662_flyway_givehyper_holdfire40from10_at30.32.34.36.38.40", "res://game/rooms/crateria/flyway.tscn", "ToParlor", -1, -1, Facing.Right, false, 41),
        ("blast_missile_t4650_lowerright_powerbombs_cannonlog_at18.22.26.30.34.38.42.50", "res://game/rooms/maridia/draygon.tscn", "-", 420, 348, Facing.Right, false, 70),
        ("blast_missile_t4650_upperright_powerbombs_cannonlog_at18.22.26.30.34.38.42.50", "res://game/rooms/maridia/draygon.tscn", "-", 420, 254, Facing.Right, false, 70),
        ("t4651_colosseum_ToHalfieClimb_at30", "res://game/rooms/maridia/colosseum.tscn", "ToHalfieClimb", -1, -1, Facing.Left, false, 31),
        ("t4651_colosseum_ToDraygonSave_at30", "res://game/rooms/maridia/colosseum.tscn", "ToDraygonSave", -1, -1, Facing.Right, false, 31),
        ("t4651_halfie_ToColosseum_at30", "res://game/rooms/maridia/halfie_climb.tscn", "ToColosseum", -1, -1, Facing.Left, false, 31),
        ("t4651_eastcactus_ToHalfieClimb_at30", "res://game/rooms/maridia/east_cactus_alley.tscn", "ToHalfieClimb", -1, -1, Facing.Right, false, 31),
        ("t4638_morphball_owner_view_at60", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1186, 700, Facing.Left, false, 61),
        ("t4638_morphball_owner_view_no3d_at60", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1186, 700, Facing.Left, false, 61),
        ("blastclimb_right_at12.16.20.24.28.32.36.40", "res://game/rooms/crateria/climb.tscn", "-", 380, 200, Facing.Right, false, 41),
        ("blastclimb_right_no3d_at12.16.20.24.28.32.36.40", "res://game/rooms/crateria/climb.tscn", "-", 380, 200, Facing.Right, false, 41),
        ("blast_t4635_beam_west_aqueduct_powerbombs_at14.16.18.20", "res://game/rooms/maridia/west_aqueduct_quicksand.tscn", "-", 112, 200, Facing.Right, false, 22),
        ("blast_t4635_beam_west_aqueduct_powerbombs_no3d_at14.16.18.20", "res://game/rooms/maridia/west_aqueduct_quicksand.tscn", "-", 112, 200, Facing.Right, false, 22),
        ("blast_super_t4637_construction_zone_powerbombs_shootonce_no3d_at30.40.50.60", "res://game/rooms/brinstar/construction_zone.tscn", "ToBlueBrinstarEnergyTank", -1, -1, Facing.Left, false, 90),
        ("t4633_rinka_no3d_at60.100.140", "res://game/rooms/tourian/metroids1.tscn", "-", 450, 200, Facing.Right, false, 141),
        ("t4633_rinka_at60.100.140", "res://game/rooms/tourian/metroids1.tscn", "-", 450, 200, Facing.Right, false, 141),
        ("t4634_morphball_drops_no3d_at30", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1186, 700, Facing.Left, false, 31),
        ("grapple_t4636_morphball_no3d_holdfire30from8_at12.16.20.26", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1186, 700, Facing.Left, false, 27),
        ("t4628_ghz_gate_opengate_at15.24.40.60.90.110", "res://game/rooms/brinstar/green_hill_zone.tscn", "-", 1530, 860, Facing.Right, false, 111),
        ("t4628_icegate_at30", "res://game/rooms/norfair/ice_beam_gate.tscn", "-", 980, 640, Facing.Right, false, 31),
        ("t4629_wsshaft_at30", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "-", 1150, 1400, Facing.Right, false, 31),
        ("t4629_wsshaft_no3d_at30", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "-", 1150, 1400, Facing.Right, false, 31),
        ("t4630_snake_lava_at60", "res://game/rooms/norfair/ice_beam_snake.tscn", "-", 380, 640, Facing.Right, false, 61),
        ("t4630_snake_lava_no3d_at60", "res://game/rooms/norfair/ice_beam_snake.tscn", "-", 380, 640, Facing.Right, false, 61),
        ("t4640_acid_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4640_acid_no3d_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4631_wh_bottom_at60", "res://game/rooms/maridia/watering_hole.tscn", "-", 150, 590, Facing.Right, false, 61),
        ("t4631_wh_bottom_no3d_at60", "res://game/rooms/maridia/watering_hole.tscn", "-", 150, 590, Facing.Right, false, 61),
        ("walk_left_t4641_drips_at100.120", "res://game/rooms/brinstar/warehouse_entrance.tscn", "ToWarehouseZeela", -1, -1, Facing.Left, false, 121),
        ("walk_left_t4641_drips_no3d_at100.120", "res://game/rooms/brinstar/warehouse_entrance.tscn", "ToWarehouseZeela", -1, -1, Facing.Left, false, 121),
        ("optionsmenuhome_t4646_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenu_t4646_acid_statue_at20", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 21),
        ("difficulty_t4649_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("difficulty_t4649_tapdown_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4608_magdollite_at120", "res://game/rooms/norfair/magdollite_tunnel.tscn", "ToKronicBoost", -1, -1, Facing.Left, false, 120),
        ("optionsmenuhome_page1_t4453_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_row3_t4452_at6.16.26.56.66.76", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 77),
        ("optionsmenuhome_page1_row3_t4452_set-effects_3d=false_at6.16.26.56.66.76", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 77),
        ("optionsmenuhome_page1_row5_t4469_tapright_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_t4469_window43_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("pausemap_t4463_at120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 120),
        ("pauseequip_t4463_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseoptsquit_t4670_at190.220.240.260.300.400", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 401),
        ("pauseopts_t4464_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("pauseselect_t4572_at130", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 131),
        ("pauseoptsstart_t4571_at215.224.232.240.250.262.280.320", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 321),
        ("optionsmenuhome_page3_t4460_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page5_t4460_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("fileselectpick_t4460_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 201),
        ("title_t4461_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("botwoonhit_t4599_dark100_at799.800.801.802.803.804.805.806", "res://game/rooms/maridia/botwoon.tscn", "ToBotwoonHallway", -1, -1, Facing.Right, false, 807),
        ("t4600_precious_ToDraygon_at60", "res://game/rooms/maridia/the_precious.tscn", "ToDraygon", -1, -1, Facing.Right, false, 61),
        ("t4601_draygon_brood_dark100_at300.400.500.600.700.800.900", "res://game/rooms/maridia/draygon.tscn", "ToSpaceJump", -1, -1, Facing.Right, false, 901),
        ("t4611_maze_ToThreeMusketeers_at2.10.30.60", "res://game/rooms/norfair/lower_norfair_spring_ball_maze.tscn", "ToThreeMusketeers", -1, -1, Facing.Right, false, 61),
        ("t4611_maze_low_at30", "res://game/rooms/norfair/lower_norfair_spring_ball_maze.tscn", "-", 200, 300, Facing.Right, false, 31),
        ("t4611_maze_mid_at30", "res://game/rooms/norfair/lower_norfair_spring_ball_maze.tscn", "-", 200, 220, Facing.Right, false, 31),
        ("t4610_wasteland_pocket_at30", "res://game/rooms/norfair/wasteland.tscn", "-", 60, 150, Facing.Left, false, 31),
        ("t4607_springball_dark100_shellopen_at60", "res://game/rooms/maridia/springball.tscn", "-", 340, 360, Facing.Right, false, 61),
        ("t4607_springball_shellopen_at60", "res://game/rooms/maridia/springball.tscn", "-", 340, 360, Facing.Right, false, 61),
        ("t4612_musketeers_y600_at30", "res://game/rooms/norfair/three_musketeers.tscn", "-", 330, 600, Facing.Right, false, 31),
        ("t4612_musketeers_y420_at30", "res://game/rooms/norfair/three_musketeers.tscn", "-", 330, 420, Facing.Right, false, 31),
        ("t4612_musketeers_y250_at30", "res://game/rooms/norfair/three_musketeers.tscn", "-", 330, 250, Facing.Right, false, 31),
        ("t4612_musketeers_y100_at30", "res://game/rooms/norfair/three_musketeers.tscn", "-", 330, 100, Facing.Right, false, 31),
        ("bomb_power_t4609_flyway_powerbombs_at166.168.170.172.174.176.178.180.184.188.192.196.200", "res://game/rooms/crateria/flyway.tscn", "ToParlor", -1, -1, Facing.Right, false, 230),
        ("t4604_cactus_shootwalk_from2", "res://game/rooms/maridia/west_cactus_alley.tscn", "ToEastCactusAlley", -1, -1, Facing.Right, false, 260),
        ("t4606_shaktool_ToEastPants_at60", "res://game/rooms/maridia/shaktool.tscn", "ToEastPants", -1, -1, Facing.Right, false, 61),
        ("t4605_pants_y100_at30", "res://game/rooms/maridia/pants.tscn", "-", 300, 100, Facing.Right, false, 31),
        ("t4605_pants_y100_off-EastPantsCover_at30", "res://game/rooms/maridia/pants.tscn", "-", 300, 100, Facing.Right, false, 31),
        ("t4605_pants_y360_at30", "res://game/rooms/maridia/pants.tscn", "-", 300, 360, Facing.Right, false, 31),
        ("t4605_pants_y360_off-EastPantsCover_at30", "res://game/rooms/maridia/pants.tscn", "-", 300, 360, Facing.Right, false, 31),
        ("t4605_pants_y620_at30", "res://game/rooms/maridia/pants.tscn", "-", 300, 620, Facing.Right, false, 31),
        ("t4605_pants_y620_off-EastPantsCover_at30", "res://game/rooms/maridia/pants.tscn", "-", 300, 620, Facing.Right, false, 31),
        ("t4605_pants_y880_at30", "res://game/rooms/maridia/pants.tscn", "-", 300, 880, Facing.Right, false, 31),
        ("t4605_pants_topright_where_at30", "res://game/rooms/maridia/pants.tscn", "-", 470, 650, Facing.Right, false, 31),
        ("t4605_pants_bottomleft_x200_at30", "res://game/rooms/maridia/pants.tscn", "-", 200, 880, Facing.Right, false, 31),
        ("t4605_pants_bottomleft_x60_at30", "res://game/rooms/maridia/pants.tscn", "-", 60, 880, Facing.Right, false, 31),
        ("t4605_pants_y880_off-EastPantsCover_at30", "res://game/rooms/maridia/pants.tscn", "-", 300, 880, Facing.Right, false, 31),
        ("titleupdate_t4586_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 201),
        ("titleupdatedown_t4586_at200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 201),
        ("titledown_t4461_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("fileselect_t4461_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("optionsmenuhome_t4449_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_t4449_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page2_t4449_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page2_row2_t4449_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page3_row10_t4449_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenu_page5_t4449_acid_statue_at20", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 21),
        ("optionsmenuhome_page6_row14_t4449_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("difficulty_t4458_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("t4462_landing_at100.200.300.400.500.600.700.800.900", "res://game/rooms/crateria/landing_site.tscn", "AtZebesArrival", -1, -1, Facing.Right, false, 901),
        ("load_t4462_ship_at20.60.120.200", "res://game/rooms/crateria/landing_site.tscn", "AtGunship", -1, -1, Facing.Right, false, 201),
        ("spin_t4501_spinlog_fishtank_at70.73.76.79.82.85.88", "res://game/rooms/maridia/fish_tank.tscn", "ToMainStreet", -1, -1, Facing.Right, false, 92),
        ("fileselect_t4518_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("optionsmenuhome_t4518_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("options_t4518_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("title_t4518_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("intro_t4518_at100.200.300.400.500.600.700.800.900.1000.1100.1200.1300.1400.1500.1600.1700.1800.1900.2000.2100.2200.2300.2400.2500.2600.2700.2800.2900.3000", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 3001),
        ("ceresdestruction_t4551_at696.698.700.702.704.706.708.710.712.714.716.718.720.722.724.726.728.730.732.734.736.738.740.742.744.746.748.750.752.754.756.758.760", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 761),
        ("ceresdestruction_t4518_at50.100.150.200.250.300.350.400.450.500.550.600.650.700.750.800.850.900.950.1000.1050.1100.1150.1200.1250.1300.1350.1400.1450.1500", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 1501),
        ("ending_t4518_at100.200.300.400.500.600.700.800.900.1000.1100.1200.1300.1400.1500.1600.1700.1800.1900.2000.2100.2200.2300.2400", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 2401),
        ("t4507_path_shootwalk_at40.70.100.130.160.190.220.250.280.310.340.370.400", "res://game/rooms/crateria/bowling_alley_path.tscn", "-", 440, 140, Facing.Right, false, 401),
        ("t4507_westocean_catwalk_at10.60", "res://game/rooms/crateria/west_ocean.tscn", "-", 1000, 660, Facing.Right, false, 61),
        ("t4529_halfie_fromcolosseum_at5.30.90", "res://game/rooms/maridia/halfie_climb.tscn", "ToColosseum", -1, -1, Facing.Left, false, 91),
        ("t4512_mainshaft_entershaft_at5.40", "res://game/rooms/brinstar/green_brinstar_main_shaft.tscn", "ToItsRightSide", -1, -1, Facing.Left, false, 41),
        ("t4512_mainshaft_enterpocket_at5.40", "res://game/rooms/brinstar/green_brinstar_main_shaft.tscn", "ToItsLeftSide", -1, -1, Facing.Right, false, 41),
        ("t4540_onescreen_43_at60", "res://game/rooms/brinstar/etecoon_save.tscn", "ToEtecoonEnergyTank", -1, -1, Facing.Right, false, 60),
        ("t4549_ceres_stand_left_dark100_at60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 61),
        ("t4549_ceres_stand_right_dark100_at60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Right, false, 61),
        ("t4548_arr0_dark100_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4548_arr1_dark100_off-ArrivalPadGlow_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4548_arr2_dark100_off-ArrivalPlatformGlow_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4548_arr3_dark100_off-ArrivalPadGlow-ArrivalPlatformGlow-PlatformGlow_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4548_brr0_dark100_off-BodyGlow_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4548_brr1_dark100_off-Haze-Haze2_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4548_brr2_dark100_off-VisorLight_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4548_crr0_nolights_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4548_crr1_dark100_off-Steam-Steam2-Steam3-Steam4-Steam5-Steam6-Steam7-Steam8-Steam9-Steam10-Steam11_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4548_crr2_dark100_off-Glow-ElevatorDoor-CeresDoor-ElevatorRoomWall_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4548_drr_dark100_lightlist_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4547_lamp_dark100_at200.208.216.224.232.240.248.256", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 257),
        ("t4547_lamp_dark100_off-Lamp-LampGlow_at200", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 201),
        ("t4549_vis_l_dark100_at60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 61),
        ("t4549_vis_l_dark100_off-VisorLight_at60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 61),
        ("t4549_vis_r_dark100_at60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Right, false, 61),
        ("t4549_vis_r_dark100_off-VisorLight_at60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Right, false, 61),
        ("t4558_glass_tunnel_dark100_at60", "res://game/rooms/maridia/glass_tunnel.tscn", "-", 100, 400, Facing.Right, false, 61),
        ("t4558_morphball_left_dark100_at60", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1067, 660, Facing.Left, false, 61),
        ("t4558_morphball_owner_view_dark100_at60", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1186, 700, Facing.Left, false, 61),
        ("t4558_morphball_owner_view_dark100_off-VisorLight_at60", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1186, 700, Facing.Left, false, 61),
        ("t4558_morphball_owner_view_dark100_off-Beam_at60", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1186, 700, Facing.Left, false, 61),
        ("t4558_morphball_owner_view_dark100_off-BeamInAir_at60", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1186, 700, Facing.Left, false, 61),
        ("t4558_morphball_right_dark100_at60", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1164, 660, Facing.Right, false, 61),
        ("t4565_morphball_owner_view_dark50_at60", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1186, 700, Facing.Left, false, 61),
        ("t4565_morphball_owner_view_dark100_at60", "res://game/rooms/brinstar/morph_ball.tscn", "-", 1186, 700, Facing.Left, false, 61),
        ("t4564_zeb_wide_at40.60.80.100.120.140", "res://game/rooms/brinstar/early_supers.tscn", "-", 190, 420, Facing.Left, false, 141),
        ("t4564_zeb_wide_set-tas_sync=true_at40.60.80.100.120.140", "res://game/rooms/brinstar/early_supers.tscn", "-", 190, 420, Facing.Left, false, 141),
        ("t4567_rinka_wide_at60.100.140.180.220.260.300", "res://game/rooms/tourian/metroids1.tscn", "-", 450, 200, Facing.Right, false, 301),
        ("t4567_rinka_wide_set-tas_sync=true_at60.100.140.180.220.260.300", "res://game/rooms/tourian/metroids1.tscn", "-", 450, 200, Facing.Right, false, 301),
        ("t4568_rio_upper_wide_at20.40.60.80.100.140", "res://game/rooms/brinstar/big_pink.tscn", "-", 600, 1200, Facing.Right, false, 141),
        ("t4568_rio_upper_wide_set-tas_sync=true_at20.40.60.80.100.140", "res://game/rooms/brinstar/big_pink.tscn", "-", 600, 1200, Facing.Right, false, 141),
        ("t4568_rio_lower_wide_at20.40.60.80.100.140", "res://game/rooms/brinstar/big_pink.tscn", "-", 960, 1400, Facing.Left, false, 141),
        ("t4568_rio_lower_wide_set-tas_sync=true_at20.40.60.80.100.140", "res://game/rooms/brinstar/big_pink.tscn", "-", 960, 1400, Facing.Left, false, 141),
        ("t4549_ceres_elevator_dark100_at60.200.400", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 401),
        ("t4548_ceres_arrival_dark100_at2.10.30.58.70.90.110", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 111),
        ("t4548_ceres_arrival_at2.30.58.90.130", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 131),
        ("t4512cut_shaft_at60", "res://game/rooms/brinstar/green_brinstar_main_shaft.tscn", "ToItsRightSide", -1, -1, Facing.Right, false, 60),
        ("t4512cut_waydown_at60", "res://game/rooms/brinstar/green_brinstar_main_shaft.tscn", "ToItsLeftSide", -1, -1, Facing.Left, false, 60),
        ("t4512cut_etecoons_at60", "res://game/rooms/brinstar/green_brinstar_main_shaft.tscn", "ToEtecoonEnergyTank", -1, -1, Facing.Left, false, 60),
        ("pausemap_t4524_allexplored_at120", "res://game/rooms/norfair/cathedral.tscn", "-", -1, -1, Facing.Right, false, 120),
        ("pausemap_t4541_allexplored_at120", "res://game/rooms/maridia/fish_tank.tscn", "ToMainStreet", -1, -1, Facing.Right, false, 120),
        ("hud_t4541_allexplored_at20", "res://game/rooms/maridia/main_street.tscn", "ToCrabTunnel", -1, -1, Facing.Right, false, 20),
        ("pausemap_t4525_allexplored_at120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 120),
        ("hud_t4524_allexplored_at20", "res://game/rooms/norfair/cathedral.tscn", "-", -1, -1, Facing.Right, false, 20),
        ("msgbox_cap-missiles_msg-missile_tank_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_cap-power_bombs_msg-power_bomb_tank_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("t4570_business_pad_dark100_at10.14.18.22.26.30.60", "res://game/rooms/norfair/business_center.tscn", "-", 160, 690, Facing.Left, false, 61),
        ("msgbox_cap-energy_msg-energy_tank_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4588_msg-reserve_tank_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_t4588_cap-reserve_energy_msg-reserve_tank_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("t4568_mb_turrets_wide_at60.120.180.240", "res://game/rooms/tourian/mother_brain.tscn", "-", 380, 180, Facing.Right, false, 241),
        ("t4568_mb_turrets_wide_set-tas_sync=true_at60.120.180.240", "res://game/rooms/tourian/mother_brain.tscn", "-", 380, 180, Facing.Right, false, 241),
        ("t4527_ridley_hidden_dark100_at20.120.250", "res://game/rooms/norfair/ridley.tscn", "-", -1, -1, Facing.Right, false, 251),
        ("t4550_ridley_lit_dark100_at60.120", "res://game/rooms/norfair/ridley.tscn", "-", 190, 404, Facing.Left, false, 121),
        ("t4550_ridley_lit_dark100_off-VisorLight_at60.120", "res://game/rooms/norfair/ridley.tscn", "-", 190, 404, Facing.Left, false, 121),
        ("t4550_ceres_ridley_lit_dark100_at20.60.120", "res://game/rooms/ceres/ceres_ridley.tscn", "-", 64, 160, Facing.Right, false, 121),
        ("t4550_ceres_ridley_lit_dark100_off-VisorLight_at20.60.120", "res://game/rooms/ceres/ceres_ridley.tscn", "-", 64, 160, Facing.Right, false, 121),
        ("t4554_pit_left_at30", "res://game/rooms/crateria/pit.tscn", "ToClimb", -1, -1, Facing.Right, false, 31),
        ("t4554_pit_right_at30", "res://game/rooms/crateria/pit.tscn", "ToElevatorToBlueBrinstar", -1, -1, Facing.Left, false, 31),
        ("t4554_pit_low1_at30", "res://game/rooms/crateria/pit.tscn", "-", 128, 380, Facing.Right, false, 31),
        ("t4554_pit_low2_at30", "res://game/rooms/crateria/pit.tscn", "-", 384, 380, Facing.Right, false, 31),
        ("t4554_pit_low3_at30", "res://game/rooms/crateria/pit.tscn", "-", 640, 380, Facing.Right, false, 31),
        ("t4554_pitfloor200_at60", "res://game/rooms/crateria/pit.tscn", "-", 200, 180, Facing.Left, false, 61),
        ("t4554_pitfloor200_off-HiddenChamber_at60", "res://game/rooms/crateria/pit.tscn", "-", 200, 180, Facing.Left, false, 61),
        ("t4554_pitfloor280_at60", "res://game/rooms/crateria/pit.tscn", "-", 280, 180, Facing.Left, false, 61),
        ("t4554_pitfloor280_off-HiddenChamber_at60", "res://game/rooms/crateria/pit.tscn", "-", 280, 180, Facing.Left, false, 61),
        ("t4554_pitfloor360_at60", "res://game/rooms/crateria/pit.tscn", "-", 360, 180, Facing.Left, false, 61),
        ("t4554_pitfloor360_off-HiddenChamber_at60", "res://game/rooms/crateria/pit.tscn", "-", 360, 180, Facing.Left, false, 61),
        ("t4554_pitrock_at30", "res://game/rooms/crateria/pit.tscn", "-", 232, 330, Facing.Left, false, 31),
        ("t4554_pitrock_off-HiddenChamber_at30", "res://game/rooms/crateria/pit.tscn", "-", 232, 330, Facing.Left, false, 31),
        ("savetap_t4557_dark100_at100.150.154.200.204.260", "res://game/rooms/crateria/crateria_save.tscn", "-", 96, 148, Facing.Right, false, 261),
        ("t4560_bt0_off-LowHaze_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4560_bt1_off-Backdrop_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4560_bt2_off-BombTorizo_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4560_bt3_off-EscapeDachora-EscapeEtecoon-EscapeEtecoon2-EscapeEtecoon3_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4560_bt4_off-Bombs-ItemShell-BombTorizoHand_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4560_bt5_off-GreyCap-GreyCap2-Encounter-Liquid-BoilingLook_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4560_bp0_off-GoldGlow_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4560_bp1_off-ChestGlow_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4560_bp2_off-Front_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4560_bp3_off-Edges_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4560_bp4_off-Visual_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4535_bull_dark0_at60", "res://game/rooms/maridia/west_aqueduct_quicksand.tscn", "-", 120, 200, Facing.Left, false, 61),
        ("t4535_bull_dark100_at60", "res://game/rooms/maridia/west_aqueduct_quicksand.tscn", "-", 120, 200, Facing.Left, false, 61),
        ("t4539_redfish_shaft_at30", "res://game/rooms/maridia/red_fish.tscn", "-", 640, 200, Facing.Left, false, 31),
        ("t4539_redfish_chamber_at30", "res://game/rooms/maridia/red_fish.tscn", "-", 150, 140, Facing.Right, false, 31),
        ("title_t4536_at60.66.72.90.120", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 121),
        ("t4520_parlor_slope_right_dark100_at60", "res://game/rooms/crateria/parlor.tscn", "-", 400, 1060, Facing.Right, false, 61),
        ("t4526_earlysupers_crumble_at3.40.80.110.140", "res://game/rooms/brinstar/early_supers.tscn", "-", 510, 340, Facing.Right, false, 151),
        ("pausemap_t4521_parlor_ceres_switch_at200", "res://game/rooms/crateria/parlor.tscn", "-", 300, 650, Facing.Right, false, 200),
        ("pausemap_t4521_parlor_ceresonly_switch_at200", "res://game/rooms/crateria/parlor.tscn", "-", 300, 650, Facing.Right, false, 200),
        ("pauseoptsgfx_t4517_nolights_at240", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 240),
        ("pauseoptsgfx_t4517_lights_at240", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 240),
        ("t4520_parlor_shaft_left_dark100_at60", "res://game/rooms/crateria/parlor.tscn", "-", 400, 1060, Facing.Left, false, 61),
        ("t4520_parlor_shaft_right_dark100_at60", "res://game/rooms/crateria/parlor.tscn", "-", 400, 1060, Facing.Right, false, 61),
        ("t4520_parlor_shaft_up_dark100_at60", "res://game/rooms/crateria/parlor.tscn", "-", 400, 900, Facing.Left, false, 61),
        ("t4530_pants_fromsandhall_at30", "res://game/rooms/maridia/pants.tscn", "ToEastSandHall", -1, -1, Facing.Right, false, 31),
        ("t4530_pants_top_at30", "res://game/rooms/maridia/pants.tscn", "-", 120, 150, Facing.Right, false, 31),
        ("t4533_lnfireflea_jaw_at30", "res://game/rooms/norfair/lower_norfair_fireflea.tscn", "-", 300, 960, Facing.Right, false, 31),
        ("t4533_lnfireflea_jaw_dark0_at30", "res://game/rooms/norfair/lower_norfair_fireflea.tscn", "-", 300, 960, Facing.Right, false, 31),
        ("t4534_wsshaft_tunnel_at30", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "-", 1150, 1400, Facing.Left, false, 31),
        ("t4507_westocean_catwalk2_at10.60", "res://game/rooms/crateria/west_ocean.tscn", "-", 1400, 660, Facing.Right, false, 61),
        ("t4507_prebowling_at10.60", "res://game/rooms/crateria/pre_bowling.tscn", "ToBowlingAlleyPath", -1, -1, Facing.Right, false, 61),
        ("t4507_prebowling_fromright_at1.5.10.30", "res://game/rooms/crateria/pre_bowling.tscn", "ToBowlingAlley", -1, -1, Facing.Left, false, 31),
        ("t4507_prebowling_nolights_at10.60", "res://game/rooms/crateria/pre_bowling.tscn", "ToBowlingAlleyPath", -1, -1, Facing.Right, false, 61),
        ("t4507_prebowling_no3d_at10.60", "res://game/rooms/crateria/pre_bowling.tscn", "ToBowlingAlleyPath", -1, -1, Facing.Right, false, 61),
        ("t4507_prebowling_tassync_at10.60", "res://game/rooms/crateria/pre_bowling.tscn", "ToBowlingAlleyPath", -1, -1, Facing.Right, false, 61),
        ("t4513_firefleas_killff_nolights_at20.270", "res://game/rooms/brinstar/green_brinstar_firefleas.tscn", "-", -1, -1, Facing.Right, false, 271),
        ("t4513_firefleas_killff_dark0_at20.270", "res://game/rooms/brinstar/green_brinstar_firefleas.tscn", "-", -1, -1, Facing.Right, false, 271),
        ("t4507_bowlingpath_at10.60", "res://game/rooms/crateria/bowling_alley_path.tscn", "ToWestOcean", -1, -1, Facing.Right, false, 61),
        ("t4507_westoceanbridge_at10.60", "res://game/rooms/crateria/west_ocean.tscn", "ToBowlingAlley", -1, -1, Facing.Left, false, 61),
        ("walk_right_t4509_attic_at120.122.124.126", "res://game/rooms/wrecked_ship/attic.tscn", "ToWestOcean", -1, -1, Facing.Right, false, 127),
        ("t4510_phantoon_killph_at700.2200.2300", "res://game/rooms/wrecked_ship/phantoon.tscn", "ToBasement", -1, -1, Facing.Right, false, 3401),
        ("t4512_mainshaft_rightside_at20", "res://game/rooms/brinstar/green_brinstar_main_shaft.tscn", "-", 320, 1900, Facing.Left, false, 21),
        ("t4512_etecoonetank_beetomsdoor_at20", "res://game/rooms/brinstar/etecoon_energy_tank.tscn", "ToGreenBrinstarBeetoms", -1, -1, Facing.Left, false, 21),
        ("t4512_mainshaft_greydoor_at20", "res://game/rooms/brinstar/green_brinstar_main_shaft.tscn", "-", 200, 1900, Facing.Right, false, 21),
        ("t4515_acid_at20.23", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 24),
        ("t4514_xrayroom_equip_xray_at40.70.100", "res://game/rooms/brinstar/xray_scope.tscn", "-", 440, 140, Facing.Left, false, 101),
        ("t4514_xrayroom_equip_xray_nolights_at100", "res://game/rooms/brinstar/xray_scope.tscn", "-", 440, 140, Facing.Left, false, 101),
        ("t4514_parlor_equip_xray_at100", "res://game/rooms/crateria/parlor.tscn", "-", 300, 650, Facing.Left, false, 101),
        ("t4513_firefleas_killff_at20.70.120.170.220.270", "res://game/rooms/brinstar/green_brinstar_firefleas.tscn", "-", -1, -1, Facing.Right, false, 271),
        ("msgbox_msg-energy_tank_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-missile_tank_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-super_missile_tank_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-power_bomb_tank_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-grapple_beam_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-xray_scope_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-reserve_tank_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-charge_beam_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-ice_beam_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-wave_beam_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-spazer_beam_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-plasma_beam_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-varia_suit_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-gravity_suit_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-morph_ball_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-bombs_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-spring_ball_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-screw_attack_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-hi_jump_boots_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-space_jump_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-speed_booster_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-missile_tank_set-control_style=GBA_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-missile_tank_set-control_style=MODERN_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-super_missile_tank_set-control_style=GBA_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-super_missile_tank_set-control_style=MODERN_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-power_bomb_tank_set-control_style=GBA_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-power_bomb_tank_set-control_style=MODERN_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-grapple_beam_set-control_style=GBA_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-grapple_beam_set-control_style=MODERN_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-xray_scope_set-control_style=GBA_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-xray_scope_set-control_style=MODERN_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_msg-speed_booster_set-auto_run=true_at70", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("msgbox_open_msg-screw_attack_at24.26.28.30.32.34", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 71),
        ("bomb_putin_t4504_zeela_at54.70.90", "res://game/rooms/brinstar/warehouse_zeela.tscn", "-", 72, 395, Facing.Right, false, 91),
        ("bomb_putin_olddepth_t4504_zeela_at54.70.90", "res://game/rooms/brinstar/warehouse_zeela.tscn", "-", 72, 395, Facing.Right, false, 91),
        ("tbend_fishtank_at60", "res://game/rooms/maridia/fish_tank.tscn", "ToMainStreet", -1, -1, Facing.Right, false, 61),
        ("tbend_snake_lava_at60", "res://game/rooms/norfair/ice_beam_snake.tscn", "-", 380, 640, Facing.Right, false, 61),
        ("t4505_snake_lava_lavalog_at60", "res://game/rooms/norfair/ice_beam_snake.tscn", "-", 380, 640, Facing.Right, false, 61),
        ("t4505_snake_lava_high_lavalog_at60", "res://game/rooms/norfair/ice_beam_snake.tscn", "-", 300, 560, Facing.Right, false, 61),
        ("t4505_snake_door_lavalog_at60.150", "res://game/rooms/norfair/ice_beam_snake.tscn", "ToIceBeamAcid", -1, -1, Facing.Right, false, 151),
        ("walk_right_t4505_snake_door_lavalog_at60.150", "res://game/rooms/norfair/ice_beam_snake.tscn", "ToIceBeamAcid", -1, -1, Facing.Right, false, 151),
        ("boost_t4503_landing_at16.20.24.28.32.36", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 37),
        ("kraid_t4502_eighth_kill_naillog_at1700", "res://game/rooms/brinstar/kraid.tscn", "ToKraidEyeDoor", -1, -1, Facing.Right, false, 1701),
        ("t4465_parlor_right_dark100_at60", "res://game/rooms/crateria/parlor.tscn", "-", 470, 560, Facing.Right, false, 61),
        ("t4465_parlor_door_dark100_at150", "res://game/rooms/crateria/parlor.tscn", "-", 290, 660, Facing.Left, false, 151),
        ("t4465_main_shaft_door_dark100_at60", "res://game/rooms/brinstar/green_brinstar_main_shaft.tscn", "-", -1, -1, Facing.Left, false, 61),
        ("t4445_landing_site_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("optionsmenuhome_page3_t4447_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page5_t4447_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_t4446_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_t4446_fullscreen_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenu_page1_t4446_acid_statue_at20", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 21),
        ("optionsmenuhome_t4292_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_t4292_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page2_t4292_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page3_t4292_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page4_t4292_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page5_t4292_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenu_page1_row2_t4292_acid_statue_at20", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 21),
        ("optionsmenu_page2_t4292_acid_statue_at20", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 21),
        ("optionsmenu_page3_t4292_acid_statue_at20", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 21),
        ("optionsmenu_page2_t4290_acid_statue_at20", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 21),
        ("optionsmenu_page6_t4294_acid_statue_at20", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 21),
        ("optionsmenuhome_page3_row9_t4291_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_t4293_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_t4293_nolights_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_row2_t4293_dark30_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page1_row3_t4293_no3d_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page2_t4293_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("fileselect_t4292_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4292_acid_statue_lit_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4235_acid_statue_set-lights=false_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4540_acid_statue_resize43_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4289_acid_statue_set-darkness=50_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4234_acid_statue_set-effects_3d=false_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4288_acid_statue_lit_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4288_acid_statue_set-lights=false_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4288_acid_statue_set-darkness=50_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4288_acid_statue_set-effects_3d=false_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4288_acid_statue_set-filter=crt~crt-geom.slangp_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4288_acid_statue_set-filter=crt~zfast-crt.slangp_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4288_acid_statue_set-filter=crt~crt-lottes.slangp_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("optionsmenuhome_page1_t4288_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page7_t4288_set-filter=crt~crt-geom.slangp_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("optionsmenuhome_page7_t4288_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("t4393_ice_beam_gate_lamp_r2_at30.60", "res://game/rooms/norfair/ice_beam_gate.tscn", "-", 980, 640, Facing.Right, false, 61),
        ("walk_right_t4394_double_chamber_lower_r2_at100.150.200.250.300.350.400", "res://game/rooms/norfair/double_chamber.tscn", "ToSingleChamberLower", -1, -1, Facing.Right, false, 401),
        ("t4400_xray_scope_orb_r2_at30.40", "res://game/rooms/brinstar/xray_scope.tscn", "ToRedBrinstarFirefleas", -1, -1, Facing.Left, false, 41),
        ("t4401_spore_spawn_r2_at1200.1300.1400.1500.1600.1700.1800.1900.2000.2100.2200.2300.2400", "res://game/rooms/brinstar/spore_spawn.tscn", "ToSporeSpawnKihunters", -1, -1, Facing.Right, false, 2401),
        ("blast_super_t4402_construction_zone_powerbombs_shootonce_r2_at30.40.50.60", "res://game/rooms/brinstar/construction_zone.tscn", "ToBlueBrinstarEnergyTank", -1, -1, Facing.Left, false, 90),
        ("t4408_main_shaft_powered_r2_at30.60", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "ToWreckedShipWestSuper", -1, -1, Facing.Right, false, 61),
        ("t4409_west_ocean_door79_r2_at30.60", "res://game/rooms/crateria/west_ocean.tscn", "ToWreckedShipEntranceAt79x38", -1, -1, Facing.Left, false, 61),
        ("t4409_west_ocean_door48_beyond_r2_at2.10", "res://game/rooms/crateria/west_ocean.tscn", "ToMoatAt48x38", 880, 640, Facing.Left, false, 11),
        ("t4418_plasma_spark_door_beyond_r2_at2.10", "res://game/rooms/maridia/plasma_spark.tscn", "ToButterflyAt48x22", 880, 390, Facing.Left, false, 11),
        ("t4624_var_glitch0_holdfire2_at12.14.17.21", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 22),
        ("t4624_varcharged_glitch0_holdfire90_at92.94.97.101", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 102),
        ("t4621_chainsaw_glitch1_holdfire2_at10.11.12.13.14.15.16", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 17),
        ("t4622_murder_glitch3_holdfire80_at95.130.160", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 161),
        ("t4623_warp_glitch2_holdfire10_at22.40.60.75.79", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 220),
        ("t4621s_spin_glitch1_powerbombs_laypb4_holdfire2from80_at79.81.82.83.84.86.90", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 91),
        ("t4623c_charge3s_glitch2_equip_holdfire220_at11.40.69.100.130.160.186.188", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 189),
        ("t4623t_tap_glitch2_holdfire2_at9.10.11.20.40.60.68.69.70.72", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 73),
        ("t4623h_hold_glitch2_holdfire100_at9.10.11.14.25.45.70.100.109.111", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 112),
        ("t4623h_reset_glitch2_equip_holdfire100_at11.30.50.66.68.70", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 71),
        ("t4623_charge_glitch2_holdfire90_at15.25.40.55.65.68.69.70", "res://game/rooms/crateria/landing_site.tscn", "-", 1100, 1000, Facing.Right, false, 71),
        ("t4615_motherbrain_at30", "res://game/rooms/tourian/mother_brain.tscn", "-", 260, 170, Facing.Left, false, 31),
        ("t4615_motherbrain_dark100_at30", "res://game/rooms/tourian/mother_brain.tscn", "-", 260, 170, Facing.Left, false, 31),
        ("t4602_halfie_bottomright_at30", "res://game/rooms/maridia/halfie_climb.tscn", "-", 1180, 680, Facing.Right, false, 31),
        ("t4602_climb_upperloop_at30", "res://game/rooms/crateria/climb.tscn", "-", 380, 200, Facing.Right, false, 31),
        ("t4602_mickey_pocket_at30", "res://game/rooms/norfair/mickey_mouse.tscn", "-", 900, 360, Facing.Left, false, 31),
        ("t4602_halfie_above_at30", "res://game/rooms/maridia/halfie_climb.tscn", "-", 128, 520, Facing.Right, false, 31),
        ("t4602_halfie_bottommid_at30", "res://game/rooms/maridia/halfie_climb.tscn", "-", 900, 680, Facing.Right, false, 31),
        ("ending_t4663full_shipsave_nolights_no3d_at9000.10500.11000.11500.12000.13000.14000", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 14001),
        ("endingstart_t4663_shipsave_nolights_no3d_at3300.3600.4500.6000.8000.10000.12000", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 12001),
        ("endingstart_t4618_t4619_shipsave_at2500.2700.2900.3100.3300.3600.4500.6000.8000", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 9000),
        ("t4614_metroid_dark100_freeze_at3.20", "res://game/rooms/tourian/metroids1.tscn", "-", 200, 140, Facing.Right, false, 21),
        ("t4614_metroid_freeze_at3.20", "res://game/rooms/tourian/metroids1.tscn", "-", 200, 140, Facing.Right, false, 21),
        ("t4614_metroid_dark100_at3", "res://game/rooms/tourian/metroids1.tscn", "-", 200, 140, Facing.Right, false, 4),
        ("t4617_climb_zebesescape_at30", "res://game/rooms/crateria/climb.tscn", "-", 420, 2180, Facing.Left, false, 31),
        ("t4617_climb_noescape_at30", "res://game/rooms/crateria/climb.tscn", "-", 420, 2180, Facing.Left, false, 31),
        ("t4616_bigboy_left_dark100_wallsup_at40", "res://game/rooms/tourian/big_boy.tscn", "-", 530, 190, Facing.Left, false, 41),
        ("t4616_bigboy_right_dark100_wallsup_at40", "res://game/rooms/tourian/big_boy.tscn", "-", 750, 190, Facing.Right, false, 41),
        ("t4436_t4437_big_boy_husks_r2_at30.60", "res://game/rooms/tourian/big_boy.tscn", "ToDustTorizo", -1, -1, Facing.Right, false, 61),
        ("t4437_dust_torizo_r2_at30.60", "res://game/rooms/tourian/dust_torizo.tscn", "ToBigBoy", -1, -1, Facing.Left, false, 61),
        ("t4395_waver_r2_at10.20", "res://game/rooms/norfair/bubble_mountain.tscn", "-", 240, 440, Facing.Left, false, 30),
        ("t4399_crocomire_pillars_r2_at30.60", "res://game/rooms/norfair/crocomire.tscn", "ToPostCrocomireFarming", -1, -1, Facing.Right, false, 61),
        ("t4399_acid_statue_r2_at60", "res://game/rooms/norfair/acid_statue.tscn", "-", 560, 640, Facing.Right, false, 61),
        ("t4399_volcano_r2_at60", "res://game/rooms/norfair/volcano.tscn", "-", 250, 680, Facing.Right, false, 61),
        ("title_t4435_r2_at60.200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 201),
        ("fileselect_t4435_r2_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("options_t4435_r2_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("options_t4294_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("options_tassync_t4294_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("hud_t3031_equip", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 20),
        ("hud_t3031_bigammo_equip", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 20),
        ("pausemap_t3032_mapped", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 120),
        ("hud_t3032_mapped", "res://game/rooms/crateria/crateria_power_bombs.tscn", "-", -1, -1, Facing.Right, false, 20),
        ("pausemap_t3032_mapped_switch", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 200),
        ("fileselect_t4440_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("difficulty_t3038_at40", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 41),
        ("fileselect_hardsave_t3038_at60", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("ceresdestruction_t4435_r2_at176.976.1576", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 1577),
        ("introhold_t3034_at1.150.299", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 300),
        ("intro_t4435_r2_at6700.6800.6900.7000.7100.7200.7300.7400", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 7401),
        ("blast_super_t4402_construction_zone_powerbombs_shootonce_shakelog_at30.40.50.60", "res://game/rooms/brinstar/construction_zone.tscn", "ToBlueBrinstarEnergyTank", -1, -1, Facing.Left, false, 90),
        ("t4386_caterpillar_tube_where_from30", "res://game/rooms/brinstar/caterpillar.tscn", "-", 150, 1390, Facing.Right, false, 120),
        ("kraid_t4390_rises_eighth_from760", "res://game/rooms/brinstar/kraid.tscn", "ToKraidEyeDoor", -1, -1, Facing.Right, false, 1500),
        ("t4407_basement_haze_at60", "res://game/rooms/wrecked_ship/basement.tscn", "ToWreckedShipMainShaft", -1, -1, Facing.Right, false, 61),
        ("t4407_bomb_torizo_haze_at60", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 61),
        ("t4399_crocomire_pillars_at30.60", "res://game/rooms/norfair/crocomire.tscn", "ToPostCrocomireFarming", -1, -1, Facing.Right, false, 61),
        ("t4400_xray_scope_orb_at30.40", "res://game/rooms/brinstar/xray_scope.tscn", "ToRedBrinstarFirefleas", -1, -1, Facing.Left, false, 41),
        ("blast_missile_t4416_east_aqueduct_powerbombs_at14.16.18.20", "res://game/rooms/maridia/east_aqueduct_quicksand.tscn", "-", 112, 200, Facing.Right, false, 22),
        ("blast_t4416_beam_west_aqueduct_powerbombs_at14.16.18.20", "res://game/rooms/maridia/west_aqueduct_quicksand.tscn", "-", 112, 200, Facing.Right, false, 22),
        ("t4324_warehouse_entrance", "res://game/rooms/brinstar/warehouse_entrance.tscn", "-", 620, 150, Facing.Left, false, 60),
        ("t4324_warehouse_face", "res://game/rooms/brinstar/warehouse_entrance.tscn", "-", 470, 150, Facing.Right, false, 60),
        ("t4318_kago", "res://game/rooms/crateria/lower_mushrooms.tscn", "-", 200, 150, Facing.Right, false, 60),
        ("endingaccurate_t3035_at2000.2500.3000.3500.4000.4500", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 4501),
        ("ending_t4342_stars_at7000.7100.7200", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 7250),
        ("t4319_bull_noglow", "res://game/rooms/maridia/west_aqueduct_quicksand.tscn", "-", 120, 200, Facing.Left, false, 60),
        ("t4319_ripper_parlor_at20.40.60", "res://game/rooms/crateria/parlor.tscn", "-", 480, 560, Facing.Left, false, 80),
        ("t4319_ripper_red_tower_at20.40.60", "res://game/rooms/brinstar/red_tower.tscn", "-", 190, 520, Facing.Left, false, 80),
        ("t4321_geruta_at60.90", "res://game/rooms/norfair/speed_booster_hall.tscn", "-", 860, 300, Facing.Right, false, 120),
        ("t4321_geruta_noflames_at60.90", "res://game/rooms/norfair/speed_booster_hall.tscn", "-", 860, 300, Facing.Right, false, 120),
        ("bomb_power_t4320_flyway_powerbombs_at100.106.110.113.115.118.130.150.168.170.172.174.176.178.180.200", "res://game/rooms/crateria/flyway.tscn", "ToParlor", -1, -1, Facing.Right, false, 230),
        ("rollright110_t4322_warehouse_equip_at36.40.42.44.46.48.50.52.54.56.58.60.62.64.70.90.120.140", "res://game/rooms/brinstar/warehouse_entrance.tscn", "-", 48, 150, Facing.Right, false, 141),
        ("t4323_crocomire", "res://game/rooms/norfair/crocomire.tscn", "-", 1000, 184, Facing.Right, false, 200),
        ("t4325_missile", "res://game/rooms/brinstar/early_supers.tscn", "-", 360, 440, Facing.Left, false, 40),
        ("t4325_super", "res://game/rooms/brinstar/early_supers.tscn", "-", 130, 104, Facing.Left, false, 40),
        ("t4327_spore_spawn_at12.24.36.48", "res://game/rooms/brinstar/spore_spawn.tscn", "ToSporeSpawnSuper", -1, -1, Facing.Left, false, 60),
        ("t4329_t4274_entrance_powered", "res://game/rooms/wrecked_ship/wrecked_ship_entrance.tscn", "-", -1, -1, Facing.Right, false, 60),
        ("t4329_t4274_main_shaft_powered", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "-", -1, -1, Facing.Right, false, 60),
        ("t4328_phantoondies", "res://game/rooms/wrecked_ship/phantoon.tscn", "-", -1, -1, Facing.Right, false, 900),
        ("t4331_landing_site", "res://game/rooms/crateria/landing_site.tscn", "ToParlor", -1, -1, Facing.Right, false, 60),
        ("t4331_landing_site_zebesawake", "res://game/rooms/crateria/landing_site.tscn", "ToParlor", -1, -1, Facing.Right, false, 60),
        ("t4331_landing_site_powerbombs", "res://game/rooms/crateria/landing_site.tscn", "ToParlor", -1, -1, Facing.Right, false, 60),
        ("t4331_landing_site_zebesescape", "res://game/rooms/crateria/landing_site.tscn", "ToParlor", -1, -1, Facing.Right, false, 60),
        ("t4332_draygon_at850.870.950", "res://game/rooms/maridia/draygon.tscn", "-", 300, 176, Facing.Left, false, 1000),
        ("t4414_draygon_brood_at500.700.900.1100.1300", "res://game/rooms/maridia/draygon.tscn", "-", 300, 176, Facing.Left, false, 1301),
        ("t4333_skultera_red_fish", "res://game/rooms/maridia/red_fish.tscn", "-", 640, 432, Facing.Right, false, 40),
        ("t4333_skultera_west_ocean", "res://game/rooms/crateria/west_ocean.tscn", "-", 1100, 1392, Facing.Right, false, 40),
        ("t4333_zoa", "res://game/rooms/maridia/butterfly.tscn", "-", 200, 216, Facing.Left, false, 60),
        ("t4334_kronic_boost", "res://game/rooms/norfair/kronic_boost.tscn", "ToLavaDive", -1, -1, Facing.Left, false, 40),
        ("t4574_kronic_boost_dark100", "res://game/rooms/norfair/kronic_boost.tscn", "ToLavaDive", -1, -1, Facing.Left, false, 40),
        ("walk_right_t4575_spiky_tunnel_dark100_at30.50", "res://game/rooms/norfair/spiky_platforms_tunnel.tscn", "ToSingleChamber", -1, -1, Facing.Right, false, 51),
        ("t4576_single_chamber", "res://game/rooms/norfair/single_chamber.tscn", "ToBubbleMountain", -1, -1, Facing.Right, false, 40),
        ("t4578_ice_beam_snake", "res://game/rooms/norfair/ice_beam_snake.tscn", "ToIceBeamTutorial", 120, 395, Facing.Right, false, 40),
        ("t4590_ws_sparks_powered", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "ToWreckedShipEntrance", -1, -1, Facing.Left, false, 90),
        ("pausemap_t4583_allexplored_at120", "res://game/rooms/brinstar/green_brinstar_main_shaft.tscn", "-", 120, 1900, Facing.Right, false, 120),
        ("t4589_ws_stairs_upper", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "-", 1150, 880, Facing.Left, false, 60),
        ("t4589_ws_stairs_lower", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "-", 1150, 1150, Facing.Left, false, 60),
        ("t4589_ws_stairs_upper_hide-RealFog", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "-", 1150, 880, Facing.Left, false, 60),
        ("t4589_ws_stairs_lower_hide-RealFog", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "-", 1150, 1150, Facing.Left, false, 60),
        ("t4587_boulders_on_ledge", "res://game/rooms/brinstar/blue_brinstar_boulders.tscn", "-", 150, 75, Facing.Right, false, 30),
        ("aim_up_t4587_boulders_below_ledge", "res://game/rooms/brinstar/blue_brinstar_boulders.tscn", "-", 250, 150, Facing.Right, false, 30),
        ("t4581_reserve_tank_entered", "res://game/rooms/brinstar/brinstar_reserve_tank.tscn", "ToEarlySupers", -1, -1, Facing.Right, false, 60),
        ("t4581_reserve_tank_left_half", "res://game/rooms/brinstar/brinstar_reserve_tank.tscn", "-", 120, 150, Facing.Right, false, 60),
        ("t4581_reserve_tank_right_half", "res://game/rooms/brinstar/brinstar_reserve_tank.tscn", "-", 330, 150, Facing.Right, false, 60),
        ("t4579_caterpillar_from_hellway", "res://game/rooms/brinstar/caterpillar.tscn", "ToHellway", -1, -1, Facing.Right, false, 60),
        ("t4579_caterpillar_in_shaft", "res://game/rooms/brinstar/caterpillar.tscn", "-", 64, 1580, Facing.Right, false, 60),
        ("t4580_gauntlet_entrance_left", "res://game/rooms/crateria/gauntlet_entrance.tscn", "ToGauntletEnergyTank", -1, -1, Facing.Right, false, 60),
        ("t4580_gauntlet_entrance_left_facing", "res://game/rooms/crateria/gauntlet_entrance.tscn", "-", 220, 120, Facing.Left, false, 60),
        ("t4580_ice_beam_gate_blocks", "res://game/rooms/norfair/ice_beam_gate.tscn", "-", 840, 330, Facing.Right, false, 30),
        ("t4580_crumble_shaft_slopes", "res://game/rooms/norfair/crumble_shaft.tscn", "-", 120, 110, Facing.Right, false, 30),
        ("t4580_ws_main_shaft_blocks", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "-", 1150, 500, Facing.Right, false, 30),
        ("t4580_pillar_blocks", "res://game/rooms/norfair/pillar.tscn", "-", 600, 120, Facing.Right, false, 30),
        ("t4596_northwest_maridia_bug_ToPseudoPlasmaSpark_at60", "res://game/rooms/maridia/northwest_maridia_bug.tscn", "ToPseudoPlasmaSpark", -1, -1, Facing.Right, false, 61),
        ("t4596_northwest_maridia_bug_ToWateringHole_at60", "res://game/rooms/maridia/northwest_maridia_bug.tscn", "ToWateringHole", -1, -1, Facing.Right, false, 61),
        ("t4596_watering_hole_ToNorthwestMaridiaBug_at60", "res://game/rooms/maridia/watering_hole.tscn", "ToNorthwestMaridiaBug", -1, -1, Facing.Right, false, 61),
        ("t4596_aqueduct_ToAqueductSave_at60", "res://game/rooms/maridia/aqueduct.tscn", "ToAqueductSave", -1, -1, Facing.Right, false, 61),
        ("t4596_aqueduct_ToBelowBotwoonEnergyTank_at60", "res://game/rooms/maridia/aqueduct.tscn", "ToBelowBotwoonEnergyTank", -1, -1, Facing.Right, false, 61),
        ("t4596_aqueduct_ToBotwoonHallway_at60", "res://game/rooms/maridia/aqueduct.tscn", "ToBotwoonHallway", -1, -1, Facing.Right, false, 61),
        ("t4596_aqueduct_ToCrabShaft_at60", "res://game/rooms/maridia/aqueduct.tscn", "ToCrabShaft", -1, -1, Facing.Right, false, 61),
        ("t4596_aqueduct_ToEastAqueductQuicksand_at60", "res://game/rooms/maridia/aqueduct.tscn", "ToEastAqueductQuicksand", -1, -1, Facing.Right, false, 61),
        ("t4596_aqueduct_ToWestAqueductQuicksand_at60", "res://game/rooms/maridia/aqueduct.tscn", "ToWestAqueductQuicksand", -1, -1, Facing.Right, false, 61),
        ("t4596_wh_shaft_top_at60", "res://game/rooms/maridia/watering_hole.tscn", "-", 100, 150, Facing.Right, false, 61),
        ("t4596_wh_shaft_mid_at60", "res://game/rooms/maridia/watering_hole.tscn", "-", 100, 420, Facing.Right, false, 61),
        ("t4596_nwmb_door_late_at90.150.240", "res://game/rooms/maridia/northwest_maridia_bug.tscn", "ToWateringHole", -1, -1, Facing.Right, false, 241),
        ("t4597_wh_bottom_whscrolled_at60", "res://game/rooms/maridia/watering_hole.tscn", "-", 150, 590, Facing.Right, false, 61),
        ("t4596_wh_shaft_bottom_at60", "res://game/rooms/maridia/watering_hole.tscn", "-", 150, 590, Facing.Right, false, 61),
        ("t4596_nwmb_left_lower_at60", "res://game/rooms/maridia/northwest_maridia_bug.tscn", "-", 300, 380, Facing.Right, false, 61),
        ("tubebreak_t4595_at180.200.220.240.260.280.300", "res://game/rooms/maridia/glass_tunnel.tscn", "-", 128, 390, Facing.Right, false, 301),
        ("t4514_spore_super_equip_xray_at100", "res://game/rooms/brinstar/spore_spawn_super.tscn", "-", 300, 200, Facing.Left, false, 101),
        ("t4584_dachora_entered", "res://game/rooms/brinstar/dachora.tscn", "ToGreenBrinstarMainShaft", -1, -1, Facing.Right, false, 90),
        ("t4590_ws_treadmill_powered", "res://game/rooms/wrecked_ship/wrecked_ship_main_shaft.tscn", "ToWreckedShipWestSuper", 760, 1466, Facing.Left, false, 60),
        ("blast_super_t4425_construction_zone_powerbombs_shootonce_lightlog_at12", "res://game/rooms/brinstar/construction_zone.tscn", "ToBlueBrinstarEnergyTank", -1, -1, Facing.Left, false, 13),
        ("t4283_parlor_zebesescape_redlog_at10.20.30.40.50.60.70.80.90.100.110.120", "res://game/rooms/crateria/parlor.tscn", "ToLandingSite", -1, -1, Facing.Left, false, 121),
        ("t4403_billy_mays_faintlog_at30.40", "res://game/rooms/brinstar/billy_mays.tscn", "ToBlueBrinstarBoulders", -1, -1, Facing.Left, false, 41),
        ("ceresdestruction_t4380_at300.325.350.375.400.425.450.475.500.525.550.575.600.625.650.675.700.725.750.775.800.825.850.875.900.925.950.975.1000", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 1001),
        ("t4613_statues_allgrey_at100.101.102.103", "res://game/rooms/crateria/statues.tscn", "ToStatuesHallway", -1, -1, Facing.Right, false, 104),
        ("t4422_statues_lightlog_camlog_at60", "res://game/rooms/crateria/statues.tscn", "ToStatuesHallway", -1, -1, Facing.Right, false, 61),
        ("t4334_landing_pb_solidmask_camlog_at40.60", "res://game/rooms/crateria/landing_site.tscn", "ToCrateriaPowerBombs", -1, -1, Facing.Left, false, 61),
        ("t4335_namihe", "res://game/rooms/norfair/lava_dive.tscn", "-", 430, 264, Facing.Right, false, 60),
        ("t4336_waver_at10.20", "res://game/rooms/norfair/bubble_mountain.tscn", "-", 240, 440, Facing.Left, false, 30),
        ("t4337_tourian_first_mid_at21.51.101", "res://game/rooms/tourian/tourian_first.tscn", "-", 128, 560, Facing.Right, false, 105),
        ("t4338_metroids1_at40", "res://game/rooms/tourian/metroids1.tscn", "-", 180, 140, Facing.Right, false, 80),
        ("t4339_eye_door_awake_at40.80", "res://game/rooms/tourian/tourian_eye_door.tscn", "-", 920, 140, Facing.Right, false, 120),
        ("t4339_kraid_eye_door_awake_at40.80", "res://game/rooms/brinstar/kraid_eye_door.tscn", "-", 408, 380, Facing.Right, false, 120),
        ("t4340_mother_brain_mbbomb", "res://game/rooms/tourian/mother_brain.tscn", "-", 230, 190, Facing.Left, false, 160),
        ("t4341_mother_brain_mbflash_at20.40", "res://game/rooms/tourian/mother_brain.tscn", "ToRinkaShaft", -1, -1, Facing.Left, false, 60),
        ("t4341_flyway_zebesescape", "res://game/rooms/crateria/flyway.tscn", "ToParlor", -1, -1, Facing.Right, false, 40),
        ("t4341_bomb_torizo_zebesescape", "res://game/rooms/crateria/bomb_torizo.tscn", "-", -1, -1, Facing.Right, false, 40),
        ("t4199_pocket_passage_where_at240", "res://game/rooms/brinstar/big_pink.tscn", "-", 744, 1690, Facing.Left, false, 250),
        ("t4199_pocket_where_at60.100.140.180.240", "res://game/rooms/brinstar/big_pink.tscn", "-", 744, 1690, Facing.Left, false, 250),
        ("t4199_charge_beam_outside", "res://game/rooms/brinstar/big_pink.tscn", "-", 1000, 1880, Facing.Left, false, 40),
        ("t4199_charge_beam_above", "res://game/rooms/brinstar/big_pink.tscn", "-", 720, 1700, Facing.Left, false, 40),
        ("walk_left_t4216_crocomire_crocoskel_at20.40.60.80.100.130.160.200.250.300.360", "res://game/rooms/norfair/crocomire.tscn", "-", 760, 184, Facing.Left, false, 370),
        ("walk_left_t4216_crocomire", "res://game/rooms/norfair/crocomire.tscn", "-", 640, 184, Facing.Left, false, 90),
        ("walk_left_t4216_crocomire_defeated-crocomire_at40.80.120_log", "res://game/rooms/norfair/crocomire.tscn", "-", 600, 184, Facing.Left, false, 160),
        ("t4224_sparks_powered_at20.23.26.29.32.35.38.41.60.80", "res://game/rooms/wrecked_ship/electric_death.tscn", "-", 120, 560, Facing.Left, false, 90),
        ("t4244_metal_pirates", "res://game/rooms/norfair/metal_pirates.tscn", "-", -1, -1, Facing.Right, false, 150),
        ("t4244_metal_pirates_dive_at53.64.70.100.104", "res://game/rooms/norfair/metal_pirates.tscn", "-", 440, 176, Facing.Right, false, 110),
        ("t4673_ceres_elevator_dark0_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4673_ceres_elevator_dark25_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4673_ceres_elevator_dark50_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "AtCeresElevator", -1, -1, Facing.Right, false, 31),
        ("t4673_ceres_door_dark0_at60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 61),
        ("t4673_ceres_door_dark0_off-VisorLight_at60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 61),
        ("t4673_ceres_door_dark0_off-Haze-Haze2_at60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 61),
        ("t4673_ceres_door_dark0_lightlist_at30", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 31),
        ("intro_t4679_at500.700.900.1100.1300.1500.1700.1900.2100", "res://game/rooms/crateria/landing_site.tscn", "-", -1, -1, Facing.Right, false, 2101),
        ("t4673_ceres_door_dark50_at60", "res://game/rooms/ceres/ceres_elevator.tscn", "-", 128, 60, Facing.Left, false, 61),
        ("t4671_ceres_baby_dark50_at20", "res://game/rooms/ceres/ceres_ridley.tscn", "-", 64, 160, Facing.Right, false, 21),
        ("t4671_ceres_baby_dark50_off-BabyShine_at20", "res://game/rooms/ceres/ceres_ridley.tscn", "-", 64, 160, Facing.Right, false, 21),
    ];

    private int _index = -1;
    private string[] _only = [""];
    private int _frames;

    /// <summary>The state a "tubebreak" row last printed.</summary>
    private string _tubeBreakState = "";
    private int _burstAt = -1;
    private ulong _perfFrom;
    private ulong _perfLast;
    private GameLoop? _loop;
    private bool _phantoonKilled;

    public override void _Ready()
    {
        try
        {
            if (OS.GetCmdlineUserArgs().FirstOrDefault(arg => arg.StartsWith("--out=", StringComparison.Ordinal)) is { } outArg)
                Out = outArg["--out=".Length..];
            // "--only=<part>,<part>" takes only the captures whose names hold one of those parts.
            if (OS.GetCmdlineUserArgs().FirstOrDefault(arg => arg.StartsWith("--only=", StringComparison.Ordinal)) is { } onlyArg)
                _only = onlyArg["--only=".Length..].Split(',');
            Directory.CreateDirectory(Out);

            // "--window=<width>x<height>" shoots in a window of that size, as the game opens in one; 1920x1080 without it.
            var window = new Vector2I(1920, 1080);
            if (OS.GetCmdlineUserArgs().FirstOrDefault(arg => arg.StartsWith("--window=", StringComparison.Ordinal)) is { } windowArg)
            {
                string[] sides = windowArg["--window=".Length..].Split('x');
                window = new Vector2I(int.Parse(sides[0], System.Globalization.CultureInfo.InvariantCulture), int.Parse(sides[1], System.Globalization.CultureInfo.InvariantCulture));
            }

            StepAside(window);

            // One update of play for each frame drawn, however slowly they are drawn (a hidden desktop draws slowly),
            // so a shot taken at a frame is taken at that update.
            Godot.Engine.MaxPhysicsStepsPerFrame = 1;
            Godot.Engine.MaxFps = Godot.Engine.PhysicsTicksPerSecond;
            Next();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    private void Next()
    {
        if (_loop is not null)
        {
            RemoveChild(_loop);
            _loop.QueueFree();
            _loop = null;
        }

        // The devices a row read go with it.
        if (GetNodeOrNull("Devices") is { } readBefore)
        {
            RemoveChild(readBefore);
            readBefore.QueueFree();
        }

        _index++;
        while (_index < Rooms.Length && !_only.Any(part => Rooms[_index].Name.Contains(part, StringComparison.Ordinal)))
            _index++;
        _frames = 0;
        _burstAt = -1;
        if (_index >= Rooms.Length)
        {
            GetTree().Quit(0);
            return;
        }

        var room = Rooms[_index];
        var real = ResourceLoader.Load<SuperMetroid>("res://game/game_definition.tres");
        string entry = room.Entry;
        if (entry == "-")
        {
            string text = Godot.FileAccess.GetFileAsString(room.Scene);
            entry = System.Text.RegularExpressions.Regex.Match(text, "node name=\"(To[A-Za-z0-9]+)\"").Groups[1].Value;
        }

        var probe = new FxShotsDefinition
        {
            First = () =>
            {
                Func<GameMode> play = () => room.X == -2 ? new PlayingMode(room.Scene, new RoomEntry(entry, PixelVelocity.Zero, room.Facing))
                    : room.X < 0 ? new PlayingMode(room.Scene, entry)
                    : new PlayingMode(room.Scene, new RoomEntry(entry, PixelVelocity.Zero, room.Facing) { At = PixelPosition.FromWhole(room.X, room.Y) });
                // A row "optionsmenu" opens the options menu over the room, "optionsmenuhome" from the home screen, at
                // the page "_page<N>" names.
                if (room.Name.StartsWith("optionsmenuhome", StringComparison.Ordinal))
                    return Game.Menus.OptionsMenuMode.AtHome();
                if (room.Name.StartsWith("optionsmenu", StringComparison.Ordinal))
                    return Game.Menus.OptionsMenuMode.Over(play(), room.Scene);
                // A row "load" takes play up as a saved game is, at the entry it names: Samus appears there.
                if (room.Name.StartsWith("load", StringComparison.Ordinal))
                    return new Game.Menus.Arrival(new PlayingMode(room.Scene, entry), Game.Menus.Arrival.OrdinaryWaits, samusAppears: true);
                // A row "titleopening" plays the title from its opening, "title" from where it rests.
                if (room.Name.StartsWith("titleopening", StringComparison.Ordinal))
                    return new Game.Menus.TitleMode(Game.Menus.TitleMode.Beginning.Afresh);
                if (room.Name.StartsWith("title", StringComparison.Ordinal))
                    return new Game.Menus.TitleMode(Game.Menus.TitleMode.Beginning.AtRest);
                if (room.Name.StartsWith("fileselect", StringComparison.Ordinal))
                    return new Game.Menus.FileSelectMode();
                if (room.Name.StartsWith("difficulty", StringComparison.Ordinal))
                    return new Game.Menus.DifficultyMode();
                if (room.Name.StartsWith("options", StringComparison.Ordinal))
                    return new Game.Menus.OptionsMode();
                if (room.Name.StartsWith("gameover", StringComparison.Ordinal))
                    return new Game.Menus.GameOverMode();
                if (room.Name.StartsWith("savemap", StringComparison.Ordinal))
                    return new SaveMapThen();
                // A row "intro" plays the opening from its start, a button tapped every fifty updates to turn its pages;
                // "introhold" holds shoot from its first update, to skip it.
                if (room.Name.StartsWith("intro", StringComparison.Ordinal))
                    return new Game.Cinematics.Intro(new Dictionary<string, string>());
                // A row "ceresdestruction" plays Ceres's destruction from its start.
                if (room.Name.StartsWith("ceresdestruction", StringComparison.Ordinal))
                    return new Game.Cinematics.CeresDestruction { LandingRoom = "res://game/rooms/crateria/landing_site.tscn", LandingEntry = "AtZebesArrival" };
                // A row "ending" plays the ending from its start, the game cleared in an hour with every item.
                // "endingaccurate" shows ACCURATE TIME's clear time in place of the hour, 1:23:45.
                if (room.Name.StartsWith("endingaccurate", StringComparison.Ordinal))
                    return new Game.Cinematics.Ending { ClearHours = 1, ClearMinutes = 0, ItemsFound = 100, AnimalsEscaped = true, ShownTime = new TimeSpan(1, 23, 45) };
                if (room.Name.StartsWith("ending", StringComparison.Ordinal))
                    return new Game.Cinematics.Ending { ClearHours = 1, ClearMinutes = 0, ItemsFound = 100, AnimalsEscaped = true };
                // A row "_powered" plays with the Wrecked Ship's power back: Phantoon beaten.
                // A row "_powerbombs" enters its room carrying every piece of equipment, power bombs among them.
                if (room.Name.Contains("_powerbombs", StringComparison.Ordinal))
                    return new EquipThen(play);
                if (room.Name.Contains("_givehyper", StringComparison.Ordinal))
                    return new HyperThen(play);
                // A row "_allgrey" plays with the four guardians of the Tourian statue grey, so the statue sinks (#4613).
                if (room.Name.Contains("_allgrey", StringComparison.Ordinal))
                    return new FactThen(Game.Data.StoryEvents.KraidStatueGrey, () => new FactThen(Game.Data.StoryEvents.PhantoonStatueGrey,
                        () => new FactThen(Game.Data.StoryEvents.DraygonStatueGrey, () => new FactThen(Game.Data.StoryEvents.RidleyStatueGrey, play))));
                // A row "_zebesawake" plays with Zebes awake.
                if (room.Name.Contains("_eyedead", StringComparison.Ordinal))
                    return new FactThen("tourian_eye_door_eye_door_facing_left", play);
                if (room.Name.Contains("_zebesawake", StringComparison.Ordinal))
                    return new FactThen(Game.Data.StoryEvents.ZebesAwake, play);
                if (room.Name.Contains("_zebesescape", StringComparison.Ordinal))
                    return new FactThen(Game.Data.StoryEvents.EscapeStarted, play);
                // A row "_defeated-<boss>" plays with that boss beaten.
                if (System.Text.RegularExpressions.Regex.Match(room.Name, "_defeated-([a-z_]+?)(?:_|$)") is { Success: true } beaten)
                    return new FactThen(Game.Data.Bosses.Defeated(beaten.Groups[1].Value), play);
                if (room.Name.Contains("_powered", StringComparison.Ordinal))
                    return new FactThen(Game.Data.Bosses.Defeated(Game.Data.Bosses.Phantoon), play);
                return room.Name.StartsWith("escape", StringComparison.Ordinal) ? new FactThen(Game.Data.StoryEvents.CeresRidleyEscaped, play) : play();
            },
        };
        foreach (Godot.Collections.Dictionary property in real.GetPropertyList())
        {
            string name = (string)property["name"];
            if (((PropertyUsageFlags)(int)property["usage"]).HasFlag(PropertyUsageFlags.Storage) && name != "script")
                probe.Set(name, real.Get(name));
        }

        string temp = Path.Combine(Path.GetTempPath(), "fx-shots", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(temp, "saves"));
        Options options = Options.Load(Path.Combine(temp, "options.json"), probe.StandardBindings);
        options.AddMissingControls(probe.StandardControls);
        options.ApplyBindings(probe.AllActions);

        // A row "savemap" shows the map of a game saved at the ship, in the first slot, with the Big Pink save room
        // saved in too, so that Brinstar is named dim beside Crateria lit.
        if (room.Name.StartsWith("savemap", StringComparison.Ordinal))
        {
            var saves = new SaveFile(Path.Combine(temp, "saves"), probe.SaveSlots);
            saves.Write(1, new SaveData
            {
                Room = "res://game/rooms/crateria/landing_site.tscn", EntryPoint = "AtGunship", PlayUpdates = 3600 * 75,
                Amounts = new() { ["energy"] = 99 }, Capacities = new() { ["energy"] = 99 },
                Facts = [SaveData.SavedAtFact("AtBigPinkSave")],
            });
        }

        // A row "_hardsave" has a game on Hard saved in the first slot and one on Normal in the second (#3038).
        if (room.Name.Contains("_hardsave", StringComparison.Ordinal))
        {
            var saves = new SaveFile(Path.Combine(temp, "saves"), probe.SaveSlots);
            foreach ((int slot, bool hard) in new[] { (1, true), (2, false) })
            {
                var layer = new Dictionary<string, string>();
                Game.Settings.PlayerSettings.HardMode.Set(layer, hard);
                saves.Write(slot, new SaveData
                {
                    Room = "res://game/rooms/crateria/landing_site.tscn", EntryPoint = "Ship", PlayUpdates = 3600 * 75,
                    Amounts = new() { ["energy"] = 199 }, Capacities = new() { ["energy"] = 299 }, Settings = layer,
                });
            }
        }

        // A row "_tassync" plays with TAS SYNC on, as a recording does.
        if (room.Name.Contains("_tassync", StringComparison.Ordinal))
            Game.Settings.PlayerSettings.TasSync.Set(options.Settings, true);

        // A row "_nolights" shows with the lights off, "_no3d" with the 3D effects off, and "_dark<N>" at a darkness of N.
        if (room.Name.Contains("_nolights", StringComparison.Ordinal))
            Game.Settings.PlayerSettings.Lights.Set(options.Settings, false);
        if (room.Name.Contains("_fullscreen", StringComparison.Ordinal))
            Game.Settings.PlayerSettings.FullScreen.Set(options.Settings, true);
        if (room.Name.Contains("_no3d", StringComparison.Ordinal))
            Game.Settings.PlayerSettings.Effects3D.Set(options.Settings, false);
        if (System.Text.RegularExpressions.Regex.Match(room.Name, "_dark([0-9]+)") is { Success: true } dark)
            Game.Settings.PlayerSettings.Darkness.Set(options.Settings, int.Parse(dark.Groups[1].Value));
        _loop = new GameLoop { Name = "Loop" };
        GameAction? hold = room.Name.Contains("_right", StringComparison.Ordinal) && room.Name.StartsWith("doorcap", StringComparison.Ordinal) ? GameAction.Right : room.Name.Contains("_left", StringComparison.Ordinal) && room.Name.StartsWith("doorcap", StringComparison.Ordinal) ? GameAction.Left : room.Name.StartsWith("walk_right", StringComparison.Ordinal) ? GameAction.Right : room.Name.StartsWith("walk_left", StringComparison.Ordinal) ? GameAction.Left : room.Name.StartsWith("ride", StringComparison.Ordinal) ? GameAction.Down : room.Name.StartsWith("aim_up", StringComparison.Ordinal) ? GameAction.Up : room.Name.StartsWith("aim_angle", StringComparison.Ordinal) || room.Name.StartsWith("grapple", StringComparison.Ordinal) || room.Name.Contains("_angle", StringComparison.Ordinal) ? Game.Data.Actions.AngleUp : null;
        // A row "titleupdate" plays a game built as version 1.0.0, which GitHub's full releases are newer than (#4586);
        // every other row a game built with no version, which asks GitHub nothing.
        ProjectSettings.SetSetting("application/config/version", room.Name.StartsWith("titleupdate", StringComparison.Ordinal) ? "1.0.0" : "");
        // A row "_mouse..." or "_touch..." reads the devices as the game does, the mouse moved and pressed and the fingers
        // put down as its name says (#4627, #4814).
        DeviceInputSource? devices = null;
        if (room.Name.Contains("_mouse", StringComparison.Ordinal) || room.Name.Contains("_touch", StringComparison.Ordinal))
        {
            devices = new DeviceInputSource { Name = "Devices" };
            AddChild(devices);
            devices.Watch(probe.AllActions, options);
        }

        // A row "_confirmat<N>" presses confirm on its Nth update.
        _loop.Start(probe, devices is not null ? new MouseInput(devices, MouseInput.ScriptOf(room.Name), MouseInput.FingersOf(room.Name))
            : System.Text.RegularExpressions.Regex.Match(room.Name, "_confirmat([0-9]+)") is { Success: true } confirmAt ? new TapsInput(new() { [int.Parse(confirmAt.Groups[1].Value)] = GameAction.Confirm })
            : System.Text.RegularExpressions.Regex.Match(room.Name, "_shootfrom([0-9]+)to([0-9]+)") is { Success: true } shootSpan ? new TapsInput(Enumerable.Range(0, (int.Parse(shootSpan.Groups[2].Value) - int.Parse(shootSpan.Groups[1].Value)) / 12).ToDictionary(i => int.Parse(shootSpan.Groups[1].Value) + i * 12, _ => GameAction.Attack)) : room.Name.Contains("_tapfire", StringComparison.Ordinal) ? new TapsInput(Enumerable.Range(0, 30).ToDictionary(i => 30 + i * 15, _ => GameAction.Attack)) : room.Name.StartsWith("titleupdatedown", StringComparison.Ordinal) ? new TapsInput(new() { [150] = GameAction.MenuDown, [160] = GameAction.MenuDown }) : room.Name.StartsWith("tubebreak", StringComparison.Ordinal) ? new TapsInput(Enumerable.Range(75, 125).ToDictionary(i => i * 2, _ => GameAction.Right)) : room.Name.StartsWith("savetap", StringComparison.Ordinal) ? new TapsInput(new() { [60] = GameAction.Confirm, [90] = GameAction.Confirm, [120] = GameAction.Confirm }) : room.Name.Contains("_shootwalk", StringComparison.Ordinal) ? new HoldsInput(10, GameAction.Right, GameAction.Attack) : room.Name.Contains("_xray", StringComparison.Ordinal) ? new HoldsInput(10, Game.Data.Actions.Run) : room.Name.StartsWith("spin", StringComparison.Ordinal) ? new SpinInput() : room.Name.Contains("_tapdown", StringComparison.Ordinal) ? new TapsInput(new() { [20] = GameAction.Down }) : room.Name.Contains("_tapright", StringComparison.Ordinal) ? new TapsInput(new() { [20] = GameAction.Right }) : room.Name.Contains("_tapconfirm", StringComparison.Ordinal) ? new TapsInput(new() { [20] = GameAction.Confirm }) : room.Name.StartsWith("titledown", StringComparison.Ordinal) ? new TapsInput(new() { [40] = GameAction.MenuDown }) : room.Name.StartsWith("fileselectpick", StringComparison.Ordinal) ? new TapsInput(new() { [70] = GameAction.Confirm }) : room.Name.StartsWith("pauseequip", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(100, 8).Select(i => KeyValuePair.Create(i, Game.Data.Actions.AngleUp))) { [20] = GameAction.Pause }) : room.Name.StartsWith("pauseselect", StringComparison.Ordinal) ? new TapsInput(new() { [20] = GameAction.Pause, [110] = Game.Data.Actions.ItemSelect }) : room.Name.StartsWith("pauseoptsquit", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(100, 8).Select(i => KeyValuePair.Create(i, Game.Data.Actions.AngleDown))) { [20] = GameAction.Pause, [200] = GameAction.MenuUp, [230] = GameAction.Confirm }) : room.Name.StartsWith("pauseoptsstart", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(100, 8).Select(i => KeyValuePair.Create(i, Game.Data.Actions.AngleDown))) { [20] = GameAction.Pause, [220] = GameAction.Pause }) : room.Name.StartsWith("pauseoptsgfx", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(100, 8).Select(i => KeyValuePair.Create(i, Game.Data.Actions.AngleDown))) { [20] = GameAction.Pause, [170] = GameAction.Confirm }) : room.Name.StartsWith("pauseoptsturn", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(100, 8).Select(i => KeyValuePair.Create(i, Game.Data.Actions.AngleDown))) { [20] = GameAction.Pause, [230] = Game.Data.Actions.AngleDown }) : room.Name.StartsWith("pauseoptsdown", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(100, 8).Select(i => KeyValuePair.Create(i, Game.Data.Actions.AngleDown))) { [20] = GameAction.Pause, [160] = GameAction.MenuDown, [164] = GameAction.MenuDown, [168] = GameAction.MenuDown }): room.Name.StartsWith("pauseoptsup", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(100, 8).Select(i => KeyValuePair.Create(i, Game.Data.Actions.AngleDown))) { [20] = GameAction.Pause, [180] = GameAction.MenuUp }) : room.Name.StartsWith("pauseoptsmap", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(100, 8).Select(i => KeyValuePair.Create(i, Game.Data.Actions.AngleDown)).Concat(Enumerable.Range(0, 8).Select(i => KeyValuePair.Create(150 + 4 * i, GameAction.MenuDown)))) { [20] = GameAction.Pause, [190] = GameAction.Confirm }) : room.Name.StartsWith("pauseopts", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(100, 8).Select(i => KeyValuePair.Create(i, Game.Data.Actions.AngleDown))) { [20] = GameAction.Pause }) : System.Text.RegularExpressions.Regex.Match(room.Name, "_holdfire([0-9]+)(?:from([0-9]+))?") is { Success: true } holdFire ? new TapsInput(Enumerable.Range(holdFire.Groups[2].Success ? int.Parse(holdFire.Groups[2].Value) : 10, int.Parse(holdFire.Groups[1].Value) - 1).ToDictionary(i => i, _ => GameAction.Attack)) : room.Name.StartsWith("endingstart", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(2400, 900).Select(i => KeyValuePair.Create(i, GameAction.Attack)).Concat(Enumerable.Range(0, 300).Select(i => KeyValuePair.Create(3600 + i * 30, GameAction.Pause))))) : room.Name.StartsWith("introhold", StringComparison.Ordinal) ? new TapsInput(Enumerable.Range(1, 400).ToDictionary(i => i, _ => GameAction.Attack)) : room.Name.StartsWith("pausemap", StringComparison.Ordinal) ? new TapsInput(room.Name.Contains("_switch", StringComparison.Ordinal) ? new Dictionary<int, GameAction>(Enumerable.Range(110, 6).Select(i => KeyValuePair.Create(i, GameAction.Jump))) { [20] = GameAction.Pause } : new() { [20] = GameAction.Pause }) : room.Name.StartsWith("intro", StringComparison.Ordinal) ? new TapsInput(Enumerable.Range(1, 200).ToDictionary(i => i * 50, _ => GameAction.Jump)) : room.Name.StartsWith("bomb_far", StringComparison.Ordinal) ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(0, 90).Select(i => KeyValuePair.Create(44 + i, GameAction.Right))) { [30] = GameAction.Down, [40] = GameAction.Down, [150] = GameAction.Attack }) : System.Text.RegularExpressions.Regex.Match(room.Name, "^rollright([0-9]+)") is { Success: true } roll ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(44, int.Parse(roll.Groups[1].Value) - 44).Select(i => KeyValuePair.Create(i, GameAction.Right))) { [30] = GameAction.Down, [40] = GameAction.Down }) : System.Text.RegularExpressions.Regex.Match(room.Name, "^bomb_roll([0-9]+)") is { Success: true } bombRoll ? new TapsInput(new Dictionary<int, GameAction>(Enumerable.Range(44, int.Parse(bombRoll.Groups[1].Value) - 44).Select(i => KeyValuePair.Create(i, GameAction.Right))) { [30] = GameAction.Down, [40] = GameAction.Down, [int.Parse(bombRoll.Groups[1].Value) + 4] = GameAction.Attack }) : room.Name.StartsWith("boost_", StringComparison.Ordinal) ? new HoldsInput(14, GameAction.Jump, GameAction.Left) : room.Name.StartsWith("bomb_", StringComparison.Ordinal) ? new TapsInput(new() { [30] = GameAction.Down, [40] = GameAction.Down, [52] = GameAction.Attack }) : new FxInput(room.Charge, hold, fires: room.Name.StartsWith("blast", StringComparison.Ordinal) || room.Name.StartsWith("doorcap", StringComparison.Ordinal) || room.Name.StartsWith("walk_left", StringComparison.Ordinal), room.Name.Contains("_shootonce", StringComparison.Ordinal) ? 20 : room.Name.Contains("_release", StringComparison.Ordinal) ? 100 : int.MaxValue), new ContentLibrary(Assets), new SaveFile(Path.Combine(temp, "saves"), probe.SaveSlots), options);
        AddChild(_loop);
        // Samus cannot die in a shot: a room's enemies or its lava would end her before it is taken.
        Game.Assists.TesterAssists.Of(_loop.Session).Settings.Invincible = true;
        if (room.Name.StartsWith("blastlog", StringComparison.Ordinal))
        {
            RenderingServer.FramePreDraw += () =>
            {
                foreach (Engine.Actors.Components.ActorVisual seen in Everything(_loop).OfType<Engine.Actors.Components.ActorVisual>().Where(v => Game.Effects.BlastInDepth.IsBlast(v.Picture, _loop.Session.Content)))
                    GD.Print($"[predraw] f{_frames} {System.IO.Path.GetFileName(seen.Picture)} alpha {seen.Modulate.A:0.0} picture {(seen.ShownPicture is null ? "none" : "shown")} visible {seen.IsVisibleInTree()}");
            };
        }
        if (room.Name.StartsWith("charge", StringComparison.Ordinal) || room.Name.Contains("_equip", StringComparison.Ordinal))
            Game.Assists.TesterAssists.GrantEquipment(_loop.Session);
        _loop.FitToWindow();
    }

    public override void _Process(double delta)
    {
        try
        {
            if (_loop is null)
                return;
            if (Rooms[_index].Name.StartsWith("parlor_hard", StringComparison.Ordinal))
            {
                foreach (PointLight2D lamp in Everything(_loop).OfType<PointLight2D>().Where(l => l.Name == "Beam"))
                {
                    (lamp.ShadowFilter, lamp.ShadowFilterSmooth) = (Light2D.ShadowFilterEnum.None, 0);
                    if (_frames == 1)
                    {
                        Vector2 at = lamp.GlobalPosition;
                        var test = new LightOccluder2D { Occluder = new OccluderPolygon2D { Polygon = [at + new Vector2(20, -6), at + new Vector2(24, -6), at + new Vector2(24, 2), at + new Vector2(20, 2)] } };
                        lamp.GetParent().GetParent().AddChild(test);
                        test.GlobalPosition = Vector2.Zero;
                        var plain = new PointLight2D { Texture = Engine.World.LightPictures.Round, TextureScale = 0.3f, Energy = 3, Color = Colors.Red, ShadowEnabled = true };
                        lamp.GetParent().GetParent().AddChild(plain);
                        plain.GlobalPosition = at + new Vector2(0, 40);
                        var test2 = new LightOccluder2D { Occluder = new OccluderPolygon2D { Polygon = [at + new Vector2(20, 34), at + new Vector2(24, 34), at + new Vector2(24, 46), at + new Vector2(20, 46)] } };
                        lamp.GetParent().GetParent().AddChild(test2);
                        test2.GlobalPosition = Vector2.Zero;
                        GD.Print($"[test] occluder parent {test.GetParent().Name} lamp parent {lamp.GetParent().Name}/{lamp.GetParent().GetParent().Name}");
                    }
                }
            }

            // One-offs of 2026-12-04's round: X-ray selected at the third update ("_xray"); Phantoon dealt its fatal hit
            // at the 250th ("_killph"); a Fireflea killed every fifty updates from the 50th, the room's dark printed ("_killff").
            string round = Rooms[_index].Name;
            if (round.Contains("_tapfire", StringComparison.Ordinal) && _frames == 3 && Everything(_loop).OfType<Game.Samus>().FirstOrDefault() is { } armed)
                armed.Select(Game.Data.Amounts.Missiles);
            if (round.Contains("_kraideye", StringComparison.Ordinal) && _frames % 5 == 0)
            {
                const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                var eyes = Everything(_loop).OfType<Game.Enemies.EyeDoorEye>().ToList();
                foreach (var eye in eyes)
                    GD.Print($"[eye] f{_frames} {eye.Name} doing {typeof(Game.Enemies.EyeDoorEye).GetField("_doing", Inside)!.GetValue(eye)} hits {typeof(Game.Enemies.EyeDoorEye).GetField("_hits", Inside)!.GetValue(eye)} lid {typeof(Game.Enemies.EyeDoorEye).GetField("_lidUp", Inside)!.GetValue(eye)} destroyed {eye.IsDestroyed} visible {eye.IsVisibleInTree()} intree {eye.IsInsideTree()} picture {eye.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().FirstOrDefault()?.ShownPicture?.ResourcePath} shown {eye.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().FirstOrDefault()?.IsVisibleInTree()} fact {_loop.Session.Progress.Has(eye.DestroyedFact)}");
                if (eyes.Count == 0)
                    GD.Print($"[eye] f{_frames} none");
                if (_frames % 40 == 0)
                {
                    foreach (var cap in Everything(_loop).OfType<Engine.World.Objects.Barrier>())
                        GD.Print($"[cap] f{_frames} {cap.Name} at {cap.Position} open {cap.IsOpen} sealed {cap.IsSealed} look {typeof(Engine.World.Objects.Barrier).GetField("_showingName", Inside)!.GetValue(cap)} plain {typeof(Engine.World.Objects.Barrier).GetField("_plain", Inside)!.GetValue(cap)}");
                    foreach (var fx in Everything(_loop).OfType<Engine.Actors.Effect>())
                    {
                        var tl = typeof(Engine.Actors.Effect).GetField("_timeline", Inside)!.GetValue(fx);
                        var pl = typeof(Engine.Actors.Effect).GetField("_player", Inside)!.GetValue(fx);
                        GD.Print($"[fx] f{_frames} {fx.Name} at {fx.Position} standsFor {typeof(Engine.Actors.Effect).GetField("_standsFor", Inside)!.GetValue(fx)} holds {fx.HoldsPlace} visual {fx.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().FirstOrDefault()?.ShownPicture?.GetSize()} shown {fx.IsVisibleInTree()}");
                        if (_frames == 480 && fx.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().FirstOrDefault()?.ShownPicture is { } tex)
                            tex.GetImage().SavePng($"C:/Users/Service Account/Videos/ticket-shots/looks/t4655_fx_{fx.Name}.png");
                    }
                    foreach (var shown in Everything(_loop).OfType<Engine.Actors.Components.ActorVisual>())
                        if (shown.IsVisibleInTree() && shown.ShownPicture is { } pic && shown.GetParent() is Node2D owner && !(owner is Game.Samus) && !pic.ResourcePath.Contains("hud", StringComparison.Ordinal))
                            GD.Print($"[drawn] f{_frames} {owner.Name} ({owner.GetType().Name}) {owner.GlobalPosition} {pic.ResourcePath}");
                }
            }
            if (System.Text.RegularExpressions.Regex.Match(round, "_hold([0-9]+)_") is { Success: true } holdAt && Everything(_loop).OfType<Game.Samus>().FirstOrDefault() is { } hovering)
            {
                hovering.Position = Engine.Shared.PixelPosition.FromWhole(230, int.Parse(holdAt.Groups[1].Value));
                hovering.Velocity = Engine.Shared.PixelVelocity.Zero;
            }
            if (round.Contains("_mbglass", StringComparison.Ordinal))
            {
                const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                foreach (var glass in Everything(_loop).OfType<Game.Enemies.MotherBrainGlass>())
                    if (_frames % 15 == 0)
                        GD.Print($"[glass] f{_frames} stage {typeof(Game.Enemies.MotherBrainGlass).GetField("_stage", Inside)!.GetValue(glass)} hits {typeof(Game.Enemies.MotherBrainGlass).GetField("_hits", Inside)!.GetValue(glass)} cells {string.Join(" ", glass.GetChildren().OfType<Engine.Collision.Collider>().Where(c => c.Enabled).Select(c => c.Role + ":" + c.RoomRect.Left + "," + c.RoomRect.Top))}");
                foreach (var shot in Everything(_loop).OfType<Engine.Actors.Projectile>())
                    if (shot.Side == Engine.Shared.HitSide.Player)
                        GD.Print($"[shot] f{_frames} {shot.Name} at {shot.Area.Left},{shot.Area.Top} ended {shot.HasEnded}");
            }
            if (round.Contains("_kraideye", StringComparison.Ordinal) && _frames >= 30 && _frames <= 75)
            {
                foreach (var shot in Everything(_loop).OfType<Engine.Actors.Projectile>())
                    GD.Print($"[shot] f{_frames} {shot.Name} area {shot.Area} ended {shot.HasEnded}");
                foreach (var eye in Everything(_loop).OfType<Game.Enemies.EyeDoorEye>())
                    foreach (var c in eye.GetChildren().OfType<Engine.Collision.Collider>())
                        GD.Print($"[eyebox] f{_frames} {c.Name} {c.Role} {c.RoomRect} enabled {c.Enabled}");
            }
            if (round.Contains("_xray", StringComparison.Ordinal) && _frames == 3 && Everything(_loop).OfType<Game.Samus>().FirstOrDefault() is { } scoped)
            {
                scoped.Select(Game.Data.Equipment.XrayScope);
            }
            if (round.Contains("_killph", StringComparison.Ordinal) && Everything(_loop).OfType<Game.Enemies.Phantoon>().FirstOrDefault() is { } ghost)
            {
                const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                string phase = typeof(Game.Enemies.Phantoon).GetField("_phase", Inside)!.GetValue(ghost)!.ToString()!;
                if (_frames % 25 == 0)
                    GD.Print($"[ph] f{_frames} phase {phase} flames {Everything(_loop).OfType<Game.Enemies.PhantoonFlame>().Count()}");
                if (_frames % 25 == 0 && phase is "Dissolving" or "DyingFadeOut" or "FadeInAtStart")
                {
                    var whole = Everything(ghost).OfType<Engine.Actors.Components.VisualGroup>().First();
                    string Field(string name) => typeof(Game.Enemies.Phantoon).GetField(name, Inside)?.GetValue(ghost)?.ToString() ?? "null";
                    var shiftImage = (Image?)typeof(Engine.Actors.Components.VisualGroup).GetField("_shiftImage", Inside)!.GetValue(whole);
                    GD.Print($"[wave] f{_frames} {phase} waving {Field("_waving")} shown {Field("_waveShown")} quarters {Field("_waveQuarters")} lines {Field("_waveLines")} material {whole.Material?.GetType().Name} rows {shiftImage?.GetHeight()} shift100 {shiftImage?.GetPixel(0, 100).R} shift140 {shiftImage?.GetPixel(0, 140).R} gpu {(((ImageTexture?)typeof(Engine.Actors.Components.VisualGroup).GetField("_shiftTexture", Inside)!.GetValue(whole))?.GetImage() is { } back ? back.GetFormat() + " " + back.GetPixel(0, 100).R + " " + back.GetPixel(0, 140).R : "none")} viewport {whole.GetViewportRect().Size} pos {whole.GetGlobalTransformWithCanvas().Origin}");
                }
                if (!_phantoonKilled && phase == "EyeTracks")
                {
                    _phantoonKilled = true;
                    GD.Print($"[ph] f{_frames} killed while its eye tracks");
                    typeof(Game.Enemies.Phantoon).GetMethod("DiesAtOnce", Inside)!.Invoke(ghost, [null]);
                }
            }
            if (round.Contains("_killff", StringComparison.Ordinal) && _frames % 50 == 0 && Everything(_loop).OfType<Game.Enemies.Fireflea>().FirstOrDefault(f => f.IsInsideTree() && f.Visible) is { } fly)
            {
                fly.Die();
                GD.Print($"[ff] f{_frames} killed {fly.Name}; room dark {_loop.Session.Light.RoomDark:0.00} left {_loop.Session.Light.Left:0.00}");
            }
            if (round.Contains("_killff", StringComparison.Ordinal) && _frames % 10 == 0)
                GD.Print($"[ff] f{_frames} room dark {_loop.Session.Light.RoomDark:0.00} left {_loop.Session.Light.Left:0.00}");

            if (Rooms[_index].Name == "floor_cut" && _frames > 2)
            {
                foreach (Engine.World.TurningFloor floor in Everything(_loop).OfType<Engine.World.TurningFloor>())
                {
                    floor.Visible = true;
                    floor.ZIndex = Engine.World.RoomDepth.BehindThings;
                    floor.Turn(0.6, 0.35, new Vector2(64, 64), Vector2.Zero);
                }
            }

            if (Rooms[_index].Name.StartsWith("pit_door", StringComparison.Ordinal) && _frames == 5)
                GD.Print($"[pit] samus {_loop.Session.Player.Position.X.Whole},{_loop.Session.Player.Position.Y.Whole}");

            if (Rooms[_index].Name == "floor_cut" && _frames == 2)
            {
                foreach (Engine.World.TurningFloor floor in Everything(_loop).OfType<Engine.World.TurningFloor>())
                {
                    floor.Visible = true;
                    floor.Turn(0.6, 0.35, new Vector2(64, 64), Vector2.Zero);
                    GD.Print($"[floor] {floor.Name} visible {floor.IsVisibleInTree()} transform {floor.Transform} picture {floor.Picture}");
                }
            }

            if (Rooms[_index].Name.StartsWith("eye", StringComparison.Ordinal))
            {
                foreach (Game.Objects.MorphBallEye eye in Everything(_loop).OfType<Game.Objects.MorphBallEye>())
                {
                    var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
                    Type type = typeof(Game.Objects.MorphBallEye);
                    type.GetField("_beam", flags)!.SetValue(eye, Enum.ToObject(type.GetNestedType("Beam", flags)!, 2));
                    type.GetField("_halfWidth", flags)!.SetValue(eye, 4 * 256);
                    type.GetField("_light", flags)!.SetValue(eye, 1f);
                    type.GetField("_angle", flags)!.SetValue(eye, 20);
                    type.GetMethod("ShowBeam", flags)!.Invoke(eye, null);
                }
            }

            if (Rooms[_index].Name.EndsWith("log", StringComparison.Ordinal))
            {
                Engine.Core.GameSession session = _loop.Session;
                string cells = string.Join(" ", Enumerable.Range(0, 5).Select(row => string.Concat(Enumerable.Range(0, 5).Select(column => (int)session.ScrollCells.Read(column, row)))));
                GD.Print($"[cells] {Rooms[_index].Name} {_frames} {cells}");
                GD.Print($"[fall] {Rooms[_index].Name} {_frames} upd {session.Clock.Updates} samus {session.Player.Position.X.Whole},{session.Player.Position.Y.Whole} view {session.Camera.Left},{session.Camera.Top} display {session.Shown.RectOf(session.Camera).Left},{session.Shown.RectOf(session.Camera).Top}");
            }

            // A capture named "_bdlog" prints each backdrop and colour effect of the room as it stands, every update.
            if (Rooms[_index].Name.Contains("_bdlog", StringComparison.Ordinal))
            {
                foreach (Engine.World.Backdrop backdrop in Everything(_loop).OfType<Engine.World.Backdrop>())
                    GD.Print($"[bd] {_frames} {backdrop.Name} {backdrop.GetType().Name} shown {backdrop.IsVisibleInTree()} self {backdrop.SelfModulate} z {backdrop.ZIndex} {backdrop.Picture}");
                foreach (Engine.World.ColourEffect effect in Everything(_loop).OfType<Engine.World.ColourEffect>())
                    GD.Print($"[ce] {_frames} {effect.Name} active {effect.IsActive} in {effect.IsInsideTree()}");
            }

            // A capture named "_off" is the same without the visor's light, to tell what the light alone lights.
            if (Rooms[_index].Name.EndsWith("_off", StringComparison.Ordinal))
            {
                foreach (Game.VisorLight visor in Everything(_loop).OfType<Game.VisorLight>())
                {
                    visor.ProcessMode = ProcessModeEnum.Disabled;
                    visor.Visible = false;
                }
            }

            // A capture named "_sN" softens the visor's shadows by N.
            if (System.Text.RegularExpressions.Regex.Match(Rooms[_index].Name, "_s([0-9]+)") is { Success: true } soft)
            {
                foreach (PointLight2D lamp in Everything(_loop).OfType<Game.VisorLight>().SelectMany(v => v.GetChildren().OfType<PointLight2D>()))
                    lamp.ShadowFilterSmooth = float.Parse(soft.Groups[1].Value);
            }

            string name = Rooms[_index].Name;
            // A capture named "move_down" or "move_up" moves Samus down or up Parlor's shaft, four pixels an update.
            if ((name.StartsWith("move_down", StringComparison.Ordinal) || name.StartsWith("move_up", StringComparison.Ordinal) || name.StartsWith("torizo_down", StringComparison.Ordinal)) && _frames >= 2)
            {
                Engine.Core.GameSession moving = _loop.Session;
                int y = moving.Player.Position.Y.Whole + (name.StartsWith("move_up", StringComparison.Ordinal) ? -10 : 4);
                moving.Player.Position = Engine.Shared.PixelPosition.FromWhole(name.StartsWith("torizo", StringComparison.Ordinal) ? 960 : 384, Math.Clamp(y, 150, name.StartsWith("torizo", StringComparison.Ordinal) ? 600 : 1180));
            }

            if (name.Contains("noglow"))
            {
                foreach (Engine.Actors.Components.SurfaceEmission glow in Everything(_loop).OfType<Engine.Actors.Components.SurfaceEmission>())
                {
                    glow.ProcessMode = ProcessModeEnum.Disabled;
                    glow.Visible = false;
                }
            }

            if (name.Contains("glowx"))
            {
                foreach (Game.Effects.HeatGlow glow in Everything(_loop).OfType<Game.Effects.HeatGlow>())
                    foreach (Node child in glow.GetChildren())
                    {
                        if (child is Sprite2D shine) shine.Visible = false;
                        if (child is PointLight2D lamp) { lamp.Energy = 40; lamp.Color = new Color(1, 1, 1); }
                    }
            }

            foreach (CanvasItem hidden in Everything(_loop).OfType<CanvasItem>().Where(i =>
                (name.Contains("nolight") && i is Engine.World.TerrainLight)
                || (name.Contains("nohidden") && i is Engine.World.Objects.HiddenArea)
                || (name.Contains("nosamus") && i is Game.Samus)
                || (name.Contains("nobackdrop") && i is Engine.World.Backdrop)
                || (name.Contains("noglow") && i is Engine.Actors.Components.SurfaceEmission)
                || (name.Contains("hide-") && name[(name.IndexOf("hide-", StringComparison.Ordinal) + 5)..].Split('-').Contains(i.GetType().Name))
                || (name.Contains("nofacelight") && i is PointLight2D lamp && lamp.Name == "GlowLight")
                || (name.Contains("nolight_") && i is PointLight2D shotLight && shotLight.GetParent() is Game.Effects.ShotsInDepth)))
                hidden.Visible = false;

            if ((name.StartsWith("elev", StringComparison.Ordinal) || name.StartsWith("ride", StringComparison.Ordinal)) && _frames % 20 == 0)
            {
                foreach (Engine.Actors.Components.SurfaceEmission glow in Everything(_loop).OfType<Engine.Actors.Components.SurfaceEmission>().Where(g => g.GetParent().Name.ToString().StartsWith("Elevator", StringComparison.Ordinal)))
                {
                    var light = glow.GetChildren().OfType<PointLight2D>().First();
                    var seen = glow.GetParent().GetChildren().OfType<Engine.Actors.Components.ActorVisual>().First();
                    GD.Print($"[elev] {name} f{_frames} visible {glow.Visible} light {light.Enabled} e{light.Energy} picture {seen.Picture} shown {seen.IsVisibleInTree()} modulate {glow.SelfModulate} at {glow.GetParent<Node2D>().Position} screen {seen.GetGlobalTransformWithCanvas().Origin} vz {seen.ZIndex}/{seen.ZAsRelative} parentz {glow.GetParent<Node2D>().ZIndex} vmod {seen.Modulate}/{seen.SelfModulate} samus {_loop.Session.Player.Position.X.Whole},{_loop.Session.Player.Position.Y.Whole} samusScreen {Everything(_loop).OfType<Game.Samus>().First().GetGlobalTransformWithCanvas().Origin} mode {_loop.Session.Mode.GetType().Name}");
                }
            }

            if (_frames == 30 && name.StartsWith("cathedral", StringComparison.Ordinal))
            {
                foreach (Game.Effects.HeatGlow glow in Everything(_loop).OfType<Game.Effects.HeatGlow>())
                {
                    GD.Print($"[glow] {glow.Name} visible {glow.IsVisibleInTree()} children {glow.GetChildCount()} z {glow.ZIndex}");
                    foreach (Sprite2D shine in glow.GetChildren().OfType<Sprite2D>())
                        GD.Print($"[glow]   shine {shine.Name} texture {shine.Texture?.GetSize()} global {shine.GetGlobalTransformWithCanvas().Origin} material {glow.Material} parentMat {shine.UseParentMaterial}");
                    foreach (Node child in glow.GetChildren())
                        GD.Print($"[glow]   {child.Name} {child.GetType().Name} {(child is CanvasItem c ? c.IsVisibleInTree() + " " + c.SelfModulate : "")} {(child is PointLight2D l ? l.Energy + " " + l.Enabled : "")}");
                }
                foreach (Engine.World.ColourEffect effect in Everything(_loop).OfType<Engine.World.ColourEffect>())
                    GD.Print($"[glow] effect {effect.Name} active {effect.IsActive}");
            }

            if (_frames == 20)
            {
                foreach (Engine.World.AirLight air in Everything(_loop).OfType<Engine.World.AirLight>())
                    GD.Print($"[air] {air.Name} visible {air.IsVisibleInTree()} z {air.ZIndex}/{air.ZAsRelative} mask {air.LightMask} parent {air.GetParent().Name} index {air.GetIndex(true)} canvas {air.GetGlobalTransformWithCanvas().Origin}");
                foreach (PointLight2D lamp in Everything(_loop).OfType<PointLight2D>().Where(l => l.IsVisibleInTree()))
                    GD.Print($"[lamp] {lamp.Name} of {lamp.GetParent().Name} range {lamp.RangeItemCullMask} shadow {lamp.ShadowItemCullMask} z {lamp.RangeZMin}..{lamp.RangeZMax} energy {lamp.Energy}");
            }

            // A row "_allexplored" has every cell of its room's area explored, so the map draws each cell's own fill (#4524, #4525).
            if (name.Contains("_allexplored", StringComparison.Ordinal) && _frames == 2)
            {
                string explored = Rooms[_index].Scene.Split('/')[^2];
                for (int column = 0; column < 64; column++)
                {
                    for (int row = 0; row < 32; row++)
                        _loop.Session.Progress.MarkExplored(explored, column, row);
                }
            }

            // One-off for #4520: the Parlor's depth in rock, as the light reads it, saved beside the shots.
            if (name.StartsWith("t4535_", StringComparison.Ordinal) && _frames == 60)
            {
                foreach (Engine.Actors.Components.SurfaceEmission glow in Everything(_loop).OfType<Engine.Actors.Components.SurfaceEmission>())
                    GD.Print($"[t4535] {name} {glow.GetParent().GetParent()?.Name}/{glow.GetParent().Name} glow {((ShaderMaterial)glow.Material).GetShaderParameter("glow")} darkness {_loop.Session.Light.Darkness}");
            }

            if (name.StartsWith("title_t4536x", StringComparison.Ordinal) && _frames == 30)
            {
                foreach (Node found in GetTree().Root.FindChildren("*", "PointLight2D", true, false))
                {
                    var lamp = (PointLight2D)found;
                    lamp.RangeItemCullMask = 0xFFFFF;
                    lamp.RangeLayerMin = -100;
                    lamp.RangeLayerMax = 100;
                    lamp.SetProcess(false);
                    lamp.Energy = 4;
                }
            }

            if (name.StartsWith("title_t4536", StringComparison.Ordinal) && _frames == 60)
            {
                foreach (Node found in GetTree().Root.FindChildren("*", "PointLight2D", true, false))
                {
                    var lamp = (PointLight2D)found;
                    GD.Print($"[t4537] {lamp.GetPath()} on {lamp.Enabled} vis {lamp.IsVisibleInTree()} energy {lamp.Energy} colour {lamp.Color} layers {lamp.RangeLayerMin}..{lamp.RangeLayerMax} cull {lamp.RangeItemCullMask} z {lamp.RangeZMin}..{lamp.RangeZMax} canvas {lamp.GetCanvasLayerNode()?.Layer} pos {lamp.GlobalPosition}");
                }
                foreach (Node found in GetTree().Root.FindChildren("Floor", "", true, false))
                    if (found is CanvasItem item) GD.Print($"[t4537] {item.GetPath()} mask {item.LightMask} z {item.ZIndex} material {item.Material}");
            }

            if (name.StartsWith("t4520_parlor_shaft_left", StringComparison.Ordinal) && _frames == 5)
            {
                foreach (Engine.World.Terrain terrain in Everything(_loop).OfType<Engine.World.Terrain>())
                {
                    object shadows = typeof(Engine.World.Terrain).GetField("_shadows", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(terrain)!;
                    var depth = (ImageTexture)shadows.GetType().GetProperty("Depth")!.GetValue(shadows)!;
                    string saved = System.IO.Path.Combine(Out, $"t4520_depth_{terrain.GetParent().Name}_{terrain.Name}.png");
                    Error error = depth.GetImage().SavePng(saved);
                    if (error != Error.Ok)
                        throw new InvalidOperationException($"The depth of {terrain.Name} was not saved to {saved}: {error}.");
                    GD.Print($"[4520] saved {saved}");
                }
            }

            // A row "_cap-<amount>" holds 300 more of that amount at its 10th update, so a tank is not her first (#4523, #4569).
            if (System.Text.RegularExpressions.Regex.Match(name, "_cap-([a-z_]+?)(?=_msg-|_at[0-9]|$)") is { Success: true } held && _frames == 10)
            {
                _loop.Session.Player.Inventory.SetCapacity(held.Groups[1].Value, _loop.Session.Player.Inventory.Capacity(held.Groups[1].Value) + 300);
                _loop.Session.Player.Inventory.Fill(held.Groups[1].Value);
            }

            // A row "_ceres" has a place of Ceres explored, as every game has from its start (#4521).
            if (name.Contains("_ceres", StringComparison.Ordinal) && _frames == 2)
                _loop.Session.Progress.MarkExplored("ceres", 1, 1);

            // A row "_mapped" has Crateria's map revealed and the Bombs taken: the map's tiles and both its item marks show (#3032, #3041).
            if (name.Contains("_mapped", StringComparison.Ordinal) && _frames == 2)
            {
                _loop.Session.Progress.Record("map revealed: crateria");
                _loop.Session.Progress.Record("bomb_torizo_chozo_bombs");
                _loop.Session.Progress.MarkExplored("crateria", 33, 2);
                _loop.Session.Progress.MarkExplored("crateria", 31, 2);
                _loop.Session.Progress.MarkExplored("crateria", 31, 5);
            }

            // A row "_switch" has Brinstar's map revealed and a place of it explored, for A to switch the pause map to (#3032).
            if (name.Contains("_switch", StringComparison.Ordinal) && !name.Contains("_ceresonly", StringComparison.Ordinal) && _frames == 2)
            {
                _loop.Session.Progress.Record("map revealed: brinstar");
                _loop.Session.Progress.MarkExplored("brinstar", 9, 1);
            }

            // A row "_bigammo" carries more than a hundred Super Missiles, selected, and fewer Missiles and Power Bombs than she can (#3031).
            if (name.Contains("_bigammo", StringComparison.Ordinal) && _frames == 4)
            {
                Game.Samus carrier = Everything(_loop).OfType<Game.Samus>().First();
                carrier.Inventory.SetCapacity(Game.Data.Amounts.SuperMissiles, 105);
                carrier.Inventory.Restore(Game.Data.Amounts.SuperMissiles, 103);
                carrier.Inventory.Restore(Game.Data.Amounts.Missiles, 7);
                carrier.Inventory.Restore(Game.Data.Amounts.PowerBombs, 8);
                carrier.Select(Game.Data.Amounts.SuperMissiles);
            }

            // A row "botwoonhit" keeps Samus's energy full, and hits Botwoon's head on frame 800, while it is out of its
            // hole in front of the room's things, printing its depth and whether it flashes (#4599).
            if (name.StartsWith("botwoonhit", StringComparison.Ordinal) && Everything(_loop).OfType<Game.Enemies.Botwoon>().FirstOrDefault() is { } botwoon && botwoon.GetNodeOrNull<Engine.Actors.Components.ActorVisual>("Visual") is { } head)
            {
                Game.Samus bitten = Everything(_loop).OfType<Game.Samus>().First();
                bitten.Inventory.Fill(Game.Data.Amounts.Energy);
                if (_frames == 800)
                    botwoon.TakeHit(new Engine.Shared.Hit(20, Engine.Shared.HitSide.Player, new Engine.Shared.HitKind(Game.Data.HitKinds.Missile)), botwoon.GetNode<Engine.Collision.Collider>("Hurtbox"));
                if (_frames >= 795)
                    GD.Print($"[botwoon] f{_frames} z{head.ZIndex} flash{botwoon.IsFlashing}");
            }

            // A row "_pocket" has the Wasteland's screens as the triggers into its power bomb pocket leave them (#4610).
            if (name.Contains("_pocket", StringComparison.Ordinal) && _frames == 1)
            {
                Node pocketRoom = Everything(_loop).OfType<Engine.World.Room>().First();
                pocketRoom.GetNode<Engine.World.CameraZone>("Screen0x0").Triggered("open_to_top");
                pocketRoom.GetNode<Engine.World.CameraZone>("Screen1x0").Triggered("close");
            }

            // A row "_killatN" kills the room's enemies on frame N with a beam's hit as large as any health (#4705).
            if (System.Text.RegularExpressions.Regex.Match(name, "_killat([0-9]+)") is { Success: true } killAt && _frames == int.Parse(killAt.Groups[1].Value))
            {
                foreach (Engine.Actors.Enemy killed in Everything(_loop).OfType<Engine.Actors.Enemy>().ToList())
                {
                    if (Engine.World.EntityNode.ColliderOf(killed, Engine.Collision.ColliderRole.Hurtbox) is { } hurtbox)
                        killed.TakeHit(new Engine.Shared.Hit(10000, Engine.Shared.HitSide.Player, new Engine.Shared.HitKind("beam")), hurtbox);
                }
            }

            // A row "_freeze" freezes the room's enemies on frame 2, or "_freezeatN" on frame N, Samus lent the ice beam,
            // which a freeze lasts by (#4614).
            if (name.Contains("_freeze", StringComparison.Ordinal) && _frames == (System.Text.RegularExpressions.Regex.Match(name, "_freezeat([0-9]+)") is { Success: true } freezeAt ? int.Parse(freezeAt.Groups[1].Value) : 2))
            {
                _loop.Session.Player.Inventory.Lend(Game.Data.Equipment.IceBeam);
                foreach (Engine.Actors.Enemy frozen in Everything(_loop).OfType<Engine.Actors.Enemy>())
                    frozen.BeginStatus(Engine.Actors.Enemy.Frozen, 400);
            }

            // A row "_shipsave" has a save in its slot from frame 1, as a game that reaches the ending has, and prints that
            // save's place and whether it is completed, with the mode, every hundred frames (#4619).
            if (name.Contains("_shipsave", StringComparison.Ordinal))
            {
                Engine.Core.GameSession saving = _loop.Session;
                if (_frames == 1)
                    saving.Saves.Write(saving.Slot, Engine.Core.SaveData.Capture(saving, "res://game/rooms/tourian/mother_brain_save.tscn", "AtSaveStation"));
                if (_frames % 100 == 0 && saving.Saves.Has(saving.Slot))
                {
                    Engine.Core.SaveData kept = saving.Saves.Read(saving.Slot);
                    GD.Print($"[shipsave] f{_frames} mode {saving.Mode.GetType().Name} save {kept.Room} at {kept.EntryPoint} completed {kept.Facts.Contains(Game.Data.StoryEvents.GameCompleted)}");
                }
            }

            // A row "_glitch<n>" switches the debug page's glitch beam n on (0 VAR BEAM, 1 CHAINSAW, 2 SPACETIME BEAM,
            // 3 MURDER BEAM), with the charge beam, on frame 1 (#4621, #4622, #4623).
            if (_frames == 1 && System.Text.RegularExpressions.Regex.Match(name, "_glitch([0-3])") is { Success: true } glitch)
            {
                Engine.Actors.Inventory carried = _loop.Session.Player.Inventory;
                Game.Assists.GlitchBeams.Switch(carried, Game.Assists.GlitchBeams.All[int.Parse(glitch.Groups[1].Value)].Beams, true);
                carried.Grant(Game.Data.Equipment.ChargeBeam);
            }

            // A row "_wallsup" raises the giant Metroid room's walls that hold Samus in while it drains her (#4616).
            if (name.Contains("_wallsup", StringComparison.Ordinal) && _frames == 1)
                Everything(_loop).OfType<Engine.World.Room>().First().Terrain.ApplyPatch("walls_up");

            // A row "_shellopen" opens the room's item shells on frame 2, showing the items they hold (#4607).
            if (name.Contains("_shellopen", StringComparison.Ordinal) && _frames == 2)
            {
                foreach (Engine.World.Objects.Barrier shell in Everything(_loop).OfType<Engine.World.Objects.Barrier>().Where(barrier => barrier.Name.ToString().StartsWith("ItemShell", StringComparison.Ordinal)))
                    shell.Open();
            }

            // A row "_whscrolled" has the Watering Hole's bottom screen opened to its top, as its scroll in the shaft above does.
            if (name.Contains("_whscrolled", StringComparison.Ordinal) && _frames == 2)
                _loop.Session.ScrollCells.Write(0, 2, ScreenScroll.OpenAlignedToTop);

            // A row "_laypb<n>" lays a Power Bomb where she stands on frame n.
            if (System.Text.RegularExpressions.Regex.Match(name, "_laypb([0-9]+)") is { Success: true } layPb && _frames == int.Parse(layPb.Groups[1].Value))
            {
                Game.Samus layer = Everything(_loop).OfType<Game.Samus>().First();
                _ = Glitches.Captures.LayPowerBomb(layer, layer.Position);
            }

            // A row "tubebreak" lays a Power Bomb where she stands on frame 4, and prints each change of her state.
            if (name.StartsWith("tubebreak", StringComparison.Ordinal))
            {
                Game.Samus breaker = Everything(_loop).OfType<Game.Samus>().First();
                if (_frames == 4)
                    _ = Glitches.Captures.LayPowerBomb(breaker, breaker.Position);
                string state = breaker.State is Engine.Actors.HeldState tubeHeld ? $"Held({tubeHeld.Was.GetType().Name})" : breaker.State.GetType().Name;
                if (state != _tubeBreakState)
                    GD.Print($"[tubebreak] f{_frames} {state}");
                _tubeBreakState = state;
            }

            if (name.StartsWith("grapple", StringComparison.Ordinal) && _frames == 4)
            {
                Game.Samus grappler = Everything(_loop).OfType<Game.Samus>().First();
                grappler.Inventory.Grant(Game.Data.Equipment.GrappleBeam);
                grappler.Inventory.Switch(Game.Data.Equipment.GrappleBeam, true);
                grappler.Select(Game.Data.Equipment.GrappleBeam);
            }

            if (name.StartsWith("grapple", StringComparison.Ordinal) && _frames == 12)
            {
                Game.Samus grappler = Everything(_loop).OfType<Game.Samus>().First();
                grappler.Grapple!.Fire(grappler);
            }

            if (name.StartsWith("grapple", StringComparison.Ordinal) && _frames % 3 == 0)
            {
                Game.Samus grappler = Everything(_loop).OfType<Game.Samus>().First();
                GD.Print($"[grapple] f{_frames} selected {grappler.Selected} line {grappler.Grapple?.ShownLine} children {grappler.Grapple?.GetChildCount()}");
            }

            // A row "_crocoskel" starts Crocomire's skeleton drifting back behind its wall, as after the bridge gives way.
            if (name.Contains("_crocoskel", StringComparison.Ordinal) && _frames == 2 && Everything(_loop).OfType<Game.Enemies.Crocomire>().FirstOrDefault() is { } croc)
            {
                const System.Reflection.BindingFlags Hidden = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                System.Reflection.FieldInfo dying = typeof(Game.Enemies.Crocomire).GetField("_dying", Hidden)!;
                dying.SetValue(croc, Enum.Parse(dying.FieldType, "FlowingDownRiver"));
                croc.Position = Engine.Shared.PixelPosition.FromWhole(481, 220);
                typeof(Game.Enemies.Crocomire).GetMethod("ReleaseSamusInView", Hidden)!.Invoke(croc, null);
            }
            if (name.Contains("_crocoskel", StringComparison.Ordinal) && _frames == 30 && Everything(_loop).OfType<Game.Samus>().FirstOrDefault() is { } walker)
                walker.Position = Engine.Shared.PixelPosition.FromWhole(600, walker.Position.Y.Whole);

            if (name.Contains("_crocoskel", StringComparison.Ordinal) && _frames % 10 == 0 && Everything(_loop).OfType<Game.Enemies.Crocomire>().FirstOrDefault() is { } skel && skel.GetParent() is Engine.World.Room skelRoom)
            {
                var session = skelRoom.Session;
                Vector2I corner = session.Shown.CornerOf(session.Camera);
                GD.Print($"[croc] f{_frames} dying {typeof(Game.Enemies.Crocomire).GetField("_dying", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(skel)} at {skel.Position.X.Whole},{skel.Position.Y.Whole} samus {skelRoom.Player.Position.X.Whole} corner {corner.X} displayleft {corner.X - session.Shown.Margin.X} size {session.Shown.Size.X}");
            }

            // The Charge Beam's pocket (#4199): once fallen in, Samus is set beside the statue.
            if (name.StartsWith("t4199_pocket", StringComparison.Ordinal) && _frames is 60 or 120 && Everything(_loop).OfType<Game.Samus>().FirstOrDefault() is { } inPocket)
                inPocket.Position = Engine.Shared.PixelPosition.FromWhole(_frames == 60 ? 700 : name.Contains("_passage", StringComparison.Ordinal) ? 264 : 616, _frames == 120 && name.Contains("_passage", StringComparison.Ordinal) ? 1930 : 1900);
            // A row "_where" prints where Samus stands and where the display stands every ten updates.
            if (name.Contains("_where", StringComparison.Ordinal) && _frames % 10 == 0 && Everything(_loop).OfType<Game.Samus>().FirstOrDefault() is { } where && where.GetParent() is Engine.World.Room whereRoom)
            {
                Vector2I corner = whereRoom.Session.Shown.CornerOf(whereRoom.Session.Camera);
                GD.Print($"[where] f{_frames} samus {where.Position.X.Whole},{where.Position.Y.Whole} display {corner.X - whereRoom.Session.Shown.Margin.X},{corner.Y - whereRoom.Session.Shown.Margin.Y} size {whereRoom.Session.Shown.Size}");
            }

            if (name.StartsWith("kraid_", StringComparison.Ordinal) && Everything(_loop).OfType<Game.Enemies.Kraid>().FirstOrDefault() is { } kraid)
            {
                const System.Reflection.BindingFlags Hidden = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                if (name.Contains("red", StringComparison.Ordinal) && _frames == 300)
                    kraid.Health.Take(850);
                // An eighth of its health gone, as the 100% movie's missiles do not take before it dies: it rises to its full height (#4390).
                if (name.Contains("_eighth", StringComparison.Ordinal) && _frames == 800)
                    kraid.Health.Take(130);
                // #4502: killed once grown; then its nails are counted.
                if (name.Contains("_kill", StringComparison.Ordinal) && _frames == 1150)
                    kraid.Health.Take(kraid.Health.Current - 1);
                if (name.Contains("_kill", StringComparison.Ordinal) && _frames > 1150 && !kraid.IsFinished && kraid.FindChildren("Mouth", owned: false).OfType<Engine.Collision.Collider>().FirstOrDefault() is { } mouth)
                    kraid.TakeHit(new Engine.Shared.Hit(100, Engine.Shared.HitSide.Player, new Engine.Shared.HitKind(Game.Data.HitKinds.Missile)), mouth);
                if (name.Contains("_naillog", StringComparison.Ordinal) && _frames >= 880 && _frames % 20 == 0)
                    GD.Print($"[nails] f{_frames} finished {kraid.IsFinished} nails {string.Join(" ", Everything(_loop).OfType<Game.Enemies.KraidNail>().Select(nail => nail.Name + "@" + nail.Position.X.Whole + "," + nail.Position.Y.Whole + (nail.IsDead ? "(dead)" : "")))} remains {Everything(_loop).OfType<Engine.Actors.Remains>().Count()}");
                if (name.Contains("eyeglow", StringComparison.Ordinal) && _frames == 430)
                {
                    System.Reflection.FieldInfo fight = typeof(Game.Enemies.Kraid).GetField("_fight", Hidden)!;
                    fight.SetValue(kraid, Enum.Parse(fight.FieldType, "BeginEyeGlow"));
                }
                if (name.Contains("hurt", StringComparison.Ordinal) && _frames == Rooms[_index].Frames - 3)
                {
                    typeof(Game.Enemies.Kraid).GetField("_flashStep", Hidden)!.SetValue(kraid, 0);
                    typeof(Game.Enemies.Kraid).GetField("_flashLeft", Hidden)!.SetValue(kraid, 1);
                }
                if (_frames % 4 == 0 && _frames >= 420)
                    GD.Print($"[kraid] f{_frames} eyes {string.Join(" ", kraid.EyesShown.Select(eye => eye.Now.ToHtml(false)))}");
            }

            if ((name.Contains("spit_", StringComparison.Ordinal) || name.StartsWith("bomb_", StringComparison.Ordinal)) && _frames % 3 == 0)
            {
                foreach (Engine.Actors.Projectile spat in Everything(_loop).OfType<Engine.Actors.Projectile>())
                    GD.Print($"[spit] f{_frames} {spat.Name} at {spat.Position} picture {spat.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().FirstOrDefault()?.Picture}");
            }

            if ((name.StartsWith("spark", StringComparison.Ordinal) || name.StartsWith("crystal_", StringComparison.Ordinal) || name.StartsWith("bomb_", StringComparison.Ordinal)) && _frames == 4)
                Game.Assists.TesterAssists.GrantEquipment(_loop.Session);
            if (name.StartsWith("spark", StringComparison.Ordinal) && _frames == 10)
                Everything(_loop).OfType<Game.Samus>().First().ChangeState(new Game.ShinesparkState(lifted: false));
            if (name.StartsWith("crystal_", StringComparison.Ordinal) && _frames == 10)
                Everything(_loop).OfType<Game.Samus>().First().ChangeState(new Game.CrystalFlashState());

            if (name.StartsWith("sparklog", StringComparison.Ordinal) && _frames >= 26 && _frames % 4 == 0)
            {
                foreach (Node2D thing in Everything(_loop).OfType<Node2D>().Where(n => n is Engine.Actors.Effect or Engine.Actors.Projectile or Engine.Actors.Remains))
                    GD.Print($"[spark] f{_frames} {thing.GetType().Name} {thing.Name} picture {thing.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().FirstOrDefault()?.Picture} blast {Game.Effects.BlastInDepth.IsBlast(thing.GetChildren().OfType<Engine.Actors.Components.ActorVisual>().FirstOrDefault()?.Picture ?? "-", _loop.Session.Content)}");
            }

            if (name.StartsWith("crystal_", StringComparison.Ordinal) && _frames % 10 == 0)
            {
                Game.Samus flashing = Everything(_loop).OfType<Game.Samus>().First();
                GD.Print($"[crystal] f{_frames} shade {flashing.BodyGlowShade} shines {flashing.BodyShines} tint {(flashing.BodyGlowShade is { } sh ? flashing.Colours.Tint(sh)?.ToHtml(false) : "-")} light {flashing.GetChildren(true).OfType<Game.BodyGlow>().First().GetChildren().OfType<PointLight2D>().First().Enabled} at {flashing.GetChildren(true).OfType<Game.BodyGlow>().First().GetChildren().OfType<PointLight2D>().First().GlobalPosition} samus {flashing.GlobalPosition} energy {flashing.GetChildren(true).OfType<Game.BodyGlow>().First().GetChildren().OfType<PointLight2D>().First().Energy} scale {flashing.GetChildren(true).OfType<Game.BodyGlow>().First().GetChildren().OfType<PointLight2D>().First().TextureScale}");
            }

            if (name.StartsWith("rollright", StringComparison.Ordinal) && _frames >= 30 && _frames <= 130 && _frames % 2 == 0)
            {
                Game.Samus roller = Everything(_loop).OfType<Game.Samus>().First();
                GD.Print($"[roll] {name} f{_frames} at {roller.Position.X.Whole},{roller.Position.Y.Whole} body {roller.BodyRect}");
            }

            // #4504: the ball put inside Warehouse Zeela's tunnel under the front tiles, before her bomb is laid.
            if (name.Contains("_putin", StringComparison.Ordinal) && _frames == 48 && Everything(_loop).OfType<Game.Samus>().FirstOrDefault() is { } rolled)
                rolled.Position = Engine.Shared.PixelPosition.FromWhole(168, 409);

            // #4504's before: her bombs at the depth they had, among what is launched.
            if (name.Contains("_olddepth", StringComparison.Ordinal))
                foreach (Game.Bomb laid in Everything(_loop).OfType<Game.Bomb>())
                    laid.ZIndex = Engine.World.RoomDepth.Launched;

            // #4501: the picture her spin shows on each update.
            if (name.Contains("_spinlog", StringComparison.Ordinal) && _frames >= 60)
            {
                Game.Samus spinner = Everything(_loop).OfType<Game.Samus>().First();
                string shown = Everything(_loop).OfType<Game.SamusVisual>().First().GetNode<Engine.Actors.Components.ActorVisual>("Picture").Picture;
                GD.Print($"[spinlog] f{_frames} state {spinner.State.GetType().Name} wholly {spinner.IsWhollyInLiquid} picture {System.IO.Path.GetFileName(shown)}");
            }

            // #4505: where the display stands against the room's drawn area, and where the liquid is drawn.
            if (name.Contains("_lavalog", StringComparison.Ordinal) && _frames % 10 == 0 && Everything(_loop).OfType<Game.Samus>().FirstOrDefault() is { } lavaSamus && lavaSamus.GetParent() is Engine.World.Room lavaRoom)
                GD.Print($"[lava] f{_frames} samus {lavaSamus.Position.X.Whole},{lavaSamus.Position.Y.Whole} camera {lavaRoom.Session.Camera.Left},{lavaRoom.Session.Camera.Top} display {lavaRoom.Session.Shown.RectOf(lavaRoom.Session.Camera)} drawn {lavaRoom.DrawnArea} liquid view {typeof(Engine.World.Liquid).GetField("_view", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(lavaRoom.Liquid)}");

            // #4503: knocked back from the right; the input holds the jump and left from then on, a damage boost.
            if (name.StartsWith("boost_", StringComparison.Ordinal) && _frames == 10)
                Everything(_loop).OfType<Game.Samus>().First().KnockBack(Facing.Right);
            if (name.StartsWith("boost_", StringComparison.Ordinal) && _frames >= 10 && _frames % 2 == 0)
            {
                Game.Samus booster = Everything(_loop).OfType<Game.Samus>().First();
                string shown = Everything(_loop).OfType<Game.SamusVisual>().First().GetNode<Engine.Actors.Components.ActorVisual>("Picture").Picture;
                GD.Print($"[boost] f{_frames} state {booster.State.GetType().Name} facing {booster.Facing} x {booster.Position.X.Whole} picture {System.IO.Path.GetFileName(shown)}");
            }

            if (name.StartsWith("spin", StringComparison.Ordinal) && _frames % 4 == 0)
            {
                Game.Samus spinner = Everything(_loop).OfType<Game.Samus>().First();
                GD.Print($"[spin] f{_frames} state {spinner.State.GetType().Name} inControl {spinner.State.InControl} screw {spinner.Inventory.IsOn(Game.Data.Equipment.ScrewAttack)} at {spinner.Position.X.Whole},{spinner.Position.Y.Whole}");
            }

            if ((name.StartsWith("bomb_power", StringComparison.Ordinal) || name.StartsWith("bomb_far", StringComparison.Ordinal)) && _frames == 6)
                Everything(_loop).OfType<Game.Samus>().First().Select(Game.Data.Amounts.PowerBombs);
            // A row "_lightlist" prints every light shown, where it stands and what holds it, at frame 30.
            if (name.Contains("_lightlist", StringComparison.Ordinal) && _frames == 30)
            {
                foreach (Light2D shown in Everything(_loop).OfType<Light2D>())
                {
                    if (shown.IsVisibleInTree() && shown.Enabled)
                        GD.Print($"[light] {shown.GetPath()} at {shown.GlobalPosition} colour {shown.Color} energy {shown.Energy}");
                }
            }

            // A row "_off-<node>-<node>" hides those of the room's nodes, by name, as it plays.
            if (System.Text.RegularExpressions.Regex.Match(name, "_off((?:-[A-Za-z]+)+)") is { Success: true } offs)
            {
                foreach (Node node in Everything(_loop))
                {
                    if (node is CanvasItem item && offs.Groups[1].Value.Split('-').Contains(node.Name.ToString()))
                        (item.Visible, item.ProcessMode) = (false, ProcessModeEnum.Disabled);
                }
            }

            // A row "_hide-<layer>-<layer>" hides those of the terrain's own layers, by name, as it plays.
            if (System.Text.RegularExpressions.Regex.Match(name, "_hide((?:-[A-Za-z]+)+)") is { Success: true } hides)
            {
                foreach (Engine.World.Terrain hiding in Everything(_loop).OfType<Engine.World.Terrain>())
                {
                    foreach (Node layer in hiding.GetChildren(true))
                    {
                        if (layer is CanvasItem item && hides.Groups[1].Value.Split('-').Contains(layer.Name.ToString()))
                            item.Visible = false;
                    }
                }
            }

            if (name.StartsWith("blast_missile", StringComparison.Ordinal) && _frames == 6)
                Everything(_loop).OfType<Game.Samus>().First().Select(Game.Data.Amounts.Missiles);

            if (name.StartsWith("blast_super", StringComparison.Ordinal) && _frames == 6)
                Everything(_loop).OfType<Game.Samus>().First().Select(Game.Data.Amounts.SuperMissiles);

            if (name.Contains("_faintlog", StringComparison.Ordinal) && _frames == 30)
                foreach (Engine.Actors.Components.SurfaceEmission glow in Everything(_loop).OfType<Engine.Actors.Components.SurfaceEmission>().Where(glow => glow.GetParent() is Engine.World.Objects.Item))
                    GD.Print($"[faint] {glow.GetPath()} vis {glow.Visible} tree {glow.IsVisibleInTree()} z {glow.ZIndex} rel {glow.ZAsRelative} glow {((ShaderMaterial)glow.Material).GetShaderParameter("glow")} shining {((ShaderMaterial)glow.Material).GetShaderParameter("shining")} whole {((ShaderMaterial)glow.Material).GetShaderParameter("whole")} masks {((ShaderMaterial)glow.Material).GetShaderParameter("masks")} kids " + string.Join(",", glow.GetChildren(true).OfType<CanvasItem>().Select(k => $"{k.Name}:{k.Visible}:z{k.ZIndex}:{k.ZAsRelative}")) + " visual kids " + string.Join(",", glow.GetParent().GetNode("Visual").GetChildren(true).OfType<CanvasItem>().Select(k => $"{k.Name}:{k.Visible}:z{k.ZIndex}:{k.ZAsRelative}")));

            if (name.Contains("_redlog", StringComparison.Ordinal) && _frames % 5 == 0)
                GD.Print($"[red] f{_frames} left {_loop.Session.Light.Left:0.000} shining {_loop.Session.Light.Shining.R:0.00} " + string.Join(" | ", Everything(_loop).OfType<Engine.World.BackdropRedGlow>().Select(g => $"{g.GetPath()} vis {g.IsVisibleInTree()} mod {g.SelfModulate.R:0.00} swaps {((ShaderMaterial)g.Material).GetShaderParameter("swap_count")} from {string.Join(",", ((Vector3[])((ShaderMaterial)g.Material).GetShaderParameter("swap_from")).Take((int)((ShaderMaterial)g.Material).GetShaderParameter("swap_count")).Select(v => $"{v.X*255:0}/{v.Y*255:0}/{v.Z*255:0}"))} to {string.Join(",", ((Vector3[])((ShaderMaterial)g.Material).GetShaderParameter("swap_to")).Take((int)((ShaderMaterial)g.Material).GetShaderParameter("swap_count")).Select(v => $"{v.X*255:0}/{v.Y*255:0}/{v.Z*255:0}"))}")));

            if (name.Contains("_lightlog", StringComparison.Ordinal) && (_frames == 60 || _frames == 12))
                foreach (PointLight2D lamp in Everything(_loop).OfType<PointLight2D>().Where(lamp => lamp.Enabled && lamp.IsVisibleInTree()))
                    GD.Print($"[light] {lamp.GetPath()} at {lamp.GetGlobalTransformWithCanvas().Origin} offset {lamp.Offset} colour {lamp.Color} energy {lamp.Energy:0.00} scale {lamp.TextureScale:0.00}");

            // A row "_spitleft" has Ridley launch a fireball at (60, 120) heading left at four pixels an update, on its twentieth update (#4648).
            if (name.Contains("_spitleft", StringComparison.Ordinal) && _frames == 20)
                typeof(Engine.Actors.Enemy).GetMethod("Fire", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(Everything(_loop).OfType<Game.Enemies.Ridley>().First(),
                    ["fireball", Engine.Shared.PixelPosition.FromWhole(60, 120), new Engine.Shared.PixelVelocity(Pixels.FromWhole(-4), Pixels.FromWhole(0)), false]);

            if (name.Contains("_fireballlog", StringComparison.Ordinal) && Everything(_loop).OfType<Game.Enemies.RidleyFireball>().Any())
                GD.Print($"[fireball] f{_frames} " + string.Join(" | ", Everything(_loop).OfType<Game.Enemies.RidleyFireball>().Select(f => $"{f.Position} ended {f.HasEnded}")));

            if (name.Contains("_cannonlog", StringComparison.Ordinal))
                GD.Print($"[cannon] f{_frames} samus {Everything(_loop).OfType<Game.Samus>().First().Position} " + string.Join(" | ", Everything(_loop).OfType<Game.Enemies.DraygonCannon>().Select(c => $"{c.Name} hp {c.Health.Current} {c.Playing} broken {c.IsBroken}"))
                    + " shots " + string.Join(",", Everything(_loop).OfType<Engine.Actors.Projectile>().Select(p => $"{p.GetType().Name}@{p.Position}")));

            if (name.Contains("_camlog", StringComparison.Ordinal))
                GD.Print($"[cam] f{_frames} terrain canvas {Everything(_loop).OfType<Engine.World.Terrain>().First().GetGlobalTransformWithCanvas()}");

            if (name.Contains("_shakelog", StringComparison.Ordinal))
            {
                Engine.World.Terrain shaken = Everything(_loop).OfType<Engine.World.Terrain>().First();
                GD.Print($"[shake] f{_frames} tiles {shaken.Position} thrown {shaken.Thrown} " + string.Join(" ", Everything(_loop).OfType<Engine.World.ISetInRock>().Select(set => $"{((Node)set).Name} {((Node2D)set).Position}")));
            }

            if (name.StartsWith("faceblock", StringComparison.Ordinal) && _frames == 2)
                Everything(_loop).OfType<Game.Samus>().First().Inventory.Grant(Game.Data.Equipment.MorphBall);

            if (name.Contains("solidmask", StringComparison.Ordinal) && _frames == 5)
            {
                Engine.World.Terrain terrain = Everything(_loop).OfType<Engine.World.Terrain>().First();
                bool[] solid = terrain.SolidPixels();
                var mask = Image.CreateEmpty(terrain.WidthInPixels, terrain.HeightInPixels, false, Image.Format.L8);
                for (int y = 0; y < terrain.HeightInPixels; y++)
                    for (int x = 0; x < terrain.WidthInPixels; x++)
                        mask.SetPixel(x, y, solid[y * terrain.WidthInPixels + x] ? Colors.White : Colors.Black);
                mask.SavePng(Path.Combine(Out, name + "_mask.png"));
                var lines = new List<string>();
                foreach (Engine.World.TerrainShadows shadows in Everything(_loop).OfType<Engine.World.TerrainShadows>())
                    foreach (LightOccluder2D occluder in shadows.GetChildren().OfType<LightOccluder2D>())
                        lines.Add($"{occluder.Occluder.CullMode} {shadows.Transform.Origin} " + string.Join(";", occluder.Occluder.Polygon.Select(v => $"{v.X},{v.Y}")));
                File.WriteAllLines(Path.Combine(Out, name + "_occluders.txt"), lines);
            }

            if (name.Contains("steamlog", StringComparison.Ordinal))
            {
                foreach (Game.Effects.SteamJet steam in Everything(_loop).OfType<Game.Effects.SteamJet>())
                {
                    var jet = steam.GetChildren().OfType<CpuParticles2D>().First();
                    var seen = steam.GetParent().GetChildren().OfType<Engine.Actors.Components.ActorVisual>().First();
                    if (jet.Emitting)
                        GD.Print($"[steam] f{_frames} upd {_loop.Session.Clock.Updates} {steam.GetParent().Name} picture {seen.Picture} screen {jet.GetGlobalTransformWithCanvas().Origin} dir {jet.Direction}");
                }
            }

            if (name.StartsWith("walk_left_log", StringComparison.Ordinal))
            {
                var light = _loop.Session.Light;
                string doors = string.Join(" | ", Everything(_loop).OfType<Engine.Actors.Components.SurfaceEmission>().Select(g =>
                {
                    var seen = g.GetParent().GetChildren().OfType<Engine.Actors.Components.ActorVisual>().First();
                    return $"{g.GetParent().Name} vis {g.Visible} mod {g.SelfModulate.R:0.00} dark {(g.GetParent() as Engine.Actors.Components.IDarkened)?.IsDark} pic {System.IO.Path.GetFileName(seen.Picture)} seen {seen.IsVisibleInTree()} vmod {seen.Modulate.R:0.00} canvas {seen.GetGlobalTransformWithCanvas().Origin}";
                }));
                GD.Print($"[door] f{_frames} mode {_loop.Session.Mode.GetType().Name} shining {light.Shining.R:0.00} :: {doors}");
            }

            if (name.StartsWith("face_", StringComparison.Ordinal) && _frames % 8 == 0)
            {
                foreach (PointLight2D lamp in Everything(_loop).OfType<PointLight2D>().Where(l => l.Name == "GlowLight"))
                    GD.Print($"[face] {name} f{_frames} {lamp.GetParent().Name} on {lamp.Enabled} e{lamp.Energy:0.00} colour {lamp.Color} tex {lamp.Texture?.GetSize()} at {lamp.GlobalPosition} visible {lamp.IsVisibleInTree()} mask {lamp.RangeItemCullMask}");
            }

            if (name.StartsWith("doorcap", StringComparison.Ordinal))
            {
                foreach (Engine.Actors.Components.SurfaceEmission glow in Everything(_loop).OfType<Engine.Actors.Components.SurfaceEmission>().Where(g => g.GetParent().Name.ToString().Contains("Cap", StringComparison.Ordinal)))
                {
                    var light = glow.GetChildren().OfType<PointLight2D>().First();
                    var seen = glow.GetParent().GetChildren().OfType<Engine.Actors.Components.ActorVisual>().First();
                    GD.Print($"[cap] {name} f{_frames} {glow.GetParent().Name} dark {(glow.GetParent() as Engine.Actors.Components.IDarkened)?.IsDark} pic {System.IO.Path.GetFileName(seen.Picture)} glow {glow.Visible} light {light.Enabled} at {light.Position} offset {light.Offset} map {seen.ShownEmission is not null} mirrored {seen.ShownMirrored} capAt {glow.GetParent<Node2D>().Position} visualPos {seen.Position} middle {seen.ShownMiddle} covers {(glow.GetParent().GetChildren().OfType<Engine.Actors.Components.BlocksLight>().FirstOrDefault() is { } b ? b.Covers.ToString() : "none")}");
                }
            }

            if (name.StartsWith("blastlog", StringComparison.Ordinal))
            {
                foreach (Engine.Actors.Components.ActorVisual seen in Everything(_loop).OfType<Engine.Actors.Components.ActorVisual>().Where(v => v.Picture.Contains("_explosion_", StringComparison.Ordinal) || v.Picture.StartsWith("effects/dud_shot/", StringComparison.Ordinal)))
                    GD.Print($"[blast] {name} f{_frames} {seen.GetParent().GetType().Name} pic {System.IO.Path.GetFileName(seen.Picture)} spriteAlpha {seen.Modulate.A:0.0}");
                foreach (Game.Effects.ShotsInDepth depth in Everything(_loop).OfType<Game.Effects.ShotsInDepth>())
                    foreach (PointLight2D lamp in depth.GetChildren().OfType<PointLight2D>().Where(l => l.Enabled))
                        GD.Print($"[blastlight] {name} f{_frames} at {lamp.GlobalPosition} colour {lamp.Color} energy {lamp.Energy} scale {lamp.TextureScale:0.00}");
            }

            if (name.StartsWith("spores", StringComparison.Ordinal))
            {
                Engine.Core.GameSession s2 = _loop.Session;
                // A spores row moves Samus: down the room four pixels an update after the tenth.
                if (_frames >= 10 && name.Contains("_move", StringComparison.Ordinal))
                    s2.Player.Position = Engine.Shared.PixelPosition.FromWhole(760, Math.Min(150 + (_frames - 10) * 6, 1500));
                foreach (Game.Effects.FallingSpores spores in Everything(_loop).OfType<Game.Effects.FallingSpores>())
                {
                    var field = typeof(Game.Effects.FallingSpores).GetField("_petals", BindingFlags.NonPublic | BindingFlags.Instance)!;
                    var petals = (System.Collections.IList)field.GetValue(spores)!;
                    Engine.Shared.PixelRect shownRect = s2.Shown.RectOf(s2.Camera);
                    int[] quarters = new int[4];
                    int inView = 0;
                    foreach (object petal in petals)
                    {
                        Vector2 at = (Vector2)petal.GetType().GetField("At")!.GetValue(petal)!;
                        if (at.X < shownRect.Left || at.X >= shownRect.Right || at.Y < shownRect.Top || at.Y >= shownRect.Bottom)
                            continue;
                        inView++;
                        quarters[Math.Clamp((int)((at.Y - shownRect.Top) / shownRect.Height * 4), 0, 3)]++;
                    }
                    if (_frames % 6 == 0)
                        GD.Print($"[spores] {name} f{_frames} view {shownRect.Left},{shownRect.Top} petals {petals.Count} inView {inView} quarters {string.Join("/", quarters)}");
                }
            }

            if (name.StartsWith("landing_map", StringComparison.Ordinal) && _frames == 20)
            {
                foreach (Engine.World.AirLight air in Everything(_loop).OfType<Engine.World.AirLight>())
                {
                    var look = (ShaderMaterial)air.Material;
                    Node2D roomNode = (Node2D)air.GetParent().GetParent();
                    Transform2D shownT = air.GetViewport().GetFinalTransform() * air.GetCanvasTransform() * air.GetGlobalTransform();
                    var depthImage = ((Texture2D)look.GetShaderParameter("depth")).GetImage();
                    for (int y = 560; y <= 640; y += 8)
                        GD.Print($"[depthrow] y{y} " + string.Join(" ", Enumerable.Range(0, 12).Select(c => (int)(depthImage.GetPixel(8 + c * 16, y).R * 255))));
                    GD.Print($"[map] shown_at {look.GetShaderParameter("shown_at")} scale {look.GetShaderParameter("shown_scale")} display {look.GetShaderParameter("display_size")} window {air.GetWindow().Size} viewportRect {air.GetViewport().GetVisibleRect()} final {air.GetViewport().GetFinalTransform()} canvas {air.GetCanvasTransform()} airGlobal {air.GetGlobalTransform().Origin} terrainPos {((Node2D)air.GetParent()).Position} room {roomNode.Name} roomWithCanvas {roomNode.GetGlobalTransformWithCanvas().Origin}");
                }
            }

            if (name.Contains("_gtlog", StringComparison.Ordinal) && _frames % 100 == 0)
            {
                foreach (Game.Enemies.Torizo torizo in Everything(_loop).OfType<Game.Enemies.Torizo>())
                    GD.Print($"[gt] f{_frames} torizo {torizo.Position.X.Whole},{torizo.Position.Y.Whole} visible {torizo.Visible} samus {_loop.Session.Player.Position.X.Whole},{_loop.Session.Player.Position.Y.Whole} energy {_loop.Session.Player.GetType().Name}");
            }

            // A row "_neartorizo" has Samus set beside the Torizo, at his height, on its 120th update: on the floor he fights on.
            if (name.Contains("_neartorizo", StringComparison.Ordinal) && _frames == 120)
            {
                foreach (Game.Enemies.Torizo torizo in Everything(_loop).OfType<Game.Enemies.Torizo>().Take(1))
                    _loop.Session.Player.Position = Engine.Shared.PixelPosition.FromWhole(torizo.Position.X.Whole - 70, torizo.Position.Y.Whole);
            }

            // A row "_mbbomb" has one of Mother Brain's bombs, with seven flames each way, thrown by her from where her head
            // throws them on its second update, as her second phase does: it bounces, bursts and sends its fire along the floor.
            if (name.Contains("_mbbomb", StringComparison.Ordinal) && _frames == 2)
            {
                Engine.World.Room bombRoom = Everything(_loop).OfType<Engine.World.Room>().First();
                var motherBrain = new MotherBrainValues();
                bombRoom.Content.ReadData("bosses/mother_brain.json", motherBrain.Deserialize);
                Engine.Actors.ShotType bombType = Engine.Actors.ShotType.From(
                    motherBrain.Shots?["bomb"] ?? throw new InvalidOperationException("Mother Brain's data gives her no bomb."), bombRoom.Content);
                var bomb = (Game.Enemies.MotherBrainBomb)bombType.Launch(Engine.Shared.PixelPosition.FromWhole(72, 120), new Engine.Shared.PixelVelocity(Pixels.FromNumber(0.875), Pixels.FromWhole(1)), Engine.Shared.HitSide.Enemies, Everything(_loop).OfType<Game.Enemies.MotherBrain>().First(), null);
                if (!bombRoom.Spawn(bomb))
                    throw new InvalidOperationException("The room had no place free for the bomb.");
                bomb.Flames = 7;
            }

            // A row "_mbbomb" saves a shot on each of the six updates after her bomb's fire first shows, as the burst
            // comes at no set update.
            if (name.Contains("_mbbomb", StringComparison.Ordinal))
            {
                if (_burstAt < 0 && Everything(_loop).OfType<Game.Enemies.RidleyFireball>().Any())
                    _burstAt = _frames;
                if (_burstAt >= 0 && _frames - _burstAt is >= 1 and <= 6)
                    SaveShot($"{name}_burst{_frames - _burstAt}");
            }

            // A row "_window<width>x<height>" makes the window that size at update 20, as ASPECT RATIO and RESOLUTION do in play.
            if (System.Text.RegularExpressions.Regex.Match(name, "_window([0-9]+)x([0-9]+)") is { Success: true } window && _frames == 20)
                GetWindow().Size = new Vector2I(int.Parse(window.Groups[1].Value), int.Parse(window.Groups[2].Value));

            // Probe for #4540: a row "_resize43" turns the window to 960x720 at update 20, as ASPECT RATIO 4X3 does in play.
            if (name.Contains("_resize43", StringComparison.Ordinal) && _frames == 20)
            {
                GetWindow().Size = new Vector2I(960, 720);
                GD.Print($"[t4540] f{_frames} window {GetWindow().Size} content {GetWindow().ContentScaleSize}");
            }
            if (name.Contains("_resize43", StringComparison.Ordinal) && _frames is 21 or 40)
                GD.Print($"[t4540] f{_frames} window {GetWindow().Size} content {GetWindow().ContentScaleSize} mode {GetWindow().ContentScaleMode} aspect {GetWindow().ContentScaleAspect}");

            // A row "_phantoondies" kills Phantoon once his eye first tracks Samus, as a fatal shot does, and saves a shot
            // every 8 updates of his death's first part from then.
            if (name.Contains("_phantoondies", StringComparison.Ordinal) && Everything(_loop).OfType<Game.Enemies.Phantoon>().FirstOrDefault() is { } phantoon)
            {
                const System.Reflection.BindingFlags Hidden = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                string phase = typeof(Game.Enemies.Phantoon).GetField("_phase", Hidden)!.GetValue(phantoon)!.ToString()!;
                if (_burstAt < 0 && phase == "EyeTracks")
                {
                    phantoon.Health.Take(phantoon.Health.Current);
                    typeof(Game.Enemies.Phantoon).GetMethod("DiesAtOnce", Hidden)!.Invoke(phantoon, [null]);
                    _burstAt = _frames;
                }
                if (_burstAt >= 0 && (_frames - _burstAt) % 8 == 4 && _frames - _burstAt < 200)
                {
                    GD.Print($"[phantoon] f{_frames} dying+{_frames - _burstAt} phase {phase}");
                    SaveShot($"{name}_dying{_frames - _burstAt:000}");
                }
            }

            // A row "_wakebomb" has the Bomb Torizo's hand taken away on its second update, as taking its item does: he wakes.
            if (name.Contains("_wakebomb", StringComparison.Ordinal) && _frames == 2)
            {
                foreach (Game.Enemies.BombTorizoHand hand in Everything(_loop).OfType<Game.Enemies.BombTorizoHand>().ToList())
                    ((Engine.World.Room)hand.GetParent()).Remove(hand);
            }

            // Every hot liquid's lamp marked where it stands, while it is on: a magenta square over it.
            foreach (PointLight2D lamp in Everything(_loop).OfType<Game.Effects.BoilingLiquid>().Where(_ => name.Contains("_lamps", StringComparison.Ordinal)).SelectMany(b => b.GetChildren().OfType<PointLight2D>()))
            {
                if (lamp.GetNodeOrNull<ColorRect>("Marker") is not { } marker)
                {
                    marker = new ColorRect { Name = "Marker", Size = new Vector2(4, 4), Position = new Vector2(-2, -2), Color = new Color(1, 0, 1), ZIndex = 4000, ZAsRelative = false, LightMask = 0 };
                    lamp.AddChild(marker);
                }

                marker.Visible = lamp.Enabled;
            }

            // A row "_opendoors" has every door cap of the room opened on its first update, nothing fired.
            if (name.Contains("_opendoors", StringComparison.Ordinal) && _frames == 1)
            {
                foreach (Engine.World.Objects.Barrier cap in Everything(_loop).OfType<Engine.World.Objects.Barrier>())
                    cap.Open();
            }

            // A row "_mblate" starts Mother Brain's seeming death, then ends her second health as that part begins.
            if (name.Contains("_mblate", StringComparison.Ordinal))
            {
                var mb = Everything(_loop).OfType<Game.Enemies.MotherBrain>().First();
                var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
                if (_frames == 2)
                {
                    foreach (var glass in Everything(_loop).OfType<Game.Enemies.MotherBrainGlass>().ToList())
                        glass.GetType().GetMethod("Vanish", flags)!.Invoke(glass, null);
                    // As the game does once her glass is gone: her turrets and Rinkas stop too (#4712, #4713).
                    typeof(Game.Enemies.MotherBrain).GetMethod("SeemToDie", flags)!.Invoke(mb, null);
                }
                string stage = typeof(Game.Enemies.MotherBrain).GetProperty("CurrentStage", flags)!.GetValue(mb)!.ToString()!;
                if (stage == "SecondPhase")
                    typeof(Game.Enemies.MotherBrain).GetProperty("HeadHealth", flags)!.SetValue(mb, 0);
                if (_frames % 30 == 0)
                    GD.Print($"[mblate] f{_frames} stage {stage} late {typeof(Game.Enemies.MotherBrain).GetProperty("LateStage", flags)?.GetValue(mb)} rainbow {typeof(Game.Enemies.MotherBrain).GetProperty("RainbowStage", flags)?.GetValue(mb)} energy {_loop.Session.Player.Inventory.Amount(Game.Data.Amounts.Energy)}");
            }

            // A row "_mbfake" starts, on its second update, Mother Brain's seeming death, and logs her stage each update.
            if (name.Contains("_mbfake", StringComparison.Ordinal))
            {
                var mb = Everything(_loop).OfType<Game.Enemies.MotherBrain>().First();
                var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
                if (_frames == 2)
                {
                    foreach (var glass in Everything(_loop).OfType<Game.Enemies.MotherBrainGlass>().ToList())
                        glass.GetType().GetMethod("Vanish", flags)!.Invoke(glass, null);
                    // As the game does once her glass is gone: her turrets and Rinkas stop too (#4712, #4713).
                    typeof(Game.Enemies.MotherBrain).GetMethod("SeemToDie", flags)!.Invoke(mb, null);
                }
                GD.Print($"[mbfake] f{_frames} stage {typeof(Game.Enemies.MotherBrain).GetProperty("CurrentStage", flags)!.GetValue(mb)} descent {typeof(Game.Enemies.MotherBrain).GetField("_descent", flags)!.GetValue(mb)} ascent {typeof(Game.Enemies.MotherBrain).GetField("_ascent", flags)!.GetValue(mb)}");
            }

            // A row "_storeshine" stores a shine in Samus on its second update.
            if (name.Contains("_storeshine", StringComparison.Ordinal) && _frames == 2)
                ((Game.Samus)_loop.Session.Player).StoreShine();

            // A row "_mbflash" starts, on its second update, the escape's red flashes Mother Brain's death starts in her room.
            if (name.Contains("_mbflash", StringComparison.Ordinal) && _frames == 2)
            {
                foreach (Engine.World.ColourEffect flash in Everything(_loop).OfType<Engine.World.ColourEffect>().Where(effect => effect.Name.ToString().Contains("RedFlashing", StringComparison.Ordinal)))
                    flash.Triggered("start");
            }

            // A row "_noflames" hides every swooper's flames each update, so what of its body glows shows alone.
            if (name.Contains("_noflames", StringComparison.Ordinal))
            {
                foreach (Game.Enemies.SwooperFlames flames in Everything(_loop).OfType<Game.Enemies.SwooperFlames>())
                    flames.Visible = false;
            }

            // A row "_hyper" gives Samus the hyper beam on its second update.
            if (name.Contains("_hyper", StringComparison.Ordinal) && _frames == 2)
                Game.DrainedState.GiveHyperBeam(_loop.Session.Player);

            // A row "_breakcannons" breaks every Draygon cannon on its second update.
            if (name.Contains("_breakcannons", StringComparison.Ordinal) && _frames == 2)
            {
                foreach (Game.Enemies.DraygonCannon cannon in Everything(_loop).OfType<Game.Enemies.DraygonCannon>())
                    typeof(Game.Enemies.DraygonCannon).GetMethod("Break", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(cannon, null);
            }

            // A row "_xray" gives Samus the X-ray scope and puts her in it on its tenth update.
            if (name.Contains("_xray", StringComparison.Ordinal) && _frames == 10)
            {
                Game.Samus looking = Everything(_loop).OfType<Game.Samus>().First();
                looking.Inventory.Grant(Game.Data.Equipment.XrayScope);
                looking.ChangeState(new Game.XrayState());
            }

            // A row "_perf" prints how long its last thirty frames took, on average, as its shot is taken.
            if (name.Contains("_perf", StringComparison.Ordinal))
            {
                ulong now = Time.GetTicksUsec();
                if (_frames <= 6 || name.Contains("_perfall", StringComparison.Ordinal))
                    GD.Print($"[perf] {name} frame {_frames} {(now - _perfLast) / 1000.0:0.0} ms");
                _perfLast = now;
                if (_frames > 0 && _frames % 30 == 0)
                {
                    GD.Print($"[perf] {name} f{_frames} {(now - _perfFrom) / 30000.0:0.00} ms a frame");
                    var on = Everything(_loop).OfType<PointLight2D>().Where(l => l.Enabled && l.IsVisibleInTree()).ToList();
                    GD.Print($"[perf] lights {on.Count} shadowed {on.Count(l => l.ShadowEnabled)} by {string.Join(" ", on.Where(l => l.ShadowEnabled).GroupBy(l => l.GetParent().GetType().Name).Select(g => g.Key + "=" + g.Count()))} occluders {Everything(_loop).OfType<LightOccluder2D>().Count(o => o.IsVisibleInTree())} by {string.Join(" ", Everything(_loop).OfType<LightOccluder2D>().Where(o => o.IsVisibleInTree()).GroupBy(o => o.GetParent().GetType().Name + "/" + o.GetParent().Name).OrderByDescending(g => g.Count()).Take(6).Select(g => g.Key + "=" + g.Count()))}");
                    _perfFrom = now;
                }
                else if (_frames == 0)
                    _perfFrom = now;
            }

            // A row "_set-<name>=<value>+<name>=<value>" sets those settings in the home layer on its first update.
            // A value's "~" stands for "/", which a file name cannot hold.
            if (System.Text.RegularExpressions.Regex.Match(name, "_set-([a-zA-Z0-9_=+.~-]+?)(?=_at|$)") is { Success: true } set && _frames == 1)
            {
                foreach (string pair in set.Groups[1].Value.Split('+'))
                    _loop.Session.Options.Settings[pair.Split('=')[0]] = pair.Split('=')[1].Replace('~', '/');
                Game.Settings.ShownSettings.Apply(_loop.Session);
            }

            // A row "_msg-<message>" asks for that message on its 20th update.
            if (System.Text.RegularExpressions.Regex.Match(name, "_msg-([a-z_]+?)(?=_set-|_at[0-9]|$)") is { Success: true } asked && _frames == 20)
                _loop.Session.RequestMessage(asked.Groups[1].Value);
            // A row "options..._optpage-<page>" turns the cartridge's options to that page (special, buttons) on its 40th update.
            if (System.Text.RegularExpressions.Regex.Match(name, "_optpage-([a-z]+)") is { Success: true } optPage && _frames == 40)
            {
                Game.Menus.OptionsMode options = Everything(_loop).OfType<Game.Menus.OptionsMode>().First();
                Type pages = typeof(Game.Menus.OptionsMode).GetNestedType("Page", BindingFlags.NonPublic)!;
                object shown = Enum.Parse(pages, optPage.Groups[1].Value, ignoreCase: true);
                typeof(Game.Menus.OptionsMode).GetMethod("Show", BindingFlags.NonPublic | BindingFlags.Instance, [pages])!.Invoke(options, [shown]);
            }

            // A row "_startseq-<Node>" starts the room's sequence of that name on its 20th update.
            if (System.Text.RegularExpressions.Regex.Match(name, "_startseq-([A-Za-z]+)") is { Success: true } sequence && _frames == 20)
            {
                (GetTree().Root.FindChild(sequence.Groups[1].Value, true, false) as Engine.World.RoomSequence
                    ?? throw new InvalidOperationException($"The room has no sequence {sequence.Groups[1].Value}.")).Start();
            }

            // A row "_escapetimer" begins Ceres's escape countdown on its 20th update, its timer showing.
            if (name.Contains("_escapetimer", StringComparison.Ordinal) && _frames == 20)
                _loop.Session.Service<Game.Escape>().Begin(Game.Escape.CeresTime);

            // A row "_ask-<message>" asks that question on its 20th update.
            if (System.Text.RegularExpressions.Regex.Match(name, "_ask-([a-z_]+?)(?=_at[0-9]|$)") is { Success: true } question && _frames == 20)
                _loop.Session.RequestQuestion(question.Groups[1].Value, _ => { });

            // A row "optionsmenu..._page<N>" opens the options menu's page N (from 1, after the first page, which lists them) on
            // its first update, its row "_row<M>" (from 1); a row "pauseopts..._page<N>" on its 180th, the options laid over
            // the pause screen by then.
            if (System.Text.RegularExpressions.Regex.Match(name, "^(optionsmenu|pauseopts)[a-z]*_page([0-9]+)(?:_row([0-9]+))?") is { Success: true } page
                && _frames == (page.Groups[1].Value == "pauseopts" ? 180 : 1))
            {
                Game.Menus.OptionsMenuMode menu = Everything(_loop).OfType<Game.Menus.OptionsMenuMode>().First();
                int row = page.Groups[3].Success ? int.Parse(page.Groups[3].Value) - 1 : 0;
                typeof(Game.Menus.OptionsMenuMode).GetMethod("ShowPage", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(menu, [int.Parse(page.Groups[2].Value), row]);
            }

            // A row "_opengate" works every gate in the room on its twentieth update, as its switch would.
            if (name.Contains("_opengate", StringComparison.Ordinal) && _frames == 20)
            {
                foreach (Game.Objects.Gate gate in Everything(_loop).OfType<Game.Objects.Gate>())
                {
                    if (gate.IsOpen)
                        gate.Close();
                    else
                        gate.Open();
                }
            }

            // A row "_drops" lays a big energy, a small energy, a missile and a power bomb before Samus on its fifth update.
            if (name.Contains("_drops", StringComparison.Ordinal) && _frames == 5)
            {
                Engine.World.Room dropRoom = Everything(_loop).OfType<Engine.World.Room>().First();
                var standing = _loop.Session.Player.Position;
                string[] kinds = ["big_energy", "small_energy", "missile", "power_bomb"];
                for (int k = 0; k < kinds.Length; k++)
                    dropRoom.Spawn(Engine.Actors.Pickup.Of(Engine.Actors.PickupType.Read(dropRoom.Content, $"pickups/{kinds[k]}.json"), standing + Engine.Shared.PixelOffset.FromWhole(30 + k * 24, -8)));
            }

            // A row "_noenemies" takes the room's enemies away on its first frame, so nothing stands in Samus's way.
            if (name.Contains("_noenemies", StringComparison.Ordinal) && _frames == 1)
            {
                foreach (Engine.Actors.Enemy enemy in Everything(_loop).OfType<Engine.Actors.Enemy>().ToList())
                    enemy.Room.Remove(enemy);
            }

            // A row "_speedbreak<N>" breaks every Speed Booster block of the room at frame N, as a boost through them would (#4739).
            if (System.Text.RegularExpressions.Regex.Match(name, "_speedbreak([0-9]+)") is { Success: true } speedBreak && _frames == int.Parse(speedBreak.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture))
            {
                Engine.World.Room broken = Everything(_loop).OfType<Engine.World.Room>().First();
                broken.Terrain.TakeHit(new Hit(1, HitSide.Player, new HitKind("speed_boost")), new PixelRect(0, 0, 4096, 4096), atOnce: true);
            }

            // A row "_fire-<EnemyClass>-<shot>" has the first enemy of that class fire that shot toward Samus every 20 frames.
            if (System.Text.RegularExpressions.Regex.Match(name, "_fire-([A-Za-z]+)-([a-z_]+)") is { Success: true } firing && _frames % 20 == 10)
            {
                foreach (Engine.Actors.Enemy shooter in Everything(_loop).OfType<Engine.Actors.Enemy>().Where(e => e.GetType().Name == firing.Groups[1].Value).OrderBy(e => Math.Abs(e.Position.X.Whole - _loop.Session.Player.Position.X.Whole) + Math.Abs(e.Position.Y.Whole - _loop.Session.Player.Position.Y.Whole)).Take(1))
                {
                    var samusAt = _loop.Session.Player.Position;
                    int across = samusAt.X.Whole < shooter.Position.X.Whole ? -2 : 2;
                    typeof(Engine.Actors.Enemy).GetMethod("Fire", BindingFlags.NonPublic | BindingFlags.Instance)!
                        .Invoke(shooter, [firing.Groups[2].Value, shooter.Position, new Engine.Shared.PixelVelocity(Pixels.FromWhole(across), Pixels.Zero), false]);
                }
            }

            // A row "_at" and frames joined by dots ("_at300.400.450") saves a shot at each of those frames as it plays,
            // named for the frame, as well as its last: one play of the scene for every frame looked at.
            _frames++;
            if (_frames < Rooms[_index].Frames && System.Text.RegularExpressions.Regex.Match(name, "_at([0-9.]+)") is { Success: true } shotsAt
                && shotsAt.Groups[1].Value.Split('.', StringSplitOptions.RemoveEmptyEntries).Contains(_frames.ToString(System.Globalization.CultureInfo.InvariantCulture)))
                SaveShot($"{name}_f{_frames}");
            // A row "_every" and a count ("_every20") saves a shot every that many frames, to find a moment (#4709).
            else if (_frames < Rooms[_index].Frames && System.Text.RegularExpressions.Regex.Match(name, "_every([0-9]+)") is { Success: true } shotsEvery
                && _frames % int.Parse(shotsEvery.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) == 0)
                SaveShot($"{name}_f{_frames:00000}");
            // A row "_from" and a frame ("_from360") saves a shot at every frame from that one on, for a video.
            else if (_frames < Rooms[_index].Frames && System.Text.RegularExpressions.Regex.Match(name, "_from([0-9]+)") is { Success: true } shotsFrom
                && _frames >= int.Parse(shotsFrom.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture))
                SaveShot($"{name}_f{_frames:00000}");
            if (_frames < Rooms[_index].Frames)
                return;

            // What is on the display as the shot is taken: every thing of the room with a picture shown within it.
            {
                var display = _loop.Session.Shown.RectOf(_loop.Session.Camera);
                var seen = Everything(_loop).OfType<Engine.Actors.Components.ActorVisual>()
                    .Where(v => v.IsVisibleInTree() && v.ShownPicture is not null && v.GetParent() is Node2D thing && thing is not Game.Samus
                        && display.Contains((int)thing.Position.X, (int)thing.Position.Y))
                    .Select(v => $"{v.GetParent().Name}:{System.IO.Path.GetFileNameWithoutExtension(v.Picture)}@{(int)((Node2D)v.GetParent()).Position.X},{(int)((Node2D)v.GetParent()).Position.Y}").Distinct();
                GD.Print($"[seen] {name} display {display.Left},{display.Top} view {_loop.Session.Camera.Left},{_loop.Session.Camera.Top} {string.Join(" ", seen)}");
            }
            foreach (Engine.World.TerrainShadows shadows in Everything(_loop).OfType<Engine.World.TerrainShadows>())
            {
                if (shadows.Depth is not { } depth)
                    continue;
                Image map = depth.GetImage();
                GD.Print($"[depth] {map.GetWidth()}x{map.GetHeight()} row 130: " + string.Join(",", Enumerable.Range(232, 24).Select(x => (int)(map.GetPixel(x, 130).R * 255))));
                foreach (Engine.World.TerrainLight lit in Everything(shadows.GetParent()).OfType<Engine.World.TerrainLight>())
                    GD.Print($"[light] {lit.Name} size {((ShaderMaterial)lit.Material).GetShaderParameter("room_size")} depth {((ShaderMaterial)lit.Material).GetShaderParameter("depth")}");
                GD.Print($"[terrain] light mask {((Node2D)shadows.GetParent()).LightMask} position {((Node2D)shadows.GetParent()).Position}");
            }

            foreach (CanvasItem item in Everything(_loop).OfType<CanvasItem>().Where(i => i.IsVisibleInTree() && (i.LightMask & 1) != 0 && i is not Light2D && i is not LightOccluder2D))
                GD.Print($"[lit] {item.GetType().Name} {item.GetPath()} z {item.ZIndex}");

            if (Rooms[_index].Name.StartsWith("escape", StringComparison.Ordinal))
            {
                GD.Print($"[escape] fact {_loop.Session.Progress.Has(Game.Data.StoryEvents.CeresRidleyEscaped)}");
                foreach (Engine.Actors.Components.ActorVisual door in Everything(_loop).OfType<Engine.Actors.Components.ActorVisual>().Where(v => v.GetParent().Name.ToString().StartsWith("CeresDoor", StringComparison.Ordinal)))
                {
                    var look = door.Material as ShaderMaterial;
                    GD.Print($"[escape] {door.GetParent().Name} picture {door.Picture} material {(look is null ? "none" : look.GetShaderParameter("swap_count").ToString())} light {door.LightMask}");
                }
            }

            if (Rooms[_index].Name.StartsWith("parlor", StringComparison.Ordinal))
            {
                foreach (PointLight2D lamp in Everything(_loop).OfType<PointLight2D>().Where(l => l.Name == "Beam"))
                    GD.Print($"[beam] enabled {lamp.Enabled} shadow {lamp.ShadowEnabled} cull {lamp.ShadowItemCullMask} range {lamp.RangeItemCullMask} at {lamp.GlobalPosition} tex {lamp.Texture?.GetSize()} scale {lamp.TextureScale} offset {lamp.Offset}");
                GD.Print($"[occ-count] {Everything(_loop).OfType<LightOccluder2D>().Count()}");
                foreach (LightOccluder2D occluder in Everything(_loop).OfType<LightOccluder2D>().Where(_ => false))
                {
                    Transform2D shownAt = occluder.GetViewport().GetFinalTransform() * occluder.GetCanvasTransform() * occluder.GetGlobalTransform();
                    if (occluder.Occluder is { } polygon)
                        GD.Print("[occ] " + occluder.GetParent().Name + " " + occluder.OccluderLightMask + " " + string.Join(";", polygon.Polygon.Select(p => { Vector2 s = shownAt * p; return $"{s.X:0},{s.Y:0}"; })));
                }
            }

            if (Rooms[_index].Name == "door_off" || (Rooms[_index].Name.StartsWith("elev", StringComparison.Ordinal) || Rooms[_index].Name.StartsWith("ride", StringComparison.Ordinal)))
            {
                foreach (Engine.Actors.Components.SurfaceEmission glow in Everything(_loop).OfType<Engine.Actors.Components.SurfaceEmission>())
                {
                    var light = glow.GetChildren().OfType<PointLight2D>().FirstOrDefault();
                    GD.Print($"[glow] {glow.GetParent().Name} visible {glow.Visible} inTree {glow.IsVisibleInTree()} z {glow.ZIndex} light {(light is null ? "none" : $"{light.Enabled} e{light.Energy} tex{light.Texture?.GetSize()} at {light.GlobalPosition} mask {light.RangeItemCullMask} visible {light.IsVisibleInTree()}")} dark {(glow.GetParent() as Engine.Actors.Components.IDarkened)?.IsDark}");
                }
            }

            SaveShot(Rooms[_index].Name);
            Next();
        }
        catch (Exception exception)
        {
            Fail(exception);
        }
    }

    /// <summary>Saves what the display shows now as the shot <paramref name="file"/>.</summary>
    private void SaveShot(string file)
    {
        Image image = GetViewport().GetTexture().GetImage();
        if (image.GetWidth() < 1000)
            image.Resize(image.GetWidth() * 4, image.GetHeight() * 4, Image.Interpolation.Nearest);
        string path = Path.Combine(Out, $"{file}.png");
        image.SavePng(path);
        GD.Print($"[shot] {path} {image.GetWidth()}x{image.GetHeight()} weather {(_loop!.Session.Weather.Raining ? "raining" : "dry")}");
    }

    private static IEnumerable<Node> Everything(Node from)
    {
        foreach (Node child in from.GetChildren(includeInternal: true))
        {
            yield return child;
            foreach (Node below in Everything(child))
                yield return below;
        }
    }

    private void Fail(Exception exception)
    {
        Console.Error.WriteLine(exception.ToString());
        GetTree().Quit(1);
    }
}
