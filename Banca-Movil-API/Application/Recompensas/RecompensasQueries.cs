using Banca_Movil_API.Infrastructure.TapTap;
using MediatR;

namespace Banca_Movil_API.Application.Recompensas;

public sealed class GetRecompensasProductosQuery : IRequest<RecompensasProductosResponseDto>
{
    public int Limit { get; init; } = 50;
    public int Offset { get; init; }
    public string? Category { get; init; }
    public string? Search { get; init; }
    public bool ForceRefresh { get; init; }
}

public sealed class RecompensasProductosResponseDto
{
    public int Total { get; set; }
    public int Limit { get; set; }
    public int Offset { get; set; }
    public DateTimeOffset? SyncedAtUtc { get; set; }
    public RecompensasFiltersDto Filters { get; set; } = new();
    public IReadOnlyList<RecompensaProductoDto> Items { get; set; } = Array.Empty<RecompensaProductoDto>();
}

public sealed class RecompensasFiltersDto
{
    public string? Category { get; set; }
    public string? Search { get; set; }
}

public sealed class RecompensaProductoDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int Points { get; set; }
    public decimal PriceCordobas { get; set; }
    public string? ImageUrl { get; set; }
    public string? Permalink { get; set; }
    public bool IsAvailable { get; set; }
}

public sealed class GetRecompensasCategoriasQuery : IRequest<RecompensasCategoriasResponseDto>
{
    public bool ForceRefresh { get; init; }
}

public sealed class RecompensasCategoriasResponseDto
{
    public DateTimeOffset? SyncedAtUtc { get; set; }
    public IReadOnlyList<RecompensaCategoriaDto> Items { get; set; } = Array.Empty<RecompensaCategoriaDto>();
}

public sealed class RecompensaCategoriaDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int Count { get; set; }
}

public sealed class SyncRecompensasCatalogoCommand : IRequest<RecompensasSyncResponseDto>
{
}

public sealed class RecompensasSyncResponseDto
{
    public DateTimeOffset SyncedAtUtc { get; set; }
    public int TotalProducts { get; set; }
    public int TotalCategories { get; set; }
}

internal sealed class GetRecompensasProductosQueryHandler
    : IRequestHandler<GetRecompensasProductosQuery, RecompensasProductosResponseDto>
{
    private readonly TapTapCatalogSyncService _syncService;

    public GetRecompensasProductosQueryHandler(TapTapCatalogSyncService syncService)
    {
        _syncService = syncService;
    }

    public async Task<RecompensasProductosResponseDto> Handle(
        GetRecompensasProductosQuery request,
        CancellationToken cancellationToken)
    {
        var snapshot = await _syncService.EnsureFreshCatalogAsync(request.ForceRefresh, cancellationToken);
        var limit = Math.Clamp(request.Limit <= 0 ? 50 : request.Limit, 1, 500);
        var offset = Math.Max(0, request.Offset);
        var category = Normalize(request.Category);
        var search = Normalize(request.Search);

        IEnumerable<TapTapProductEntry> query = snapshot.Products;

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(product =>
                string.Equals(product.CategorySlug, category, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(product =>
                product.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                product.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var filtered = query.ToList();
        var page = filtered
            .Skip(offset)
            .Take(limit)
            .Select(MapProduct)
            .ToList();

        return new RecompensasProductosResponseDto
        {
            Total = filtered.Count,
            Limit = limit,
            Offset = offset,
            SyncedAtUtc = snapshot.SyncedAtUtc,
            Filters = new RecompensasFiltersDto
            {
                Category = category,
                Search = search
            },
            Items = page
        };
    }

    private static RecompensaProductoDto MapProduct(TapTapProductEntry product) =>
        new()
        {
            Id = product.Id.ToString(),
            Title = product.Name,
            Slug = product.Slug,
            Description = product.Description,
            CategorySlug = product.CategorySlug,
            CategoryName = product.CategoryName,
            Points = product.Points,
            PriceCordobas = product.PriceCordobas,
            ImageUrl = product.ImageUrl,
            Permalink = product.Permalink,
            IsAvailable = product.IsAvailable
        };

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

internal sealed class GetRecompensasCategoriasQueryHandler
    : IRequestHandler<GetRecompensasCategoriasQuery, RecompensasCategoriasResponseDto>
{
    private readonly TapTapCatalogSyncService _syncService;

    public GetRecompensasCategoriasQueryHandler(TapTapCatalogSyncService syncService)
    {
        _syncService = syncService;
    }

    public async Task<RecompensasCategoriasResponseDto> Handle(
        GetRecompensasCategoriasQuery request,
        CancellationToken cancellationToken)
    {
        var snapshot = await _syncService.EnsureFreshCatalogAsync(request.ForceRefresh, cancellationToken);

        return new RecompensasCategoriasResponseDto
        {
            SyncedAtUtc = snapshot.SyncedAtUtc,
            Items = snapshot.Categories
                .Select(category => new RecompensaCategoriaDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    Slug = category.Slug,
                    Count = category.Count
                })
                .ToList()
        };
    }
}

internal sealed class SyncRecompensasCatalogoCommandHandler
    : IRequestHandler<SyncRecompensasCatalogoCommand, RecompensasSyncResponseDto>
{
    private readonly TapTapCatalogSyncService _syncService;

    public SyncRecompensasCatalogoCommandHandler(TapTapCatalogSyncService syncService)
    {
        _syncService = syncService;
    }

    public async Task<RecompensasSyncResponseDto> Handle(
        SyncRecompensasCatalogoCommand request,
        CancellationToken cancellationToken)
    {
        var snapshot = await _syncService.SyncNowAsync(cancellationToken);
        return new RecompensasSyncResponseDto
        {
            SyncedAtUtc = snapshot.SyncedAtUtc,
            TotalProducts = snapshot.Products.Count,
            TotalCategories = snapshot.Categories.Count
        };
    }
}
