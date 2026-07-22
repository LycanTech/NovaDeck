namespace NovaDeck.Core.Models;

public class LibraryStats
{
    public int TotalItems { get; set; }
    public decimal TotalValue { get; set; }
    public double AverageRating { get; set; }
    public Dictionary<Platform, int> CountByPlatform { get; set; } = new();
    public Dictionary<ItemType, int> CountByType { get; set; } = new();
}
