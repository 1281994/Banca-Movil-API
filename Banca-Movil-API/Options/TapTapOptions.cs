namespace Banca_Movil_API.Options;

public sealed class TapTapOptions
{
    public const string SectionName = "TapTap";

    public string BaseUrl { get; set; } = "https://taptapshopping.com/wp-json/wc/store/v1";

    /// <summary>Factor de conversión: puntos = ceil(precio_cordobas * PointsPerCordoba).</summary>
    public decimal PointsPerCordoba { get; set; } = 1m;

    public int MinimumPoints { get; set; } = 10;

    public int MaxPoints { get; set; } = 500_000;

    /// <summary>Minutos entre sincronizaciones automáticas del catálogo.</summary>
    public int SyncIntervalMinutes { get; set; } = 360;

    public int HttpTimeoutSeconds { get; set; } = 60;
}
