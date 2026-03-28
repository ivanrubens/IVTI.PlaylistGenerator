namespace PlaylistGenerator.Domain.Entities;

/// <summary>
/// Join entity between <see cref="Playlist"/> and <see cref="MusicFile"/>.
/// Stores the relative path written to the .m3u and preserves insertion order.
/// </summary>
public class PlaylistEntry
{
    public int Id { get; set; }

    public int PlaylistId { get; set; }
    public int MusicFileId { get; set; }

    /// <summary>
    /// The path as written into the .m3u file — relative to the output folder,
    /// with backslashes, e.g. "..\Music\Rock\Nirvana\01 - Come As You Are.mp3"
    /// </summary>
    public string RelativePath { get; set; } = string.Empty;

    /// <summary>Zero-based position in the playlist.</summary>
    public int OrderIndex { get; set; }

    // Navigation properties
    public Playlist Playlist { get; set; } = null!;
    public MusicFile MusicFile { get; set; } = null!;
}
