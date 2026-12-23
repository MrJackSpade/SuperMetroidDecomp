--!strict
-- How the frames of the blasts' pictures are held, baked by the mod's tool (Tools/bake-blasts.cs) from the pull request's
-- FireballSprites: for each kind, how many pixels square its frames are, how far it rises by its last, how many updates each
-- frame is held, and how many of each frame's pixels burn, for each of its three shapes. Written by the tool: not by hand.
return {
	fireball = { size = 56, rise = 8, holds = { 1, 2, 2, 2, 3, 3, 3, 3, 3, 3, 3 },
		fire = { { 48, 105, 463, 538, 514, 395, 51, 34, 11, 6, 6 }, { 50, 119, 450, 512, 510, 376, 51, 14, 10, 14, 0 }, { 49, 118, 451, 520, 493, 378, 56, 35, 14, 0, 0 } } },
	big = { size = 76, rise = 12, holds = { 1, 2, 2, 3, 3, 3, 3, 3, 3, 3, 3, 4 },
		fire = { { 137, 261, 893, 1097, 1196, 1105, 742, 108, 44, 43, 0, 10 }, { 144, 267, 897, 1055, 1087, 984, 683, 83, 52, 18, 15, 41 }, { 129, 233, 888, 1085, 1197, 1034, 626, 99, 37, 32, 0, 0 } } },
	small = { size = 36, rise = 5, holds = { 1, 2, 2, 2, 3, 3, 3, 3, 3 },
		fire = { { 12, 32, 160, 148, 71, 8, 0, 7, 0 }, { 16, 37, 150, 139, 74, 11, 8, 6, 0 }, { 12, 39, 171, 154, 88, 0, 0, 0, 0 } } },
	smoke = { size = 40, rise = 16, holds = { 2, 2, 2, 2, 2, 2, 3, 3, 3, 3, 3, 3 },
		fire = { { 116, 79, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, { 119, 80, 10, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, { 131, 90, 14, 0, 0, 0, 0, 0, 0, 0, 0, 0 } } },
}
