using PlaylistGenerator.Application.Interfaces;
using PlaylistGenerator.Domain.Entities;

namespace PlaylistGenerator.Infrastructure;
public class InMemoryMusicFolderRepository : IMusicFolderRepository
{
   public InMemoryMusicFolderRepository()
   {
      
   }

   public Task AddAsync(MusicFolder folder, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task<Dictionary<string, MusicFolder>> GetAllByPathAsync(CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task<MusicFolder?> GetByPathAsync(string fullPath, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task<int> MarkMissingAsync(IEnumerable<string> activePaths, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task SaveChangesAsync(CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task UpdateAsync(MusicFolder folder, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }
}
