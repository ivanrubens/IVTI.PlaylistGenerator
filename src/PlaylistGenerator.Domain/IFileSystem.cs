using System;

namespace PlaylistGenerator.Domain;

public interface IFileSystem
{
    IEnumerable<string> GetDirectories(string path);
    IEnumerable<string> GetFiles(string path);
    bool DirectoryExists(string path);
    void CreateDirectory(string path);
    void WriteAllLines(string path, IEnumerable<string> lines);
}