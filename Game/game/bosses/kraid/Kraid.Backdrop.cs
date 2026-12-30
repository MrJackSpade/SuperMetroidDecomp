using Engine.Actors;
using Engine.Actors.Components;
using Engine.Collision;
using Engine.Content;
using Engine.Core;
using Engine.Mods;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <content>
/// The fades of its room's backdrop as it grows, dies and is gone.
/// </content>
public partial class Kraid
{
    /// <summary>The name its room's colours are shown under as its backdrop fades.</summary>
    private const string BackdropColours = "KraidBackdrop";

    /// <summary>
    /// Its room's colours at each step of its backdrop's fades: into its colours as it grows; to black as it dies, from
    /// its colours or, killed before its room has faded into them, from the room's own; and back once it has sunk.
    /// </summary>
    private readonly List<ColourChange> _growingBackdrop = [], _dyingBackdrop = [], _dyingUngrownBackdrop = [], _sunkBackdrop = [];

    /// <summary>
    /// For each of its own four fades, in the order of their lists above, the word that has its room shown at each step of
    /// the fade, by the step's number (<see cref="ToldOfRoom"/>).
    /// </summary>
    private string[] _growingWords = [], _dyingWords = [], _dyingUngrownWords = [], _sunkWords = [];

    /// <summary>How many steps the backdrop's fade under way has taken of its own.</summary>
    private int _backdropStep;

    /// <summary>The count every gradual fade shares, by which his backdrop's fades are over.</summary>
    protected virtual Compatibility.SharedFadeCount FadeCount => _fadeCount;

    /// <summary>
    /// Takes one step of a fade of its room's backdrop by the count every fade shares, showing the room's colours as
    /// far as the fade's own steps have taken it: its first step shows the room unmoved. Once the count has passed the
    /// fade's last step the fade is done and the room keeps the colours it ends on, however few steps it took, as a
    /// door's fade sharing the count makes it. Returns whether it is done. A step of one of its own four fades is shown by
    /// what it tells of its room (<see cref="ToldOfRoom"/>), told the fade and the step's number; a fade that is none of
    /// those, which only a mod can give it, it shows on the room itself.
    /// </summary>
    /// <param name="fade">The room's colours at each step of the fade, the last those it ends on.</param>
    /// <returns>True once the fade is over.</returns>
    protected virtual bool StepBackdropFade(List<ColourChange> fade)
    {
        string[]? words = ReferenceEquals(fade, _growingBackdrop) ? _growingWords
            : ReferenceEquals(fade, _dyingBackdrop) ? _dyingWords
            : ReferenceEquals(fade, _dyingUngrownBackdrop) ? _dyingUngrownWords
            : ReferenceEquals(fade, _sunkBackdrop) ? _sunkWords
            : null;
        if (FadeCount.TakeStep(Values.BackdropFadeSteps - 1))
        {
            if (words is not null)
                this.Tell(ToldOfRoom, words[fade.Count - 1]);
            else
                Room.Recolour(BackdropColours, fade[^1]);
            _backdropStep = 0;
            return true;
        }

        if (words is not null)
            this.Tell(ToldOfRoom, words[Math.Min(_backdropStep, fade.Count - 1)]);
        else
            Room.Recolour(BackdropColours, fade[Math.Min(_backdropStep, fade.Count - 1)]);
        _backdropStep++;
        return false;
    }
}
