using Engine.World.Effects;
using Engine.Content;
using Engine.Core;
using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <content>
/// The stages of the flare, as its data gives them, and the colour each part takes.
/// </content>
public sealed partial class FlareInDepth
{
    /// <summary>Which of the colours it is shown in a piece of it has.</summary>
    private enum Tone
    {
        /// <summary>The beam's colour.</summary>
        Beam,

        /// <summary>The beam's lighter colour.</summary>
        Light,

        /// <summary>White, whatever the beam.</summary>
        White,
    }

    /// <summary>The flare's glow at one stage, as its data has it (<see cref="InDepthFlareStageData"/>), its sizes in game pixels.</summary>
    /// <param name="Core">The radius of the ball at its middle.</param>
    /// <param name="Shell">The radius of the shell about the ball; none where it has no shell.</param>
    /// <param name="Straight">How far its longest spikes reach.</param>
    /// <param name="Slanted">How far its shorter spikes reach.</param>
    /// <param name="Halo">How far across its soft glow is.</param>
    /// <param name="Light">How strong its light is.</param>
    /// <param name="Centre">The colour of the ball at its middle.</param>
    /// <param name="ShellColour">The colour of its shell.</param>
    private sealed record Stage(float Core, float Shell, float Straight, float Slanted, float Halo, float Light, Tone Centre, Tone ShellColour);

    /// <summary>The colour the data names <paramref name="name"/>; a name that is none of them throws.</summary>
    /// <param name="name">"beam", "light" or "white".</param>
    private static Tone ToneNamed(string name) => name switch
    {
        "beam" => Tone.Beam,
        "light" => Tone.Light,
        "white" => Tone.White,
        _ => throw new InvalidOperationException($"The flare is told of a colour that is none of its own: \"{name}\"."),
    };

    /// <summary>The colour <paramref name="tone"/> is among <paramref name="colours"/>.</summary>
    /// <param name="tone">Which of the colours.</param>
    /// <param name="colours">The colours the flare is shown in.</param>
    private static Color Toned(Tone tone, Colours colours) => tone switch
    {
        Tone.Beam => colours.Beam,
        Tone.Light => colours.Light,
        _ => Colors.White,
    };
}
