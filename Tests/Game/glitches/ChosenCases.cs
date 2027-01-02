namespace Game.Tests.Glitches;

/// <summary>
/// Which cases of a capture a check plays. The captures are sweeps of every value of several parameters by every other,
/// thousands of cases that mostly differ by an update or a pixel; played whole, one check took longer than the game does to
/// finish. A check plays those that stand for the rest: first as few as have between them each value of each parameter,
/// then others spread evenly over the capture, for as much play as a check may take. The choice is worked out from the
/// capture alone, so it is the same on every run and every machine.
/// </summary>
internal static class ChosenCases
{
    /// <summary>How many updates of play a check's cases come to at the most, which keeps a check to a few seconds.</summary>
    private const int Updates = 2000;

    /// <summary>What beginning a play costs, in updates of play.</summary>
    private const int Beginning = 80;

    /// <summary>The places of the cases played, in the capture's order; one at least.</summary>
    /// <param name="keys">Each case's value of each parameter.</param>
    /// <param name="updates">How many updates each case is.</param>
    /// <param name="oneOf">How many captures the check plays, which share what it may play.</param>
    /// <param name="beginning">What beginning each case costs, in updates of play; less where the cases share a play.</param>
    public static IReadOnlyList<int> Of(IReadOnlyList<string[]> keys, IReadOnlyList<int> updates, int oneOf = 1, int beginning = Beginning)
    {
        int left = Updates / oneOf;
        var chosen = new SortedSet<int>();
        bool Take(int at)
        {
            int cost = updates[at] + beginning;
            if (chosen.Count > 0 && cost > left)
                return false;
            chosen.Add(at);
            left -= cost;
            return true;
        }

        var unseen = keys.SelectMany(key => key.Select((value, parameter) => (parameter, value))).ToHashSet();
        int New(int at) => keys[at].Where((value, parameter) => unseen.Contains((parameter, value))).Count();
        while (unseen.Count > 0)
        {
            int most = Enumerable.Range(0, keys.Count).MaxBy(New);
            if (!Take(most))
                break;
            unseen.ExceptWith(keys[most].Select((value, parameter) => (parameter, value)));
        }

        // Steps of the golden section of the capture's length come to every case, each as far as it may be from those before.
        int step = Math.Max(1, (int)(keys.Count * 0.618));
        while (Gcd(step, keys.Count) != 1)
            step++;
        for (int taken = 0, at = 0; taken < keys.Count; taken++, at = (at + step) % keys.Count)
        {
            if (!chosen.Contains(at) && !Take(at))
                break;
        }

        return [.. chosen];
    }

    /// <summary>Those played of a capture's cases, each the rows that share its key, an update to a row.</summary>
    /// <param name="cases">The capture's rows by case.</param>
    /// <param name="before">How many updates the check plays before a case's first row.</param>
    /// <param name="of">How many cases the capture must hold; null where the check says so itself.</param>
    /// <param name="oneOf">How many lists of cases the check plays, which share what it may play.</param>
    public static IReadOnlyList<IGrouping<TKey, TRow>> Chosen<TKey, TRow>(this IEnumerable<IGrouping<TKey, TRow>> cases, int before = 0, int? of = null, int oneOf = 1)
    {
        List<IGrouping<TKey, TRow>> all = [.. cases];
        if (of is { } held)
            Engine.Tests.Expect.Equal(held, all.Count, "the capture's cases");
        return [.. Of([.. all.Select(each => $"{each.Key}".Trim('(', ')').Split(','))], [.. all.Select(each => each.Count() + before)], oneOf).Select(at => all[at])];
    }

    /// <summary>Those played of a capture that gives each case a row. What tells its cases apart is every column of few values.</summary>
    /// <param name="cases">The capture's rows.</param>
    /// <param name="updates">How many updates the check plays for a case.</param>
    /// <param name="oneOf">How many lists of cases the check plays, which share what it may play.</param>
    /// <param name="beginning">What beginning each case costs, in updates of play; less where the cases share a play.</param>
    /// <param name="of">How many cases the capture must hold; null where the check says so itself.</param>
    public static IReadOnlyList<string[]> Chosen(this IEnumerable<string[]> cases, int updates = 40, int oneOf = 1, int beginning = Beginning, int? of = null)
    {
        string[][] all = [.. cases];
        if (of is { } held)
            Engine.Tests.Expect.Equal(held, all.Length, "the capture's cases");
        int[] few = [.. Enumerable.Range(0, all.Min(row => row.Length)).Where(column => all.Select(row => row[column]).Distinct().Count() is > 1 and <= FewValues)];
        return [.. Of([.. all.Select(row => few.Select(column => row[column]).ToArray())], [.. all.Select(_ => updates)], oneOf, beginning).Select(at => all[at])];
    }

    /// <summary>The most values a column has that is taken for a parameter of the cases, and not for what came of them.</summary>
    private const int FewValues = 16;

    /// <summary>The greatest number that divides both.</summary>
    private static int Gcd(int one, int other) => other == 0 ? one : Gcd(other, one % other);
}
