namespace Engine.Content;

/// <summary>An asset or a value in it is missing, misspelt or of the wrong kind. The message names the file and what is wrong.</summary>
public sealed class ContentException(string file, string problem, Exception? cause = null) : Exception($"{file}: {problem}", cause)
{
}
