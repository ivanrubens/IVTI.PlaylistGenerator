namespace PlaylistGenerator.Domain.Entities;

/// <summary>
/// Represents a generated .m3u playlist, always associated with exactly one <see cref="MusicFolder"/>.
/// One folder → one playlist (the 1-to-0..1 relationship in the diagram).
/// </summary>
public class Playlist
{
    public int Id { get; set; }

    public int MusicFolderId { get; set; }

    /// <summary>Computed playlist filename without the output folder, e.g. "Rock - Nirvana.m3u"</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Full path where the .m3u was written.</summary>
    public string OutputPath { get; set; } = string.Empty;

    public DateTime GeneratedAt { get; set; }
    public DateTime LastUpdatedAt { get; set; }

    // Navigation properties
    public MusicFolder MusicFolder { get; set; } = null!;
    public ICollection<PlaylistEntry> Entries { get; set; } = new List<PlaylistEntry>();
}
