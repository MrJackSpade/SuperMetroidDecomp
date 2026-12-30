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

/// <content>
/// Its hatch: its opening, its closing and its timeline.
/// </content>
public partial class Gunship
{
    /// <summary>The hatch's timeline as it plays; null for a hatch whose data names none.</summary>
    private TimelinePlayer? _pad;

    /// <summary>Its hatch opens, with its sound, <see cref="_timer"/> counting it open.</summary>
    protected virtual void OpenHatch()
    {
        ShowPad(Values.PadOpening);
        _timer = Values.HatchUpdates;
        Sound(Values.PadOpeningSound);
    }

    /// <summary>
    /// Its hatch closes, with its sound, each time: behind Samus landed (<c>$A2:A982</c>), over her going in
    /// (<c>$A2:AA8F</c>) and behind her coming out (<c>$A2:ABA0</c>).
    /// </summary>
    protected virtual void CloseHatch()
    {
        ShowPad(Values.PadClosing);
        _timer = Values.HatchUpdates;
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
