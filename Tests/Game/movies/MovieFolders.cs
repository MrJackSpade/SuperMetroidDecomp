namespace Game.Tests.Movies;

/// <summary>
/// Where a movie is played from: <paramref name="Repository"/>, the folder its movie file is read from by the path the
/// repository gives it (<see cref="MovieFile"/>), and <paramref name="Scratch"/>, the folder its game's saves are kept
/// in while it plays. On a computer they are the checkout and the system's temporary folder; a device is given its own
/// (<see cref="AndroidMovie"/>).
/// </summary>
/// <param name="Repository">The root the movie files' paths begin from; nothing is written in it.</param>
/// <param name="Scratch">An existing folder, in which each play makes one of its own and deletes it at the end.</param>
public sealed partial record MovieFolders(string Repository, string Scratch);
