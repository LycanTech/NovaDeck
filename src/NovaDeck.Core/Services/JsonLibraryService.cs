using System.Text.Json;
using System.Text.Json.Serialization;
using NovaDeck.Core.Models;

namespace NovaDeck.Core.Services;

public class JsonLibraryService : ILibraryService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonLibraryService(string filePath)
    {
        _filePath = filePath;

        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public async Task<IReadOnlyList<LibraryItem>> GetAllAsync()
    {
        var items = await ReadAllAsync();
        return items.OrderByDescending(i => i.AddedOn).ToList();
    }

    public async Task<LibraryItem?> GetByIdAsync(Guid id)
    {
        var items = await ReadAllAsync();
        return items.FirstOrDefault(i => i.Id == id);
    }

    public async Task<LibraryItem> AddAsync(LibraryItem item)
    {
        Validate(item);

        await _lock.WaitAsync();
        try
        {
            var items = await ReadAllInternalAsync();

            if (items.Any(i => string.Equals(i.Name, item.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException($"An item named '{item.Name}' already exists.", nameof(item));
            }

            item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
            item.AddedOn = DateTime.UtcNow;

            items.Add(item);
            await WriteAllInternalAsync(items);
            return item;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> UpdateAsync(LibraryItem item)
    {
        Validate(item);

        await _lock.WaitAsync();
        try
        {
            var items = await ReadAllInternalAsync();
            var index = items.FindIndex(i => i.Id == item.Id);
            if (index == -1)
            {
                return false;
            }

            item.AddedOn = items[index].AddedOn;
            items[index] = item;
            await WriteAllInternalAsync(items);
            return true;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await _lock.WaitAsync();
        try
        {
            var items = await ReadAllInternalAsync();
            var removed = items.RemoveAll(i => i.Id == id) > 0;
            if (removed)
            {
                await WriteAllInternalAsync(items);
            }

            return removed;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<LibraryStats> GetStatsAsync()
    {
        var items = await ReadAllAsync();

        return new LibraryStats
        {
            TotalItems = items.Count,
            TotalValue = items.Sum(i => i.Price),
            AverageRating = items.Count == 0 ? 0 : Math.Round(items.Average(i => i.Rating), 1),
            CountByPlatform = items
                .GroupBy(i => i.Platform)
                .ToDictionary(g => g.Key, g => g.Count()),
            CountByType = items
                .GroupBy(i => i.Type)
                .ToDictionary(g => g.Key, g => g.Count())
        };
    }

    private static void Validate(LibraryItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
        {
            throw new ArgumentException("Name is required.", nameof(item));
        }

        if (item.Price < 0)
        {
            throw new ArgumentException("Price cannot be negative.", nameof(item));
        }

        if (item.Rating is < 0 or > 10)
        {
            throw new ArgumentException("Rating must be between 0 and 10.", nameof(item));
        }

        var currentYear = DateTime.UtcNow.Year;
        if (item.ReleaseYear < 1970 || item.ReleaseYear > currentYear + 1)
        {
            throw new ArgumentException($"Release year must be between 1970 and {currentYear + 1}.", nameof(item));
        }
    }

    private async Task<List<LibraryItem>> ReadAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            return await ReadAllInternalAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<List<LibraryItem>> ReadAllInternalAsync()
    {
        await using var stream = File.OpenRead(_filePath);
        var items = await JsonSerializer.DeserializeAsync<List<LibraryItem>>(stream, SerializerOptions);
        return items ?? new List<LibraryItem>();
    }

    private async Task WriteAllInternalAsync(List<LibraryItem> items)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, items, SerializerOptions);
    }
}
