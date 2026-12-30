using Engine.Actors;
using Engine.Actors.Components;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// Its colours: those it arrives in, and its fade to black.
/// </content>
public partial class MotherBrainBaby
{
    /// <summary>Its colours as it arrives, and each step of its fade to black ("colours": "arrived" and "fade").</summary>
    private Engine.Ui.ColourChange _arrived = Engine.Ui.ColourChange.None;

    /// <summary>The changes of its colours that fade it to black, a step each, laid over those it arrived in.</summary>
    private readonly List<Engine.Ui.ColourChange> _fade = [];

    /// <summary>The step of its fade it shows, or none before its fade.</summary>
    private int? _fadeShown;

    /// <summary>Whether its colours have changed since it was last shown them.</summary>
    private bool _coloursChanged;

    /// <summary>The name its colours are shown under.</summary>
    private const string OwnColours = "Colours";

    /// <summary>Once it has sunk far enough it fades to black. Returns whether it has gone.</summary>
    /// <returns>True once it is black and gone.</returns>
    protected virtual bool FadeToBlack()
    {
        if (Position.Y.Whole < Values.FadesBelow)
            return false;
        if (--_fadeWait > 0)
            return false;
        _fadeWait = Values.FadeStepUpdates;
        if (_fadeStep < _fade.Count)
            (_fadeShown, _coloursChanged) = (_fadeStep, true);
        return ++_fadeStep > _fade.Count;
    }

    /// <summary>
    /// Shows it in the colours it arrives in, with its fade to black over them once that has begun, as soon as it
    /// shows a picture to work them out by.
    /// </summary>
    protected virtual void ShowOwnColours()
    {
        if (!_coloursChanged || Visual is not { Picture.Length: > 0 } visual)
            return;
        IReadOnlyList<ColourSwap> swaps = _arrived.On(visual);
        if (_fadeShown is { } step)
            swaps = CartridgeColours.LaidOver(swaps, _fade[step].On(visual));
        visual.Recolour(OwnColours, swaps);
        _coloursChanged = false;
    }
}
