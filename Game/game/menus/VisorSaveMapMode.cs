using Engine.Core;
using Engine.Input;
using Engine.Looks;
using Engine.Ui;
using Godot;
using Game.Loading;

namespace Game.Menus;

/// <summary>
/// The map of where a saved game was saved as a page in the style of the HUD, with a mod's style whose look draws pages, as the
/// Visor HUD's does: what <see cref="SaveMapMode"/> shows otherwise. The planet comes up as its land in colour, the areas' maps
/// light up across it, the view closes in by itself on the area the game was saved in, and the area's map waits for an answer:
/// confirm takes the game up, the map staying up over the load (<see cref="VisorSaveMap"/>), and cancel, or a press on its words,
/// goes back to the choice of saved game, here and on the planet. Confirm on the planet has the view close in at once.
/// </summary>
public partial class VisorSaveMapMode : GameMode
{
    /// <summary>The saved game, as it lies in the session's slot.</summary>
    private readonly SaveData _save;

    /// <summary>What the save map's file says of the cartridge's screen.</summary>
    private readonly SaveMapData _data;

    /// <summary>The stage the page is first laid on, made as it was asked whether the look draws pages.</summary>
    private readonly HudStage _stage;

    /// <summary>The map; null until it is shown.</summary>
    private VisorSaveMap? _map;

    /// <summary>How many updates it has been going for, once an answer is given; less than nought before.</summary>
    private int _leaving = -1;

    /// <summary>Whether the answer took the game up.</summary>
    private bool _loads;

    /// <summary>The map of a saved game already read.</summary>
    /// <param name="save">The saved game, saved in an area the page has a place for (<see cref="VisorSaveMap.Places"/>).</param>
    /// <param name="data">What the save map's file says of the cartridge's screen.</param>
    /// <param name="stage">The stage of the page <see cref="HudPages.SaveMap"/>, in no tree yet.</param>
    internal VisorSaveMapMode(SaveData save, SaveMapData data, HudStage stage) => (_save, _data, _stage) = (save, data, stage);

    /// <inheritdoc/>
    protected override void Enter()
    {
        // The map's own layer goes on into the arrival, so the black behind it is a layer of its own.
        var behind = new ScreenLayer { Name = "Behind", Layer = 30 };
        behind.AddChild(new ScreenCover { Name = "Black", Color = Colors.Black });
        AddChild(behind);
        _map = new VisorSaveMap(Session, _save, _data);
        _map.GoTo(this, _stage);
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        VisorSaveMap map = _map ?? throw new InvalidOperationException("The map of a saved game has not been shown.");
        Session.OpenUpdate();
        if (_leaving >= 0)
        {
            map.Step(input);
            if (++_leaving < (_loads ? map.Motion.WordsOffFor : map.Motion.AllOffFor))
                return this;
            if (!_loads)
                return MainMenu.SavesOf(Session);
            Session.Options.Save();
            RemoveChild(map);
            return GameLoad.OfSlot(map);
        }

        // A display set to another shape has the map laid out anew for it.
        if (!map.Fits)
        {
            var anew = new VisorSaveMap(Session, _save, _data);
            anew.GoOnFrom(map);
            RemoveChild(map);
            map.QueueFree();
            _map = map = anew;
            map.GoTo(this);
        }

        bool confirm = input.WasPressed(GameAction.Confirm) || input.WasPressed(GameAction.Pause) || input.Pointer.Pressed;
        if (input.AsksBack || (input.Pointer.Pressed && map.GoesBackAt(input.Pointer)))
        {
            Leave(loads: false, _data.Sounds.Return);
        }
        else if (confirm && map.TakesAnswer)
        {
            Leave(loads: true, _data.Sounds.Confirm);
        }
        else if (confirm)
        {
            map.CloseIn();
        }

        map.Step(input);
        return this;

        void Leave(bool loads, string sound)
        {
            (_loads, _leaving) = (loads, 0);
            map.PowerOff(all: !loads);
            Session.Sounds.Request(sound, channel: "menu");
        }
    }
}
