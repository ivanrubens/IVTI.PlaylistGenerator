using PlaylistGenerator.Application.Interfaces;
using PlaylistGenerator.Domain.Entities;

namespace PlaylistGenerator.Infrastructure;
public class InMemoryPlaylistRepository : IPlaylistRepository
{
   public InMemoryPlaylistRepository()
   {
      
   }

   public Task AddAsync(Playlist playlist, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task<Playlist?> GetByFolderAsync(int folderId, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task ReplaceEntriesAsync(int playlistId, IEnumerable<PlaylistEntry> newEntries, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task SaveChangesAsync(CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }

   public Task UpdateAsync(Playlist playlist, CancellationToken ct = default)
   {
      throw new NotImplementedException();
   }
}
