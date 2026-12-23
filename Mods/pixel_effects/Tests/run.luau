-- Runs a file of the mod's checks: every function the file returns, in the order of their names. What it gives is every
-- failure, each named for its check, with its line; a file that returns no checks is one.
local Run = {}

function Run.run(file: string): { string }
	local checks = require(file)
	local names = {}
	for name in checks do
		table.insert(names, name)
	end
	table.sort(names)
	local failures = {}
	if #names == 0 then
		table.insert(failures, file .. " returns no checks")
	end
	for _, name in names do
		local ok, problem = pcall(checks[name])
		if not ok then
			table.insert(failures, name .. ": " .. tostring(problem))
		end
	end
	return failures
end

return Run
