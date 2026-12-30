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

/// <content>
/// The opening's steps: its music, its cards typed a letter at a time, and the floor moved across and drawn back.
/// </content>
public partial class TitleMode
{
    /// <summary>Asks for the opening's music, with the set it is in.</summary>
    /// <param name="opening">The opening's data, which names the music; it is not asked for where the theme plays in its place.</param>
    private void AskForMusic(TitleOpeningData opening)
    {
        Compatibility.CartridgeSounds.Of(Session).AskMusicSet(Game.Data.MusicSets.TitleSequence);
        // Where the entrance plays to its theme, the theme is the opening's music too, started as the opening goes on.
        if (!Staged.PlaysTheme)
            Session.Sounds.RequestMusic(opening.Music);
    }

    /// <summary>Begins a step of the opening; past the last of them the title fades in.</summary>
    /// <param name="step">Which of the data's steps, the first being 0.</param>
    private void Begin(int step)
    {
        TitleOpeningData opening = Data().Opening;
        List<TitleStepData> steps = opening.Steps;
        _step = step;
        _age = 0;
        ClearCard();
        TurningFloor floor = _floor ?? throw NotShown();
        if (Staged.EndsOpening(step, steps))
            return;

        if (step >= steps.Count)
        {
            // The title shows its first look on the update the drawing back ends.
            _doing = Doing.Logo;
            _hold = opening.LogoHold;
            (_logo ?? throw NotShown()).Visible = true;
            (_logoFade ?? throw NotShown()).Step();
            return;
        }

        TitleStepData now = steps[step];
        if (now.Card is not null)
        {
            // A card stands alone on the backdrop's colour.
            _doing = Doing.Card;
            _typed = 0;
            floor.Visible = false;
            return;
        }

        if (now.Pan is not null && Staged.BeginsCloseUp(step, opening))
            return;

        TitleSceneData scene = (TitleSceneData?)now.Pan ?? now.Zoom
            ?? throw new ContentException(DataFile, $"gives its opening's step {step} no card, pan or zoom.");
        _doing = now.Pan is not null ? Doing.Pan : Doing.Zoom;
        _perPixel = scene.FloorPerPixel.ToDisplay();
        _pan = new Vector2(scene.X, scene.Y);
        floor.Visible = true;
        TurnFloor();
    }

    /// <summary>Plays one update of a card: nothing at first, then its letters one after another, the last staying a while.</summary>
    /// <param name="opening">The opening's data: the card of the step under way, and how fast letters are typed and moved along.</param>
    private void StepCard(TitleOpeningData opening)
    {
        TitleCardData card = opening.Steps[_step].Card ?? throw new InvalidOperationException("The title plays a card on a step that is no card.");
        PlacedWordsData words = card.Words;
        string text = Session.Text.Get(words.Words);
        int each = opening.LetterUpdates;
        Staged.StepCard();
        int since = _age++ - Staged.OpeningUpdatesOf(card, _step);
        if (since < 0)
            return;
        if (since >= (text.Length - 1) * each + Staged.HoldUpdatesOf(card))
        {
            Begin(_step + 1);
            return;
        }

        Staged.FlickerCard();
        int typed = Math.Min(text.Length, since / each + 1);
        if (typed == _typed)
            return;
        _typed = typed;
        if (text[typed - 1] != ' ')
            Staged.LetterTyped();
        ClearCard();
        Node2D shown = _card ?? throw NotShown();
        PlaceData scroll = opening.LetterScroll;

        // The letter just typed lies at the card's place, and each typed before it is moved along once more for each
        // typed after it (#4829): the words, as far as they are typed, laid back from there.
        LetterFont font = LetterFont.Read(Session.Content, words.Lettering);
        var at = new Vector2(words.X + scroll.X * (typed - 1), words.Y + scroll.Y * (typed - 1));
        Staged.GlowCard(shown, font, text, typed, at);
        shown.AddChild(new PixelText { Name = "Words", Font = font, Text = text, VisibleCharacters = typed, Position = at });
    }

    /// <summary>How brightly the card's words show on <paramref name="update"/> of it, from none to all: mostly steady, now and then dipping.</summary>
    /// <param name="update">Counted from the card's first; it changes every third, the same each time a card is shown.</param>
    internal static float CardFlicker(int update)
    {
        uint h = (uint)(update / 3) * 2654435761u;
        h ^= h >> 15;
        double n = (h & 0xffff) / 65535.0;
        return n < 0.12 ? (float)(n / 0.12 * 0.4) : 1;
    }

    /// <summary>Plays one update of a move across the floor, which ends where its step says.</summary>
    private void StepPan()
    {
        if (Staged.StepCloseUp())
            return;

        TitlePanData pan = Data().Opening.Steps[_step].Pan ?? throw new InvalidOperationException("The title pans on a step that is no pan.");
        _pan += new Vector2((float)pan.MoveX.ToDisplay(), (float)pan.MoveY.ToDisplay());
        bool ended = pan.Ends switch
        {
            "x_below" => Mathf.FloorToInt(_pan.X) < pan.At,
            "y_at_least" => Mathf.FloorToInt(_pan.Y) >= pan.At,
            string ends => throw new ContentException(DataFile, $"ends a pan \"{ends}\", where it must be \"x_below\" or \"y_at_least\"."),
        };
        if (ended)
            Begin(_step + 1);
        else
            TurnFloor();
    }

    /// <summary>Plays one update of the floor drawing back: a little on every so many updates, and on the first such update that finds it at its own size the title begins to fade in.</summary>
    /// <param name="opening">The opening's data, whose step under way says how much the floor draws back and how often.</param>
    private void StepZoom(TitleOpeningData opening)
    {
        TitleZoomData zoom = opening.Steps[_step].Zoom ?? throw new InvalidOperationException("The title zooms on a step that is no zoom.");
        if (_age++ % zoom.Every != 0)
            return;
        if (_perPixel >= 1)
        {
            Begin(_step + 1);
            return;
        }

        _perPixel = Math.Min(1, _perPixel + zoom.GrowsBy.ToDisplay());
        TurnFloor();
    }

    /// <summary>Lays the floor as the step under way has it: only whole pixels of a move count.</summary>
    private void TurnFloor()
    {
        (_floor ?? throw NotShown()).Turn(
            0, _perPixel, Place(Data().FloorCentre), new Vector2(Mathf.FloorToInt(_pan.X), Mathf.FloorToInt(_pan.Y)));
    }

    /// <summary>Takes the letters of a card away.</summary>
    private void ClearCard()
    {
        Node2D card = _card ?? throw NotShown();
        foreach (Node letter in card.GetChildren())
        {
            card.RemoveChild(letter);
            letter.QueueFree();
        }
    }
}
