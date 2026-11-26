using System.Text.Json.Serialization;

namespace Banca_Movil_API.Infrastructure.TapTap.Models;

internal sealed class WooCommerceStoreProduct
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("short_description")]
    public string? ShortDescription { get; set; }

    [JsonPropertyName("permalink")]
    public string? Permalink { get; set; }

    [JsonPropertyName("is_in_stock")]
    public bool IsInStock { get; set; }

    [JsonPropertyName("is_purchasable")]
    public bool IsPurchasable { get; set; }

    [JsonPropertyName("prices")]
    public WooCommerceStorePrices? Prices { get; set; }

    [JsonPropertyName("images")]
    public List<WooCommerceStoreImage> Images { get; set; } = [];

    [JsonPropertyName("categories")]
    public List<WooCommerceStoreCategoryRef> Categories { get; set; } = [];
}

internal sealed class WooCommerceStorePrices
{
    [JsonPropertyName("price")]
    public string? Price { get; set; }

    [JsonPropertyName("regular_price")]
    public string? RegularPrice { get; set; }

    [JsonPropertyName("sale_price")]
    public string? SalePrice { get; set; }

    [JsonPropertyName("currency_code")]
    public string? CurrencyCode { get; set; }
}

internal sealed class WooCommerceStoreImage
{
    [JsonPropertyName("src")]
    public string? Src { get; set; }

    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; set; }
}

internal sealed class WooCommerceStoreCategoryRef
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;
}

internal sealed class WooCommerceStoreCategory
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    [JsonPropertyName("parent")]
    public int Parent { get; set; }

    [JsonPropertyName("count")]
    public int Count { get; set; }
}
