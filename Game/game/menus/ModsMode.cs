using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Engine.Filters;
using Game.MusicPacks;
using Game.Settings;
using Game.Sprites;
using Godot;
using Game.WaysToPlay;

namespace Game.Menus;

/// <summary>
/// The menu of mods (#4860), MODS on the title's own menu, a mod manager: INSTALLED, BROWSE and REPOSITORIES. It reads what
/// the repositories offer as it opens, beside it, and marks the mods installed that have an update offered, their revision
/// in the repository later than the one installed (#4904).
/// <list type="bullet">
/// <item>INSTALLED lists the mods installed (<see cref="InstalledMods"/>) in the order they are laid in, the top one over the
/// rest, each switched ON or OFF, X switching the one the cursor is on, marked where an update of it is offered, and Y MOVE
/// carrying it to another place in the list (ModsMode.Carrying.cs). A mod chosen shows its rows: to switch it, to switch
/// each of its options (#4859), named as the mod names them, what each does said beneath while the cursor is on it; X updates it from the repository it
/// came from and Y uninstalls it, asking first.</item>
/// <item>BROWSE lists every mod the repositories offer the running game (<see cref="ModRepository"/>), A to Z: the project's own,
/// always, and those the player added, under TAG, which narrows them to the mods with one tag, and FIND, to those whose
/// name, maker, id, description or a tag holds what is typed. A mod chosen shows its page: X installs or updates it, Y
/// uninstalls it.</item>
/// <item>REPOSITORIES lists the repositories with how many mods each offers, A removing one the player added, and ADD
/// adds one.</item>
/// <item>A mod's page, installed or offered, has DETAILS: its maker, its
/// repository, its tags, what it needs and what it cannot be beside, and what it does, which up and down scroll. PICTURES
/// shows its pictures one at a time over the whole screen, as they are or enlarged a whole number of times, the next on a
/// press, a tap or a swipe; a mod offered's are downloaded as its page or the cursor comes to it.</item>
/// <item>IMPORT opens the system's file chooser for a mod's archive (a zip), a RetroArch shader
/// pack's zip as it is downloaded (#4884) or a single shader file (#4885), each made into a mod of its own
/// (<see cref="ShaderImport"/>), or a SpriteSomething sprite sheet (a PNG), which is made into a sprite set and
/// installed as a mod of its own.</item>
/// </list>
/// What is under way, and what came of it, is said beneath the rows, a download's progress under it; a failure says why
/// and leaves what was installed as it was. Whatever changes the mods lays them again over the assets at once
/// (<see cref="ShownSettings.Apply"/>). Cancel, or B BACK, goes back a page; from the first, to the title at its rest. The
/// pointer marks the row it moves onto and chooses the one it presses (#4627), and a tap flashes what it takes (#4838).
/// </summary>
/// <remarks>What the menu holds and does is here; each look it is shown in is a mode of its own (<see cref="PlainModsMode"/>, <see cref="ModernModsMode"/>).</remarks>
/// <param name="opens">The mod, by its id, whose page it opens on where it is installed, as a failure of it leads here (<see cref="ModFailureMode"/>); null to begin at the first page.</param>
/// <param name="back">What going back from it leads to; null for the title.</param>
public abstract partial class ModsMode(string? opens, Func<GameMode>? back) : GameMode, Settings.IShownUnfiltered, Engine.Core.ITakes<OfferedClips>, Engine.Core.ITakes<ReleaseCheck>, IRowsLook
{
    /// <summary>The session's check for a newer release, handed as this is made.</summary>
    private protected ReleaseCheck _release = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<ReleaseCheck>.Take(ReleaseCheck service) => _release = service;

    /// <summary>The session's clips of the mods offered, handed as this is made.</summary>
    private protected OfferedClips _clips = null!;

    /// <inheritdoc/>
    void Engine.Core.ITakes<OfferedClips>.Take(OfferedClips service) => _clips = service;

    /// <summary>The pages.</summary>
    private protected enum Page
    {
        /// <summary>The first, whose rows lead to the others.</summary>
        Top,

        /// <summary>INSTALLED: the mods installed, in the order they are laid, the first over the rest; moved within it by MOVE.</summary>
        Installed,

        /// <summary>One mod installed: its switches, the mods it needs, its details and pictures, its update or reloading and its uninstalling.</summary>
        InstalledMod,

        /// <summary>BROWSE: every mod the repositories offer, A to Z, under TAG and FIND.</summary>
        Browse,
        Offered,

        /// <summary>REPOSITORIES: where mods are found, the project's own first.</summary>
        Repositories,
        Details,

        /// <summary>PICTURES of a mod, one at a time over the whole screen.</summary>
        Preview,
        Ask,
    }

    /// <summary>What a row does.</summary>
    private protected enum Act
    {
        Open,
        Installed,

        /// <summary>Opens the list of the mods offered, reading them again where the last reading failed.</summary>
        Browse,
        Import,

        /// <summary>Goes back a page, as cancel does.</summary>
        Back,

        /// <summary>Opens the page of the mod installed that the row names.</summary>
        OpenInstalled,

        /// <summary>Switches the mod shown on or off.</summary>
        Switch,

        /// <summary>Switches the option of the mod shown that the row names.</summary>
        SwitchOption,
        OfferedOption,
        Update,

        /// <summary>Takes the mod shown off the player's.</summary>
        Uninstall,

        /// <summary>Picks up the mod the cursor is on in INSTALLED, to carry it to another place in the order.</summary>
        Carry,

        /// <summary>Asks for the words to search the mods offered for.</summary>
        Search,

        /// <summary>Opens the list of the repositories.</summary>
        Repositories,

        /// <summary>Opens the page of the mod offered that the row names.</summary>
        OpenOffered,

        /// <summary>Downloads and installs the mod offered that is shown.</summary>
        Install,
        Repository,
        AddRepository,
        Tag,

        /// <summary>Opens the details of the mod shown.</summary>
        Details,
        Previews,
        Needs,
        OpenPage,

        /// <summary>Reads the installed mods' files again, for one that has no repository or cannot be read.</summary>
        Reload,
        Yes,
        No,
        SwitchListed,
        Nothing,
    }

    /// <summary>A row: what it does, and what it names: a mod installed, an option of the mod shown, a mod offered, or a repository.</summary>
    /// <param name="Act">What taking it does.</param>
    /// <param name="Key">An id, a mod offered's key (<see cref="KeyOf"/>), a repository's name or a page's data file, as the act has it; null for one that names nothing.</param>
    private protected readonly record struct Row(Act Act, string? Key = null);

    /// <summary>The look and the sounds of the options' menus, which the pages share; null until they are shown.</summary>
    private protected OptionsMenuData? _data;

    /// <summary>What the pages come up out of black and go back into it by; null until they are shown.</summary>
    private ScreenFade? _fade;
    private protected Func<GameMode?>? _afterFade;

    /// <summary>How the rows of the page shown are worked, in either look.</summary>
    private readonly RowsAsk _rowsAsk = new();

    /// <summary>The pictures of mods made ready to draw, by a mod installed's id or a mod offered's key and the picture's place; none where it cannot be read.</summary>
    private readonly Dictionary<(string Mod, int At), Texture2D?> _pictures = [];

    /// <summary>
    /// The page YES or NO is asked from: a mod installed's or a mod offered's, to uninstall it; REPOSITORIES, to remove
    /// the repository the page asked of is.
    /// </summary>
    private protected Page _askFrom;

    /// <summary>The page shown, what it is of (a mod installed's id, a mod offered's key, a repository), its rows, and the one the cursor is on.</summary>
    private protected Page _page;

    /// <summary>What the page shown is of: a mod installed's id, a mod offered's key or a repository; null for a page of nothing.</summary>
    private protected string? _key;

    /// <summary>The rows of the page shown, top to bottom.</summary>
    private protected Row[] _shown = [];

    /// <summary>The row the cursor is on, the page's first being 0.</summary>
    private protected int _row;

    /// <summary>What was last done, said beneath the rows until the cursor moves; null for what the cursor's row is.</summary>
    private protected string? _said;

    /// <summary>
    /// The words typed, while a repository or a search is asked for: their box unseen, on the row they are asked by, which
    /// shows them as they are typed.
    /// </summary>
    private protected Typing? _typing;

    /// <summary>The page of the mod a page of its description or its previews was opened from: a mod installed's, or a mod offered's.</summary>
    private protected Page _from;

    private protected InstalledMods Mods => Session.Mods;

    /// <summary>
    /// The menu of mods in the look the menus of <paramref name="session"/> are drawn in.
    /// </summary>
    /// <param name="session">The game.</param>
    /// <param name="opens">The mod, by its id, whose page it opens on where it is installed; null to begin at the first page.</param>
    /// <param name="back">What going back from it leads to; null for the title.</param>
    public static ModsMode For(GameSession session, string? opens = null, Func<GameMode>? back = null) =>
        MainMenu.Drawn(session) ? new ModernModsMode(opens, back) : new PlainModsMode(opens, back);

    /// <summary>What going back from the menu leads to; null for the title.</summary>
    private protected Func<GameMode>? Back => back;

    /// <summary>Whether a mod's own words are put into capitals, as the look's lettering draws them.</summary>
    private protected abstract bool InCapitals { get; }

    /// <summary>The name of a mod's option, as the look writes it.</summary>
    private protected abstract string OptionName(string name);

    /// <summary>The game's words of <paramref name="name"/> as the look cases them, <paramref name="fills"/> put into them as they are given.</summary>
    private protected abstract string Cased(string name, ReadOnlySpan<(string Placeholder, string Words)> fills);

    /// <summary>What a notice or a button that asks to be seen is lit in.</summary>
    private protected abstract Color LitColour { get; }

    /// <summary>What a notice of work that goes on or is done is written in.</summary>
    private protected abstract Color MutedColour { get; }

    /// <summary>The buttons in the corner: on a mod's page, X to install, update or read it again, and Y to uninstall it.</summary>
    private protected abstract CornerButtons Corner { get; }

    /// <summary>Builds the look, with no page shown yet, and puts the bar of a download's progress (<see cref="_measure"/>) on it.</summary>
    private protected abstract void Lay();

    /// <summary>Shows the page the menu begins on where it opens on no mod's.</summary>
    private protected virtual void OpenFirst() => Open(Page.Top, null, 0);

    /// <summary>Begins <paramref name="fade"/>, by which the menu comes up out of black.</summary>
    private protected virtual void ComeUp(ScreenFade fade) => fade.FadeIn(fade.Levels);

    /// <summary>Plays one update of what the look animates whatever the menu is doing.</summary>
    private protected virtual void Animate()
    {
    }

    /// <summary>Whether something of the look's own has the corner's buttons, which the page then leaves alone.</summary>
    private protected virtual bool CornerIsHeld => false;

    /// <summary>Plays one update of the look itself; what the update gives where the look is going away, null where the menu goes on.</summary>
    private protected virtual GameMode? StepLook(GameInput input) => null;

    /// <summary>Whether a question the look asks over the page took the update.</summary>
    private protected virtual bool StepQuestionOver(GameInput input) => false;

    /// <summary>Takes what the look alone has; whether the update is spent.</summary>
    private protected virtual bool StepOwn(GameInput input) => false;

    /// <summary>Plays one update of the clips of the mods offered, where the look shows them.</summary>
    private protected virtual void StepClips()
    {
    }

    /// <summary>Whether the cursor stands on the look's tabs rather than on a row.</summary>
    private protected virtual bool OnTabs => false;

    /// <summary>Scrolls a mod's description on DETAILS by <paramref name="by"/> steps, down where it is more than nought.</summary>
    private protected abstract void ScrollDetails(int by);

    /// <summary>Whether up from the first row left the rows, as the look has it.</summary>
    private protected virtual bool LeavesRowsUpward(GameInput input) => false;

    /// <summary>How many rows on the buttons ask the cursor to move, round past the last; nought for none.</summary>
    private protected virtual int MoveAsked(GameInput input) => input.WasAsked(GameAction.MenuUp) ? _shown.Length - 1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;

    /// <summary>Whether a reading of the mods offered that failed is said on BROWSE's row, which A begins again.</summary>
    private protected virtual bool OffersReadingAgain => false;

    /// <summary>What BROWSE says under its rows while it has no mods offered to list.</summary>
    private protected virtual string? ReadingSaid => _readFailed;

    /// <summary>Goes back as the look alone does from the page shown; whether it did.</summary>
    private protected virtual bool GoesBackOwnWay() => false;

    /// <summary>The sound of going back a page.</summary>
    private protected virtual string BackSound => (_data ?? throw NotShown()).SelectSound;

    /// <summary>Finds what the look shows of <paramref name="mods"/>, offered, beside their pictures.</summary>
    private protected virtual Task FindClips(IReadOnlyList<RepositoryMod> mods) => Task.CompletedTask;

    /// <summary>Makes the entry words are typed into, named <paramref name="name"/> with <paramref name="typed"/> already there, and puts it on the look.</summary>
    private protected abstract LineEdit AddEntry(string name, string typed);

    /// <summary>Whether work stopped on the page shown leaves the menu on it; else it goes back a page.</summary>
    private protected virtual bool StaysWhenStopped => false;

    /// <summary>Adds the look's own buttons to the corner's, <paramref name="row"/> being the one the cursor is on.</summary>
    private protected virtual void AddToCorner(List<(CornerButtons.Button Button, Act Act)> buttons, Row row)
    {
    }

    /// <summary>Lays the page shown afresh, the cursor on its row.</summary>
    private protected abstract void ShowPage();

    /// <summary>Draws the page shown again as it now stands.</summary>
    private protected abstract void Redraw();

    /// <summary>Shows the cursor on the row it is now on.</summary>
    private protected abstract void ShowChoice();

    /// <summary>Writes what was last said, or else what the row the cursor is on is.</summary>
    private protected abstract void ShowSaid();

    /// <summary>Shows the preview picture reached; the corner says which of how many it is.</summary>
    private protected abstract void ShowPreview();

    /// <summary>The row the pointer is on, of those shown; none where it is on none.</summary>
    private protected abstract int? RowAt(Pointer pointer);

    /// <summary>Flashes <paramref name="row"/>, taken by a tap, over its place (#4838).</summary>
    private protected abstract void Flash(int row);

    /// <inheritdoc/>
    CornerButtons IRowsLook.Corner => Corner;

    /// <inheritdoc/>
    int? IRowsLook.RowAt(Pointer pointer) => RowAt(pointer);

    /// <inheritdoc/>
    void IRowsLook.Flash(int row) => Flash(row);

    /// <summary>The game's words of <paramref name="name"/> as the look cases them, what fills them as it is given.</summary>
    private protected string Said(string name, params ReadOnlySpan<(string Placeholder, string Words)> fills) => Cased(name, fills);

    /// <summary>Whether the page of the mods installed is shown with none on it.</summary>
    private protected bool NothingInstalled => _page == Page.Installed && !_shown.Any(row => row.Act == Act.OpenInstalled);

    /// <inheritdoc/>
    protected override void Enter()
    {
        _running = NuGetVersion.Running();
        _data = Session.Content.Data<OptionsMenuData>(OptionsMenuLook.DataFile);
        Lay();
        if (opens is not null && Mods.Has(opens))
            Open(Page.InstalledMod, opens, 0);
        else
            OpenFirst();
        Read();
        _fade = new ScreenFade { Name = "Fade", Layer = 20, Levels = _data.FadeLevels };
        AddChild(_fade);
        ComeUp(_fade);
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        Animate();
        if (!CornerIsHeld)
            ShowCorner();
        ScreenFade fade = _fade ?? throw NotShown();
        if (!fade.IsDone)
        {
            fade.Step();
            if (!fade.IsDone || _afterFade is not { } then)
                return this;
            _afterFade = null;
            return then() ?? this;
        }

        if (StepLook(input) is { } going)
            return going;

        // The mods offered, read beside the page, are taken as the reading ends.
        if (_reading is { IsCompleted: true } reading)
            ReadingEnded(reading);

        // The pictures brought beside the page are taken as each bringing ends.
        if (_bringing.Count > 0)
        {
            foreach ((string key, Task<IReadOnlyList<Image>> bringing) in _bringing.Where(each => each.Value.IsCompleted).ToList())
                Brought(key, bringing);
        }

        // The pictures and the scenes of the mods installed, read beside the page, are taken as each reading ends.
        if (_readingPictures.Count > 0)
        {
            foreach (((string Mod, int At) key, (string path, Task<Image> read)) in _readingPictures.Where(each => each.Value.Reading.IsCompleted).ToList())
                PictureRead(key, path, read);
        }

        if (_scenes.Take() && _page is not (Page.Top or Page.Preview) && _work is null && _typing is null)
            Redraw();

        StepClips();

        // While work is under way, or words are typed, the page waits for it; going back stops work that waits on GitHub.
        if (_work is { } work)
        {
            if (work.IsCompleted)
                Finish(work);
            else if (_stop is { } stop && (input.AsksBack || Corner.Pressed(input, Data.Controls.B)))
                return Stop(work, stop);
            return this;
        }

        // While words are typed the keys go to them, and the rest of the input only to putting the typing away or
        // bringing back the keyboard; the box stands on the row asking.
        if (_typing is { } typing)
        {
            typing.Step(input);
            return this;
        }

        // A question asked over the page is answered before anything else.
        if (StepQuestionOver(input))
            return this;

        if (_carrying is { } carrying)
        {
            StepCarrying(carrying, input);
            return this;
        }

        if (input.AsksBack)
            return GoBack();
        if (_page == Page.Preview)
            return StepPreview(input);

        if (StepOwn(input))
            return this;

        // L and R turn the pictures of the mod shown, where it has more than one.
        int turn = input.WasPressed(Data.Actions.MenuPageLeft) ? -1 : input.WasPressed(Data.Actions.MenuPageRight) ? 1 : 0;
        if (turn != 0 && _page != Page.Top && TurnsPicture(turn))
            return this;

        // TAG's arrows choose the next tag or the one before; the corner's CHANGE is taken by a tap alone.
        int side = input.WasAsked(GameAction.MenuLeft) ? -1 : input.WasAsked(GameAction.MenuRight) ? 1 : 0;
        if (side != 0 && !OnTabs && _shown[_row].Act == Act.Tag)
        {
            Sound(menu => menu.MoveSound);
            NextTag(side);
            return this;
        }

        // The corner's buttons, by their own buttons or a tap; a tap on one takes no row.
        CornerButtons corner = Corner;
        foreach ((CornerButtons.Button button, Act act) in CornerOf())
        {
            if (!corner.Pressed(input, button.Control))
                continue;
            // A tap on which of its pictures a mod shows turns to the next.
            if (act == Act.Nothing && TurnsPicture(1))
                return this;
            Sound(menu => menu.SelectSound);
            Take(new Row(act));
            return this;
        }

        // The cursor on the tabs goes down from them alone.
        if (OnTabs)
            return this;

        // A row the pointer only moves onto ends the update; the corner's buttons were taken above, so its A takes no row here.
        int was = _row;
        RowsAsk.Asked asked = _rowsAsk.Step(this, input, () => _row, _shown.Length, MoveTo,
            aside: pressed => _row != was && !pressed,
            cornerTakes: static () => false,
            moveAsked: () =>
            {
                int move = MoveAsked(input);
                return move == 0 ? null : (_row + move) % _shown.Length;
            },
            beforeMove: _ => StepsBesideRows(input));
        if (asked is not (RowsAsk.Asked.Taken or RowsAsk.Asked.TakenByPointer))
            return this;
        Sound(menu => menu.SelectSound);
        Take(_shown[_row]);
        return this;
    }

    /// <summary>
    /// Takes what up and down do other than move along the rows; whether the update is spent. DETAILS has no row to choose:
    /// up and down scroll its description. And up from the first row may leave the rows, as the look has it.
    /// </summary>
    private bool StepsBesideRows(GameInput input)
    {
        if (_page != Page.Details)
            return LeavesRowsUpward(input);
        int by = input.WasAsked(GameAction.MenuUp) ? -1 : input.WasAsked(GameAction.MenuDown) ? 1 : 0;
        if (by != 0)
            ScrollDetails(by);
        return true;
    }

    /// <summary>Does what <paramref name="row"/> does.</summary>
    /// <param name="row">The row chosen, of the page shown.</param>
    private protected void Take(Row row)
    {
        switch (row.Act)
        {
            case Act.Open:
                Take(_shown[_row]);
                return;
            case Act.Installed:
                Open(Page.Installed, null, 0);
                return;
            case Act.Browse:
                // A reading that failed is begun again.
                if (_offered is null && _reading is null)
                    Read();
                Open(Page.Browse, null, 0);
                return;
            case Act.Import:
                ChooseFile();
                return;
            case Act.Back:
                GoBack();
                return;
            case Act.Nothing when OffersReadingAgain && _page == Page.Browse && FailedToRead:
                Read();
                Redraw();
                return;
            case Act.Nothing:
                return;
            case Act.SwitchListed when _shown[_row] is { Act: Act.OpenInstalled } listed && !Rules.IsHeldOff(Mods.Find(Key(listed))):
                Switch(Mods.Find(Key(listed)));
                return;
            case Act.SwitchListed:
                return;
            case Act.OpenInstalled:
                Open(Page.InstalledMod, row.Key, 0);
                return;
            case Act.Switch when !Rules.IsHeldOff(Mods.Find(KeyShown())):
                Switch(Mods.Find(KeyShown()));
                return;
            case Act.SwitchOption when IsLive(Mods.Find(KeyShown())):
                Mods.SwitchOption(KeyShown(), Key(row), !OptionOf(row).On);
                Changed(null);
                return;
            case Act.Switch or Act.SwitchOption or Act.OfferedOption:
                return;
            case Act.Carry when _page == Page.Installed && _shown[_row] is { Act: Act.OpenInstalled } picked:
                _carrying = (Key(picked), _row);
                ShowRows(_row);
                return;
            case Act.Carry:
                return;
            case Act.Update when _page == Page.InstalledMod:
                InstalledMod updated = Mods.Find(KeyShown());
                BeginStoppable(stop => Then(ModRepository.UpdateOf(updated, _running, OnGitHub, stop),
                    newer =>
                    {
                        if (newer is null)
                            Changed(Done(Said("mods_up_to_date")));
                        else
                            Install(newer);
                    }));
                return;
            case Act.Update:
            case Act.Install:
                Install(OfferedShown());
                return;
            case Act.Uninstall:
                // UNINSTALL asks first, NO chosen.
                _askFrom = _page;
                Open(Page.Ask, _key, 1);
                return;
            case Act.No:
                GoBack();
                return;
            case Act.Yes when _askFrom == Page.Repositories:
                string removed = KeyShown();
                Mods.RemoveSource(removed);
                Read();
                (_page, _key) = (Page.Repositories, null);
                Changed(Done(Said("mods_removed", ("repository", removed.Capitals(InCapitals)))));
                return;
            case Act.Yes:
                string id = UninstallingId();
                string name = NameOf(Mods.Find(id).Manifest);
                Mods.Uninstall(id);
                _page = _askFrom == Page.InstalledMod ? Page.Installed : _askFrom;
                Changed(Done(Said("mods_uninstalled", ("name", name))));
                return;
            case Act.Search:
                // The mods found change as the words are typed; cancel puts back those found before.
                string before = _browse.Search;
                Ask("Search", _browse.Search, typed =>
                {
                    _browse.Search = typed.Trim();
                    ShowRows(_row);
                }, typed =>
                {
                    _browse.Search = typed.Trim();
                    ShowRows(_row);
                }, () =>
                {
                    _browse.Search = before;
                    ShowRows(_row);
                });
                return;
            case Act.Repositories:
                Open(Page.Repositories, null, 0);
                return;
            case Act.OpenOffered:
                Open(Page.Offered, row.Key, 0);
                return;
            case Act.Repository when !IsProject(row.Key):
                // REMOVE asks first, NO chosen, as UNINSTALL does.
                _askFrom = _page;
                Open(Page.Ask, Key(row), 1);
                return;
            case Act.Repository:
                return;
            case Act.AddRepository:
                Ask("Repository", "", _ => ShowSaid(), typed => BeginStoppable(stop => AddRepository(RepositoryOf(typed), stop)), ShowSaid);
                return;
            case Act.Tag:
                NextTag(1);
                return;
            case Act.Reload:
                Session.ReadModsAgain();
                Changed(null);
                return;
            case Act.Needs:
                // The quick way to what a mod needs: the page of the one installed, to switch it on; else the page of the
                // one offered, to install it.
                if (InstalledAs(Key(row)) is { } needed)
                    Open(Page.InstalledMod, needed.Id, 0);
                else if ((_offered ?? []).FirstOrDefault(mod => mod.Id == Key(row)) is { } offeredNeeded)
                    Open(Page.Offered, KeyOf(offeredNeeded), 0);
                else
                    Say(Said("mods_needs_none", ("name", NameById(Key(row)))));
                return;
            case Act.OpenPage:
                string page = Key(row), of = KeyShown();
                ScreenFade fade = _fade ?? throw NotShown();
                fade.FadeOut(fade.Levels);
                _afterFade = () => ScriptedPageScreen.Of(page, of);
                return;
            case Act.Details:
                _from = _page;
                Open(Page.Details, _key, 0);
                return;
            case Act.Previews when _page == Page.InstalledMod:
                InstalledMod previewed = Mods.Find(KeyShown());
                OpenPreviews([.. (previewed.Manifest.Previews ?? []).Select(preview => PreviewOf(previewed, preview))]);
                return;
            case Act.Previews:
                RepositoryMod offered = OfferedShown();
                if (_offeredPreviews.TryGetValue(KeyOf(offered), out IReadOnlyList<Image>? downloaded))
                    OpenPreviews(downloaded);
                else
                    BeginStoppable(stop => Then(ModRepository.Previews(offered, OnGitHub, stop), pictures =>
                    {
                        _offeredPreviews[KeyOf(offered)] = pictures;
                        OpenPreviews(pictures);
                    }));
                return;
        }
    }

    /// <summary>
    /// Asks for words in the row the cursor is on, <paramref name="typed"/> already there: as they are typed they show in
    /// the row and go to <paramref name="changed"/>; entered, they go to <paramref name="entered"/>; cancel puts the
    /// asking away and does <paramref name="cancelled"/>.
    /// </summary>
    private void Ask(string name, string typed, Action<string> changed, Action<string> entered, Action cancelled)
    {
        LineEdit entry = AddEntry(name, typed);
        entry.TextChanged += _ => changed(entry.Text);
        _typing = new Typing(entry, words =>
        {
            PutEntryAway();
            entered(words);
        }, () =>
        {
            PutEntryAway();
            cancelled();
        });
        entry.GrabFocus();
        ShowSaid();
    }

    /// <summary>Takes the entry of words away, where there is one, so that the page takes input again.</summary>
    private void PutEntryAway()
    {
        _typing?.Entry.QueueFree();
        _typing = null;
    }

    private protected void Sound(Func<OptionsMenuData, string> sound) => Session.Sounds.Request(sound(_data ?? throw NotShown()), channel: "menu");

    /// <summary>The error of using the pages before they have been entered.</summary>
    private protected static InvalidOperationException NotShown() => new("The page of mods has not been shown.");
}
