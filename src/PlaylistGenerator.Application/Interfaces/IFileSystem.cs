namespace PlaylistGenerator.Application.Interfaces;

/// <summary>
/// Abstracts filesystem I/O so the Application layer stays testable.
/// </summary>
public interface IFileSystem
{
    bool DirectoryExists(string path);
    void CreateDirectory(string path);
    IEnumerable<string> GetFiles(string path);
    IEnumerable<string> GetDirectories(string path);
    void WriteAllLines(string path, IEnumerable<string> lines);

    /// <summary>Last write time of a directory in UTC.</summary>
    DateTime GetLastWriteTimeUtc(string path);

    /// <summary>Lightweight file metadata used for change detection.</summary>
    FileSystemFileInfo GetFileInfo(string path);
}

/// <summary>
/// Lightweight DTO carrying the metadata <see cref="IFileSystem.GetFileInfo"/> returns.
/// Avoids a hard dependency on <see cref="System.IO.FileInfo"/>.
/// </summary>
public record FileSystemFileInfo(long Length, DateTime LastWriteTimeUtc);
