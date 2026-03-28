using Microsoft.Extensions.Logging;
using PlaylistGenerator.Application.Interfaces;

namespace PlaylistGenerator.Application;

/// <summary>
/// Top-level orchestrator for a full scan-and-generate run.
///
/// Responsibilities (each delegated to a focused service):
///   1. <see cref="FolderScanService"/> — walk the tree, sync folders with the DB.
///   2. <see cref="FileSyncService"/>   — diff files inside each folder (called by FolderScanService).
///   3. <see cref="PlaylistWriterService"/> — write .m3u files and upsert playlist records.
///
/// The service itself owns only:
///   • Output directory creation.
///   • Root folder name resolution (needed for playlist naming).
///   • Iterating active folders and calling the writer.
/// </summary>
public class PlaylistService
{
    private readonly IFileSystem _fileSystem;
    private readonly FolderScanService _folderScanner;
    private readonly PlaylistWriterService _playlistWriter;
    private readonly ILogger<PlaylistService> _logger;

    public PlaylistService(
        IFileSystem fileSystem,
        FolderScanService folderScanner,
        PlaylistWriterService playlistWriter,
        ILogger<PlaylistService> logger)
    {
        _fileSystem     = fileSystem;
        _folderScanner  = folderScanner;
        _playlistWriter = playlistWriter;
        _logger         = logger;
    }

    /// <summary>
    /// Runs a full scan of <paramref name="rootMusicFolder"/> and writes/updates
    /// all playlists to <paramref name="outputFolder"/>.
    /// </summary>
    /// <param name="rootMusicFolder">Root directory to scan recursively.</param>
    /// <param name="outputFolder">Directory where .m3u files are written.</param>
    /// <param name="ct">Cancellation token — safe to cancel between folders.</param>
    public async Task GenerateAsync(
        string rootMusicFolder,
        string outputFolder,
        CancellationToken ct = default)
    {
        if (!_fileSystem.DirectoryExists(outputFolder))
            _fileSystem.CreateDirectory(outputFolder);

        var rootFolderName = Path.GetFileName(rootMusicFolder);

        _logger.LogInformation(
            "Starting scan. Root: {Root} → Output: {Output}",
            rootMusicFolder, outputFolder);

        // Phase 1 — Scan filesystem, sync DB.
        // Returns only folders that contain at least one music file.
        var activeFolders = await _folderScanner.ScanAsync(rootMusicFolder, ct);

        _logger.LogInformation(
            "Scan complete. {Count} folder(s) with music files found.", activeFolders.Count);

        // Phase 2 — Write playlists.
        foreach (var folder in activeFolders)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                await _playlistWriter.WriteAsync(folder, rootFolderName, outputFolder, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Log and continue — one bad folder should not abort the entire run.
                _logger.LogError(ex,
                    "Failed to write playlist for folder {Folder}. Skipping.", folder.FullPath);
            }
        }

        _logger.LogInformation("Done. {Count} playlist(s) written.", activeFolders.Count);
    }
}
