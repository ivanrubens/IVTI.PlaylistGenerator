namespace PlaylistGenerator.Domain.Entities;

/// <summary>
/// Represents a directory on disk that has been scanned for music files.
/// Supports recursive hierarchy via self-referencing parent/children.
/// </summary>
public class MusicFolder
{
    public int Id { get; set; }

    /// <summary>Absolute path on disk, e.g. D:\Music\Rock\Nirvana</summary>
    public string FullPath { get; set; } = string.Empty;

    /// <summary>Directory name only, e.g. "Nirvana"</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Null for the root folder scanned.</summary>
    public int? ParentFolderId { get; set; }

    /// <summary>When this folder was last fully scanned.</summary>
    public DateTime? ScannedAt { get; set; }

    /// <summary>Last modified timestamp read from the filesystem.</summary>
    public DateTime LastModifiedAt { get; set; }

    public ScanStatus ScanStatus { get; set; } = ScanStatus.Pending;

    // Navigation properties
    public MusicFolder? Parent { get; set; }
    public ICollection<MusicFolder> Children { get; set; } = new List<MusicFolder>();
    public ICollection<MusicFile> MusicFiles { get; set; } = new List<MusicFile>();
    public Playlist? Playlist { get; set; }
}
