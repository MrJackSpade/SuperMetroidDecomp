using Engine.Json;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Not the cartridge's: what Rebirth places in a room for a display wider than the cartridge's, as the room's file writes each
/// thing. The parts of a room hidden from such a display until Samus finds them (hidden_area), the screens shown to it or closed
/// to it beyond the camera's own (screen_shown_to_display, screen_closed_to_display and what opens one, screen_shown_from_top),
/// how the room is set against it (wide_display), and the rooms' tiles shown beside a room (tiles_beside).
/// </summary>
internal sealed partial class RoomFileWriter
{
    /// <summary>Each room's, by its file under the rooms' folder: the name of the thing it comes after among the room's own, none for the first, its name, and the thing.</summary>
    private static readonly JsonObject Display = (JsonObject)JsonValue.Parse(""""
{
 "brinstar/big_pink": [
  [
   "PipeOpening3",
   "HiddenChargeBeam",
   {
    "kind": "hidden_area",
    "hides": [
     [
      656,
      1744,
      128,
      48
     ],
     [
      512,
      1792,
      256,
      256
     ]
    ],
    "reveals": [
     [
      704,
      1648,
      48,
      48
     ],
     [
      672,
      1752,
      96,
      56
     ],
     [
      512,
      1792,
      256,
      256
     ]
    ],
    "remembered_as": "big_pink_hidden_charge_beam"
   }
  ],
  [
   "PipeOpening3",
   "HiddenBehindChargeBeam",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      1792,
      256,
      256
     ]
    ],
    "reveals": [
     [
      256,
      1792,
      256,
      256
     ]
    ],
    "remembered_as": "big_pink_hidden_behind_charge_beam"
   }
  ],
  [
   "Screen4x6",
   "ShownToDisplay1x8",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     2048
    ]
   }
  ],
  [
   "Screen4x6",
   "ShownToDisplay2x8",
   {
    "kind": "screen_shown_to_display",
    "at": [
     512,
     2048
    ]
   }
  ],
  [
   "Screen4x6",
   "ShownToDisplay3x7",
   {
    "kind": "screen_shown_to_display",
    "at": [
     768,
     1792
    ]
   }
  ],
  [
   "Plants",
   "WideDisplay",
   {
    "kind": "wide_display",
    "priority_screens": [
     [
      0,
      0
     ]
    ],
    "shown_against_right": true
   }
  ]
 ],
 "brinstar/blue_brinstar_energy_tank": [
  [
   "Doorway2",
   "HiddenShaftTop",
   {
    "kind": "hidden_area",
    "hides": [
     [
      608,
      512,
      48,
      32
     ]
    ],
    "reveals": [
     [
      624,
      160,
      16,
      384
     ],
     [
      624,
      544,
      32,
      112
     ]
    ],
    "remembered_as": "blue_brinstar_energy_tank_hidden_shaft_top"
   }
  ],
  [
   "Backdrop",
   "HiddenShaft",
   {
    "kind": "hidden_area",
    "hides": [
     [
      512,
      256,
      256,
      280
     ]
    ],
    "reveals": [
     [
      624,
      560,
      32,
      96
     ],
     [
      512,
      0,
      256,
      512
     ]
    ],
    "remembered_as": "blue_brinstar_energy_tank_hidden_shaft"
   }
  ]
 ],
 "brinstar/brinstar_reserve_tank": [
  [
   "SeatedChozo",
   "HiddenRightHalf",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      0,
      256,
      256
     ]
    ],
    "reveals": [
     [
      224,
      176,
      16,
      16
     ],
     [
      256,
      0,
      256,
      256
     ]
    ],
    "remembered_as": "brinstar_reserve_tank_hidden_right_half"
   }
  ]
 ],
 "brinstar/caterpillar": [
  [
   "Doorway5",
   "HiddenRightTunnel",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      768,
      256,
      256
     ]
    ],
    "reveals": [
     [
      232,
      848,
      40,
      72
     ],
     [
      256,
      768,
      512,
      256
     ]
    ],
    "remembered_as": "caterpillar_hidden_right_tunnel"
   }
  ],
  [
   "Doorway5",
   "HiddenShaftBelowBlocks",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      1504,
      256,
      288
     ]
    ],
    "reveals": [
     [
      80,
      1440,
      32,
      64
     ],
     [
      0,
      1504,
      256,
      544
     ]
    ],
    "remembered_as": "caterpillar_hidden_shaft_below_blocks"
   }
  ]
 ],
 "brinstar/early_supers": [
  [
   "ShutterHousing3",
   "HiddenTop",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      0,
      768,
      256
     ]
    ],
    "reveals": [
     [
      64,
      128,
      16,
      160
     ]
    ],
    "revealed_when": {
     "block_broken": "672,272"
    },
    "remembered_as": "early_supers_hidden_top"
   }
  ],
  [
   "ShutterHousing3",
   "HiddenLeftShaft",
   {
    "kind": "hidden_area",
    "hides": [
     [
      64,
      256,
      16,
      32
     ]
    ],
    "reveals": [
     [
      64,
      128,
      16,
      160
     ]
    ],
    "cover_from": [
     80,
     256,
     32,
     32
    ],
    "remembered_as": "early_supers_hidden_left_shaft"
   }
  ],
  [
   "ShutterHousing3",
   "HiddenRightShaft",
   {
    "kind": "hidden_area",
    "hides": [
     [
      656,
      256,
      48,
      32
     ]
    ],
    "revealed_when": {
     "block_broken": "672,272"
    },
    "cover_from": [
     720,
     256,
     32,
     32
    ],
    "remembered_as": "early_supers_hidden_right_shaft"
   }
  ]
 ],
 "brinstar/green_hill_zone": [
  [
   "PipeOpeningFacingRight3",
   "HiddenBehindPipe",
   {
    "kind": "hidden_area",
    "hides": [
     [
      864,
      320,
      160,
      112
     ]
    ],
    "reveals": [
     [
      752,
      368,
      112,
      32
     ],
     [
      864,
      320,
      160,
      112
     ]
    ],
    "remembered_as": "green_hill_zone_hidden_behind_pipe"
   }
  ]
 ],
 "brinstar/kraid": [
  [
   "Doorway2",
   "HiddenAboveRoof",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      0,
      512,
      288
     ]
    ],
    "revealed_when": {
     "any": [
      {
       "fact_recorded": "kraid_grown"
      },
      {
       "fact_recorded": "kraid_defeated"
      }
     ]
    },
    "remembered_as": "kraid_hidden_above_roof"
   }
  ],
  [
   "Doorway2",
   "ShownToDisplay1x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     256
    ]
   }
  ],
  [
   "KraidColours",
   "WideDisplay",
   {
    "kind": "wide_display",
    "hides_below_view_rest": true
   }
  ]
 ],
 "brinstar/kraid_eye_door": [
  [
   "DeadSoldier",
   "ShownToDisplay1x0",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     0
    ]
   }
  ]
 ],
 "brinstar/morph_ball": [
  [
   "Doorway2",
   "PowerBombWall",
   {
    "kind": "screen_closed_to_display",
    "at": [
     768,
     512
    ]
   }
  ],
  [
   "Doorway2",
   "PowerBombWallReached",
   {
    "kind": "trigger",
    "at": [
     1008,
     640
    ],
    "size": [
     16,
     64
    ],
    "target": "PowerBombWall",
    "what": "open"
   }
  ]
 ],
 "brinstar/pink_brinstar_power_bombs": [
  [
   "Arriving2",
   "HiddenBelowFloor",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      208,
      256,
      256
     ]
    ],
    "reveals": [
     [
      0,
      208,
      256,
      256
     ]
    ],
    "remembered_as": "pink_brinstar_power_bombs_hidden_below_floor"
   }
  ]
 ],
 "brinstar/spore_spawn": [
  [
   "SporeSpawnHusk",
   "HiddenAboveSporeSpawn",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      0,
      256,
      488
     ]
    ],
    "revealed_when": {
     "any": [
      {
       "fact_recorded": "spore_spawn_defeated"
      },
      {
       "fact_recorded": "all_items_spawn"
      }
     ]
    },
    "remembered_as": "spore_spawn_hidden_above"
   }
  ]
 ],
 "brinstar/spore_spawn_super": [
  [
   "PipeOpening",
   "HiddenShaft",
   {
    "kind": "hidden_area",
    "hides": [
     [
      320,
      224,
      128,
      928
     ]
    ],
    "reveals": [
     [
      368,
      176,
      32,
      976
     ]
    ],
    "remembered_as": "spore_spawn_super_hidden_shaft"
   }
  ],
  [
   "DoorToSporeSpawnFarming",
   "ShownToDisplay1x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     256
    ]
   }
  ],
  [
   "DoorToSporeSpawnFarming",
   "ShownToDisplay0x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     256
    ]
   }
  ],
  [
   "DoorToSporeSpawnFarming",
   "ShownToDisplay0x2",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     512
    ]
   }
  ],
  [
   "DoorToSporeSpawnFarming",
   "ShownToDisplay0x3",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     768
    ]
   }
  ],
  [
   "DoorToSporeSpawnFarming",
   "ShownToDisplay0x4",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     1024
    ]
   }
  ],
  [
   "DoorToSporeSpawnFarming",
   "ShownToDisplay0x5",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     1280
    ]
   }
  ],
  [
   "DoorToSporeSpawnFarming",
   "ShownToDisplay0x6",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     1536
    ]
   }
  ],
  [
   "DoorToSporeSpawnFarming",
   "ShownToDisplay0x7",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     1792
    ]
   }
  ],
  [
   "Plants",
   "WideDisplay",
   {
    "kind": "wide_display",
    "hides_below_view_rest": true
   }
  ]
 ],
 "brinstar/warehouse_entrance": [
  [
   "Monster",
   "HiddenPathRight",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      0,
      256,
      512
     ]
    ],
    "reveals": [
     [
      240,
      112,
      48,
      48
     ],
     [
      512,
      0,
      256,
      512
     ]
    ],
    "remembered_as": "warehouse_entrance_hidden_path_right"
   }
  ]
 ],
 "brinstar/warehouse_kihunter": [
  [
   "Doorway3",
   "ShownFromTop0x0",
   {
    "kind": "screen_shown_from_top"
   }
  ],
  [
   "Doorway3",
   "ShownFromTop1x0",
   {
    "kind": "screen_shown_from_top",
    "at": [
     256,
     0
    ]
   }
  ],
  [
   "Doorway3",
   "ShownToDisplay0x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     256
    ]
   }
  ],
  [
   "Doorway3",
   "ShownToDisplay2x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     512,
     256
    ]
   }
  ],
  [
   "Doorway3",
   "HiddenUnderFloor",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      256,
      272,
      176
     ]
    ],
    "reveals": [
     [
      352,
      208,
      48,
      208
     ],
     [
      352,
      352,
      160,
      64
     ]
    ],
    "remembered_as": "warehouse_kihunter_hidden_under_floor"
   }
  ]
 ],
 "brinstar/warehouse_zeela": [
  [
   "Doorway3",
   "HiddenRightSide",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      256,
      256,
      256
     ]
    ],
    "reveals": [
     [
      112,
      400,
      400,
      16
     ],
     [
      256,
      256,
      256,
      256
     ]
    ],
    "remembered_as": "warehouse_zeela_hidden_right_side"
   }
  ]
 ],
 "ceres/ceres_ridley": [
  [
   "Haze2",
   "WideDisplay",
   {
    "kind": "wide_display",
    "hides_below_view_rest": true
   }
  ]
 ],
 "crateria/climb": [
  [
   "Doorway5",
   "HiddenUpperLoop",
   {
    "kind": "hidden_area",
    "hides": [
     [
      512,
      0,
      256,
      512
     ]
    ],
    "reveals": [
     [
      480,
      64,
      48,
      48
     ],
     [
      512,
      0,
      256,
      512
     ]
    ],
    "remembered_as": "climb_hidden_upper_loop"
   }
  ],
  [
   "Doorway5",
   "HiddenLowerLoop",
   {
    "kind": "hidden_area",
    "hides": [
     [
      512,
      1536,
      256,
      512
     ]
    ],
    "reveals": [
     [
      480,
      1872,
      48,
      48
     ],
     [
      512,
      1536,
      256,
      512
     ]
    ],
    "remembered_as": "climb_hidden_lower_loop"
   }
  ],
  [
   "Doorway5",
   "HiddenEscapeExit",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      1792,
      256,
      512
     ]
    ],
    "reveals": [
     [
      256,
      2144,
      16,
      64
     ],
     [
      0,
      1792,
      256,
      512
     ]
    ],
    "revealed_when": {
     "fact_recorded": "escape_started"
    },
    "remembered_as": "climb_hidden_escape_exit"
   }
  ]
 ],
 "crateria/east_ocean": [
  [
   "Liquid",
   "CeilingPadding",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      896,
      1792,
      160
     ]
    ],
    "cover_from": [
     1600,
     1056,
     32,
     32
    ]
   }
  ]
 ],
 "crateria/gauntlet_energy_tank": [
  [
   "HeatShimmer",
   "HiddenLeftOfPillars",
   {
    "kind": "hidden_area",
    "hides": [
     [
      1024,
      0,
      224,
      256
     ]
    ],
    "reveals": [
     [
      1216,
      176,
      160,
      32
     ],
     [
      1024,
      0,
      224,
      256
     ]
    ],
    "revealed_when": {
     "entered_at": "ToGreenPiratesShaft"
    },
    "remembered_as": "gauntlet_energy_tank_hidden_left_of_pillars"
   }
  ]
 ],
 "crateria/green_pirates_shaft": [
  [
   "DoorToLowerMushrooms",
   "HiddenShaftTop",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      0,
      256,
      24
     ]
    ],
    "remembered_as": "green_pirates_shaft_hidden_top"
   }
  ]
 ],
 "crateria/landing_site": [
  [
   "AtZebesArrival",
   "WideDisplay",
   {
    "kind": "wide_display",
    "shown_against_bottom": true
   }
  ]
 ],
 "crateria/parlor": [
  [
   "Screen4x4",
   "ShownToDisplay4x0",
   {
    "kind": "screen_shown_to_display",
    "at": [
     1024,
     0
    ]
   }
  ],
  [
   "AnimalsGone",
   "WideDisplay",
   {
    "kind": "wide_display",
    "priority_screens": [
     [
      0,
      0
     ]
    ]
   }
  ]
 ],
 "crateria/pit": [
  [
   "BrokenTankRemains",
   "HiddenChamber",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      224,
      176,
      288
     ]
    ],
    "reveals": [
     [
      64,
      160,
      48,
      64
     ],
     [
      0,
      224,
      176,
      288
     ]
    ],
    "cover_from": [
     176,
     224,
     128,
     288
    ],
    "remembered_as": "pit_hidden_chamber"
   }
  ],
  [
   "Fog",
   "WideDisplay",
   {
    "kind": "wide_display",
    "shown_against_left": true
   }
  ]
 ],
 "crateria/west_ocean": [
  [
   "Backdrop",
   "WideDisplay",
   {
    "kind": "wide_display",
    "shown_across_from_middle_row": true
   }
  ]
 ],
 "maridia/aqueduct": [
  [
   "Doorway4",
   "ShownToDisplay1x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     256
    ]
   }
  ]
 ],
 "maridia/fish_tank": [
  [
   "Backdrop",
   "WideDisplay",
   {
    "kind": "wide_display",
    "shown_across_from_middle_row": true
   }
  ]
 ],
 "maridia/halfie_climb": [
  [
   "Doorway4",
   "HiddenCorridor",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      512,
      1024,
      256
     ]
    ],
    "reveals": [
     [
      224,
      656,
      32,
      16
     ],
     [
      256,
      512,
      1024,
      256
     ]
    ],
    "remembered_as": "halfie_climb_hidden_corridor"
   }
  ]
 ],
 "maridia/main_street": [
  [
   null,
   "ShownToDisplay2x7",
   {
    "kind": "screen_shown_to_display",
    "at": [
     512,
     1792
    ]
   }
  ]
 ],
 "maridia/northwest_maridia_bug": [
  [
   null,
   "PaddingAbove",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      -48,
      1024,
      48
     ]
    ],
    "cover_from": [
     0,
     0,
     1024,
     16
    ]
   }
  ],
  [
   null,
   "PaddingBelow",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      512,
      1024,
      16
     ]
    ],
    "cover_from": [
     0,
     496,
     1024,
     16
    ]
   }
  ],
  [
   "Doorway2",
   "ShownToDisplay1x0",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     0
    ]
   }
  ],
  [
   "Doorway2",
   "ShownToDisplay1x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     256
    ]
   }
  ]
 ],
 "maridia/plasma_spark": [
  [
   "Liquid",
   "WallAroundToilet",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      1024,
      256,
      512
     ]
    ],
    "cover_from": [
     192,
     832,
     16,
     16
    ]
   }
  ],
  [
   "Liquid",
   "ShownToDisplay0x4",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     1024
    ]
   }
  ],
  [
   "Liquid",
   "ShownToDisplay0x5",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     1280
    ]
   }
  ],
  [
   "Liquid",
   "ShownToDisplay0x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     256
    ]
   }
  ],
  [
   "Liquid",
   "ShownToDisplay0x3",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     768
    ]
   }
  ],
  [
   "FromPseudoPlasmaSparkToPlasmaSpark",
   "WideDisplay",
   {
    "kind": "wide_display",
    "hides_below_view_rest": true
   }
  ]
 ],
 "maridia/red_fish": [
  [
   "Doorway2",
   "HiddenBallTube",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      0,
      256,
      256
     ]
    ],
    "reveals": [
     [
      496,
      96,
      48,
      16
     ],
     [
      0,
      0,
      512,
      256
     ]
    ],
    "remembered_as": "red_fish_hidden_ball_tube"
   }
  ]
 ],
 "maridia/shaktool": [
  [
   "Doorway2",
   "ShownToDisplay1x0",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     0
    ]
   }
  ]
 ],
 "maridia/springball": [
  [
   "SeatedChozo",
   "ShownToDisplay1x0",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     0
    ]
   }
  ]
 ],
 "maridia/the_precious": [
  [
   null,
   "PaddingAbove",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      -48,
      512,
      48
     ]
    ],
    "cover_from": [
     0,
     0,
     512,
     32
    ]
   }
  ],
  [
   "Doorway2",
   "ShownToDisplay1x2",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     512
    ]
   }
  ],
  [
   "Backdrop",
   "WideDisplay",
   {
    "kind": "wide_display",
    "hides_below_view_rest": true,
    "shown_against_left": true
   }
  ]
 ],
 "maridia/toilet": [
  [
   null,
   "AqueductBeside",
   {
    "kind": "tiles_beside",
    "layout_file": "rooms/maridia/aqueduct_in_sandy_maridia.json",
    "lies_at": [
     -512,
     1024
    ],
    "backdrop": "backdrops/sandy_maridia/level_aqueduct.png",
    "shows": [
     [
      -128,
      1024,
      128,
      768
     ],
     [
      256,
      1024,
      128,
      768
     ]
    ]
   }
  ],
  [
   null,
   "BotwoonHallwayBeside",
   {
    "kind": "tiles_beside",
    "layout_file": "rooms/maridia/botwoon_hallway_in_sandy_maridia.json",
    "lies_at": [
     -512,
     768
    ],
    "backdrop": "backdrops/sandy_maridia/level_botwoon_hallway.png",
    "shows": [
     [
      -128,
      768,
      128,
      256
     ],
     [
      256,
      768,
      128,
      256
     ]
    ]
   }
  ],
  [
   null,
   "EastAqueductQuicksandBeside",
   {
    "kind": "tiles_beside",
    "layout_file": "rooms/maridia/east_aqueduct_quicksand_in_sandy_maridia.json",
    "lies_at": [
     256,
     1792
    ],
    "backdrop": "backdrops/sandy_maridia/maridia_falling_sand.png",
    "shows": [
     [
      256,
      1792,
      128,
      512
     ]
    ]
   }
  ],
  [
   null,
   "EastSandHoleBeside",
   {
    "kind": "tiles_beside",
    "layout_file": "rooms/maridia/east_sand_hole_in_sandy_maridia.json",
    "lies_at": [
     256,
     2304
    ],
    "backdrop": "backdrops/sandy_maridia/level_east_sand_hole.png",
    "shows": [
     [
      256,
      2304,
      128,
      256
     ]
    ]
   }
  ],
  [
   null,
   "PlasmaSparkBeside",
   {
    "kind": "tiles_beside",
    "layout_file": "rooms/maridia/plasma_spark_in_sandless_maridia.json",
    "lies_at": [
     0,
     -768
    ],
    "backdrop": "backdrops/sandless_maridia/level_plasma_spark.png",
    "shows": [
     [
      256,
      0,
      128,
      768
     ]
    ]
   }
  ],
  [
   null,
   "PseudoPlasmaSparkBeside",
   {
    "kind": "tiles_beside",
    "layout_file": "rooms/maridia/pseudo_plasma_spark_in_sandless_maridia.json",
    "lies_at": [
     -1024,
     -256
    ],
    "backdrop": "backdrops/sandless_maridia/level_pseudo_plasma_spark.png",
    "shows": [
     [
      -128,
      0,
      128,
      512
     ]
    ]
   }
  ],
  [
   null,
   "WestAqueductQuicksandBeside",
   {
    "kind": "tiles_beside",
    "layout_file": "rooms/maridia/west_aqueduct_quicksand_in_sandy_maridia.json",
    "lies_at": [
     -256,
     1792
    ],
    "backdrop": "backdrops/sandy_maridia/maridia_falling_sand.png",
    "shows": [
     [
      -128,
      1792,
      128,
      512
     ]
    ]
   }
  ],
  [
   null,
   "WestSandHoleBeside",
   {
    "kind": "tiles_beside",
    "layout_file": "rooms/maridia/west_sand_hole_in_sandy_maridia.json",
    "lies_at": [
     -512,
     2304
    ],
    "backdrop": "backdrops/sandy_maridia/level_west_sand_hole.png",
    "shows": [
     [
      -128,
      2304,
      128,
      256
     ]
    ]
   }
  ]
 ],
 "maridia/watering_hole": [
  [
   "Doorway",
   "ShownToDisplay1x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     256
    ]
   }
  ],
  [
   "Doorway",
   "ShownToDisplay1x2",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     512
    ]
   }
  ]
 ],
 "norfair/bat_cave": [
  [
   "Doorway2",
   "HiddenTop",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      0,
      256,
      256
     ]
    ],
    "reveals": [
     [
      0,
      0,
      256,
      256
     ]
    ],
    "revealed_when": {
     "any": [
      {
       "block_broken": "144,272"
      },
      {
       "block_broken": "160,160"
      },
      {
       "entered_at": "ToSpeedBoosterHall"
      }
     ]
    },
    "remembered_as": "bat_cave_hidden_top"
   }
  ],
  [
   "Doorway2",
   "HiddenShaft",
   {
    "kind": "hidden_area",
    "hides": [
     [
      144,
      256,
      32,
      16
     ]
    ],
    "reveals": [
     [
      0,
      0,
      256,
      256
     ]
    ],
    "revealed_when": {
     "any": [
      {
       "block_broken": "144,272"
      },
      {
       "block_broken": "160,160"
      },
      {
       "entered_at": "ToSpeedBoosterHall"
      }
     ]
    },
    "cover_from": [
     176,
     256,
     32,
     16
    ],
    "remembered_as": "bat_cave_hidden_shaft"
   }
  ]
 ],
 "norfair/bubble_mountain": [
  [
   "MirroredDemonHeadPost",
   "ShownToDisplay0x3",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     768
    ]
   }
  ]
 ],
 "norfair/crocomire": [
  [
   "WallRattles",
   "WideDisplay",
   {
    "kind": "wide_display",
    "priority_screens": [
     [
      0,
      0
     ],
     [
      1,
      0
     ]
    ]
   }
  ]
 ],
 "norfair/hi_jump_energy_tank": [
  [
   "Doorway2",
   "ShownToDisplay1x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     256
    ]
   }
  ]
 ],
 "norfair/ice_beam_snake": [
  [
   "Doorway3",
   "HiddenIceBeamWay",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      256,
      256,
      256
     ]
    ],
    "reveals": [
     [
      240,
      368,
      16,
      16
     ],
     [
      256,
      256,
      256,
      256
     ]
    ],
    "remembered_as": "ice_beam_snake_hidden_ice_beam_way"
   }
  ]
 ],
 "norfair/kronic_boost": [
  [
   "RoomHeat",
   "HiddenPassage",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      256,
      256,
      256
     ]
    ],
    "reveals": [
     [
      0,
      256,
      272,
      256
     ]
    ],
    "remembered_as": "kronic_boost_hidden_passage"
   }
  ]
 ],
 "norfair/lower_norfair_fireflea": [
  [
   "Doorway3",
   "HiddenStatueMouth",
   {
    "kind": "hidden_area",
    "hides": [
     [
      512,
      800,
      256,
      224
     ]
    ],
    "reveals": [
     [
      496,
      864,
      16,
      48
     ],
     [
      512,
      768,
      256,
      256
     ]
    ],
    "cover": "backdrops/unheated_norfair/level_lower_norfair_fireflea.png",
    "cover_part": [
     240,
     80,
     16,
     16
    ],
    "remembered_as": "lower_norfair_fireflea_hidden_statue_mouth"
   }
  ]
 ],
 "norfair/lower_norfair_spring_ball_maze": [
  [
   "DemonHeadPost2",
   "ShownToDisplay1x0",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     0
    ]
   }
  ]
 ],
 "norfair/mickey_mouse": [
  [
   "DemonHeadPost2",
   "HiddenPocket",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      0,
      768,
      768
     ]
    ],
    "reveals": [
     [
      736,
      336,
      48,
      32
     ],
     [
      0,
      0,
      768,
      768
     ]
    ],
    "remembered_as": "mickey_mouse_hidden_pocket"
   }
  ]
 ],
 "norfair/pillar": [
  [
   "Backdrop",
   "WideDisplay",
   {
    "kind": "wide_display",
    "shown_against_left": true
   }
  ]
 ],
 "norfair/red_kihunter_shaft": [
  [
   null,
   "HiddenBottom",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      256,
      256,
      1024
     ]
    ],
    "reveals": [
     [
      0,
      272,
      256,
      1008
     ]
    ],
    "revealed_when": {
     "any": [
      {
       "block_broken": "113,257"
      },
      {
       "entered_at": "ToLowerNorfairSave"
      },
      {
       "entered_at": "ToWasteland"
      }
     ]
    },
    "remembered_as": "red_kihunter_shaft_hidden_bottom"
   }
  ],
  [
   null,
   "HiddenBallPath",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      1120,
      288,
      80
     ]
    ],
    "reveals": [
     [
      224,
      1152,
      320,
      16
     ]
    ],
    "revealed_when": {
     "entered_at": "ToWasteland"
    },
    "remembered_as": "red_kihunter_shaft_hidden_ball_path"
   }
  ]
 ],
 "norfair/single_chamber": [
  [
   "Doorway5",
   "HiddenBallTunnel",
   {
    "kind": "hidden_area",
    "hides": [
     [
      256,
      0,
      256,
      256
     ]
    ],
    "reveals": [
     [
      256,
      0,
      256,
      256
     ],
     [
      1232,
      160,
      16,
      48
     ]
    ],
    "remembered_as": "single_chamber_hidden_ball_tunnel"
   }
  ]
 ],
 "norfair/spiky_platforms_tunnel": [
  [
   "RoomHeat",
   "HiddenAboveShutter",
   {
    "kind": "hidden_area",
    "hides": [
     [
      496,
      -64,
      32,
      64
     ]
    ]
   }
  ]
 ],
 "norfair/three_musketeers": [
  [
   "MirroredClaw",
   "ShownToDisplay2x0",
   {
    "kind": "screen_shown_to_display",
    "at": [
     512,
     0
    ]
   }
  ],
  [
   "MirroredClaw",
   "ShownToDisplay2x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     512,
     256
    ]
   }
  ]
 ],
 "norfair/wasteland": [
  [
   null,
   "ShownToDisplay0x0",
   {
    "kind": "screen_shown_to_display"
   }
  ],
  [
   null,
   "ShownToDisplay0x1",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     256
    ]
   }
  ],
  [
   null,
   "ShownToDisplay0x2",
   {
    "kind": "screen_shown_to_display",
    "at": [
     0,
     512
    ]
   }
  ],
  [
   null,
   "HiddenPowerBombRoom",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      0,
      256,
      256
     ]
    ],
    "reveals": [
     [
      16,
      48,
      224,
      144
     ]
    ],
    "remembered_as": "wasteland_hidden_power_bomb_room"
   }
  ],
  [
   "CeilingOrnament3",
   "ShownToDisplay1x0",
   {
    "kind": "screen_shown_to_display",
    "at": [
     256,
     0
    ]
   }
  ]
 ],
 "norfair/worst_room_in_the_game": [
  [
   null,
   "HiddenTop",
   {
    "kind": "hidden_area",
    "hides": [
     [
      0,
      0,
      256,
      272
     ]
    ],
    "reveals": [
     [
      32,
      64,
      192,
      192
     ]
    ],
    "revealed_when": {
     "any": [
      {
       "entered_at": "ToMickeyMouse"
      },
      {
       "block_broken": "65,273"
      },
      {
       "block_broken": "97,273"
      },
      {
       "block_broken": "129,273"
      },
      {
       "block_broken": "161,273"
      },
      {
       "block_broken": "81,305"
      },
      {
       "block_broken": "113,305"
      },
      {
       "block_broken": "145,305"
      }
     ]
    },
    "cover_from": [
     0,
     0,
     256,
     64
    ],
    "remembered_as": "worst_room_in_the_game_hidden_top"
   }
  ]
 ],
 "wrecked_ship/phantoon": [
  [
   "LowHaze",
   "WideDisplay",
   {
    "kind": "wide_display",
    "hides_below_view_rest": true
   }
  ]
 ],
 "wrecked_ship/wrecked_ship_main_shaft": [
  [
   "HousingWires",
   "HiddenLeftTunnel",
   {
    "kind": "hidden_area",
    "hides": [
     [
      768,
      1280,
      256,
      256
     ]
    ],
    "reveals": [
     [
      992,
      1392,
      16,
      16
     ],
     [
      0,
      1280,
      1008,
      256
     ]
    ],
    "cover": "tiles/{graphics}/1023.png",
    "remembered_as": "wrecked_ship_main_shaft_hidden_left_tunnel"
   }
  ]
 ]
}
"""");
}
