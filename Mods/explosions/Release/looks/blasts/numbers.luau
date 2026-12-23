--!strict
-- What the look's code works out its numbers with, as the pull request's code does: its own chance, its rounding and halving,
-- and its flicker; and the colour a picture shows most vividly.
local Numbers = {}

type Colour = { red: number, green: number, blue: number }

-- A number from low to just under high, by the look's own chance.
function Numbers.between(look, low: number, high: number): number
	return low + look:random() * (high - low)
end

-- A whole number from low to high, both included, by the look's own chance.
function Numbers.whole(look, low: number, high: number): number
	return low + look:random_below(high - low + 1)
end

-- A number rounded to the nearest whole number, a half to the even one, as the pull request's code rounds.
function Numbers.round_even(value: number): number
	local below = math.floor(value)
	local over = value - below
	if over > 0.5 or (over == 0.5 and below % 2 == 1) then
		return below + 1
	end
	return below
end

-- A whole number halved, rounded toward nought, as the pull request's code halves its sizes.
function Numbers.half(value: number): number
	return if value >= 0 then math.floor(value / 2) else -math.floor(-value / 2)
end

-- A number cut to the whole number toward nought, as the pull request's code casts one.
function Numbers.toward_nought(value: number): number
	return if value >= 0 then math.floor(value) else -math.floor(-value)
end

-- Two whole numbers below 2^32 multiplied, and the low 32 bits of what they make.
function Numbers.times32(a: number, b: number): number
	local low, high = a % 65536, math.floor(a / 65536)
	return (low * b + (high * b % 65536) * 65536) % 4294967296
end

-- A chance from 0 to 1, the same each time for the same three whole numbers: the pull request's own hash, in 32 bits.
function Numbers.chance(x: number, y: number, salt: number): number
	local h = (Numbers.times32(x % 4294967296, 374761393) + Numbers.times32(y % 4294967296, 668265263)
		+ Numbers.times32(salt % 4294967296, 1442695041)) % 4294967296
	h = Numbers.times32(bit32.bxor(h, bit32.rshift(h, 13)), 1274126177)
	return bit32.bxor(h, bit32.rshift(h, 16)) / 4294967296
end

-- A flicker for so many updates into a blast, from 0 to 1, the same each time it is asked: the pull request's own.
function Numbers.flicker(age: number): number
	return Numbers.times32((age * 7919 + 13) % 4294967296, 2654435761) / 4294967295
end

-- The colour of a picture's most coloured pixel, the first of those as coloured, of its pixels as a look is handed them.
function Numbers.most_coloured(pixels): Colour
	local coloured: Colour = { red = 1, green = 1, blue = 1 }
	local most = -1
	for _, pixel in pixels do
		local c = pixel.colour
		local vividness = math.max(c.red, c.green, c.blue) - math.min(c.red, c.green, c.blue)
		if vividness > most then
			most, coloured = vividness, c
		end
	end
	return coloured
end

return Numbers
