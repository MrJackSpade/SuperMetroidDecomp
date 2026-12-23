using System.Collections.Generic;
using System.Text;

namespace OggVorbisEncoder;

/// <summary>The comments of a stream, written in the second of its header packets.</summary>
public class Comments
{
    /// <summary>The comments so far, each its tag, an equals sign and its contents.</summary>
    private readonly List<string> _userComments = new List<string>();

    /// <summary>The comments, each its tag, an equals sign and its contents, in the order they are written.</summary>
    public List<string> UserComments => _userComments;

    /// <summary>Adds a comment; one tag may be given more than once.</summary>
    /// <param name="tag">What the comment is, such as a loop's start; no equals sign may be in it.</param>
    /// <param name="contents">What it says.</param>
    public void AddTag(string tag, string contents)
    {
        var stringBuilder = new StringBuilder();
        stringBuilder.Append(tag);
        stringBuilder.Append('=');
        stringBuilder.Append(contents);
        _userComments.Add(stringBuilder.ToString());
    }
}
