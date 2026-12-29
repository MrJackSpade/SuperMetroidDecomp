using Engine.Json;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Not the cartridge's: what Rebirth gives a room of its own design, which neither the cartridge nor the asset extractor holds, as
/// the room's file writes it. The last pass over each room gives it (room_files.finish).
///
/// THINGS: by a room's file under the rooms' folder, the things it places, each with the name of the thing it comes after, its name
/// and the thing. Crocomire's arena: the camera zones it tells to close and open and the relay that makes what has happened of the
/// room's terrain (#5431). Shaktool's room in a randomizer's game: the screens open from the start, Samus coming in at the far end.
/// Main Street's ball tunnel, both ends, and the ways out of Mother Brain's room and the first escape room, opened in a
/// randomizer's game (tickets #5058 to #5067); and the barriers a randomizer's objectives raise before Mother Brain.
///
/// SETTINGS: by a room, the settings of things it places, by the thing's name, each with the setting it comes after: what Crocomire tells of its arena, and its skeleton;
/// Shaktool's path from its far end; the Bowling Alley's statue's use, recorded; the Warehouse Entrance statue's bricks, which are no
/// rock where open.
///
/// VERSIONS: by a room, the settings of its versions, by the version's name: the map hidden in Ridley's rooms.
///
/// ORDER: by a room, things it places elsewhere than the generator would, each run of them with the thing it comes after: Mother
/// Brain's tank by her glass, her way out by what opens it and the barriers in their order by what raises them; Climb's and
/// Bomb Torizo's escape things and liquid, the Ice Beam Gate's shutter housings and the Attic's insulators and chains, where they
/// were placed.
///
/// ROOMS: by a room, settings of its own, each with the setting it comes after: Kraid's room records his growing (#5321).
/// </summary>
internal sealed partial class RoomFileWriter
{
    /// <summary>The table, as its file holds it: THINGS, SETTINGS, VERSIONS, ORDER and ROOMS, each by a room's file under the rooms' folder.</summary>
    private static readonly JsonObject RebirthDesign = (JsonObject)JsonValue.Parse(""""
{
 "things": {
  "norfair/crocomire": [
   [
    "Screen1x0",
    "Screen2x0",
    {
     "kind": "camera_zone",
     "at": [
      512,
      0
     ]
    }
   ],
   [
    "Screen2x0",
    "Screen3x0",
    {
     "kind": "camera_zone",
     "at": [
      768,
      0
     ]
    }
   ],
   [
    "Screen3x0",
    "Screen4x0",
    {
     "kind": "camera_zone",
     "at": [
      1024,
      0
     ]
    }
   ],
   [
    "Screen4x0",
    "Screen5x0",
    {
     "kind": "camera_zone",
     "at": [
      1280,
      0
     ]
    }
   ],
   [
    "Screen5x0",
    "Arena",
    {
     "kind": "relay",
     "rules": [
      {
       "hears": "bridge_crumbles_1",
       "applies_patch": "bridge_crumbles_1"
      },
      {
       "hears": "bridge_crumbles_2",
       "applies_patch": "bridge_crumbles_2"
      },
      {
       "hears": "bridge_fell",
       "applies_patch": "bridge_collapsed"
      },
      {
       "hears": "bridge_fell",
       "applies_patch": "bridge_wall"
      },
      {
       "hears": "reached_the_wall",
       "applies_patch": "skeleton_wall"
      },
      {
       "hears": "broke_through",
       "applies_patch": "spike_wall_breaking"
      },
      {
       "hears": "broke_through",
       "applies_patch": "break_through_bridge"
      },
      {
       "hears": "skeleton_fell",
       "reverts_patch": "skeleton_wall"
      },
      {
       "hears": "way_on_opened",
       "applies_patch": "spike_wall_open"
      },
      {
       "hears": "carried_off",
       "reverts_patch": "bridge_wall"
      }
     ]
    }
   ]
  ],
  "maridia/shaktool": [
   [
    "ShaktoolPath",
    "ShaktoolScreen1",
    {
     "kind": "camera_zone",
     "at": [
      256,
      0
     ],
     "told_at_setup": "open_fully",
     "present_when": {
      "all": [
       {
        "none": [
         {
          "fact_recorded": "shaktool_cleared_path"
         }
        ]
       },
       {
        "fact_recorded": "all_items_spawn"
       }
      ]
     }
    }
   ],
   [
    "ShaktoolScreen1",
    "ShaktoolScreen2",
    {
     "kind": "camera_zone",
     "at": [
      512,
      0
     ],
     "told_at_setup": "open_fully",
     "present_when": {
      "all": [
       {
        "none": [
         {
          "fact_recorded": "shaktool_cleared_path"
         }
        ]
       },
       {
        "fact_recorded": "all_items_spawn"
       }
      ]
     }
    }
   ],
   [
    "ShaktoolScreen2",
    "ShaktoolScreen3",
    {
     "kind": "camera_zone",
     "at": [
      768,
      0
     ],
     "told_at_setup": "open_fully",
     "present_when": {
      "all": [
       {
        "none": [
         {
          "fact_recorded": "shaktool_cleared_path"
         }
        ]
       },
       {
        "fact_recorded": "all_items_spawn"
       }
      ]
     }
    }
   ]
  ],
  "maridia/main_street": [
   [
    "DoorToGlassTunnel",
    "WidenedWayOut",
    {
     "kind": "widened_doorway",
     "exit": "ToMtEverestLower",
     "cleared": [
      45,
      38,
      3,
      3
     ],
     "starts_when": {
      "fact_recorded": "all_items_spawn"
     }
    }
   ]
  ],
  "maridia/mt_everest": [
   [
    "DoorToFishTankRight",
    "WidenedWayOut",
    {
     "kind": "widened_doorway",
     "exit": "ToMainStreetLower",
     "cleared": [
      16,
      38,
      3,
      3
     ],
     "starts_when": {
      "fact_recorded": "all_items_spawn"
     }
    }
   ]
  ],
  "tourian/mother_brain": [
   [
    "DoorToRinkaShaft",
    "OpenedWayOut",
    {
     "kind": "opened_doorway",
     "patch": "escape_door",
     "starts_when": {
      "all": [
       {
        "entered_at": "ToTourianEscape1"
       },
       {
        "fact_recorded": "all_items_spawn"
       }
      ]
     }
    }
   ],
   [
    "DoorToTourianEscape1",
    "Barriers",
    {
     "kind": "objective_barriers",
     "frame": "barrier_frame",
     "columns": [
      "barrier_1",
      "barrier_2",
      "barrier_3",
      "barrier_4"
     ],
     "starts_when": {
      "fact_recorded": "all_items_spawn"
     }
    }
   ]
  ],
  "tourian/tourian_escape1": [
   [
    "DoorToTourianEscape2",
    "OpenedWayBack",
    {
     "kind": "opened_doorway",
     "patch": "escape_gate_gone",
     "starts_when": {
      "fact_recorded": "all_items_spawn"
     }
    }
   ]
  ]
 },
 "settings": {
  "norfair/crocomire": {
   "Crocomire": [
    [
     "bridge_crumbles",
     "told_of_arena",
     [
      "Arena"
     ]
    ],
    [
     "behind_wall_screens",
     "arena_screens",
     [
      "Screen0x0",
      "Screen1x0",
      "Screen2x0",
      "Screen3x0"
     ]
    ],
    [
     "bridge_left_screens",
     "bridge_screens",
     [
      "Screen5x0"
     ]
    ],
    [
     "arena_screens",
     "hidden_wall_screens",
     [
      "Screen3x0"
     ]
    ],
    [
     "hidden_wall_screens",
     "bridge_left_screens",
     [
      "Screen4x0"
     ]
    ],
    [
     "at",
     "bridge_crumbles",
     2
    ],
    [
     "told_of_arena",
     "behind_wall_screens",
     [
      "Screen0x0",
      "Screen1x0"
     ]
    ]
   ],
   "CrocomireSkeleton": [
    [
     "corpse",
     "arena_screens",
     [
      "Screen0x0",
      "Screen1x0",
      "Screen2x0",
      "Screen3x0"
     ]
    ]
   ]
  },
  "maridia/shaktool": {
   "ShaktoolPath": [
    [
     "cleared_past",
     "far_entry",
     "ToSpringball"
    ],
    [
     "far_entry",
     "cleared_back_to",
     256
    ]
   ]
  },
  "wrecked_ship/bowling_alley": {
   "ChozoStatue": [
    [
     "wakes_when",
     "records_use",
     "bowling_statue_used"
    ]
   ]
  },
  "brinstar/warehouse_entrance": {
   "Terrain": [
    [
     "lit_through",
     "not_rock_when_open",
     [
      "tiles/red_brinstar_kraid/436.png"
     ]
    ]
   ]
  }
 },
 "versions": {
  "ceres/ceres_ridley": {
   "ceres_ridley_defeated": {
    "hides_map": true
   },
   "otherwise": {
    "hides_map": true
   }
  },
  "norfair/ridley": {
   "otherwise": {
    "hides_map": true
   }
  }
 },
 "order": {
  "tourian/mother_brain": [
   [
    "MotherBrainGlass",
    [
     "TankIntact",
     "TankPaneCracked",
     "TankPaneCrackedThrough",
     "TankPaneTransition",
     "TankPaneShifted",
     "TankPaneShiftedCrumbling",
     "TankPaneShiftedEmptying",
     "TankRimBuckling",
     "TankRimBursting",
     "TankRimLeft",
     "TankRimRight",
     "TankRimFoot"
    ]
   ],
   [
    "OpenedWayOut",
    [
     "EscapeDoor"
    ]
   ],
   [
    "Barriers",
    [
     "Barrier1",
     "Barrier2",
     "Barrier3",
     "Barrier4"
    ]
   ]
  ],
  "wrecked_ship/attic": [
   [
    "HousingRing9",
    [
     "Insulator",
     "Insulator2",
     "Insulator3",
     "Insulator4",
     "Insulator5",
     "Insulator6",
     "Insulator7",
     "Insulator8",
     "Chain",
     "Chain2",
     "Chain3",
     "Chain4",
     "Chain5",
     "Chain6",
     "Chain7",
     "Chain8",
     "Chain9",
     "Chain10",
     "Chain11",
     "Chain12",
     "Chain13",
     "Chain14",
     "Chain15",
     "Chain16"
    ]
   ]
  ],
  "crateria/climb": [
   [
    "RedFlash2",
    [
     "PastEscapeWall"
    ]
   ]
  ],
  "crateria/bomb_torizo": [
   [
    "Backdrop",
    [
     "Liquid"
    ]
   ]
  ],
  "norfair/ice_beam_gate": [
   [
    "Terrain",
    [
     "ShutterHousing",
     "ShutterHousing2"
    ]
   ]
  ]
 },
 "rooms": {
  "brinstar/kraid": [
   [
    "versions",
    "rules",
    {
     "kraid_grown": {
      "on": "kraid_grows",
      "records": [
       "kraid_grown"
      ]
     }
    }
   ]
  ]
 }
}
"""");
}
