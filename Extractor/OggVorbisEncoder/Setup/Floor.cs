using System.Linq;

namespace OggVorbisEncoder.Setup;

/// <summary>
///     The setup of a floor of type one, the outline of a block's masking curve: straight lines between posts, each post at
///     a line of its own, written partition by partition by the books of the partition's class.
/// </summary>
public class Floor
{
    /// <summary>A floor's setup.</summary>
    /// <param name="partitionClass">The class of each partition of the posts.</param>
    /// <param name="classDimensions">How many posts a partition of each class has.</param>
    /// <param name="classSubs">How many bits choose among each class's books for a post.</param>
    /// <param name="classBook">The book each class writes those choices by; -1 for a class with nothing to choose.</param>
    /// <param name="classSubBook">The books each class chooses among; -1 for a post that is not written and is 0.</param>
    /// <param name="mult">How coarsely the heights are written, from 1, the finest, to 4.</param>
    /// <param name="postList">The line each post is at, the first and the last line's before the others.</param>
    /// <param name="maxOver">How far the mask may stand over the fitted line.</param>
    /// <param name="maxUnder">How far it may stand under it.</param>
    /// <param name="maxError">How great the mean of the squared differences may be.</param>
    /// <param name="twoFitWeight">How much more the lines that are heard count in the fit.</param>
    /// <param name="twoFitAtten">How far under the mask a line may be and count as heard.</param>
    /// <param name="n">How many lines there are to fit.</param>
    public Floor(
        int[] partitionClass,
        int[] classDimensions,
        int[] classSubs,
        int[] classBook,
        int[][] classSubBook,
        int mult,
        int[] postList,
        float maxOver,
        float maxUnder,
        float maxError,
        float twoFitWeight,
        float twoFitAtten,
        int n)
    {
        PartitionClass = partitionClass;
        ClassDimensions = classDimensions;
        ClassSubs = classSubs;
        ClassBook = classBook;
        ClassSubBook = classSubBook;
        Mult = mult;
        PostList = postList;
        MaxOver = maxOver;
        MaxUnder = maxUnder;
        MaxError = maxError;
        TwoFitWeight = twoFitWeight;
        TwoFitAtten = twoFitAtten;
        N = n;
    }

    /// <summary>
    ///     0 to 15
    /// </summary>
    public int[] PartitionClass { get; } // VIF_PARTS length

    /// <summary>
    ///     1 to 8
    /// </summary>
    public int[] ClassDimensions { get; }

    /// <summary>
    ///     0,1,2,3 (bits: 1&lt;&lt;n poss)
    /// </summary>
    public int[] ClassSubs { get; }

    /// <summary>
    ///     subs ^ dim entries
    /// </summary>
    public int[] ClassBook { get; }

    /// <summary>
    ///     [VIF_CLASS][subs] [VIF_CLASS][8]
    /// </summary>
    public int[][] ClassSubBook { get; }

    /// <summary>
    ///     1 2 3 or 4
    /// </summary>
    public int Mult { get; }

    /// <summary>
    ///     first two implicit
    /// </summary>
    public int[] PostList { get; }

    /* encode side analysis parameters */
    /// <summary>How far the mask may stand over a fitted line before it is split at a post, in the heights' steps of 1024.</summary>
    public float MaxOver { get; }

    /// <summary>How far the mask may stand under a fitted line before it is split at a post, in the heights' steps of 1024.</summary>
    public float MaxUnder { get; }

    /// <summary>How great the mean of the squared differences may be before a fitted line is split at a post.</summary>
    public float MaxError { get; }

    /// <summary>How much more the lines that are heard count in the fit than those that are masked.</summary>
    public float TwoFitWeight { get; }

    /// <summary>How far under the mask a line of the sound may be, in decibels, and still count as heard.</summary>
    public float TwoFitAtten { get; }

    /// <summary>How many lines lie below the setup's low pass. It is set for each stream, and nothing of the encoder reads it.</summary>
    public int N { get; set; }

    /// <summary>A copy with arrays of its own, for a stream to number the books of in its own way.</summary>
    public Floor Clone() =>
        new Floor(
            PartitionClass.ToArray(),
            ClassDimensions.ToArray(),
            ClassSubs.ToArray(),
            ClassBook.ToArray(),
            ClassSubBook.Select(s => s.ToArray()).ToArray(),
            Mult,
            PostList.ToArray(),
            MaxOver,
            MaxUnder,
            MaxError,
            TwoFitWeight,
            TwoFitAtten,
            N);
}
