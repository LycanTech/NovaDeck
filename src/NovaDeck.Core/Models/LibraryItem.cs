namespace NovaDeck.Core.Models;

public class LibraryItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public ItemType Type { get; set; }
    public Platform Platform { get; set; }
    public int ReleaseYear { get; set; }
    public decimal Price { get; set; }
    public double Rating { get; set; }
    public string? Notes { get; set; }
    public DateTime AddedOn { get; set; } = DateTime.UtcNow;
}
