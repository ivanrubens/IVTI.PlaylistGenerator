using PlaylistGenerator.Domain;

namespace PlaylistGenerator.Infrastructure;

public class PhysicalFileSystem : IFileSystem
{
    public IEnumerable<string> GetDirectories(string path)
        => Directory.GetDirectories(path);

    public IEnumerable<string> GetFiles(string path)
        => Directory.GetFiles(path);

    public bool DirectoryExists(string path)
        => Directory.Exists(path);

    public void CreateDirectory(string path)
        => Directory.CreateDirectory(path);

    public void WriteAllLines(string path, IEnumerable<string> lines)
        => File.WriteAllLines(path, lines);
}