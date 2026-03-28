using PlaylistGenerator.Domain;

namespace PlaylistGenerator.Application;

public class PlaylistService
{
   private readonly IFileSystem _fileSystem;
   private readonly string[] _extensions;
   
   string rootFolderName = "";

   public PlaylistService(IFileSystem fileSystem, string[] extensions)
   {
      _fileSystem = fileSystem;
      _extensions = extensions;
   }

   public void Generate(string rootMusicFolder, string outputFolder)
   {
      if (!_fileSystem.DirectoryExists(outputFolder))
         _fileSystem.CreateDirectory(outputFolder);

      ProcessDirectory(rootMusicFolder, null, outputFolder);
   }

   private void ProcessDirectory(string currentDir, string? parentPrefix, string outputFolder)
   {
      var logInfo = "ProcessDirectory()";

      // Ignora diretórios que comecem com algum numeral
      if (string.IsNullOrEmpty(currentDir) || char.IsDigit(currentDir[0])) 
      {
         Console.WriteLine("[{0}] O caminho {1} foi descartado por iniciar com número.", logInfo, currentDir);
         return;
      };

      var musicFiles = _fileSystem
          .GetFiles(currentDir)
          .Where(f => _extensions.Contains(Path.GetExtension(f),
                      StringComparer.OrdinalIgnoreCase))
          .ToList();

      if (musicFiles.Any())
      {
         var folderName = Path.GetFileName(currentDir);

         if(rootFolderName == "")
            rootFolderName = folderName;

         string playlistName;
         
         if (parentPrefix == null || parentPrefix == rootFolderName)
         {
            playlistName = $"{folderName}.m3u";
         }
         else
         {
            playlistName = $"{parentPrefix} - {folderName}.m3u";
            playlistName = playlistName.Substring(rootFolderName.Length + 3); // Remove root folder prefix and " - "
         }

         var lines = new List<string> { "#EXTM3U" };

         foreach (var file in musicFiles)
         {
            var relative = Path.GetRelativePath(outputFolder, file);

            lines.Add(relative.Replace(Path.DirectorySeparatorChar, '\\')); // Use '\' for playlist paths
         }

         var outputPath = Path.Combine(outputFolder, playlistName);
         _fileSystem.WriteAllLines(outputPath, lines);
      }


      foreach (var subDir in _fileSystem.GetDirectories(currentDir))
      {
         var folderName = Path.GetFileName(currentDir);

         var newPrefix = parentPrefix == null
             ? folderName
             : $"{parentPrefix} - {folderName}";
         
         ProcessDirectory(subDir, newPrefix, outputFolder);
      }
   }
}