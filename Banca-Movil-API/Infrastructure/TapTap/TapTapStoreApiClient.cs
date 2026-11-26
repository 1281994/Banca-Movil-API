using System.Net.Http.Json;
using Banca_Movil_API.Infrastructure.TapTap.Models;
using Banca_Movil_API.Options;
using Microsoft.Extensions.Options;

namespace Banca_Movil_API.Infrastructure.TapTap;

public sealed class TapTapStoreApiClient
{
    private static readonly string[] ExcludedNameFragments =
    [
        "reverse withdrawal",
        "pago inverso"
    ];

    private readonly HttpClient _httpClient;
    private readonly TapTapOptions _options;
    private readonly ILogger<TapTapStoreApiClient> _logger;

    public TapTapStoreApiClient(HttpClient httpClient, IOptions<TapTapOptions> options, ILogger<TapTapStoreApiClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<TapTapCatalogSnapshot> FetchCatalogAsync(CancellationToken cancellationToken)
    {
        var categories = await FetchCategoriesAsync(cancellationToken);
        var rawProducts = await FetchAllProductsAsync(cancellationToken);
        var products = MapProducts(rawProducts);

        return new TapTapCatalogSnapshot
        {
            SyncedAtUtc = DateTimeOffset.UtcNow,
            Categories = categories,
            Products = products
        };
    }

    private async Task<IReadOnlyList<TapTapCategoryEntry>> FetchCategoriesAsync(CancellationToken cancellationToken)
    {
        var page = 1;
        var all = new List<WooCommerceStoreCategory>();

        while (true)
        {
            var url = $"{NormalizeBaseUrl()}/products/categories?per_page=100&page={page}";
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var batch = await response.Content.ReadFromJsonAsync<List<WooCommerceStoreCategory>>(cancellationToken)
                ?? [];

            if (batch.Count == 0)
            {
                break;
            }

            all.AddRange(batch);

            if (!TryReadTotalPages(response, out var totalPages) || page >= totalPages)
            {
                break;
            }

            page++;
        }

        return all
            .Where(category => category.Parent == 0 && category.Count > 0)
            .OrderBy(category => category.Name, StringComparer.OrdinalIgnoreCase)
            .Select(category => new TapTapCategoryEntry
            {
                Id = category.Id,
                Name = DecodeHtml(category.Name),
                Slug = category.Slug,
                Parent = category.Parent,
                Count = category.Count
            })
            .ToList();
    }

    private async Task<List<WooCommerceStoreProduct>> FetchAllProductsAsync(CancellationToken cancellationToken)
    {
        var page = 1;
        var all = new List<WooCommerceStoreProduct>();

        while (true)
        {
            var url = $"{NormalizeBaseUrl()}/products?per_page=100&page={page}";
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var batch = await response.Content.ReadFromJsonAsync<List<WooCommerceStoreProduct>>(cancellationToken)
                ?? [];

            if (batch.Count == 0)
            {
                break;
            }

            all.AddRange(batch);

            if (!TryReadTotalPages(response, out var totalPages) || page >= totalPages)
            {
                break;
            }

            page++;
        }

        _logger.LogInformation("TapTap: descargados {Count} productos en bruto", all.Count);
        return all;
    }

    private List<TapTapProductEntry> MapProducts(IEnumerable<WooCommerceStoreProduct> rawProducts)
    {
        var mapped = new List<TapTapProductEntry>();

        foreach (var product in rawProducts)
        {
            if (!ShouldIncludeProduct(product))
            {
                continue;
            }

            var price = ResolvePriceCordobas(product);
            if (price <= 0m)
            {
                continue;
            }

            var imageUrl = product.Images
                .Select(image => image.Src ?? image.Thumbnail)
                .FirstOrDefault(url => !string.IsNullOrWhiteSpace(url));

            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                continue;
            }

            var category = product.Categories.FirstOrDefault();
            var points = CalculatePoints(price);

            mapped.Add(new TapTapProductEntry
            {
                Id = product.Id,
                Name = DecodeHtml(product.Name),
                Slug = product.Slug,
                Description = BuildDescription(product),
                Permalink = product.Permalink,
                PriceCordobas = price,
                Points = points,
                ImageUrl = imageUrl,
                CategorySlug = category?.Slug ?? "sin-categoria",
                CategoryName = DecodeHtml(category?.Name ?? "Sin categoría"),
                IsAvailable = product.IsPurchasable && product.IsInStock
            });
        }

        return mapped
            .OrderBy(product => product.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private bool ShouldIncludeProduct(WooCommerceStoreProduct product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            return false;
        }

        var normalizedName = product.Name.ToLowerInvariant();
        if (ExcludedNameFragments.Any(fragment => normalizedName.Contains(fragment, StringComparison.Ordinal)))
        {
            return false;
        }

        return true;
    }

    private decimal ResolvePriceCordobas(WooCommerceStoreProduct product)
    {
        var prices = product.Prices;
        if (prices is null)
        {
            return 0m;
        }

        var candidates = new[] { prices.SalePrice, prices.Price, prices.RegularPrice };
        foreach (var candidate in candidates)
        {
            if (TryParsePrice(candidate, out var value) && value > 0m)
            {
                return value;
            }
        }

        return 0m;
    }

    private static bool TryParsePrice(string? raw, out decimal value)
    {
        value = 0m;
        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        var normalized = raw.Trim().Replace(',', '.');
        return decimal.TryParse(
            normalized,
            System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.InvariantCulture,
            out value);
    }

    private int CalculatePoints(decimal priceCordobas)
    {
        var raw = priceCordobas * _options.PointsPerCordoba;
        var points = (int)Math.Ceiling(raw);
        return Math.Clamp(Math.Max(points, _options.MinimumPoints), _options.MinimumPoints, _options.MaxPoints);
    }

    private static string BuildDescription(WooCommerceStoreProduct product)
    {
        var shortDescription = StripHtml(product.ShortDescription);
        if (!string.IsNullOrWhiteSpace(shortDescription))
        {
            return shortDescription;
        }

        var description = StripHtml(product.Description);
        return string.IsNullOrWhiteSpace(description) ? product.Name : description;
    }

    private static string StripHtml(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        var withoutTags = System.Text.RegularExpressions.Regex.Replace(html, "<[^>]+>", " ");
        return System.Net.WebUtility.HtmlDecode(withoutTags)
            .Replace('\n', ' ')
            .Replace('\r', ' ')
            .Trim();
    }

    private static string DecodeHtml(string value) =>
        System.Net.WebUtility.HtmlDecode(value);

    private string NormalizeBaseUrl() => _options.BaseUrl.TrimEnd('/');

    private static bool TryReadTotalPages(HttpResponseMessage response, out int totalPages)
    {
        totalPages = 1;
        if (!response.Headers.TryGetValues("X-WP-TotalPages", out var values))
        {
            return false;
        }

        var raw = values.FirstOrDefault();
        return int.TryParse(raw, out totalPages) && totalPages > 0;
    }
}
