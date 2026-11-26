using Banca_Movil_API.Options;
using Microsoft.Extensions.Options;

namespace Banca_Movil_API.Infrastructure.TapTap;

public sealed class TapTapCatalogSyncService
{
    private readonly TapTapStoreApiClient _apiClient;
    private readonly ITapTapCatalogStore _catalogStore;
    private readonly TapTapOptions _options;
    private readonly SemaphoreSlim _syncLock = new(1, 1);

    public TapTapCatalogSyncService(
        TapTapStoreApiClient apiClient,
        ITapTapCatalogStore catalogStore,
        IOptions<TapTapOptions> options)
    {
        _apiClient = apiClient;
        _catalogStore = catalogStore;
        _options = options.Value;
    }

    public async Task<TapTapCatalogSnapshot> EnsureFreshCatalogAsync(
        bool forceRefresh,
        CancellationToken cancellationToken)
    {
        var cached = await _catalogStore.GetAsync(cancellationToken);
        if (!forceRefresh && cached is not null && !IsStale(cached))
        {
            return cached;
        }

        await _syncLock.WaitAsync(cancellationToken);
        try
        {
            cached = await _catalogStore.GetAsync(cancellationToken);
            if (!forceRefresh && cached is not null && !IsStale(cached))
            {
                return cached;
            }

            var fresh = await _apiClient.FetchCatalogAsync(cancellationToken);
            await _catalogStore.SaveAsync(fresh, cancellationToken);
            return fresh;
        }
        finally
        {
            _syncLock.Release();
        }
    }

    public async Task<TapTapCatalogSnapshot> SyncNowAsync(CancellationToken cancellationToken)
    {
        await _syncLock.WaitAsync(cancellationToken);
        try
        {
            var fresh = await _apiClient.FetchCatalogAsync(cancellationToken);
            await _catalogStore.SaveAsync(fresh, cancellationToken);
            return fresh;
        }
        finally
        {
            _syncLock.Release();
        }
    }

    private bool IsStale(TapTapCatalogSnapshot snapshot)
    {
        var maxAge = TimeSpan.FromMinutes(Math.Max(1, _options.SyncIntervalMinutes));
        return DateTimeOffset.UtcNow - snapshot.SyncedAtUtc > maxAge;
    }
}
