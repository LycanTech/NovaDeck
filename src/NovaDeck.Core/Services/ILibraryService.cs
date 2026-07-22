using NovaDeck.Core.Models;

namespace NovaDeck.Core.Services;

public interface ILibraryService
{
    Task<IReadOnlyList<LibraryItem>> GetAllAsync();
    Task<LibraryItem?> GetByIdAsync(Guid id);
    Task<LibraryItem> AddAsync(LibraryItem item);
    Task<bool> UpdateAsync(LibraryItem item);
    Task<bool> DeleteAsync(Guid id);
    Task<LibraryStats> GetStatsAsync();
}
