namespace PlaylistGenerator.Domain.Entities;

/// <summary>
/// Represents a music file discovered inside a <see cref="MusicFolder"/>.
/// Tracks file identity and change status so the sync logic knows what to do.
/// </summary>
public class MusicFile
{
    public int Id { get; set; }

    public int MusicFolderId { get; set; }

    /// <summary>File name with extension, e.g. "01 - Come As You Are.mp3"</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Absolute path on disk.</summary>
    public string FullPath { get; set; } = string.Empty;

    /// <summary>Lowercase extension including dot, e.g. ".mp3"</summary>
    public string Extension { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    /// <summary>Last write time read from the filesystem.</summary>
    public DateTime LastModifiedAt { get; set; }

    public FileStatus FileStatus { get; set; } = FileStatus.Active;

    // Navigation properties
    public MusicFolder MusicFolder { get; set; } = null!;
    public ICollection<PlaylistEntry> PlaylistEntries { get; set; } = new List<PlaylistEntry>();
}
