using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Mods;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The wave of his body: what is asked for, how it stands, its update, and how far it moves a line.
/// </content>
public partial class Phantoon
{
    /// <summary>The wave asked for, which the next update only sets up: the lines one whole wave takes. Null when none waits.</summary>
    private int? _waveAsked;

    /// <summary>Whether a wave has been set up and not ended, the lines one whole wave of it takes, and its angle.</summary>
    private bool _waving;

    /// <summary>
    /// How many lines of the screen one whole wave takes, which is those of its appearing from when its values are read
    /// (<see cref="ReadValues"/>), and the wave's angle at the first of them, in 256ths of a turn, which goes on turning.
    /// </summary>
    private int _waveLines, _waveAngle;

    /// <summary>How wide the wave is to be, in quarters of a pixel: what the next update's wave is made with.</summary>
    private int _waveQuarters;

    /// <summary>The wave as it was last made: its angle at the screen's first line and its width in quarters of a pixel.</summary>
    private (int Angle, int Quarters) _waveShown;

    /// <summary>
    /// One update of the wave, before anything else of his update, as the cartridge runs it with the room's effects:
    /// a wave asked for is only set up, its angle a step short of nought; one set up turns its angle and is made
    /// anew with the width his last update left it. His body is then shown by it.
    /// </summary>
    protected virtual void StepWave()
    {
        if (_waveAsked is { } lines)
        {
            (_waveAsked, _waving, _waveLines, _waveAngle) = (null, true, lines, -1);
        }
        else if (_waving)
        {
            _waveAngle += Values.WaveTurn;
            _waveShown = (_waveAngle, _waveQuarters);
        }

        // A wave of no width is him as he lies. The wave is of the whole picture his parts make together, as the
        // cartridge moves the lines of the layer he is drawn on, whatever of him lies on them; a row it carries off
        // the screen is gone from it.
        Whole.ShiftRows(_waving && _waveShown.Quarters > 0 ? WaveShiftAt : null);
    }

    /// <summary>
    /// How far the wave moves the row of his body on a line of the screen: the cartridge's sine at the wave's angle
    /// turned on by the line's share of a whole wave, times the wave's width, what is less than a pixel dropped. The
    /// cartridge moves the layer's view, so the row moves the other way.
    /// </summary>
    /// <param name="line">The line of the screen, counted from its top.</param>
    /// <returns>How far right the row moves, in pixels; left, where less than nothing.</returns>
    protected virtual int WaveShiftAt(int line)
    {
        int angle = _waveShown.Angle + (int)Math.Floor(line * (double)Turns.PerTurn / _waveLines);
        return -(Game.Compatibility.CartridgeAngles.SignedSine(angle) * _waveShown.Quarters / (256 * 4));
    }
}
