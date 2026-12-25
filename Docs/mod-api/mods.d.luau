--!strict
-- The things of the game a mod's code knows, and the functions it may give for each. Written by tools/mod-api.ps1
-- from what the game's classes mark for mods; not to be changed by hand.

-- A bit a look took back from the engine's bits (`self:take_back`, #5311), as it was then.
export type BitTaken = {
    -- 
    x: number,
    -- 
    y: number,
    -- 
    colour: Colour,
    -- 
    alpha: number,
}

-- What a look's throw of one bit gives of its own, in place of its kind's: each left out is as its kind has it.
export type Throw = {
    -- 
    colours: {Colour}?,
    -- 
    size: number?,
    -- 
    life: number?,
    -- 
    wait: number?,
    -- 
    sway: number?,
    -- 
    tag: string?,
}

-- What a look is told of a tile of a block that broke (block broke, #5311), as it stood before it broke.
export type Breaking = {
    -- 
    colours: {Colour},
    -- 
    block: Rect,
    -- 
    picture: string,
    -- 
    kinds: {string},
}

-- What a look is told of the room hurting the player (player burned, #5311).
export type Burn = {
    -- 
    source: string,
}

-- What a look is told of an enemy's death (enemy died, #5311), as it was when it died.
export type Death = {
    -- 
    body: Rect?,
    -- 
    definition: string,
    -- 
    death: string,
    -- 
    colours: {Colour},
    -- 
    enemy: SeenEnemy,
    -- 
    frozen: boolean,
    -- 
    hit: KillingHit?,
    -- 
    pictures: {SeenPicture},
}

-- What a look is told of a drop left in the room (drop made, #5311).
export type DropMade = {
    -- 
    drop: SeenPickup,
    -- 
    enemy: SeenEnemy?,
}

-- An escape's countdown as the HUD shows it (hud facts).
export type HudCountdown = {
    -- 
    x: number,
    -- 
    y: number,
    -- 
    width: number,
    -- 
    height: number,
    -- 
    shown_for: number,
    -- 
    left: number,
    -- 
    bright: number,
}

-- The player's death as it is played (hud facts), by the updates of the game: the look clock holds through most of it.
export type HudDeath = {
    -- 
    played_for: number,
    -- 
    ending_for: number?,
}

-- The player's energy as the HUD draws it now (hud facts), each thing it draws of it by the rectangle it takes up within its dark edge.
export type HudEnergy = {
    -- 
    tanks: {Rect},
    -- 
    figures: {Rect},
    -- 
    reserves: {Rect},
    -- 
    auto: Rect?,
    -- 
    amount: number,
    -- 
    shown: number,
}

-- What the HUD shows, as a look of the HUD sees it, as the HUD was last brought up to date. Its places are in the HUD's own pixels, which are the display's, with nought at the corner of the standard screen.
export type Hud = {
    -- 
    view: Rect,
    -- 
    parts: {HudPart},
    -- 
    top: HudTop,
    -- 
    countdown: HudCountdown?,
    -- 
    selected: HudItem?,
    -- 
    carried: {string},
    -- 
    works: {HudWork},
    -- 
    low_energy: boolean,
    -- 
    update: number,
    -- 
    hurt_at: number,
    -- 
    pausing: boolean,
    -- 
    death: HudDeath?,
    -- 
    pause: HudPause?,
    -- 
    stations: {HudStation},
    -- 
    raining: boolean,
    -- 
    energy: HudEnergy,
    -- 
    map: SeenMap?,
    -- 
    moved: HudMoved,
    -- 
    name: HudName?,
}

-- A figure of her energy the HUD writes, as a look is told of it: the game writes the figures, at rest and as they roll.
export type HudFigure = {
    -- 
    shows: number,
    -- 
    x: number,
    -- 
    y: number,
    -- 
    colour: Colour,
}

-- An item's icon on the HUD (hud facts).
export type HudItem = {
    -- 
    x: number,
    -- 
    y: number,
    -- 
    width: number,
    -- 
    height: number,
    -- 
    counted: boolean,
}

-- A line of a page of words (hud page).
export type HudLine = {
    -- 
    x: number,
    -- 
    y: number,
    -- 
    width: number,
    -- 
    height: number,
    -- 
    from: number,
}

-- How far the HUD lies from its place as it moves with the player (hud facts), each part by its depth.
export type HudMoved = {
    -- 
    energy: HudShift,
    -- 
    middle: HudShift,
    -- 
    map: HudShift,
}

-- A line of a name on the HUD (hud naming).
export type HudNameLine = {
    -- 
    text: string,
    -- 
    x: number,
    -- 
    y: number,
    -- 
    lettering: string,
    -- 
    colour: Colour,
}

-- The name of the area, the station or the boss the player has come to, as it shows now (hud facts).
export type HudName = {
    -- 
    lines: {HudNameLine},
    -- 
    rules: {Rect},
    -- 
    rule_colour: Colour,
    -- 
    words: string,
    -- 
    under: string,
    -- 
    boss: boolean,
    -- 
    reads: boolean,
    -- 
    updates: number,
    -- 
    lasts: number,
    -- 
    middle: number,
    -- 
    rule: number,
    -- 
    two_lines: boolean,
    -- 
    under_strip: boolean,
    -- 
    takes: Rect,
}

-- A page of words the game shows in the style of the HUD, as a look of the HUD draws it (`draw_page`, #5311): its words are in the picture the look's pens read the HUD by. Its places are in the pixels of the screen it is shown on.
export type HudPage = {
    -- 
    name: string,
    -- 
    lines: {HudLine},
    -- 
    shown_for: number,
    -- 
    within: number?,
    -- 
    ending_for: number?,
    -- 
    view: Rect?,
}

-- A part of what the HUD always shows (hud facts).
export type HudPart = {
    -- 
    x: number,
    -- 
    y: number,
    -- 
    width: number,
    -- 
    height: number,
    -- 
    glows: boolean,
}

-- A pause as it comes on and goes (hud facts): the screen darkens over play, the pause screen comes out of the dark, and each goes as it came.
export type HudPause = {
    -- 
    dimmed: number,
    -- 
    shown: number,
    -- 
    going: boolean,
}

-- How far a part of the HUD lies from its place (hud moved), in whole pixels.
export type HudShift = {
    -- 
    x: number,
    -- 
    y: number,
}

-- A station of the room (hud facts), in the room's pixels.
export type HudStation = {
    -- 
    does: "saves" | "reveals_map" | "refills",
    -- 
    refills: {string},
    -- 
    x: number,
    -- 
    y: number,
    -- 
    width: number,
    -- 
    height: number,
}

-- A tank of energy the HUD shows, as a look that draws her energy's tanks in the game's place is handed it.
export type HudTank = {
    -- 
    full: boolean,
    -- 
    x: number,
    -- 
    y: number,
}

-- What the HUD draws a full tank of energy with, or an empty one: a picture, or a square.
export type HudTankLook = {
    -- 
    picture: string?,
    -- 
    width: number,
    -- 
    height: number,
    -- 
    colour: Colour,
    -- 
    glow: string?,
}

-- The place at the top of the display for what the HUD shows now and then (hud facts).
export type HudTop = {
    -- 
    x: number,
    -- 
    y: number,
    -- 
    under_map: boolean,
}

-- What a station of the room is at (hud facts).
export type HudWork = {
    -- 
    message: string,
    -- 
    done: number,
    -- 
    tells: boolean,
}

-- The hit that emptied an enemy's health, as a look is told it with the enemy's death (death facts, #5311).
export type KillingHit = {
    -- 
    way_x: number,
    -- 
    way_y: number,
    -- 
    kinds: {string},
    -- 
    by_x: number?,
    -- 
    by_y: number?,
}

-- What a look is told of the player's landing (player landed, #5311), as it was when they landed.
export type Landing = {
    -- 
    speed: number,
}

-- What a light a look makes has beyond its place, reach, strength and colour, as the game's own lights have these things: each left out it has not.
export type LightOptions = {
    -- 
    down: number?,
    -- 
    shadows: boolean?,
    -- 
    air: boolean?,
}

-- A body at a room's liquid, the player's or an enemy's near its surface, as a look sees it (seen liquid, #5478): where it lies in the liquid now, and where it lay as the frame before was drawn.
export type LiquidBody = {
    -- 
    x: number,
    -- 
    reach: number,
    -- 
    under: number,
    -- 
    deep: number,
    -- 
    x_was: number,
    -- 
    reach_was: number,
    -- 
    under_was: number,
}

-- Something a splash of a room's liquid threw up, on its way back down to the surface, as a look sees it (seen liquid, #5478): one of its drops, or the jet of a plunge and the drop its top breaks off as.
export type LiquidDrop = {
    -- 
    x: number,
    -- 
    lands: number,
    -- 
    weight: number,
}

-- What a look is told of the player's feet crossing the room's liquid (player entered liquid, player left liquid, #5311).
export type LiquidCrossing = {
    -- 
    kind: string,
}

-- One of the last splashes thrown up of a room's liquid, as a look sees it (seen liquid, #5478): where feet broke its surface or a head came up through it, or a little spray as feet came out or waded.
export type LiquidSplash = {
    -- 
    x: number,
    -- 
    at: number,
    -- 
    high: number,
    -- 
    along: number,
    -- 
    reach: number,
    -- 
    down: number,
    -- 
    spray: boolean,
    -- 
    update: number,
}

-- How a room's liquid is thrown up, as a look sees it (seen liquid, #5478).
export type LiquidSplashing = {
    -- 
    crown: number,
    -- 
    drops: number,
    -- 
    jets: boolean,
    -- 
    cools: boolean,
}

-- One of the last points of the player's way under a room's water, as a look sees it (seen liquid, #5478).
export type LiquidWayPoint = {
    -- 
    x: number,
    -- 
    y: number,
    -- 
    at: number,
    -- 
    speed: number,
}

-- A colour as a look is given it and gives it: red, green and blue, each from 0 to 1.
export type Colour = {
    -- 
    red: number,
    -- 
    green: number,
    -- 
    blue: number,
}

-- A rectangle of a room, as a look sees it: its top left corner and its size, in the room's pixels.
export type Rect = {
    -- 
    x: number,
    -- 
    y: number,
    -- 
    width: number,
    -- 
    height: number,
}

-- A cell of an area's map as a look sees it (seen map, #5461).
export type MapCell = {
    -- 
    column: number,
    -- 
    row: number,
    -- 
    secret: boolean,
    -- 
    explored: boolean,
    -- 
    revealed: boolean,
    -- 
    picture: string,
    -- 
    picture_x: number,
    -- 
    picture_y: number,
    -- 
    walled: {MapGap},
}

-- The gap of a way out of a cell of a map (map cell) that is walled up: the map draws over it the wall's pixel just before it.
export type MapGap = {
    -- 
    edge: "left" | "right" | "top" | "bottom",
    -- 
    from: number,
    -- 
    length: number,
}

-- A button's key drawn among a message's words (message line), which the band goes on drawing beneath what a look draws.
export type MessageKey = {
    -- 
    letter: string?,
    -- 
    x: number,
    -- 
    y: number,
    -- 
    width: number,
    -- 
    height: number,
}

-- A letter of a message's words, as the band writes it (message line): `pen:words(letter.text, letter.x, letter.y, letter.lettering)` writes it where the band does.
export type MessageLetter = {
    -- 
    text: string,
    -- 
    x: number,
    -- 
    y: number,
    -- 
    width: number,
    -- 
    top: number,
    -- 
    height: number,
    -- 
    lettering: string,
    -- 
    colour: Colour,
}

-- A line of a message's words (seen message).
export type MessageLine = {
    -- 
    part: "title" | "use" | "description" | "answers",
    -- 
    x: number,
    -- 
    y: number,
    -- 
    width: number,
    -- 
    height: number,
    -- 
    letters: {MessageLetter},
    -- 
    keys: {MessageKey},
}

-- How the room's terrain pulls down at a pixel, as sand does, as a look sees it (`room:pull_at`, #5311).
export type Pull = {
    -- 
    speed: number,
    -- 
    holds_up: boolean,
    -- 
    stops_vertical_speed: boolean,
}

-- A pixel of a picture a thing of the game showed, as a look sees it (seen picture, #5311).
export type SeenPixel = {
    -- 
    x: number,
    -- 
    y: number,
    -- 
    colour: Colour,
}

-- What a look is told of a thing something happened to, as it was then, since it may be gone or changed by the time a look is told: an enemy frozen or thawed, an item or a drop taken, or the thing a cue of the game's was shown of; and what a look sees of an item lying in the open as it asks (seen room).
export type Thing = {
    -- 
    body: Rect?,
    -- 
    colours: {Colour},
}

-- What a look is told of the player's jump off a wall (player wall jumped, #5311), as it was when they jumped.
export type WallJump = {
    -- 
    body: Rect,
}

-- Where water drips from a ceiling, in the room's pixels (seen drips).
export type DripPlace = {
    -- 
    x: number,
    -- 
    y: number,
}

-- Where the ground lies beneath a tile of a room, as a low haze is laid over it (seen fog).
export type FogGround = {
    -- 
    top: number,
    -- 
    fall: number,
}

-- One of the pictures of an enemy crumbling to dust (dust crumble), as it comes apart, as a look of its dust sees it (seen crumble dust).
export type CrumblePiece = {
    -- 
    x: number,
    -- 
    y: number,
    -- 
    wide: number,
    -- 
    ends: number,
}

-- What the end of the grapple beam's line met, as a mod's code is asked whether the line takes hold of it (grapple attaches).
export type GrappleMet = {
    -- 
    type: "terrain" | "enemy" | "object",
    -- 
    x: number,
    -- 
    y: number,
    -- 
    definition: string?,
    -- 
    enemy: Enemy?,
    -- 
    object: Object?,
}

-- A cell of a map, as a column and a row.
export type Cell = {
    -- 
    x: number,
    -- 
    y: number,
}

-- Where Samus arriving through an exit is held across her screen in a layout (clamps, arrival clamp).
export type Clamp = {
    -- 
    room: string,
    -- 
    exit: string,
    -- 
    least: number,
    -- 
    most: number,
}

-- The escape from Zebes in a layout (escape, laid escape).
export type Escape = {
    -- 
    records_as_it_begins: {string},
    -- 
    stations_save: boolean,
    -- 
    beam_also_carries: {string},
    -- 
    time: number?,
}

-- An exit of the world (mode world): a door, or another way out of a room, as a fall through sand.
export type Exit = {
    -- 
    room: string,
    -- 
    name: string,
    -- 
    leads_to_room: string?,
    -- 
    leads_to_exit: string?,
    -- 
    way: "right" | "left" | "down" | "up"?,
    -- 
    samus_step: number,
    -- 
    caps: {string},
    -- 
    cell_at: Cell?,
    -- 
    left_from: Cell?,
}

-- What stands at an exit in a layout (heads, exit head).
export type Head = {
    -- 
    room: string,
    -- 
    exit: string,
    -- 
    data_file: string,
    -- 
    remembered_as: string,
    -- 
    plain_once: string,
    -- 
    scene_holds: boolean,
}

-- A place an item lies, and the item type that lies there.
export type ItemPlace = {
    -- 
    place: string,
    -- 
    type: string,
}

-- What an item type gives the one who takes it.
export type ItemType = {
    -- 
    file: string,
    -- 
    grants_equipment: string,
    -- 
    expands: string,
    -- 
    expands_by: number,
}

-- Where an area lies on one map of the world (joined at): how far its own map's cells are moved there.
export type Joined = {
    -- 
    area: string,
    -- 
    x: number,
    -- 
    y: number,
}

-- The world laid out anew, as a way to play's code gives it as its game begins: what play reads of it (world layout). The game reads only this, and never calls the code during play.
export type Layout = {
    -- 
    leads: {Lead},
    -- 
    items: {ItemPlace},
    -- 
    places: {Place},
    -- 
    joined_at: {Joined}?,
    -- 
    shapes: {Shape}?,
    -- 
    heads: {Head}?,
    -- 
    clamps: {Clamp}?,
    -- 
    objectives: {Objective}?,
    -- 
    escape: Escape?,
}

-- Where an exit leads in a layout (mode layout).
export type Lead = {
    -- 
    room: string,
    -- 
    exit: string,
    -- 
    to_room: string?,
    -- 
    to_exit: string?,
}

-- An objective of a layout (objectives, layout objective).
export type Objective = {
    -- 
    done: string,
    -- 
    words: string,
    -- 
    kind: string,
    -- 
    room: string,
    -- 
    cells: {Cell},
}

-- Where a room lies on the maps in a layout (mode layout).
export type Place = {
    -- 
    room: string,
    -- 
    area: string,
    -- 
    map_x: number,
    -- 
    map_y: number,
}

-- A room of the world (mode world).
export type Room = {
    -- 
    scene: string,
    -- 
    area: string,
    -- 
    map_x: number,
    -- 
    map_y: number,
    -- 
    cell_width: number,
    -- 
    cell_height: number,
    -- 
    cells: {Cell},
}

-- The cells a room takes in a layout (shapes).
export type Shape = {
    -- 
    room: string,
    -- 
    cells: {Cell},
}

-- The world as its rooms' scenes give it, as a way to play's code reads it`): its rooms, its exits, the places items lie and what each item type gives. Read-only: code that lays the world out anew gives the game a layout (mode layout).
export type World = {
    -- 
    rooms: {Room},
    -- 
    exits: {Exit},
    -- 
    item_places: {ItemPlace},
    -- 
    item_types: {ItemType},
}

-- What an enemy is. The base owns what every enemy has: health, reacting to a hit, being hurt and stunned, statuses such as frozen, dying and what it leaves, hurting the player on contact, its timelines and its shots, and being stepped by its room. A particular enemy adds only its own behaviour. A boss is an enemy too: one scene, its parts child nodes with their own hurtboxes.
export type Enemy = {
    -- The energy it has left.
    energy: (self: Enemy) -> number,
    -- The energy it began with.
    most_energy: (self: Enemy) -> number,
    -- Where the player is.
    player_position: (self: Enemy) -> (number, number),
    -- Turns it to face the other way.
    turn_round: (self: Enemy) -> (),
    -- Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.
    --   distance: How far, in pixels; less than nothing for leftward.
    --   Gives: Whether the room's blocks stopped it short.
    move_across: (self: Enemy, distance: number) -> boolean,
    -- Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.
    --   distance: How far, in pixels; less than nothing for upward.
    --   Gives: Whether the room's blocks stopped it short.
    move_down: (self: Enemy, distance: number) -> boolean,
    -- Walks it across by `distance`, rightward or, where that is less than nothing, leftward: as move_across does, and where it stood on ground that falls away it is kept on it. Says whether the room's blocks stopped it.
    --   distance: How far, in pixels; less than nothing for leftward.
    --   Gives: Whether the room's blocks stopped it short.
    walk: (self: Enemy, distance: number) -> boolean,
    -- Whether it stands on the room's blocks.
    is_on_ground: (self: Enemy) -> boolean,
    -- Shows or hides it, as one that blinks is. Only what is seen changes.
    --   shown: True to show it, false to hide it.
    set_shown: (self: Enemy, shown: boolean) -> (),
    -- Gives it `amount` of its energy back, up to what it began with.
    --   amount: How much energy, a whole number from 0 up.
    restore_energy: (self: Enemy, amount: number) -> (),
    -- Leaves an effect, the timeline `file`, at `at`.
    --   file: The timeline's data file, by its path, as "effects/dud_shot.json".
    --   at_x: Where in the room it is left. Across.
    --   at_y: Where in the room it is left. Down.
    leave_effect: (self: Enemy, file: string, at_x: number, at_y: number) -> (),
    -- Where it is, exactly.
    position: (self: Enemy) -> (number, number),
    -- Sets it: where it is, exactly.
    --   x: Where it is, exactly. Across.
    --   y: Where it is, exactly. Down.
    set_position: (self: Enemy, x: number, y: number) -> (),
    -- Its speed.
    velocity: (self: Enemy) -> (number, number),
    -- Sets it: its speed.
    --   x: Its speed. Across.
    --   y: Its speed. Down.
    set_velocity: (self: Enemy, x: number, y: number) -> (),
    -- The way it faces.
    facing: (self: Enemy) -> "left" | "right",
    -- Sets it: the way it faces.
    --   facing: The way it faces.
    set_facing: (self: Enemy, facing: "left" | "right") -> (),
    -- The room it is in.
    room: (self: Enemy) -> Room,
    -- The status it is in, by name; empty for none.
    status: (self: Enemy) -> string,
    -- How many more updates the enemy's status lasts; none when it is in no status.
    status_updates_left: (self: Enemy) -> number,
    -- Whether it has been destroyed.
    is_dead: (self: Enemy) -> boolean,
    -- How many turns it has taken while awake before the one it is taking: its first turn reads none. The count moves on once the turn's behaviour has been played, a hurt's or a frozen turn too, and before its timeline moves on, so a cue reads the turn counted. Play begun where another left off takes up its count.
    updates: (self: Enemy) -> number,
    -- The name of the timeline it is showing; empty for none.
    playing: (self: Enemy) -> string,
    -- Whether the timeline it is showing, one that does not loop, has played through.
    animation_is_over: (self: Enemy) -> boolean,
    -- The side of it the player is on, by whole pixels: left when the player's whole pixel across is less than its own, right otherwise, so right when the two are in the same pixel.
    toward_player: (self: Enemy) -> "left" | "right",
    -- Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.
    --   name: The timeline, by its name among the definition's `timelines`.
    --   restart: Whether it begins again where it is the one showing already; it goes on when not given.
    play: (self: Enemy, name: string, restart: boolean?) -> (),
    -- Launches one of its shots from `at` at `velocity`, and returns the projectile. The shot begins on the whole pixels of the place given, whatever part of a pixel the enemy's own place lends it, which keeps a shot's path the same wherever the enemy stands within its pixel; with `keeps_part_pixel` it begins exactly there, part of a pixel and all, for a kind that asks it.
    --   shot: The shot, by its name among the definition's `shots`.
    --   at_x: Where in the room it is launched from. Across.
    --   at_y: Where in the room it is launched from. Down.
    --   velocity_x: Its speed across and down, in pixels an update. Across.
    --   velocity_y: Its speed across and down, in pixels an update. Down.
    --   keeps_part_pixel: Whether it begins exactly there, and not on the whole pixel; on the whole pixel when not given.
    --   Gives: The shot launched. One the room had no place for is in no room: it has ended.
    fire: (self: Enemy, shot: string, at_x: number, at_y: number, velocity_x: number, velocity_y: number, keeps_part_pixel: boolean?) -> Shot,
    -- Asks for a sound, with a priority for a name that does not say its own.
    --   sound: The sound, by its name: its file is `sounds/`, the name, and `.ogg`.
    --   priority: How readily it gives way where many of the game's own sounds wait; normal when not given.
    sound: (self: Enemy, sound: string, priority: "when_idle" | "low" | "normal" | "high" | "essential"?) -> (),
    -- Makes the enemy flash for `updates` updates, as a hit that hurt it does.
    --   updates: For how many updates, sixty to a second.
    flash_for: (self: Enemy, updates: number) -> (),
    -- Makes it one no hit can land on for `updates` updates, as after a hit whose reaction says so.
    --   updates: For how many updates, sixty to a second; 0 ends it.
    be_unhittable_for: (self: Enemy, updates: number) -> (),
    -- Destroys the enemy: it is recorded as gone and taken out of its room, and it leaves its remains, which play its death and then leave its drop. One with no death to play leaves its drop at once. The death is the one its data gives for what destroyed it.
    die: (self: Enemy) -> (),
    -- Puts the enemy in a status for a number of updates. Frozen, it stops and blocks and carries: by its solid collider, or, having none, by one the shape of its body.
    --   status: The status, by its name, as "frozen".
    --   updates: For how many updates, sixty to a second.
    begin_status: (self: Enemy, status: string, updates: number) -> (),
    -- Shakes the enemy where it is shown: for the next `shows` updates it is shown a pixel to the right or to the left by turns, by its own count of turns. Only what is seen moves: it is met where it is.
    --   shows: For how many updates, sixty to a second.
    shake_for: (self: Enemy, shows: number) -> (),
    -- Strikes the player with the enemy's body for `damage`, as its touch does: they are knocked away from it, unless they are safe from hits or their own body is an attack, which strikes the enemy. Returns whether it hurt them.
    --   damage: The energy it takes before the player's suits lessen it, a whole number from 0 up.
    --   Gives: Whether it hurt the player: false where they were safe from hits, or struck the enemy instead.
    strike_player: (self: Enemy, damage: number) -> boolean,
    [string]: any,
}

-- A temporary drop lying in a room. It gives itself to the player when they touch it, and is gone when its time runs out; taken or run out, the place it held is held a pause longer (hold place of). It records nothing in progress; a permanent upgrade is an item, not a pickup.
export type Pickup = {
    -- Where its middle is, exactly.
    position: (self: Pickup) -> (number, number),
    -- Sets it: where its middle is, exactly.
    --   x: Where its middle is, exactly. Across.
    --   y: Where its middle is, exactly. Down.
    set_position: (self: Pickup, x: number, y: number) -> (),
    [string]: any,
}

-- The engine's player controller: what a metroidvania's player character is. It owns the player's place and speed, facing and aim, what they are doing, their inventory and weapons, and their hurt and invincible state. It turns input into movement and actions, moves with the room's mover, fires, takes hits, collects, and applies to itself what the room reports. It knows no enemy, room object or item by type. A game's player is this, plus what is its own.
export type Player = {
    -- Whether the equipment the player has on lets them do `ability`.
    --   ability: The ability, by its name, as "high_jump".
    --   Gives: Whether they can.
    can: (self: Player, ability: string) -> boolean,
    -- Whether the player owns `equipment`.
    --   equipment: The equipment, by its name, as "double_jump".
    --   Gives: Whether they own it, switched on or not.
    owns: (self: Player, equipment: string) -> boolean,
    -- Gives the player `equipment`, switched on.
    --   equipment: The equipment, by its name, as "double_jump".
    grant: (self: Player, equipment: string) -> (),
    -- How much of `what` the player has: "energy", "rockets" and the others their data names.
    --   what: The amount, by its name, as "rockets".
    --   Gives: How much of it they have now.
    amount: (self: Player, what: string) -> number,
    -- The most of `what` the player can hold.
    --   what: The amount, by its name, as "rockets".
    --   Gives: The most of it they can hold.
    capacity: (self: Player, what: string) -> number,
    -- Gives the player `quantity` of `what`, up to the most they can hold.
    --   what: The amount, by its name, as "rockets".
    --   quantity: How much is given.
    add: (self: Player, what: string, quantity: number) -> (),
    -- Makes the most of `what` the player can hold `by` more, and gives them as much.
    --   what: The amount, by its name, as "rockets".
    --   by: How many more can be held, and are given.
    expand: (self: Player, what: string, by: number) -> (),
    -- Takes `quantity` of `what` from the player, and says whether they had it: where they had not, none is taken.
    --   what: The amount, by its name, as "rockets".
    --   quantity: How much is taken.
    --   Gives: Whether they had it, and it was taken.
    spend: (self: Player, what: string, quantity: number) -> boolean,
    -- Whether the player holds `action`: "left", "jump", "attack" and the others their bindings name.
    --   action: The action, by its name, as "jump".
    --   Gives: Whether it is held on this update.
    holds: (self: Player, action: string) -> boolean,
    -- Whether the player began to hold `action` on this update.
    --   action: The action, by its name, as "jump".
    --   Gives: Whether it was pressed on this update and not before.
    pressed: (self: Player, action: string) -> boolean,
    -- The player's speed across and down, an update.
    speed: (self: Player) -> (number, number),
    -- Sets it: the player's speed across and down, an update.
    --   x: The player's speed across and down, an update. Across.
    --   y: The player's speed across and down, an update. Down.
    set_speed: (self: Player, x: number, y: number) -> (),
    -- Moves the player across by `distance` as far as the room lets them, and says whether it stopped them: for a state of code's.
    --   distance: How far, in pixels; less than nothing for leftward.
    --   Gives: Whether something stopped them short.
    move_across: (self: Player, distance: number) -> boolean,
    -- Moves the player down by `distance`, or up where that is less than nothing, as far as the room lets them, and says whether it stopped them: for a state of code's.
    --   distance: How far, in pixels; less than nothing for upward.
    --   Gives: Whether something stopped them short.
    move_down: (self: Player, distance: number) -> boolean,
    -- Whether the player is in control of themselves, one thrown up by their own bomb among them: not while a hit throws them, they are dying, or a move of theirs runs its course whatever they press. Held by something, whether they were as it took hold; a hit's throw is stopped by the hold, and does not count.
    is_in_control: (self: Player) -> boolean,
    -- Puts the player in the state that is the code `file`, a path in the mod, until it finishes.
    --   file: The file of code, by its path in the mod, as "code/lifted.luau".
    enter_state: (self: Player, file: string) -> (),
    -- Where the player is, exactly.
    position: (self: Player) -> (number, number),
    -- Sets it: where the player is, exactly.
    --   x: Where the player is, exactly. Across.
    --   y: Where the player is, exactly. Down.
    set_position: (self: Player, x: number, y: number) -> (),
    -- Starts the player rising at `speed`.
    --   speed: The speed upward, in pixels an update.
    rise: (self: Player, speed: number) -> (),
    -- The way the player faces.
    facing: (self: Player) -> "left" | "right",
    -- Sets it: the way the player faces.
    --   facing: The way the player faces.
    set_facing: (self: Player, facing: "left" | "right") -> (),
    -- The form the player's body is in, by name.
    form: (self: Player) -> string,
    -- The room the player is in.
    room: (self: Player) -> Room,
    -- Whether the player is dying: their energy is gone, nothing saved them, and the game plays their death.
    is_dying: (self: Player) -> boolean,
    -- Whether the player cannot be hurt just now, having just been hurt.
    is_invincible: (self: Player) -> boolean,
    -- Whether the player stands on terrain or a solid.
    is_on_ground: (self: Player) -> boolean,
    -- Makes the player unable to be hurt for `updates` updates, as after a hit.
    --   updates: For how many updates, sixty to a second; 0 ends it.
    be_invincible_for: (self: Player, updates: number) -> (),
    -- Brings the player's own speed across to rest and makes them steered. A dash is left as it is.
    come_to_rest: (self: Player) -> (),
    [string]: any,
}

-- Something launched to deliver a hit, living on its own once launched. It moves, hits what it meets, and removes itself. It never decides what its target does about the hit, and never knows what its target is. How it behaves is its projectile settings; a projectile with behaviour no setting gives is a class on this one.
export type Shot = {
    -- Ends it where it is, leaving what its data says it leaves.
    end_now: (self: Shot) -> (),
    -- Moves it across by `distance`, for one its code moves itself, until the room's blocks are in the way, and says whether they were.
    --   distance: How far, in pixels; less than nothing for leftward.
    --   Gives: Whether the room's blocks stopped it short.
    move_across: (self: Shot, distance: number) -> boolean,
    -- Moves it down by `distance`, or up where that is less than nothing, for one its code moves itself, until the room's blocks are in the way, and says whether they were.
    --   distance: How far, in pixels; less than nothing for upward.
    --   Gives: Whether the room's blocks stopped it short.
    move_down: (self: Shot, distance: number) -> boolean,
    -- Shows or hides it, as one that flickers is. Only what is seen changes.
    --   shown: True to show it, false to hide it.
    set_shown: (self: Shot, shown: boolean) -> (),
    -- Where it is, exactly.
    position: (self: Shot) -> (number, number),
    -- Sets it: where it is, exactly.
    --   x: Where it is, exactly. Across.
    --   y: Where it is, exactly. Down.
    set_position: (self: Shot, x: number, y: number) -> (),
    -- Its speed.
    velocity: (self: Shot) -> (number, number),
    -- Sets it: its speed.
    --   x: Its speed. Across.
    --   y: Its speed. Down.
    set_velocity: (self: Shot, x: number, y: number) -> (),
    -- The room it is in.
    room: (self: Shot) -> Room,
    -- Whether it has ended.
    has_ended: (self: Shot) -> boolean,
    -- How many updates it has been in its room.
    age: (self: Shot) -> number,
    -- Starts the projectile on another timeline, by its data file.
    --   file: The timeline's data file, by its path, as "effects/dud_shot.json".
    play_timeline: (self: Shot, file: string) -> (),
    [string]: any,
}

-- What code may give for a thing of the kind "shot"; each left out does as the game does.
export type ShotCode = {
    -- Called once as the projectile enters its room.
    --   room: The room it enters.
    on_launched: ((self: Shot, room: Room) -> ())?,
    -- Called for each cue the projectile's timeline reaches, but a cue of its size, which the projectile takes itself. A projectile of its own class acts on its cues here.
    --   room: The room it is in.
    --   cue: The cue, as the timeline's step writes it.
    on_cue: ((self: Shot, room: Room, cue: string) -> ())?,
    -- Called each update before the projectile changes speed and travels. A projectile of its own class acts here.
    --   room: The room it is in.
    before_travel: ((self: Shot, room: Room) -> ())?,
    -- Whether the projectile's own class moves it (in before travel, as by move against terrain), so that its speed carries it nowhere of itself: it then only meets what is where its class left it. Its speed is still its speed, for whatever reads it.
    moves_itself: ((self: Shot) -> boolean)?,
    -- Called as the projectile is stopped by terrain or a solid, before it ends.
    --   room: The room it is in.
    on_met_terrain: ((self: Shot, room: Room) -> ())?,
    -- Called as the projectile ends, after it has left what its settings say it leaves.
    --   room: The room it is in.
    on_ended: ((self: Shot, room: Room) -> ())?,
    [string]: any,
}

-- A mod's look shown in a room, with the HUD or with a message: its pens, at their depths among the room's pictures, and its code, where it has any, which is asked to `step` once for each update of the look clock, after the update has been played and never within it, and to `draw` once for each frame shown, however many updates the frame played. It sees the game, and cannot touch it: all it is given is a look's, its chance is its own, and its clock is the look clock.
export type Look = {
    -- Within a function `draw_<name>` or `load_<name>`, has the next one down do its part: a lower mod's look of the same function, or the game's own, and under them all the thing's own picture, or the game's own thing only looked at made in its place.
    draw_base: (self: Look) -> (),
    -- Within a function `draw_<name>`, whether `draw_base` would have a look beneath draw the thing in the game's place, a lower mod's look of the same function or the game's own, rather than the thing draw its own picture; nothing is drawn in asking.
    --   Gives: Whether a look beneath draws it.
    base_draws: (self: Look) -> boolean,
    -- The look's pass of the name its data gives it.
    --   name: The pass's name in the look's data.
    --   Gives: The pass.
    pass: (self: Look, name: string) -> Pass,
    -- Throws a bit of one of the look's kinds of bit, `bits/<kind>.json` in its folder, which the engine moves from then on.
    --   kind: The kind, by its file's name in the look's `bits` folder, without ".json".
    --   x: How far across the room it is thrown from.
    --   y: How far down the room it is thrown from.
    --   speed_x: How fast it moves across, in pixels an update; right is more.
    --   speed_y: How fast it moves down, in pixels an update; down is more.
    --   own: What this bit has of its own in place of its kind's: its colours, size, life, wait and sway, and a tag to take it back by; nil for all as its kind has them.
    throw: (self: Look, kind: string, x: number, y: number, speed_x: number?, speed_y: number?, own: Throw?) -> (),
    -- Takes back every bit the look threw with a tag that has been thrown and is not gone, of whatever kind, resting or flying: they are gone from the engine's bits from now, for the look to draw on as something else.
    --   tag: The tag they were thrown with (`throw`'s `tag`).
    --   Gives: Where each lay and its colour, kind by kind in the order each kind was first thrown, and each kind's in the order they were thrown; none where none is left.
    take_back: (self: Look, tag: string) -> {BitTaken},
    -- Makes a picture of the look's own from colours its code worked out, which its pens draw (`pen:picture_made`) and their shaders read as any picture they draw, a texel a pixel: so many numbers a shader works from, put once into its channels. It is written once, now, and goes with the look.
    --   width: How many pixels across it is.
    --   height: How many pixels down it is.
    --   pixels: The colour of each of its pixels, row by row from its top, each wholly drawn; each channel is held as one of a picture's 256 steps.
    --   Gives: The picture.
    make_picture: (self: Look, width: number, height: number, pixels: {Colour}) -> LookPicture,
    -- Has a sound heard from its start, in place of any the look played before it that still sounds, at the volume the player set for sounds: on a channel of the look's own, apart from every sound the game asks for. Nothing of play waits on it or is changed by it, and it stays on while play is held to the game's own. What still sounds of it stops as the look goes.
    --   sound: The sound, one of the game's or of the mod's own, by its name: its file is `sounds/`, the name, and `.ogg`.
    --   gain: How many times as loud as it is it is heard.
    play_sound: (self: Look, sound: string, gain: number?) -> (),
    -- The look's pen of the name its data gives it.
    --   name: The pen's name in the look's data.
    --   Gives: The pen.
    pen: (self: Look, name: string) -> Pen,
    -- The room it is shown in.
    room: (self: Look) -> SeenRoom,
    -- What the HUD shows, for a look of the HUD.
    hud: (self: Look) -> Hud,
    -- The message it is shown with, for a look of a message.
    message: (self: Look) -> SeenMessage,
    -- For a look of a message, has the message's words drawn again once this update's `step` is over: they are drawn anew only as this asks, and as the answer chosen moves.
    redraw: (self: Look) -> (),
    -- For a look of a message, within `draw_message_words`, says how far across what it draws of one of the message's lines reaches, where that is past the line's own end: the band, which shows each line no further than it reaches, shows it so far, as it is typed and after, and is dark under it. It holds until the words are drawn again. How long the line takes to be typed is as it was.
    --   line: The line, by its place among the message's lines, the first being 1.
    --   right: How far across the standard screen it reaches, as the line's own place is told.
    reaches: (self: Look, line: number, right: number) -> (),
    -- Has a piece of music heard once from its start, over play's own, which goes on much quieter and comes back as the piece ends, at the volume the player set for music. One is heard at a time: it is in place of any a look played before it. Nothing of play waits on it or is changed by it, and TAS SYNC leaves it on. It stops as the look goes, and where play's music changes, as for a boss or an item's fanfare.
    --   music: The piece, [one of the game's](names.md#music) or of the mod's own, by its name: its file is `music/`, the name, and `.ogg`, or [`.notes.json`](world.md#musicnotesdata) for one written as its notes, or a player's own track of it.
    --   gain: How many times as loud as it is it is heard.
    play_music: (self: Look, music: string, gain: number?) -> (),
    -- Some of the game's words, or of the mod's own from its `languages` folder, in the player's language.
    --   name: The words, by their name.
    --   Gives: The words.
    words: (self: Look, name: string) -> string,
    -- How wide words are in one of the game's letterings, in pixels.
    --   text: The words, as they are to be written.
    --   lettering: The lettering, by its data file, as `pen:words` takes it.
    --   Gives: Their width.
    width_of: (self: Look, text: string, lettering: string) -> number,
    -- The look clock, in seconds: what the shaders are given as `game_time`. It holds while play is held.
    time: (self: Look) -> number,
    -- The look clock, in the updates of play counted since the game began, which never comes round to nought.
    updates: (self: Look) -> number,
    -- A number of the look's own chance, which is never play's, from 0 to just under 1.
    --   Gives: The number.
    random: (self: Look) -> number,
    -- A whole number of the look's own chance, which is never play's, from 0 to just under `bound`.
    --   bound: One more than the most it may be.
    --   Gives: The number.
    random_below: (self: Look, bound: number) -> number,
    -- Whether the display is as one of [the display's conditions](names.md#display-conditions) says.
    --   condition: The condition, by its name.
    --   Gives: Whether it holds.
    shows: (self: Look, condition: string) -> boolean,
    [string]: any,
}

-- What code may give for a thing of the kind "look"; each left out does as the game does.
export type LookCode = {
    -- A cue the game, or a mod's code that plays, has shown (shows), told after the update it was shown in.
    --   cue: The cue's name.
    --   x: How far across the room it was shown.
    --   y: How far down the room it was shown.
    --   thing: The thing it was shown of, as it was then; nil for a cue shown of nothing.
    on_cue: ((self: Look, cue: string, x: number, y: number, thing: Thing?) -> ())?,
    -- The player came down onto the ground, told after the update it happened in.
    --   x: How far across the room their feet are.
    --   y: How far down the room their feet are.
    --   landing: How fast they came down.
    on_player_landed: ((self: Look, x: number, y: number, landing: Landing) -> ())?,
    -- The player jumped off a wall, told after the update it happened in.
    --   x: How far across the room the side of their body against the wall is.
    --   y: How far down the room their feet are.
    --   jump: Their body as they jumped.
    on_player_wall_jumped: ((self: Look, x: number, y: number, jump: WallJump) -> ())?,
    -- The player's feet went into the room's liquid, told after the update it happened in.
    --   x: How far across the room they crossed its surface.
    --   y: How far down the room its surface is.
    --   liquid: The liquid's kind.
    on_player_entered_liquid: ((self: Look, x: number, y: number, liquid: LiquidCrossing) -> ())?,
    -- The player's feet came out of the room's liquid, told after the update it happened in.
    --   x: How far across the room they crossed its surface.
    --   y: How far down the room its surface is.
    --   liquid: The liquid's kind.
    on_player_left_liquid: ((self: Look, x: number, y: number, liquid: LiquidCrossing) -> ())?,
    -- The room hurt the player by its heat or its liquid, told after each update it does.
    --   x: How far across the room the middle of their body is.
    --   y: How far down the room the middle of their body is.
    --   burn: What of the room hurt them.
    on_player_burned: ((self: Look, x: number, y: number, burn: Burn) -> ())?,
    -- A block of the room's terrain broke, told after the update it broke in, once for each of its tiles.
    --   x: How far across the room the middle of the tile is.
    --   y: How far down the room the middle of the tile is.
    --   breaking: The picture the tile stood in and its colours, and the kinds of the hit that broke it.
    on_block_broke: ((self: Look, x: number, y: number, breaking: Breaking) -> ())?,
    -- An enemy died, told after the update it died in.
    --   x: How far across the room it stood.
    --   y: How far down the room it stood.
    --   death: Its body, its definition and the death its remains play.
    on_enemy_died: ((self: Look, x: number, y: number, death: Death) -> ())?,
    -- An enemy was frozen, told after the update it happened in.
    --   x: How far across the room it stands.
    --   y: How far down the room it stands.
    --   enemy: Its body and colours as it was frozen.
    on_enemy_frozen: ((self: Look, x: number, y: number, enemy: Thing) -> ())?,
    -- An enemy thawed and lives on, told after the update it happened in.
    --   x: How far across the room it stands.
    --   y: How far down the room it stands.
    --   enemy: Its body and colours as it thawed.
    on_enemy_thawed: ((self: Look, x: number, y: number, enemy: Thing) -> ())?,
    -- An item the player took has left the room, its message closed, told after the update it left in.
    --   x: How far across the room the middle of it lay.
    --   y: How far down the room the middle of it lay.
    --   item: What of the room it took up, and its colours, as it lay.
    on_item_taken: ((self: Look, x: number, y: number, item: Thing) -> ())?,
    -- A drop was left in the room, told after the update it was left in.
    --   x: How far across the room the middle of what it takes up is.
    --   y: How far down the room the middle of what it takes up is.
    --   made: The drop, and the enemy it came from.
    on_drop_made: ((self: Look, x: number, y: number, made: DropMade) -> ())?,
    -- The player took a drop, told after the update they took it in.
    --   x: How far across the room the middle of it lay.
    --   y: How far down the room the middle of it lay.
    --   drop: What of the room it took up, and its colours, as it lay.
    on_drop_taken: ((self: Look, x: number, y: number, drop: Thing) -> ())?,
    -- A drop's time ran out, untaken, told after the update it ran out in.
    --   x: How far across the room the middle of it lay.
    --   y: How far down the room the middle of it lay.
    --   drop: What of the room it took up, and its colours, as it lay.
    on_drop_ran_out: ((self: Look, x: number, y: number, drop: Thing) -> ())?,
    -- One update of the look clock has been played: what moves, moves. Called once for each, after the update. For a look of a message, one update of the message has passed, from the band's first showing until it is gone, the look clock standing while play is held under it.
    step: ((self: Look) -> ())?,
    -- A frame is about to be shown: what the look's pens draw is drawn, once for the frame. Each pen has begun again by now, holding nothing but what it covers. For a look of a message, its words are about to be drawn, which is not each frame.
    draw: ((self: Look) -> ())?,
    -- For a look of the HUD, a frame is about to be shown of a page of words the game shows in the style of the HUD, and it draws it, on pens of its own for the page; the HUD's `step` and `draw` are not called for it. Left out, the game shows its pages as with its own styles.
    --   page: The page, as it is now.
    draw_page: ((self: Look, page: HudPage) -> ())?,
    [string]: any,
}

-- A pass of a look's: a picture of its own, so many cells across and down, that its shader draws anew from what it drew before, each frame in which play has moved on, as a surface's waves or a trail are worked out. It is two pictures taken in turn, the one drawn last read as `last` while the other is drawn; nothing of it is read back from the graphics card. Its shader is given what every look's is (inputs), `steps`, the updates of the look clock since it was last drawn, `pass_area`, the part of the room it lies over now (x, y, width, height), and `last_area`, the part it lay over as it was last drawn, so that what moves with the view is carried with it; and the pictures of the other passes of its look its data says it reads, as a pen's shader is.
export type Pass = {
    -- Whether it rests: it is not drawn, and what reads it reads a clear picture, from the next frame in which play has moved on. Set to false it is drawn again from then on, beginning from a clear picture. A pass whose work shows only at times, as a blast's gas, rests between them, as a pass is otherwise drawn all the while its room is in play. As the room is entered it is what the look's data says (`at_rest`).
    resting: (self: Pass) -> boolean,
    -- Sets it: whether it rests: it is not drawn, and what reads it reads a clear picture, from the next frame in which play has moved on. Set to false it is drawn again from then on, beginning from a clear picture. A pass whose work shows only at times, as a blast's gas, rests between them, as a pass is otherwise drawn all the while its room is in play. As the room is entered it is what the look's data says (`at_rest`).
    --   resting: Whether it rests: it is not drawn, and what reads it reads a clear picture, from the next frame in which play has moved on. Set to false it is drawn again from then on, beginning from a clear picture. A pass whose work shows only at times, as a blast's gas, rests between them, as a pass is otherwise drawn all the while its room is in play. As the room is entered it is what the look's data says (`at_rest`).
    set_resting: (self: Pass, resting: boolean) -> (),
    -- Gives the pass's shader a value, until it is given another.
    --   name: The name of the shader's uniform.
    --   first: The value, or its first number.
    --   second: Its second number, for a `vec2`, `vec3` or `vec4`.
    --   third: Its third number, for a `vec3` or `vec4`.
    --   fourth: Its fourth number, for a `vec4`.
    set: (self: Pass, name: string, first: number, second: number?, third: number?, fourth: number?) -> (),
    -- Gives the pass's shader a picture the look made of its own (`self:make_picture`) to read, until it is given another: so many numbers worked out once on the computer that it works from, read a texel a pixel.
    --   name: The name of the shader's `sampler2D` uniform.
    --   picture: The picture, as the look made it.
    set_picture: (self: Pass, name: string, picture: LookPicture) -> (),
    [string]: any,
}

-- A pen of a look's: what it draws with at one depth among the room's pictures, in the room's pixels. It covers what its data says with its shader each frame, and draws what the look's code tells it to as the look draws, all of it again each time: rectangles, pictures, whole or cut and tinted, words, and characters of a font file; and it makes lights, which have no depth, each frame they are to shine. Its shader is given what every look's is (inputs) and what the look sets, and a drawing may carry values of its own to it, for that drawing alone (`carry`).
export type Pen = {
    -- Draws a rectangle in one colour, this frame.
    --   x: How far across the room its left edge is.
    --   y: How far down the room its top edge is.
    --   width: How wide it is.
    --   height: How high it is.
    --   red: Its red, from 0 to 1.
    --   green: Its green, from 0 to 1.
    --   blue: Its blue, from 0 to 1.
    --   alpha: How much of it is drawn over what lies beneath, from 0 to 1.
    rect: (self: Pen, x: number, y: number, width: number, height: number, red: number?, green: number?, blue: number?, alpha: number?) -> (),
    -- Draws a picture whole, in the tint set (`tint`), this frame.
    --   path: The picture, by its path: one of the game's, or of the mod's.
    --   x: How far across the room its left edge is.
    --   y: How far down the room its top edge is.
    picture: (self: Pen, path: string, x: number, y: number) -> (),
    -- Draws a part of a picture, in the tint set (`tint`), this frame.
    --   path: The picture, by its path: one of the game's, or of the mod's.
    --   x: How far across the room the part's left edge is drawn.
    --   y: How far down the room its top edge is drawn.
    --   from_x: How far across the picture the part begins.
    --   from_y: How far down the picture it begins.
    --   width: How wide it is.
    --   height: How high it is.
    picture_part: (self: Pen, path: string, x: number, y: number, from_x: number, from_y: number, width: number, height: number) -> (),
    -- Draws a picture a thing of the game showed where it was drawn, as the game showed it: its colours changed as the game changed them and mirrored as it was, in the tint set (`tint`), this frame.
    --   picture: The picture, as a look is handed it, as one of an enemy's as it died.
    picture_seen: (self: Pen, picture: SeenPicture) -> (),
    -- Draws a part of a picture a thing of the game showed where that part was drawn, as the game showed it (`picture_seen`), in the tint set (`tint`), this frame.
    --   picture: The picture, as a look is handed it.
    --   from_x: How far across the picture, as it was drawn, the part begins.
    --   from_y: How far down it the part begins.
    --   width: How wide the part is.
    --   height: How high it is.
    picture_seen_part: (self: Pen, picture: SeenPicture, from_x: number, from_y: number, width: number, height: number) -> (),
    -- Draws a picture the look made of its own (`self:make_picture`) whole, in the tint set (`tint`), this frame: its shader reads it as it reads any picture it draws, a texel a pixel, and may stretch it over as much of the room as it needs.
    --   picture: The picture, as the look made it.
    --   x: How far across the room its left edge is.
    --   y: How far down the room its top edge is.
    picture_made: (self: Pen, picture: LookPicture, x: number, y: number) -> (),
    -- Draws words in the game's font, or another of its letterings, in the tint set (`tint`), this frame.
    --   text: The words, as they are to be written.
    --   x: How far across the room they begin.
    --   y: How far down the room their top lies.
    --   lettering: The lettering they are written in, by its data file, as `messages/lettering/text_font.json`; nil for the game's font.
    words: (self: Pen, text: string, x: number, y: number, lettering: string?) -> (),
    -- Draws one character in a font file, in the tint set (`tint`), this frame, so that a line can be written in part in a lettering of the mod's own, letter by letter. It is drawn with hard edges, so a font drawn on a grid of pixels stays on it at the size that makes a pixel of the grid one.
    --   character: The character.
    --   font: The font, by its path: a TrueType or OpenType file of the mod's, a `.ttf` or an `.otf`.
    --   x: How far across it begins.
    --   y: How far down the line it stands on lies.
    --   size: The size the font is drawn at.
    --   scale: How many times as large what is drawn at that size is then shown.
    --   Gives: Whether the font has the character: where it has not, nothing is drawn.
    glyph: (self: Pen, character: string, font: string, x: number, y: number, size: number, scale: number?) -> boolean,
    -- How wide one character of a font file stands, drawn at a size (`glyph`): how far on the font has the next begin, so that a line can be laid as the font lays it, a space among it.
    --   character: The character.
    --   font: The font, by its path, as `glyph` takes it.
    --   size: The size the font is drawn at.
    --   Gives: Its width; nil where the font has not the character.
    glyph_width: (self: Pen, character: string, font: string, size: number) -> number?,
    -- Has a light shine this frame, lighting the room as the game's own lamps do, at the share every light is given and only while LIGHTING is on; it has no depth among the room's pictures. With SOFT FLASHES on it moves by a fifth of its strongest an update, the first light asked for in a frame being the first of the frame before, and one no longer asked for fades out.
    --   x: How far across the room its middle is.
    --   y: How far down the room its middle is.
    --   reach: How far it reaches from its middle, in pixels: across, for a flat oval.
    --   strength: How strong it is, as the game's own lights are: the player's body glowing is 1.5, a lamp over lava 0.62.
    --   red: Its red, from 0 to 1.
    --   green: Its green, from 0 to 1.
    --   blue: Its blue, from 0 to 1.
    --   options: Whether it is a flat oval, how far it reaches down, whether the room casts shadows in it and whether it shows in the room's air; nil for a round light with none of these.
    light: (self: Pen, x: number, y: number, reach: number, strength: number, red: number?, green: number?, blue: number?, options: LightOptions?) -> (),
    -- Sets the tint pictures and words are drawn in from here on this frame; white, which leaves them as they are, as each frame begins.
    --   red: How much of their red is drawn, from 0 to 1.
    --   green: How much of their green, from 0 to 1.
    --   blue: How much of their blue, from 0 to 1.
    --   alpha: How much of them is drawn over what lies beneath, from 0 to 1.
    tint: (self: Pen, red: number, green: number, blue: number, alpha: number?) -> (),
    -- Gives the next thing drawn with the pen a value of its own for its shader, for that drawing alone: the shader's `instance uniform` of the name. Each value given before the next drawing is carried by it; a drawing given none is drawn with every instance uniform as the shader sets it.
    --   name: The name of the shader's instance uniform.
    --   first: The value, or its first number.
    --   second: Its second number, for a `vec2`, `vec3` or `vec4`.
    --   third: Its third number, for a `vec3` or `vec4`.
    --   fourth: Its fourth number, for a `vec4`.
    carry: (self: Pen, name: string, first: number, second: number?, third: number?, fourth: number?) -> (),
    -- Gives the pen's shader a value, until it is given another.
    --   name: The name of the shader's uniform.
    --   first: The value, or its first number.
    --   second: Its second number, for a `vec2`, `vec3` or `vec4`.
    --   third: Its third number, for a `vec3` or `vec4`.
    --   fourth: Its fourth number, for a `vec4`.
    set: (self: Pen, name: string, first: number, second: number?, third: number?, fourth: number?) -> (),
    -- A number the pen's shader has now: as the look's data gives it, what an option of the mod's lays over that among it, until it is given another (`set`). So an option that gives a pen a value says it to the look's code too.
    --   name: The name of the shader's uniform.
    --   Gives: The number.
    value: (self: Pen, name: string) -> number,
    -- Whether it is shown: what it draws is not while it is not.
    shown: (self: Pen) -> boolean,
    -- Sets it: whether it is shown: what it draws is not while it is not.
    --   shown: Whether it is shown: what it draws is not while it is not.
    set_shown: (self: Pen, shown: boolean) -> (),
    [string]: any,
}

-- A picture a look made of its own, from colours its code worked out on the computer (`self:make_picture`): a pen draws it as it draws any picture, and its shader reads it as it reads any picture it draws, a texel a pixel. It is written once, as it is made, and goes with the look. A look's shader may read it as data, so many numbers worked out once that it works from.
export type LookPicture = {
    [string]: any,
}

-- An effect as a look sees it, as a dust cloud a look draws in place of: where its picture is, the picture itself, what colours it is drawn in and which step of its timeline it shows, and nothing to change.
export type SeenEffect = {
    -- Where the middle of the picture the effect shows now is in the room, mirrored as the picture is.
    middle: (self: SeenEffect) -> (number, number),
    -- The colours of the picture the effect shows now, the most used first; none where it shows none.
    colours: (self: SeenEffect) -> {Colour},
    -- The picture the effect shows now as a picture a look is handed (`seen_picture`), fixed as it is now, which a pen draws as the game shows it and which says the colour of each of its pixels as shown, both worked out on the computer from the picture's file; nil while it shows none.
    picture_seen: (self: SeenEffect) -> SeenPicture?,
    -- Which step of its timeline the effect shows now, counted from nought, as its data file lists them.
    step: (self: SeenEffect) -> number,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenEffect) -> boolean,
    [string]: any,
}

-- An enemy as a look sees it: where it is, what it is, how it shows and whether it can be shot, and nothing to change.
export type SeenEnemy = {
    -- Where the enemy is in the room.
    position: (self: SeenEnemy) -> (number, number),
    -- The rectangle of the enemy's own body in the room; nil for one with none.
    body: (self: SeenEnemy) -> Rect?,
    -- The enemy's definition, by its file's path, as `enemies/crawler.json`.
    definition: (self: SeenEnemy) -> string,
    -- The boss it is, by the name its definition's file has, as `giant`, while the room's fight with it goes on and it has risen to it: one that sits or lies as the fight starts once it is on its feet, any other from the fight's start. Nil for any other enemy, and for a boss before that and once it is beaten.
    boss: (self: SeenEnemy) -> string?,
    -- The pictures it shows now, in the order it draws them, wherever they lie in the room; none while it shows none.
    pictures: (self: SeenEnemy) -> {SeenPicture},
    -- Whether a shot of the player's can hit it now, on a part of it the display shows. Nil while it has no part to be hit or to touch with at all, as a boss still fading in may.
    hittable: (self: SeenEnemy) -> boolean?,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenEnemy) -> boolean,
    [string]: any,
}

-- A room's liquid as a look sees it: what it is and where it lies, and nothing to change.
export type SeenLiquid = {
    -- Its name in the room, as "Liquid2".
    name: (self: SeenLiquid) -> string,
    -- Its kind, by its file's path, as `liquids/water.json`.
    kind: (self: SeenLiquid) -> string,
    -- How far down the room its surface lies, moving with its tide.
    surface: (self: SeenLiquid) -> number,
    -- How far down the room its surface rests, its tide left out: what a rise or fall moves.
    level: (self: SeenLiquid) -> number,
    -- Whether it lies below the room, out of sight.
    lies_below_room: (self: SeenLiquid) -> boolean,
    -- The colours of the first picture of its body, the most used first; none for a liquid with no body.
    colours: (self: SeenLiquid) -> {Colour},
    -- The colour the first picture of its body is drawn in on average, each pixel counted by how much of it is drawn; none for a liquid with no body, or whose picture has nothing drawn.
    average_colour: (self: SeenLiquid) -> Colour?,
    -- How it is thrown up, for the shader part of its splashes (`look:liquid_splash`); nil where the game has no look of its own for it.
    splashing: (self: SeenLiquid) -> LiquidSplashing?,
    -- The last splashes thrown up of it by the player and the enemies: sixteen, each in the place the shader part of the splashes takes it (`look:liquid_splash`, the first as `splash0` and `crossing0`), the first four plunges and the rest spray. None where the game has no look of its own for it. None are thrown with the 3D effects off or with REDUCED MOTION, and the player throws none while the liquid is held back from them, as behind glass.
    splashes: (self: SeenLiquid) -> {LiquidSplash},
    -- When the last of its splashes is over, by the look clock in seconds, for that shader part (`rings_until`); -1 where none has been thrown.
    splashes_until: (self: SeenLiquid) -> number,
    -- What its splashes threw up that has yet to land back on it, or has landed within the last four updates.
    drops: (self: SeenLiquid) -> {LiquidDrop},
    -- The bodies at it, the player's first and then the enemies' near its surface: where each lies in it now, and lay as the frame before was drawn. One that was not there then is not among them until the next frame, and the player is not while the liquid is held back from them, as behind glass.
    bodies: (self: SeenLiquid) -> {LiquidBody},
    -- The last points of the player's way under it, where it is water: thirty-two, each in the place the shader part of the water takes it (`look:water_body`, the first as `trail0`). None for any other liquid, and none is laid while the water is held back from the player, as behind glass.
    way: (self: SeenLiquid) -> {LiquidWayPoint},
    -- When the last of what the player left along that way is over, by the look clock in seconds, for that shader part (`trail_until`); -1 where no point has been laid.
    way_until: (self: SeenLiquid) -> number,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenLiquid) -> boolean,
    [string]: any,
}

-- The map of the area the player is in as a look sees it: its cells as the game's own map has them, where the room lies on it and where the player is, and nothing to change. It is read of the map the game shows and of what the player has explored as it is asked, so it follows a world laid out anew; `map` gives that map.
export type SeenMap = {
    -- How much of a room a cell takes across, in the room's pixels.
    cell_width: (self: SeenMap) -> number,
    -- How much of a room a cell takes down, in the room's pixels.
    cell_height: (self: SeenMap) -> number,
    -- How many pixels across and down a cell's picture is.
    tile_size: (self: SeenMap) -> number,
    -- The column of the cell the room's top left corner lies at.
    room_column: (self: SeenMap) -> number,
    -- The row of the cell the room's top left corner lies at.
    room_row: (self: SeenMap) -> number,
    -- The column of the cell the player is in.
    player_column: (self: SeenMap) -> number,
    -- The row of the cell the player is in.
    player_row: (self: SeenMap) -> number,
    -- The cells of the map, those the player has not found among them, as each is now. The whole list is made each time it is asked for: ask once, as what you show begins, and keep it.
    cells: (self: SeenMap) -> {MapCell},
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenMap) -> boolean,
    [string]: any,
}

-- A message on a band, as a look of a message sees it: each thing asked of it is worked out as it is asked, and there is nothing to change. The game that shows its messages so says what its band holds.
export type SeenMessage = {
    -- Whether it is an item's message, shown as one is taken, and not a notice, as a station's.
    is_item: (self: SeenMessage) -> boolean,
    -- Its lines of words, from its top, each where it lies on the standard screen: they stay as they are while it shows, but for the colours of a question's answers.
    lines: (self: SeenMessage) -> {MessageLine},
    -- How much of each of its lines the band has typed now, from the left, from 0 to 1, in the order of its lines.
    typed: (self: SeenMessage) -> {number},
    -- How many updates it stays up, once open, before it can go; 0 for one that can go at once.
    holds_for: (self: SeenMessage) -> number,
    -- How many updates have passed since the band first showed, play being held under it or not.
    shown_for: (self: SeenMessage) -> number,
    -- Whether it has begun to close.
    closing: (self: SeenMessage) -> boolean,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenMessage) -> boolean,
    [string]: any,
}

-- A thing a room places as a look sees it, as a vent a look draws in place of: where it is and what it is, and nothing to change.
export type SeenObject = {
    -- Where the thing is in the room.
    position: (self: SeenObject) -> (number, number),
    -- The thing's definition, by its file's path, as `objects/ceres_steam_up.json`.
    definition: (self: SeenObject) -> string,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenObject) -> boolean,
    [string]: any,
}

-- A drop lying in the room as a look sees it, as one a look draws in place of (`draw_pickup`): what of the room it takes up, the picture it shows now and where, whether that picture is its flash, and how long it has left, and nothing to change.
export type SeenPickup = {
    -- The rectangle of the room the drop takes up, as a look is told it as the drop is taken or runs out (body).
    body: (self: SeenPickup) -> Rect,
    -- The picture the drop shows now, by its path, which a pen draws as it is (`pen:picture`); empty while it shows none.
    picture: (self: SeenPickup) -> string,
    -- The picture the drop shows now as a picture a look is handed (`seen_picture`), fixed as it is now, which a pen draws as the game shows it and which says the colour of each of its pixels as shown, both worked out on the computer from the picture's file; nil while it shows none.
    picture_seen: (self: SeenPickup) -> SeenPicture?,
    -- Where the picture the drop shows now lies in the room, in whole pixels, and its size; nil while it shows none.
    picture_rect: (self: SeenPickup) -> Rect?,
    -- Whether the picture the drop shows now is its flash: a picture with a map to flash by.
    flashes: (self: SeenPickup) -> boolean,
    -- How many more updates the drop lies before it is gone, untaken.
    updates_left: (self: SeenPickup) -> number,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenPickup) -> boolean,
    [string]: any,
}

-- A picture a thing of the game showed, as a look sees it: one of an enemy's as it died, fixed as it was then, since the thing is gone by the time a look is told, or one a thing shows as a look asks. A pen draws it as the game showed it (`pen:picture_seen`), and it says the colour of each of its pixels as shown (`pixels`), both worked out on the computer from the picture's file, its colours changed as the game changed them, and turned and mirrored as it was, never read from the graphics card.
export type SeenPicture = {
    -- The picture, by its path, as `enemies/crawler/crawling_1.png`.
    picture: (self: SeenPicture) -> string,
    -- How far across the room its left edge was drawn.
    x: (self: SeenPicture) -> number,
    -- How far down the room its top edge was drawn.
    y: (self: SeenPicture) -> number,
    -- How wide it is.
    width: (self: SeenPicture) -> number,
    -- How high it is.
    height: (self: SeenPicture) -> number,
    -- How solid it was shown, from 0, not at all, to 1, wholly, as those of a boss fading in rise from one to the other.
    solidity: (self: SeenPicture) -> number,
    -- Whether it was drawn mirrored left to right.
    mirrored: (self: SeenPicture) -> boolean,
    -- Each of its pixels drawn, where it was drawn in the room and its colour as shown, in one list: row by row from its top, and along each row as its own file has them, from its right where it was drawn mirrored. A pixel is drawn where its file has it at least half opaque.
    --   Gives: The pixels.
    pixels: (self: SeenPicture) -> {SeenPixel},
    [string]: any,
}

-- The player as a look sees them: where they are and how they move, and nothing to change.
export type SeenPlayer = {
    -- Where the player is in the room.
    position: (self: SeenPlayer) -> (number, number),
    -- The rectangle of the player's body in the room.
    body: (self: SeenPlayer) -> Rect,
    -- How fast the player is moving, in pixels an update.
    speed: (self: SeenPlayer) -> (number, number),
    -- Whether the player is on the ground.
    on_ground: (self: SeenPlayer) -> boolean,
    -- Which way the player faces.
    facing: (self: SeenPlayer) -> "left" | "right",
    -- Whether the player is doing what one of [the game's names](names.md#what-the-player-is-doing) says, as running or boosting.
    --   doing: What they may be doing, by its name.
    --   Gives: Whether they are.
    does: (self: SeenPlayer, doing: string) -> boolean,
    -- The picture of the charge the player's weapon gathers, as it shows at the weapon's muzzle now, the one in front of those it shows, as a picture a look is handed (`seen_picture`), fixed as it is now; nil while no charge shows.
    charge_shown: (self: SeenPlayer) -> SeenPicture?,
    -- The pictures of the player's body and of the charge at the weapon's muzzle shown now, in the order they are drawn; none while none shows.
    pictures: (self: SeenPlayer) -> {SeenPicture},
    -- Whether the player's feet are in the room's liquid.
    feet_in_liquid: (self: SeenPlayer) -> boolean,
    -- The rectangle of a block about the player's feet that pulls them down, as quicksand does; nil where none is.
    pulling_block: (self: SeenPlayer) -> Rect?,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenPlayer) -> boolean,
    [string]: any,
}

-- Where a thing stood as a look of it was made, as a look sees it, for a thing no other view is of: an effect, an enemy's remains or a pickup whose look in depth a look takes the place of. Where it stood, and nothing to change.
export type SeenPosition = {
    -- Where the thing stood in the room as its look was made.
    position: (self: SeenPosition) -> (number, number),
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenPosition) -> boolean,
    [string]: any,
}

-- What an enemy left where it died as a look sees it, as remains a look draws in place of (`draw_` and the name of its death's file): where they lie, where the middle of the picture they show is, and whether something of the game's shows the death another way, and nothing to change.
export type SeenRemains = {
    -- Where the remains lie in the room: where the enemy stood as it died, as its death is told.
    position: (self: SeenRemains) -> (number, number),
    -- Where the middle of the picture the remains show now is in the room; where they lie while they show none.
    middle: (self: SeenRemains) -> (number, number),
    -- Whether the death is shown crumbling to dust in place of the remains' pictures, as the game shows the death of an enemy a great blast kills while its effects in depth are shown: settled within the update the enemy died in, before a look draws.
    crumbles: (self: SeenRemains) -> boolean,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenRemains) -> boolean,
    [string]: any,
}

-- The room a look is shown in, as the look sees it: it can be asked what is so and changed in nothing. It is the same one each time it is asked for.
export type SeenRoom = {
    -- The room's file, by its path, as `rooms/surface/first_room.room`.
    name: (self: SeenRoom) -> string,
    -- The area the room is in, by its name.
    area: (self: SeenRoom) -> string,
    -- How wide the room is, in pixels.
    width: (self: SeenRoom) -> number,
    -- How high the room is, in pixels.
    height: (self: SeenRoom) -> number,
    -- The part of the room the display shows.
    view: (self: SeenRoom) -> Rect,
    -- The player.
    player: (self: SeenRoom) -> SeenPlayer,
    -- The enemies in the room, as they stand in it.
    enemies: (self: SeenRoom) -> {SeenEnemy},
    -- How far down the room the surface of its liquid lies; nil for a room with no liquid, or one whose liquid lies below it.
    liquid_surface: (self: SeenRoom) -> number?,
    -- The colours of the tile drawn at a pixel of the room, the most used first, worked out once for each of the room's pictures: what to throw dust or chips of the ground there in. None outside the room, or where no tile is drawn.
    --   x: How far across the room the pixel is.
    --   y: How far down the room it is.
    --   Gives: The colours.
    colours_at: (self: SeenRoom, x: number, y: number) -> {Colour},
    -- The colour of a pixel of the room's tiles as they are drawn, as their pictures are kept and never read from the graphics card: what to throw a chip of the ground there in. Nil outside the room, where no tile is drawn, or where its pixel is less than half drawn.
    --   x: How far across the room the pixel is.
    --   y: How far down the room it is.
    --   Gives: The colour.
    colour_at: (self: SeenRoom, x: number, y: number) -> Colour?,
    -- The picture the room's tile at a pixel is drawn with now, by its path, a tile's size, which a pen draws as it is (`pen:picture_part`): a tile whose pictures turn, as falling sand's do, the one it shows now. Empty outside the room or where no picture is drawn.
    --   x: How far across the room the pixel is.
    --   y: How far down the room it is.
    --   Gives: The picture's path.
    tile_picture_at: (self: SeenRoom, x: number, y: number) -> string,
    -- How the room's terrain pulls down at a pixel, as its sand does, by the block there: falling sand, sand that sinks, and sand that holds up what stands in it. Nil where nothing pulls down, or outside the room.
    --   x: How far across the room the pixel is.
    --   y: How far down the room it is.
    --   Gives: How it pulls there.
    pull_at: (self: SeenRoom, x: number, y: number) -> Pull?,
    -- How bright the room's colour effect of a name shows now, as its lightning's flash rises and falls: from its dimmest step's colours (nought) to its brightest's (one), each step's colours taken together. Nil where the room has no colour effect of the name running.
    --   name: The colour effect's name, as the room's file gives it (`effect_name`), as `surface_lightning`.
    --   Gives: How bright it shows.
    colour_effect_brightness: (self: SeenRoom, name: string) -> number?,
    -- How hard the room shakes now; none while it is still.
    shake: (self: SeenRoom) -> number,
    -- The items lying in the room in the open, neither covered nor taken: for each, the rectangle of the room it takes up and the colours of the picture it shows now, the most used first, worked out as they are asked for.
    items_lying: (self: SeenRoom) -> {Thing},
    -- The underside of the room's solid terrain above a pixel's column, between two heights: the first open pixel down the column below `top`, and above `bottom`, with solid terrain just above it (as solid at asks); nil where there is none, as under open sky.
    --   x: How far across the room the column is.
    --   top: How far down the room to look from, the first pixel looked at being the one below it.
    --   bottom: How far down the room to look to, that pixel not looked at.
    --   Gives: How far down the room that pixel is.
    ceiling_below: (self: SeenRoom, x: number, top: number, bottom: number) -> number?,
    -- Whether the room's terrain is solid at a pixel: a wall, a block, or a slope at that pixel of its surface.
    --   x: How far across the room the pixel is.
    --   y: How far down the room it is.
    --   Gives: Whether it is solid.
    solid_at: (self: SeenRoom, x: number, y: number) -> boolean,
    -- Whether light meets rock at a pixel of the room, as the room's lights and shadows have it: whatever stops the player there, whole, but for glass light passes and a secret ledge drawn as nothing, and the rock drawn where the player passes, an open tile drawn as rock or a slope's rock drawn past its line; past the room's edges is rock. It is what the game's own lamps stand clear of, which is not always where the terrain is solid (as `solid_at` asks).
    --   x: How far across the room the pixel is.
    --   y: How far down the room it is.
    --   Gives: Whether light meets rock there.
    stops_light_at: (self: SeenRoom, x: number, y: number) -> boolean,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenRoom) -> boolean,
    [string]: any,
}

-- A shot as a look sees it, as a beam's shot a look loads in place of the game's look of, or a shot a look draws in place of: where it is, where its picture is, the picture itself, and which of its timelines it plays and which step of that it shows, and nothing to change.
export type SeenShot = {
    -- Where the shot is in the room.
    position: (self: SeenShot) -> (number, number),
    -- Where the middle of the picture the shot shows now is in the room, mirrored as the picture is.
    middle: (self: SeenShot) -> (number, number),
    -- Which step of its timeline the shot shows now, counted from nought, as its data file lists them; nil for one that plays no timeline.
    step: (self: SeenShot) -> number?,
    -- The timeline the shot plays now, by its data file's path, as `enemies/plant_spit/burst.json`: a shot goes from one to another as it bursts or is shot down. Empty for one that plays none.
    timeline: (self: SeenShot) -> string,
    -- The picture the shot shows now as a picture a look is handed (`seen_picture`), fixed as it is now, which a pen draws as the game shows it and which says the colour of each of its pixels as shown, both worked out on the computer from the picture's file; nil while it shows none.
    picture_seen: (self: SeenShot) -> SeenPicture?,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenShot) -> boolean,
    [string]: any,
}

-- Work a way to play's code has done off the game's own thread: one of its functions, run in a state of the code of its own that reaches only what it is given, the worker (i job worker), and the values it was given. The game goes on while it works, so it is not code that hangs the game, whose notice (hung script) would stand over a game that answers: the player stops it by leaving the way to play that ran it (stop), and it fails there as stopped code does.
export type Job = {
    -- Whether it is done: its function has given its result, or failed.
    --   Gives: Whether it is done.
    is_done: (self: Job) -> boolean,
    -- What its function gave, once it is done; where it failed, it fails here as it did.
    --   Gives: The first value its function gave; nil for none.
    result: (self: Job) -> any,
    [string]: any,
}

-- Chance drawn from a seed: the same seed draws the same numbers, in the same order.
export type Random = {
    -- A whole number from 0 up to, and not, `count`.
    --   count: How many numbers there are to draw from, 1 or more.
    --   Gives: The number drawn.
    below: (self: Random, count: number) -> number,
    [string]: any,
}

-- An enemy whose behaviour is a mod's code: everything an enemy has is the base's, and each thing a particular enemy adds is asked of the code its data names, by the function of its name. A function the code leaves out does as the base does. Its definition names this class's scene, and its `colliders` are whatever the definition gives, each with the role of its name.
export type ScriptedEnemy = Enemy & {
    -- Takes the pose `name` of those its data file gives in its `poses`: each collider the pose names is put where the pose has it, and every other that any pose names is switched off.
    --   name: The pose, by its name among the definition's `poses`.
    take_pose: (self: ScriptedEnemy, name: string) -> (),
    -- The number its data file gives under `name` in its `numbers`.
    --   name: The number's name among the definition's `numbers`.
    --   Gives: The number.
    number: (self: ScriptedEnemy, name: string) -> number,
    [string]: any,
}

-- What code may give for a thing of the kind "scripted_enemy"; each left out does as the game does.
export type ScriptedEnemyCode = {
    -- Called once as the enemy enters its room, after its values are loaded.
    on_enter_room: ((self: ScriptedEnemy) -> ())?,
    -- This enemy's own behaviour for one update.
    behave: ((self: ScriptedEnemy) -> ())?,
    -- Called in its behaviour's place on each turn a hurt holds the behaviour off: what of the enemy goes on while its body flashes. Nothing, unless the enemy says otherwise.
    while_hurt: ((self: ScriptedEnemy) -> ())?,
    -- Called for each cue the enemy's timeline reaches that is the enemy's own. The base acts on three itself: "sound:" and a sound's name asks for that sound, "always_active" makes the enemy go on behaving however far from the view it is, and "not_always_active" ends that. For an enemy whose colliders have poses (pose colliders) it acts on a fourth: "pose:" and a pose's name puts them in that pose. And two let a timeline react: "branch:" with a condition and a timeline goes to that timeline where the condition holds, and "interrupt:" with the same breaks off for it and comes back (condition holds, interrupt).
    --   cue: The cue, as the timeline's step writes it.
    on_cue: ((self: ScriptedEnemy, cue: string) -> ())?,
    -- Whether it stops `hit`, a shot that would go on through it, where the shot met `part` of it.
    --   hit_damage: How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it.
    --   hit_kinds: Every kind the hit carries, with a space between each, as "beam charged ice".
    --   hit_from_x: How far across the room the hit came from; nil for one that came from nowhere.
    --   hit_from_y: How far down the room the hit came from; nil for one that came from nowhere.
    --   part: The collider of the enemy's it met, by its name.
    --   Gives: True to stop the shot there, false to let it go on.
    stops: ((self: ScriptedEnemy, hit_damage: number, hit_kinds: string, hit_from_x: number?, hit_from_y: number?, part: string) -> boolean)?,
    -- Called when a hit has emptied the enemy's health. An enemy whose death plays out over some updates returns false, takes no more hits, and calls die itself when it is done.
    --   hit_damage: How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it.
    --   hit_kinds: Every kind the hit carries, with a space between each, as "beam charged ice".
    --   hit_from_x: How far across the room the hit came from; nil for one that came from nowhere.
    --   hit_from_y: How far down the room the hit came from; nil for one that came from nowhere.
    --   Gives: True to die now, false to be dead only once `die` is called.
    dies_at_once: ((self: ScriptedEnemy, hit_damage: number, hit_kinds: string, hit_from_x: number?, hit_from_y: number?) -> boolean)?,
    -- Called when a hit hurt the enemy without destroying it.
    --   hit_damage: How much damage the hit brings, before the enemy's reaction to it lessens it or adds to it.
    --   hit_kinds: Every kind the hit carries, with a space between each, as "beam charged ice".
    --   hit_from_x: How far across the room the hit came from; nil for one that came from nowhere.
    --   hit_from_y: How far down the room the hit came from; nil for one that came from nowhere.
    --   part: The collider of the enemy's it met, by its name.
    on_hurt: ((self: ScriptedEnemy, hit_damage: number, hit_kinds: string, hit_from_x: number?, hit_from_y: number?, part: string) -> ())?,
    -- Called as the enemy is destroyed, before it leaves its room.
    on_died: ((self: ScriptedEnemy) -> ())?,
    -- Called as the enemy is put in a status.
    --   status: The status, by its name.
    on_status_began: ((self: ScriptedEnemy, status: string) -> ())?,
    -- Called as a status the enemy was in ends.
    --   status: The status, by its name.
    on_status_ended: ((self: ScriptedEnemy, status: string) -> ())?,
    -- Called in its behaviour's place on each turn that begins with it frozen and no hurt holding it, as while hurt is on a turn a hurt holds it: what of the enemy goes on while its body stands frozen. The turn that finds the freeze's time run out is one of them: the freeze has ended by the time this is called on it (is frozen is false), and its behaviour comes back on the turn after. Nothing, unless the enemy says otherwise.
    while_frozen: ((self: ScriptedEnemy) -> ())?,
    -- Called each update that a part of the enemy touches the player. The engine's enemy hurts the player with its contact damage; an enemy that does something else to whoever it touches says so here.
    --   part: The collider of the enemy's that touches the player, by its name.
    on_touching_player: ((self: ScriptedEnemy, part: string) -> ())?,
    -- Called when the enemy's touch has hurt the player.
    on_touched_player: ((self: ScriptedEnemy) -> ())?,
    [string]: any,
}

-- A thing in a room whose behaviour is a mod's code: it moves and shows its timelines as any creature of a room does, hurts nothing and cannot be hurt, and each thing it adds is asked of the code its data names. It is told words as anything that can be told is.
export type ScriptedObject = Creature & {
    -- The number its data file gives under `name` in its `numbers`.
    --   name: The number's name among the definition's `numbers`.
    --   Gives: The number.
    number: (self: ScriptedObject, name: string) -> number,
    [string]: any,
}

-- What code may give for a thing of the kind "scripted_object"; each left out does as the game does.
export type ScriptedObjectCode = {
    -- Called once as the object enters its room, after its values are loaded: it asks progress about itself and sets itself up.
    on_enter_room: ((self: ScriptedObject) -> ())?,
    -- What this object finds of the player on this update (meet player): nothing, unless a kind says so.
    on_meet_player: ((self: ScriptedObject) -> ())?,
    -- This creature's own behaviour for one update.
    behave: ((self: ScriptedObject) -> ())?,
    -- Called for each cue its timeline reaches that is its own. The base acts on one itself: "sound:" and a sound's name asks for that sound.
    --   cue: The cue, as the timeline's step writes it.
    on_cue: ((self: ScriptedObject, cue: string) -> ())?,
    -- It is told `what` by a trigger of the room, a rule, or other code.
    --   what: The word it is told.
    on_told: ((self: ScriptedObject, what: string) -> ())?,
    [string]: any,
}

-- A state of the player's that is a mod's code, the file `file`, which other code puts the player in: nothing moves them in it but what the code does, until it is finished with and they are at rest again.
export type State = {
    -- The player.
    player: (self: State) -> Player,
    -- The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.
    look: (self: State) -> string,
    -- Sets it: the look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.
    --   look: The look the player is shown in, by the name of one of the looks their pictures have; standing, until code says otherwise.
    set_look: (self: State, look: string) -> (),
    -- Ends the state as the update ends: the player is at rest, standing or falling, from the next.
    finish: (self: State) -> (),
    [string]: any,
}

-- What code may give for a thing of the kind "state"; each left out does as the game does.
export type StateCode = {
    -- The player has come into the state.
    enter: ((self: State) -> ())?,
    -- One update of the state: what moves the player in it.
    move: ((self: State) -> ())?,
    -- The player is leaving the state, finished with or thrown out of it by a hurt.
    exit: ((self: State) -> ())?,
    [string]: any,
}

-- A countdown over play as a look of the HUD sees it that draws in its place: what is left of it, and nothing to change.
export type SeenCountdown = {
    -- What is left of it, in hundredths of a second.
    left: (self: SeenCountdown) -> number,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenCountdown) -> boolean,
    [string]: any,
}

-- The game's water dripping from a ceiling as a look that takes its place sees it: where its drips hang, as the game drips from them, and nothing to change.
export type SeenDrips = {
    -- Where water drips from, in the room's pixels: the ceiling's tile edge each drip hangs from, of the places the room's drip blocks hung every other one, as the game's own water drips.
    drips: (self: SeenDrips) -> {DripPlace},
    [string]: any,
}

-- The game's fog through a room, or its low haze over the room's floors, as a look that takes its place sees it: whether it is a low haze, how it drifts, as its data file has it, and where the ground lies beneath each tile, as the game works that out for a low haze; and nothing to change.
export type SeenFog = {
    -- Whether it is a low haze lying over the room's floors, thick over the ground and gone a little way up, not fog through the whole room.
    low: (self: SeenFog) -> boolean,
    -- How far it drifts across each second, in the room's pixels: the drift of the fog's own picture, as its data file gives it.
    drift_x: (self: SeenFog) -> number,
    -- How far it drifts down each second, in the room's pixels.
    drift_y: (self: SeenFog) -> number,
    -- How many of the room's pixels a tile is across.
    tile_size: (self: SeenFog) -> number,
    -- Where the ground lies beneath a tile of the room, as the game lays a low haze over it: the top of the first solid tile below it in its column, or for a solid tile the top of the rock it is part of, a slope's top as its surface falls across it; worked out for the whole room the first time it is asked, as the room stands then. Nil where there is none, as over a pit.
    --   column: The tile's column, from nought at the room's left.
    --   row: The tile's row, from nought at the room's top.
    --   Gives: Where the ground lies.
    ground_at: (self: SeenFog, column: number, row: number) -> FogGround?,
    [string]: any,
}

-- The game's rain as a look that takes its place sees it: whether it falls now, by its own conditions, as the game's rain would fall there, and nothing to change.
export type SeenRain = {
    -- Whether it falls now: always where the room's file says it always falls then (the beginning of the game, say), and otherwise while the session's weather rains.
    falls: (self: SeenRain) -> boolean,
    [string]: any,
}

-- A harmless animal that moves by its own behaviour. It cannot be hurt and hurts nothing. A particular creature supplies only its behaviour; the base shows the timelines its data names, passes it their cues, and moves it through terrain.
export type Creature = Object & {
    -- Moves it across by `distance`, rightward or, where that is less than nothing, leftward, as far as the room's blocks let it, and says whether they stopped it.
    --   distance: How far, in pixels; less than nothing for leftward.
    --   Gives: Whether the room's blocks stopped it short.
    move_across: (self: Creature, distance: number) -> boolean,
    -- Moves it down by `distance`, or up where that is less than nothing, as far as the room's blocks let it, and says whether they stopped it.
    --   distance: How far, in pixels; less than nothing for upward.
    --   Gives: Whether the room's blocks stopped it short.
    move_down: (self: Creature, distance: number) -> boolean,
    -- The speed it is moving at, an update.
    velocity: (self: Creature) -> (number, number),
    -- Sets it: the speed it is moving at, an update.
    --   x: The speed it is moving at, an update. Across.
    --   y: The speed it is moving at, an update. Down.
    set_velocity: (self: Creature, x: number, y: number) -> (),
    -- The way it faces.
    facing: (self: Creature) -> "left" | "right",
    -- Sets it: the way it faces.
    --   facing: The way it faces.
    set_facing: (self: Creature, facing: "left" | "right") -> (),
    -- The name of the timeline it is showing.
    playing: (self: Creature) -> string,
    -- Shows the timeline named `name` from its start. Naming the one showing changes nothing unless `restart` is asked for.
    --   name: The timeline, by its name among the definition's `timelines`.
    --   restart: Whether it begins again where it is the one showing already; it goes on when not given.
    play: (self: Creature, name: string, restart: boolean?) -> (),
    [string]: any,
}

-- A steam vent as a look that draws in its place sees it: where it is, what it is, whether it jets now and which way, as the vent knows it (steam vent), and nothing to change.
export type SeenSteamVent = {
    -- Where the vent is in the room: the middle of its mouth, where its jet leaves from.
    position: (self: SeenSteamVent) -> (number, number),
    -- The vent's definition, by its file's path, as `objects/ceres_steam_up.json`.
    definition: (self: SeenSteamVent) -> string,
    -- Whether it jets now: its timeline shows its jet, bursting, lengthening or full, and not its plume drifting off or its rest.
    jets: (self: SeenSteamVent) -> boolean,
    -- How far across a step its jet points: -1 left, 1 right, nought up or down; nil while it shows nothing.
    way_x: (self: SeenSteamVent) -> number?,
    -- How far down a step its jet points: -1 up, 1 down, nought left or right; nil while it shows nothing.
    way_y: (self: SeenSteamVent) -> number?,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenSteamVent) -> boolean,
    [string]: any,
}

-- One room of the game: a scene. It owns its terrain, everything placed in it, its collision, and the lists of what is alive in it. It sets itself up when entered, steps everything in it in a fixed order, and forgets everything when it is left; only facts recorded in progress survive. It holds no enemy's or object's behaviour.
export type Room = {
    -- Shows the cue `cue` at `at` to the room's looks, which answer it with `on_cue` after this update: for a look alone, as nothing of play follows it. With no look in the room it does nothing.
    --   cue: The cue's name: begin your own with your mod's name, so that no other mod's is the same.
    --   at_x: Where in the room it is shown. Across.
    --   at_y: Where in the room it is shown. Down.
    shows: (self: Room, cue: string, at_x: number, at_y: number) -> (),
    -- Whether `fact` is recorded in the game's progress.
    --   fact: The fact, by its name: the game's own or one of your own.
    --   Gives: Whether it is recorded.
    has_fact: (self: Room, fact: string) -> boolean,
    -- Records `fact` in the game's progress, which the saved game keeps.
    --   fact: The fact, by its name. Begin your own with your mod's name, so that no other mod's is the same.
    record_fact: (self: Room, fact: string) -> (),
    -- A whole number from 0 up to, and not, `count`, by the game's own chance: a recording played again draws the same.
    --   count: How many numbers there are to draw from, 1 or more.
    --   Gives: The number drawn.
    random_below: (self: Room, count: number) -> number,
    -- Brings in an enemy made from `definition` at `at`, named `name` in the room.
    --   definition: The enemy's definition, by its path, as "enemies/flyer.json".
    --   name: What the room knows it by; no other thing in the room has it.
    --   at_x: Where in the room it comes in. Across.
    --   at_y: Where in the room it comes in. Down.
    --   Gives: The enemy.
    spawn: (self: Room, definition: string, name: string, at_x: number, at_y: number) -> Enemy,
    -- The enemy named `name` in the room; nil where none is there any more.
    --   name: Its name in the room's file, or the one it was brought in by.
    --   Gives: The enemy, or nil.
    enemy: (self: Room, name: string) -> Enemy?,
    -- The enemies alive in the room now, in the order they take their turns: a list of your own, made as you ask for it.
    enemies: (self: Room) -> {Enemy},
    -- The shots in the room now, the player's and the enemies', in the order they were launched: a list of your own, made as you ask for it.
    shots: (self: Room) -> {Shot},
    -- The room's objects there now, as a gate or an item, in the order they came into it: a list of your own, made as you ask for it.
    objects: (self: Room) -> {Object},
    -- The drops lying in the room now, in the order they were left: a list of your own, made as you ask for it.
    pickups: (self: Room) -> {Pickup},
    -- The thing named `name` in the room that is no enemy; nil where none is.
    --   name: Its name in the room's file.
    --   Gives: The thing, or nil.
    object: (self: Room, name: string) -> Object?,
    -- The sequence named `name` of the room; nil where it has none.
    --   name: Its name in the room's file.
    --   Gives: The sequence, or nil.
    sequence: (self: Room, name: string) -> Sequence?,
    -- Tells the thing named `name` in the room `what`, as a trigger does: a gate to "open", a sequence to "start".
    --   name: The name of what is told, in the room's file. It is an error where the room has no such thing that can be told.
    --   what: The word it is told.
    tell: (self: Room, name: string, what: string) -> (),
    -- Puts the patch `name` of the room's layout in place.
    --   name: The patch, by its name in the room's layout.
    apply_patch: (self: Room, name: string) -> (),
    -- Has the sound `name` heard.
    --   name: The sound, by its name: its file is `sounds/`, the name, and `.ogg`.
    play_sound: (self: Room, name: string) -> (),
    -- Has the message `name`, one of the game's words, shown as soon as none is.
    --   name: The message, by its name among the words of `languages/`.
    show_message: (self: Room, name: string) -> (),
    -- The width and height of the room.
    size: (self: Room) -> (number, number),
    -- The corner of the view at the top left, and what of the room is seen is right of it and below.
    view: (self: Room) -> (number, number),
    -- The name the world knows the room by: its scene, or for a room made by code, its node's name.
    path: (self: Room) -> string,
    -- The player.
    player: (self: Room) -> Player,
    -- How many enemies have been killed in the room since it was set up, counting each time one that comes back is killed.
    enemies_killed: (self: Room) -> number,
    -- Whether any enemy in the room is alive.
    has_live_enemies: (self: Room) -> boolean,
    -- Starts the room shaking: so hard, for so long, thrown which way, and what of it is thrown (its tiles, its backdrops, what its enemies have launched and left). A room with no earthquake of its own is given one.
    --   strength: How hard, in pixels it is thrown.
    --   updates: For how many updates, sixty to a second.
    --   way: Which way it is thrown.
    --   reach: What of the room is thrown.
    shake: (self: Room, strength: number, updates: number, way: "across" | "down" | "both", reach: "tiles" | "tiles_and_backdrops" | "everything" | "backdrops_and_things") -> (),
    -- Shows or hides the pictures behind the room (its backdrops): a player's scope that sees through the room hides them while it looks, what it reveals shown in their place. A floor (turning floor) is the picture of the room's rock, not its background: it stays.
    --   shown: True to show them, false to hide them.
    show_backdrops: (self: Room, shown: boolean) -> (),
    [string]: any,
}

-- A placed, interactive fixture of a room that is not an enemy. It owns its place, its colliders, its own state and its settings, and manages its own reaction to the player, to hits and to progress. It changes nothing else except through that thing's own methods.
export type Object = {
    -- Where it is, exactly.
    position: (self: Object) -> (number, number),
    -- Sets it: where it is, exactly.
    --   x: Where it is, exactly. Across.
    --   y: Where it is, exactly. Down.
    set_position: (self: Object, x: number, y: number) -> (),
    -- The room it is in.
    room: (self: Object) -> Room,
    -- Whether progress remembers this thing's fact.
    is_remembered: (self: Object) -> boolean,
    -- Asks for a sound from where it stands; nothing for no name.
    --   sound: The sound, by its name: its file is `sounds/`, the name, and `.ogg`.
    --   channel: The channel it is heard on; the room objects' own when not given.
    sound: (self: Object, sound: string, channel: string?) -> (),
    [string]: any,
}

-- A scripted sequence belonging to one room. It owns its own timeline, and at the right moments tells the room's objects, terrain, effects and camera what to do through their own methods. It holds no behaviour that belongs to something in the room. It starts when it is told to "start", or by itself as the room is set up if its condition holds or the room was entered at the entry point it names.
export type Sequence = {
    -- How many updates the sequence has played since it started.
    elapsed: (self: Sequence) -> number,
    -- The room the sequence is of, from the room's setting up on.
    room: (self: Sequence) -> Room,
    -- Starts the sequence from the beginning. Starting one that is playing changes nothing.
    start: (self: Sequence) -> (),
    [string]: any,
}

-- What code may give for a thing of the kind "sequence"; each left out does as the game does.
export type SequenceCode = {
    -- Called as the sequence starts, before its first update is played: as its room is set up, for one that starts by itself, with the player already in the room. What must hold from the first moment is done here.
    on_started: ((self: Sequence) -> ())?,
    -- Plays the update that comes `elapsed` updates after the sequence started, and returns whether that was its last.
    --   room: The room the sequence is of.
    --   elapsed: How many updates have gone by since it started: none on its first.
    --   Gives: True once it is over.
    play: ((self: Sequence, room: Room, elapsed: number) -> boolean)?,
    -- Called in place of an update of the sequence while the room is held still, as under a player's state that stops it: the sequence does not move on, and nothing happens. A sequence with something that goes on all the same, a count kept through held time say, plays that here.
    --   room: The room the sequence is of.
    while_room_held: ((self: Sequence, room: Room) -> ())?,
    -- Called when the sequence is told anything but "start". A sequence that knows other words acts on them here.
    --   what: The word it is told.
    on_told: ((self: Sequence, what: string) -> ())?,
    [string]: any,
}

-- The dust falling from one of the pictures of an enemy crumbling to dust (dust crumble), as the look that takes its place sees it: the piece it falls from, and nothing to change.
export type SeenCrumbleDust = {
    -- The picture it falls from, as it comes apart: where the foot of what is drawn of it is, how far either side its dust falls from, and until when it crumbles, worked out the first time it is asked.
    piece: (self: SeenCrumbleDust) -> CrumblePiece,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenCrumbleDust) -> boolean,
    [string]: any,
}

-- What a job's function is given first: all that its state of the code reaches of the game. It reads the content's data files, the world as authored, and draws seeded chance, and it reads how long it has worked.
export type Worker = {
    -- A data file of the content, as the mods switched on lay it, read as a table.
    --   path: The file, by its path, as "randomizer/logic.json".
    --   Gives: What it holds: an object as a table by its names, an array as one by 1 to its count.
    read_data: (self: Worker, path: string) -> any,
    -- The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.
    --   Gives: The world.
    world: (self: Worker) -> World,
    -- Chance drawn from `seed`: the same seed draws the same numbers.
    --   seed: What the numbers are drawn from.
    --   Gives: What draws them.
    random: (self: Worker, seed: number) -> Random,
    -- How long the job has worked, in seconds since it began: its own time, on its own thread, and not the processor time of all the game's threads, which go on drawing and playing meanwhile, and which counted with it once ran the Randomizer's seconds out on a phone before it had worked them.
    --   Gives: The seconds.
    seconds_spent: (self: Worker) -> number,
    [string]: any,
}

-- A way to play that is a mod's code: chosen as a new game begins (ways to play mode), it has the screen until it begins a game of its own, with what it has given her and in the room it says, or goes to the title. Its code may write on a black screen, or add rows as a mod's page does (scripted rows), headed by its name, whose BACK goes to the ways to play again. It may read the world and the content's data, and do its work as a job off the game's own thread (mode job); the game it begins may be laid out anew (mode layout), which is all play reads of it: play never calls the code.
export type Mode = {
    -- Writes `text` in the menus' small lettering, each letter 8 pixels wide, on the screen of 256 by 224 pixels, in place of what was last written as `name`; no text takes it away.
    --   name: What this writing is known by, to write over it or take it away later.
    --   text: What is written; empty to take it away.
    --   x: Where its left edge is, in pixels from the screen's left.
    --   y: Where its top edge is, in pixels from the screen's top.
    write: (self: Mode, name: string, text: string, x: number, y: number) -> (),
    -- Adds a row named `name`, and gives its number, from 1. Rows are added as the way to play has the screen, and BACK is put beneath them.
    --   name: The words of the row.
    --   Gives: The row's number, the first being 1.
    add_row: (self: Mode, name: string) -> number,
    -- Shows `value` beside the row `row`.
    --   row: The row's number, as it was given when the row was added.
    --   value: What is shown.
    set_value: (self: Mode, row: number, value: string) -> (),
    -- Says `words` beneath the rows, in place of what it said before.
    --   words: What is said; empty for nothing.
    say: (self: Mode, words: string) -> (),
    -- The game's words named `name`, in the player's language: the game's own, or a mod's (its `languages` folder).
    --   name: The words' name, as "menu_back".
    --   Gives: The words.
    words: (self: Mode, name: string) -> string,
    -- Whether `action` was pressed on this update: "confirm", "cancel", "menu_up", "menu_down" and the rest.
    --   action: The action, by its name, as "confirm".
    --   Gives: Whether it was pressed on this update and not before.
    pressed: (self: Mode, action: string) -> boolean,
    -- Has the sound `name` heard.
    --   name: The sound, by its name: its file is `sounds/`, the name, and `.ogg`.
    play_sound: (self: Mode, name: string) -> (),
    -- A data file of the content, as the mods switched on lay it, read as a table.
    --   path: The file, by its path, as "randomizer/logic.json".
    --   Gives: What it holds: an object as a table by its names, an array as one by 1 to its count.
    read_data: (self: Mode, path: string) -> any,
    -- The world as its rooms' scenes give it: its rooms, its exits, the places items lie and what each item type gives.
    --   Gives: The world.
    world: (self: Mode) -> World,
    -- Chance drawn from `seed`: the same seed draws the same numbers. With none, from a seed of the game's own, another each time.
    --   seed: What the numbers are drawn from.
    --   Gives: What draws them.
    random: (self: Mode, seed: number?) -> Random,
    -- Runs `function` off the game's own thread, in a state of the code of its own, given the worker (what it reaches of the game: data files, the world and chance) and then `given`. It goes on while this does, and the game answers meanwhile; leaving this way to play stops it.
    --   function: The function, one its file returns: that state finds it there.
    --   given: What it is given after the worker: numbers, booleans, text and tables of them.
    --   Gives: The job, which says when it is done and what it gave.
    run_job: (self: Mode, function: any, ...any) -> Job,
    -- Has the game it begins record `fact` as it begins.
    --   fact: The fact, by its name: the game's own or one of your own.
    record_fact: (self: Mode, fact: string) -> (),
    -- Has the game it begins begin with `equipment` hers, switched on.
    --   equipment: The equipment, by its name, as "morph_ball".
    grant: (self: Mode, equipment: string) -> (),
    -- Has the game it begins begin with `by` more of `what`, and room for as much.
    --   what: The amount, by its name, as "missiles".
    --   by: How many more can be held, and are given.
    expand: (self: Mode, what: string, by: number) -> (),
    -- Begins its game, in `room` at the entry point `entry_point`, and saves it there: in the world as authored, or as `layout` lays it out, which must say where every exit of the world leads, what lies at every place an item does and where every room lies.
    --   room: The room's file, by its path, as "rooms/crateria/landing_site.room".
    --   entry_point: The way in, by its name in that room.
    --   layout: The world laid out anew; nil for the world as authored.
    begin_game: (self: Mode, room: string, entry_point: string, layout: Layout?) -> (),
    -- Begins the game itself, in the world as authored, as a new game of it begins: with its opening, unless its data has it begin elsewhere; with the facts recorded so far.
    begin_new_game: (self: Mode) -> (),
    -- Goes to the title, no game begun.
    go_to_title: (self: Mode) -> (),
    [string]: any,
}

-- What code may give for a thing of the kind "mode"; each left out does as the game does.
export type ModeCode = {
    -- It has the screen: what it shows is put there, and its rows added.
    enter: ((self: Mode) -> ())?,
    -- One update of it.
    step: ((self: Mode) -> ())?,
    -- The row `row` was chosen, by the number it was added as.
    --   row: The row's number, the first being 1.
    on_chosen: ((self: Mode, row: number) -> ())?,
    -- The cursor has come to the row `row`.
    --   row: The row's number, the first being 1.
    on_moved_to: ((self: Mode, row: number) -> ())?,
    [string]: any,
}

-- A page of a mod's own that is its code, opened from the mod's page among the mods: a heading, rows the code adds, and a few lines it says beneath them, in the look of the game's own menus (scripted rows). Going back, by cancel or BACK, goes to the mod's page again.
export type Page = {
    -- Adds a row named `name`, and gives its number, from 1. Rows are added as the page is opened.
    --   name: The words of the row.
    --   Gives: The row's number, the first being 1.
    add_row: (self: Page, name: string) -> number,
    -- Shows `value` beside the row `row`.
    --   row: The row's number, as it was given when the row was added.
    --   value: What is shown.
    set_value: (self: Page, row: number, value: string) -> (),
    -- Says `words` beneath the rows, in place of what it said before.
    --   words: What is said; empty for nothing.
    say: (self: Page, words: string) -> (),
    -- Has the sound `name` heard.
    --   name: The sound, by its name: its file is `sounds/`, the name, and `.ogg`.
    play_sound: (self: Page, name: string) -> (),
    -- Closes the page.
    close: (self: Page) -> (),
    [string]: any,
}

-- What code may give for a thing of the kind "page"; each left out does as the game does.
export type PageCode = {
    -- The page is opened: its rows are added here.
    enter: ((self: Page) -> ())?,
    -- The row `row` was chosen, by the number it was added as.
    --   row: The row's number, the first being 1.
    on_chosen: ((self: Page, row: number) -> ())?,
    -- The cursor has come to the row `row`.
    --   row: The row's number, the first being 1.
    on_moved_to: ((self: Page, row: number) -> ())?,
    [string]: any,
}

-- Maridia's glass tube as a look that draws in its place sees it: the pictures its shards show now, as the tube shows them, and nothing to change.
export type SeenGlassTube = {
    -- The picture each of its shards shows now where it is drawn, and the mirror image across the tube of each shard shown at both, as the tube shows them; none before it bursts, or once the last is gone.
    --   Gives: The pictures, each as a look is handed a picture the game showed.
    shards: (self: SeenGlassTube) -> {SeenPicture},
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenGlassTube) -> boolean,
    [string]: any,
}

-- What colours her. Once an update, after she has moved and just before she is shown, each of her glows moves on while what makes it glow holds, and the colouring her suit shows is chosen from what she is doing: the first that holds of her suit's glow as she appears where a saved game is taken up, a drained Samus's glow in the hyper beam's colours, the flash of whatever drains her, a hurt's flash, the shine's glow, the screw attack's glow, the speed booster's, a shot's glow and a full charge's pulse; with none, the colours of the suit she wears. Nothing sets her suit's colouring anywhere else while she is played. A hurt's flash is read from the hurt's own count.
export type Samus = Player & {
    -- How many updates the shot has been held toward a charged shot; 0 while she charges none.
    charged_for: (self: Samus) -> number,
    -- How far a shinespark of Samus's has got: "winding_up" as she waits to be launched, "flying", or "crashing" as she is held where the flight ended; nil while she is in none.
    shinespark: (self: Samus) -> string?,
    -- Launches Samus in a shinespark at once, whatever she is doing, with no shine stored needed and no windup: she first moves in it on her next update. A shine she has stored is spent. The way she faces is left as it is.
    --   across: The way she flies across: 1 right, -1 left, 0 neither.
    --   down: The way she flies up or down: -1 up, 0 neither.
    launch_shinespark: (self: Samus, across: number, down: number) -> (),
    -- How many updates are left before the shine Samus has stored is lost; 0 while she has none.
    shine_left: (self: Samus) -> number,
    -- Has the glow of a shinespark go on for so many updates more, begun where it is not going, whatever she is doing: counted each time her colours are chosen, as the game counts it, her suit is back in its own colours on the last of them. With 0 it ends at once, and her suit is back as her colours are next chosen. A shinespark sets the time its glow has left itself, on each update it flies or crashes; one whose glow is ended with 0 as it flies or crashes goes on setting it with none of it seen, and what is left of it reads as a shine held, as the cartridge has it of a glow that ran out in a windup.
    --   updates: How many updates it has left, in place of what it had; 0 to end it.
    set_spark_glow: (self: Samus, updates: number) -> (),
    [string]: any,
}

-- A rule of the controls that is a mod's code, laid over whichever scheme the player uses: it says which presses, as Samus then is, ask for a thing, and gives the intent of it. What you keep in `self` is there on the next update.
export type ControlRule = {
    [string]: any,
}

-- What the code of a rule of the controls gives.
export type ControlRuleCode = {
    -- Once each played update: the intents to add to what the player asks for, by every intent there is and whether it is held and pressed, Samus as her update begins, and which of the scheme's inputs have a button, each by its name.
    -- What the player asks for is the schemes' own answer, before the game settles anything of it: the player's AUTO RUN is not in it. It adds, and takes nothing away. It is not asked while play is held to the cartridge's.
    settle: (self: ControlRule, intents: { [string]: SchemeInput }, situation: SchemeSituation, scheme: { [string]: boolean }) -> SchemeIntents,
    [string]: any,
}

-- A way to play with the controls that is a mod's code. Its data says which inputs it has; once an update its code is given what each is doing, and gives what the player wants. What you keep in `self` is there on the next update.
export type Scheme = {
    [string]: any,
}

-- What an input of the scheme is doing: whether it is down, whether it went down on this update, and for a stick how far it is pulled each way, from -1 to 1, right and down being more.
export type SchemeInput = { held: boolean, pressed: boolean, x: number, y: number }

-- What the player wants, by the names of the intents, the game's and those the mods declare: an input passed on as it is, or true or false. One left out is not asked for.
export type SchemeIntents = { [string]: SchemeInput | boolean }

-- Samus as she stands as the update's input is read (#5254): her state ("standing", "crouching", "spin_jumping" and the rest, "" with no one in play), her form, her aim ("forward", "up", "down", "diagonal_up" or "diagonal_down"), the way she faces ("left" or "right"), whether she is on the ground, in another's hands or boosting, whether she may crawl, which she needs to roll up, how her arm is held in a jump or a fall ("at_rest", "out" or "forward"), what the controls have armed ("" for the beam alone), whether she spins toward a wall within reach, and whether play is held to the cartridge's.
export type SchemeSituation = { state: string, form: string, aim: string, facing: string, on_ground: boolean, in_anothers_hands: boolean, boosting: boolean, may_crawl: boolean, arm: string, in_hand: string, spins_toward_wall: boolean, held_to_cartridge: boolean }

-- The player's settings of the controls (#5253): the control style and the touch screen's scheme, how solid the touch controls are, the sticks' deadzone and diagonal, AUTO RUN, MOONWALK, HAPTICS and BACKGROUND INPUT.
export type SchemeConfiguration = { control_style: string, touch_scheme: string, touch_opacity: number, deadzone: number, diagonal: number, auto_run: boolean, moonwalk: boolean, haptics: boolean, background_input: boolean }

-- What the code of a control scheme gives.
export type SchemeCode = {
    -- One update: what the player wants, by what the scheme's own inputs are doing, each by its name. One the scheme does not declare is an error to ask for.
    -- It is given Samus as she stands and the player's settings of the controls too, and what it answers is settled into what Samus does as the game's own schemes' answers are: AUTO RUN and MOONWALK by the player's settings, unless the rules its data lists say otherwise.
    step: (self: Scheme, inputs: { [string]: SchemeInput }, situation: SchemeSituation, configuration: SchemeConfiguration) -> SchemeIntents,
    [string]: any,
}

-- Her energy as a look of the HUD sees it that draws its tanks in the game's place: the tanks the game would have drawn, the two figures it draws, and nothing to change.
export type SeenEnergy = {
    -- How much energy there is; while the figures roll to it, the tanks and the figures are those of the value they have got to.
    amount: (self: SeenEnergy) -> number,
    -- The tanks as the game would draw them now, the first to fill first; none while there are none.
    tanks: (self: SeenEnergy) -> {HudTank},
    -- What a full tank is drawn with.
    full_tank: (self: SeenEnergy) -> HudTankLook,
    -- What an empty tank is drawn with.
    empty_tank: (self: SeenEnergy) -> HudTankLook,
    -- The two figures as the game draws them now, the tens first; one turning into another is the one going.
    figures: (self: SeenEnergy) -> {HudFigure},
    -- The colour a leading nought is drawn in: dimmed in the weapon readout's figures, and the second figure's own in the strip's.
    leading_nought_colour: (self: SeenEnergy) -> Colour,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenEnergy) -> boolean,
    [string]: any,
}

-- A power bomb as a look sees it, as the look that draws its blast in the game's place does (`draw_power_bomb_blast`): where it lies, its fuse, its blast's step and the oval, colour and reach of each step of the blast it plays, and nothing to change.
export type SeenPowerBomb = {
    -- Where the bomb lies in the room, and where its blast spreads out from.
    position: (self: SeenPowerBomb) -> (number, number),
    -- How many updates are left of its fuse; nought once it is out.
    fuse_left: (self: SeenPowerBomb) -> number,
    -- How many updates its fuse is in all, from the update it was laid.
    fuse_updates: (self: SeenPowerBomb) -> number,
    -- Whether its blast, or the blast of the crystal flash it started, is under way: from the update its fuse runs out until the last step of the blast is done. Not while it waits through a crystal flash's rise.
    exploding: (self: SeenPowerBomb) -> boolean,
    -- The step of the blast it plays that is shown now, counted from nought; nil while none is: before its fuse is out, through a crystal flash's rise and once its blast is over.
    step: (self: SeenPowerBomb) -> number?,
    -- Whether the blast it plays is that of the crystal flash it started, not its own.
    crystal_flash: (self: SeenPowerBomb) -> boolean,
    -- How many steps the blast it plays shows an oval and a colour for.
    steps: (self: SeenPowerBomb) -> number,
    -- How far across the oval the game shows at a step of the blast it plays reaches from its middle, in pixels; nought for none.
    --   step: The step, counted from nought.
    --   Gives: How far across it reaches.
    oval_at: (self: SeenPowerBomb, step: number) -> number,
    -- The colour the game's oval adds to everything inside it at a step of the blast it plays.
    --   step: The step, counted from nought.
    --   Gives: The colour.
    glow_at: (self: SeenPowerBomb, step: number) -> Colour,
    -- How many steps the blast it plays reaches for, one an update.
    reach_steps: (self: SeenPowerBomb) -> number,
    -- How far across the blast it plays reaches at a step, in pixels, which its hit lands within; nought for a step on which it reaches only the terrain where it lies.
    --   step: The step, counted from nought.
    --   Gives: How far across it reaches.
    reach_at: (self: SeenPowerBomb, step: number) -> number,
    -- How far down the blast, or an oval of it, reaches for how far it reaches across, in pixels.
    --   across: How far across it reaches.
    --   Gives: How far down it reaches.
    down_of: (self: SeenPowerBomb, across: number) -> number,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenPowerBomb) -> boolean,
    [string]: any,
}

-- Samus's shinespark as a look sees it, as the look that shows it in the game's place does (`draw_shinespark`): whether it winds up, flies or has crashed, the way it flies, where she is and the picture she shows; and nothing to change.
export type SeenShinespark = {
    -- Where she is in the room.
    position: (self: SeenShinespark) -> (number, number),
    -- The rectangle of her body in the room.
    body: (self: SeenShinespark) -> Rect,
    -- Whether a shinespark of hers is winding up, waiting to be launched.
    winding_up: (self: SeenShinespark) -> boolean,
    -- Whether she is flying in one.
    flying: (self: SeenShinespark) -> boolean,
    -- Whether one has ended and its crash plays out.
    crashing: (self: SeenShinespark) -> boolean,
    -- The way it flies across, or flew before it crashed: 1 right, -1 left, 0 for straight up, as it winds up, and while she is in none.
    across: (self: SeenShinespark) -> number,
    -- The way it flies up or down, or flew before it crashed: -1 up, and as it winds up; 0 for level and while she is in none.
    down: (self: SeenShinespark) -> number,
    -- The picture her body shows, as a picture a look is handed (`seen_picture`), fixed as it is now; nil while she shows none.
    picture: (self: SeenShinespark) -> SeenPicture?,
    -- Whether the thing seen is gone, as a shot that has struck or left the room: a look that keeps it asks this to know when to stop drawing it, since asking anything else of it then fails. Offered to code for every kind of thing a look sees, as `gone`, by `ModApi`, through gone.
    gone: (self: SeenShinespark) -> boolean,
    [string]: any,
}

return nil
