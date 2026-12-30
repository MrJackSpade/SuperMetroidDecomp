using Engine.Configuration;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Engine.World;
using Game.Data;
using Game.Settings;
using Godot;

namespace Game;

/// <summary>
/// The pause screen's equipment page: its lines and the selector that moves over them, switching equipment, her
/// reserves and their pouring, and her wireframe. When the page is turned to and left is the pause screen's own.
/// </summary>
/// <param name="session">The game played, whose player's inventory the page shows and switches.</param>
/// <param name="data">The pause screen's data: its equipment page and its sounds.</param>
/// <param name="playing">The play paused, whose HUD is shown anew as what she has on changes.</param>
/// <param name="drawnIn">What holds the page showing, which the equipment page is drawn in.</param>
/// <param name="gameFigures">The figures of the game so far, which the page's words may write.</param>
/// <param name="sound">Asks for one of the pause screen's sounds.</param>
internal sealed class PauseEquipment(GameSession session, PauseData data, PlayingMode playing, Node2D drawnIn,
    IReadOnlyDictionary<string, string>? gameFigures, Action<Func<PauseSoundsData, string>> sound)
{
    /// <summary>The player, whose inventory the equipment page shows and switches.</summary>
    private Player Samus => session.Player;

    /// <summary>One thing the selector can rest on: a piece of equipment, or one of the two lines of her reserves.</summary>
    /// <param name="Equipment">The equipment it switches, by name, or <see cref="ReserveMode"/> or <see cref="ReserveTransfer"/>.</param>
    /// <param name="Group">The column it is in: "beams", "suits" or "boots", or <see cref="ReserveGroup"/>.</param>
    /// <param name="Selector">Where the selector is put to rest on it, before the offset of the look it shows.</param>
    private sealed record Line(string Equipment, string Group, PlaceData Selector);

    /// <summary>
    /// What stands for equipment on the two lines of her reserves, how they refill and the line that pours them, and
    /// the column both lines are in, by which the data gives the selector's looks there.
    /// </summary>
    private const string ReserveMode = "reserve_mode", ReserveTransfer = "reserve_transfer", ReserveGroup = "reserves";

    /// <summary>The lines the equipment page shows that the selector can rest on, her reserves' first; made again each time the page is shown.</summary>
    private readonly List<Line> _controls = [];

    /// <summary>The mark on the line chosen; null while the equipment page does not show.</summary>
    private Sprite2D? _selector;

    /// <summary>The arrow from her reserves to her energy; null while the equipment page does not show.</summary>
    private Sprite2D? _reserveArrow;

    /// <summary>A switch a tap asked for on the equipment page, waiting out its flash (#4838).</summary>
    private readonly TapTake _tapTake = new();

    /// <summary>Which of its looks the selector is in, counted from none.</summary>
    private int _selectorLook;

    /// <summary>How many more updates the selector's look lasts.</summary>
    private int _selectorLeft;

    /// <summary>What the selector is on: a line's <see cref="Line.Equipment"/>, kept as the pages turn.</summary>
    private string _chosen = "";

    /// <summary>How many more updates her reserves are counted to pour for, which times the pouring's sound; null while they do not pour.</summary>
    private int? _pourLeft;

    /// <summary>
    /// Each column's equipment in the order the selector goes through it, by the column's name, and whether she owned
    /// each as the page was last shown.
    /// </summary>
    private readonly Dictionary<string, List<(string Equipment, bool Had)>> _columns = new(StringComparer.Ordinal);

    /// <summary>Whether she has the hyper beam on, so that the selector cannot be moved onto the beams.</summary>
    private bool _beamsClosed;

    /// <summary>Each group the page keeps apart names two or more of the equipment its controls switch.</summary>
    /// <param name="page">The equipment page's data, its groups and its controls.</param>
    /// <exception cref="ContentException">A group names fewer than two, or something the page has no control for.</exception>
    internal static void CheckApart(PauseEquipmentData page)
    {
        foreach (List<string> group in page.Apart)
        {
            if (group.Count < 2)
                throw new ContentException(PauseFile.Name, "keeps apart a group of fewer than two pieces of equipment.");
            if (group.FirstOrDefault(name => !page.Controls.ContainsKey(name)) is { } unknown)
                throw new ContentException(PauseFile.Name, $"keeps apart \"{unknown}\", which it has no control for.");
        }
    }

    /// <summary>The page has been taken away: the selector and the arrow of her reserves went with it.</summary>
    internal void Cleared() => (_selector, _reserveArrow) = (null, null);

    /// <summary>The selector begins again on its first look, as it does each time the page is come to.</summary>
    internal void RestartSelector() => (_selectorLook, _selectorLeft) = (0, data.Equipment.Selector.FirstUpdates);

    /// <summary>
    /// Moves on what the page shows moving, once an update: the selector's look, the arrow of her reserves, and a tank
    /// of her reserves that is nearly empty, which flickers, the page shown again each time it changes.
    /// </summary>
    internal void StepLooks()
    {
        StepSelector();
        ShowReserveArrow();

        // A tank of her reserves that is nearly empty flickers, and the page is shown again each time it changes.
        ReserveBarData bar = data.Equipment.Reserve.Bar;
        if (FlickeringSteps(bar) is not null && session.Clock.ShortUpdates % bar.FlickerUpdates == 0)
            Show();
    }

    /// <summary>Plays one update of the equipment page: the selector moves, and confirm switches or pours.</summary>
    /// <param name="input">The directions and confirm pressed on this update, and where the pointer is and whether it presses.</param>
    internal void Step(GameInput input)
    {
        if (_controls.Count == 0)
            return;
        string before = _chosen;

        // The pointer marks the thing it moves onto, as the directions move the selector there, and a press switches it
        // too, by the rules of its own column (#4627).
        (int? pointed, bool taken) = input.Pointer.Asks(LineAt(input.Pointer));
        if (pointed is { } line && _controls[line].Equipment != _chosen)
            Select(_controls[line].Equipment);

        // A tap flashes what it takes, and takes it once the flash has played (#4838).
        taken = _tapTake.Taken(taken, input.Pointer.Tapped, () => TapFlash.Over(
            _selector?.GetParent() ?? throw NotShown(), LineArea(_controls[pointed ?? throw new InvalidOperationException("A tap took no line.")])));
        // Pouring that can stop stops as the selector is anywhere but on its line, not to go on by itself there again.
        if (_chosen != ReserveTransfer && Samus.Decides(Decisions.PouringCanStop))
            _pourLeft = null;
        Line chosen = Chosen();
        bool confirm = input.WasPressed(GameAction.Confirm) || taken;
        bool changed = false;
        if (chosen.Group == ReserveGroup)
        {
            // Her reserves answer to confirm before the selector moves off them.
            changed = StepReserves(confirm, chosen);
            MoveSelector(input, Chosen());
        }
        else
        {
            // Anything else is switched after the selector has moved: a press on the update it moves switches what it
            // moved onto, by the rules of the column it came from.
            MoveSelector(input, chosen);
            if (confirm && !(chosen.Group == "beams" && _columns["beams"].All(beam => !beam.Had)))
            {
                Line target = Chosen();
                sound(sounds => sounds.Switch);
                if (target.Group != ReserveGroup)
                {
                    Switch(target.Equipment, keepsApart: chosen.Group == target.Group);
                    changed = true;
                }
            }
        }

        if (changed)
            playing.Hud?.Refresh(session, playing.Room);
        if (changed || _chosen != before)
            Show();
    }

    /// <summary>
    /// Plays one update of her reserves under the selector, and says whether anything of hers changed. On the line of
    /// how they refill, confirm changes it. On the pouring line, confirm starts the pouring, which then goes on every
    /// update the selector is there: a part of her reserves goes into her energy, with a sound every so often, until
    /// she is full or they have run out; either way they are then empty and the selector goes back to the line above.
    /// Where the pouring can stop (<see cref="Decisions.PouringCanStop"/>), a press while it pours stops it, as the
    /// selector leaving the line does. Where her reserves keep the rest
    /// (<see cref="Decisions.ReservesKeepTheRest"/>), they keep what she did not need, and the pouring
    /// ends on the update after its last, the first that gives her nothing, unless its count of updates, which starts
    /// at what they held rounded up to a whole sound's worth, ran out on that last: then it is over with the selector
    /// still on its line.
    /// </summary>
    /// <param name="confirm">Whether confirm was pressed on this update, or the pointer took the line.</param>
    /// <param name="chosen">The line of her reserves the selector is on.</param>
    private bool StepReserves(bool confirm, Line chosen)
    {
        Inventory inventory = Samus.Inventory;
        if (chosen.Equipment == ReserveMode)
        {
            if (!confirm || inventory.Capacity(Amounts.ReserveEnergy) == 0)
                return false;
            sound(sounds => sounds.Mode);
            inventory.Switch(Equipment.ReserveTank, !inventory.IsOn(Equipment.ReserveTank));
            return true;
        }

        int every = data.Sounds.PourEvery;
        if (_pourLeft is not { } left)
        {
            if (!confirm)
                return false;
            left = (inventory.Amount(Amounts.ReserveEnergy) + every - 1) / every * every;
        }
        else if (confirm && Samus.Decides(Decisions.PouringCanStop))
        {
            // A press while it pours stops it, with nothing poured on that update, and the selector goes back up.
            _pourLeft = null;
            _chosen = ReserveMode;
            return true;
        }

        if (left % every == 0)
            sound(sounds => sounds.Pour);
        _pourLeft = Math.Max(0, left - 1);

        // What is poured, and what is left where, is hers to settle; the count of updates and the selector are the screen's.
        if (((IPoursReserves)Samus).PourReserves(data.Equipment.Reserve.PourPerUpdate) == ReservePour.Poured)
        {
            // Where her reserves keep the rest, a count run out on an update that gave something leaves the pouring
            // over, with no sound and the selector kept on its line: only a press starts it again, to end on that
            // update with its sound.
            if (_pourLeft == 0 && Samus.Decides(Decisions.ReservesKeepTheRest))
                _pourLeft = null;
            return true;
        }

        _pourLeft = null;
        _chosen = ReserveMode;
        return true;
    }

    /// <summary>
    /// Moves the selector as the directions pressed send it. It goes up and down its own
    /// column, passing what she has not got; off the end of a column, or sent across, it goes where the page has that
    /// column lead: from the beams up to her reserves and right to the suits or, failing them, the boots; from the
    /// suits down to the boots and left to her reserves or the beams; from the boots up to the suits and left to the
    /// last beam or her reserves; from her reserves down to the beams and right to the suits or the boots.
    /// </summary>
    /// <param name="input">The menu's directions as they were pressed on this update; several may be.</param>
    /// <param name="chosen">The line the selector moves from.</param>
    private void MoveSelector(GameInput input, Line chosen)
    {
        bool left = input.WasAsked(GameAction.MenuLeft), right = input.WasAsked(GameAction.MenuRight);
        bool up = input.WasAsked(GameAction.MenuUp), down = input.WasAsked(GameAction.MenuDown);
        Inventory inventory = Samus.Inventory;
        if (chosen.Group == ReserveGroup)
        {
            if (right)
            {
                if (down || !SelectFrom("suits", 0, 1))
                    SelectFrom("boots", 0, 1);
            }
            else if (up)
            {
                if (chosen.Equipment != ReserveMode)
                    Select(ReserveMode);
            }
            else if (down)
            {
                // The pouring line is there only while her reserves do not refill by themselves.
                if (chosen.Equipment == ReserveTransfer || inventory.IsOn(Equipment.ReserveTank))
                {
                    SelectFrom("beams", 0, 1);
                }
                else if (inventory.Amount(Amounts.ReserveEnergy) == 0)
                {
                    // With nothing to pour, the selector only passes the pouring line on its way to the beams.
                    _chosen = ReserveTransfer;
                    SelectFrom("beams", 0, 1);
                }
                else
                {
                    Select(ReserveTransfer);
                }
            }

            return;
        }

        string group = chosen.Group;
        int place = _columns[group].FindIndex(entry => entry.Equipment == chosen.Equipment);
        switch (group)
        {
            case "beams":
                if (right)
                {
                    int entry = up ? 0 : _columns["suits"].FindIndex(suit => suit.Equipment == data.Equipment.BeamsRightEnters);
                    if (!SelectFrom("suits", entry, 1) && !up)
                        SelectFrom("boots", 0, 1);
                }
                else if (down)
                {
                    SelectFrom(group, place + 1, 1);
                }
                else if (up && !SelectFrom(group, place - 1, -1))
                {
                    SelectReserves();
                }

                break;
            case "suits":
                if (left)
                {
                    if (down || !SelectReserves())
                        SelectFrom("beams", 0, 1);
                }
                else if (up)
                {
                    SelectFrom(group, place - 1, -1);
                }
                else if (down && !SelectFrom(group, place + 1, 1))
                {
                    SelectFrom("boots", 0, 1);
                }

                break;
            case "boots":
                if (left)
                {
                    if (up || !SelectFrom("beams", _columns["beams"].Count - 1, -1))
                        SelectReserves();
                }
                else if (down)
                {
                    SelectFrom(group, place + 1, 1);
                }
                else if (up && !SelectFrom(group, place - 1, -1))
                {
                    SelectFrom("suits", _columns["suits"].Count - 1, -1);
                }

                break;
            default:
                throw new InvalidOperationException($"The pause screen's equipment has no column \"{group}\".");
        }
    }

    /// <summary>
    /// The line the pointer stands on, by its place among the lines shown, if it is one the selector can be moved onto:
    /// within what the selector draws about it, in the first look of its column's selector, and for a line of her
    /// reserves, whose selector is a mark beside it, the line's own words as well; where two such places meet, the one
    /// whose middle it is nearest.
    /// </summary>
    /// <param name="pointer">The mouse or the finger, by where it is on the equipment page.</param>
    /// <returns>The line's place in the lines shown, counted from none; null where it stands on none.</returns>
    private int? LineAt(Pointer pointer)
    {
        if (_selector?.GetParent() is not Node2D equipment || pointer.On(equipment) is not { } at)
            return null;
        int? nearest = null;
        float nearestFar = float.MaxValue;
        for (int line = 0; line < _controls.Count; line++)
        {
            Line shown = _controls[line];
            if (!CanSelect(shown))
                continue;
            Rect2 area = LineArea(shown);
            float far = at.DistanceSquaredTo(area.GetCenter());
            if (area.HasPoint(at) && far < nearestFar)
                (nearest, nearestFar) = (line, far);
        }

        return nearest;
    }

    /// <summary>
    /// Where <paramref name="line"/> stands on the equipment page: within what the selector draws about it, in the first
    /// look of its column's selector, and for a line of her reserves its own words as well.
    /// </summary>
    /// <param name="line">A line shown, whose column the data gives the selector looks for.</param>
    /// <returns>The rectangle, in the screen's pixels.</returns>
    private Rect2 LineArea(Line line)
    {
        List<PlacedPictureData> looks = data.Equipment.Selector.Looks.TryGetValue(line.Group, out List<PlacedPictureData>? found) ? found
            : throw new ContentException(PauseFile.Name, $"gives the selector no looks in the column \"{line.Group}\".");
        PlacedPictureData look = looks[0];
        Rect2I drawn = ContentLibrary.PixelsOf(session.Content.LoadTexture(look.Picture)).GetUsedRect();
        var area = new Rect2(new Vector2(line.Selector.X + look.X, line.Selector.Y + look.Y) + drawn.Position, drawn.Size);
        return line.Group == ReserveGroup ? area.Merge(PlaceOf(ReserveWords(line))) : area;
    }

    /// <summary>The words of a line of her reserves: how they refill, as they now do, or the pouring line's.</summary>
    /// <param name="line">One of the two lines of her reserves.</param>
    private PlacedPictureData ReserveWords(Line line)
    {
        ReserveData reserve = data.Equipment.Reserve;
        return line.Equipment == ReserveTransfer ? reserve.Tank : Samus.Inventory.IsOn(Equipment.ReserveTank) ? reserve.Auto : reserve.Manual;
    }

    /// <summary>Where a picture the data places lies: its corner and its size.</summary>
    /// <param name="placed">The picture and its corner, in the screen's pixels.</param>
    private Rect2 PlaceOf(PlacedPictureData placed) => new(PauseDrawing.At(placed), session.Content.LoadTexture(placed.Picture).GetSize());

    /// <summary>
    /// Whether the selector can be moved onto <paramref name="line"/>, as the directions move it: not onto the beams while
    /// the hyper beam closes them, nor onto the pouring line with nothing to pour.
    /// </summary>
    /// <param name="line">A line the page shows, and so of something she has.</param>
    private bool CanSelect(Line line) => line.Group switch
    {
        "beams" => !_beamsClosed,
        ReserveGroup => line.Equipment != ReserveTransfer || Samus.Inventory.Amount(Amounts.ReserveEnergy) > 0,
        _ => true,
    };

    /// <summary>
    /// Puts the selector on the first thing she has in a column, looking from a place in it up or down, and says
    /// whether there was one. The beams are closed while she has the hyper beam. Looking down the suits past one she
    /// has not got never finds the last of them, as the old game's search does not, unless it is to
    /// reach the last (<see cref="Decisions.SuitSearchReachesLast"/>).
    /// </summary>
    /// <param name="group">The column: "beams", "suits" or "boots".</param>
    /// <param name="start">The place looked at first, counted from none at the top; one outside the column finds nothing.</param>
    /// <param name="step">1 to look down the column from there, -1 to look up it.</param>
    private bool SelectFrom(string group, int start, int step)
    {
        List<(string Equipment, bool Had)> column = _columns[group];
        if (group == "beams" && _beamsClosed)
            return false;
        for (int place = start; place >= 0 && place < column.Count; place += step)
        {
            if (!column[place].Had)
            {
                if (group == "suits" && step > 0 && place + step >= column.Count - 1
                    && !Samus.Decides(Decisions.SuitSearchReachesLast))
                    return false;
                continue;
            }

            Select(column[place].Equipment);
            return true;
        }

        return false;
    }

    /// <summary>Puts the selector on the first line of her reserves, if she has any, and says whether she has.</summary>
    private bool SelectReserves()
    {
        if (Samus.Inventory.Capacity(Amounts.ReserveEnergy) == 0)
            return false;
        Select(ReserveMode);
        return true;
    }

    /// <summary>Puts the selector on a line, with the sound of it moving.</summary>
    /// <param name="line">The line's <see cref="Line.Equipment"/>, by which it is known.</param>
    private void Select(string line)
    {
        _chosen = line;
        sound(sounds => sounds.Move);
    }

    /// <summary>The line the selector is on.</summary>
    private Line Chosen() => _controls.Find(line => line.Equipment == _chosen)
        ?? throw new InvalidOperationException($"The pause screen's selector is on \"{_chosen}\", which the page does not show.");

    /// <summary>Puts the selector where it lies as the equipment page is come to: on her reserves if she has any, else on the first thing she has.</summary>
    internal void ChooseFirst()
    {
        Inventory inventory = Samus.Inventory;
        _chosen = ReserveMode;
        if (inventory.Capacity(Amounts.ReserveEnergy) > 0)
            return;
        // As in the old game it may start on a beam she has though the hyper beam closes the beams.
        foreach (string equipment in data.Equipment.Controls.Keys)
        {
            if (!inventory.Owns(equipment))
                continue;
            _chosen = equipment;
            return;
        }
    }

    /// <summary>Whether she has <paramref name="equipment"/>, and its control can switch it: the beams cannot while she has the hyper beam.</summary>
    /// <param name="equipment">The equipment's name, as her inventory and the page's controls have it.</param>
    /// <param name="control">The page's control for it, which says whether it is a beam and at which side it lies.</param>
    private bool Has(string equipment, EquipmentControlData control)
    {
        Inventory inventory = Samus.Inventory;
        PauseEquipmentData page = data.Equipment;
        bool closed = inventory.IsOn(Equipment.HyperBeam) && control.Side == page.HyperSide && control.Beam;
        return inventory.Owns(equipment) && !closed;
    }

    /// <summary>Shows the equipment page as her inventory now stands, with the selector where it is.</summary>
    internal void Show()
    {
        PauseEquipmentData page = data.Equipment;
        Node2D shown = drawnIn;
        if (shown.GetNodeOrNull<Node2D>("Equipment") is { } old)
        {
            shown.RemoveChild(old);
            old.QueueFree();
        }

        var equipment = new Node2D { Name = "Equipment" };
        shown.AddChild(equipment);
        Inventory inventory = Samus.Inventory;
        Show(page.Base, parent: equipment);
        _controls.Clear();

        // Her reserves: with none, their place says so; with some, how they refill and how much they hold.
        ReserveData reserve = page.Reserve;
        int held = inventory.Amount(Amounts.ReserveEnergy);
        if (inventory.Capacity(Amounts.ReserveEnergy) == 0)
        {
            Show(reserve.Absent, parent: equipment);
        }
        else
        {
            bool auto = inventory.IsOn(Equipment.ReserveTank);
            Show(auto ? reserve.Auto : reserve.Manual, parent: equipment);
            Show(reserve.Tank, parent: equipment);
            // How much they hold, a figure at each of its places, the most significant first.
            List<PlaceData> places = reserve.FigurePlaces;
            LetterFont figures = LetterFont.Read(session.Content, reserve.Figures);
            int divisor = 1;
            for (int place = 1; place < places.Count; place++)
                divisor *= 10;
            foreach (PlaceData place in places)
            {
                equipment.AddChild(new PixelText
                {
                    Name = "Figure", Font = figures, Text = (held / divisor % 10).ToString(System.Globalization.CultureInfo.InvariantCulture),
                    Position = PauseDrawing.At(place),
                });
                divisor /= 10;
            }

            // The bar: the full tanks, the one part filled, the empty ones, and the cap after the last.
            ReserveBarData bar = reserve.Bar;
            List<PlaceData> barPlaces = bar.Places;
            List<string> fills = bar.Fills;
            int perTank = Tank.Energy, perStep = bar.EnergyPerStep;
            int tank = 0;
            for (; tank < held / perTank; tank++)
                Show(barPlaces[tank], bar.Full, equipment);
            if (held % perTank != 0)
            {
                // One that is nearly empty shows its next step for a while and hides it for as long, by the game's clock.
                int steps = held % perTank / perStep;
                if (FlickeringSteps(bar) is { } flickering)
                    steps = flickering;
                Show(barPlaces[tank++], fills[steps], equipment);
            }

            for (; tank < inventory.Capacity(Amounts.ReserveEnergy) / perTank; tank++)
                Show(barPlaces[tank], fills[0], equipment);
            Show(barPlaces[tank], bar.EndCap, equipment);

            _controls.Add(new Line(ReserveMode, ReserveGroup, reserve.ModeSelector));
            if (!auto)
                _controls.Add(new Line(ReserveTransfer, ReserveGroup, reserve.TransferSelector));
        }

        foreach (PlacedPictureData panel in page.Panels.Values)
            Show(panel, parent: equipment);

        // The hyper beam stands in the place of the beams, which cannot then be switched.
        bool hyper = inventory.IsOn(Equipment.HyperBeam);
        if (hyper)
            Show(page.Hyper, parent: equipment);
        _beamsClosed = hyper;
        _columns.Clear();
        foreach ((string name, EquipmentControlData control) in page.Controls)
        {
            string group = control.Group;
            if (!_columns.TryGetValue(group, out List<(string Equipment, bool Had)>? column))
                _columns[group] = column = [];
            // A beam the hyper beam closes is not shown and no search finds it, but the selector may start on it.
            bool owns = inventory.Owns(name);
            column.Add((name, owns));
            if (!owns)
                continue;
            if (Has(name, control))
            {
                bool on = inventory.IsOn(name);
                Show(control, on ? control.On : control.Off, equipment);
                ShowWords(equipment, PauseDrawing.At(control), on ? control.OnWords : control.OffWords);
            }

            _controls.Add(new Line(name, group, control.Selector));
        }

        string wireframe = (inventory.IsOn(Equipment.VariaSuit), inventory.IsOn(Equipment.HiJumpBoots)) switch
        {
            (false, false) => "plain",
            (false, true) => "hi_jump",
            (true, false) => "varia",
            (true, true) => "varia_hi_jump",
        };
        ShowWireframe(page.Wireframes.TryGetValue(wireframe, out PlacedPictureData? shownWireframe)
            ? shownWireframe
            : throw new ContentException(PauseFile.Name, $"gives no wireframe \"{wireframe}\"."), equipment);

        // The arrow of her reserves and the selector lie over the rest, and are shown anew as they change.
        _reserveArrow = new Sprite2D { Name = "ReserveArrow", Centered = false, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        equipment.AddChild(_reserveArrow);
        _selector = new Sprite2D { Name = "Selector", Centered = false, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        equipment.AddChild(_selector);

        // A line that is no longer shown, as the pouring line is not once her reserves refill by themselves, gives the selector to the first.
        if (_controls.Count > 0 && _controls.All(line => line.Equipment != _chosen))
            _chosen = _controls[0].Equipment;
        ShowReserveArrow();
        ShowSelector();
    }

    /// <summary>
    /// How many steps full the part-filled tank of her reserves shows now, when it is one that flickers: its next
    /// step for a while, then not for as long, by the game's clock. Null when no tank flickers.
    /// </summary>
    /// <param name="bar">The data of the bar of tanks: what a tank and a step hold, and below how many steps one flickers.</param>
    private int? FlickeringSteps(ReserveBarData bar)
    {
        Inventory inventory = Samus.Inventory;
        if (inventory.Capacity(Amounts.ReserveEnergy) == 0)
            return null;
        int rest = inventory.Amount(Amounts.ReserveEnergy) % Tank.Energy, perStep = bar.EnergyPerStep;
        int steps = rest / perStep;
        if (rest == 0 || rest % perStep == 0 || steps >= bar.FlickerBelowSteps)
            return null;
        // The flicker and the arrow's pulse go by the short count, which a door's scroll starts over.
        return session.Clock.ShortUpdates / bar.FlickerUpdates % 2 == 0 ? steps + 1 : steps;
    }

    /// <summary>
    /// Shows the arrow of her reserves: as the page has it with none; pulsing while the selector is on the line of
    /// how they refill and they refill by themselves; lit while it is on the pouring line; dim otherwise.
    /// </summary>
    private void ShowReserveArrow()
    {
        if (_reserveArrow is not { } arrow)
            return;
        ReserveData reserve = data.Equipment.Reserve;
        Inventory inventory = Samus.Inventory;
        PlaceData placed;
        string picture;
        if (inventory.Capacity(Amounts.ReserveEnergy) == 0)
        {
            placed = reserve.ArrowNone;
            picture = reserve.ArrowNone.Picture;
        }
        else if (_chosen == ReserveMode && inventory.IsOn(Equipment.ReserveTank))
        {
            ReserveArrowPulseData pulse = reserve.ArrowPulse;
            placed = pulse;
            picture = pulse.Pictures[session.Clock.ShortUpdates / pulse.UpdatesEach % pulse.Pictures.Count];
        }
        else
        {
            PlacedPictureData shown = _chosen == ReserveTransfer ? reserve.ArrowLit : reserve.Arrow;
            placed = shown;
            picture = shown.Picture;
        }

        arrow.Visible = picture.Length > 0;
        if (!arrow.Visible)
            return;
        arrow.Texture = session.Content.LoadTexture(picture);
        arrow.Position = new Vector2(placed.X, placed.Y);
    }

    /// <summary>Moves the selector's look on by an update, while there is anything for it to be on.</summary>
    private void StepSelector()
    {
        if (_controls.Count == 0 || --_selectorLeft > 0)
            return;
        List<int> updates = data.Equipment.Selector.Updates;
        _selectorLook = (_selectorLook + 1) % updates.Count;
        _selectorLeft = updates[_selectorLook];
        ShowSelector();
    }

    /// <summary>Shows the selector on the line it is on, in the look it has come to for that line's column.</summary>
    private void ShowSelector()
    {
        if (_selector is not { } selector)
            return;
        selector.Visible = _controls.Count > 0;
        if (!selector.Visible)
            return;
        Line chosen = Chosen();
        if (!data.Equipment.Selector.Looks.TryGetValue(chosen.Group, out List<PlacedPictureData>? looks))
            throw new ContentException(PauseFile.Name, $"gives the selector no looks in the column \"{chosen.Group}\".");
        PlacedPictureData look = looks[_selectorLook];
        selector.Texture = session.Content.LoadTexture(look.Picture);
        selector.Position = new Vector2(chosen.Selector.X + look.X, chosen.Selector.Y + look.Y);
    }

    /// <summary>
    /// Switches a piece of equipment on or off. Switched on from the column its control lies in, it switches off the
    /// others of any group the page keeps apart from it (on the cartridge, the spazer and the plasma beam). Switched on
    /// the update the selector came onto it from another column, they are left as they are.
    /// </summary>
    /// <param name="equipment">The equipment's name, something she owns.</param>
    /// <param name="keepsApart">Whether the others of its groups are switched off as it is switched on.</param>
    private void Switch(string equipment, bool keepsApart)
    {
        Samus.Inventory.Toggle(equipment, keepsApart ? data.Equipment.Apart : []);
    }

    /// <summary>
    /// Shows her wireframe in the colouring of the suit she is seen in (#4805), as her colours file gives it for the
    /// wireframe's picture: one it gives no colours for there is shown as it is drawn.
    /// </summary>
    /// <param name="placed">The wireframe for the suit and boots she has on: its picture, its corner and any words over it.</param>
    /// <param name="parent">The equipment page it is drawn in.</param>
    private void ShowWireframe(PlacedPictureData placed, Node2D parent)
    {
        var picture = new ActorVisual { Name = "Wireframe", Position = new Vector2(placed.X, placed.Y) };
        parent.AddChild(picture);
        picture.Bind(session.Content);
        picture.Show(placed.Picture);
        (session.Player as global::Game.Samus)?.ShowSuitColoursOn(picture);
        ShowWords(parent, PauseDrawing.At(placed), placed.Words);
    }

    /// <summary>Shows a picture the data places; an empty picture shows nothing.</summary>
    /// <param name="placed">The picture, its corner, and any words written over it, which show even without a picture.</param>
    /// <param name="parent">What it is drawn in.</param>
    private void Show(PlacedPictureData placed, Node2D parent) => PauseDrawing.Show(session, placed, parent, gameFigures);

    /// <summary>
    /// Writes <paramref name="words"/> in <paramref name="parent"/>, each placed from <paramref name="at"/> (#4829), the figures
    /// they name written in them.
    /// </summary>
    /// <param name="parent">What they are drawn in.</param>
    /// <param name="at">The corner of the picture they are written over, in the pixels of <paramref name="parent"/>.</param>
    /// <param name="words">The words, each with its place from there; none adds nothing.</param>
    private void ShowWords(Node2D parent, Vector2 at, List<PlacedWordsData> words) =>
        PauseDrawing.ShowWords(session, parent, at, words, gameFigures);

    /// <summary>Shows <paramref name="picture"/> at a place the data gives; an empty picture shows nothing.</summary>
    /// <param name="placed">Where its corner goes, in the pixels of <paramref name="parent"/>.</param>
    /// <param name="picture">The picture's path in the assets; empty for none.</param>
    /// <param name="parent">What it is drawn in.</param>
    private void Show(PlaceData placed, string picture, Node2D parent) => PauseDrawing.Show(session, placed, picture, parent);

    /// <summary>The error thrown where something is asked of the equipment page that it has only while it shows.</summary>
    private static InvalidOperationException NotShown() => new("The pause screen's equipment page is not shown.");
}
