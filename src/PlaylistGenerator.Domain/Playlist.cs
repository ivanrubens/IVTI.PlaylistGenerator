namespace PlaylistGenerator.Domain;

public class Playlist
{
    public string Name { get; }
    public IReadOnlyList<string> Tracks { get; }

    public Playlist(string name, IEnumerable<string> tracks)
    {
        Name = name;
        Tracks = tracks.ToList().AsReadOnly();
    }
}