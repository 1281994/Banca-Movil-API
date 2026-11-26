namespace Banca_Movil_API.Infrastructure.TapTap;

public sealed class TapTapCatalogSnapshot
{
    public DateTimeOffset SyncedAtUtc { get; set; }
    public IReadOnlyList<TapTapCategoryEntry> Categories { get; set; } = [];
    public IReadOnlyList<TapTapProductEntry> Products { get; set; } = [];
}

public sealed class TapTapCategoryEntry
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int Parent { get; set; }
    public int Count { get; set; }
}

public sealed class TapTapProductEntry
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Permalink { get; set; }
    public decimal PriceCordobas { get; set; }
    public int Points { get; set; }
    public string? ImageUrl { get; set; }
    public string CategorySlug { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}
