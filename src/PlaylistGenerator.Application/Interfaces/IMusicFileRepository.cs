using PlaylistGenerator.Domain.Entities;

namespace PlaylistGenerator.Application.Interfaces;

/// <summary>
/// Persistence contract for <see cref="MusicFile"/>.
/// </summary>
public interface IMusicFileRepository
{
    /// <summary>
    /// Returns all files that belong to <paramref name="folderId"/>,
    /// indexed by their absolute path for O(1) diff lookups.
    /// </summary>
    Task<Dictionary<string, MusicFile>> GetByFolderAsync(int folderId, CancellationToken ct = default);

    Task AddAsync(MusicFile file, CancellationToken ct = default);

    Task UpdateAsync(MusicFile file, CancellationToken ct = default);

    /// <summary>
    /// Marks files in <paramref name="folderId"/> that are NOT in <paramref name="activePaths"/>
    /// as <see cref="FileStatus.Removed"/>. Returns the count of files affected.
    /// </summary>
    Task<int> MarkRemovedAsync(int folderId, IEnumerable<string> activePaths, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}
