using System;
using System.Collections.Generic;
using System.Linq;
using OggVorbisEncoder.Setup;

namespace OggVorbisEncoder.Lookups;

/// <summary>
///     Fits a floor of type one to a channel's mask and writes it: straight lines between posts, whose heights are steps of
///     about 0.14 decibels from 0 to 1023.
/// </summary>
public class FloorLookup
{
    /// <summary>The most posts a floor may have between its two ends.</summary>
    private const int Posit = 63;
    /// <summary>The floor's setup.</summary>
    private readonly Floor _floor;
    /// <summary>Which post of the setup's list is at each place from the lowest line up.</summary>
    private readonly int[] _forwardIndex = new int[Posit + 2];
    /// <summary>For each post after the ends, the nearest above it of those before it in the list.</summary>
    private readonly int[] _highNeighbor = new int[Posit];

    /// <summary>For each post after the ends, the nearest below it of those before it in the list.</summary>
    private readonly int[] _lowNeighbor = new int[Posit];
    /// <summary>The line the last post is at, which is how many lines the block has.</summary>
    private readonly int _n;
    /// <summary>How many posts there are, the two ends among them.</summary>
    private readonly int _posts;
    /// <summary>How many heights can be written: 256, 128, 86 or 64 as the setup has them more or less coarse.</summary>
    private readonly int _quantQ;
    /// <summary>The place from the lowest line up of each post of the setup's list.</summary>
    private readonly int[] _reverseIndex = new int[Posit + 2];
    /// <summary>The line of the post at each place from the lowest up.</summary>
    private readonly int[] _sortedIndex = new int[Posit + 2];

    /// <summary>Works out the order of a floor's posts and each one's neighbours.</summary>
    /// <param name="floor">The floor's setup.</param>
    public FloorLookup(Floor floor)
    {
        _floor = floor;
        _n = floor.PostList[1];

        // we drop each position value in-between already decoded values,
        // and use linear interpolation to predict each new value past the
        // edges.  The positions are read in the order of the position
        // list... we precompute the bounding positions in the lookup.  Of
        // course, the neighbors can change (if a position is declined), but
        // this is an initial mapping 
        var n = 0;
        foreach (var partition in floor.PartitionClass)
            n += floor.ClassDimensions[partition];

        n += 2;
        _posts = n;

        // also store a sorted position index 
        var sorted = floor
            .PostList
            .Select((v, i) => new { Value = v, Index = i })
            .OrderBy(o => o.Value)
            .ToArray();

        // points from sort order back to range number 
        for (var i = 0; i < n; i++)
            _forwardIndex[i] = sorted[i].Index;

        // points from range order to sorted position 
        for (var i = 0; i < n; i++)
            _reverseIndex[_forwardIndex[i]] = i;

        // we actually need the post values too 
        for (var i = 0; i < n; i++)
            _sortedIndex[i] = floor.PostList[_forwardIndex[i]];

        // quantize values to multiplier spec 
        switch (floor.Mult)
        {
            case 1: // 1024 . 256 
                _quantQ = 256;
                break;
            case 2: // 1024 . 128 
                _quantQ = 128;
                break;
            case 3: // 1024 . 86 
                _quantQ = 86;
                break;
            case 4: // 1024 . 64 
                _quantQ = 64;
                break;
        }

        // discover our neighbors for decode where we don't use fit flags
        // (that would push the neighbors outward) 
        for (var i = 0; i < n - 2; i++)
        {
            var lo = 0;
            var hi = 1;
            var lx = 0;
            var hx = _n;
            var currentX = floor.PostList[i + 2];
            for (var j = 0; j < i + 2; j++)
            {
                var x = floor.PostList[j];
                if ((x > lx) && (x < currentX))
                {
                    lo = j;
                    lx = x;
                }
                if ((x < hx) && (x > currentX))
                {
                    hi = j;
                    hx = x;
                }
            }
            _lowNeighbor[i] = lo;
            _highNeighbor[i] = hi;
        }
    }

    /// <summary>
    ///     Fits the floor to a mask: one line from end to end, split at each post in the setup's order where it lies too far
    ///     from the mask.
    /// </summary>
    /// <param name="logmdct">The channel's lines, in decibels, by which those that are heard count for more.</param>
    /// <param name="logmask">Its mask, in decibels.</param>
    /// <returns>
    ///     The height of each post of the setup's list, with bit 15 set on one the line between its neighbours already goes
    ///     through; null where no line is heard.
    /// </returns>
    public int[] Fit(in Span<float> logmdct, float[] logmask)
    {
        var n = _n;

        var nonzero = 0;
        Span<FitAccumulation> fits = stackalloc FitAccumulation[Posit + 1];
        Span<int> fitValueA = stackalloc int[Posit + 2]; // index by range list position 
        Span<int> fitValueB = stackalloc int[Posit + 2]; // index by range list position 

        Span<int> loneighbor = stackalloc int[Posit + 2]; // sorted index of range list position (+2) 
        Span<int> hineighbor = stackalloc int[Posit + 2];
        Span<int> memo = stackalloc int[Posit + 2];

        for (var i = 0; i < _posts; i++)
            fitValueA[i] = -200; // mark all unused 

        for (var i = 0; i < _posts; i++)
            fitValueB[i] = -200; // mark all unused 

        for (var i = 0; i < _posts; i++)
            loneighbor[i] = 0; // 0 for the implicit 0 post 

        for (var i = 0; i < _posts; i++)
            hineighbor[i] = 1; // 1 for the implicit post at n 

        for (var i = 0; i < _posts; i++)
            memo[i] = -1; // no neighbor yet 

        // quantize the relevant floor points and collect them into line fit
        // structures (one per minimal division) at the same time 
        if (_posts == 0)
            nonzero = AccumulateFit(logmask, logmdct, 0, n, ref fits[0], n);
        else
            for (var i = 0; i < _posts - 1; i++)
                nonzero += AccumulateFit(logmask, logmdct, _sortedIndex[i], _sortedIndex[i + 1], ref fits[i], n);

        if (nonzero != 0)
        {
            // start by fitting the implicit base case.... 
            FitLine(fits, 0, _posts - 1, out int y0, out int y1);

            fitValueA[0] = y0;
            fitValueB[0] = y0;
            fitValueB[1] = y1;
            fitValueA[1] = y1;

            // Non degenerate case 
            // start progressive splitting.  This is a greedy, non-optimal
            // algorithm, but simple and close enough to the best
            // answer. 
            for (var i = 2; i < _posts; i++)
            {
                var sortPosition = _reverseIndex[i];
                var ln = loneighbor[sortPosition];
                var hn = hineighbor[sortPosition];

                // eliminate repeat searches of a particular range with a memo 
                if (memo[ln] != hn)
                {
                    // haven't performed this error search yet 
                    var lowSortPosition = _reverseIndex[ln];
                    var highSortPosition = _reverseIndex[hn];
                    memo[ln] = hn;

                    {
                        // A note: we want to bound/minimize *local*, not global, error 
                        var lx = _floor.PostList[ln];
                        var hx = _floor.PostList[hn];
                        var ly = PostY(fitValueA, fitValueB, ln);
                        var hy = PostY(fitValueA, fitValueB, hn);

                        if ((ly == -1) || (hy == -1))
                            throw new InvalidOperationException("An error occurred during minimization");

                        if (InspectError(lx, hx, ly, hy, logmask, logmdct))
                        {
                            // outside error bounds/begin search area.  Split it. 
                            var ret0 = FitLine(fits, lowSortPosition, sortPosition - lowSortPosition, out int ly0, out int ly1);
                            var ret1 = FitLine(fits, sortPosition, highSortPosition - sortPosition, out int hy0, out int hy1);

                            if (ret0 != 0)
                            {
                                ly0 = ly;
                                ly1 = hy0;
                            }
                            if (ret1 != 0)
                            {
                                hy0 = ly1;
                                hy1 = hy;
                            }

                            if ((ret0 != 0) && (ret1 != 0))
                            {
                                fitValueA[i] = -200;
                                fitValueB[i] = -200;
                            }
                            else
                            {
                                // store new edge values 
                                fitValueB[ln] = ly0;
                                if (ln == 0) fitValueA[ln] = ly0;
                                fitValueA[i] = ly1;
                                fitValueB[i] = hy0;
                                fitValueA[hn] = hy1;
                                if (hn == 1) fitValueB[hn] = hy1;

                                if ((ly1 >= 0) || (hy0 >= 0))
                                {
                                    // store new neighbor values 
                                    for (var j = sortPosition - 1; j >= 0; j--)
                                        if (hineighbor[j] == hn)
                                            hineighbor[j] = i;
                                        else
                                            break;

                                    for (var j = sortPosition + 1; j < _posts; j++)
                                        if (loneighbor[j] == ln)
                                            loneighbor[j] = i;
                                        else
                                            break;
                                }
                            }
                        }
                        else
                        {
                            fitValueA[i] = -200;
                            fitValueB[i] = -200;
                        }
                    }
                }
            }

            var output = new int[_posts];

            output[0] = PostY(fitValueA, fitValueB, 0);
            output[1] = PostY(fitValueA, fitValueB, 1);

            // fill in posts marked as not using a fit; we will zero
            // back out to 'unused' when encoding them so int as curve
            // interpolation doesn't force them into use 
            for (var i = 2; i < _posts; i++)
            {
                var ln = _lowNeighbor[i - 2];
                var hn = _highNeighbor[i - 2];
                var x0 = _floor.PostList[ln];
                var x1 = _floor.PostList[hn];
                y0 = output[ln];
                y1 = output[hn];

                var predicted = RenderPoint(x0, x1, y0, y1, _floor.PostList[i]);
                var vx = PostY(fitValueA, fitValueB, i);

                if ((vx >= 0) && (predicted != vx))
                    output[i] = vx;
                else
                    output[i] = predicted | 0x8000;
            }

            return output;
        }

        return null;
    }

    /// <summary>Whether a straight line lies too far from the mask, at one line that is heard or in the mean of all.</summary>
    /// <param name="x0">The line of the spectrum it begins at.</param>
    /// <param name="x1">The line it ends at, which is not looked at.</param>
    /// <param name="y0">Its height where it begins.</param>
    /// <param name="y1">Its height where it ends.</param>
    /// <param name="mask">The mask, in decibels.</param>
    /// <param name="mdct">The channel's lines, in decibels.</param>
    private bool InspectError(int x0, int x1, int y0, int y1, float[] mask, in Span<float> mdct)
    {
        var dy = y1 - y0;
        var adx = x1 - x0;
        var ady = Math.Abs(dy);
        var baseVal = dy / adx;
        var sy = dy < 0 ? baseVal - 1 : baseVal + 1;
        var x = x0;
        var y = y0;
        var err = 0;
        var val = DecibelQuant(mask[x]);
        var n = 0;

        ady -= Math.Abs(baseVal * adx);

        var mse = y - val;
        mse *= mse;
        n++;
        if (mdct[x] + _floor.TwoFitAtten >= mask[x])
        {
            if (y + _floor.MaxOver < val)
                return true;

            if (y - _floor.MaxUnder > val)
                return true;
        }

        while (++x < x1)
        {
            err += ady;
            if (err >= adx)
            {
                err -= adx;
                y += sy;
            }
            else
            {
                y += baseVal;
            }

            val = DecibelQuant(mask[x]);
            mse += (y - val) * (y - val);
            n++;

            if (mdct[x] + _floor.TwoFitAtten >= mask[x])
                if (val != 0)
                {
                    if (y + _floor.MaxOver < val)
                        return true;

                    if (y - _floor.MaxUnder > val)
                        return true;
                }
        }

        if (_floor.MaxOver * _floor.MaxOver / n > _floor.MaxError)
            return false;

        if (_floor.MaxUnder * _floor.MaxUnder / n > _floor.MaxError)
            return false;

        if (mse / n > _floor.MaxError)
            return true;

        return false;
    }

    /// <summary>The straight line nearest the mask over some runs side by side, by least squares.</summary>
    /// <param name="acc">The sums of every run between two posts.</param>
    /// <param name="offset">The first run.</param>
    /// <param name="fits">How many runs.</param>
    /// <param name="y0">Its height at the first run's beginning, from 0 to 1023.</param>
    /// <param name="y1">Its height at the last run's end, likewise.</param>
    /// <returns>0, or 1 where the runs hold too little to fit a line to, both heights then being 0.</returns>
    private int FitLine(in Span<FitAccumulation> acc, int offset, int fits, out int y0, out int y1)
    {
        y0 = -200;
        y1 = -200;

        double xb = 0, yb = 0, x2b = 0, xyb = 0, bn = 0;

        var x0 = acc[offset + 0].x0;
        var x1 = acc[offset + fits - 1].x1;

        for (var i = 0; i < fits; i++)
        {
            var weight = (acc[offset + i].bn + acc[offset + i].an) * _floor.TwoFitWeight / (acc[offset + i].an + 1) +
                         1.0;

            xb += acc[offset + i].xb + acc[offset + i].xa * weight;
            yb += acc[offset + i].yb + acc[offset + i].ya * weight;
            x2b += acc[offset + i].x2b + acc[offset + i].x2a * weight;
            xyb += acc[offset + i].xyb + acc[offset + i].xya * weight;
            bn += acc[offset + i].bn + acc[offset + i].an * weight;
        }

        if (y0 >= 0)
        {
            xb += x0;
            yb += y0;
            x2b += x0 * x0;
            xyb += y0 * x0;
            bn++;
        }

        if (y1 >= 0)
        {
            xb += x1;
            yb += y1;
            x2b += x1 * x1;
            xyb += y1 * x1;
            bn++;
        }

        {
            var denom = bn * x2b - xb * xb;

            if (denom > 0)
            {
                var a = (yb * x2b - xyb * xb) / denom;
                var b = (bn * xyb - xb * yb) / denom;
                y0 = (int)Math.Round(a + b * x0);
                y1 = (int)Math.Round(a + b * x1);

                // limit to our range! 
                if (y0 > 1023) y0 = 1023;
                if (y1 > 1023) y1 = 1023;
                if (y0 < 0) y0 = 0;
                if (y1 < 0) y1 = 0;

                return 0;
            }
            y0 = 0;
            y1 = 0;
            return 1;
        }
    }

    /// <summary>The height a straight line between two posts has at a line of the spectrum, in whole steps as a decoder finds it.</summary>
    /// <param name="x0">The lower post's line.</param>
    /// <param name="x1">The higher post's line.</param>
    /// <param name="y0">The lower post's height; bit 15 does not count.</param>
    /// <param name="y1">The higher post's height, likewise.</param>
    /// <param name="x">The line asked about, between the two.</param>
    private static int RenderPoint(int x0, int x1, int y0, int y1, int x)
    {
        y0 &= 0x7fff; // mask off flag
        y1 &= 0x7fff;

        var dy = y1 - y0;
        var adx = x1 - x0;
        var ady = Math.Abs(dy);
        var err = ady * (x - x0);
        var off = err / adx;

        if (dy < 0)
            return y0 - off;

        return y0 + off;
    }

    /// <summary>A post's height, midway between where the lines on its two sides end; that of one where the other has none.</summary>
    /// <param name="a">Where the line below each post ends, below nought for none.</param>
    /// <param name="b">Where the line above each post begins, likewise.</param>
    /// <param name="pos">The post, by its place in the setup's list.</param>
    private static int PostY(in Span<int> a, in Span<int> b, int pos)
    {
        if (a[pos] < 0)
            return b[pos];

        if (b[pos] < 0)
            return a[pos];

        return (a[pos] + b[pos]) >> 1;
    }

    /// <summary>Adds up, over the lines from one post to the next, what a straight line is fitted by.</summary>
    /// <param name="flr">The mask, in decibels; a line where it is of no height is left out.</param>
    /// <param name="mdct">The channel's lines, in decibels, which tell those that are heard.</param>
    /// <param name="x0">The first line.</param>
    /// <param name="x1">The last line, itself among them.</param>
    /// <param name="fits">Where the sums are written.</param>
    /// <param name="n">How many lines there are.</param>
    /// <returns>How many of the lines are heard.</returns>
    private int AccumulateFit(float[] flr, in Span<float> mdct, int x0, int x1, ref FitAccumulation fits, int n)
    {
        int xa = 0, ya = 0, x2a = 0, xya = 0, na = 0, xb = 0, yb = 0, x2b = 0, xyb = 0, nb = 0;

        fits.x0 = x0;
        fits.x1 = x1;

        if (x1 >= n)
            x1 = n - 1;

        for (var i = x0; i <= x1; i++)
        {
            var quantized = DecibelQuant(flr[i]);
            if (quantized != 0)
                if (mdct[i] + _floor.TwoFitAtten >= flr[i])
                {
                    xa += i;
                    ya += quantized;
                    x2a += i * i;
                    xya += i * quantized;
                    na++;
                }
                else
                {
                    xb += i;
                    yb += quantized;
                    x2b += i * i;
                    xyb += i * quantized;
                    nb++;
                }
        }

        fits.xa = xa;
        fits.ya = ya;
        fits.x2a = x2a;
        fits.xya = xya;
        fits.an = na;

        fits.xb = xb;
        fits.yb = yb;
        fits.x2b = x2b;
        fits.xyb = xyb;
        fits.bn = nb;

        return na;
    }

    /// <summary>A level as a floor's height: 1023 at nought, 0 at about -140.</summary>
    /// <param name="x">The level, in decibels; one past either end is taken for it.</param>
    private static int DecibelQuant(float x)
    {
        var i = (int)(x * 7.3142857f + 1023.5f);

        if (i > 1023)
            return 1023;

        if (i < 0)
            return 0;

        return i;
    }

    /// <summary>
    ///     Writes a fitted floor into a packet, each post as how far it lies from the line between its neighbours, and draws it
    ///     as a decoder will.
    /// </summary>
    /// <param name="buffer">The packet, written on from where it stands.</param>
    /// <param name="staticBooks">The stream's books as the setup gives them.</param>
    /// <param name="books">The same books made ready to encode with.</param>
    /// <param name="post">What <see cref="Fit"/> gave, made coarser in place; null for a silent channel, which takes one bit.</param>
    /// <param name="ilogmask">Where the floor's height at each line is written, from 0 to 255; all 0 for a silent channel.</param>
    /// <param name="pcmEnd">How many samples the block has, twice its lines.</param>
    /// <param name="n">How many lines the floor is drawn over.</param>
    /// <returns>Whether there was a floor to write.</returns>
    public bool Encode(
        EncodeBuffer buffer,
        IList<IStaticCodeBook> staticBooks,
        CodeBook[] books,
        int[] post,
        int[] ilogmask,
        int pcmEnd,
        int n)
    {
        Span<int> output = stackalloc int[Posit + 2];

        // quantize values to multiplier spec 
        if (post != null)
        {
            for (var i = 0; i < _posts; i++)
            {
                var val = post[i] & 0x7fff;
                switch (_floor.Mult)
                {
                    case 1: // 1024 . 256 
                        val >>= 2;
                        break;
                    case 2: // 1024 . 128 
                        val >>= 3;
                        break;
                    case 3: // 1024 . 86 
                        val /= 12;
                        break;
                    case 4: // 1024 . 64 
                        val >>= 4;
                        break;
                }
                post[i] = val | (post[i] & 0x8000);
            }

            output[0] = post[0];
            output[1] = post[1];

            // find prediction values for each post and subtract them 
            for (var i = 2; i < _posts; i++)
            {
                var ln = _lowNeighbor[i - 2];
                var hn = _highNeighbor[i - 2];
                var x0 = _floor.PostList[ln];
                var x1 = _floor.PostList[hn];
                var y0 = post[ln];
                var y1 = post[hn];

                var predicted = RenderPoint(x0, x1, y0, y1, _floor.PostList[i]);

                if (((post[i] & 0x8000) != 0) || (predicted == post[i]))
                {
                    post[i] = predicted | 0x8000; // in case there was roundoff jitter in interpolation 
                    output[i] = 0;
                }
                else
                {
                    var headroom = _quantQ - predicted < predicted
                        ? _quantQ - predicted
                        : predicted;

                    var val = post[i] - predicted;

                    // at this point the 'deviation' value is in the range +/- max
                    // range, but the real, unique range can always be mapped to
                    // only [0-maxrange).  So we want to wrap the deviation into
                    // this limited range, but do it in the way that least screws
                    // an essentially gaussian probability distribution. 

                    if (val < 0)
                        if (val < -headroom)
                            val = headroom - val - 1;
                        else
                            val = -1 - (val << 1);
                    else if (val >= headroom)
                        val += headroom;
                    else
                        val <<= 1;

                    output[i] = val;
                    post[ln] &= 0x7fff;
                    post[hn] &= 0x7fff;
                }
            }

            // we have everything we need. pack it output 
            // mark nontrivial floor 
            buffer.Write(1, 1);

            // beginning/end post 
            var encodedQ = Encoding.Log(_quantQ - 1);
            buffer.Write((uint)output[0], encodedQ);
            buffer.Write((uint)output[1], encodedQ);


            // partition by partition 
            for (int i = 0, j = 2; i < _floor.PartitionClass.Length; i++)
            {
                var c = _floor.PartitionClass[i];
                var cdim = _floor.ClassDimensions[c];
                var csubbits = _floor.ClassSubs[c];
                var csub = 1 << csubbits;
                var cval = 0;
                var cshift = 0;
                int k;
                int[] bookas = { 0, 0, 0, 0, 0, 0, 0, 0 };

                // generate the partition's first stage cascade value 
                if (csubbits != 0)
                {
                    var maxval = new int[8];
                    for (k = 0; k < csub; k++)
                    {
                        var bookNumber = _floor.ClassSubBook[c][k];
                        if (bookNumber < 0)
                            maxval[k] = 1;
                        else
                            maxval[k] = staticBooks[_floor.ClassSubBook[c][k]].LengthList.Length;
                    }
                    for (k = 0; k < cdim; k++)
                    {
                        for (var l = 0; l < csub; l++)
                        {
                            var val = output[j + k];
                            if (val < maxval[l])
                            {
                                bookas[k] = l;
                                break;
                            }
                        }
                        cval |= bookas[k] << cshift;
                        cshift += csubbits;
                    }

                    // write it 
                    buffer.WriteBook(books[_floor.ClassBook[c]], cval);
                }

                // write post values 
                for (k = 0; k < cdim; k++)
                {
                    var book = _floor.ClassSubBook[c][bookas[k]];
                    if (book >= 0)
                        if (output[j + k] < books[book].Entries)
                            buffer.WriteBook(books[book], output[j + k]);
                }

                j += cdim;
            }

            // generate quantized floor equivalent to what we'd unpack in decode 
            // render the lines 
            var hx = 0;
            var lx = 0;
            var ly = post[0] * _floor.Mult;

            for (var j = 1; j < _posts; j++)
            {
                var current = _forwardIndex[j];
                var hy = post[current] & 0x7fff;
                if (hy == post[current])
                {
                    hy *= _floor.Mult;
                    hx = _floor.PostList[current];

                    RenderLine0(n, lx, hx, ly, hy, ilogmask);

                    lx = hx;
                    ly = hy;
                }
            }
            for (var j = hx; j < pcmEnd / 2; j++) ilogmask[j] = ly; // be certain 
            return true;
        }

        buffer.Write(0, 1);
        Array.Clear(ilogmask, 0, pcmEnd / 2);
        return false;
    }

    /// <summary>Draws the straight line between two posts, in whole steps as a decoder draws it.</summary>
    /// <param name="n">How many lines there are; nothing is drawn past them.</param>
    /// <param name="x0">The lower post's line, the first drawn.</param>
    /// <param name="x1">The higher post's line, which is left for the next.</param>
    /// <param name="y0">The lower post's height.</param>
    /// <param name="y1">The higher post's height.</param>
    /// <param name="d">Where the height at each line is written.</param>
    private static void RenderLine0(int n, int x0, int x1, int y0, int y1, int[] d)
    {
        var dy = y1 - y0;
        var adx = x1 - x0;
        var ady = Math.Abs(dy);
        var b = dy / adx;
        var sy = dy < 0 ? b - 1 : b + 1;
        var x = x0;
        var y = y0;
        var err = 0;

        ady -= Math.Abs(b * adx);

        if (n > x1)
            n = x1;

        if (x < n)
            d[x] = y;

        while (++x < n)
        {
            err += ady;
            if (err >= adx)
            {
                err -= adx;
                y += sy;
            }
            else
            {
                y += b;
            }
            d[x] = y;
        }
    }

    /// <summary>The sums a straight line is fitted by, over the lines from one post to the next: those that are heard apart from those that are masked.</summary>
    private struct FitAccumulation
    {
        /// <summary>The first line.</summary>
        public int x0;
        /// <summary>The last line.</summary>
        public int x1;
        /// <summary>The sum of the places of the lines that are heard.</summary>
        public int xa;
        /// <summary>The sum of the mask's heights at them.</summary>
        public int ya;
        /// <summary>The sum of the squares of their places.</summary>
        public int x2a;
        /// <summary>The sum of each one's place times the mask's height there.</summary>
        public int xya;
        /// <summary>How many lines are heard.</summary>
        public int an;
        /// <summary>The sum of the places of the lines that are masked.</summary>
        public int xb;
        /// <summary>The sum of the mask's heights at those.</summary>
        public int yb;
        /// <summary>The sum of the squares of their places.</summary>
        public int x2b;
        /// <summary>The sum of each masked one's place times the mask's height there.</summary>
        public int xyb;
        /// <summary>How many lines are masked.</summary>
        public int bn;
    }
}
