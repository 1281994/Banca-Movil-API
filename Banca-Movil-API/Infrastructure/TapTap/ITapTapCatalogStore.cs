namespace Banca_Movil_API.Infrastructure.TapTap;

public interface ITapTapCatalogStore
{
    Task<TapTapCatalogSnapshot?> GetAsync(CancellationToken cancellationToken);

    Task SaveAsync(TapTapCatalogSnapshot snapshot, CancellationToken cancellationToken);
}
