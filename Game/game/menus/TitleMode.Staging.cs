using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;
using Game.Demos;

namespace Game.Menus;

public partial class TitleMode
{
    /// <summary>
    /// How the title is staged: this, the cartridge's, its opening's cards, moves across the lab and drawing back, the lab
    /// unlit; or lit (<see cref="LitStaging"/>). It is chosen as the title is shown, and the title plays its opening and
    /// rests through it without asking which it has.
    /// </summary>
    private class Staging
    {
        /// <summary>The title is left.</summary>
        public virtual void Leave()
        {
        }

        /// <summary>Lays what is drawn behind the larva, of <paramref name="timeline"/> and at <paramref name="baby"/>'s place.</summary>
        public virtual void LayRims(FrameTimeline timeline, TitleBabyData baby)
        {
        }

        /// <summary>Lays <paramref name="logo"/> on <paramref name="layer"/>.</summary>
        public virtual void LayLogo(ScreenLayer layer, CinematicSprite logo) => layer.AddChild(logo);

        /// <summary>Whether the title's music is the entrance's theme, in place of the opening's and the rest's own.</summary>
        public virtual bool PlaysTheme => false;

        /// <summary>The title is come back to at its rest.</summary>
        public virtual void ComeBackToRest()
        {
        }

        /// <summary>The opening has begun.</summary>
        public virtual void OpeningBegun()
        {
        }

        /// <summary>Plays an update of the lab's own, before whatever the title is doing.</summary>
        public virtual void StepLab()
        {
        }

        /// <summary>Plays an update of the entrance, <paramref name="pressed"/> where a press cuts it short; the cartridge's title has none.</summary>
        public virtual GameMode StepEntrance(bool pressed) => throw new InvalidOperationException("The cartridge's title has no entrance.");

        /// <summary>Plays an update of what happens of itself at rest.</summary>
        public virtual void StepAtRest()
        {
        }

        /// <summary>How many bars into its music the title is, which its prompt blinks on; null where it is not timed to it.</summary>
        public virtual double? Bars => null;

        /// <summary>The title begins to be left; whether the staging does something of its own before the screen darkens.</summary>
        public virtual bool BeginsLeaving() => false;

        /// <summary>Plays an update of the staging's own leaving; whether the screen's fade is still to start.</summary>
        public virtual bool PowersDown(TitleOpeningData opening) => false;

        /// <summary>A press cuts the opening short; whether the staging has done so its own way.</summary>
        public virtual bool CutsOpening() => false;

        /// <summary>Plays an update of what is drawn behind the larva.</summary>
        public virtual void StepRims()
        {
        }

        /// <summary>The larva, <paramref name="baby"/>, has reached a cry; whether it is kept quiet, its timeline begun again.</summary>
        public virtual bool QuietsBaby(CinematicSprite baby) => false;

        /// <summary>The opening is to begin its step <paramref name="step"/> of <paramref name="steps"/>; whether the staging ends the opening there.</summary>
        public virtual bool EndsOpening(int step, List<TitleStepData> steps) => false;

        /// <summary>The opening's step <paramref name="step"/> is a move across the lab; whether the staging shows something else for it.</summary>
        public virtual bool BeginsCloseUp(int step, TitleOpeningData opening) => false;

        /// <summary>An update of a card is played.</summary>
        public virtual void StepCard()
        {
        }

        /// <summary>How long <paramref name="card"/>, step <paramref name="step"/> of the opening, waits before typing.</summary>
        public virtual int OpeningUpdatesOf(TitleCardData card, int step) => card.OpeningUpdates;

        /// <summary>How long <paramref name="card"/> stays once typed.</summary>
        public virtual int HoldUpdatesOf(TitleCardData card) => card.HoldUpdates;

        /// <summary>The card's words are shown for this update.</summary>
        public virtual void FlickerCard()
        {
        }

        /// <summary>A letter that is no space is typed.</summary>
        public virtual void LetterTyped()
        {
        }

        /// <summary>The card's words, <paramref name="text"/> as far as <paramref name="typed"/>, are about to be laid on <paramref name="shown"/> at <paramref name="at"/>.</summary>
        public virtual void GlowCard(Node2D shown, LetterFont font, string text, int typed, Vector2 at)
        {
        }

        /// <summary>Whether the staging played this update of a move across the lab its own way.</summary>
        public virtual bool StepCloseUp() => false;
    }
}
