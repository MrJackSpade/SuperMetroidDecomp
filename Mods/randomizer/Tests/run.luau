-- Runs a file of the Randomizer's checks: every function the file returns, in the order of their names, each given the
-- worker a job of the mod's is given; or those alone whose names begin with `named`. What it gives is every failure, each named for its check, with its line.
local Run = {}

function Run.run(worker, file: string, named: string?): { string }
	local checks = require(file)
	local names = {}
	for name, check in checks do
		if type(check) == "function" and (named == nil or string.sub(name, 1, #named) == named) then
			table.insert(names, name)
		end
	end
	table.sort(names)
	if #names == 0 then
		error(file .. " has no check named " .. tostring(named))
	end
	local failures = {}
	for _, name in names do
		local ok, problem = pcall(checks[name], worker)
		if not ok then
			table.insert(failures, name .. ": " .. tostring(problem))
		end
	end
	return failures
end

return Run
