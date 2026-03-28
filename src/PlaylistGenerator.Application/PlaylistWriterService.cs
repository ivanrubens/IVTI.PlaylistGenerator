using Microsoft.Extensions.Logging;
using PlaylistGenerator.Application.Interfaces;
using PlaylistGenerator.Domain;
using PlaylistGenerator.Domain.Entities;

namespace PlaylistGenerator.Application;

/// <summary>
/// Computes the playlist name for a folder, writes the .m3u file to disk,
/// and upserts the <see cref="Playlist"/> + <see cref="PlaylistEntry"/> records.
/// </summary>
public class PlaylistWriterService
{
    private readonly IPlaylistRepository _playlistRepo;
    private readonly IFileSystem _fileSystem;
    private readonly ILogger<PlaylistWriterService> _logger;

    public PlaylistWriterService(
        IPlaylistRepository playlistRepo,
        IFileSystem fileSystem,
        ILogger<PlaylistWriterService> logger)
    {
        _playlistRepo = playlistRepo;
        _fileSystem   = fileSystem;
        _logger       = logger;
    }

    /// <summary>
    /// Writes (or overwrites) the .m3u for <paramref name="folder"/> and
    /// upserts the DB record. The playlist name is derived from the folder's
    /// ancestry so names are unique across the whole tree.
    /// </summary>
    public async Task WriteAsync(
        MusicFolder folder,
        string rootFolderName,
        string outputFolder,
        CancellationToken ct = default)
    {
        var playlistName = BuildPlaylistName(folder, rootFolderName);
        var outputPath   = Path.Combine(outputFolder, playlistName);

        var entries = BuildEntries(folder, outputFolder);

        // --- Write .m3u to disk ---
        var lines = new List<string>(capacity: entries.Count + 1) { "#EXTM3U" };
        lines.AddRange(entries.Select(e => e.RelativePath));

        _fileSystem.WriteAllLines(outputPath, lines);
        _logger.LogInformation("Written: {Path} ({Count} tracks)", outputPath, entries.Count);

        // --- Upsert Playlist entity ---
        var now      = DateTime.UtcNow;
        var existing = await _playlistRepo.GetByFolderAsync(folder.Id, ct);

        if (existing is null)
        {
            var playlist = new Playlist
            {
                MusicFolderId = folder.Id,
                Name          = playlistName,
                OutputPath    = outputPath,
                GeneratedAt   = now,
                LastUpdatedAt = now,
            };

            await _playlistRepo.AddAsync(playlist, ct);
            await _playlistRepo.SaveChangesAsync(ct);

            // Entries need the playlist Id — available after SaveChanges.
            entries.ForEach(e => e.PlaylistId = playlist.Id);
            await _playlistRepo.ReplaceEntriesAsync(playlist.Id, entries, ct);
        }
        else
        {
            existing.Name          = playlistName;
            existing.OutputPath    = outputPath;
            existing.LastUpdatedAt = now;

            await _playlistRepo.UpdateAsync(existing, ct);
            await _playlistRepo.SaveChangesAsync(ct);

            entries.ForEach(e => e.PlaylistId = existing.Id);
            await _playlistRepo.ReplaceEntriesAsync(existing.Id, entries, ct);
        }
    }

    // -------------------------------------------------------------------------

    /// <summary>
    /// Reconstructs the playlist name by walking up the folder's Parent chain.
    /// Mirrors the prefix-building logic from the original <c>ProcessDirectory</c>.
    /// </summary>
    private static string BuildPlaylistName(MusicFolder folder, string rootFolderName)
    {
        // Collect ancestors up to (but not including) the root.
        var segments = new List<string>();
        var current  = folder;

        while (current is not null && current.Name != rootFolderName)
        {
            segments.Add(current.Name);
            current = current.Parent;
        }

        segments.Reverse(); // root-to-leaf order

        return segments.Count == 1
            ? $"{segments[0]}.m3u"
            : $"{string.Join(" - ", segments)}.m3u";
    }

    /// <summary>
    /// Builds <see cref="PlaylistEntry"/> records from the folder's active music files.
    /// </summary>
    private static List<PlaylistEntry> BuildEntries(MusicFolder folder, string outputFolder)
    {
        return folder.MusicFiles
            .OrderBy(f => f.FileName, StringComparer.OrdinalIgnoreCase)
            .Select((file, index) =>
            {
                var relative = Path.GetRelativePath(outputFolder, file.FullPath)
                                   .Replace(Path.DirectorySeparatorChar, '\\');
                return new PlaylistEntry
                {
                    MusicFileId  = file.Id,
                    RelativePath = relative,
                    OrderIndex   = index,
                };
            })
            .ToList();
    }
}
