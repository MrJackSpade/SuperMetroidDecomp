# Input

The part of [the architecture guide](godot-architecture.md) that says how the controls work. A section named here without a
document is that guide's.

What the player does becomes what they want in five layers, each of which knows only the one before it, except that the
scheme is also given Samus's state and the player's configuration (#5088):

| Layer | What it is | Where |
| --- | --- | --- |
| Hardware | Which keys, buttons, axes and fingers are down, and which went down since the last update. | `DeviceInputSource`, Godot's own state of a controller (`GodotPad`), and its buttons Godot's layout for it leaves out (`RawButtons`) |
| Layout | Those as named buttons, whatever the controller: the layout the player made for it, its face buttons where they lie, its sticks as one push each. For a touch screen, where each control laid over play stands, and its size, as the player has them. | `ControllerInput`, `TouchLayout` |
| Mapping | The player's buttons for each input of the control scheme. | `InputMapping`, `TouchScheme.InputsOf` |
| Scheme | What the player intends by those inputs, in the state Samus is in and with the player's configuration: the commands. | `ControlScheme`, run by `ControlSchemes` |
| Consumer | Whatever carries out the commands: Samus, the menus, the pause screen, messages. | `GameInput` |

- **Three words are kept apart.**
  - **An intent** is something the player asks for (`GameAction`, `Actions.All`): to jump, to aim up, to use the Super Missiles, a
    crystal flash. Each means one thing and nothing else: `run` runs. Every one has a row on CUSTOM's page.
  - **A rule** says how the inputs are read, or how she is played (`SchemeRule`, and the player's own settings): that she never walks
    backwards, that she keeps to a diagonal. Nobody asks for one, so none is held, has a button or reaches Samus. A scheme plays by it.
  - **A command** is what the scheme settles from the two, in the state she is in, and all she is told. Most are the intent itself, passed
    on; what only the settling can say, as walking backwards or a shot that leaves as aimed, is in `Commands`, which no
    scheme answers and no mod is told of.
- **Nothing past the schemes knows a button.** Play and the menus read intents (`GameAction`) alone. Only a page that binds
  buttons, or learns a controller, reads an earlier layer, and a screen shown while the game is not running.
- **A button Godot's layout for a controller leaves out is a button all the same** (`RawButtons`, #5679). Godot's own state holds
  only what its layout names, so our Godot tells of every button of a controller by the controller's own number, with whether
  the layout uses it (`InputEventJoypadRawButton`), and leaves what is done with it to the game. One the layout uses comes as Godot's
  too and is passed over; one it does not is `raw:7` in a binding, and RAW 7 on the Mapping page, apart from `pad:7`, which is
  Godot's button 7 and lies where Godot says. The player can bind it, or say with ADVANCED which control it is.
- **A whole stick is an input like a button** (`SchemeInput.Kind`, `stick:0` the left and `stick:1` the right), for what is asked
  for at an angle, as aiming any way round. The scheme is told how far it is pushed (`InputState.X`, `Y`), and the intent it answers
  carries that push (`GameInput.PushOf`): its place across and down, and its angle, a `Heading`, which the engine alone works out
  (`Push`). A stick's four ways are bindings of their own, so one stick may walk and aim, and the scheme says which it does. Play
  reads the intent's push and never the stick. A recording holds the pushes by the inputs' names.
- **A control scheme** (`ControlScheme`) defines the inputs, which is what the Mapping page lists, and what the player
  means by them. Once an update it is given what each input is doing, Samus's state, and the player's configuration
  (`IConfiguration`, section Shared state and services), and it settles from them what the player intends: which presses,
  in which state, trigger which action. The intent is the player's: down pressed while Samus is crouched means the player
  wants the ball, and the scheme turns that into the command to roll up. It keeps what state of its own it needs.
- **Samus does what the scheme tells her, and settles nothing of the controls.** She tracks her own state and carries out
  the commands she is given; what a press does is the scheme's to decide. A command is not a suggestion she weighs. Were
  Samus to settle input, the rules of the scheme and rules of her own would be reconciled inside the entity they control,
  two responsibilities in one place; keeping every rule of the controls in the scheme is why the scheme is a layer of its own.
- **A scheme works in two steps** (#5254). `ControlScheme.Step` answers what the player wants as the update's input is read;
  `ControlScheme.Settle` settles that answer, with any touch scheme's laid over it, into the commands, asked once each played
  update as the player's update begins, with `SchemeSituation`: what the game says of the player then (state, aim, facing,
  form), which is what the rules of the controls are settled by. The engine's holds what any player has; a game gives a
  record derived from it for what is its own player's (`SamusSituation`: whether a wall is within reach, how far her beam is charged). The game's schemes and a
  mod's share the settling (`SamusScheme`), which is made of the engine's rules (`SchemeRules`) and what is hers alone; the scheme that settles an update is the one that read its input. Where the
  cartridge has a press of down roll her up, the scheme commands `morph`, and the states roll up on that command.
- **What is armed is the schemes' and not Samus's** (`Armament`, #5684): the item selected, whether it is put away once used, and which
  missiles a scheme that readies ammunition has out. There is one for every scheme in use (`SharedControls`), so what a tap on the HUD selects
  is what the controller's shot fires. Samus does not have it and is not told it: she is told which shot to fire. What
  happens to her that changes it, a shot fired, an amount run out, she tells whoever follows her (`ISamusFollower`), without knowing who, on the update it happens, as the HUD shows it gone on that update. The HUD
  shows it and sounds its changes, and is only an interface. A scheme that keeps a choice of its own beside what is armed, as
  REDUX's next item does, plays by `shows_its_choice`: the HUD shows what its code says is chosen (`shown`), armed or not, and
  sounds as that changes. A scheme's code is told which items she has collected (`owns`) and which she could take in hand now
  (`may_take`), so that its round may pass over what she never had while it keeps what she has run out of.
- **What a shot button gives is the use of what is armed** (`use_in_hand`), which the settling turns into that item's own shot, the
  beam's, or looking through the X-ray scope. What reads the player's intents while Samus is not played, as a door or a
  cinematic does, asks the armed state whether a shot is held (`Armament.HoldsShot`). `attack` is the beam, or a bomb in the ball, whatever is armed.
- **The run may be toggled** (`toggle_run`, public #50): a press has her run unheld, as AUTO RUN does, until the next, and with AUTO RUN on
  has her walk, as it does in a scheme that says itself when she runs (`settles_running`), GBA's. Whether it is toggled is the schemes' (`SharedControls.RunIsToggled`). It is an intent, so its button is on CUSTOM's page, and on GBA's,
  on none until the player gives it one. Play held to the cartridge's sets it aside. A scheme whose run AUTO RUN turns about
  (`turns_run_about`), REDUX's, as Redux's AUTO RUN turns the dash button about, has her run unheld at rest too and walk with it held:
  her play alone is settled so, and a message is told of the run as it is held.
- **What is held together is the schemes' too** (`HeldTogether`, #5683): the crystal flash's four, the golden Torizo's, and the shaking
  that frees her of a Beetom. The scheme says the first two are asked for. A Beetom counts its own shaking, from what was held as it came into the room (`HeldTogether.Struggle`), as the original does; nothing else in play looks at which things are held together.
- **A mod's scheme plays by the rules its data lists** (`"rules"`), as GBA does; an unknown one is refused.
- **A mod declares intents of its own** (`controls/intents.json`, `DeclaredIntents`, #5690), each by a name that is no other's, with the words
  its row on CUSTOM's page has. A binding of one is kept while its mod is off. Code asks whether the player asks for it, and an item of
  the mod's is used by it (`used_by`).
- **A mod lays a rule of the controls over whichever scheme is in use** (`controls/rules.json`, `ControlRules`, #5700): code that is told what
  the player asks for and how she stands, and adds an intent. It adds and never takes away, and is not asked while play is held to the
  game's own (`GameDefinition.HoldsPlayToItsOwn`), as the mods' parts that change play are not laid then. Redux's quick morph, backflip and instant bomb are three (#5701, #5686, #5693): the game only asks whether each is
  done, and the mod says by which presses.
- This game's own are CLASSIC, the cartridge's controls, and MODERN, for the player's buttons and for a touch screen
  and CUSTOM, for the player's buttons alone (`game/schemes/`); the rest are mods' (`ScriptedScheme`, section Mods), and the engine keeps which there are and which is
  chosen (`InstalledSchemes`, of which the game's own service says its schemes and where the choice is kept). Each keeps buttons of its own
  (`Options.SchemeBindings`), and begins on the player's for each input the game's own controls have too. CLASSIC is on the
  controls of the cartridge's controller, which the cartridge's own page of buttons sets, and is what TAS SYNC, the demos and
  the recorded movies are played by, whatever is chosen: play held to the game's own goes by it. A recorded movie made on a mod's ROM, as
  Redux's (#5894), is held to that ROM's play and not the game's own: it is played with the mod laid whole, its rules of the controls
  asked, and by its scheme, on the buttons the cartridge's page gives the ROM's controls.
- **CUSTOM has an input for every intent**, the menus' too (`CustomScheme`, #5680). Its inputs are made of the lists of intents
  (`GameAction.Standard`, `Actions.All`): an intent added to one of them is on CUSTOM's Mapping page with nothing more done, by
  its name until it is given words. It begins on CLASSIC's standard buttons, not the player's, with CLASSIC's shot as the use of what is armed. With READY AMMO on a button ammunition is out only while that is held, and with it on none ITEM SELECT goes round the items. A mod's intents are among them while it is on (#5690). An input of play and one of the menus may share a button there; two of play, or two of the menus, may not.
- **The menus have a scheme of their own** (`GameDefinition.MenuScheme`), read beside the one of play. It answers each intent of
  the menus the other has no input for, so a mod's may take its place. The screen a mod's failure is told on goes by the game's
  own alone (`GameMode.IsOnGameControls`), and a scheme whose code fails is set aside with its mod.
- **On the pause screen** L drops the settings over the page shown and R goes round the other pages. Under TAS SYNC L and R turn the pages
  back and on, the settings one of them.
- **An input may be fixed** (`SchemeInput.Fixed`): always on its own buttons, which no binding of the player's changes. The menus'
  L, R, SELECT, X and Y are so, on the controller's own (#5227, #5688), and its triggers, which go round the title's menus (#5788); and the buttons in the menus' corner (`CornerButtons`), and in the title's under TAS SYNC, go by them: a controller has one of each, and one that reports
  them wrongly is set right by its layout, not by a second mapping. A scheme's buttons, whatever play reads, do not move them.
- The player moves and resizes the touch controls on a screen of their own (`TouchLayoutScreen`, #5084), opened from the TOUCH
  page's LAYOUT. It knows no scheme: whatever controls the one chosen lays, a mod's too, are moved there, and each the player
  changed is kept as a setting of that scheme's (`TouchLayout.TouchPlaces`), from the corner its scheme places it from. One not changed
  stands where its scheme says, and RESET TO DEFAULT there puts all of the scheme's back so. What a control gives is a share of
  its size, so a stick's zones grow and shrink with it.
- The touch controls' scheme is read beside the player's buttons' one, as play is played (`GameHud.WithTouchControls`), and
  what both want is wanted.
- A recording is of the schemes' inputs, so that one played again goes through the scheme again, and it carries the mods that
  give schemes. A demo and a recorded movie of the cartridge hold the inputs of CLASSIC, which answers and settles them (`ControlSchemes.IntentsOfRecorded`), and no choice of the player's reaches them.
  The scene that shows a mod with a scheme of its own holds that one's (`DemoMode.RecordedIn`), and is played with it whatever the player has chosen (`InstalledSchemes.ShowsMods`).

- **Words a mod asks for are typed into the game's own entry** (#5931), as the MODS page's search is (`Typing`): on a mod's page in a
  row (`page:ask_text`, told by `on_typed`), and over play for the mod's online code (`online:ask_text`, `OnlineTyping`), told as they
  change and as they end. They are typed in the case they are typed in. While the online code's are typed, play and the menus are
  given no input, so the keys typed reach no one else.
- Held buttons and presses are kept until the update that samples them, so a tap between two updates is not lost,
  nor is the press of a button let go and pressed again between them, as in a frame that ran long (#5740).
- Input is sampled once per update. A rendered frame may contain several updates or none; rendering never consumes
  or duplicates a press.
- The pointer is part of an update's input (`GameInput.Pointer`, #4627): the pixel of the display it stands in, whether
  it moved to another since the update before, whether it was pressed, whether it asked to go back, and its wheel's
  steps. A mouse drives it first, and a touch screen's taps come to it from the device source, below; touch controls are built on it too (#4814). Nothing reads a mouse or a touch but the device source
  (`DeviceInputSource`); everything else reads the pointer, so a recording plays it as a player does.
- What the pointer is over is found from the layout that draws it: the item that lays a choice out says which choice
  stands at the pointer, the pointer being carried into the item's own coordinates through every transform between
  the display and it (`Pointer.On`). No layout is copied for the pointer.
- A menu's choice the pointer moves onto is marked as moving onto it with the buttons marks it, through the same move,
  with its cursor, its look and its sound; a press on a choice marks it and takes it, as confirming it does
  (`Pointer.Asks`). A pointer at rest asks nothing, so it never takes a choice back from the buttons. Asking to go back
  is cancel's (`GameInput.AsksBack`).
- The fingers on a touch screen are part of an update's input too (`GameInput.Touches`, #4814): the pixel of the
  display each stands in, and one that touched and let go between two updates is still given once. Recordings write
  them as they change.
- Which controllers the player has is part of an update's input too (`GameInput.Devices`, #5866): the one held and the one
  played on, none for the keys, the mouse or a touch screen, each told of by its kind and what its buttons are taken to be
  labelled (`ControllerUsed`), never by Godot's number for it. The session keeps the last update's (`GameSession.Devices`), and
  a menu or a message marks its buttons by that. Nothing but the device source, and a page that binds buttons or learns a
  controller, asks which controllers there are (`Controllers`). Recordings write them as they change; one made before has
  none, and is played as with no controller.
- The parts of the HUD the pointer presses are `ScreenControl`s: each presses its intents for the update the pointer is
  pressed on it, and play is played with them (`GameHud.WithControlsHeld`).
- A finger is the pointer's too (#4836-#4838, #4844): let go soon and hardly moved, a tap, which presses where it let go
  (`Pointer.Tapped`); as it moves, a swipe a step the way it has moved most each time it has moved a step's length, an
  update at a time (`Pointer.Swiped`), which asks for the menus' direction that way (`GameInput.WasAsked`, which the menus
  read their directions by), so the selection moves with the finger. Each finger keeps its number while it stays down
  (`Touch`), and a control pushed from its middle keeps the finger that came onto it however far it slides off (#4846). Godot's own turning of touches into the
  mouse's clicks is off, as a click the moment a finger touched would take what a swipe is begun on. A held finger is
  neither, and counts as a button held where a screen asks for one, as the intro's hold to skip does.
- A choice taken by a tap flashes (`TapFlash`), and the menu takes it once the flash has played (`TapTake`), so the
  player sees what they tapped before the menu acts; a click takes at once and does not flash.
- Play the player does not play, a demo, shows no controls on the screen (`PlayingMode.PlayerPlays`,
  `GameHud.ShowsControls`).
- With the touch controls' jump, as Samus spins toward a wall within reach she jumps off it, turned from it, with no press
  of the way away to ready the spin (#4853): too hard on a touch screen. The scheme settles it from her state, whether she
  spins toward a wall within reach, and gives the jump off it (`wall_jump`). For 300 ms after, the scheme commands the way
  away in place of whatever is held across (#4854), so a thumb still toward the wall does not steer her back into it. Not
  while play is held to the cartridge's.
- Turning to face a way without moving is an intent of its own (`GameAction.FaceLeft`, `FaceRight`, read as
  `Player.FaceAsked`): standing or crouched, the player turns as a tap of that way turns them, and does not walk.
- The system's arrow hides as a controller's button is pressed, and shows again as the mouse moves.
