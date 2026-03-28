using Microsoft.Extensions.Logging;
using PlaylistGenerator.Application.Interfaces;
using PlaylistGenerator.Domain;
using PlaylistGenerator.Domain.Entities;

namespace PlaylistGenerator.Application;

/// <summary>
/// Diffs the music files found on disk inside a single folder against the
/// database records and syncs them (Added / Modified / Removed / Active).
/// </summary>
public class FileSyncService
{
    private readonly IMusicFileRepository _fileRepo;
    private readonly IFileSystem _fileSystem;
    private readonly ILogger<FileSyncService> _logger;

    public FileSyncService(
        IMusicFileRepository fileRepo,
        IFileSystem fileSystem,
        ILogger<FileSyncService> logger)
    {
        _fileRepo   = fileRepo;
        _fileSystem = fileSystem;
        _logger     = logger;
    }

    /// <summary>
    /// Syncs <paramref name="diskFiles"/> (absolute paths) with the DB records
    /// for <paramref name="folder"/>. Updates <paramref name="folder"/>'s
    /// <see cref="MusicFolder.MusicFiles"/> collection with the active files
    /// so callers can build playlist entries without extra queries.
    /// </summary>
    public async Task SyncAsync(
        MusicFolder folder,
        IReadOnlyList<string> diskFiles,
        CancellationToken ct = default)
    {
        var knownFiles = await _fileRepo.GetByFolderAsync(folder.Id, ct);
        var diskPaths  = new HashSet<string>(diskFiles, StringComparer.OrdinalIgnoreCase);

        foreach (var diskPath in diskFiles)
        {
            ct.ThrowIfCancellationRequested();

            var fsInfo = _fileSystem.GetFileInfo(diskPath);

            if (knownFiles.TryGetValue(diskPath, out var existing))
            {
                bool changed = existing.FileSizeBytes  != fsInfo.Length
                            || existing.LastModifiedAt != fsInfo.LastWriteTimeUtc;

                if (changed)
                {
                    existing.FileSizeBytes  = fsInfo.Length;
                    existing.LastModifiedAt = fsInfo.LastWriteTimeUtc;
                    existing.FileStatus     = FileStatus.Modified;
                    await _fileRepo.UpdateAsync(existing, ct);
                    _logger.LogDebug("Modified: {File}", diskPath);
                }
                else if (existing.FileStatus != FileStatus.Active)
                {
                    // Was previously Removed/Added but is now stable.
                    existing.FileStatus = FileStatus.Active;
                    await _fileRepo.UpdateAsync(existing, ct);
                }
            }
            else
            {
                // Brand-new file.
                var newFile = new MusicFile
                {
                    MusicFolderId  = folder.Id,
                    FileName       = Path.GetFileName(diskPath),
                    FullPath       = diskPath,
                    Extension      = Path.GetExtension(diskPath).ToLowerInvariant(),
                    FileSizeBytes  = fsInfo.Length,
                    LastModifiedAt = fsInfo.LastWriteTimeUtc,
                    FileStatus     = FileStatus.Added,
                };

                await _fileRepo.AddAsync(newFile, ct);
                knownFiles[diskPath] = newFile;
                _logger.LogDebug("Added: {File}", diskPath);
            }
        }

        // Files in the DB that are no longer on disk.
        int removed = await _fileRepo.MarkRemovedAsync(folder.Id, diskPaths, ct);
        if (removed > 0)
            _logger.LogInformation("{Count} file(s) marked as Removed in {Folder}.", removed, folder.Name);

        await _fileRepo.SaveChangesAsync(ct);

        // Populate the navigation collection with the current active files
        // so PlaylistWriterService can use them without an extra query.
        folder.MusicFiles = knownFiles.Values
            .Where(f => diskPaths.Contains(f.FullPath))
            .OrderBy(f => f.FileName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
