using PlaylistGenerator.Domain.Entities;

namespace PlaylistGenerator.Application.Interfaces;

/// <summary>
/// Persistence contract for <see cref="MusicFolder"/>.
/// Implemented by the Infrastructure layer (EF Core + SQLite).
/// </summary>
public interface IMusicFolderRepository
{
    /// <summary>Returns all known folders indexed by their absolute path for O(1) lookup.</summary>
    Task<Dictionary<string, MusicFolder>> GetAllByPathAsync(CancellationToken ct = default);

    Task<MusicFolder?> GetByPathAsync(string fullPath, CancellationToken ct = default);

    Task AddAsync(MusicFolder folder, CancellationToken ct = default);

    Task UpdateAsync(MusicFolder folder, CancellationToken ct = default);

    /// <summary>
    /// Marks every folder that is NOT in <paramref name="activePaths"/> as <see cref="ScanStatus.Missing"/>.
    /// Returns the count of folders affected.
    /// </summary>
    Task<int> MarkMissingAsync(IEnumerable<string> activePaths, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}
