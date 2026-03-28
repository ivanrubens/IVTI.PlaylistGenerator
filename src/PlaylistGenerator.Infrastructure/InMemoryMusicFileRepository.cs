using PlaylistGenerator.Application.Interfaces;
using PlaylistGenerator.Domain.Entities;

namespace PlaylistGenerator.Infrastructure;
public class InMemoryMusicFileRepository : IMusicFileRepository
{
   public InMemoryMusicFileRepository()
   {
      
   }

   public Task AddAsync(MusicFile file, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task<Dictionary<string, MusicFile>> GetByFolderAsync(int folderId, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task<int> MarkRemovedAsync(int folderId, IEnumerable<string> activePaths, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task SaveChangesAsync(CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task UpdateAsync(MusicFile file, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }
}
