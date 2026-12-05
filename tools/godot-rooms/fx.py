"""How a room's effect in the old code becomes its liquid and its room effects.

The old code gives each version of a room one "effect": perhaps a liquid with a level, perhaps rain or fog or spores,
with the colour effects it starts. One of those colour effects is the heat that burns Samus, so a room that starts
it has heat. Each of the others that shows on the room's own pictures (rock that glows, lights, lightning) is a colour
effect placed in the room, in the order the old effect starts them. A room entered by certain doors shows a different effect than by its others; what is placed for such an
effect is present only when the room was entered at that door's entry point.
"""
from __future__ import annotations

import json
import os
import re

from enemies import Placed, number, quoted, snake

import legacy

LIQUID = 'res://engine/world/Liquid.cs'
OVERLAY = 'res://engine/world/OverlayEffect.cs'
WAVE = 'res://engine/world/BackdropWaveEffect.cs'
DARKNESS = 'res://game/effects/FirefleaDarkness.cs'

# The experiment of #3999: rain as falling drops, fog as drifting mist, a hot room's shimmer, and water's look.
RAIN = 'res://game/effects/ParticleRain.cs'
FOG = 'res://game/effects/RealFog.cs'
SPORES = 'res://game/effects/FallingSpores.cs'
SHIMMER = 'res://game/effects/HeatShimmer.cs'
# Water dripping from a ceiling where the cartridge drew drips as blocks (#4389).
DRIPS = 'res://game/effects/DrippingWater.cs'
# The glow of a hot room's rock, which the colour effects of its heat pulse (old names ending so) give off light from.
HEAT_GLOW = 'res://game/effects/HeatGlow.cs'
HEAT_COLOURS = ('HeatGlow', 'HeatPhase')
# Colour effects whose colours glow, lighting nothing (the experiment of #3999): Mother Brain's room's flashing red lights,
# the green lights all over the Wrecked Ship's tiles once its power is back (the owner's, 2026-12-01), and the flashing
# red lights on the tubes in Red Brinstar's walls (#4386); in the statues' hallway that last effect is the pillars'
# lights, which throw their light too (BEACON_ROOMS_THROWING).
SHINING_COLOURS = ('TourianGlowingArkanoidBlocksAndRedOrbs', 'WreckedShipGreenLights', 'BeaconFlashing')
# The colour effect of Tourian's throbbing red lights, which light the rooms about them outside Mother Brain's (#4337).
TOURIAN_LIGHTS = 'TourianGlowingArkanoidBlocksAndRedOrbs'
# The flashing red lights' effect, and the rooms where it throws light as it glows: the statues' hallway, whose
# pillars' red lights the owner asked to emit and throw (#4337); the tubes' lights elsewhere emit only (#4386).
BEACON_LIGHTS = 'BeaconFlashing'
BEACON_ROOMS_THROWING = ('StatuesHallway',)
# The colour effect of the throbbing blue star holes of Spore Spawn's room, which glow and throw a soft
# blue light about them (#4327).
SPORE_HOLES = 'SporeSpawnBlueBackgroundSpores'
# Colour effects whose colours glow where, and while, they show red, lighting nothing: the escape's red flashes (#4284).
RED_FLASH_COLOURS = ('TourianBackgroundRedFlashing', 'TourianGeneralLevelRedFlashing',
                     'TourianRedFlashingArkanoidBlocksAndRedOrbs', 'OldTourianRedFlashing', 'UpperCrateriaRedFlashing')
WATER_LOOK = 'res://game/effects/RealWater.cs'
# The look of lava and acid, a hot liquid that boils (the experiment of #3999), linked to its liquid by the generator.
HOT_LOOK = 'res://game/effects/BoilingLiquid.cs'
COLOURS = 'res://engine/world/ColourEffect.cs'

# What heat takes from Samus each update, in hundredths of a point of energy.
HEAT_DAMAGE = 25

# How far each size of tide carries a liquid's surface, and how fast it turns above and below where it lies.
TIDES = {'Small': (8, 0.75, 1.125), 'Large': (32, 0.5, 0.875)}

# The overlays the old code's kinds of effect are, by the name each is known by.
OVERLAYS = {'Rain': 'rain', 'Fog': 'fog', 'Spores': 'spores'}

# The liquid each of the old code's kinds of effect fills a room with. The water of the statues' hall is water.
LIQUIDS = {'Water': 'water', 'TourianEntranceStatue': 'water', 'Lava': 'lava', 'Acid': 'acid'}

# The liquids whose effect moves, and stirs the game's random number, though it has no level in the room.
STIRRING = ('Lava', 'Acid')

# What follows a liquid's name in the name of its type, by how the old code colours it: liquids of one kind that
# differ in colour are types of their own.
COLOURED = {
    ('water', 'WaterAndAcid'): '', ('water', 'GreenMaridiaWater'): '_green', ('water', 'IndigoMaridiaWater'): '_indigo',
    ('water', 'PurpleMaridiaWater'): '_purple', ('water', 'TealMaridiaWater'): '_teal',
    ('lava', 'Lava'): '',
    ('acid', 'None'): '', ('acid', 'Lava'): '_lava', ('acid', 'WaterAndAcid'): '_water',
}


def room_colour_effects() -> dict[str, dict]:
    """
    Each of the old code's colour effects that shows on a room's own pictures, by name: how it starts and what it
    watches, with the height it watches Samus against where it watches that.
    """
    shown_on_rooms = set(re.findall(r'ColourEffectColours\.(\w+)', legacy.without_comments(
        legacy.read('Fx', 'ColourEffects', 'ColourEffectRoomColourDefinitions.cs'))))
    text = legacy.without_comments(legacy.read('Fx', 'ColourEffects', 'ColourEffectAnimations.cs'))
    heights = dict(re.findall(r'const int (\w+) = (\d+);', legacy.without_comments(
        legacy.read('Fx', 'ColourEffects', 'CrateriaLightningDefinitions.cs'))))
    effects = {}
    listed = re.findall(
        r'\[A\.(\w+)\]\s*=\s*new\(ColourEffectStart\.(\w+),\s*ColourEffectColours\.(\w+),\s*'
        r'(?:new\s+)?ColourEffectCondition\.(\w+)(?:\(CrateriaLightningDefinitions\.(\w+)\))?', text)
    for name, start, colours, watches, height in listed:
        if colours in shown_on_rooms:
            effects[name] = {'start': start, 'watches': watches, 'height': int(heights[height]) if height else None}
    if not effects:
        raise ValueError('No colour effect of the old code shows on a room\'s own pictures.')
    return effects


ROOM_COLOUR_EFFECTS = room_colour_effects()


def colour_effect(name: str, ctx) -> Placed:
    """One of the old code's colour effects on a room's own pictures, as the colour effect placed in the room."""
    old = ROOM_COLOUR_EFFECTS[name]
    properties = {'EffectName': quoted(snake(name)), 'StepsFile': quoted('colours/{graphics}/' + snake(name) + '.json')}
    only_when = None
    mini_boss = lambda: ctx.fact(ctx.boss('AreaMiniBoss') + '_defeated')  # noqa: E731
    if old['start'] == 'SkippedOnceAreaMiniBossIsDead':
        only_when = ctx.none_of([mini_boss()])
    elif old['start'] != 'Plain':
        raise ValueError(f'The colour effect {name} starts in a way this does not know: {old["start"]}.')
    if old['watches'] == 'EndsWhenAreaMiniBossDies':
        properties['EndsWhen'] = mini_boss()
    elif old['watches'] == 'RestartsWhileSamusIsHigh':
        properties['RestartsWhile'] = ctx.player_above(old['height'])
    elif old['watches'] != 'WatchesNothing':
        raise ValueError(f'The colour effect {name} watches something this does not know: {old["watches"]}.')
    return Placed(COLOURS, name, properties, at=(0, 0), enemy=False, only_when=only_when)


def effect_things(effect: dict, ctx, told_speed: float | None = None) -> list[Placed]:
    """
    What one of the old code's effects places. `told_speed` is the speed a liquid with a level to go to and no speed
    of its own is given by whatever of the room tells it to go.
    """
    placed: list[Placed] = []
    kind = effect['type']
    if kind in LIQUIDS and effect['start'] is not None:
        start, target = effect['start'], effect['target']
        coloured = (LIQUIDS[kind], effect['tint'])
        if coloured not in COLOURED:
            raise ValueError(f'No liquid is known for the effect {kind} coloured {effect["tint"]}.')
        name = LIQUIDS[kind] + COLOURED[coloured]
        properties = {'TypeFile': quoted(f'liquids/{name}.json')}
        if effect['drifts']:
            properties['Drifts'] = 'true'

        # Water held back from her until something of the room lets it in: the glass tube does, once it is broken.
        if effect['held_back']:
            properties['HeldBack'] = 'true'

        # A liquid given a level to go to and no speed stays where it is, unless something of the room gives it a
        # speed as it tells it to go: then it waits where it is to be told.
        moves = target is not None and number(effect['speed']).lstrip('-') not in ('0', '0.0')
        # One that waits to be told to fall waits raised, as one that waits to be told to rise waits low.
        waits = target is not None and not moves and told_speed is not None
        rises = (moves or waits) and target < start
        falls = (moves or waits) and target > start
        properties['LowSurface'] = str(target if falls else start)
        properties['HighSurface'] = str(target if rises else start)
        if falls:
            properties['StartsRaised'] = 'true'
        if rises or falls:
            properties['MoveSpeed'] = repr(told_speed) if waits else number(effect['speed']).lstrip('-')
            properties['MoveDelay'] = str(effect['delay'])
        if effect['tide'] in TIDES:
            reach, above, below = TIDES[effect['tide']]
            properties.update({'TideReach': str(reach), 'TideTurnAbove': repr(above), 'TideTurnBelow': repr(below)})
        if (rises or falls) and not waits:
            # It sets off by itself as the room is set up: the old effect's step sets it waiting on its second pass,
            # which a door's passage makes before play begins.
            properties['SetsOffAtOnce'] = 'true'
        placed.append(Placed(LIQUID, 'Liquid', properties, at=(0, 0), enemy=False))
        if LIQUIDS[kind] == 'water':
            # Its look pairs with it by the number the two are given alike: "WaterLook2" with "Liquid2".
            placed.append(Placed(WATER_LOOK, 'WaterLook', {}, at=(0, 0), enemy=False))
        else:
            # Lava's or acid's look follows it straight after it; the room generator links the two.
            placed.append(Placed(HOT_LOOK, 'BoilingLook', {}, at=(0, 0), enemy=False))
    elif kind in STIRRING and effect['start'] is None:
        # Lava's or acid's effect with no level: the liquid is the room's, lying below it all through. Nothing is
        # ever under it and it is seen nowhere, but it moves, and the game's random number is stirred by its moves
        # as by any lava's: the old effect stirs the number whether or not it has a level (RoomFxOverlayState).
        coloured = (LIQUIDS[kind], effect['tint'])
        if coloured not in COLOURED:
            raise ValueError(f'No liquid is known for the effect {kind} coloured {effect["tint"]}.')
        placed.append(Placed(LIQUID, 'Liquid', {
            'TypeFile': quoted(f'liquids/{LIQUIDS[kind] + COLOURED[coloured]}.json'), 'LiesBelowRoom': 'true'}, at=(0, 0), enemy=False))
    # What lies behind the room wavers with its water, or sways with the heat of its lava or acid, where the old
    # effect says so, whether or not any liquid is in sight. The statue's water moves the statue with that motion,
    # not the background.
    if effect['waves_backdrops'] and kind in ('Lava', 'Acid'):
        # The air shimmers over the heat, in place of the cartridge's swaying, which shows with the shimmer switched off.
        placed.append(Placed(SHIMMER, 'HeatShimmer', {
            'EffectName': quoted('heat_shimmer'), 'WaveFile': quoted('effects/backdrop_wave_heat.json')}, at=(0, 0), enemy=False))
    elif effect['waves_backdrops'] and kind == 'Water':
        placed.append(Placed(WAVE, 'BackdropWave', {
            'EffectName': quoted('backdrop_wave'),
            'WaveFile': quoted(f'effects/backdrop_wave_{"water" if kind == "Water" else "heat"}.json')}, at=(0, 0), enemy=False))
    # The heat's burn is one of the old effect's colour effects, so it is held still with the room's colours.
    if 'SamusInHeat' in effect['colours']:
        placed.append(Placed(OVERLAY, 'Heat', {
            'EffectName': quoted('heat'), 'DamageHundredths': str(HEAT_DAMAGE), 'AmongColours': 'true'}, at=(0, 0), enemy=False))
    if kind == 'Rain':
        # Rain falls as drops, over the overlay's own pictures, shown with rain switched off.
        placed.append(Placed(RAIN, kind, {'EffectName': quoted('rain'), 'LookFile': quoted('effects/rain.json')}, at=(0, 0), enemy=False))
    elif kind == 'Fog':
        # Fog drifts as the overlay's own look says.
        placed.append(Placed(FOG, kind, {'EffectName': quoted('fog'), 'LookFile': quoted('effects/fog.json')}, at=(0, 0), enemy=False))
    elif kind == 'Spores':
        # Spores fall as petals one by one, cut from the overlay's own pictures, its look the overlay's.
        placed.append(Placed(SPORES, kind, {
            'EffectName': quoted('spores'), 'LookFile': quoted('effects/spores.json')}, at=(0, 0), enemy=False))
    elif kind in OVERLAYS:
        placed.append(Placed(OVERLAY, kind, {
            'EffectName': quoted(OVERLAYS[kind]), 'LookFile': quoted(f'effects/{OVERLAYS[kind]}.json')}, at=(0, 0), enemy=False))
    if kind == 'Fireflea':
        placed.append(Placed(DARKNESS, 'Darkness', {'EffectName': quoted('darkness')}, at=(0, 0), enemy=False))
    # Its colour effects on the room's own pictures, in the order it starts them.
    placed.extend(colour_effect(name, ctx) for name in effect['colours'] if name in ROOM_COLOUR_EFFECTS)
    return placed


def things(selection: dict, ctx, entry_point, told_speed: float | None = None) -> list[Placed]:
    """
    What a version's effect places. `entry_point` gives the entry point of the room that one of the old code's doors
    arrives at; `told_speed` is as for `effect_things`.
    """
    placed: list[Placed] = []
    by_door = [(entry_point(door), effect) for door, effect in selection['doors']]
    def also(thing: Placed, entered: str) -> str:
        """A thing's own condition, if it has one, together with the way the room was entered."""
        return entered if thing.only_when is None else ctx.all_of([thing.only_when, entered])

    for point, effect in by_door:
        mine = effect_things(effect, ctx, told_speed)
        for thing in mine:
            thing.only_when = also(thing, ctx.entered_at(point))
        placed.extend(mine)
    if selection['default'] is not None:
        mine = effect_things(selection['default'], ctx, told_speed)
        if by_door:
            for thing in mine:
                thing.only_when = also(thing, ctx.none_of([ctx.entered_at(point) for point, _ in by_door]))
        placed.extend(mine)
    return placed


# The Chozo statues built of tiles (the experiment of #3999): the common tiles 69-73 and 100-102, mirrored or not, in
# every area's set but Ceres's, whose own tiles of those numbers are other things. Light falls on them through and
# through, as on a thing standing in the room, not as on rock.
STATUE_TILE = re.compile(r'^tiles/(?!ceres|blue_ceres|white_ceres)[^/]+/(69|70|71|72|73|100|101|102)(_h)?(_v)?\.png$')


# Glass, the one thing that stops Samus and lets light through (the owner's, 2026-12-05, #4558: "nothing that blocks samus
# should allow light _out the other side_", save "the noob tube glass" and "The wrecked ship has glass domes as well.
# Those should let light pass through. Baiscally only glass because... glass"): Maridia's glass tube, its top and its
# bottom, and the Wrecked Ship's glass domes, as the ship has them with its power off and on.
GLASS_TILE = re.compile(r'^tiles/(?:(?:sandless|sandy)_maridia/(?:806|807|808|809|810|862|863)'
                        r'|wrecked_ship_power_o(?:n|ff)/(?:350|351|382|383|458|459))(?:_[^/]*)?\.png$')


def light_passes(godot: str, layouts: list[str]) -> list[str]:
    """The pictures of a room's layouts that light passes through though they stop Samus: its glass."""
    pictures = set()
    for layout in layouts:
        with open(os.path.join(godot, 'assets', layout), encoding='utf-8') as source:
            tiles = json.load(source)['tiles']
        pictures.update(tile['picture'] for tile in tiles.values() if GLASS_TILE.match(tile.get('picture', '')))
    return sorted(pictures)


def lit_through(godot: str, layouts: list[str]) -> list[str]:
    """The pictures of a room's layouts that light falls on through and through: its statues' tiles."""
    pictures = set()
    for layout in layouts:
        with open(os.path.join(godot, 'assets', layout), encoding='utf-8') as source:
            tiles = json.load(source)['tiles']
        pictures.update(tile['picture'] for tile in tiles.values() if STATUE_TILE.match(tile.get('picture', '')))
    return sorted(pictures)
