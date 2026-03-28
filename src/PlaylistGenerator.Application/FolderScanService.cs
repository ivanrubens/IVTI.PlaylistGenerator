using Microsoft.Extensions.Logging;
using PlaylistGenerator.Application.Interfaces;
using PlaylistGenerator.Domain;
using PlaylistGenerator.Domain.Entities;

namespace PlaylistGenerator.Application;

/// <summary>
/// Walks the filesystem tree rooted at a given path, syncing every discovered
/// directory with the database (insert, update, or mark as missing).
/// Returns the full list of <see cref="MusicFolder"/> records that are active
/// after the scan — including pre-existing ones that were not touched.
/// </summary>
public class FolderScanService
{
    private readonly IMusicFolderRepository _folderRepo;
    private readonly FileSyncService _fileSync;
    private readonly IFileSystem _fileSystem;
    private readonly string[] _extensions;
    private readonly ILogger<FolderScanService> _logger;

    public FolderScanService(
        IMusicFolderRepository folderRepo,
        FileSyncService fileSync,
        IFileSystem fileSystem,
        string[] extensions,
        ILogger<FolderScanService> logger)
    {
        _folderRepo = folderRepo;
        _fileSync   = fileSync;
        _fileSystem = fileSystem;
        _extensions = extensions;
        _logger     = logger;
    }

    /// <summary>
    /// Scans <paramref name="rootPath"/> recursively.
    /// Returns every <see cref="MusicFolder"/> that contains at least one music file.
    /// </summary>
    public async Task<IReadOnlyList<MusicFolder>> ScanAsync(
        string rootPath,
        CancellationToken ct = default)
    {
        // Load the full DB snapshot once — avoids N+1 round trips during the walk.
        var knownFolders = await _folderRepo.GetAllByPathAsync(ct);
        var visitedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var activeFolders = new List<MusicFolder>();

        await WalkAsync(rootPath, parentFolder: null, knownFolders, visitedPaths, activeFolders, ct);

        // Folders in the DB that were never visited have been deleted / moved.
        int missing = await _folderRepo.MarkMissingAsync(visitedPaths, ct);
        if (missing > 0)
            _logger.LogInformation("{Count} folder(s) marked as Missing.", missing);

        await _folderRepo.SaveChangesAsync(ct);

        return activeFolders.AsReadOnly();
    }

    // -------------------------------------------------------------------------

    private async Task WalkAsync(
        string currentPath,
        MusicFolder? parentFolder,
        Dictionary<string, MusicFolder> knownFolders,
        HashSet<string> visitedPaths,
        List<MusicFolder> activeFolders,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var musicFiles = _fileSystem
            .GetFiles(currentPath)
            .Where(f => _extensions.Contains(
                Path.GetExtension(f),
                StringComparer.OrdinalIgnoreCase))
            .ToList();

        // --- Sync this folder in the DB ---
        var folder = await SyncFolderAsync(currentPath, parentFolder, knownFolders, ct);

        visitedPaths.Add(currentPath);

        if (musicFiles.Count > 0)
        {
            // Sync its files and collect the result in activeFolders.
            await _fileSync.SyncAsync(folder, musicFiles, ct);
            activeFolders.Add(folder);
        }

        // --- Recurse ---
        foreach (var subDir in _fileSystem.GetDirectories(currentPath))
            await WalkAsync(subDir, folder, knownFolders, visitedPaths, activeFolders, ct);
    }

    private async Task<MusicFolder> SyncFolderAsync(
        string path,
        MusicFolder? parent,
        Dictionary<string, MusicFolder> knownFolders,
        CancellationToken ct)
    {
        var fsModified = _fileSystem.GetLastWriteTimeUtc(path);

        if (knownFolders.TryGetValue(path, out var existing))
        {
            // Already known — update mutable fields only if something changed.
            bool dirty = existing.ScanStatus != ScanStatus.Scanned
                      || existing.LastModifiedAt != fsModified
                      || existing.ParentFolderId != parent?.Id;

            if (dirty)
            {
                existing.LastModifiedAt = fsModified;
                existing.ParentFolderId = parent?.Id;
                existing.ScanStatus    = ScanStatus.Scanned;
                existing.ScannedAt     = DateTime.UtcNow;
                await _folderRepo.UpdateAsync(existing, ct);
            }

            return existing;
        }

        // New folder — insert it.
        var newFolder = new MusicFolder
        {
            FullPath       = path,
            Name           = Path.GetFileName(path),
            ParentFolderId = parent?.Id,
            LastModifiedAt = fsModified,
            ScanStatus     = ScanStatus.Scanned,
            ScannedAt      = DateTime.UtcNow,
        };

        await _folderRepo.AddAsync(newFolder, ct);

        // Keep the in-memory snapshot consistent so child folders can reference
        // the parent's Id without waiting for a DB round trip.
        knownFolders[path] = newFolder;

        _logger.LogDebug("New folder discovered: {Path}", path);
        return newFolder;
    }
}
