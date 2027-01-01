using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Ui;
using Engine.Values;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

public partial class Hud
{
    /// <summary>The lettering of the dark edge under <paramref name="lettering"/>, one of the strip's.</summary>
    private static string DarkOf(HudStylesData styles, string lettering) =>
        styles.Darks.TryGetValue(lettering, out string? dark) ? dark : throw new ContentException(StylesFile, $"has no dark edge of the lettering {lettering}.");

    /// <summary>The glow maps of what is written in <paramref name="lettering"/>, one of the strip's.</summary>
    private static List<string> GlowsOf(HudStylesData styles, string lettering) =>
        styles.Glows.TryGetValue(lettering, out List<string>? glows) ? glows : throw new ContentException(StylesFile, $"has no glow maps of the lettering {lettering}.");

    /// <summary>
    /// What draws the strip's pictures, words and figures for a showing of the HUD: on the strip as the cartridge has them
    /// (<see cref="OnStrip"/>), or off it, each with its edge and its glow (<see cref="OffStrip"/>). The HUD draws through it
    /// and does not ask which it has.
    /// </summary>
    private abstract class StripPen
    {
        /// <summary>The showing begins.</summary>
        public virtual void Begin()
        {
        }

        /// <summary>The strip's words are all written.</summary>
        public virtual void End()
        {
        }

        /// <summary>A part of the strip's own picture, <paramref name="part"/>, at <paramref name="at"/>.</summary>
        public abstract void Backdrop(Texture2D part, Vector2I at);

        /// <summary>One of the strip's pictures, <paramref name="picture"/>, at <paramref name="at"/>.</summary>
        public abstract void Picture(string picture, Vector2I at);

        /// <summary>The word over her energy, <paramref name="said"/>.</summary>
        public abstract void EnergyWord(string said, Vector2I at);

        /// <summary>The word on the reserves' sign, <paramref name="said"/>, in <paramref name="lettering"/>.</summary>
        public abstract void AutoWord(string lettering, string said, Vector2I at);

        /// <summary>The figures <paramref name="figures"/> of the part named <paramref name="part"/>, in <paramref name="lettering"/>.</summary>
        public abstract void Number(string part, string lettering, string figures, Vector2I at);

        /// <summary>The place of reserves that do not refill by themselves, at <paramref name="at"/>.</summary>
        public abstract void ReserveCleared(Vector2I at);

        /// <summary>The edges about the map, the strip's parts moved <paramref name="right"/>.</summary>
        public abstract void MapBorder(Vector2I right);
    }

    /// <summary>The strip as the cartridge has it: its own picture under everything, its pictures as they are, its figures and words text nodes over them.</summary>
    private sealed class OnStrip(Hud hud, ContentLibrary content, HudDrawing drawing) : StripPen
    {
        private readonly StripWords _words = hud.StripWordsIn(content);

        /// <inheritdoc/>
        public override void Begin() => _words.Begin();

        /// <inheritdoc/>
        public override void End() => _words.End();

        /// <inheritdoc/>
        public override void Backdrop(Texture2D part, Vector2I at) => drawing.Picture(part, at);

        /// <inheritdoc/>
        public override void Picture(string picture, Vector2I at) => drawing.Picture(content.LoadTexture(picture), at);

        /// <inheritdoc/>
        public override void EnergyWord(string said, Vector2I at) => _words.Write("EnergyWord", StripWords.EnergyLetters, said, at);

        /// <inheritdoc/>
        public override void AutoWord(string lettering, string said, Vector2I at) => _words.Write("Auto", lettering, said, at);

        /// <inheritdoc/>
        public override void Number(string part, string lettering, string figures, Vector2I at) => _words.Write(part, lettering, figures, at);

        /// <summary>The strip shows the place cleared.</summary>
        /// <inheritdoc/>
        public override void ReserveCleared(Vector2I at) => Picture(hud._reserveCleared, at);

        /// <summary>The strip's own picture has them.</summary>
        /// <inheritdoc/>
        public override void MapBorder(Vector2I right)
        {
        }
    }

    /// <summary>The strip's things drawn off it: the copy of each picture made for that, and words and figures of the drawing's own, each with its dark edge and its glow.</summary>
    private sealed class OffStrip(Hud hud, ContentLibrary content, HudDrawing drawing, HudStylesData styles) : StripPen
    {
        /// <summary>Nothing lies under them.</summary>
        /// <inheritdoc/>
        public override void Backdrop(Texture2D part, Vector2I at)
        {
        }

        /// <inheritdoc/>
        public override void Picture(string picture, Vector2I at)
        {
            string copy = styles.Pictures.TryGetValue(picture, out string? copied) ? copied
                : throw new ContentException(StylesFile, $"has no copy of the strip's picture {picture}.");
            drawing.EdgedPicture(content.LoadTexture(copy), at, Colors.White, glow: content.LoadMapOf(copy, "glow"));
        }

        /// <inheritdoc/>
        public override void EnergyWord(string said, Vector2I at) => Write(StripWords.EnergyLetters, said, at, GlowsOf(styles, StripWords.EnergyLetters)[0]);

        /// <summary>Its light is in the glow map of the sign it is written on.</summary>
        /// <inheritdoc/>
        public override void AutoWord(string lettering, string said, Vector2I at) => Write(lettering, said, at, glow: null);

        /// <summary>Each digit with its own glow.</summary>
        /// <inheritdoc/>
        public override void Number(string part, string lettering, string figures, Vector2I at)
        {
            List<string> glows = GlowsOf(styles, lettering);
            for (int digit = 0; digit < figures.Length; digit++)
                Write(lettering, figures[digit..(digit + 1)], at + new Vector2I(digit * DigitWidth, 0), glows[figures[digit] - '0']);
        }

        /// <inheritdoc/>
        public override void ReserveCleared(Vector2I at)
        {
        }

        /// <summary>The edges of the map the strip draws, its top and its right.</summary>
        /// <inheritdoc/>
        public override void MapBorder(Vector2I right)
        {
            Texture2D border = content.LoadTexture(styles.MapBorder.Picture);
            Vector2I at = new Vector2I(styles.MapBorder.X, styles.MapBorder.Y) + right;
            drawing.Fill(new Rect2I(at, (Vector2I)border.GetSize()), Colors.Black, edge: 1);
            drawing.Picture(border, at);
        }

        private void Write(string lettering, string said, Vector2I at, string? glow) =>
            drawing.Words(said, hud.LetteringOf(content, lettering), at, Colors.White, dark: hud.LetteringOf(content, DarkOf(styles, lettering)), glow: glow is null ? null : content.LoadTexture(glow));
    }

    /// <summary>
    /// What the style shown says of a showing of the HUD: nothing, where it is one of the game's own (<see cref="OwnStyle"/>,
    /// and the cartridge's, <see cref="ClassicStyle"/>), or what a mod's gives (<see cref="ModStyle"/>). The HUD asks it and
    /// does not ask whose the style is, or which.
    /// </summary>
    private abstract class StyleShown
    {
        /// <summary>Whether the HUD lies on the strip's black, as the cartridge's does, with nothing of it answering play.</summary>
        public abstract bool OnStrip { get; }

        /// <summary>Whether the style has a look to stage.</summary>
        public abstract bool HasLook { get; }

        /// <summary>How much further in from the display's edges the HUD is laid, in pixels, each way.</summary>
        public abstract int Inset { get; }

        /// <summary>Whether her energy and what she carries bring their own glow, their pictures' and their rectangles' (#5157).</summary>
        public abstract bool Glows { get; }

        /// <summary>Where the escape's countdown stands; null where it goes where the cartridge's does.</summary>
        public abstract LookHudCountdownData? Countdown { get; }

        /// <summary>How many times as bright as it is the HUD draws the countdown, where <paramref name="answers"/> is what of it answers play.</summary>
        public abstract float CountdownBright(HudAnswers? answers);
    }

    /// <summary>One of the game's own styles, which the HUD draws all of itself.</summary>
    private class OwnStyle : StyleShown
    {
        /// <inheritdoc/>
        public override bool OnStrip => false;

        /// <inheritdoc/>
        public override bool HasLook => false;

        /// <inheritdoc/>
        public override int Inset => 0;

        /// <inheritdoc/>
        public override bool Glows => false;

        /// <inheritdoc/>
        public override LookHudCountdownData? Countdown => null;

        /// <summary>As bright as play has it, where the HUD answers play.</summary>
        /// <inheritdoc/>
        public override float CountdownBright(HudAnswers? answers) => answers?.CountdownBright ?? 1;
    }

    /// <summary>The game's own style that is the cartridge's (<see cref="HudStyles.Classic"/>), on the strip's black.</summary>
    private sealed class ClassicStyle : OwnStyle
    {
        /// <inheritdoc/>
        public override bool OnStrip => true;
    }

    /// <summary>A mod's style, as its data <paramref name="style"/> gives it, whose look draws with the HUD. It is kept by its data file's path, and is never on the strip.</summary>
    private sealed class ModStyle(LookHudData style) : StyleShown
    {
        /// <inheritdoc/>
        public override bool OnStrip => false;

        /// <inheritdoc/>
        public override bool HasLook => true;

        /// <inheritdoc/>
        public override int Inset => style.Inset;

        /// <inheritdoc/>
        public override bool Glows => style.Glows == true;

        /// <inheritdoc/>
        public override LookHudCountdownData? Countdown => style.Countdown;

        /// <summary>As it is: the look is told how bright it is, for it to draw.</summary>
        /// <inheritdoc/>
        public override float CountdownBright(HudAnswers? answers) => 1;
    }

    /// <summary>
    /// What shows her energy and what she carries for a showing of the HUD: the strip's own tanks, figures, counts and icons
    /// (<see cref="CarriedOnStrip"/>), or the readouts, her energy's and the weapon's (<see cref="CarriedInReadout"/>). The HUD
    /// shows them through it and does not ask which it has.
    /// </summary>
    private abstract class Carried
    {
        /// <summary>Whether the weapon readout is shown, as what else is laid about it is told.</summary>
        public abstract bool InReadout { get; }

        /// <summary>How far in from the edges of <paramref name="display"/> her energy and the map are laid, across and down.</summary>
        public abstract Vector2I Inset(ShownView display);

        /// <summary>Whether a name of where she is may move on and show beside the countdown of <paramref name="escape"/>.</summary>
        public abstract bool NamesBeside(Escape escape);

        /// <summary>The icons of what she carries, the one of <paramref name="selected"/> lit, drawn with <paramref name="pen"/>, and the control over each.</summary>
        public abstract void Icons(StripPen pen, string selected);

        /// <summary>
        /// Her energy, and the counts of what she carries, drawn with <paramref name="pen"/>. Gives where what she carries lies
        /// on the display.
        /// </summary>
        /// <param name="pen">What draws the strip's things.</param>
        /// <param name="left">What her energy's places are moved by, to the display's left edge and in from it.</param>
        /// <param name="items">Where the strip's part of what she carries lies.</param>
        /// <param name="energy">How much energy she has, tanks and all.</param>
        /// <param name="shown">The value her energy shows as: what she has, or where it has got to as it rolls there.</param>
        /// <param name="tanks">How many tanks are shown.</param>
        /// <param name="armed">What is armed, and what can be.</param>
        /// <param name="steps">Whether this is the first showing of an update.</param>
        public abstract Rect2I Energy(StripPen pen, Vector2I left, Rect2I items, int energy, double shown, int tanks, Schemes.Armament armed, bool steps);

        /// <summary>Where a mod's style shows things at the top of <paramref name="display"/>, the map's part moved <paramref name="right"/>.</summary>
        public abstract Vector2I Top(ShownView display, Vector2I right);

        /// <summary>How far across her energy ends, moved <paramref name="left"/> and of <paramref name="tanks"/> tanks, where the strip's part of it is <paramref name="strip"/>.</summary>
        public abstract int EnergyEnd(Vector2I left, int tanks, Rect2I strip);

        /// <summary>The item whose icon the look of a mod's style is told is marked, of <paramref name="selected"/>; null where no icon shows.</summary>
        public abstract string? Marked(string selected);
    }

    /// <summary>Her energy and what she carries as the strip has them: its tanks and figures, its counts, and an icon for each thing she has.</summary>
    private sealed class CarriedOnStrip(Hud hud, ContentLibrary content, HudDrawing drawing, HudStylesData styles, GameSession session, Inventory inventory, int styleInset) : Carried
    {
        /// <inheritdoc/>
        public override bool InReadout => false;

        /// <summary>
        /// The strip's three parts are cut flush with each other: her energy and the map stay in the items' row, and move in only
        /// as far as the display's room beside the standard screen lets them without reaching the items.
        /// </summary>
        /// <inheritdoc/>
        public override Vector2I Inset(ShownView display) => new(Math.Clamp(display.Margin.X, 0, styleInset), 0);

        /// <summary>The countdown stands under the map, and the names go on.</summary>
        /// <inheritdoc/>
        public override bool NamesBeside(Escape escape) => true;

        /// <summary>Each she has shows, and the one selected shows lit. An icon is a control while it shows.</summary>
        /// <inheritdoc/>
        public override void Icons(StripPen pen, string selected)
        {
            foreach (Icon icon in hud._icons)
            {
                bool has = Carries((Samus)session.Player, icon);
                if (has)
                    pen.Picture(icon.Selects == selected ? icon.SelectedPicture : icon.Picture, icon.At);
                hud._iconControls[icon.Selects].Visible = has;
            }
        }

        /// <inheritdoc/>
        public override Rect2I Energy(StripPen pen, Vector2I left, Rect2I items, int energy, double shown, int tanks, Schemes.Armament armed, bool steps)
        {
            hud._readoutControl.Visible = false;
            string energyWord = session.Text.Get("hud_energy");
            pen.EnergyWord(energyWord, StripWords.EnergyAt + left);
            int from = drawing.All.Count, whole = (int)Math.Floor(shown);
            for (int tank = 0; tank < tanks; tank++)
                pen.Picture(tank < whole / Tank.Energy ? hud._tankFull : hud._tankEmpty, hud._tankPlaces[tank] + left);
            if (hud._stage is not null)
                hud._energyDrawn = new EnergyDrawn(energy, shown, tanks, left, drawing, from, drawing.All.Count, 0, null, null);
            if (shown == whole)
                DrawNumber(pen, "Energy", whole % Tank.Energy, hud._energyAt + left, 2, StripWords.Figures);
            else
                DrawTurning(whole, shown - whole, hud._energyAt + left);

            foreach (Counter counter in hud._counters)
            {
                if (inventory.Capacity(counter.Amount) > 0)
                    DrawCount(pen, $"Count_{counter.Amount}", inventory.Amount(counter.Amount), counter, StripWords.Figures);
            }

            // The most she can carry of each, over its icon, lit with it while it is selected.
            string selected = armed.Shown;
            foreach (Counter counter in hud._maxCounters)
            {
                if (inventory.Capacity(counter.Amount) <= 0)
                    continue;
                bool isSelected = counter.Amount == selected;
                DrawCount(pen, $"Most_{counter.Amount}", inventory.Capacity(counter.Amount), counter, isSelected ? StripWords.MostFiguresSelected : StripWords.MostFigures);
            }

            // Reserves that refill by themselves show their sign, full or empty; on the strip, those that do not show its
            // place cleared.
            if (inventory.Can(Abilities.AutoReserves))
            {
                bool holds = inventory.Amount(Amounts.ReserveEnergy) > 0;
                pen.Picture(holds ? hud._reserveFull : hud._reserveEmpty, hud._reserveAt + left);
                if (hud._energyDrawn is { } drawn)
                    hud._energyDrawn = drawn with { Auto = drawing.All.Count - 1 };
                // AUTO's light is in the glow map of the sign it is written on.
                string autoWord = session.Text.Get("hud_auto"), autoLetters = holds ? StripWords.AutoFullLetters : StripWords.AutoEmptyLetters;
                pen.AutoWord(autoLetters, autoWord, hud._reserveAt + StripWords.AutoAt + left);
            }
            else if (inventory.Capacity(Amounts.ReserveEnergy) > 0)
                pen.ReserveCleared(hud._reserveAt + left);

            return items;
        }

        /// <summary>Under the map, which the cartridge's countdown settles under.</summary>
        /// <inheritdoc/>
        public override Vector2I Top(ShownView display, Vector2I right) => new(Escape.SettledX + right.X, right.Y);

        /// <inheritdoc/>
        public override int EnergyEnd(Vector2I left, int tanks, Rect2I strip) => strip.End.X;

        /// <inheritdoc/>
        public override string? Marked(string selected) => selected;

        /// <summary>The two digits of her energy as each turns from the one value to the next, each with its own glow.</summary>
        private void DrawTurning(int whole, double share, Vector2I at)
        {
            string going = TwoDigits(whole), coming = TwoDigits(whole + 1);
            LetterFont figures = hud.LetteringOf(content, StripWords.Figures), dark = hud.LetteringOf(content, DarkOf(styles, StripWords.Figures));
            List<string> glows = GlowsOf(styles, StripWords.Figures);
            for (int digit = 0; digit < 2; digit++)
            {
                drawing.TurningWords(
                    going[digit..(digit + 1)], coming[digit..(digit + 1)], share, figures, at + new Vector2I(digit * DigitWidth, 0), Colors.White, dark: dark,
                    goingGlow: content.LoadTexture(glows[going[digit] - '0']), comingGlow: content.LoadTexture(glows[coming[digit] - '0']));
            }

            static string TwoDigits(int value) => (Math.Max(0, value) % Tank.Energy).ToString("00", System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>A count is drawn in its digits, or in more, as far as its most, a digit further left for each it needs.</summary>
        private static void DrawCount(StripPen pen, string part, int value, Counter counter, string lettering)
        {
            int digits = DigitsShown(value, counter.Digits, counter.MostDigits);
            DrawNumber(pen, part, value, counter.At - new Vector2I((digits - counter.Digits) * DigitWidth, 0), digits, lettering);
        }

        /// <summary>The lowest digits of a number, noughts leading, in the lettering.</summary>
        private static void DrawNumber(StripPen pen, string part, int value, Vector2I at, int digits, string lettering)
        {
            int reach = 1;
            for (int place = 0; place < digits; place++)
                reach *= 10;
            // A count drained below nought shows the digits of the word it stands for, as on the cartridge.
            string figures = ((value < 0 ? value + 65536 : value) % reach).ToString($"D{digits}", System.Globalization.CultureInfo.InvariantCulture);
            pen.Number(part, lettering, figures, at);
        }
    }

    /// <summary>Her energy in the readout's figures at the top left, and what she carries in the weapon readout at the bottom right, in place of the strip's icons and counts.</summary>
    private sealed class CarriedInReadout(Hud hud, HudDrawing drawing, ReadoutLook look, GameSession session, Player samus, int styleInset, ReadoutSize weapon) : Carried
    {
        /// <inheritdoc/>
        public override bool InReadout => true;

        /// <summary>The weapon readout leaves nothing in the middle, so the parts move in and down.</summary>
        /// <inheritdoc/>
        public override Vector2I Inset(ShownView display) => new(styleInset, styleInset);

        /// <summary>Not while the countdown has the top.</summary>
        /// <inheritdoc/>
        public override bool NamesBeside(Escape escape) => !escape.IsShown;

        /// <summary>None shows, and none is a control.</summary>
        /// <inheritdoc/>
        public override void Icons(StripPen pen, string selected)
        {
            foreach (Icon icon in hud._icons)
                hud._iconControls[icon.Selects].Visible = false;
        }

        /// <inheritdoc/>
        public override Rect2I Energy(StripPen pen, Vector2I left, Rect2I items, int energy, double shown, int tanks, Schemes.Armament armed, bool steps) =>
            hud.DrawReadouts(session, samus, drawing, look, left, styleInset, (shown, tanks), armed, weapon, steps);

        /// <summary>The display's middle, where the weapon readout leaves the strip's items' place free.</summary>
        /// <inheritdoc/>
        public override Vector2I Top(ShownView display, Vector2I right) => new(display.Size.X / 2 - display.Margin.X, right.Y);

        /// <inheritdoc/>
        public override int EnergyEnd(Vector2I left, int tanks, Rect2I strip) =>
            left.X + EnergyReadout.EndOf(look, tanks, samus.Inventory.Capacity(Amounts.ReserveEnergy) / Tank.Energy, AutoOf(session, samus.Inventory));

        /// <inheritdoc/>
        public override string? Marked(string selected) => null;
    }
}
