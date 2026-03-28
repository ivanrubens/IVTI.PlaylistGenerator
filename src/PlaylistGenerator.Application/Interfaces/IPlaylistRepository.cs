using PlaylistGenerator.Domain.Entities;

namespace PlaylistGenerator.Application.Interfaces;

/// <summary>
/// Persistence contract for <see cref="Playlist"/> and its <see cref="PlaylistEntry"/> children.
/// </summary>
public interface IPlaylistRepository
{
    Task<Playlist?> GetByFolderAsync(int folderId, CancellationToken ct = default);

    Task AddAsync(Playlist playlist, CancellationToken ct = default);

    Task UpdateAsync(Playlist playlist, CancellationToken ct = default);

    /// <summary>
    /// Replaces all entries of <paramref name="playlistId"/> with <paramref name="newEntries"/>.
    /// Handles delete-then-insert atomically.
    /// </summary>
    Task ReplaceEntriesAsync(int playlistId, IEnumerable<PlaylistEntry> newEntries, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}
