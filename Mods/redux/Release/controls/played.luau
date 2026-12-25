--!strict
-- How many updates have been played: counted by a rule of the controls (controls/rules/count_played.luau), which is asked on those
-- alone, and read by the REDUX scheme, which is asked on every update, a paused game's too.
return { updates = 0 }
